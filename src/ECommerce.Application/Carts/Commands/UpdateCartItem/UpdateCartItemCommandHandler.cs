using AutoMapper;
using ECommerce.Application.Carts.Dtos;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using MediatR;

namespace ECommerce.Application.Carts.Commands.UpdateCartItem;

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, CartDto>
{
    private readonly ICartRepository _cartRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateCartItemCommandHandler(
        ICartRepository cartRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _cartRepository = cartRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<CartDto> Handle(UpdateCartItemCommand request, CancellationToken ct)
    {
        var customerId = _currentUserService.UserId!;
        var cart = await _cartRepository.GetByCustomerIdAsync(customerId)
            ?? throw new NotFoundException(nameof(Cart), customerId);

        var item = cart.CartItems.FirstOrDefault(ci => ci.Id == request.CartItemId)
            ?? throw new NotFoundException(nameof(CartItem), request.CartItemId);

        if (request.Quantity <= 0)
            cart.CartItems.Remove(item);
        else
            item.Quantity = request.Quantity;

        await _unitOfWork.SaveChangesAsync(ct);
        return _mapper.Map<CartDto>(cart);
    }
}
