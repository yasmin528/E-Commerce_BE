using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using MediatR;

namespace ECommerce.Application.Carts.Commands.RemoveCartItem;

public class RemoveCartItemCommandHandler : IRequestHandler<RemoveCartItemCommand>
{
    private readonly ICartRepository _cartRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public RemoveCartItemCommandHandler(
        ICartRepository cartRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task Handle(RemoveCartItemCommand request, CancellationToken ct)
    {
        var customerId = _currentUserService.UserId!;
        var cart = await _cartRepository.GetByCustomerIdAsync(customerId)
            ?? throw new NotFoundException(nameof(Cart), customerId);

        var item = cart.CartItems.FirstOrDefault(ci => ci.Id == request.CartItemId)
            ?? throw new NotFoundException(nameof(CartItem), request.CartItemId);

        cart.CartItems.Remove(item);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
