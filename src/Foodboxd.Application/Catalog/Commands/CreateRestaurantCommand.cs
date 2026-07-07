using Foodboxd.Application.Catalog.Dtos;
using MediatR;

namespace Foodboxd.Application.Catalog.Commands;

public record CreateRestaurantCommand(CreateRestaurantRequest Request) : IRequest<RestaurantDto>;
