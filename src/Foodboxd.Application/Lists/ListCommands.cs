using MediatR;

namespace Foodboxd.Application.Lists.Commands;

public record CreateListCommand(CreateListRequest Request) : IRequest<UserListDto>;
public record UpdateListCommand(Guid Id, UpdateListRequest Request) : IRequest<UserListDto>;
public record DeleteListCommand(Guid Id) : IRequest<Unit>;
public record AddListItemCommand(Guid ListId, AddListItemRequest Request) : IRequest<ListItemDto>;
public record UpdateListItemCommand(Guid ListId, Guid ItemId, UpdateListItemRequest Request) : IRequest<ListItemDto>;
public record DeleteListItemCommand(Guid ListId, Guid ItemId) : IRequest<Unit>;
