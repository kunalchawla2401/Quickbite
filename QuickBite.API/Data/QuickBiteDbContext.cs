using Microsoft.EntityFrameworkCore;
using QuickBite.API.Models;

namespace QuickBite.API.Data;

public class QuickBiteDbContext : DbContext
{
    public QuickBiteDbContext(DbContextOptions<QuickBiteDbContext> options) : base(options)
    {
    }

    public DbSet<MenuItem> MenuItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure MenuItem entity
        modelBuilder.Entity<MenuItem>(entity =>
        {
            // Configure table with constraints as per PRD
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_MenuItem_Price", "price > 0");
                t.HasCheckConstraint("CK_MenuItem_Category", 
                    "category IN ('appetizers', 'mains', 'desserts', 'beverages')");
                t.HasCheckConstraint("CK_MenuItem_DietaryTag", 
                    "dietary_tag IN ('vegetarian', 'vegan', 'gluten-free', 'dairy-free', 'none')");
                t.HasCheckConstraint("CK_MenuItem_Name_Length", 
                    "length(name) >= 1 AND length(name) <= 100");
                t.HasCheckConstraint("CK_MenuItem_Description_Length", 
                    "length(description) <= 500");
            });

            // Configure indexes for efficient filtering
            entity.HasIndex(e => e.Category).HasDatabaseName("idx_menu_items_category");
            entity.HasIndex(e => e.Available).HasDatabaseName("idx_menu_items_available");
            entity.HasIndex(e => new { e.Category, e.Available }).HasDatabaseName("idx_menu_items_category_available");
        });

        // Seed data as per PRD
        modelBuilder.Entity<MenuItem>().HasData(
            new MenuItem
            {
                Id = 1,
                Name = "Caesar Salad",
                Description = "Fresh romaine lettuce with parmesan and croutons",
                Price = 8.99m,
                Category = "appetizers",
                DietaryTag = "vegetarian",
                Available = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new MenuItem
            {
                Id = 2,
                Name = "Grilled Salmon",
                Description = "Atlantic salmon with lemon herb seasoning",
                Price = 18.99m,
                Category = "mains",
                DietaryTag = "gluten-free",
                Available = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new MenuItem
            {
                Id = 3,
                Name = "Chocolate Cake",
                Description = "Rich chocolate cake with vanilla ice cream",
                Price = 6.99m,
                Category = "desserts",
                DietaryTag = "vegetarian",
                Available = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new MenuItem
            {
                Id = 4,
                Name = "Fresh Orange Juice",
                Description = "Freshly squeezed orange juice",
                Price = 3.99m,
                Category = "beverages",
                DietaryTag = "vegan",
                Available = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );
    }
}