using MediatR;

namespace Foodboxd.Application.Lists.Commands;

public record ToggleEatlistItemCommand(AddListItemRequest Request) : IRequest<EatlistItemStateDto>;
