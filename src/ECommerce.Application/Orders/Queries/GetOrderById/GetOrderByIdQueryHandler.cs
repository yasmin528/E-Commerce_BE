using AutoMapper;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Orders.Dtos;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using MediatR;

namespace ECommerce.Application.Orders.Queries.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public GetOrderByIdQueryHandler(
        IOrderRepository orderRepository,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _orderRepository = orderRepository;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(request.Id)
            ?? throw new NotFoundException(nameof(Order), request.Id);

        var isOwner = order.CustomerId == _currentUserService.UserId;
        var isAdmin = _currentUserService.IsInRole("Admin");

        if (!isOwner && !isAdmin)
            throw new ForbiddenAccessException("You do not have access to this order.");

        return _mapper.Map<OrderDto>(order);
    }
}
