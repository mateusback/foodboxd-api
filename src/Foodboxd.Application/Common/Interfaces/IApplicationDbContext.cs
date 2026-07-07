using Foodboxd.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<UserProfile> UserProfiles { get; }
    DbSet<Restaurant> Restaurants { get; }
    DbSet<MenuItem> MenuItems { get; }
    DbSet<FoodCategory> FoodCategories { get; }
    DbSet<MenuItemCategory> MenuItemCategories { get; }
    DbSet<Review> Reviews { get; }
    DbSet<Tag> Tags { get; }
    DbSet<ReviewTag> ReviewTags { get; }
    DbSet<UserList> UserLists { get; }
    DbSet<ListItem> ListItems { get; }
    DbSet<UserFavoriteRestaurant> UserFavoriteRestaurants { get; }
    DbSet<UserFavoriteMenuItem> UserFavoriteMenuItems { get; }
    DbSet<UserFollow> UserFollows { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
