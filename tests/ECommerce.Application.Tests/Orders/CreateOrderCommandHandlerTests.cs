using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Orders.Commands.CreateOrder;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ECommerce.Application.Tests.Orders;

public class CreateOrderCommandHandlerTests
{
    private readonly Mock<IProductRepository> _productRepositoryMock = new();
    private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<ILogger<CreateOrderCommandHandler>> _loggerMock = new();
    private readonly CreateOrderCommandHandler _handler;

    public CreateOrderCommandHandlerTests()
    {
        _currentUserServiceMock.Setup(s => s.UserId).Returns("user-123");

        _handler = new CreateOrderCommandHandler(
            _productRepositoryMock.Object,
            _orderRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _currentUserServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_SufficientStock_CreatesOrderAndDeductsStock()
    {
        var product = new Product { Id = Guid.NewGuid(), Name = "Mouse", Price = 20m, StockQuantity = 10 };
        _productRepositoryMock.Setup(r => r.GetByIdAsync(product.Id)).ReturnsAsync(product);

        var command = new CreateOrderCommand(new List<CreateOrderItemDto> { new(product.Id, 3) });

        var orderId = await _handler.Handle(command, CancellationToken.None);

        orderId.Should().NotBeEmpty();
        product.StockQuantity.Should().Be(7);
        _orderRepositoryMock.Verify(r => r.AddAsync(It.Is<Order>(o =>
            o.CustomerId == "user-123" && o.TotalAmount == 60m)), Times.Once);
    }

    [Fact]
    public async Task Handle_InsufficientStock_ThrowsInvalidOperationException()
    {
        var product = new Product { Id = Guid.NewGuid(), Name = "Mouse", Price = 20m, StockQuantity = 2 };
        _productRepositoryMock.Setup(r => r.GetByIdAsync(product.Id)).ReturnsAsync(product);

        var command = new CreateOrderCommand(new List<CreateOrderItemDto> { new(product.Id, 5) });

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
        _orderRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ProductNotFound_ThrowsNotFoundException()
    {
        var missingId = Guid.NewGuid();
        _productRepositoryMock.Setup(r => r.GetByIdAsync(missingId)).ReturnsAsync((Product?)null);

        var command = new CreateOrderCommand(new List<CreateOrderItemDto> { new(missingId, 1) });

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
