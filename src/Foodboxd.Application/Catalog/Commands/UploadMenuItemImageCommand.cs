using Foodboxd.Application.Catalog.Dtos;
using MediatR;

namespace Foodboxd.Application.Catalog.Commands;

public record UploadMenuItemImageCommand(
    Guid MenuItemId,
    Stream Content,
    string ContentType) : IRequest<MenuItemDto>;
