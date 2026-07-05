using MediatR;

namespace ECommerce.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(List<CreateOrderItemDto> Items) : IRequest<Guid>;
