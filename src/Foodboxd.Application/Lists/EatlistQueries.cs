using MediatR;

namespace Foodboxd.Application.Lists.Queries;

public record GetMyEatlistQuery : IRequest<UserListDetailDto>;

public record GetEatlistRestaurantMembershipQuery(Guid RestaurantId)
    : IRequest<EatlistRestaurantMembershipDto>;
