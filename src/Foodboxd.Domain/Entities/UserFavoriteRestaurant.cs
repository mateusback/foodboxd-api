namespace Foodboxd.Domain.Entities;

public class UserFavoriteRestaurant
{
    public Guid UserId { get; set; }
    public Guid RestaurantId { get; set; }
    public int SortOrder { get; set; }

    public UserProfile User { get; set; } = null!;
    public Restaurant Restaurant { get; set; } = null!;
}
