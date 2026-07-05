using ECommerce.Application.Carts.Dtos;
using MediatR;

namespace ECommerce.Application.Carts.Commands.UpdateCartItem;

public record UpdateCartItemCommand(Guid CartItemId, int Quantity) : IRequest<CartDto>;
