using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Domain.Entities;
using Foodboxd.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options), IApplicationDbContext
{
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<FoodCategory> FoodCategories => Set<FoodCategory>();
    public DbSet<MenuItemCategory> MenuItemCategories => Set<MenuItemCategory>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<ReviewTag> ReviewTags => Set<ReviewTag>();
    public DbSet<UserList> UserLists => Set<UserList>();
    public DbSet<ListItem> ListItems => Set<ListItem>();
    public DbSet<UserFavoriteRestaurant> UserFavoriteRestaurants => Set<UserFavoriteRestaurant>();
    public DbSet<UserFavoriteMenuItem> UserFavoriteMenuItems => Set<UserFavoriteMenuItem>();
    public DbSet<UserFollow> UserFollows => Set<UserFollow>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
