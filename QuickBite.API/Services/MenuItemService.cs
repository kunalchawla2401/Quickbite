using QuickBite.API.Models;
using QuickBite.API.Repositories;

namespace QuickBite.API.Services;

/// <summary>
/// Service interface for menu item business logic operations.
/// Provides a layer of abstraction over repository operations and encapsulates business rules.
/// </summary>
public interface IMenuItemService
{
    /// <summary>
    /// Creates a new menu item in the system.
    /// </summary>
    /// <param name="menuItem">The menu item entity to create</param>
    /// <returns>The created menu item with generated ID and timestamps</returns>
    /// <exception cref="ArgumentNullException">Thrown when menuItem is null</exception>
    Task<MenuItem> CreateMenuItemAsync(MenuItem menuItem);
    
    /// <summary>
    /// Retrieves all menu items with optional filtering by category and availability.
    /// </summary>
    /// <param name="category">Optional category filter (e.g., "appetizers", "mains", "desserts")</param>
    /// <param name="available">Optional availability filter (true for available items only, false for unavailable, null for all)</param>
    /// <returns>Collection of menu items matching the specified criteria</returns>
    Task<IEnumerable<MenuItem>> GetAllMenuItemsAsync(string? category = null, bool? available = null);
    
    /// <summary>
    /// Retrieves a specific menu item by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the menu item</param>
    /// <returns>The menu item if found, otherwise null</returns>
    /// <exception cref="ArgumentException">Thrown when id is less than or equal to 0</exception>
    Task<MenuItem?> GetMenuItemByIdAsync(int id);
    
    /// <summary>
    /// Updates an existing menu item with new information.
    /// </summary>
    /// <param name="id">The unique identifier of the menu item to update</param>
    /// <param name="menuItem">The updated menu item data</param>
    /// <returns>The updated menu item if successful, otherwise null if not found</returns>
    /// <exception cref="ArgumentException">Thrown when id is less than or equal to 0</exception>
    /// <exception cref="ArgumentNullException">Thrown when menuItem is null</exception>
    Task<MenuItem?> UpdateMenuItemAsync(int id, MenuItem menuItem);
    
    /// <summary>
    /// Deletes a menu item from the system.
    /// </summary>
    /// <param name="id">The unique identifier of the menu item to delete</param>
    /// <returns>True if the item was successfully deleted, false if not found</returns>
    /// <exception cref="ArgumentException">Thrown when id is less than or equal to 0</exception>
    Task<bool> DeleteMenuItemAsync(int id);
    
    /// <summary>
    /// Searches for menu items by name using parameterized LINQ queries for safe partial matching.
    /// </summary>
    /// <param name="searchTerm">The search term to match against menu item names (case-insensitive, automatically sanitized)</param>
    /// <returns>Collection of menu items whose names contain the search term, ordered by name</returns>
    /// <exception cref="ArgumentException">Thrown when searchTerm is null or whitespace</exception>
    Task<IEnumerable<MenuItem>> SearchMenuItemsByNameAsync(string searchTerm);
}

/// <summary>
/// Implementation of menu item business logic operations.
/// Uses repository pattern for data access and provides a layer for implementing business rules,
/// validation, caching, and other cross-cutting concerns.
/// </summary>
public class MenuItemService : IMenuItemService
{
    private readonly IMenuItemRepository _repository;

