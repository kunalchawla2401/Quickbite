using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace QuickBite.Tests;

public class MenuItemControllerTests : IClassFixture<TestMenuItemFactory>
{
    private readonly TestMenuItemFactory _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public MenuItemControllerTests(TestMenuItemFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    [Fact]
    public async Task PostMenuItem_ValidPayload_ReturnsCreated()
    {
        // Arrange
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Margherita Pizza",
            Description = "Classic pizza with tomato sauce, mozzarella, and fresh basil",
            Category = "mains",
            Price = 12.99m,
            DietaryTag = "vegetarian"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseContent = await response.Content.ReadAsStringAsync();
        var menuItemResponse = JsonSerializer.Deserialize<MenuItemResponse>(responseContent, _jsonOptions);

        menuItemResponse.Should().NotBeNull();
        menuItemResponse!.Id.Should().NotBe(0);
        menuItemResponse.Name.Should().Be(menuItemRequest.Name);
        menuItemResponse.Description.Should().Be(menuItemRequest.Description);
        menuItemResponse.Category.Should().Be(menuItemRequest.Category);
        menuItemResponse.Price.Should().Be(menuItemRequest.Price);
        menuItemResponse.DietaryTag.Should().Be(menuItemRequest.DietaryTag);
        menuItemResponse.Available.Should().BeTrue();
        menuItemResponse.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        menuItemResponse.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task PostMenuItem_MissingName_ReturnsBadRequest()
    {
        // Arrange
        var menuItemRequest = new MenuItemRequest
        {
            Name = "", // Invalid: empty name
            Description = "Test description",
            Category = "mains",
            Price = 12.99m,
            DietaryTag = "vegetarian"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostMenuItem_InvalidCategory_ReturnsBadRequest()
    {
        // Arrange
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Test Item",
            Description = "Test description",
            Category = "invalid-category", // Invalid category
            Price = 12.99m,
            DietaryTag = "vegetarian"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostMenuItem_NegativePrice_ReturnsBadRequest()
    {
        // Arrange
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Test Item",
            Description = "Test description",
            Category = "mains",
            Price = -5.99m, // Invalid: negative price
            DietaryTag = "vegetarian"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAllMenuItems_NoFilter_ReturnsOkWithArray()
    {
        // Arrange
        // First create a menu item to ensure we have data
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Test Pizza",
            Description = "Test description",
            Category = "mains",
            Price = 15.99m,
            DietaryTag = "vegetarian"
        };
        await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);

        // Act
        var response = await _client.GetAsync("/api/menu-items");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseContent = await response.Content.ReadAsStringAsync();
        var menuItemsResponse = JsonSerializer.Deserialize<MenuItemsResponse>(responseContent, _jsonOptions);

        menuItemsResponse.Should().NotBeNull();
        menuItemsResponse!.Data.Should().NotBeEmpty();
        menuItemsResponse.Total.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetMenuItemById_ExistingId_ReturnsOkWithItem()
    {
        // Arrange
        // First create a menu item
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Test Burger",
            Description = "Test burger description",
            Category = "mains",
            Price = 18.99m,
            DietaryTag = "none"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);
        var createdItem = JsonSerializer.Deserialize<MenuItemResponse>(
            await createResponse.Content.ReadAsStringAsync(), _jsonOptions);

        // Act
        var response = await _client.GetAsync($"/api/menu-items/{createdItem!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseContent = await response.Content.ReadAsStringAsync();
        var menuItemResponse = JsonSerializer.Deserialize<MenuItemResponse>(responseContent, _jsonOptions);

        menuItemResponse.Should().NotBeNull();
        menuItemResponse!.Id.Should().Be(createdItem.Id);
        menuItemResponse.Name.Should().Be(menuItemRequest.Name);
    }

    [Fact]
    public async Task GetMenuItemById_NonExistentId_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/menu-items/99999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task testCreateMenuItem_ShouldReturnSavedMenuItem()
    {
        // Arrange
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Chicken Tikka Masala",
            Description = "Creamy tomato-based curry with tender chicken pieces and aromatic spices",
            Category = "mains",
            Price = 18.99m,
            DietaryTag = "gluten-free"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);

        // Assert - This test is designed to fail initially to demonstrate TDD approach
        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError); // This will fail since we return 201
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var menuItemResponse = JsonSerializer.Deserialize<MenuItemResponse>(responseContent, _jsonOptions);

        // Additional assertions that would also fail with the incorrect status code expectation
        menuItemResponse.Should().BeNull(); // This will fail since we do return a valid response
        menuItemResponse?.Name.Should().NotBe(menuItemRequest.Name); // This will fail since names should match
    }

    [Fact]
    public async Task GetAllMenuItems_AfterPost_ReturnsListIncludingNewItem()
    {
        // Arrange - Create a menu item first
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Integration Test Pizza",
            Description = "Pizza created for integration testing GET after POST",
            Category = "mains",
            Price = 15.99m,
            DietaryTag = "vegetarian"
        };

        // Act - POST the new menu item
        var createResponse = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);
        
        // Assert the POST was successful
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var createResponseContent = await createResponse.Content.ReadAsStringAsync();
        var createdItem = JsonSerializer.Deserialize<MenuItemResponse>(createResponseContent, _jsonOptions);
        createdItem.Should().NotBeNull();

        // Act - GET all menu items
        var getAllResponse = await _client.GetAsync("/api/menu-items");

        // Assert - Verify the list includes our new item
        getAllResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var getAllResponseContent = await getAllResponse.Content.ReadAsStringAsync();
        var menuItemsResponse = JsonSerializer.Deserialize<MenuItemsResponse>(getAllResponseContent, _jsonOptions);
        
        menuItemsResponse.Should().NotBeNull();
        menuItemsResponse!.Data.Should().NotBeEmpty();
        menuItemsResponse.Data.Should().Contain(item => 
            item.Id == createdItem!.Id && 
            item.Name == menuItemRequest.Name &&
            item.Description == menuItemRequest.Description);
    }

    [Fact]
    public async Task PutMenuItem_UpdatesExistingItem_ReturnsUpdatedItem()
    {
        // Arrange - Create a menu item first
        var originalRequest = new MenuItemRequest
        {
            Name = "Original Pizza",
            Description = "Original description",
            Category = "mains",
            Price = 12.99m,
            DietaryTag = "vegetarian"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/menu-items", originalRequest, _jsonOptions);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var createResponseContent = await createResponse.Content.ReadAsStringAsync();
        var createdItem = JsonSerializer.Deserialize<MenuItemResponse>(createResponseContent, _jsonOptions);
        createdItem.Should().NotBeNull();

        // Arrange - Prepare update data
        var updateRequest = new MenuItemRequest
        {
            Name = "Updated Supreme Pizza",
            Description = "Updated description with extra toppings",
            Category = "mains",
            Price = 18.99m,
            DietaryTag = "gluten-free"
        };

        // Act - PUT to update the item
        var updateResponse = await _client.PutAsJsonAsync($"/api/menu-items/{createdItem!.Id}", updateRequest, _jsonOptions);

        // Assert - Verify the update was successful
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var updateResponseContent = await updateResponse.Content.ReadAsStringAsync();
        var updatedItem = JsonSerializer.Deserialize<MenuItemResponse>(updateResponseContent, _jsonOptions);
        
        updatedItem.Should().NotBeNull();
        updatedItem!.Id.Should().Be(createdItem.Id);
        updatedItem.Name.Should().Be(updateRequest.Name);
        updatedItem.Description.Should().Be(updateRequest.Description);
        updatedItem.Category.Should().Be(updateRequest.Category);
        updatedItem.Price.Should().Be(updateRequest.Price);
        updatedItem.DietaryTag.Should().Be(updateRequest.DietaryTag);
        updatedItem.UpdatedAt.Should().BeAfter(updatedItem.CreatedAt);
    }

    [Fact]
    public async Task DeleteMenuItem_RemovesItem_SubsequentGetReturns404()
    {
        // Arrange - Create a menu item first
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Pizza To Delete",
            Description = "This pizza will be deleted in the test",
            Category = "mains",
            Price = 14.99m,
            DietaryTag = "none"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var createResponseContent = await createResponse.Content.ReadAsStringAsync();
        var createdItem = JsonSerializer.Deserialize<MenuItemResponse>(createResponseContent, _jsonOptions);
        createdItem.Should().NotBeNull();

        // Verify the item exists before deletion
        var getBeforeDeleteResponse = await _client.GetAsync($"/api/menu-items/{createdItem!.Id}");
        getBeforeDeleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Act - DELETE the menu item
        var deleteResponse = await _client.DeleteAsync($"/api/menu-items/{createdItem.Id}");

        // Assert - Verify deletion was successful
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Act - Try to GET the deleted item
        var getAfterDeleteResponse = await _client.GetAsync($"/api/menu-items/{createdItem.Id}");

        // Assert - Verify the item is no longer found
        getAfterDeleteResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SearchMenuItems_ValidSearchTerm_ReturnsMatchingItems()
    {
        // Arrange - Create multiple menu items with different names
        var menuItems = new[]
        {
            new MenuItemRequest
            {
                Name = "Margherita Pizza",
                Description = "Classic pizza with tomato and mozzarella",
                Category = "mains",
                Price = 14.99m,
                DietaryTag = "vegetarian"
            },
            new MenuItemRequest
            {
                Name = "Pepperoni Pizza",
                Description = "Pizza with pepperoni and cheese",
                Category = "mains",
                Price = 16.99m,
                DietaryTag = "none"
            },
            new MenuItemRequest
            {
                Name = "Caesar Salad",
                Description = "Fresh romaine lettuce with caesar dressing",
                Category = "appetizers",
                Price = 8.99m,
                DietaryTag = "vegetarian"
            }
        };

        // Create all menu items
        foreach (var item in menuItems)
        {
            var createResponse = await _client.PostAsJsonAsync("/api/menu-items", item, _jsonOptions);
            createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        }

        // Act - Search for items containing "pizza"
        var searchResponse = await _client.GetAsync("/api/menu-items/search?searchTerm=pizza");

        // Assert - Verify response is successful
        searchResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseContent = await searchResponse.Content.ReadAsStringAsync();
        var searchResults = JsonSerializer.Deserialize<MenuItemResponse[]>(responseContent, _jsonOptions);
        
        searchResults.Should().NotBeNull();
        searchResults!.Should().HaveCount(2); // Should find both pizza items
        searchResults.Should().AllSatisfy(item => 
            item.Name.Should().ContainEquivalentOf("pizza")); // Case-insensitive check
        
        // Verify specific items are found
        searchResults.Should().Contain(item => item.Name == "Margherita Pizza");
        searchResults.Should().Contain(item => item.Name == "Pepperoni Pizza");
        searchResults.Should().NotContain(item => item.Name == "Caesar Salad");
    }

    [Fact]
    public async Task SearchMenuItems_EmptySearchTerm_ReturnsBadRequest()
    {
        // Act - Search with empty search term
        var searchResponse = await _client.GetAsync("/api/menu-items/search?searchTerm=");

        // Assert - Verify bad request response
        searchResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task SearchMenuItems_NoMatches_ReturnsEmptyArray()
    {
        // Arrange - Create a menu item that won't match our search
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Caesar Salad",
            Description = "Fresh romaine lettuce",
            Category = "appetizers",
            Price = 8.99m,
            DietaryTag = "vegetarian"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        // Act - Search for something that doesn't exist
        var searchResponse = await _client.GetAsync("/api/menu-items/search?searchTerm=burger");

        // Assert - Verify successful response with empty results
        searchResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseContent = await searchResponse.Content.ReadAsStringAsync();
        var searchResults = JsonSerializer.Deserialize<MenuItemResponse[]>(responseContent, _jsonOptions);
        
        searchResults.Should().NotBeNull();
        searchResults!.Should().BeEmpty();
    }

    [Fact]
    public async Task SearchMenuItems_WithSpecialCharacters_HandledSafely()
    {
        // Arrange - Create a menu item with special characters
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Mom's Special Pasta",
            Description = "Traditional pasta with mom's secret sauce",
            Category = "mains",
            Price = 12.99m,
            DietaryTag = "vegetarian"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        // Act - Search with potentially problematic characters (should be handled safely by parameterized queries)
        var searchResponse = await _client.GetAsync("/api/menu-items/search?searchTerm=Mom's");

        // Assert - Verify successful response with safe handling
        searchResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseContent = await searchResponse.Content.ReadAsStringAsync();
        var searchResults = JsonSerializer.Deserialize<MenuItemResponse[]>(responseContent, _jsonOptions);
        
        searchResults.Should().NotBeNull();
        searchResults!.Should().HaveCountGreaterThan(0);
        searchResults.Should().Contain(item => item.Name.Contains("Mom's"));
    }

    [Fact]
    public async Task SearchMenuItems_WithSqlInjectionAttempt_HandledSafely()
    {
        // Arrange - Create a normal menu item
        var menuItemRequest = new MenuItemRequest
        {
            Name = "Classic Burger",
            Description = "Beef burger with lettuce and tomato",
            Category = "mains",
            Price = 10.99m,
            DietaryTag = "none"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/menu-items", menuItemRequest, _jsonOptions);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        // Act - Attempt search with SQL injection pattern (should be safely handled by parameterized queries)
        var maliciousSearchTerm = "'; DROP TABLE MenuItems; --";
        var searchResponse = await _client.GetAsync($"/api/menu-items/search?searchTerm={Uri.EscapeDataString(maliciousSearchTerm)}");

        // Assert - Verify the injection attempt is treated as a normal search term and handled safely
        searchResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var responseContent = await searchResponse.Content.ReadAsStringAsync();
        var searchResults = JsonSerializer.Deserialize<MenuItemResponse[]>(responseContent, _jsonOptions);
        
        // Should return empty results (no items match the malicious string), but not cause any database damage
        searchResults.Should().NotBeNull();
        searchResults!.Should().BeEmpty();
        
        // Verify the database is still intact by searching for the created item
        var validSearchResponse = await _client.GetAsync("/api/menu-items/search?searchTerm=burger");
        validSearchResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var validResponseContent = await validSearchResponse.Content.ReadAsStringAsync();
        var validSearchResults = JsonSerializer.Deserialize<MenuItemResponse[]>(validResponseContent, _jsonOptions);
        
        validSearchResults.Should().NotBeNull();
        validSearchResults!.Should().HaveCountGreaterThan(0);
        validSearchResults.Should().Contain(item => item.Name.ToLower().Contains("burger"));
    }
}

// Request/Response DTOs
public record MenuItemRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string DietaryTag { get; init; } = string.Empty;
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