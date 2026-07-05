namespace ECommerce.Application.Orders.Commands.CreateOrder;

public record CreateOrderItemDto(Guid ProductId, int Quantity);
