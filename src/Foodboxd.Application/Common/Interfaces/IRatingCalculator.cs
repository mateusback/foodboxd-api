namespace Foodboxd.Application.Common.Interfaces;

public interface IRatingCalculator
{
    Task RecalculateMenuItemRatingAsync(Guid menuItemId, CancellationToken cancellationToken = default);
}
