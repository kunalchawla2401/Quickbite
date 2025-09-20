using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuickBite.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "menu_items",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    category = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    dietary_tag = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    available = table.Column<bool>(type: "INTEGER", nullable: false),
                    created_at = table.Column<DateTime>(type: "TEXT", nullable: false),
                    updated_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_menu_items", x => x.id);
                    table.CheckConstraint("CK_MenuItem_Category", "category IN ('appetizers', 'mains', 'desserts', 'beverages')");
                    table.CheckConstraint("CK_MenuItem_Description_Length", "length(description) <= 500");
                    table.CheckConstraint("CK_MenuItem_DietaryTag", "dietary_tag IN ('vegetarian', 'vegan', 'gluten-free', 'dairy-free', 'none')");
                    table.CheckConstraint("CK_MenuItem_Name_Length", "length(name) >= 1 AND length(name) <= 100");
                    table.CheckConstraint("CK_MenuItem_Price", "price > 0");
                });

            migrationBuilder.InsertData(
                table: "menu_items",
                columns: new[] { "id", "available", "category", "created_at", "description", "dietary_tag", "name", "price", "updated_at" },
                values: new object[,]
                {
                    { 1, true, "appetizers", new DateTime(2025, 9, 20, 6, 58, 53, 296, DateTimeKind.Utc).AddTicks(2230), "Fresh romaine lettuce with parmesan and croutons", "vegetarian", "Caesar Salad", 8.99m, new DateTime(2025, 9, 20, 6, 58, 53, 296, DateTimeKind.Utc).AddTicks(2804) },
                    { 2, true, "mains", new DateTime(2025, 9, 20, 6, 58, 53, 296, DateTimeKind.Utc).AddTicks(3244), "Atlantic salmon with lemon herb seasoning", "gluten-free", "Grilled Salmon", 18.99m, new DateTime(2025, 9, 20, 6, 58, 53, 296, DateTimeKind.Utc).AddTicks(3245) },
                    { 3, true, "desserts", new DateTime(2025, 9, 20, 6, 58, 53, 296, DateTimeKind.Utc).AddTicks(3250), "Rich chocolate cake with vanilla ice cream", "vegetarian", "Chocolate Cake", 6.99m, new DateTime(2025, 9, 20, 6, 58, 53, 296, DateTimeKind.Utc).AddTicks(3251) },
                    { 4, true, "beverages", new DateTime(2025, 9, 20, 6, 58, 53, 296, DateTimeKind.Utc).AddTicks(3255), "Freshly squeezed orange juice", "vegan", "Fresh Orange Juice", 3.99m, new DateTime(2025, 9, 20, 6, 58, 53, 296, DateTimeKind.Utc).AddTicks(3256) }
                });

            migrationBuilder.CreateIndex(
                name: "idx_menu_items_available",
                table: "menu_items",
                column: "available");

            migrationBuilder.CreateIndex(
                name: "idx_menu_items_category",
                table: "menu_items",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "idx_menu_items_category_available",
                table: "menu_items",
                columns: new[] { "category", "available" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "menu_items");
        }
    }
}
