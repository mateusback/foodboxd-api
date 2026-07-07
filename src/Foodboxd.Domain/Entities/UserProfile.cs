namespace Foodboxd.Domain.Entities;

public class UserProfile
{
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public bool CanManageRestaurants { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<Tag> Tags { get; set; } = [];
    public ICollection<UserList> Lists { get; set; } = [];
    public ICollection<UserFavoriteRestaurant> FavoriteRestaurants { get; set; } = [];
    public ICollection<UserFavoriteMenuItem> FavoriteMenuItems { get; set; } = [];
    public ICollection<UserFollow> Followers { get; set; } = [];
    public ICollection<UserFollow> Following { get; set; } = [];
}
