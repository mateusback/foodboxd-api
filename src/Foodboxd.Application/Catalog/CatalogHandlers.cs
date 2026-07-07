using Foodboxd.Application.Catalog.Commands;
using Foodboxd.Application.Catalog.Dtos;
using Foodboxd.Application.Catalog.Queries;
using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Common.Models;
using Foodboxd.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Application.Catalog;

public class SearchRestaurantsQueryHandler(IApplicationDbContext db, ITextNormalizer normalizer)
    : IRequestHandler<SearchRestaurantsQuery, PagedResult<RestaurantDto>>
{
    public async Task<PagedResult<RestaurantDto>> Handle(SearchRestaurantsQuery request, CancellationToken cancellationToken)
    {
        var pagination = new PaginationRequest(request.Query.Page, request.Query.PageSize);
        var query = db.Restaurants.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Query.Q))
        {
            var normalized = normalizer.Normalize(request.Query.Q);
            query = query.Where(r => r.NormalizedName.Contains(normalized));
        }

        if (!string.IsNullOrWhiteSpace(request.Query.City))
            query = query.Where(r => r.City != null && r.City.ToLower() == request.Query.City.ToLower());

        if (!string.IsNullOrWhiteSpace(request.Query.Country))
            query = query.Where(r => r.Country.ToLower() == request.Query.Country.ToLower());

        query = ApplyRestaurantSort(query, request.Query.Sort);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.NormalizedPage - 1) * pagination.NormalizedPageSize)
            .Take(pagination.NormalizedPageSize)
            .Select(r => new RestaurantDto(
                r.Id,
                r.Name,
                r.Description,
                r.Address,
                r.City,
                r.State,
                r.Country,
                r.ImageUrl,
                r.CoverImageUrl,
                r.LogoImageUrl ?? r.ImageUrl,
                r.MenuItems.Where(m => m.ReviewCount > 0).Average(m => (decimal?)m.AverageRating) ?? 0m,
                r.MenuItems.Sum(m => m.ReviewCount),
                r.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<RestaurantDto>(items, pagination.NormalizedPage, pagination.NormalizedPageSize, total);
    }

    private static IQueryable<Restaurant> ApplyRestaurantSort(IQueryable<Restaurant> query, string? sort) =>
        sort switch
        {
            "-name" => query.OrderByDescending(r => r.Name),
            "-rating" => query
                .OrderByDescending(r => r.MenuItems.Sum(m => m.ReviewCount) > 0)
                .ThenByDescending(r => r.MenuItems.Where(m => m.ReviewCount > 0).Average(m => m.AverageRating)),
            "rating" => query
                .OrderBy(r => r.MenuItems.Sum(m => m.ReviewCount) == 0)
                .ThenBy(r => r.MenuItems.Where(m => m.ReviewCount > 0).Average(m => m.AverageRating)),
            "-reviews" => query.OrderByDescending(r => r.MenuItems.Sum(m => m.ReviewCount)),
            "reviews" => query.OrderBy(r => r.MenuItems.Sum(m => m.ReviewCount)),
            "-createdAt" => query.OrderByDescending(r => r.CreatedAt),
            "createdAt" => query.OrderBy(r => r.CreatedAt),
            _ => query.OrderBy(r => r.Name),
        };
}

public class GetRestaurantByIdQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetRestaurantByIdQuery, RestaurantDetailDto>
{
    public async Task<RestaurantDetailDto> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await db.Restaurants
            .AsNoTracking()
            .Include(r => r.MenuItems)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Restaurant not found.");

        var menuItems = restaurant.MenuItems
            .OrderBy(m => m.Name)
            .Select(m => new MenuItemSummaryDto(m.Id, m.Name, m.ImageUrl, m.AverageRating, m.ReviewCount))
            .ToList();

        return RestaurantMapper.ToDetail(restaurant, menuItems);
    }
}

