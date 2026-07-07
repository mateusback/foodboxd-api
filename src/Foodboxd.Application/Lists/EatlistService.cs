using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Domain.Entities;
using Foodboxd.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Application.Lists;

public static class EatlistDefaults
{
    public const string Name = "Eatlist";
    public const string Description = "Restaurantes e pratos que você quer experimentar.";
}

internal static class EatlistService
{
    public static async Task<UserList> GetOrCreateEatlistAsync(
        IApplicationDbContext db,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var eatlist = await db.UserLists
            .Include(l => l.Items)
            .FirstOrDefaultAsync(l => l.UserId == userId && l.IsEatlist, cancellationToken);

        if (eatlist is not null)
            return eatlist;

        var now = DateTimeOffset.UtcNow;
        eatlist = new UserList
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = EatlistDefaults.Name,
            Description = EatlistDefaults.Description,
            Visibility = Visibility.Private,
            IsEatlist = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.UserLists.Add(eatlist);
        await db.SaveChangesAsync(cancellationToken);
        return eatlist;
    }
}
