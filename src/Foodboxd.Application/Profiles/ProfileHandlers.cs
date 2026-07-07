using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Common.Models;
using Foodboxd.Application.Lists;
using Foodboxd.Application.Profiles.Commands;
using Foodboxd.Application.Profiles.Dtos;
using Foodboxd.Application.Profiles.Queries;
using Foodboxd.Application.Reviews.Dtos;
using Foodboxd.Application.Reviews;
using Foodboxd.Application.Social;
using Foodboxd.Domain.Entities;
using Foodboxd.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Application.Profiles;

public class GetPublicProfileQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<GetPublicProfileQuery, PublicProfileDto>
{
    public async Task<PublicProfileDto> Handle(GetPublicProfileQuery request, CancellationToken cancellationToken)
    {
        var profile = await db.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Username == request.Username.ToLower(), cancellationToken)
            ?? throw new NotFoundException("User not found.");

        var reviewCount = await db.Reviews.CountAsync(r => r.UserId == profile.UserId, cancellationToken);
        var listCount = await db.UserLists.CountAsync(
            l => l.UserId == profile.UserId && l.Visibility == Visibility.Public,
            cancellationToken);

        var counts = await FollowCountsHelper.GetCountsAsync(db, profile.UserId, cancellationToken);

        bool? isFollowed = null;
        if (currentUser.UserId is not null && currentUser.UserId != profile.UserId)
        {
            isFollowed = await db.UserFollows.AnyAsync(
                f => f.FollowerId == currentUser.UserId && f.FollowingId == profile.UserId,
                cancellationToken);
        }

        return new PublicProfileDto(
            profile.Username,
            profile.DisplayName,
            profile.Bio,
            profile.AvatarUrl,
            reviewCount,
            listCount,
            counts.FollowerCount,
            counts.FollowingCount,
            isFollowed,
            profile.CreatedAt);
    }
}

public class GetUserReviewsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetUserReviewsQuery, PagedResult<ReviewDto>>
{
    public async Task<PagedResult<ReviewDto>> Handle(GetUserReviewsQuery request, CancellationToken cancellationToken)
    {
        var profile = await db.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Username == request.Username.ToLower(), cancellationToken)
            ?? throw new NotFoundException("User not found.");

        return await ReviewQueryHelper.QueryReviewsAsync(db, request.Filter, profile.UserId, cancellationToken);
    }
}

public class GetUserPublicListsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetUserPublicListsQuery, IReadOnlyList<UserListDto>>
{
    public async Task<IReadOnlyList<UserListDto>> Handle(GetUserPublicListsQuery request, CancellationToken cancellationToken)
    {
        var profile = await db.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Username == request.Username.ToLower(), cancellationToken)
            ?? throw new NotFoundException("User not found.");

