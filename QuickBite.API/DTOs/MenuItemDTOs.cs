using System.ComponentModel.DataAnnotations;

namespace QuickBite.API.DTOs;

public record MenuItemRequest
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 100 characters")]
    public string Name { get; init; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string Description { get; init; } = string.Empty;

    [Required(ErrorMessage = "Category is required")]
    [RegularExpression("^(appetizers|mains|desserts|beverages)$", ErrorMessage = "Category must be one of: appetizers, mains, desserts, beverages")]
    public string Category { get; init; } = string.Empty;

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; init; }

    [RegularExpression("^(vegetarian|vegan|gluten-free|dairy-free|none)$", ErrorMessage = "DietaryTag must be one of: vegetarian, vegan, gluten-free, dairy-free, none")]
    public string DietaryTag { get; init; } = "none";
}

public record MenuItemResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string DietaryTag { get; init; } = string.Empty;
    public bool Available { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record MenuItemsResponse
{
    public List<MenuItemResponse> Data { get; init; } = new();
    public int Total { get; init; }
}

public record ErrorResponse
{
    public string Error { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public List<string> Details { get; init; } = new();
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public string RequestId { get; init; } = string.Empty;
}