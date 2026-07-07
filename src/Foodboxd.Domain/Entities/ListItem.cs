using Foodboxd.Domain.Enums;

namespace Foodboxd.Domain.Entities;

public class ListItem
{
    public Guid Id { get; set; }
    public Guid ListId { get; set; }
    public ListItemType ItemType { get; set; }
    public Guid? RestaurantId { get; set; }
    public Guid? MenuItemId { get; set; }
    public int SortOrder { get; set; }
    public string? Note { get; set; }
    public DateTimeOffset AddedAt { get; set; }

    public UserList List { get; set; } = null!;
    public Restaurant? Restaurant { get; set; }
    public MenuItem? MenuItem { get; set; }
}
