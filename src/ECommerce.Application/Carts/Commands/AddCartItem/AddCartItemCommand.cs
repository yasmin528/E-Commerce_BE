using ECommerce.Application.Carts.Dtos;
using MediatR;

namespace ECommerce.Application.Carts.Commands.AddCartItem;

public record AddCartItemCommand(Guid ProductId, int Quantity) : IRequest<CartDto>;
