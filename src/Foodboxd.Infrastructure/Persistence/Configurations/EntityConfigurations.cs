using Foodboxd.Domain.Entities;
using Foodboxd.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Foodboxd.Infrastructure.Persistence.Configurations;

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("user_profiles");
        builder.HasKey(p => p.UserId);
        builder.Property(p => p.DisplayName).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Username).HasMaxLength(30).IsRequired();
        builder.HasIndex(p => p.Username).IsUnique();
        builder.Property(p => p.Bio).HasMaxLength(500);
        builder.Property(p => p.AvatarUrl).HasMaxLength(500);
        builder.Property(p => p.CanManageRestaurants).HasDefaultValue(false);
    }
}

public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.ToTable("restaurants");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).HasMaxLength(200).IsRequired();
        builder.Property(r => r.NormalizedName).HasMaxLength(200).IsRequired();
        builder.Property(r => r.Country).HasMaxLength(100).IsRequired();
        builder.Property(r => r.City).HasMaxLength(100);
        builder.Property(r => r.State).HasMaxLength(100);
        builder.Property(r => r.Address).HasMaxLength(300);
        builder.Property(r => r.ImageUrl).HasMaxLength(500);
        builder.Property(r => r.CoverImageUrl).HasMaxLength(500);
        builder.Property(r => r.CoverImagePosition).HasMaxLength(32);
        builder.Property(r => r.LogoImageUrl).HasMaxLength(500);
        builder.HasIndex(r => new { r.NormalizedName, r.City, r.Country })
            .IsUnique()
            .HasFilter("\"City\" IS NOT NULL");
    }
}

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.ToTable("menu_items");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Name).HasMaxLength(200).IsRequired();
        builder.Property(m => m.NormalizedName).HasMaxLength(200).IsRequired();
        builder.Property(m => m.AverageRating).HasPrecision(2, 1);
        builder.Property(m => m.ImageUrl).HasMaxLength(500);
        builder.HasIndex(m => new { m.RestaurantId, m.NormalizedName }).IsUnique();
        builder.HasOne(m => m.Restaurant).WithMany(r => r.MenuItems).HasForeignKey(m => m.RestaurantId);
    }
}

public class FoodCategoryConfiguration : IEntityTypeConfiguration<FoodCategory>
{
    public void Configure(EntityTypeBuilder<FoodCategory> builder)
    {
        builder.ToTable("food_categories");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(80).IsRequired();
        builder.HasIndex(c => c.Name).IsUnique();
    }
}

public class MenuItemCategoryConfiguration : IEntityTypeConfiguration<MenuItemCategory>
{
    public void Configure(EntityTypeBuilder<MenuItemCategory> builder)
    {
        builder.ToTable("menu_item_categories");
        builder.HasKey(mc => new { mc.MenuItemId, mc.CategoryId });
        builder.HasOne(mc => mc.MenuItem).WithMany(m => m.Categories).HasForeignKey(mc => mc.MenuItemId);
        builder.HasOne(mc => mc.Category).WithMany(c => c.MenuItems).HasForeignKey(mc => mc.CategoryId);
    }
}

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("reviews");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Rating).HasPrecision(2, 1);
        builder.Property(r => r.Body).HasMaxLength(5000);
        builder.HasIndex(r => new { r.UserId, r.MenuItemId, r.ConsumedOn }).IsUnique();
        builder.HasIndex(r => new { r.UserId, r.CreatedAt });
        builder.HasOne(r => r.User).WithMany(u => u.Reviews).HasForeignKey(r => r.UserId);
        builder.HasOne(r => r.MenuItem).WithMany(m => m.Reviews).HasForeignKey(r => r.MenuItemId);
        builder.HasOne(r => r.Restaurant).WithMany(rest => rest.Reviews).HasForeignKey(r => r.RestaurantId);
    }
}

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("tags");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).HasMaxLength(50).IsRequired();
        builder.Property(t => t.NormalizedName).HasMaxLength(50).IsRequired();
        builder.HasIndex(t => new { t.UserId, t.NormalizedName }).IsUnique();
        builder.HasOne(t => t.User).WithMany(u => u.Tags).HasForeignKey(t => t.UserId);
    }
}

