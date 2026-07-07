using MediatR;

namespace Foodboxd.Application.Social.Queries;

public record GetFriendsActivityFeedQuery(int Limit = 20) : IRequest<IReadOnlyList<FriendActivityDto>>;
