# QuickBite – Food Menu Management API

## Overview

QuickBite is a RESTful API backend service for managing restaurant food menus. It provides CRUD operations for menu items, enabling restaurants to dynamically manage their offerings with real-time updates.

## Goals

- Build a scalable RESTful API for menu item management
- Implement complete CRUD operations with proper HTTP status codes
- Provide comprehensive data validation and error handling
- Enable easy integration with frontend applications
- Maintain high code quality through Test-Driven Development

## Non-goals

- User authentication and authorization (future enhancement)
- Payment processing integration
- Order management functionality
- Multi-restaurant support (single restaurant scope)
- Real-time notifications

## Target Users

- **Restaurant Managers**: Update menu items, prices, and availability
- **Frontend Developers**: Integrate menu data into web/mobile applications
- **Third-party Services**: Access menu data for delivery platforms

## MVP Feature List

### 1. Menu Item Management
- Create new menu items
- Retrieve all menu items
- Retrieve single menu item by ID
- Update existing menu items
- Delete menu items
- Filter items by category and availability

### 2. Data Validation
- Required field validation
- Price format validation
- Category enumeration validation
- Description length limits

### 3. Error Handling
- Proper HTTP status codes
- Structured error responses
- Input validation errors
- Resource not found handling

## Acceptance Criteria

### Menu Item CRUD Operations
- ✅ POST /api/menu-items creates new item and returns 201 with created item
- ✅ GET /api/menu-items returns 200 with array of all menu items
- ✅ GET /api/menu-items/:id returns 200 with single item or 404 if not found
- ✅ PUT /api/menu-items/:id updates item and returns 200 with updated item
- ✅ DELETE /api/menu-items/:id removes item and returns 204 no content
- ✅ GET /api/menu-items?category=appetizers filters items by category
- ✅ GET /api/menu-items?available=true filters items by availability status

### Data Validation
- ✅ Name field is required and must be 1-100 characters
- ✅ Price must be positive number with max 2 decimal places
- ✅ Category must be one of: appetizers, mains, desserts, beverages
- ✅ Description is optional but max 500 characters if provided
- ✅ Available field defaults to true if not specified

### Error Handling
- ✅ Returns 400 for invalid request data with detailed error messages
- ✅ Returns 404 for non-existent menu item IDs
- ✅ Returns 500 for server errors with generic error message
- ✅ All error responses include timestamp and request ID

## API Contract

### Base URL
```
http://localhost:3000/api
```

### Endpoints

#### Create Menu Item

**Request JSON:**
```json
{
  "name": "Margherita Pizza",
  "description": "Classic pizza with tomato sauce, mozzarella, and fresh basil",
  "price": 12.99,
  "category": "mains",
  "dietaryTag": "vegetarian"
}
```

**Curl Command:**
```bash
curl -X POST http://localhost:3000/api/menu-items \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Margherita Pizza",
    "description": "Classic pizza with tomato sauce, mozzarella, and fresh basil",
    "price": 12.99,
    "category": "mains",
    "dietaryTag": "vegetarian"
  }'
```

**Response: 201 Created**
```json
{
  "id": 1,
  "name": "Margherita Pizza",
  "description": "Classic pizza with tomato sauce, mozzarella, and fresh basil",
  "price": 12.99,
  "category": "mains",
  "dietaryTag": "vegetarian",
  "available": true,
  "createdAt": "2025-09-20T10:30:00Z",
  "updatedAt": "2025-09-20T10:30:00Z"
}
```

#### Get All Menu Items

**Request:**
```http
GET /api/menu-items?category=mains&available=true
```

**Response: 200 OK**
```json
{
  "data": [
    {
      "id": 1,
      "name": "Margherita Pizza",
      "description": "Classic pizza with tomato sauce, mozzarella, and fresh basil",
      "price": 12.99,
      "category": "mains",
      "dietaryTag": "vegetarian",
      "available": true,
      "createdAt": "2025-09-20T10:30:00Z",
      "updatedAt": "2025-09-20T10:30:00Z"
    },
    {
      "id": 2,
      "name": "Grilled Chicken",
      "description": "Herb-seasoned grilled chicken breast with garlic sauce",
      "price": 15.99,
      "category": "mains",
      "dietaryTag": "gluten-free",
      "available": true,
      "createdAt": "2025-09-20T11:00:00Z",
      "updatedAt": "2025-09-20T11:00:00Z"
    }
  ],
  "total": 2
}
```

