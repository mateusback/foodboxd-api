using Foodboxd.Application.Reviews.Dtos;

namespace Foodboxd.Application.Social;

public record FriendActivityDto(
    string Username,
    string DisplayName,
    string? AvatarUrl,
    ReviewDto Review);

public record FollowCountsDto(int FollowerCount, int FollowingCount);
