using Foodboxd.Application.Lists;
using Foodboxd.Application.Lists.Commands;
using Foodboxd.Application.Lists.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Foodboxd.Api.Controllers;

[Route("api/v1")]
public class EatlistController : ApiControllerBase
{
    [HttpGet("me/eatlist")]
    [Authorize]
    public Task<UserListDetailDto> GetMyEatlist() =>
        Mediator.Send(new GetMyEatlistQuery());

    [HttpGet("me/eatlist/membership")]
    [Authorize]
    public Task<EatlistRestaurantMembershipDto> GetRestaurantMembership([FromQuery] Guid restaurantId) =>
        Mediator.Send(new GetEatlistRestaurantMembershipQuery(restaurantId));

    [HttpPost("me/eatlist/toggle")]
    [Authorize]
    public Task<EatlistItemStateDto> Toggle([FromBody] AddListItemRequest request) =>
        Mediator.Send(new ToggleEatlistItemCommand(request));
}
