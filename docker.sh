#!/bin/bash

# QuickBite Docker Build and Run Scripts

echo "🐳 QuickBite Docker Management"
echo "=============================="

# Function to build the Docker image
build() {
    echo "🔨 Building QuickBite Docker image..."
    docker build -t quickbite-api:latest .
    
    if [ $? -eq 0 ]; then
        echo "✅ Docker image built successfully!"
        echo "📦 Image: quickbite-api:latest"
    else
        echo "❌ Docker build failed!"
        exit 1
    fi
}

# Function to run with docker-compose (production)
run_prod() {
    echo "🚀 Starting QuickBite in production mode..."
    docker-compose up -d
    
    if [ $? -eq 0 ]; then
        echo "✅ QuickBite started successfully!"
        echo "🌐 API available at: http://localhost:3000"
        echo "📊 Swagger UI: http://localhost:3000/swagger"
        echo "📋 To view logs: docker-compose logs -f"
        echo "🛑 To stop: docker-compose down"
    else
        echo "❌ Failed to start QuickBite!"
        exit 1
    fi
}

# Function to run with docker-compose (development)
run_dev() {
    echo "🚀 Starting QuickBite in development mode..."
    docker-compose -f docker-compose.dev.yml up -d
    
    if [ $? -eq 0 ]; then
        echo "✅ QuickBite started successfully!"
        echo "🌐 API available at: http://localhost:3000"
        echo "📊 Swagger UI: http://localhost:3000/swagger"
        echo "📋 To view logs: docker-compose -f docker-compose.dev.yml logs -f"
        echo "🛑 To stop: docker-compose -f docker-compose.dev.yml down"
    else
        echo "❌ Failed to start QuickBite!"
        exit 1
    fi
}

# Function to stop all containers
stop() {
    echo "🛑 Stopping QuickBite containers..."
    docker-compose down
    docker-compose -f docker-compose.dev.yml down
    echo "✅ All containers stopped!"
}

# Function to view logs
logs() {
    echo "📋 Viewing QuickBite logs..."
    docker-compose logs -f quickbite-api
}

# Function to clean up Docker resources
clean() {
    echo "🧹 Cleaning up Docker resources..."
    
    # Stop all containers
    stop
    
    # Remove unused images
    docker image prune -f
    
    # Remove unused volumes (be careful with this!)
    read -p "🗑️  Do you want to remove database volumes? This will delete all data! (y/N): " -n 1 -r
    echo
    if [[ $REPLY =~ ^[Yy]$ ]]; then
        docker volume prune -f
        echo "🗑️  Volumes removed!"
    fi
    
    echo "✅ Cleanup completed!"
}

# Function to show status
status() {
    echo "📊 QuickBite Container Status:"
    echo "=============================="
    docker ps -a --filter "name=quickbite"
    echo ""
    echo "💾 Volumes:"
    docker volume ls --filter "name=quickbite"
    echo ""
    echo "🌐 Networks:"
    docker network ls --filter "name=quickbite"
}

# Function to enter container shell
shell() {
    echo "🐚 Entering QuickBite container shell..."
    docker exec -it quickbite-api /bin/bash
}

# Function to run database migration
migrate() {
    echo "🗄️  Running database migrations..."
    docker exec quickbite-api dotnet ef database update --project /app/QuickBite.API.dll
}

# Main menu
case "$1" in
    build)
        build
        ;;
    run)
        run_prod
        ;;
    dev)
        run_dev
        ;;
    stop)
        stop
        ;;
    logs)
        logs
        ;;
    clean)
        clean
        ;;
    status)
        status
        ;;
    shell)
        shell
        ;;
    migrate)
        migrate
        ;;
    *)
        echo "Usage: $0 {build|run|dev|stop|logs|clean|status|shell|migrate}"
        echo ""
        echo "Commands:"
        echo "  build   - Build the Docker image"
        echo "  run     - Start in production mode (with Nginx)"
        echo "  dev     - Start in development mode"
        echo "  stop    - Stop all containers"
        echo "  logs    - View container logs"
        echo "  clean   - Clean up Docker resources"
        echo "  status  - Show container status"
        echo "  shell   - Enter container shell"
        echo "  migrate - Run database migrations"
        echo ""
        echo "Examples:"
        echo "  ./docker.sh build"
        echo "  ./docker.sh dev"
        echo "  ./docker.sh logs"
        exit 1
        ;;
esac