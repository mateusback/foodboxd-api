using Foodboxd.Application.Catalog.Dtos;
using MediatR;

namespace Foodboxd.Application.Catalog.Commands;

public record UpdateMenuItemCommand(Guid Id, UpdateMenuItemRequest Request) : IRequest<MenuItemDto>;
