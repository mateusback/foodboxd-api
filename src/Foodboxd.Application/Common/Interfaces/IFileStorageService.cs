namespace Foodboxd.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveRestaurantImageAsync(
        Guid restaurantId,
        string kind,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default);

    Task<string> SaveMenuItemImageAsync(
        Guid menuItemId,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default);

    void DeleteIfExists(string? relativeUrl);
}
