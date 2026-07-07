using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Lists.Commands;
using Foodboxd.Application.Lists.Queries;
using Foodboxd.Domain.Entities;
using Foodboxd.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ListItemEntity = Foodboxd.Domain.Entities.ListItem;

namespace Foodboxd.Application.Lists;

public class GetMyListsQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<GetMyListsQuery, IReadOnlyList<UserListDto>>
{
    public async Task<IReadOnlyList<UserListDto>> Handle(GetMyListsQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        return await db.UserLists
            .AsNoTracking()
            .Where(l => l.UserId == currentUser.UserId && !l.IsEatlist)
            .OrderByDescending(l => l.UpdatedAt)
            .Select(l => new UserListDto(
                l.Id, l.Name, l.Description, l.Visibility, l.IsEatlist, l.Items.Count, l.CreatedAt, l.UpdatedAt))
            .ToListAsync(cancellationToken);
    }
}

public class GetListByIdQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<GetListByIdQuery, UserListDetailDto>
{
    public async Task<UserListDetailDto> Handle(GetListByIdQuery request, CancellationToken cancellationToken)
    {
        var list = await db.UserLists
            .AsNoTracking()
            .Include(l => l.User)
            .Include(l => l.Items).ThenInclude(i => i.Restaurant)
            .Include(l => l.Items).ThenInclude(i => i.MenuItem!).ThenInclude(m => m.Restaurant)
            .FirstOrDefaultAsync(l => l.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("List not found.");

        if (list.Visibility == Visibility.Private &&
            (currentUser.UserId is null || list.UserId != currentUser.UserId))
            throw new ForbiddenException("This list is private.");

        return ListMapper.ToDetail(list);
    }
}

public class CreateListCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<CreateListCommand, UserListDto>
{
    public async Task<UserListDto> Handle(CreateListCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var now = DateTimeOffset.UtcNow;
        var list = new UserList
        {
            Id = Guid.NewGuid(),
            UserId = currentUser.UserId.Value,
            Name = request.Request.Name.Trim(),
            Description = request.Request.Description,
            Visibility = request.Request.Visibility,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.UserLists.Add(list);
        await db.SaveChangesAsync(cancellationToken);

        return new UserListDto(list.Id, list.Name, list.Description, list.Visibility, list.IsEatlist, 0, list.CreatedAt, list.UpdatedAt);
    }
}

public class UpdateListCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<UpdateListCommand, UserListDto>
{
    public async Task<UserListDto> Handle(UpdateListCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var list = await db.UserLists
            .Include(l => l.Items)
            .FirstOrDefaultAsync(l => l.Id == request.Id && l.UserId == currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("List not found.");

        if (list.IsEatlist)
            throw new AppException("A eatlist padrão não pode ser editada.", "eatlist_readonly");

        list.Name = request.Request.Name.Trim();
        list.Description = request.Request.Description;
        list.Visibility = request.Request.Visibility;
        list.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return new UserListDto(list.Id, list.Name, list.Description, list.Visibility, list.IsEatlist, list.Items.Count, list.CreatedAt, list.UpdatedAt);
    }
}

public class DeleteListCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<DeleteListCommand, Unit>
{
    public async Task<Unit> Handle(DeleteListCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var list = await db.UserLists
            .Include(l => l.Items)
            .FirstOrDefaultAsync(l => l.Id == request.Id && l.UserId == currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("List not found.");

        if (list.IsEatlist)
            throw new AppException("A eatlist padrão não pode ser excluída.", "eatlist_readonly");

        db.ListItems.RemoveRange(list.Items);
        db.UserLists.Remove(list);
        await db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

public class AddListItemCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<AddListItemCommand, ListItemDto>
{
    public async Task<ListItemDto> Handle(AddListItemCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var list = await db.UserLists
            .Include(l => l.Items)
            .FirstOrDefaultAsync(l => l.Id == request.ListId && l.UserId == currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("List not found.");

        var item = await ListItemFactory.CreateAsync(db, request.Request, cancellationToken);

        if (list.Items.Any(i =>
                i.ItemType == item.ItemType &&
                ((item.RestaurantId.HasValue && i.RestaurantId == item.RestaurantId) ||
                 (item.MenuItemId.HasValue && i.MenuItemId == item.MenuItemId))))
            throw new ConflictException("Item already exists in this list.");

        item.ListId = list.Id;
        item.SortOrder = request.Request.SortOrder ?? (list.Items.Count == 0 ? 0 : list.Items.Max(i => i.SortOrder) + 1);
        item.AddedAt = DateTimeOffset.UtcNow;

        db.ListItems.Add(item);
        list.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        item = await db.ListItems
            .AsNoTracking()
            .Include(i => i.Restaurant)
            .Include(i => i.MenuItem)
            .FirstAsync(i => i.Id == item.Id, cancellationToken);

        return ListMapper.ToItemDto(item);
    }
}

public class UpdateListItemCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<UpdateListItemCommand, ListItemDto>
{
    public async Task<ListItemDto> Handle(UpdateListItemCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var item = await db.ListItems
            .Include(i => i.List)
            .Include(i => i.Restaurant)
            .Include(i => i.MenuItem)
            .FirstOrDefaultAsync(i => i.Id == request.ItemId && i.ListId == request.ListId, cancellationToken)
            ?? throw new NotFoundException("List item not found.");

        if (item.List.UserId != currentUser.UserId)
            throw new ForbiddenException("You can only edit your own lists.");

        item.SortOrder = request.Request.SortOrder;
        item.Note = request.Request.Note;
        item.List.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        return ListMapper.ToItemDto(item);
    }
}

public class DeleteListItemCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<DeleteListItemCommand, Unit>
{
    public async Task<Unit> Handle(DeleteListItemCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var item = await db.ListItems
            .Include(i => i.List)
            .FirstOrDefaultAsync(i => i.Id == request.ItemId && i.ListId == request.ListId, cancellationToken)
            ?? throw new NotFoundException("List item not found.");

        if (item.List.UserId != currentUser.UserId)
            throw new ForbiddenException("You can only edit your own lists.");

        db.ListItems.Remove(item);
        item.List.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

internal static class ListMapper
{
    public static UserListDetailDto ToDetail(UserList list) => new(
        list.Id,
        list.UserId,
        list.User.Username,
        list.Name,
        list.Description,
        list.Visibility,
        list.IsEatlist,
        list.Items.OrderBy(i => i.SortOrder).Select(ToItemDto).ToList(),
        list.CreatedAt,
        list.UpdatedAt);

    public static ListItemDto ToItemDto(ListItemEntity item) => new(
        item.Id,
        item.ItemType,
        item.RestaurantId ?? item.MenuItem?.RestaurantId,
        item.Restaurant?.Name ?? item.MenuItem?.Restaurant?.Name,
        item.MenuItemId,
        item.MenuItem?.Name,
        item.SortOrder,
        item.Note,
        item.AddedAt);
}

internal static class ListItemFactory
{
    public static async Task<ListItemEntity> CreateAsync(
        IApplicationDbContext db,
        AddListItemRequest request,
        CancellationToken cancellationToken)
    {
        var item = new ListItemEntity { Id = Guid.NewGuid() };

        switch (request.ItemType)
        {
            case ListItemType.Restaurant:
                if (!await db.Restaurants.AnyAsync(r => r.Id == request.TargetId, cancellationToken))
                    throw new NotFoundException("Restaurant not found.");
                item.ItemType = ListItemType.Restaurant;
                item.RestaurantId = request.TargetId;
                break;
            case ListItemType.MenuItem:
                if (!await db.MenuItems.AnyAsync(m => m.Id == request.TargetId, cancellationToken))
                    throw new NotFoundException("Menu item not found.");
                item.ItemType = ListItemType.MenuItem;
                item.MenuItemId = request.TargetId;
                break;
            default:
                throw new AppException("Invalid list item type.", "invalid_item_type");
        }

        item.Note = request.Note;
        return item;
    }
}
