namespace Foodboxd.Application.Reviews.Dtos;

public record ReviewDto(
    Guid Id,
    Guid UserId,
    string Username,
    Guid MenuItemId,
    string MenuItemName,
    string? MenuItemImageUrl,
    Guid RestaurantId,
    string RestaurantName,
    string? RestaurantLogoImageUrl,
    decimal Rating,
    DateOnly ConsumedOn,
    string? Body,
    IReadOnlyList<string> Tags,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public record CreateReviewRequest(
    Guid MenuItemId,
    decimal Rating,
    DateOnly ConsumedOn,
    string? Body,
    IReadOnlyList<string>? TagNames);

public record UpdateReviewRequest(
    decimal Rating,
    DateOnly ConsumedOn,
    string? Body,
    IReadOnlyList<string>? TagNames);

public record ReviewFilterQuery(
    Guid? TagId,
    decimal? MinRating,
    decimal? MaxRating,
    Guid? RestaurantId,
    Guid? MenuItemId,
    DateOnly? From,
    DateOnly? To,
    string Sort = "-createdAt",
    int Page = 1,
    int PageSize = 20);
