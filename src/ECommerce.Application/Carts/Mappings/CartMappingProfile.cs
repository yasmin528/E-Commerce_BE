using AutoMapper;
using ECommerce.Application.Carts.Dtos;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Carts.Mappings;

public class CartMappingProfile : Profile
{
    public CartMappingProfile()
    {
        CreateMap<Cart, CartDto>();
        CreateMap<CartItem, CartItemDto>()
            .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product.Name))
            .ForMember(d => d.UnitPrice, opt => opt.MapFrom(s => s.Product.Price));
    }
}
