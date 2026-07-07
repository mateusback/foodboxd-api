using Foodboxd.Application.Common.Models;
using Foodboxd.Application.Lists;
using Foodboxd.Application.Lists.Queries;
using Foodboxd.Application.Profiles.Dtos;
using Foodboxd.Application.Profiles.Queries;
using Foodboxd.Application.Reviews.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Foodboxd.Api.Controllers;

[AllowAnonymous]
[Route("api/v1/users")]
public class UsersController : ApiControllerBase
{
    [HttpGet("{username}")]
    public Task<PublicProfileDto> GetProfile(string username) =>
        Mediator.Send(new GetPublicProfileQuery(username));

    [HttpGet("{username}/reviews")]
    public Task<PagedResult<ReviewDto>> GetReviews(
        string username,
        [FromQuery] ReviewFilterQuery filter) =>
        Mediator.Send(new GetUserReviewsQuery(username, filter));

    [HttpGet("{username}/lists")]
    public Task<IReadOnlyList<UserListDto>> GetLists(string username) =>
        Mediator.Send(new GetUserPublicListsQuery(username));

    [HttpGet("{username}/activity")]
    public Task<PagedResult<ActivityDto>> GetActivity(
        string username,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20) =>
        Mediator.Send(new GetUserActivityQuery(username, page, pageSize));

    [HttpGet("{username}/favorites/restaurants")]
    public Task<IReadOnlyList<FavoriteRestaurantDto>> GetFavoriteRestaurants(string username) =>
        Mediator.Send(new GetUserFavoriteRestaurantsQuery(username));

    [HttpGet("{username}/favorites/menu-items")]
    public Task<IReadOnlyList<FavoriteMenuItemDto>> GetFavoriteMenuItems(string username) =>
        Mediator.Send(new GetUserFavoriteMenuItemsQuery(username));
}
