using Foodboxd.Application.Catalog.Dtos;
using MediatR;

namespace Foodboxd.Application.Catalog.Commands;

public record UpdateRestaurantCoverPositionCommand(Guid RestaurantId, int PositionX, int PositionY)
    : IRequest<RestaurantDetailDto>;
