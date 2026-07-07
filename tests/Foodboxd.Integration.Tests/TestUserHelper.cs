using Foodboxd.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Foodboxd.Integration.Tests;

internal static class TestUserHelper
{
    public static async Task GrantRestaurantManagerAsync(IServiceProvider services, Guid userId)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var profile = await db.UserProfiles.FindAsync(userId)
            ?? throw new InvalidOperationException("Test user profile not found.");

        profile.CanManageRestaurants = true;
        await db.SaveChangesAsync();
    }
}
