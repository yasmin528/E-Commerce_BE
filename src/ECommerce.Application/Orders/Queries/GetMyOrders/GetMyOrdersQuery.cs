using ECommerce.Application.Orders.Dtos;
using MediatR;

namespace ECommerce.Application.Orders.Queries.GetMyOrders;

public record GetMyOrdersQuery : IRequest<List<OrderDto>>;
