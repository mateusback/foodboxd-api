namespace Foodboxd.Domain.Entities;

public class MenuItemCategory
{
    public Guid MenuItemId { get; set; }
    public Guid CategoryId { get; set; }

    public MenuItem MenuItem { get; set; } = null!;
    public FoodCategory Category { get; set; } = null!;
}
