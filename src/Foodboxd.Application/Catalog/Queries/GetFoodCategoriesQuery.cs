using Foodboxd.Application.Catalog.Dtos;
using MediatR;

namespace Foodboxd.Application.Catalog.Queries;

public record GetFoodCategoriesQuery : IRequest<IReadOnlyList<FoodCategoryDto>>;
