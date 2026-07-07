using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Lists.Commands;
using Foodboxd.Application.Lists.Queries;
using Foodboxd.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ListItemEntity = Foodboxd.Domain.Entities.ListItem;

namespace Foodboxd.Application.Lists;

public class GetMyEatlistQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<GetMyEatlistQuery, UserListDetailDto>
{
    public async Task<UserListDetailDto> Handle(GetMyEatlistQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var eatlist = await EatlistService.GetOrCreateEatlistAsync(db, currentUser.UserId.Value, cancellationToken);

        eatlist = await db.UserLists
            .AsNoTracking()
            .Include(l => l.User)
            .Include(l => l.Items).ThenInclude(i => i.Restaurant)
            .Include(l => l.Items).ThenInclude(i => i.MenuItem!).ThenInclude(m => m.Restaurant)
            .FirstAsync(l => l.Id == eatlist.Id, cancellationToken);

        return ListMapper.ToDetail(eatlist);
    }
}

public class GetEatlistRestaurantMembershipQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<GetEatlistRestaurantMembershipQuery, EatlistRestaurantMembershipDto>
{
    public async Task<EatlistRestaurantMembershipDto> Handle(
        GetEatlistRestaurantMembershipQuery request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var eatlist = await db.UserLists
            .AsNoTracking()
            .Include(l => l.Items)
            .ThenInclude(i => i.MenuItem)
            .FirstOrDefaultAsync(l => l.UserId == currentUser.UserId && l.IsEatlist, cancellationToken);

        if (eatlist is null)
            return new EatlistRestaurantMembershipDto(false, null, []);

        var restaurantItem = eatlist.Items.FirstOrDefault(i => i.RestaurantId == request.RestaurantId);
        var menuItems = eatlist.Items
            .Where(i => i.MenuItemId.HasValue && i.MenuItem!.RestaurantId == request.RestaurantId)
            .Select(i => new EatlistMenuItemMembershipDto(i.MenuItemId!.Value, i.Id))
            .ToList();

        return new EatlistRestaurantMembershipDto(
            restaurantItem is not null,
            restaurantItem?.Id,
            menuItems);
    }
}

public class ToggleEatlistItemCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<ToggleEatlistItemCommand, EatlistItemStateDto>
{
    public async Task<EatlistItemStateDto> Handle(
        ToggleEatlistItemCommand request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var eatlist = await EatlistService.GetOrCreateEatlistAsync(db, currentUser.UserId.Value, cancellationToken);

        ListItemEntity? existing = request.Request.ItemType switch
        {
            ListItemType.Restaurant => eatlist.Items.FirstOrDefault(i => i.RestaurantId == request.Request.TargetId),
            ListItemType.MenuItem => eatlist.Items.FirstOrDefault(i => i.MenuItemId == request.Request.TargetId),
            _ => null
        };

        if (existing is not null)
        {
            db.ListItems.Remove(existing);
            eatlist.UpdatedAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
            return new EatlistItemStateDto(false, null);
        }

        var item = await ListItemFactory.CreateAsync(db, request.Request, cancellationToken);
        item.ListId = eatlist.Id;
        item.SortOrder = eatlist.Items.Count == 0 ? 0 : eatlist.Items.Max(i => i.SortOrder) + 1;
        item.AddedAt = DateTimeOffset.UtcNow;

        db.ListItems.Add(item);
        eatlist.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return new EatlistItemStateDto(true, item.Id);
    }
}
