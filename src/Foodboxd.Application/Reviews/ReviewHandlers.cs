using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Common.Models;
using Foodboxd.Application.Reviews.Commands;
using Foodboxd.Application.Reviews.Dtos;
using Foodboxd.Application.Reviews.Queries;
using Foodboxd.Domain.Common;
using Foodboxd.Domain.Entities;
using DomainTag = Foodboxd.Domain.Entities.Tag;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Application.Reviews;

public class GetMyReviewsQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<GetMyReviewsQuery, PagedResult<ReviewDto>>
{
    public async Task<PagedResult<ReviewDto>> Handle(GetMyReviewsQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        return await ReviewQueryHelper.QueryReviewsAsync(
            db, request.Filter, currentUser.UserId.Value, cancellationToken);
    }
}

public class GetReviewByIdQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetReviewByIdQuery, ReviewDto>
{
    public async Task<ReviewDto> Handle(GetReviewByIdQuery request, CancellationToken cancellationToken)
    {
        var exists = await db.Reviews.AsNoTracking().AnyAsync(r => r.Id == request.Id, cancellationToken);
        if (!exists)
            throw new NotFoundException("Review not found.");

        return await ReviewQueryHelper.MapReviewAsync(db, request.Id, cancellationToken);
    }
}

public class GetMenuItemReviewsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetMenuItemReviewsQuery, PagedResult<ReviewDto>>
{
    public Task<PagedResult<ReviewDto>> Handle(GetMenuItemReviewsQuery request, CancellationToken cancellationToken) =>
        ReviewQueryHelper.QueryReviewsAsync(
            db,
            new ReviewFilterQuery(
                null,
                null,
                null,
                null,
                request.MenuItemId,
                null,
                null,
                Page: request.Page,
                PageSize: request.PageSize),
            userId: null,
            cancellationToken);
}

public class CreateReviewCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser,
    ITextNormalizer normalizer,
    IRatingCalculator ratingCalculator)
    : IRequestHandler<CreateReviewCommand, ReviewDto>
{
    public async Task<ReviewDto> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        if (!Rating.IsValid(request.Request.Rating))
            throw new AppException("Rating must be between 0.5 and 5.0 in 0.5 steps.", "invalid_rating");

        var menuItem = await db.MenuItems
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == request.Request.MenuItemId, cancellationToken)
            ?? throw new NotFoundException("Menu item not found.");

        var duplicate = await db.Reviews.AnyAsync(
            r => r.UserId == currentUser.UserId &&
                 r.MenuItemId == request.Request.MenuItemId &&
                 r.ConsumedOn == request.Request.ConsumedOn,
            cancellationToken);

        if (duplicate)
            throw new ConflictException("You already logged this menu item on this date.");

        var now = DateTimeOffset.UtcNow;
        var review = new Review
        {
            Id = Guid.NewGuid(),
            UserId = currentUser.UserId.Value,
            MenuItemId = menuItem.Id,
            RestaurantId = menuItem.RestaurantId,
            Rating = request.Request.Rating,
            ConsumedOn = request.Request.ConsumedOn,
            Body = request.Request.Body,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.Reviews.Add(review);
        await ReviewTagHelper.AssignTagsAsync(db, normalizer, review, currentUser.UserId.Value, request.Request.TagNames, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await ratingCalculator.RecalculateMenuItemRatingAsync(menuItem.Id, cancellationToken);

        return await ReviewQueryHelper.MapReviewAsync(db, review.Id, cancellationToken);
    }
}

public class UpdateReviewCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser,
    ITextNormalizer normalizer,
    IRatingCalculator ratingCalculator)
    : IRequestHandler<UpdateReviewCommand, ReviewDto>
{
    public async Task<ReviewDto> Handle(UpdateReviewCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        if (!Rating.IsValid(request.Request.Rating))
            throw new AppException("Rating must be between 0.5 and 5.0 in 0.5 steps.", "invalid_rating");

        var review = await db.Reviews
            .Include(r => r.Tags)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Review not found.");

        if (review.UserId != currentUser.UserId)
            throw new ForbiddenException("You can only edit your own reviews.");

        var duplicate = await db.Reviews.AnyAsync(
            r => r.UserId == currentUser.UserId &&
                 r.MenuItemId == review.MenuItemId &&
                 r.ConsumedOn == request.Request.ConsumedOn &&
                 r.Id != review.Id,
            cancellationToken);

        if (duplicate)
            throw new ConflictException("You already logged this menu item on this date.");

        review.Rating = request.Request.Rating;
        review.ConsumedOn = request.Request.ConsumedOn;
        review.Body = request.Request.Body;
        review.UpdatedAt = DateTimeOffset.UtcNow;

        db.ReviewTags.RemoveRange(review.Tags);
        review.Tags.Clear();
        await ReviewTagHelper.AssignTagsAsync(db, normalizer, review, currentUser.UserId.Value, request.Request.TagNames, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
        await ratingCalculator.RecalculateMenuItemRatingAsync(review.MenuItemId, cancellationToken);

        return await ReviewQueryHelper.MapReviewAsync(db, review.Id, cancellationToken);
    }
}

public class DeleteReviewCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser,
    IRatingCalculator ratingCalculator)
    : IRequestHandler<DeleteReviewCommand, Unit>
{
    public async Task<Unit> Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var review = await db.Reviews.FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Review not found.");

        if (review.UserId != currentUser.UserId)
            throw new ForbiddenException("You can only delete your own reviews.");

        var menuItemId = review.MenuItemId;
        db.Reviews.Remove(review);
        await db.SaveChangesAsync(cancellationToken);
        await ratingCalculator.RecalculateMenuItemRatingAsync(menuItemId, cancellationToken);

        return Unit.Value;
    }
}

