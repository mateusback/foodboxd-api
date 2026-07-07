using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Application.Catalog;

internal static class CatalogAuthorization
{
    public static async Task EnsureCanManageRestaurantsAsync(
        IApplicationDbContext db,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var allowed = await db.UserProfiles
            .AsNoTracking()
            .AnyAsync(p => p.UserId == userId && p.CanManageRestaurants, cancellationToken);

        if (!allowed)
            throw new ForbiddenException("You do not have permission to manage restaurants.");
    }
}