public class CreateRestaurantCommandHandler(
    IApplicationDbContext db,
    ITextNormalizer normalizer,
    ICurrentUserService currentUser)
    : IRequestHandler<CreateRestaurantCommand, RestaurantDto>
{
    public async Task<RestaurantDto> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        await CatalogAuthorization.EnsureCanManageRestaurantsAsync(
            db, currentUser.UserId.Value, cancellationToken);

        var normalizedName = normalizer.Normalize(request.Request.Name);
        var city = request.Request.City?.Trim();
        var country = request.Request.Country.Trim();

        if (!string.IsNullOrWhiteSpace(city))
        {
            var duplicate = await db.Restaurants
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.NormalizedName == normalizedName &&
                    r.City != null && r.City.ToLower() == city.ToLower() &&
                    r.Country.ToLower() == country.ToLower(),
                    cancellationToken);

            if (duplicate is not null)
                throw new ConflictException(
                    "A restaurant with a similar name already exists in this city.",
                    new { existingRestaurantId = duplicate.Id });
        }

        var restaurant = new Restaurant
        {
            Id = Guid.NewGuid(),
            Name = request.Request.Name.Trim(),
            NormalizedName = normalizedName,
            Description = request.Request.Description,
            Address = request.Request.Address,
            City = city,
            State = request.Request.State,
            Country = country,
            ImageUrl = request.Request.ImageUrl,
            CreatedByUserId = currentUser.UserId,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync(cancellationToken);

        return RestaurantMapper.ToDto(restaurant);
    }
}

public class UpdateRestaurantCommandHandler(
    IApplicationDbContext db,
    ITextNormalizer normalizer,
    ICurrentUserService currentUser)
    : IRequestHandler<UpdateRestaurantCommand, RestaurantDto>
{
    public async Task<RestaurantDto> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        await CatalogAuthorization.EnsureCanManageRestaurantsAsync(
            db, currentUser.UserId.Value, cancellationToken);

        var restaurant = await db.Restaurants.FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Restaurant not found.");

        restaurant.Name = request.Request.Name.Trim();
        restaurant.NormalizedName = normalizer.Normalize(request.Request.Name);
        restaurant.Description = request.Request.Description;
        restaurant.Address = request.Request.Address;
        restaurant.City = request.Request.City?.Trim();
        restaurant.State = request.Request.State;
        restaurant.Country = request.Request.Country.Trim();
        restaurant.ImageUrl = request.Request.ImageUrl;

        await db.SaveChangesAsync(cancellationToken);

        return RestaurantMapper.ToDto(restaurant);
    }
}

public class UploadRestaurantImageCommandHandler(
    IApplicationDbContext db,
    IFileStorageService files,
    ICurrentUserService currentUser)
    : IRequestHandler<UploadRestaurantImageCommand, RestaurantDetailDto>
{
    public async Task<RestaurantDetailDto> Handle(UploadRestaurantImageCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        await CatalogAuthorization.EnsureCanManageRestaurantsAsync(
            db, currentUser.UserId.Value, cancellationToken);

        var restaurant = await db.Restaurants
            .Include(r => r.MenuItems)
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId, cancellationToken)
            ?? throw new NotFoundException("Restaurant not found.");

        var kind = request.Kind == RestaurantImageKind.Cover ? "cover" : "logo";
        var url = await files.SaveRestaurantImageAsync(
            restaurant.Id, kind, request.Content, request.ContentType, cancellationToken);

        if (request.Kind == RestaurantImageKind.Cover)
        {
            files.DeleteIfExists(restaurant.CoverImageUrl);
            restaurant.CoverImageUrl = url;
        }
        else
        {
            files.DeleteIfExists(restaurant.LogoImageUrl);
            restaurant.LogoImageUrl = url;
        }

        await db.SaveChangesAsync(cancellationToken);

        var menuItems = restaurant.MenuItems
            .OrderBy(m => m.Name)
            .Select(m => new MenuItemSummaryDto(m.Id, m.Name, m.ImageUrl, m.AverageRating, m.ReviewCount))
            .ToList();

        return RestaurantMapper.ToDetail(restaurant, menuItems);
    }
}

public class UploadMenuItemImageCommandHandler(
    IApplicationDbContext db,
    IFileStorageService files,
    ICurrentUserService currentUser)
    : IRequestHandler<UploadMenuItemImageCommand, MenuItemDto>
{
    public async Task<MenuItemDto> Handle(UploadMenuItemImageCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var menuItem = await db.MenuItems.FirstOrDefaultAsync(m => m.Id == request.MenuItemId, cancellationToken)
            ?? throw new NotFoundException("Menu item not found.");

        var url = await files.SaveMenuItemImageAsync(
            menuItem.Id, request.Content, request.ContentType, cancellationToken);

        files.DeleteIfExists(menuItem.ImageUrl);
        menuItem.ImageUrl = url;

        await db.SaveChangesAsync(cancellationToken);
        return await new GetMenuItemByIdQueryHandler(db).Handle(new GetMenuItemByIdQuery(menuItem.Id), cancellationToken);
    }
}

public class UpdateRestaurantCoverPositionCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser)
    : IRequestHandler<UpdateRestaurantCoverPositionCommand, RestaurantDetailDto>
{
    public async Task<RestaurantDetailDto> Handle(
        UpdateRestaurantCoverPositionCommand request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        await CatalogAuthorization.EnsureCanManageRestaurantsAsync(
            db, currentUser.UserId.Value, cancellationToken);

        var restaurant = await db.Restaurants
            .Include(r => r.MenuItems)
            .FirstOrDefaultAsync(r => r.Id == request.RestaurantId, cancellationToken)
            ?? throw new NotFoundException("Restaurant not found.");

        var x = Math.Clamp(request.PositionX, 0, 100);
        var y = Math.Clamp(request.PositionY, 0, 100);
        restaurant.CoverImagePosition = $"{x}% {y}%";

        await db.SaveChangesAsync(cancellationToken);

        var menuItems = restaurant.MenuItems
            .OrderBy(m => m.Name)
            .Select(m => new MenuItemSummaryDto(m.Id, m.Name, m.ImageUrl, m.AverageRating, m.ReviewCount))
            .ToList();

        return RestaurantMapper.ToDetail(restaurant, menuItems);
    }
}

public class GetMenuItemsByRestaurantQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetMenuItemsByRestaurantQuery, IReadOnlyList<MenuItemSummaryDto>>
{
    public async Task<IReadOnlyList<MenuItemSummaryDto>> Handle(
        GetMenuItemsByRestaurantQuery request,
        CancellationToken cancellationToken)
    {
        if (!await db.Restaurants.AnyAsync(r => r.Id == request.RestaurantId, cancellationToken))
            throw new NotFoundException("Restaurant not found.");

        return await db.MenuItems
            .AsNoTracking()
            .Where(m => m.RestaurantId == request.RestaurantId)
            .OrderBy(m => m.Name)
            .Select(m => new MenuItemSummaryDto(m.Id, m.Name, m.ImageUrl, m.AverageRating, m.ReviewCount))
            .ToListAsync(cancellationToken);
    }
}

public class GetMenuItemByIdQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetMenuItemByIdQuery, MenuItemDto>
{
    public async Task<MenuItemDto> Handle(GetMenuItemByIdQuery request, CancellationToken cancellationToken)
    {
        var menuItem = await db.MenuItems
            .AsNoTracking()
            .Include(m => m.Categories)
            .ThenInclude(c => c.Category)
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Menu item not found.");

        var categories = menuItem.Categories.Select(c => c.Category.Name).ToList();

        return new MenuItemDto(
            menuItem.Id, menuItem.RestaurantId, menuItem.Name, menuItem.Description,
            menuItem.ImageUrl, menuItem.AverageRating, menuItem.ReviewCount, categories, menuItem.CreatedAt);
    }
}