        return await db.UserLists
            .AsNoTracking()
            .Where(l => l.UserId == profile.UserId && l.Visibility == Visibility.Public)
            .OrderByDescending(l => l.UpdatedAt)
            .Select(l => new UserListDto(
                l.Id, l.Name, l.Description, l.Visibility, l.IsEatlist, l.Items.Count, l.CreatedAt, l.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}

public class GetUserActivityQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetUserActivityQuery, PagedResult<ActivityDto>>
{
    public async Task<PagedResult<ActivityDto>> Handle(GetUserActivityQuery request, CancellationToken cancellationToken)
    {
        var profile = await db.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Username == request.Username.ToLower(), cancellationToken)
            ?? throw new NotFoundException("User not found.");

        var pagination = new PaginationRequest(request.Page, request.PageSize);
        var userId = profile.UserId;

        var reviewActivities = await db.Reviews
            .AsNoTracking()
            .Include(r => r.MenuItem)
            .Include(r => r.Restaurant)
            .Where(r => r.UserId == userId)
            .Select(r => new ActivityDto(
                ActivityType.ReviewCreated,
                r.CreatedAt,
                "Reviewed " + r.MenuItem.Name + " at " + r.Restaurant.Name,
                r.Id.ToString()))
            .ToListAsync(cancellationToken);

        var listActivities = await db.UserLists
            .AsNoTracking()
            .Where(l => l.UserId == userId && l.Visibility == Visibility.Public)
            .Select(l => new ActivityDto(
                ActivityType.ListCreated,
                l.CreatedAt,
                "Created list \"" + l.Name + "\"",
                l.Id.ToString()))
            .ToListAsync(cancellationToken);

        var restaurantActivities = await db.Restaurants
            .AsNoTracking()
            .Where(r => r.CreatedByUserId == userId)
            .Select(r => new ActivityDto(
                ActivityType.RestaurantAdded,
                r.CreatedAt,
                "Added restaurant " + r.Name,
                r.Id.ToString()))
            .ToListAsync(cancellationToken);

        var combined = reviewActivities
            .Concat(listActivities)
            .Concat(restaurantActivities)
            .OrderByDescending(a => a.OccurredAt)
            .ToList();

        var total = combined.Count;
        var items = combined
            .Skip((pagination.NormalizedPage - 1) * pagination.NormalizedPageSize)
            .Take(pagination.NormalizedPageSize)
            .ToList();

        return new PagedResult<ActivityDto>(items, pagination.NormalizedPage, pagination.NormalizedPageSize, total);
    }
}

public class GetUserFavoriteRestaurantsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetUserFavoriteRestaurantsQuery, IReadOnlyList<FavoriteRestaurantDto>>
{
    public async Task<IReadOnlyList<FavoriteRestaurantDto>> Handle(
        GetUserFavoriteRestaurantsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = await ProfileResolver.ResolveUserIdAsync(db, request.Username, cancellationToken);

        return await db.UserFavoriteRestaurants
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderBy(f => f.SortOrder)
            .Select(f => new FavoriteRestaurantDto(
                f.RestaurantId,
                f.Restaurant.Name,
                f.Restaurant.City,
                f.Restaurant.Country,
                f.Restaurant.CoverImageUrl,
                f.Restaurant.LogoImageUrl,
                f.SortOrder))
            .ToListAsync(cancellationToken);
    }
}

public class GetUserFavoriteMenuItemsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetUserFavoriteMenuItemsQuery, IReadOnlyList<FavoriteMenuItemDto>>
{
    public async Task<IReadOnlyList<FavoriteMenuItemDto>> Handle(
        GetUserFavoriteMenuItemsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = await ProfileResolver.ResolveUserIdAsync(db, request.Username, cancellationToken);

        return await db.UserFavoriteMenuItems
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderBy(f => f.SortOrder)
            .Select(f => new FavoriteMenuItemDto(
                f.MenuItemId,
                f.MenuItem.Name,
                f.MenuItem.Restaurant.Name,
                f.SortOrder))
            .ToListAsync(cancellationToken);
    }
}

public class SyncFavoriteRestaurantsCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<SyncFavoriteRestaurantsCommand, IReadOnlyList<FavoriteRestaurantDto>>
{
    public async Task<IReadOnlyList<FavoriteRestaurantDto>> Handle(
        SyncFavoriteRestaurantsCommand request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var ids = request.RestaurantIds.Distinct().ToList();
        if (ids.Count > 4)
            throw new AppException("You can select at most 4 favorite restaurants.", "max_favorite_restaurants");

        var existing = await db.UserFavoriteRestaurants
            .Where(f => f.UserId == currentUser.UserId)
            .ToListAsync(cancellationToken);

        db.UserFavoriteRestaurants.RemoveRange(existing);

        var sort = 0;
        foreach (var restaurantId in ids)
        {
            if (!await db.Restaurants.AnyAsync(r => r.Id == restaurantId, cancellationToken)) continue;
            db.UserFavoriteRestaurants.Add(new UserFavoriteRestaurant
            {
                UserId = currentUser.UserId.Value,
                RestaurantId = restaurantId,
                SortOrder = sort++
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        return await new GetUserFavoriteRestaurantsQueryHandler(db).Handle(
            new GetUserFavoriteRestaurantsQuery(
                (await db.UserProfiles.FirstAsync(p => p.UserId == currentUser.UserId, cancellationToken)).Username),
            cancellationToken);
    }
}

public class SyncFavoriteMenuItemsCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<SyncFavoriteMenuItemsCommand, IReadOnlyList<FavoriteMenuItemDto>>
{
    public async Task<IReadOnlyList<FavoriteMenuItemDto>> Handle(
        SyncFavoriteMenuItemsCommand request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var existing = await db.UserFavoriteMenuItems
            .Where(f => f.UserId == currentUser.UserId)
            .ToListAsync(cancellationToken);

        db.UserFavoriteMenuItems.RemoveRange(existing);

        var sort = 0;
        foreach (var menuItemId in request.MenuItemIds.Distinct())
        {
            if (!await db.MenuItems.AnyAsync(m => m.Id == menuItemId, cancellationToken)) continue;
            db.UserFavoriteMenuItems.Add(new UserFavoriteMenuItem
            {
                UserId = currentUser.UserId.Value,
                MenuItemId = menuItemId,
                SortOrder = sort++
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        return await new GetUserFavoriteMenuItemsQueryHandler(db).Handle(
            new GetUserFavoriteMenuItemsQuery(
                (await db.UserProfiles.FirstAsync(p => p.UserId == currentUser.UserId, cancellationToken)).Username),
            cancellationToken);
    }
}

internal static class ProfileResolver
{
    public static async Task<Guid> ResolveUserIdAsync(
        IApplicationDbContext db,
        string username,
        CancellationToken cancellationToken)
    {
        var profile = await db.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Username == username.ToLower(), cancellationToken)
            ?? throw new NotFoundException("User not found.");
        return profile.UserId;
    }
}