#### Get Single Menu Item

**Request:**
```http
GET /api/menu-items/1
```

**Response: 200 OK**
```json
{
  "id": 1,
  "name": "Margherita Pizza",
  "description": "Classic pizza with tomato sauce, mozzarella, and fresh basil",
  "price": 12.99,
  "category": "mains",
  "dietaryTag": "vegetarian",
  "available": true,
  "createdAt": "2025-09-20T10:30:00Z",
  "updatedAt": "2025-09-20T10:30:00Z"
}
```

#### Update Menu Item
```http
PUT /api/menu-items/1
Content-Type: application/json

{
  "name": "Margherita Pizza",
  "description": "Classic pizza with tomato sauce, mozzarella, and fresh basil",
  "price": 13.99,
  "category": "mains",
  "available": false
}

Response: 200 OK
{
  "id": 1,
  "name": "Margherita Pizza",
  "description": "Classic pizza with tomato sauce, mozzarella, and fresh basil",
  "price": 13.99,
  "category": "mains",
  "available": false,
  "createdAt": "2025-09-20T10:30:00Z",
  "updatedAt": "2025-09-20T11:15:00Z"
}
```

#### Delete Menu Item
```http
DELETE /api/menu-items/1

Response: 204 No Content
```

#### Error Response Example
```http
POST /api/menu-items
Content-Type: application/json

{
  "name": "",
  "price": -5.00
}

Response: 400 Bad Request
{
  "error": "Validation Error",
  "message": "Request data is invalid",
  "details": [
    "Name is required and cannot be empty",
    "Price must be a positive number"
  ],
  "timestamp": "2025-09-20T10:30:00Z",
  "requestId": "req_123456"
}
```

## Database Schema

### SQLite Table Definition

```sql
CREATE TABLE menu_items (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL CHECK(length(name) >= 1 AND length(name) <= 100),
    description TEXT CHECK(length(description) <= 500),
    price DECIMAL(10,2) NOT NULL CHECK(price > 0),
    category TEXT NOT NULL CHECK(category IN ('appetizers', 'mains', 'desserts', 'beverages')),
    dietary_tag TEXT CHECK(dietary_tag IN ('vegetarian', 'vegan', 'gluten-free', 'dairy-free', 'none')),
    available BOOLEAN NOT NULL DEFAULT 1,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    updated_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Index for efficient filtering
CREATE INDEX idx_menu_items_category ON menu_items(category);
CREATE INDEX idx_menu_items_available ON menu_items(available);
CREATE INDEX idx_menu_items_category_available ON menu_items(category, available);
```

### Sample Data
```sql
INSERT INTO menu_items (name, description, price, category, dietary_tag, available) VALUES
('Caesar Salad', 'Fresh romaine lettuce with parmesan and croutons', 8.99, 'appetizers', 'vegetarian', 1),
('Grilled Salmon', 'Atlantic salmon with lemon herb seasoning', 18.99, 'mains', 'gluten-free', 1),
('Chocolate Cake', 'Rich chocolate cake with vanilla ice cream', 6.99, 'desserts', 'vegetarian', 1),
('Fresh Orange Juice', 'Freshly squeezed orange juice', 3.99, 'beverages', 'vegan', 1);
```

## TDD Workflow

### Tests to Write First

#### Unit Tests
- **Model Tests**: Menu item validation, price formatting, category validation
- **Repository Tests**: CRUD operations, filtering, error handling
- **Controller Tests**: Request handling, response formatting, status codes
- **Validation Tests**: Input validation, required fields, data types

#### Integration Tests
- **API Endpoint Tests**: Full request/response cycle for each endpoint
- **Database Integration**: Real database operations with test data
- **Error Scenario Tests**: Invalid data, missing resources, server errors
- **Filter Tests**: Category and availability filtering functionality

