# QuickBite - Food Menu Management API

![.NET](https://img.shields.io/badge/.NET-8.0-blue) ![Entity Framework](https://img.shields.io/badge/Entity%20Framework-9.0.9-green) ![xUnit](https://img.shields.io/badge/xUnit-Testing-orange)

A RESTful API backend service for managing restaurant food menus. QuickBite provides comprehensive CRUD operations for menu items, enabling restaurants to dynamically manage their offerings with real-time updates.

## 📋 Table of Contents

- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [Building the Solution](#building-the-solution)
- [Running the Application](#running-the-application)
- [Testing](#testing)
- [API Documentation](#api-documentation)
- [Database](#database)
- [Development Workflow](#development-workflow)
- [Docker Deployment](#docker-deployment)
- [Troubleshooting](#troubleshooting)
- [Screenshots](#screenshots)

## 🔧 Prerequisites

Before running QuickBite, ensure you have the following installed:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/) (optional)
- [Git](https://git-scm.com/) (for version control)

### Verify Installation

```powershell
# Check .NET version
dotnet --version

# Should return 8.0.x or later
```

## 🚀 Getting Started

### 1. Clone the Repository

```powershell
git clone <repository-url>
cd QuickBite
```

### 2. Restore Dependencies

```powershell
# Restore NuGet packages for the entire solution
dotnet restore
```

### 3. Build the Solution

```powershell
# Build the entire solution
dotnet build
```

### 4. Run Database Migrations

```powershell
# Apply database migrations (creates SQLite database)
dotnet ef database update --project QuickBite.API
```

### 5. Run the Application

```powershell
# Start the API server
dotnet run --project QuickBite.API
```

The API will be available at:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger UI**: https://localhost:5001/swagger

## 📁 Project Structure

```
QuickBite/
├── QuickBite.sln                 # Solution file
├── README.md                     # This file
├── docs/
│   └── prd.md                   # Product Requirements Document
├── QuickBite.API/               # Main Web API project
│   ├── Controllers/             # API Controllers
│   ├── Models/                  # Data models and DTOs
│   ├── Services/                # Business logic layer
│   ├── Repositories/            # Data access layer
│   ├── Data/                    # Database context
│   ├── Migrations/              # EF Core migrations
│   ├── Program.cs               # Application entry point
│   └── QuickBite.API.csproj     # Project file
└── QuickBite.Tests/             # Test project
    ├── Controllers/             # Controller tests
    ├── Services/                # Service tests
    ├── TestHelpers/             # Test utilities
    └── QuickBite.Tests.csproj   # Test project file
```

## 🔨 Building the Solution

### Build Commands

```powershell
# Build the entire solution
dotnet build

# Build in Release mode
dotnet build --configuration Release

# Build a specific project
dotnet build QuickBite.API/QuickBite.API.csproj

# Clean and rebuild
dotnet clean
dotnet build
```

### Build Targets

- **Debug** (default): Includes debug symbols and optimizations disabled
- **Release**: Optimized for production deployment

## ▶️ Running the Application

### Development Server

```powershell
# Run with default profile (HTTPS)
dotnet run --project QuickBite.API

# Run with specific launch profile
dotnet run --project QuickBite.API --launch-profile https

# Run with HTTP only
dotnet run --project QuickBite.API --launch-profile http
```

### Environment Configuration

The application supports multiple environments:

- **Development** (default): Full logging, Swagger UI enabled
- **Production**: Optimized for deployment
- **Testing**: Used during automated testing

```powershell
# Set environment variable (PowerShell)
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project QuickBite.API
```

### Custom Port Configuration

```powershell
# Run on custom port
dotnet run --project QuickBite.API --urls "https://localhost:3000;http://localhost:3001"
```

## 🧪 Testing

### Running Tests

```powershell
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test QuickBite.Tests/QuickBite.Tests.csproj

# Run tests matching a filter
dotnet test --filter "FullyQualifiedName~MenuItemController"
```

### Test Categories

- **Unit Tests**: Test individual components in isolation
- **Integration Tests**: Test API endpoints with in-memory database
- **Repository Tests**: Test data access layer functionality

### Test Structure

```
QuickBite.Tests/
├── Controllers/
│   └── MenuItemControllerTests.cs    # API endpoint tests
├── Services/
│   └── MenuItemServiceTests.cs       # Business logic tests
└── TestHelpers/
    └── TestMenuItemFactory.cs        # Test factory for isolation
```

### Test Database

Tests use an in-memory database provider for isolation:
- Each test class gets a unique database instance
- Tests don't interfere with each other
- No cleanup required between test runs

## 📚 API Documentation

### Swagger UI

When running in Development mode, access the interactive API documentation:

**URL**: https://localhost:5001/swagger

### API Endpoints

| HTTP Method | Endpoint | Description |
|-------------|----------|-------------|
| `GET` | `/api/menu-items` | Get all menu items |
| `GET` | `/api/menu-items/{id}` | Get menu item by ID |
| `POST` | `/api/menu-items` | Create new menu item |
| `PUT` | `/api/menu-items/{id}` | Update existing menu item |
| `DELETE` | `/api/menu-items/{id}` | Delete menu item |

### Sample API Request

```json
POST /api/menu-items
Content-Type: application/json

{
  "name": "Margherita Pizza",
  "description": "Classic pizza with fresh tomato, mozzarella, and basil",
  "category": "mains",
  "price": 14.99,
  "dietaryTag": "vegetarian"
}
```

## 🗄️ Database

### Database Provider

- **Development/Production**: SQLite (`quickbite.db`)
- **Testing**: In-Memory Database

### Entity Framework Commands

```powershell
# Create a new migration
dotnet ef migrations add <MigrationName> --project QuickBite.API

# Apply migrations to database
dotnet ef database update --project QuickBite.API

# Remove last migration
dotnet ef migrations remove --project QuickBite.API

# Generate SQL script
dotnet ef migrations script --project QuickBite.API
```

### Database Schema

#### MenuItem Table

| Column | Type | Description |
|--------|------|-------------|
| Id | int | Primary key (auto-increment) |
| Name | nvarchar(100) | Menu item name |
| Description | nvarchar(500) | Item description |
| Category | nvarchar(50) | Food category |
| Price | decimal(18,2) | Item price |
| DietaryTag | nvarchar(50) | Dietary information |
| CreatedAt | datetime2 | Creation timestamp |
| UpdatedAt | datetime2 | Last update timestamp |

## � Docker Deployment

### Quick Start with Docker

```powershell
# Build Docker image
docker build -t quickbite-api:latest .

# Run with Docker Compose (Development)
docker-compose -f docker-compose.dev.yml up -d

# Run with Docker Compose (Production with Nginx)
docker-compose up -d
```

### Using Management Scripts

**Windows:**
```powershell
# Build and start development environment
docker.bat build
docker.bat dev

# View logs and manage containers
docker.bat logs
docker.bat status
docker.bat stop
```

**Linux/Mac:**
```bash
# Make script executable and run
chmod +x docker.sh
./docker.sh build
./docker.sh dev
```

### Docker Endpoints

- **API**: http://localhost:3000/api
- **Swagger UI**: http://localhost:3000/swagger
- **Health Check**: http://localhost:3000/api/menu-items

### Docker Features

- **Multi-stage builds** for optimized image size
- **Non-root user** for enhanced security
- **Persistent database** storage with Docker volumes
- **Nginx reverse proxy** for production deployments
- **Health checks** for container monitoring
- **Rate limiting** and security headers

For detailed Docker documentation, see [DOCKER.md](DOCKER.md).

## �🔄 Development Workflow

### Daily Development

1. **Pull latest changes**
   ```powershell
   git pull origin main
   ```

2. **Restore and build**
   ```powershell
   dotnet restore
   dotnet build
   ```

3. **Run tests**
   ```powershell
   dotnet test
   ```

4. **Start development server**
   ```powershell
   dotnet run --project QuickBite.API
   ```

### Adding New Features

1. **Create feature branch**
   ```powershell
   git checkout -b feature/new-feature-name
   ```

2. **Write tests first (TDD approach)**
   ```powershell
   # Add test cases in QuickBite.Tests
   dotnet test --filter "MethodName~NewFeature"
   ```

3. **Implement feature**
   ```powershell
   # Add implementation
   dotnet build
   dotnet test
   ```

4. **Run full test suite**
   ```powershell
   dotnet test --verbosity normal
   ```

### Database Changes

1. **Modify entity models**
2. **Create migration**
   ```powershell
   dotnet ef migrations add DescriptiveMigrationName --project QuickBite.API
   ```
3. **Update database**
   ```powershell
   dotnet ef database update --project QuickBite.API
   ```

## 🔧 Troubleshooting

### Common Issues

#### 1. Port Already in Use

```powershell
# Kill process using port 5001
netstat -ano | findstr :5001
taskkill /F /PID <ProcessId>

# Or use different port
dotnet run --project QuickBite.API --urls "https://localhost:6001"
```

#### 2. Database Connection Issues

```powershell
# Recreate database
Remove-Item quickbite.db -ErrorAction SilentlyContinue
dotnet ef database update --project QuickBite.API
```

#### 3. Package Restore Issues

```powershell
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore packages
dotnet restore --force
```

#### 4. Test Failures

```powershell
# Run tests with detailed output
dotnet test --verbosity diagnostic

# Run specific failing test
dotnet test --filter "FullyQualifiedName~SpecificTestMethod"
```

### Build Issues

- Ensure .NET 8.0 SDK is installed
- Check all package versions are compatible
- Try `dotnet clean` followed by `dotnet build`

### Runtime Issues

- Check `appsettings.json` configuration
- Verify database file permissions
- Check firewall settings for HTTP/HTTPS ports

## 📝 Additional Resources

- [Product Requirements Document](docs/prd.md)
- [.NET 8.0 Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Web API Documentation](https://docs.microsoft.com/en-us/aspnet/core/web-api/)

## 📸 Screenshots

Visual documentation and examples are available in the [`screenshots/`](screenshots/) folder:

- **API Examples**: Request/response screenshots and Postman collections
- **Swagger UI**: Interactive API documentation interface  
- **Docker Deployment**: Container setup and monitoring
- **Test Results**: Execution outcomes and coverage reports

See [`screenshots/README.md`](screenshots/README.md) for organization details and contribution guidelines.

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Write tests for new functionality
4. Implement the feature
5. Ensure all tests pass
6. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.