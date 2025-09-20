using Microsoft.AspNetCore.Mvc;
using QuickBite.API.DTOs;
using QuickBite.API.Models;
using QuickBite.API.Services;

namespace QuickBite.API.Controllers;

/// <summary>
/// REST API controller for managing restaurant menu items.
/// Provides CRUD operations for menu items with comprehensive error handling and validation.
/// </summary>
/// <remarks>
/// This controller handles all menu item operations including creation, retrieval, updating, and deletion.
/// All endpoints follow REST conventions and return appropriate HTTP status codes.
/// Supports filtering by category and availability status for GET operations.
/// </remarks>
[ApiController]
[Route("api/menu-items")]
public class MenuItemsController : ControllerBase
{
    private readonly IMenuItemService _menuItemService;

    /// <summary>
    /// Initializes a new instance of the MenuItemsController class.
    /// </summary>
    /// <param name="menuItemService">The menu item service for business logic operations</param>
    /// <exception cref="ArgumentNullException">Thrown when menuItemService is null</exception>
    public MenuItemsController(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService ?? throw new ArgumentNullException(nameof(menuItemService));
    }

    /// <summary>
    /// Creates a new menu item in the restaurant's menu.
    /// </summary>
    /// <param name="request">The menu item creation request containing all required details</param>
    /// <returns>The created menu item with generated ID and timestamps</returns>
    /// <response code="201">Menu item was created successfully</response>
    /// <response code="400">Invalid request data or validation errors</response>
    /// <response code="500">Internal server error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /api/menu-items
    ///     {
    ///         "name": "Margherita Pizza",
    ///         "description": "Classic pizza with tomato, mozzarella, and basil",
    ///         "category": "mains",
    ///         "price": 14.99,
    ///         "dietaryTag": "vegetarian"
    ///     }
    /// 
    /// </remarks>
    [HttpPost]
    public async Task<ActionResult<MenuItemResponse>> CreateMenuItem([FromBody] MenuItemRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .SelectMany(x => x.Value!.Errors)
                .Select(x => x.ErrorMessage)
                .ToList();

            var errorResponse = new ErrorResponse
            {
                Error = "Validation Error",
                Message = "Request data is invalid",
                Details = errors,
                Timestamp = DateTime.UtcNow,
                RequestId = HttpContext.TraceIdentifier
            };

            return BadRequest(errorResponse);
        }

        var menuItem = new MenuItem
        {
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            Price = request.Price,
            DietaryTag = request.DietaryTag,
            Available = true // Default as per PRD
        };

        var createdMenuItem = await _menuItemService.CreateMenuItemAsync(menuItem);
        
        var response = new MenuItemResponse
        {
            Id = createdMenuItem.Id,
            Name = createdMenuItem.Name,
            Description = createdMenuItem.Description,
            Category = createdMenuItem.Category,
            Price = createdMenuItem.Price,
            DietaryTag = createdMenuItem.DietaryTag,
            Available = createdMenuItem.Available,
            CreatedAt = createdMenuItem.CreatedAt,
            UpdatedAt = createdMenuItem.UpdatedAt
        };

