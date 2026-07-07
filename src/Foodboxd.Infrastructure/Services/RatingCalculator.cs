using Foodboxd.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Infrastructure.Services;

public class RatingCalculator(IApplicationDbContext db) : IRatingCalculator
{
    public async Task RecalculateMenuItemRatingAsync(Guid menuItemId, CancellationToken cancellationToken = default)
    {
        var menuItem = await db.MenuItems.FirstOrDefaultAsync(m => m.Id == menuItemId, cancellationToken);
        if (menuItem is null) return;

        var ratings = await db.Reviews
            .Where(r => r.MenuItemId == menuItemId)
            .Select(r => r.Rating)
            .ToListAsync(cancellationToken);

        menuItem.ReviewCount = ratings.Count;
        menuItem.AverageRating = ratings.Count == 0
            ? 0
            : Math.Round(ratings.Average(), 1, MidpointRounding.AwayFromZero);

        await db.SaveChangesAsync(cancellationToken);
    }
}
