using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuickBite.API.Data;

namespace QuickBite.Tests;

/// <summary>
/// Custom WebApplicationFactory for QuickBite integration tests that provides isolated in-memory database per test class.
/// This ensures test isolation between test classes while allowing tests within the same class to share data.
/// </summary>
public class TestMenuItemFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        
        builder.ConfigureServices(services =>
        {
            // Add in-memory database for testing with unique database name per factory instance
            // Since Program.cs skips DB registration for Testing environment, we just add our test DB
            // All requests from this factory instance will share the same database
            services.AddDbContext<QuickBiteDbContext>(options =>
                options.UseInMemoryDatabase(databaseName: _databaseName));
        });
    }
}