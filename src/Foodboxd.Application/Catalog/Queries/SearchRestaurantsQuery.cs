using Foodboxd.Application.Catalog.Dtos;
using Foodboxd.Application.Common.Models;
using MediatR;

namespace Foodboxd.Application.Catalog.Queries;

public record SearchRestaurantsQuery(RestaurantSearchQuery Query) : IRequest<PagedResult<RestaurantDto>>;
