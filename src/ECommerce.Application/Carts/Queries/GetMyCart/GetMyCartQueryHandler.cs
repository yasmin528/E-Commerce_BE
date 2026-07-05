using AutoMapper;
using ECommerce.Application.Carts.Dtos;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using MediatR;

namespace ECommerce.Application.Carts.Queries.GetMyCart;

public class GetMyCartQueryHandler : IRequestHandler<GetMyCartQuery, CartDto>
{
    private readonly ICartRepository _cartRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public GetMyCartQueryHandler(
        ICartRepository cartRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _cartRepository = cartRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<CartDto> Handle(GetMyCartQuery request, CancellationToken ct)
    {
        var customerId = _currentUserService.UserId!;
        var cart = await _cartRepository.GetByCustomerIdAsync(customerId);

        if (cart is null)
        {
            cart = new Cart { Id = Guid.NewGuid(), CustomerId = customerId };
            await _cartRepository.AddAsync(cart);
            await _unitOfWork.SaveChangesAsync(ct);
        }

        return _mapper.Map<CartDto>(cart);
    }
}
