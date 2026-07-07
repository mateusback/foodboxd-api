using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Foodboxd.Integration.Tests;

public class FoodboxdWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"FoodboxdTests_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Testing:UseInMemoryDatabase", "true");
        builder.UseSetting("Testing:InMemoryDatabaseName", _databaseName);
    }
}
