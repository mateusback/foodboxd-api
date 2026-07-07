using Foodboxd.Domain.Enums;

namespace Foodboxd.Application.Lists;

public record UserListDto(
    Guid Id,
    string Name,
    string? Description,
    Visibility Visibility,
    bool IsEatlist,
    int ItemCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public record EatlistItemStateDto(bool InEatlist, Guid? ListItemId);

public record EatlistRestaurantMembershipDto(
    bool RestaurantInEatlist,
    Guid? RestaurantListItemId,
    IReadOnlyList<EatlistMenuItemMembershipDto> MenuItems);

public record EatlistMenuItemMembershipDto(Guid MenuItemId, Guid ListItemId);

public record UserListDetailDto(
    Guid Id,
    Guid UserId,
    string Username,
    string Name,
    string? Description,
    Visibility Visibility,
    bool IsEatlist,
    IReadOnlyList<ListItemDto> Items,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public record ListItemDto(
    Guid Id,
    ListItemType ItemType,
    Guid? RestaurantId,
    string? RestaurantName,
    Guid? MenuItemId,
    string? MenuItemName,
    int SortOrder,
    string? Note,
    DateTimeOffset AddedAt);

public record CreateListRequest(string Name, string? Description, Visibility Visibility = Visibility.Private);
public record UpdateListRequest(string Name, string? Description, Visibility Visibility);
public record AddListItemRequest(ListItemType ItemType, Guid TargetId, int? SortOrder, string? Note);
public record UpdateListItemRequest(int SortOrder, string? Note);