#### Test Structure Example
```javascript
// Example test cases to implement first
describe('MenuItem API', () => {
  describe('POST /api/menu-items', () => {
    it('should create menu item with valid data')
    it('should return 400 for missing required fields')
    it('should return 400 for invalid price')
    it('should return 400 for invalid category')
  })
  
  describe('GET /api/menu-items', () => {
    it('should return all menu items')
    it('should filter by category')
    it('should filter by availability')
  })
})
```

## Documentation

### Swagger/OpenAPI Integration

- **Swagger UI**: Available at `/api-docs` endpoint
- **OpenAPI 3.0**: Complete API specification with examples
- **Interactive Testing**: Test endpoints directly from documentation
- **Schema Validation**: Request/response schema definitions

### Documentation Sections
- API overview and authentication
- Endpoint descriptions with examples
- Request/response schemas
- Error code reference
- Rate limiting information

## Deployment

### Docker Configuration

#### Dockerfile
```dockerfile
FROM node:18-alpine
WORKDIR /app
COPY package*.json ./
RUN npm ci --only=production
COPY . .
EXPOSE 3000
CMD ["npm", "start"]
```

#### docker-compose.yml
```yaml
version: '3.8'
services:
  quickbite-api:
    build: .
    ports:
      - "3000:3000"
    environment:
      - NODE_ENV=production
      - DATABASE_PATH=/app/data/menu.db
    volumes:
      - ./data:/app/data
```

### Deployment Steps
- Build Docker image with application code
- Configure environment variables for production
- Set up persistent volume for SQLite database
- Configure reverse proxy (nginx) for SSL termination
- Implement health check endpoints for monitoring

## Security & Risks

### Security Considerations
- **Input Validation**: Sanitize all user inputs to prevent injection attacks
- **Rate Limiting**: Implement request rate limiting to prevent abuse
- **CORS Configuration**: Configure appropriate CORS headers for frontend integration
- **Error Information**: Avoid exposing sensitive server information in error messages
- **Database Security**: Use parameterized queries to prevent SQL injection

### Identified Risks
- **Data Loss**: SQLite file corruption or accidental deletion
- **Performance**: Single database file may become bottleneck under high load
- **Concurrency**: SQLite write locks may cause performance issues
- **Validation Bypass**: Client-side validation bypass could corrupt data
- **Resource Exhaustion**: Large description fields could consume memory

### Mitigation Strategies
- Regular database backups and integrity checks
- Implement database connection pooling
- Add comprehensive server-side validation
- Set up monitoring and alerting for API performance
- Plan migration path to PostgreSQL for scaling

## Suggested Tests

### Menu Item CRUD Operations Tests
- `PostMenuItem_ValidPayload_ReturnsCreated`: POST /api/menu-items with valid data returns 201 and response contains id and same name
- `GetAllMenuItems_NoFilter_ReturnsOkWithArray`: GET /api/menu-items returns 200 with array of all menu items
- `GetMenuItemById_ExistingId_ReturnsOkWithItem`: GET /api/menu-items/{id} with existing id returns 200 with single item
- `GetMenuItemById_NonExistentId_ReturnsNotFound`: GET /api/menu-items/{id} with non-existent id returns 404
- `PutMenuItem_ValidPayload_ReturnsOkWithUpdatedItem`: PUT /api/menu-items/{id} updates item and returns 200 with updated item
- `DeleteMenuItem_ExistingId_ReturnsNoContent`: DELETE /api/menu-items/{id} removes item and returns 204 no content
- `GetMenuItems_FilterByCategory_ReturnsFilteredItems`: GET /api/menu-items?category=appetizers filters items by category
- `GetMenuItems_FilterByAvailability_ReturnsAvailableItems`: GET /api/menu-items?available=true filters items by availability status

