using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Payments.Dtos;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using MediatR;

namespace ECommerce.Application.Payments.Commands.CreatePaymentIntent;

public class CreatePaymentIntentCommandHandler : IRequestHandler<CreatePaymentIntentCommand, PaymentIntentDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentService _paymentService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public CreatePaymentIntentCommandHandler(
        IOrderRepository orderRepository,
        IPaymentRepository paymentRepository,
        IPaymentService paymentService,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _orderRepository = orderRepository;
        _paymentRepository = paymentRepository;
        _paymentService = paymentService;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<PaymentIntentDto> Handle(CreatePaymentIntentCommand request, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(request.OrderId)
            ?? throw new NotFoundException(nameof(Order), request.OrderId);

        if (order.CustomerId != _currentUserService.UserId)
            throw new ForbiddenAccessException("You do not have access to this order.");

        var existingPayment = await _paymentRepository.GetByOrderIdAsync(order.Id);
        if (existingPayment is not null && existingPayment.Status == PaymentStatus.Succeeded)
            throw new InvalidOperationException("This order has already been paid.");

        var (intentId, clientSecret) = await _paymentService.CreatePaymentIntentAsync(order.TotalAmount, "usd", ct);

        var payment = existingPayment ?? new Payment { Id = Guid.NewGuid(), OrderId = order.Id };
        payment.StripePaymentIntentId = intentId;
        payment.StripeClientSecret = clientSecret;
        payment.Amount = order.TotalAmount;
        payment.Status = PaymentStatus.Pending;

        if (existingPayment is null)
            await _paymentRepository.AddAsync(payment);
        else
            _paymentRepository.Update(payment);

        await _unitOfWork.SaveChangesAsync(ct);

        return new PaymentIntentDto { ClientSecret = clientSecret, Amount = order.TotalAmount };
    }
}
