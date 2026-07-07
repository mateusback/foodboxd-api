using Foodboxd.Application.Profiles.Dtos;
using MediatR;

namespace Foodboxd.Application.Profiles.Commands;

public record SyncFavoriteRestaurantsCommand(IReadOnlyList<Guid> RestaurantIds) : IRequest<IReadOnlyList<FavoriteRestaurantDto>>;
public record SyncFavoriteMenuItemsCommand(IReadOnlyList<Guid> MenuItemIds) : IRequest<IReadOnlyList<FavoriteMenuItemDto>>;
