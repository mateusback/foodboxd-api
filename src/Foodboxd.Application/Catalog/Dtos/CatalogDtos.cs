namespace Foodboxd.Application.Catalog.Dtos;

public record RestaurantDto(
    Guid Id,
    string Name,
    string? Description,
    string? Address,
    string? City,
    string? State,
    string Country,
    string? ImageUrl,
    string? CoverImageUrl,
    string? LogoImageUrl,
    decimal AverageRating,
    int ReviewCount,
    DateTimeOffset CreatedAt);

public record RestaurantDetailDto(
    Guid Id,
    string Name,
    string? Description,
    string? Address,
    string? City,
    string? State,
    string Country,
    string? ImageUrl,
    string? CoverImageUrl,
    string? CoverImagePosition,
    string? LogoImageUrl,
    DateTimeOffset CreatedAt,
    IReadOnlyList<MenuItemSummaryDto> MenuItems);

public record UpdateCoverPositionRequest(int PositionX, int PositionY);

public record MenuItemSummaryDto(
    Guid Id,
    string Name,
    string? ImageUrl,
    decimal AverageRating,
    int ReviewCount);

public record MenuItemDto(
    Guid Id,
    Guid RestaurantId,
    string Name,
    string? Description,
    string? ImageUrl,
    decimal AverageRating,
    int ReviewCount,
    IReadOnlyList<string> Categories,
    DateTimeOffset CreatedAt);

public record FoodCategoryDto(Guid Id, string Name);

public record CreateRestaurantRequest(
    string Name,
    string? Description,
    string? Address,
    string? City,
    string? State,
    string Country = "BR",
    string? ImageUrl = null);

public record UpdateRestaurantRequest(
    string Name,
    string? Description,
    string? Address,
    string? City,
    string? State,
    string Country,
    string? ImageUrl);

public record CreateMenuItemRequest(
    string Name,
    string? Description,
    string? ImageUrl,
    IReadOnlyList<Guid>? CategoryIds);

public record UpdateMenuItemRequest(
    string Name,
    string? Description,
    string? ImageUrl,
    IReadOnlyList<Guid>? CategoryIds);

public record RestaurantSearchQuery(
    string? Q,
    string? City,
    string? Country,
    string Sort = "name",
    int Page = 1,
    int PageSize = 20);