        return CreatedAtAction(nameof(GetMenuItemById), new { id = response.Id }, response);
    }

    /// <summary>
    /// Retrieves all menu items with optional filtering by category and availability.
    /// </summary>
    /// <param name="category">Optional category filter (e.g., "appetizers", "mains", "desserts", "beverages")</param>
    /// <param name="available">Optional availability filter (true for available items only, false for unavailable items, null for all items)</param>
    /// <returns>A collection of menu items matching the specified criteria</returns>
    /// <response code="200">Menu items retrieved successfully</response>
    /// <response code="500">Internal server error occurred</response>
    /// <remarks>
    /// Sample requests:
    /// 
    ///     GET /api/menu-items
    ///     GET /api/menu-items?category=mains
    ///     GET /api/menu-items?available=true
    ///     GET /api/menu-items?category=appetizers&amp;available=true
    /// 
    /// Valid categories: appetizers, mains, desserts, beverages
    /// </remarks>
    [HttpGet]
    public async Task<ActionResult<MenuItemsResponse>> GetAllMenuItems(
        [FromQuery] string? category = null,
        [FromQuery] bool? available = null)
    {
        var menuItems = await _menuItemService.GetAllMenuItemsAsync(category, available);
        
        var menuItemResponses = menuItems.Select(item => new MenuItemResponse
        {
            Id = item.Id,
            Name = item.Name,
            Description = item.Description,
            Category = item.Category,
            Price = item.Price,
            DietaryTag = item.DietaryTag,
            Available = item.Available,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt
        }).ToList();

        var response = new MenuItemsResponse
        {
            Data = menuItemResponses,
            Total = menuItemResponses.Count
        };

        return Ok(response);
    }

    /// <summary>
    /// Retrieves a specific menu item by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the menu item (must be a positive integer)</param>
    /// <returns>The menu item details if found</returns>
    /// <response code="200">Menu item found and returned successfully</response>
    /// <response code="400">Invalid menu item ID provided</response>
    /// <response code="404">Menu item not found</response>
    /// <response code="500">Internal server error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     GET /api/menu-items/1
    /// 
    /// The ID must be a positive integer. Returns detailed information about the menu item
    /// including name, description, category, price, dietary tags, and availability status.
    /// </remarks>
    [HttpGet("{id}")]
    public async Task<ActionResult<MenuItemResponse>> GetMenuItemById(int id)
    {
        if (id <= 0)
        {
            var errorResponse = new ErrorResponse
            {
                Error = "Invalid Request",
                Message = "Invalid menu item ID",
                Details = new List<string> { "Menu item ID must be a positive integer" },
                Timestamp = DateTime.UtcNow,
                RequestId = HttpContext.TraceIdentifier
            };
            return BadRequest(errorResponse);
        }

        var menuItem = await _menuItemService.GetMenuItemByIdAsync(id);
        
        if (menuItem == null)
        {
            return NotFound();
        }

        var response = new MenuItemResponse
        {
            Id = menuItem.Id,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Category = menuItem.Category,
            Price = menuItem.Price,
            DietaryTag = menuItem.DietaryTag,
            Available = menuItem.Available,
            CreatedAt = menuItem.CreatedAt,
            UpdatedAt = menuItem.UpdatedAt
        };

        return Ok(response);
    }

    /// <summary>
    /// Updates an existing menu item with new information.
    /// </summary>
    /// <param name="id">The unique identifier of the menu item to update (must be a positive integer)</param>
    /// <param name="request">The updated menu item data</param>
    /// <returns>The updated menu item with new information and updated timestamp</returns>
    /// <response code="200">Menu item updated successfully</response>
    /// <response code="400">Invalid request data, validation errors, or invalid ID</response>
    /// <response code="404">Menu item not found</response>
    /// <response code="500">Internal server error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     PUT /api/menu-items/1
    ///     {
    ///         "name": "Updated Margherita Pizza",
    ///         "description": "Updated classic pizza with fresh tomato, mozzarella, and basil",
    ///         "category": "mains",
    ///         "price": 16.99,
    ///         "dietaryTag": "vegetarian"
    ///     }
    /// 
    /// All fields in the request body are required. The update operation replaces
    /// all existing data with the provided values.
    /// </remarks>
    [HttpPut("{id}")]
    public async Task<ActionResult<MenuItemResponse>> UpdateMenuItem(int id, [FromBody] MenuItemRequest request)
    {
        if (id <= 0)
        {
            var errorResponse = new ErrorResponse
            {
                Error = "Invalid Request",
                Message = "Invalid menu item ID",
                Details = new List<string> { "Menu item ID must be a positive integer" },
                Timestamp = DateTime.UtcNow,
                RequestId = HttpContext.TraceIdentifier
            };
            return BadRequest(errorResponse);
        }

        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .SelectMany(x => x.Value!.Errors)
                .Select(x => x.ErrorMessage)
                .ToList();

            var errorResponse = new ErrorResponse
            {
                Error = "Validation Error",
                Message = "Request data is invalid",
                Details = errors,
                Timestamp = DateTime.UtcNow,
                RequestId = HttpContext.TraceIdentifier
            };

            return BadRequest(errorResponse);
        }

        var menuItem = new MenuItem
        {
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            Price = request.Price,
            DietaryTag = request.DietaryTag,
            Available = true
        };

        var updatedMenuItem = await _menuItemService.UpdateMenuItemAsync(id, menuItem);
        
        if (updatedMenuItem == null)
        {
            return NotFound();
        }

        var response = new MenuItemResponse
        {
            Id = updatedMenuItem.Id,
            Name = updatedMenuItem.Name,
            Description = updatedMenuItem.Description,
            Category = updatedMenuItem.Category,
            Price = updatedMenuItem.Price,
            DietaryTag = updatedMenuItem.DietaryTag,
            Available = updatedMenuItem.Available,
            CreatedAt = updatedMenuItem.CreatedAt,
            UpdatedAt = updatedMenuItem.UpdatedAt
        };

        return Ok(response);
    }

    /// <summary>
    /// Deletes a specific menu item from the system.
    /// </summary>
    /// <param name="id">The unique identifier of the menu item to delete (must be a positive integer)</param>
    /// <returns>No content if deletion was successful</returns>
    /// <response code="204">Menu item deleted successfully</response>
    /// <response code="400">Invalid ID provided (must be a positive integer)</response>
    /// <response code="404">Menu item not found</response>
    /// <response code="500">Internal server error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     DELETE /api/menu-items/1
    /// 
    /// This operation permanently removes the menu item from the system.
    /// Once deleted, the menu item cannot be recovered and the ID cannot be reused.
    /// Ensure you have appropriate permissions before performing this operation.
    /// </remarks>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteMenuItem(int id)
    {
        if (id <= 0)
        {
            var errorResponse = new ErrorResponse
            {
                Error = "Invalid Request",
                Message = "Invalid menu item ID",
                Details = new List<string> { "Menu item ID must be a positive integer" },
                Timestamp = DateTime.UtcNow,
                RequestId = HttpContext.TraceIdentifier
            };
            return BadRequest(errorResponse);
        }

        var deleted = await _menuItemService.DeleteMenuItemAsync(id);
        
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    /// <summary>
    /// Searches for menu items by name using secure parameterized queries for partial matching.
    /// </summary>
    /// <param name="searchTerm">The search term to match against menu item names (case-insensitive, minimum 1 character, automatically sanitized)</param>
    /// <returns>Collection of menu items whose names contain the search term</returns>
    /// <response code="200">Menu items found matching the search criteria</response>
    /// <response code="400">Invalid search term (empty, null, or whitespace)</response>
    /// <response code="500">Internal server error occurred</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     GET /api/menu-items/search?searchTerm=pizza
    /// 
    /// This endpoint performs a case-insensitive partial match search against menu item names.
    /// It uses parameterized LINQ queries with Entity Framework ORM for security and performance.
    /// All queries are automatically parameterized to prevent SQL injection attacks.
    /// Returns all menu items whose names contain the search term, ordered by name.
    /// 
    /// Security Features:
    /// - Automatic input sanitization and trimming
    /// - Parameterized queries prevent SQL injection
    /// - Case-insensitive matching using ORM methods
    /// 
    /// Example responses:
    /// - "pizza" matches "Margherita Pizza", "Pepperoni Pizza", "Pizza Marinara"
    /// - "burger" matches "Cheese Burger", "Veggie Burger", "Classic Hamburger"
    /// </remarks>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<MenuItemResponse>>> SearchMenuItems([FromQuery] string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            var errorResponse = new ErrorResponse
            {
                Error = "Invalid Request",
                Message = "Search term is required",
                Details = new List<string> { "Search term cannot be null, empty, or whitespace" },
                Timestamp = DateTime.UtcNow,
                RequestId = HttpContext.TraceIdentifier
            };
            return BadRequest(errorResponse);
        }

        try
        {
            var menuItems = await _menuItemService.SearchMenuItemsByNameAsync(searchTerm);
            
            var response = menuItems.Select(menuItem => new MenuItemResponse
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Description = menuItem.Description,
                Category = menuItem.Category,
                Price = menuItem.Price,
                Available = menuItem.Available,
                DietaryTag = menuItem.DietaryTag,
                CreatedAt = menuItem.CreatedAt,
                UpdatedAt = menuItem.UpdatedAt
            });
            
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            var errorResponse = new ErrorResponse
            {
                Error = "Invalid Request",
                Message = ex.Message,
                Details = new List<string> { "Please provide a valid search term" },
                Timestamp = DateTime.UtcNow,
                RequestId = HttpContext.TraceIdentifier
            };
            return BadRequest(errorResponse);
        }
    }
}