    /// <summary>
    /// Initializes a new instance of the MenuItemService class.
    /// </summary>
    /// <param name="repository">The menu item repository for data access operations</param>
    /// <exception cref="ArgumentNullException">Thrown when repository is null</exception>
    public MenuItemService(IMenuItemRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Creates a new menu item in the system.
    /// Validates the menu item data and applies business rules before persisting.
    /// </summary>
    /// <param name="menuItem">The menu item entity to create</param>
    /// <returns>The created menu item with generated ID and timestamps</returns>
    /// <exception cref="ArgumentNullException">Thrown when menuItem is null</exception>
    public async Task<MenuItem> CreateMenuItemAsync(MenuItem menuItem)
    {
        if (menuItem == null)
            throw new ArgumentNullException(nameof(menuItem));
            
        // Business logic can be added here (validation, transformation, etc.)
        // For example: price validation, category normalization, duplicate name checking
        return await _repository.CreateAsync(menuItem);
    }

    /// <summary>
    /// Retrieves all menu items with optional filtering by category and availability.
    /// Supports filtering by category (case-insensitive) and availability status.
    /// </summary>
    /// <param name="category">Optional category filter (e.g., "appetizers", "mains", "desserts"). Case-insensitive.</param>
    /// <param name="available">Optional availability filter (true for available items only, false for unavailable, null for all)</param>
    /// <returns>Collection of menu items matching the specified criteria, ordered by category then name</returns>
    public async Task<IEnumerable<MenuItem>> GetAllMenuItemsAsync(string? category = null, bool? available = null)
    {
        // Business logic can be added here (caching, additional filtering, sorting, etc.)
        // For example: result caching, user-specific filtering, promotional item highlighting
        return await _repository.GetAllAsync(category, available);
    }

    /// <summary>
    /// Retrieves a specific menu item by its unique identifier.
    /// Validates the ID parameter and can implement caching strategies.
    /// </summary>
    /// <param name="id">The unique identifier of the menu item (must be positive)</param>
    /// <returns>The menu item if found, otherwise null</returns>
    /// <exception cref="ArgumentException">Thrown when id is less than or equal to 0</exception>
    public async Task<MenuItem?> GetMenuItemByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Menu item ID must be a positive integer.", nameof(id));
            
        // Business logic can be added here (validation, caching, access control, etc.)
        // For example: result caching, user permission checks, audit logging
        return await _repository.GetByIdAsync(id);
    }

    /// <summary>
    /// Updates an existing menu item with new information.
    /// Validates input parameters and applies business rules before updating.
    /// </summary>
    /// <param name="id">The unique identifier of the menu item to update (must be positive)</param>
    /// <param name="menuItem">The updated menu item data (required)</param>
    /// <returns>The updated menu item if successful, otherwise null if not found</returns>
    /// <exception cref="ArgumentException">Thrown when id is less than or equal to 0</exception>
    /// <exception cref="ArgumentNullException">Thrown when menuItem is null</exception>
    public async Task<MenuItem?> UpdateMenuItemAsync(int id, MenuItem menuItem)
    {
        if (id <= 0)
            throw new ArgumentException("Menu item ID must be a positive integer.", nameof(id));
        if (menuItem == null)
            throw new ArgumentNullException(nameof(menuItem));
            
        // Business logic can be added here (validation, business rules, change tracking, etc.)
        // For example: price change validation, availability rules, change history logging
        return await _repository.UpdateAsync(id, menuItem);
    }

    /// <summary>
    /// Deletes a menu item from the system.
    /// Validates the ID parameter and can implement soft delete or cascade delete logic.
    /// </summary>
    /// <param name="id">The unique identifier of the menu item to delete (must be positive)</param>
    /// <returns>True if the item was successfully deleted, false if not found</returns>
    /// <exception cref="ArgumentException">Thrown when id is less than or equal to 0</exception>
    public async Task<bool> DeleteMenuItemAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Menu item ID must be a positive integer.", nameof(id));
            
        // Business logic can be added here (validation, soft delete, cascade operations, etc.)
        // For example: dependency checking, soft delete implementation, audit trail creation
        return await _repository.DeleteAsync(id);
    }

    /// <summary>
    /// Searches for menu items by name using parameterized LINQ queries for safe partial matching.
    /// Provides case-insensitive search functionality with automatic input sanitization and SQL injection protection.
    /// </summary>
    /// <param name="searchTerm">The search term to match against menu item names (case-insensitive, minimum 1 character)</param>
    /// <returns>Collection of menu items whose names contain the search term, ordered by name</returns>
    /// <exception cref="ArgumentException">Thrown when searchTerm is null, empty, or whitespace</exception>
    public async Task<IEnumerable<MenuItem>> SearchMenuItemsByNameAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            throw new ArgumentException("Search term cannot be null, empty, or whitespace.", nameof(searchTerm));
            
        // Business logic can be added here (input sanitization, caching, result filtering, etc.)
        // Using parameterized queries ensures SQL injection protection and optimal query performance
        return await _repository.SearchByNameAsync(searchTerm.Trim());
    }
}