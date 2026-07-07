namespace Foodboxd.Domain.Entities;

public class FoodCategory
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<MenuItemCategory> MenuItems { get; set; } = [];
}