### Data Validation Tests
- `PostMenuItem_MissingName_ReturnsBadRequest`: POST /api/menu-items without name field returns 400 with validation error
- `PostMenuItem_EmptyName_ReturnsBadRequest`: POST /api/menu-items with empty name returns 400 with validation error
- `PostMenuItem_NameTooLong_ReturnsBadRequest`: POST /api/menu-items with name over 100 characters returns 400
- `PostMenuItem_MissingPrice_ReturnsBadRequest`: POST /api/menu-items without price field returns 400 with validation error
- `PostMenuItem_NegativePrice_ReturnsBadRequest`: POST /api/menu-items with negative price returns 400 with validation error
- `PostMenuItem_ZeroPrice_ReturnsBadRequest`: POST /api/menu-items with zero price returns 400 with validation error
- `PostMenuItem_PriceWithMoreThanTwoDecimals_ReturnsBadRequest`: POST /api/menu-items with price having more than 2 decimal places returns 400
- `PostMenuItem_InvalidPriceDataType_ReturnsBadRequest`: POST /api/menu-items with price as string returns 400 with validation error
- `PostMenuItem_MissingCategory_ReturnsBadRequest`: POST /api/menu-items without category field returns 400 with validation error
- `PostMenuItem_InvalidCategory_ReturnsBadRequest`: POST /api/menu-items with invalid category returns 400 with validation error
- `PostMenuItem_EmptyCategory_ReturnsBadRequest`: POST /api/menu-items with empty category returns 400 with validation error
- `PostMenuItem_DescriptionTooLong_ReturnsBadRequest`: POST /api/menu-items with description over 500 characters returns 400
- `PostMenuItem_InvalidDietaryTag_ReturnsBadRequest`: POST /api/menu-items with invalid dietary tag returns 400 with validation error
- `PostMenuItem_MissingAvailableField_DefaultsToTrue`: POST /api/menu-items without available field defaults to true in response

### Error Handling Tests
- `PostMenuItem_InvalidJsonPayload_ReturnsBadRequestWithDetails`: POST /api/menu-items with malformed JSON returns 400 with detailed error messages
- `PostMenuItem_EmptyPayload_ReturnsBadRequest`: POST /api/menu-items with empty request body returns 400 with validation error
- `PostMenuItem_NullPayload_ReturnsBadRequest`: POST /api/menu-items with null payload returns 400 with validation error
- `GetMenuItemById_InvalidIdFormat_ReturnsBadRequest`: GET /api/menu-items/{invalidId} with non-numeric id returns 400
- `GetMenuItemById_NegativeId_ReturnsBadRequest`: GET /api/menu-items/{negativeId} with negative id returns 400
- `PutMenuItem_NonExistentId_ReturnsNotFound`: PUT /api/menu-items/{nonExistentId} with valid data returns 404
- `PutMenuItem_InvalidPayload_ReturnsBadRequest`: PUT /api/menu-items/{id} with invalid data returns 400 with validation errors
- `DeleteMenuItem_NonExistentId_ReturnsNotFound`: DELETE /api/menu-items/{nonExistentId} returns 404
- `PostMenuItem_ServerError_ReturnsInternalServerError`: POST /api/menu-items during database failure returns 500 with generic error message
- `GetMenuItems_ErrorResponse_IncludesTimestampAndRequestId`: All error responses include timestamp and request ID

### Integration Tests
- `GetAllMenuItems_EmptyDatabase_ReturnsEmptyArray`: GET /api/menu-items on empty database returns 200 with empty array
- `GetMenuItems_FilterByCategory_EmptyDatabase_ReturnsEmptyArray`: GET /api/menu-items?category=mains on empty database returns empty array
- `PostMenuItem_ThenGetById_ReturnsCreatedItem`: POST creates item then GET by id returns same item data
- `PostMenuItem_ThenGetAll_IncludesNewItem`: POST creates item then GET all includes the new item
- `PutMenuItem_ThenGetById_ReturnsUpdatedItem`: PUT updates item then GET by id returns updated data
- `DeleteMenuItem_ThenGetById_ReturnsNotFound`: DELETE removes item then GET by id returns 404
- `DeleteMenuItem_ThenGetAll_ItemNotInList`: DELETE removes item then GET all does not include deleted item
- `PostMultipleItems_FilterByCategory_ReturnsCorrectSubset`: POST multiple items then filter by category returns correct subset
- `PostMenuItem_ToggleAvailability_FilterRespectsStatus`: POST item, update availability, then filter by available status works correctly
- `PutMenuItem_UpdateAllFields_ReturnsCompletelyUpdatedItem`: PUT updates all fields then GET returns item with all new values
- `GetMenuItems_InvalidQueryParameter_IgnoresInvalidFilter`: GET /api/menu-items?invalidParam=value ignores invalid parameters and returns all items