internal static class ReviewQueryHelper
{
    public static async Task<PagedResult<ReviewDto>> QueryReviewsAsync(
        IApplicationDbContext db,
        ReviewFilterQuery filter,
        Guid? userId,
        CancellationToken cancellationToken)
    {
        var pagination = new PaginationRequest(filter.Page, filter.PageSize);
        var query = db.Reviews.AsNoTracking();

        if (userId.HasValue)
            query = query.Where(r => r.UserId == userId.Value);

        if (filter.TagId.HasValue)
        {
            var taggedReviewIds = db.ReviewTags
                .Where(rt => rt.TagId == filter.TagId.Value)
                .Select(rt => rt.ReviewId);
            query = query.Where(r => taggedReviewIds.Contains(r.Id));
        }

        if (filter.MinRating.HasValue)
            query = query.Where(r => r.Rating >= filter.MinRating.Value);
        if (filter.MaxRating.HasValue)
            query = query.Where(r => r.Rating <= filter.MaxRating.Value);
        if (filter.RestaurantId.HasValue)
            query = query.Where(r => r.RestaurantId == filter.RestaurantId.Value);
        if (filter.MenuItemId.HasValue)
            query = query.Where(r => r.MenuItemId == filter.MenuItemId.Value);
        if (filter.From.HasValue)
            query = query.Where(r => r.ConsumedOn >= filter.From.Value);
        if (filter.To.HasValue)
            query = query.Where(r => r.ConsumedOn <= filter.To.Value);

        query = filter.Sort switch
        {
            "rating" => query.OrderBy(r => r.Rating),
            "-rating" => query.OrderByDescending(r => r.Rating),
            "consumedOn" => query.OrderBy(r => r.ConsumedOn),
            "-consumedOn" => query.OrderByDescending(r => r.ConsumedOn),
            "createdAt" => query.OrderBy(r => r.CreatedAt),
            _ => query.OrderByDescending(r => r.CreatedAt)
        };

        var total = await query.CountAsync(cancellationToken);
        var page = pagination.NormalizedPage;
        var pageSize = pagination.NormalizedPageSize;

        var reviewIds = await query
            .Select(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        if (reviewIds.Count == 0)
            return new PagedResult<ReviewDto>([], page, pageSize, total);

        var reviews = await db.Reviews
            .AsNoTracking()
            .Where(r => reviewIds.Contains(r.Id))
            .Include(r => r.User)
            .Include(r => r.MenuItem)
            .Include(r => r.Restaurant)
            .Include(r => r.Tags)
            .ThenInclude(rt => rt.Tag)
            .ToListAsync(cancellationToken);

        var order = reviewIds.Select((id, index) => (id, index)).ToDictionary(x => x.id, x => x.index);
        var items = reviews
            .OrderBy(r => order[r.Id])
            .Select(ToDto)
            .ToList();
        return new PagedResult<ReviewDto>(items, pagination.NormalizedPage, pagination.NormalizedPageSize, total);
    }

    public static ReviewDto ToDto(Review review) =>
        new(
            review.Id,
            review.UserId,
            review.User.Username,
            review.MenuItemId,
            review.MenuItem.Name,
            review.MenuItem.ImageUrl,
            review.RestaurantId,
            review.Restaurant.Name,
            review.Restaurant.LogoImageUrl ?? review.Restaurant.CoverImageUrl,
            review.Rating,
            review.ConsumedOn,
            review.Body,
            review.Tags.Select(t => t.Tag.Name).ToList(),
            review.CreatedAt,
            review.UpdatedAt);

    public static async Task<ReviewDto> MapReviewAsync(
        IApplicationDbContext db,
        Guid reviewId,
        CancellationToken cancellationToken)
    {
        var review = await db.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.MenuItem)
            .Include(r => r.Restaurant)
            .Include(r => r.Tags)
            .ThenInclude(rt => rt.Tag)
            .FirstAsync(r => r.Id == reviewId, cancellationToken);

        return ToDto(review);
    }
}

internal static class ReviewTagHelper
{
    public static async Task AssignTagsAsync(
        IApplicationDbContext db,
        ITextNormalizer normalizer,
        Review review,
        Guid userId,
        IReadOnlyList<string>? tagNames,
        CancellationToken cancellationToken)
    {
        if (tagNames is null || tagNames.Count == 0) return;

        foreach (var rawName in tagNames.Where(n => !string.IsNullOrWhiteSpace(n)).Take(20))
        {
            var name = rawName.Trim();
            if (name.Length < 2 || name.Length > 50) continue;

            var normalized = normalizer.Normalize(name);
            var tag = await db.Tags.FirstOrDefaultAsync(
                t => t.UserId == userId && t.NormalizedName == normalized,
                cancellationToken);

            if (tag is null)
            {
                tag = new DomainTag
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Name = name,
                    NormalizedName = normalized
                };
                db.Tags.Add(tag);
            }

            db.ReviewTags.Add(new ReviewTag { ReviewId = review.Id, TagId = tag.Id });
        }
    }
}
