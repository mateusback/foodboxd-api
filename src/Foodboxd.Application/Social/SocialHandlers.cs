using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Reviews;
using Foodboxd.Application.Social.Commands;
using Foodboxd.Application.Social.Queries;
using Foodboxd.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Application.Social;

public class GetFriendsActivityFeedQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<GetFriendsActivityFeedQuery, IReadOnlyList<FriendActivityDto>>
{
    public async Task<IReadOnlyList<FriendActivityDto>> Handle(
        GetFriendsActivityFeedQuery request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var followingIds = await db.UserFollows
            .AsNoTracking()
            .Where(f => f.FollowerId == currentUser.UserId)
            .Select(f => f.FollowingId)
            .ToListAsync(cancellationToken);

        if (followingIds.Count == 0)
            return [];

        var limit = Math.Clamp(request.Limit, 1, 50);

        var latestReviewIds = await db.Reviews
            .AsNoTracking()
            .Where(r => followingIds.Contains(r.UserId))
            .GroupBy(r => r.UserId)
            .Select(g => g.OrderByDescending(r => r.CreatedAt).Select(r => r.Id).First())
            .Take(limit)
            .ToListAsync(cancellationToken);

        if (latestReviewIds.Count == 0)
            return [];

        var reviews = await db.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.MenuItem)
            .Include(r => r.Restaurant)
            .Include(r => r.Tags)
            .ThenInclude(rt => rt.Tag)
            .Where(r => latestReviewIds.Contains(r.Id))
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

        return reviews
            .Select(r => new FriendActivityDto(
                r.User.Username,
                r.User.DisplayName,
                r.User.AvatarUrl,
                ReviewQueryHelper.ToDto(r)))
            .ToList();
    }
}

public class FollowUserCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<FollowUserCommand, FollowCountsDto>
{
    public async Task<FollowCountsDto> Handle(FollowUserCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var target = await db.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Username == request.Username.ToLower(), cancellationToken)
            ?? throw new NotFoundException("User not found.");

        if (target.UserId == currentUser.UserId)
            throw new AppException("You cannot follow yourself.", "cannot_follow_self");

        var exists = await db.UserFollows.AnyAsync(
            f => f.FollowerId == currentUser.UserId && f.FollowingId == target.UserId,
            cancellationToken);

        if (!exists)
        {
            db.UserFollows.Add(new UserFollow
            {
                FollowerId = currentUser.UserId.Value,
                FollowingId = target.UserId,
                CreatedAt = DateTimeOffset.UtcNow
            });
            await db.SaveChangesAsync(cancellationToken);
        }

        return await FollowCountsHelper.GetCountsAsync(db, target.UserId, cancellationToken);
    }
}

public class UnfollowUserCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<UnfollowUserCommand, FollowCountsDto>
{
    public async Task<FollowCountsDto> Handle(UnfollowUserCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var target = await db.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Username == request.Username.ToLower(), cancellationToken)
            ?? throw new NotFoundException("User not found.");

        var follow = await db.UserFollows.FirstOrDefaultAsync(
            f => f.FollowerId == currentUser.UserId && f.FollowingId == target.UserId,
            cancellationToken);

        if (follow is not null)
        {
            db.UserFollows.Remove(follow);
            await db.SaveChangesAsync(cancellationToken);
        }

        return await FollowCountsHelper.GetCountsAsync(db, target.UserId, cancellationToken);
    }
}

internal static class FollowCountsHelper
{
    public static async Task<FollowCountsDto> GetCountsAsync(
        IApplicationDbContext db,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var followerCount = await db.UserFollows.CountAsync(f => f.FollowingId == userId, cancellationToken);
        var followingCount = await db.UserFollows.CountAsync(f => f.FollowerId == userId, cancellationToken);
        return new FollowCountsDto(followerCount, followingCount);
    }
}
