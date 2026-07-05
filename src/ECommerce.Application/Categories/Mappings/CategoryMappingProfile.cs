using AutoMapper;
using ECommerce.Application.Categories.Dtos;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Categories.Mappings;

public class CategoryMappingProfile : Profile
{
    public CategoryMappingProfile()
    {
        CreateMap<Category, CategoryDto>();
    }
}
