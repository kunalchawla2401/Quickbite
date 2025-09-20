@echo off
REM QuickBite Docker Management Script for Windows

echo 🐳 QuickBite Docker Management
echo ==============================

if "%1"=="build" goto build
if "%1"=="run" goto run_prod
if "%1"=="dev" goto run_dev
if "%1"=="stop" goto stop
if "%1"=="logs" goto logs
if "%1"=="clean" goto clean
if "%1"=="status" goto status
if "%1"=="shell" goto shell
if "%1"=="migrate" goto migrate
goto help

:build
echo 🔨 Building QuickBite Docker image...
docker build -t quickbite-api:latest .
if %errorlevel% equ 0 (
    echo ✅ Docker image built successfully!
    echo 📦 Image: quickbite-api:latest
) else (
    echo ❌ Docker build failed!
    exit /b 1
)
goto end

:run_prod
echo 🚀 Starting QuickBite in production mode...
docker-compose up -d
if %errorlevel% equ 0 (
    echo ✅ QuickBite started successfully!
    echo 🌐 API available at: http://localhost:3000
    echo 📊 Swagger UI: http://localhost:3000/swagger
    echo 📋 To view logs: docker-compose logs -f
    echo 🛑 To stop: docker-compose down
) else (
    echo ❌ Failed to start QuickBite!
    exit /b 1
)
goto end

:run_dev
echo 🚀 Starting QuickBite in development mode...
docker-compose -f docker-compose.dev.yml up -d
if %errorlevel% equ 0 (
    echo ✅ QuickBite started successfully!
    echo 🌐 API available at: http://localhost:3000
    echo 📊 Swagger UI: http://localhost:3000/swagger
    echo 📋 To view logs: docker-compose -f docker-compose.dev.yml logs -f
    echo 🛑 To stop: docker-compose -f docker-compose.dev.yml down
) else (
    echo ❌ Failed to start QuickBite!
    exit /b 1
)
goto end

:stop
echo 🛑 Stopping QuickBite containers...
docker-compose down
docker-compose -f docker-compose.dev.yml down
echo ✅ All containers stopped!
goto end

:logs
echo 📋 Viewing QuickBite logs...
docker-compose logs -f quickbite-api
goto end

:clean
echo 🧹 Cleaning up Docker resources...
call :stop
docker image prune -f
set /p cleanup="🗑️  Do you want to remove database volumes? This will delete all data! (y/N): "
if /i "%cleanup%"=="y" (
    docker volume prune -f
    echo 🗑️  Volumes removed!
)
echo ✅ Cleanup completed!
goto end

:status
echo 📊 QuickBite Container Status:
echo ==============================
docker ps -a --filter "name=quickbite"
echo.
echo 💾 Volumes:
docker volume ls --filter "name=quickbite"
echo.
echo 🌐 Networks:
docker network ls --filter "name=quickbite"
goto end

:shell
echo 🐚 Entering QuickBite container shell...
docker exec -it quickbite-api /bin/bash
goto end

:migrate
echo 🗄️  Running database migrations...
docker exec quickbite-api dotnet ef database update
goto end

:help
echo Usage: %0 {build^|run^|dev^|stop^|logs^|clean^|status^|shell^|migrate}
echo.
echo Commands:
echo   build   - Build the Docker image
echo   run     - Start in production mode (with Nginx)
echo   dev     - Start in development mode
echo   stop    - Stop all containers
echo   logs    - View container logs
echo   clean   - Clean up Docker resources
echo   status  - Show container status
echo   shell   - Enter container shell
echo   migrate - Run database migrations
echo.
echo Examples:
echo   %0 build
echo   %0 dev
echo   %0 logs
exit /b 1

:end