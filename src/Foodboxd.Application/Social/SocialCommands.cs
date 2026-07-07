using MediatR;

namespace Foodboxd.Application.Social.Commands;

public record FollowUserCommand(string Username) : IRequest<FollowCountsDto>;
public record UnfollowUserCommand(string Username) : IRequest<FollowCountsDto>;
