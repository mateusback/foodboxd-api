using Foodboxd.Application.Catalog.Commands;
using Foodboxd.Application.Catalog.Dtos;
using Foodboxd.Application.Catalog.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Foodboxd.Api.Controllers;

[Route("api/v1")]
public class MenuItemsController : ApiControllerBase
{
    [HttpGet("menu-items/{id:guid}")]
    [AllowAnonymous]
    public Task<MenuItemDto> GetById(Guid id) =>
        Mediator.Send(new GetMenuItemByIdQuery(id));

    [HttpPost("restaurants/{restaurantId:guid}/menu-items")]
    [Authorize]
    public async Task<ActionResult<MenuItemDto>> Create(Guid restaurantId, [FromBody] CreateMenuItemRequest request)
    {
        var result = await Mediator.Send(new CreateMenuItemCommand(restaurantId, request));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPatch("menu-items/{id:guid}")]
    [Authorize]
    public Task<MenuItemDto> Update(Guid id, [FromBody] UpdateMenuItemRequest request) =>
        Mediator.Send(new UpdateMenuItemCommand(id, request));

    [HttpPost("menu-items/{id:guid}/image")]
    [Authorize]
    [RequestSizeLimit(5_242_880)]
    public async Task<MenuItemDto> UploadImage(Guid id, IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        return await Mediator.Send(new UploadMenuItemImageCommand(id, stream, file.ContentType));
    }
}
