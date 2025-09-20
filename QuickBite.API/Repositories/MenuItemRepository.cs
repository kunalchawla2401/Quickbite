using Microsoft.EntityFrameworkCore;
using QuickBite.API.Data;
using QuickBite.API.Models;

namespace QuickBite.API.Repositories;

/// <summary>
/// Entity Framework implementation of the MenuItem repository.
/// Handles all database operations for menu items.
/// </summary>
public class MenuItemRepository : IMenuItemRepository
{
    private readonly QuickBiteDbContext _context;

    public MenuItemRepository(QuickBiteDbContext context)
    {
        _context = context;
    }

    public async Task<MenuItem> CreateAsync(MenuItem menuItem)
    {
        menuItem.CreatedAt = DateTime.UtcNow;
        menuItem.UpdatedAt = DateTime.UtcNow;
        
        _context.MenuItems.Add(menuItem);
        await _context.SaveChangesAsync();
        
        return menuItem;
    }

    public async Task<IEnumerable<MenuItem>> GetAllAsync(string? category = null, bool? available = null)
    {
        var query = _context.MenuItems.AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(m => m.Category == category);
        }

        if (available.HasValue)
        {
            query = query.Where(m => m.Available == available.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<MenuItem?> GetByIdAsync(int id)
    {
        return await _context.MenuItems.FindAsync(id);
    }

    public async Task<MenuItem?> UpdateAsync(int id, MenuItem menuItem)
    {
        var existingItem = await _context.MenuItems.FindAsync(id);
        if (existingItem == null)
        {
            return null;
        }

        // Update properties
        existingItem.Name = menuItem.Name;
        existingItem.Description = menuItem.Description;
        existingItem.Category = menuItem.Category;
        existingItem.Price = menuItem.Price;
        existingItem.DietaryTag = menuItem.DietaryTag;
        existingItem.Available = menuItem.Available;
        existingItem.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        
        return existingItem;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var menuItem = await _context.MenuItems.FindAsync(id);
        if (menuItem == null)
        {
            return false;
        }

        _context.MenuItems.Remove(menuItem);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.MenuItems.AnyAsync(m => m.Id == id);
    }

    public async Task<IEnumerable<MenuItem>> SearchByNameAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return new List<MenuItem>();
        }

        // Using parameterized LINQ query with Contains method for safe partial matching
        // This approach uses ORM methods and automatically creates parameterized SQL queries
        // preventing SQL injection while providing case-insensitive search functionality
        var normalizedSearchTerm = searchTerm.Trim();
        
        return await _context.MenuItems
            .Where(m => m.Name.ToLower().Contains(normalizedSearchTerm.ToLower()))
            .OrderBy(m => m.Name)
            .ToListAsync();
    }
}