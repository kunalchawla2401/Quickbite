# Use the official .NET 8.0 SDK image for building the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Set the working directory inside the container
WORKDIR /src

# Copy solution file and project files first (for better layer caching)
COPY QuickBite.sln ./
COPY QuickBite.API/QuickBite.API.csproj QuickBite.API/
COPY QuickBite.Tests/QuickBite.Tests.csproj QuickBite.Tests/

# Restore NuGet packages (this layer will be cached if project files don't change)
RUN dotnet restore QuickBite.sln

# Copy the entire source code
COPY . .

# Build the application in Release mode
RUN dotnet build QuickBite.API/QuickBite.API.csproj -c Release --no-restore

# Publish the application
RUN dotnet publish QuickBite.API/QuickBite.API.csproj -c Release --no-build -o /app/publish

# Use the official .NET 8.0 runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# Set the working directory
WORKDIR /app

# Install SQLite (required for Entity Framework SQLite provider)
RUN apt-get update && apt-get install -y sqlite3 && rm -rf /var/lib/apt/lists/*

# Copy the published application from the build stage
COPY --from=build /app/publish .

# Create directory for database file with proper permissions
RUN mkdir -p /app/data && chmod 755 /app/data

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

# Expose port 8080 (standard for containerized applications)
EXPOSE 8080

# Create a non-root user for security
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser:appuser /app
USER appuser

# Set the entry point
ENTRYPOINT ["dotnet", "QuickBite.API.dll"]