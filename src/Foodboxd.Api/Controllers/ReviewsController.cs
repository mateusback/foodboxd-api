using Foodboxd.Application.Common.Models;
using Foodboxd.Application.Reviews.Commands;
using Foodboxd.Application.Reviews.Dtos;
using Foodboxd.Application.Reviews.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Foodboxd.Api.Controllers;

[Route("api/v1/reviews")]
public class ReviewsController : ApiControllerBase
{
    [HttpGet]
    [Authorize]
    public Task<PagedResult<ReviewDto>> GetMyReviews([FromQuery] ReviewFilterQuery filter) =>
        Mediator.Send(new GetMyReviewsQuery(filter));

    [HttpGet("{id:guid}")]
    [Authorize]
    public Task<ReviewDto> GetById(Guid id) =>
        Mediator.Send(new GetReviewByIdQuery(id));

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ReviewDto>> Create([FromBody] CreateReviewRequest request)
    {
        var result = await Mediator.Send(new CreateReviewCommand(request));
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPatch("{id:guid}")]
    [Authorize]
    public Task<ReviewDto> Update(Guid id, [FromBody] UpdateReviewRequest request) =>
        Mediator.Send(new UpdateReviewCommand(id, request));

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteReviewCommand(id));
        return NoContent();
    }
}

[Route("api/v1/menu-items/{menuItemId:guid}/reviews")]
public class MenuItemReviewsController : ApiControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public Task<PagedResult<ReviewDto>> GetReviews(
        Guid menuItemId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20) =>
        Mediator.Send(new GetMenuItemReviewsQuery(menuItemId, page, pageSize));
}
