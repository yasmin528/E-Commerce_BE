using ECommerce.Application.Carts.Dtos;
using MediatR;

namespace ECommerce.Application.Carts.Queries.GetMyCart;

public record GetMyCartQuery : IRequest<CartDto>;
