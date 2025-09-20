using Microsoft.EntityFrameworkCore;
using QuickBite.API.Data;
using QuickBite.API.Repositories;
using QuickBite.API.Services;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Configure database - SQLite for production, skip for testing (tests will configure their own)
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<QuickBiteDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=quickbite.db"));
}

// Register repositories and services  
builder.Services.AddScoped<IMenuItemRepository, MenuItemRepository>();
builder.Services.AddScoped<IMenuItemService, MenuItemService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "QuickBite API", 
        Version = "v1",
        Description = "A RESTful API for managing restaurant food menus"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Ensure database is created and migrated (skip in Testing environment)
if (!app.Environment.IsEnvironment("Testing"))
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<QuickBiteDbContext>();
        context.Database.EnsureCreated();
    }
}

app.MapControllers();

app.Run();

// Make the implicit Program class public for testing
public partial class Program { }
