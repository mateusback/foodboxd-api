using Foodboxd.Application.Catalog.Dtos;
using MediatR;

namespace Foodboxd.Application.Catalog.Commands;

public record CreateMenuItemCommand(Guid RestaurantId, CreateMenuItemRequest Request) : IRequest<MenuItemDto>;
