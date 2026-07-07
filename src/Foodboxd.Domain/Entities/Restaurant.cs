namespace Foodboxd.Domain.Entities;

public class Restaurant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string Country { get; set; } = "BR";
    public string? ImageUrl { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? CoverImagePosition { get; set; }
    public string? LogoImageUrl { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<MenuItem> MenuItems { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
