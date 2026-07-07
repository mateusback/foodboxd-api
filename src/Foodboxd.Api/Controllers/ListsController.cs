using Foodboxd.Application.Lists;
using Foodboxd.Application.Lists.Commands;
using Foodboxd.Application.Lists.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Foodboxd.Api.Controllers;

[Route("api/v1")]
public class ListsController : ApiControllerBase
{
    [HttpGet("me/lists")]
    [Authorize]
    public Task<IReadOnlyList<UserListDto>> GetMyLists() =>
        Mediator.Send(new GetMyListsQuery());

    [HttpPost("me/lists")]
    [Authorize]
    public async Task<ActionResult<UserListDto>> Create([FromBody] CreateListRequest request)
    {
        var result = await Mediator.Send(new CreateListCommand(request));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("lists/{id:guid}")]
    [AllowAnonymous]
    public Task<UserListDetailDto> GetById(Guid id) =>
        Mediator.Send(new GetListByIdQuery(id));

    [HttpPatch("lists/{id:guid}")]
    [Authorize]
    public Task<UserListDto> Update(Guid id, [FromBody] UpdateListRequest request) =>
        Mediator.Send(new UpdateListCommand(id, request));

    [HttpDelete("lists/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteListCommand(id));
        return NoContent();
    }

    [HttpPost("lists/{listId:guid}/items")]
    [Authorize]
    public async Task<ActionResult<ListItemDto>> AddItem(Guid listId, [FromBody] AddListItemRequest request)
    {
        var result = await Mediator.Send(new AddListItemCommand(listId, request));
        return Created(string.Empty, result);
    }

    [HttpPatch("lists/{listId:guid}/items/{itemId:guid}")]
    [Authorize]
    public Task<ListItemDto> UpdateItem(Guid listId, Guid itemId, [FromBody] UpdateListItemRequest request) =>
        Mediator.Send(new UpdateListItemCommand(listId, itemId, request));

    [HttpDelete("lists/{listId:guid}/items/{itemId:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteItem(Guid listId, Guid itemId)
    {
        await Mediator.Send(new DeleteListItemCommand(listId, itemId));
        return NoContent();
    }
}
