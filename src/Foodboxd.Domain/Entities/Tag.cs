namespace Foodboxd.Domain.Entities;

public class Tag
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;

    public UserProfile User { get; set; } = null!;
    public ICollection<ReviewTag> Reviews { get; set; } = [];
}
