using AutoMapper;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Products.Commands.CreateProduct;
using ECommerce.Application.Products.Mappings;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using FluentAssertions;
using Moq;
using Xunit;

namespace ECommerce.Application.Tests.Products;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _productRepositoryMock = new();
    private readonly Mock<ICategoryRepository> _categoryRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly IMapper _mapper;
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<ProductMappingProfile>());
        _mapper = config.CreateMapper();

        _handler = new CreateProductCommandHandler(
            _productRepositoryMock.Object,
            _categoryRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _mapper);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesProductAndReturnsId()
    {
        var categoryId = Guid.NewGuid();
        var category = new Category { Id = categoryId, Name = "Electronics" };

        _categoryRepositoryMock.Setup(r => r.GetByIdAsync(categoryId)).ReturnsAsync(category);

        var command = new CreateProductCommand("Wireless Mouse", "A mouse", 25.99m, 100, null, categoryId);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        _productRepositoryMock.Verify(r => r.AddAsync(It.Is<Product>(p =>
            p.Name == "Wireless Mouse" && p.CategoryId == categoryId)), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CategoryDoesNotExist_ThrowsNotFoundException()
    {
        var categoryId = Guid.NewGuid();
        _categoryRepositoryMock.Setup(r => r.GetByIdAsync(categoryId)).ReturnsAsync((Category?)null);

        var command = new CreateProductCommand("Mouse", "desc", 10m, 5, null, categoryId);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        _productRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }
}
