using ECommerce.Application.Categories.Dtos;
using MediatR;

namespace ECommerce.Application.Categories.Queries.GetCategoriesList;

public record GetCategoriesListQuery : IRequest<List<CategoryDto>>;
