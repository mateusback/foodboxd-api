using MediatR;

namespace Foodboxd.Application.Lists.Queries;

public record GetMyListsQuery : IRequest<IReadOnlyList<UserListDto>>;
public record GetListByIdQuery(Guid Id) : IRequest<UserListDetailDto>;
