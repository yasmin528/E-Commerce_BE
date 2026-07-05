using ECommerce.Application.Categories.Dtos;
using MediatR;

namespace ECommerce.Application.Categories.Queries.GetCategoryById;

public record GetCategoryByIdQuery(Guid Id) : IRequest<CategoryDto>;
