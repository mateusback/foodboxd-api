using Foodboxd.Application.Catalog.Commands;
using Foodboxd.Application.Catalog.Dtos;
using Foodboxd.Application.Catalog.Queries;
using Foodboxd.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Foodboxd.Api.Controllers;

[Route("api/v1/restaurants")]
public class RestaurantsController : ApiControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public Task<PagedResult<RestaurantDto>> Search([FromQuery] RestaurantSearchQuery query) =>
        Mediator.Send(new SearchRestaurantsQuery(query));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public Task<RestaurantDetailDto> GetById(Guid id) =>
        Mediator.Send(new GetRestaurantByIdQuery(id));

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RestaurantDto>> Create([FromBody] CreateRestaurantRequest request)
    {
        var result = await Mediator.Send(new CreateRestaurantCommand(request));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPatch("{id:guid}")]
    [Authorize]
    public Task<RestaurantDto> Update(Guid id, [FromBody] UpdateRestaurantRequest request) =>
        Mediator.Send(new UpdateRestaurantCommand(id, request));

    [HttpPost("{id:guid}/images/cover")]
    [Authorize]
    [RequestSizeLimit(5_242_880)]
    public async Task<RestaurantDetailDto> UploadCover(Guid id, IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        return await Mediator.Send(new UploadRestaurantImageCommand(
            id, RestaurantImageKind.Cover, stream, file.ContentType));
    }

    [HttpPost("{id:guid}/images/logo")]
    [Authorize]
    [RequestSizeLimit(5_242_880)]
    public async Task<RestaurantDetailDto> UploadLogo(Guid id, IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        return await Mediator.Send(new UploadRestaurantImageCommand(
            id, RestaurantImageKind.Logo, stream, file.ContentType));
    }

    [HttpPatch("{id:guid}/cover-position")]
    [Authorize]
    public Task<RestaurantDetailDto> UpdateCoverPosition(Guid id, [FromBody] UpdateCoverPositionRequest request) =>
        Mediator.Send(new UpdateRestaurantCoverPositionCommand(id, request.PositionX, request.PositionY));

    [HttpGet("{restaurantId:guid}/menu-items")]
    [AllowAnonymous]
    public Task<IReadOnlyList<MenuItemSummaryDto>> GetMenuItems(Guid restaurantId) =>
        Mediator.Send(new GetMenuItemsByRestaurantQuery(restaurantId));
}
