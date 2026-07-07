namespace Foodboxd.Domain.Entities;

public class UserFollow
{
    public Guid FollowerId { get; set; }
    public Guid FollowingId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public UserProfile Follower { get; set; } = null!;
    public UserProfile Following { get; set; } = null!;
}
