using Foodboxd.Domain.Enums;

namespace Foodboxd.Domain.Entities;

public class UserList
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Visibility Visibility { get; set; } = Visibility.Private;
    public bool IsEatlist { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public UserProfile User { get; set; } = null!;
    public ICollection<ListItem> Items { get; set; } = [];
}
