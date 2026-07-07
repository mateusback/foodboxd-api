using Foodboxd.Application.Common.Models;
using Foodboxd.Application.Lists;
using Foodboxd.Application.Profiles.Dtos;
using Foodboxd.Application.Reviews.Dtos;
using MediatR;

namespace Foodboxd.Application.Profiles.Queries;

public record GetPublicProfileQuery(string Username) : IRequest<PublicProfileDto>;
public record GetUserReviewsQuery(string Username, ReviewFilterQuery Filter) : IRequest<PagedResult<ReviewDto>>;
public record GetUserPublicListsQuery(string Username) : IRequest<IReadOnlyList<UserListDto>>;
public record GetUserActivityQuery(string Username, int Page = 1, int PageSize = 20) : IRequest<PagedResult<ActivityDto>>;
public record GetUserFavoriteRestaurantsQuery(string Username) : IRequest<IReadOnlyList<FavoriteRestaurantDto>>;
public record GetUserFavoriteMenuItemsQuery(string Username) : IRequest<IReadOnlyList<FavoriteMenuItemDto>>;