public class ReviewTagConfiguration : IEntityTypeConfiguration<ReviewTag>
{
    public void Configure(EntityTypeBuilder<ReviewTag> builder)
    {
        builder.ToTable("review_tags");
        builder.HasKey(rt => new { rt.ReviewId, rt.TagId });
        builder.HasOne(rt => rt.Review).WithMany(r => r.Tags).HasForeignKey(rt => rt.ReviewId);
        builder.HasOne(rt => rt.Tag).WithMany(t => t.Reviews).HasForeignKey(rt => rt.TagId);
    }
}

public class UserListConfiguration : IEntityTypeConfiguration<UserList>
{
    public void Configure(EntityTypeBuilder<UserList> builder)
    {
        builder.ToTable("user_lists");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Name).HasMaxLength(120).IsRequired();
        builder.Property(l => l.Description).HasMaxLength(500);
        builder.Property(l => l.IsEatlist).HasDefaultValue(false);
        builder.HasIndex(l => l.UserId).IsUnique().HasFilter("\"IsEatlist\" = true");
        builder.HasOne(l => l.User).WithMany(u => u.Lists).HasForeignKey(l => l.UserId);
    }
}

public class ListItemConfiguration : IEntityTypeConfiguration<ListItem>
{
    public void Configure(EntityTypeBuilder<ListItem> builder)
    {
        builder.ToTable("list_items");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Note).HasMaxLength(300);
        builder.HasIndex(i => new { i.ListId, i.SortOrder });
        builder.HasOne(i => i.List).WithMany(l => l.Items).HasForeignKey(i => i.ListId);
        builder.HasOne(i => i.Restaurant).WithMany().HasForeignKey(i => i.RestaurantId);
        builder.HasOne(i => i.MenuItem).WithMany().HasForeignKey(i => i.MenuItemId);
    }
}

public class UserFavoriteRestaurantConfiguration : IEntityTypeConfiguration<UserFavoriteRestaurant>
{
    public void Configure(EntityTypeBuilder<UserFavoriteRestaurant> builder)
    {
        builder.ToTable("user_favorite_restaurants");
        builder.HasKey(f => new { f.UserId, f.RestaurantId });
        builder.HasOne(f => f.User).WithMany(u => u.FavoriteRestaurants).HasForeignKey(f => f.UserId);
        builder.HasOne(f => f.Restaurant).WithMany().HasForeignKey(f => f.RestaurantId);
    }
}

public class UserFavoriteMenuItemConfiguration : IEntityTypeConfiguration<UserFavoriteMenuItem>
{
    public void Configure(EntityTypeBuilder<UserFavoriteMenuItem> builder)
    {
        builder.ToTable("user_favorite_menu_items");
        builder.HasKey(f => new { f.UserId, f.MenuItemId });
        builder.HasOne(f => f.User).WithMany(u => u.FavoriteMenuItems).HasForeignKey(f => f.UserId);
        builder.HasOne(f => f.MenuItem).WithMany().HasForeignKey(f => f.MenuItemId);
    }
}

public class UserFollowConfiguration : IEntityTypeConfiguration<UserFollow>
{
    public void Configure(EntityTypeBuilder<UserFollow> builder)
    {
        builder.ToTable("user_follows");
        builder.HasKey(f => new { f.FollowerId, f.FollowingId });
        builder.HasIndex(f => f.FollowingId);
        builder.HasIndex(f => f.FollowerId);
        builder.Property(f => f.CreatedAt).IsRequired();

        builder.HasOne(f => f.Follower)
            .WithMany(u => u.Following)
            .HasForeignKey(f => f.FollowerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(f => f.Following)
            .WithMany(u => u.Followers)
            .HasForeignKey(f => f.FollowingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
