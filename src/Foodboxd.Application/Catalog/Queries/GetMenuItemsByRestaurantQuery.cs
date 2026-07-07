using Foodboxd.Application.Catalog.Dtos;
using MediatR;

namespace Foodboxd.Application.Catalog.Queries;

public record GetMenuItemsByRestaurantQuery(Guid RestaurantId) : IRequest<IReadOnlyList<MenuItemSummaryDto>>;
