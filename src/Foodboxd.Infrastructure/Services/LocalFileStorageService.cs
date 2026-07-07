using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Foodboxd.Infrastructure.Services;

public class LocalFileStorageService(IWebHostEnvironment env, IConfiguration configuration) : IFileStorageService
{
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

    public async Task<string> SaveRestaurantImageAsync(
        Guid restaurantId,
        string kind,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        if (!AllowedContentTypes.Contains(contentType))
            throw new AppException("Only JPEG, PNG and WebP images are allowed.", "invalid_image_type");

        var maxBytes = configuration.GetValue<long>("Uploads:MaxBytes", 5 * 1024 * 1024);
        if (content.Length > maxBytes)
            throw new AppException("Image must be at most 5 MB.", "file_too_large");

        var ext = contentType switch
        {
            "image/png" => ".png",
            "image/webp" => ".webp",
            _ => ".jpg"
        };

        var relativeDir = Path.Combine("uploads", "restaurants", restaurantId.ToString("N"));
        var absoluteDir = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), relativeDir);
        Directory.CreateDirectory(absoluteDir);

        foreach (var existing in Directory.GetFiles(absoluteDir, $"{kind}.*"))
            File.Delete(existing);

        var fileName = $"{kind}{ext}";
        var absolutePath = Path.Combine(absoluteDir, fileName);
        await using var fileStream = File.Create(absolutePath);
        if (content.CanSeek)
            content.Position = 0;
        await content.CopyToAsync(fileStream, cancellationToken);

        return "/" + relativeDir.Replace('\\', '/') + "/" + fileName;
    }

    public async Task<string> SaveMenuItemImageAsync(
        Guid menuItemId,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        if (!AllowedContentTypes.Contains(contentType))
            throw new AppException("Only JPEG, PNG and WebP images are allowed.", "invalid_image_type");

        var maxBytes = configuration.GetValue<long>("Uploads:MaxBytes", 5 * 1024 * 1024);
        if (content.Length > maxBytes)
            throw new AppException("Image must be at most 5 MB.", "file_too_large");

        var ext = contentType switch
        {
            "image/png" => ".png",
            "image/webp" => ".webp",
            _ => ".jpg"
        };

        var relativeDir = Path.Combine("uploads", "menu-items", menuItemId.ToString("N"));
        var absoluteDir = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), relativeDir);
        Directory.CreateDirectory(absoluteDir);

        foreach (var existing in Directory.GetFiles(absoluteDir, "photo.*"))
            File.Delete(existing);

        var fileName = $"photo{ext}";
        var absolutePath = Path.Combine(absoluteDir, fileName);
        await using var fileStream = File.Create(absolutePath);
        if (content.CanSeek)
            content.Position = 0;
        await content.CopyToAsync(fileStream, cancellationToken);

        return "/" + relativeDir.Replace('\\', '/') + "/" + fileName;
    }

    public void DeleteIfExists(string? relativeUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl) || relativeUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return;

        var path = relativeUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var absolute = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), path);
        if (File.Exists(absolute))
            File.Delete(absolute);
    }
}
