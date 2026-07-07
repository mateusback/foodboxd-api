using Foodboxd.Application.Catalog.Dtos;
using MediatR;

namespace Foodboxd.Application.Catalog.Commands;

public enum RestaurantImageKind
{
    Cover,
    Logo
}

public record UploadRestaurantImageCommand(
    Guid RestaurantId,
    RestaurantImageKind Kind,
    Stream Content,
    string ContentType) : IRequest<RestaurantDetailDto>;
