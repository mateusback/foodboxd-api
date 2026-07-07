using Foodboxd.Application.Catalog.Dtos;
using MediatR;

namespace Foodboxd.Application.Catalog.Commands;

public record UpdateRestaurantCommand(Guid Id, UpdateRestaurantRequest Request) : IRequest<RestaurantDto>;
