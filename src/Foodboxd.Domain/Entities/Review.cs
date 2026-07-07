namespace Foodboxd.Domain.Entities;

public class Review
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid MenuItemId { get; set; }
    public Guid RestaurantId { get; set; }
    public decimal Rating { get; set; }
    public DateOnly ConsumedOn { get; set; }
    public string? Body { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public UserProfile User { get; set; } = null!;
    public MenuItem MenuItem { get; set; } = null!;
    public Restaurant Restaurant { get; set; } = null!;
    public ICollection<ReviewTag> Tags { get; set; } = [];
}
