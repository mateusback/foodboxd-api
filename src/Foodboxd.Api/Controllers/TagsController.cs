using Foodboxd.Application.Tags;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Foodboxd.Api.Controllers;

[Authorize]
[Route("api/v1/me/tags")]
public class TagsController : ApiControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<TagDto>> GetMyTags() =>
        Mediator.Send(new GetMyTagsQuery());

    [HttpPost]
    public async Task<ActionResult<TagDto>> Create([FromBody] CreateTagRequest request)
    {
        var result = await Mediator.Send(new CreateTagCommand(request.Name));
        return Created(string.Empty, result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteTagCommand(id));
        return NoContent();
    }
}

public record CreateTagRequest(string Name);
