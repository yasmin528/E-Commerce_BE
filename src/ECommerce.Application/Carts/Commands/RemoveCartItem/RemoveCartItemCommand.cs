using MediatR;

namespace ECommerce.Application.Carts.Commands.RemoveCartItem;

public record RemoveCartItemCommand(Guid CartItemId) : IRequest;
