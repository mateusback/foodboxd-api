using Foodboxd.Application.Identity.Commands;
using Foodboxd.Application.Identity.Dtos;
using Foodboxd.Application.Profiles.Commands;
using Foodboxd.Application.Profiles.Dtos;
using Foodboxd.Application.Profiles.Queries;
using Foodboxd.Application.Social;
using Foodboxd.Application.Social.Commands;
using Foodboxd.Application.Social.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Foodboxd.Api.Controllers;

[Authorize]
[Route("api/v1/me")]
public class MeController : ApiControllerBase
{
    [HttpPatch("profile")]
    public Task<UserMeDto> UpdateProfile([FromBody] UpdateProfileRequest request) =>
        Mediator.Send(new UpdateProfileCommand(request));

    [HttpPut("favorites/restaurants")]
    public Task<IReadOnlyList<FavoriteRestaurantDto>> SyncFavoriteRestaurants([FromBody] SyncFavoritesRequest request) =>
        Mediator.Send(new SyncFavoriteRestaurantsCommand(request.Ids));

    [HttpPut("favorites/menu-items")]
    public Task<IReadOnlyList<FavoriteMenuItemDto>> SyncFavoriteMenuItems([FromBody] SyncFavoritesRequest request) =>
        Mediator.Send(new SyncFavoriteMenuItemsCommand(request.Ids));

    [HttpGet("feed/friends-activity")]
    public Task<IReadOnlyList<FriendActivityDto>> GetFriendsActivity([FromQuery] int limit = 20) =>
        Mediator.Send(new GetFriendsActivityFeedQuery(limit));

    [HttpPost("following/{username}")]
    public Task<FollowCountsDto> Follow(string username) =>
        Mediator.Send(new FollowUserCommand(username));

    [HttpDelete("following/{username}")]
    public Task<FollowCountsDto> Unfollow(string username) =>
        Mediator.Send(new UnfollowUserCommand(username));
}
