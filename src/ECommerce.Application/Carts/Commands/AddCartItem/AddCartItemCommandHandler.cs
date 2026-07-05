using AutoMapper;
using ECommerce.Application.Carts.Dtos;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using MediatR;

namespace ECommerce.Application.Carts.Commands.AddCartItem;

public class AddCartItemCommandHandler : IRequestHandler<AddCartItemCommand, CartDto>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public AddCartItemCommandHandler(
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<CartDto> Handle(AddCartItemCommand request, CancellationToken ct)
    {
        var customerId = _currentUserService.UserId!;

        var product = await _productRepository.GetByIdAsync(request.ProductId)
            ?? throw new NotFoundException(nameof(Product), request.ProductId);

        if (product.StockQuantity < request.Quantity)
            throw new InvalidOperationException($"Insufficient stock for {product.Name}");

        var cart = await _cartRepository.GetByCustomerIdAsync(customerId);
        if (cart is null)
        {
            cart = new Cart { Id = Guid.NewGuid(), CustomerId = customerId };
            await _cartRepository.AddAsync(cart);
        }

        var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == request.ProductId);
        if (existingItem is not null)
        {
            existingItem.Quantity += request.Quantity;
        }
        else
        {
            cart.CartItems.Add(new CartItem
            {
                Id = Guid.NewGuid(),
                ProductId = request.ProductId,
                Quantity = request.Quantity
            });
        }

        await _unitOfWork.SaveChangesAsync(ct);

        var updatedCart = await _cartRepository.GetByCustomerIdAsync(customerId);
        return _mapper.Map<CartDto>(updatedCart);
    }
}
