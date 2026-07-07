using Foodboxd.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Foodboxd.Infrastructure.Persistence;

public static class DataSeeder
{
    private static readonly string[] CategoryNames =
    [
        "Hambúrguer", "Pizza", "Sushi", "Massa", "Churrasco", "Vegetariano",
        "Vegano", "Sobremesa", "Café", "Drinks", "Street Food", "Frutos do Mar"
    ];

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (db.Database.IsRelational())
            await db.Database.MigrateAsync();
        else
            await db.Database.EnsureCreatedAsync();

        if (await db.FoodCategories.AnyAsync())
            return;

        foreach (var name in CategoryNames)
        {
            db.FoodCategories.Add(new FoodCategory
            {
                Id = Guid.NewGuid(),
                Name = name
            });
        }

        await db.SaveChangesAsync();
    }
}
