using QuickBite.API.Models;

namespace QuickBite.API.Repositories;

/// <summary>
/// Repository interface for MenuItem data access operations.
/// Provides abstraction over data persistence layer.
/// </summary>
public interface IMenuItemRepository
{
    /// <summary>
    /// Creates a new menu item in the database.
    /// </summary>
    /// <param name="menuItem">The menu item to create</param>
    /// <returns>The created menu item with generated ID</returns>
    Task<MenuItem> CreateAsync(MenuItem menuItem);

    /// <summary>
    /// Retrieves all menu items with optional filtering.
    /// </summary>
    /// <param name="category">Optional category filter</param>
    /// <param name="available">Optional availability filter</param>
    /// <returns>Collection of menu items matching the criteria</returns>
    Task<IEnumerable<MenuItem>> GetAllAsync(string? category = null, bool? available = null);

    /// <summary>
    /// Retrieves a menu item by its unique identifier.
    /// </summary>
    /// <param name="id">The menu item ID</param>
    /// <returns>The menu item if found, otherwise null</returns>
    Task<MenuItem?> GetByIdAsync(int id);

    /// <summary>
    /// Updates an existing menu item.
    /// </summary>
    /// <param name="id">The ID of the menu item to update</param>
    /// <param name="menuItem">The updated menu item data</param>
    /// <returns>The updated menu item if found, otherwise null</returns>
    Task<MenuItem?> UpdateAsync(int id, MenuItem menuItem);

    /// <summary>
    /// Deletes a menu item by its unique identifier.
    /// </summary>
    /// <param name="id">The ID of the menu item to delete</param>
    /// <returns>True if the item was deleted, false if not found</returns>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Checks if a menu item exists by its unique identifier.
    /// </summary>
    /// <param name="id">The menu item ID</param>
    /// <returns>True if the menu item exists, otherwise false</returns>
    Task<bool> ExistsAsync(int id);

    /// <summary>
    /// Searches for menu items by name using parameterized LINQ queries for safe partial matching.
    /// </summary>
    /// <param name="searchTerm">The search term to match against menu item names (case-insensitive, automatically parameterized)</param>
    /// <returns>Collection of menu items whose names contain the search term, ordered by name</returns>
    Task<IEnumerable<MenuItem>> SearchByNameAsync(string searchTerm);
}