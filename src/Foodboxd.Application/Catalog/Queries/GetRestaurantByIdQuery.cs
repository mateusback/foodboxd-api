using Foodboxd.Application.Catalog.Dtos;
using MediatR;

namespace Foodboxd.Application.Catalog.Queries;

public record GetRestaurantByIdQuery(Guid Id) : IRequest<RestaurantDetailDto>;
