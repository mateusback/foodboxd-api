using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Foodboxd.Application.Catalog.Dtos;
using Foodboxd.Application.Common.Models;
using Foodboxd.Application.Identity.Dtos;
using Foodboxd.Application.Reviews.Dtos;
using Foodboxd.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Foodboxd.Integration.Tests;

public class FoodboxdApiTests : IClassFixture<FoodboxdWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly FoodboxdWebApplicationFactory _factory;

    public FoodboxdApiTests(FoodboxdWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        DataSeeder.SeedAsync(factory.Services).GetAwaiter().GetResult();
    }

    [Fact]
    public async Task Register_Login_CreateRestaurant_AndReview_Works()
    {
        var register = new RegisterRequest(
            $"user_{Guid.NewGuid():N}@test.com",
            "Password1!",
            $"user_{Guid.NewGuid():N}".Substring(0, 12).ToLowerInvariant(),
            "Test User");

        var registerResponse = await _client.PostAsJsonAsync("/api/v1/auth/register", register);
        registerResponse.EnsureSuccessStatusCode();
        var auth = await registerResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
        auth.Should().NotBeNull();
        auth!.Token.AccessToken.Should().NotBeNullOrWhiteSpace();

        await TestUserHelper.GrantRestaurantManagerAsync(_factory.Services, auth.User.Id);

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.Token.AccessToken);

        var restaurantRequest = new CreateRestaurantRequest(
            "Burger House",
            "Great burgers",
            "Rua A, 100",
            "São Paulo",
            "SP",
            "BR",
            null);

        var restaurantResponse = await _client.PostAsJsonAsync("/api/v1/restaurants", restaurantRequest);
        restaurantResponse.EnsureSuccessStatusCode();
        var restaurant = await restaurantResponse.Content.ReadFromJsonAsync<RestaurantDto>();
        restaurant.Should().NotBeNull();

        var menuItemRequest = new CreateMenuItemRequest("Classic Burger", "Juicy", null, null);
        var menuItemResponse = await _client.PostAsJsonAsync(
            $"/api/v1/restaurants/{restaurant!.Id}/menu-items",
            menuItemRequest);
        menuItemResponse.EnsureSuccessStatusCode();
        var menuItem = await menuItemResponse.Content.ReadFromJsonAsync<MenuItemDto>();
        menuItem.Should().NotBeNull();

        var reviewRequest = new CreateReviewRequest(
            menuItem!.Id,
            4.5m,
            DateOnly.FromDateTime(DateTime.UtcNow),
            "Amazing burger!",
            ["barato", "pedir de novo"]);

        var reviewResponse = await _client.PostAsJsonAsync("/api/v1/reviews", reviewRequest);
        if (!reviewResponse.IsSuccessStatusCode)
        {
            var error = await reviewResponse.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Review failed: {(int)reviewResponse.StatusCode} {error}");
        }
        var review = await reviewResponse.Content.ReadFromJsonAsync<ReviewDto>();
        review.Should().NotBeNull();
        review!.Rating.Should().Be(4.5m);
        review.Tags.Should().Contain("barato");

        var menuItemDetail = await _client.GetFromJsonAsync<MenuItemDto>($"/api/v1/menu-items/{menuItem.Id}");
        menuItemDetail!.ReviewCount.Should().Be(1);
        menuItemDetail.AverageRating.Should().Be(4.5m);

        var myReviews = await _client.GetFromJsonAsync<PagedResult<ReviewDto>>("/api/v1/reviews?page=1&pageSize=50");
        myReviews.Should().NotBeNull();
        myReviews!.Items.Should().HaveCount(1);
        myReviews.Items[0].MenuItemName.Should().Be("Classic Burger");

        var publicReviews = await _client.GetFromJsonAsync<PagedResult<ReviewDto>>(
            $"/api/v1/users/{register.Username}/reviews?page=1&pageSize=20");
        publicReviews.Should().NotBeNull();
        publicReviews!.Items.Should().HaveCount(1);

        var rawJson = await (await _client.GetAsync("/api/v1/reviews?page=1&pageSize=50")).Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(rawJson);
        doc.RootElement.TryGetProperty("items", out _).Should().BeTrue("API must serialize paged results with camelCase for the frontend");
    }

    [Fact]
    public async Task DuplicateRestaurant_InSameCity_ReturnsConflict()
    {
        var (token, userId) = await RegisterAndAuthenticateAsync();
        await TestUserHelper.GrantRestaurantManagerAsync(_factory.Services, userId);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new CreateRestaurantRequest("Pizza Place", null, null, "Rio de Janeiro", "RJ", "BR", null);
        var first = await _client.PostAsJsonAsync("/api/v1/restaurants", request);
        first.EnsureSuccessStatusCode();

        var second = await _client.PostAsJsonAsync("/api/v1/restaurants", request);
        second.StatusCode.Should().Be(System.Net.HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateRestaurant_WithoutPermission_ReturnsForbidden()
    {
        var (token, _) = await RegisterAndAuthenticateAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new CreateRestaurantRequest("No Access Grill", null, null, "Curitiba", "PR", "BR", null);
        var response = await _client.PostAsJsonAsync("/api/v1/restaurants", request);

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    private async Task<(string Token, Guid UserId)> RegisterAndAuthenticateAsync()
    {
        var register = new RegisterRequest(
            $"user_{Guid.NewGuid():N}@test.com",
            "Password1!",
            $"user_{Guid.NewGuid():N}".Substring(0, 12).ToLowerInvariant(),
            "Test User");

        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", register);
        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        return (auth!.Token.AccessToken, auth.User.Id);
    }
}
