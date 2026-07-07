namespace Foodboxd.Domain.Entities;

public class UserFavoriteMenuItem
{
    public Guid UserId { get; set; }
    public Guid MenuItemId { get; set; }
    public int SortOrder { get; set; }

    public UserProfile User { get; set; } = null!;
    public MenuItem MenuItem { get; set; } = null!;
}
