using Foodboxd.Domain.Enums;

namespace Foodboxd.Application.Profiles.Dtos;

public record PublicProfileDto(
    string Username,
    string DisplayName,
    string? Bio,
    string? AvatarUrl,
    int ReviewCount,
    int PublicListCount,
    int FollowerCount,
    int FollowingCount,
    bool? IsFollowedByViewer,
    DateTimeOffset MemberSince);

public record ActivityDto(
    ActivityType Type,
    DateTimeOffset OccurredAt,
    string Summary,
    string ReferenceId);

public record FavoriteRestaurantDto(
    Guid RestaurantId,
    string Name,
    string? City,
    string Country,
    string? CoverImageUrl,
    string? LogoImageUrl,
    int SortOrder);

public record FavoriteMenuItemDto(
    Guid MenuItemId,
    string Name,
    string RestaurantName,
    int SortOrder);

public record SyncFavoritesRequest(IReadOnlyList<Guid> Ids);