public class CreateMenuItemCommandHandler(IApplicationDbContext db, ITextNormalizer normalizer)
    : IRequestHandler<CreateMenuItemCommand, MenuItemDto>
{
    public async Task<MenuItemDto> Handle(CreateMenuItemCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await db.Restaurants.FirstOrDefaultAsync(r => r.Id == request.RestaurantId, cancellationToken)
            ?? throw new NotFoundException("Restaurant not found.");

        var normalizedName = normalizer.Normalize(request.Request.Name);
        var exists = await db.MenuItems.AnyAsync(
            m => m.RestaurantId == request.RestaurantId && m.NormalizedName == normalizedName,
            cancellationToken);

        if (exists)
            throw new ConflictException("This menu item already exists for this restaurant.");

        var menuItem = new MenuItem
        {
            Id = Guid.NewGuid(),
            RestaurantId = request.RestaurantId,
            Name = request.Request.Name.Trim(),
            NormalizedName = normalizedName,
            Description = request.Request.Description,
            ImageUrl = request.Request.ImageUrl,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.MenuItems.Add(menuItem);
        await AssignCategoriesAsync(menuItem, request.Request.CategoryIds, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return await new GetMenuItemByIdQueryHandler(db).Handle(new GetMenuItemByIdQuery(menuItem.Id), cancellationToken);
    }

    private async Task AssignCategoriesAsync(MenuItem menuItem, IReadOnlyList<Guid>? categoryIds, CancellationToken ct)
    {
        if (categoryIds is null || categoryIds.Count == 0) return;

        foreach (var categoryId in categoryIds.Distinct())
        {
            if (!await db.FoodCategories.AnyAsync(c => c.Id == categoryId, ct)) continue;
            db.MenuItemCategories.Add(new MenuItemCategory { MenuItemId = menuItem.Id, CategoryId = categoryId });
        }
    }
}

public class UpdateMenuItemCommandHandler(IApplicationDbContext db, ITextNormalizer normalizer)
    : IRequestHandler<UpdateMenuItemCommand, MenuItemDto>
{
    public async Task<MenuItemDto> Handle(UpdateMenuItemCommand request, CancellationToken cancellationToken)
    {
        var menuItem = await db.MenuItems
            .Include(m => m.Categories)
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Menu item not found.");

        var normalizedName = normalizer.Normalize(request.Request.Name);
        var duplicate = await db.MenuItems.AnyAsync(
            m => m.RestaurantId == menuItem.RestaurantId && m.NormalizedName == normalizedName && m.Id != menuItem.Id,
            cancellationToken);

        if (duplicate)
            throw new ConflictException("This menu item already exists for this restaurant.");

        menuItem.Name = request.Request.Name.Trim();
        menuItem.NormalizedName = normalizedName;
        menuItem.Description = request.Request.Description;
        menuItem.ImageUrl = request.Request.ImageUrl;

        db.MenuItemCategories.RemoveRange(menuItem.Categories);
        menuItem.Categories.Clear();

        if (request.Request.CategoryIds is not null)
        {
            foreach (var categoryId in request.Request.CategoryIds.Distinct())
            {
                if (!await db.FoodCategories.AnyAsync(c => c.Id == categoryId, cancellationToken)) continue;
                db.MenuItemCategories.Add(new MenuItemCategory { MenuItemId = menuItem.Id, CategoryId = categoryId });
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        return await new GetMenuItemByIdQueryHandler(db).Handle(new GetMenuItemByIdQuery(menuItem.Id), cancellationToken);
    }
}

public class GetFoodCategoriesQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetFoodCategoriesQuery, IReadOnlyList<FoodCategoryDto>>
{
    public async Task<IReadOnlyList<FoodCategoryDto>> Handle(GetFoodCategoriesQuery request, CancellationToken cancellationToken) =>
        await db.FoodCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new FoodCategoryDto(c.Id, c.Name))
            .ToListAsync(cancellationToken);
}

internal static class RestaurantMapper
{
    public static RestaurantDto ToDto(Restaurant restaurant)
    {
        var reviewed = restaurant.MenuItems.Where(m => m.ReviewCount > 0).ToList();
        return new RestaurantDto(
            restaurant.Id,
            restaurant.Name,
            restaurant.Description,
            restaurant.Address,
            restaurant.City,
            restaurant.State,
            restaurant.Country,
            restaurant.ImageUrl,
            restaurant.CoverImageUrl,
            restaurant.LogoImageUrl ?? restaurant.ImageUrl,
            reviewed.Count > 0 ? reviewed.Average(m => m.AverageRating) : 0m,
            restaurant.MenuItems.Sum(m => m.ReviewCount),
            restaurant.CreatedAt);
    }

    public static RestaurantDetailDto ToDetail(
        Restaurant restaurant,
        IReadOnlyList<MenuItemSummaryDto> menuItems) => new(
        restaurant.Id,
        restaurant.Name,
        restaurant.Description,
        restaurant.Address,
        restaurant.City,
        restaurant.State,
        restaurant.Country,
        restaurant.ImageUrl,
        restaurant.CoverImageUrl,
        restaurant.CoverImagePosition,
        restaurant.LogoImageUrl ?? restaurant.ImageUrl,
        restaurant.CreatedAt,
        menuItems);
}
