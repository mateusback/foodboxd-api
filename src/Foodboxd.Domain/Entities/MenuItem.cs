namespace Foodboxd.Domain.Entities;

public class MenuItem
{
    public Guid Id { get; set; }
    public Guid RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Restaurant Restaurant { get; set; } = null!;
    public ICollection<MenuItemCategory> Categories { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
