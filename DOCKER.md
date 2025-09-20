# 🐳 QuickBite Docker Setup Guide

This guide explains how to containerize and deploy the QuickBite API using Docker and Docker Compose.

## 📋 Table of Contents

- [Prerequisites](#prerequisites)
- [Docker Files Overview](#docker-files-overview)
- [Quick Start](#quick-start)
- [Configuration](#configuration)
- [Deployment Options](#deployment-options)
- [Management Scripts](#management-scripts)
- [Troubleshooting](#troubleshooting)
- [Production Considerations](#production-considerations)

## 🔧 Prerequisites

Before running QuickBite with Docker, ensure you have:

- [Docker](https://docs.docker.com/get-docker/) installed (version 20.10 or later)
- [Docker Compose](https://docs.docker.com/compose/install/) installed (version 2.0 or later)
- At least 2GB free disk space
- Port 3000 available on your host machine

### Verify Installation

```bash
# Check Docker version
docker --version

# Check Docker Compose version
docker-compose --version

# Verify Docker is running
docker info
```

## 📁 Docker Files Overview

The Docker setup includes several files:

```
QuickBite/
├── Dockerfile                 # Main application container definition
├── docker-compose.yml         # Production deployment with Nginx
├── docker-compose.dev.yml     # Development deployment
├── nginx.conf                 # Nginx reverse proxy configuration
├── .dockerignore              # Files to exclude from Docker build
├── docker.sh                  # Linux/Mac management script
├── docker.bat                 # Windows management script
└── QuickBite.API/
    └── appsettings.Production.json  # Production configuration
```

### Dockerfile Features

- **Multi-stage build** for optimized image size
- **Non-root user** for security
- **SQLite support** with proper permissions
- **.NET 8.0 runtime** for production performance
- **Health checks** for container monitoring

## 🚀 Quick Start

### Option 1: Using Management Scripts (Recommended)

#### Windows:
```cmd
# Build and start in development mode
docker.bat build
docker.bat dev

# View logs
docker.bat logs

# Stop containers
docker.bat stop
```

#### Linux/Mac:
```bash
# Make script executable
chmod +x docker.sh

# Build and start in development mode
./docker.sh build
./docker.sh dev

# View logs
./docker.sh logs

# Stop containers
./docker.sh stop
```

### Option 2: Using Docker Compose Directly

#### Development Mode:
```bash
# Build and start
docker-compose -f docker-compose.dev.yml up -d

# View logs
docker-compose -f docker-compose.dev.yml logs -f

# Stop
docker-compose -f docker-compose.dev.yml down
```

#### Production Mode:
```bash
# Build and start (includes Nginx reverse proxy)
docker-compose up -d

# View logs
docker-compose logs -f

# Stop
docker-compose down
```

### Option 3: Using Docker Directly

```bash
# Build image
docker build -t quickbite-api:latest .

# Run container
docker run -d \
  --name quickbite-api \
  -p 3000:8080 \
  -v quickbite-data:/app/data \
  quickbite-api:latest
```

## ⚙️ Configuration

### Environment Variables

| Variable | Description | Default | Example |
|----------|-------------|---------|---------|
| `ASPNETCORE_ENVIRONMENT` | Application environment | `Production` | `Development` |
| `ASPNETCORE_URLS` | URLs to bind | `http://+:8080` | `http://+:5000` |
| `ConnectionStrings__DefaultConnection` | Database connection | `Data Source=/app/data/quickbite.db` | Custom path |

### Port Configuration

- **Host Port 3000** → **Container Port 8080**: API access
- **Host Port 80** → **Container Port 80**: Nginx proxy (production only)
- **Host Port 443** → **Container Port 443**: HTTPS (when configured)

### Volume Mounts

- **quickbite-data**: Persistent storage for SQLite database
- **./ssl**: SSL certificates directory (production)
- **./nginx.conf**: Nginx configuration file

## 🎯 Deployment Options

### 1. Development Deployment

Best for: Local development, testing, debugging

```bash
docker-compose -f docker-compose.dev.yml up -d
```

**Features:**
- Single container (API only)
- Development environment settings
- Direct API access on port 3000
- Swagger UI enabled
- Detailed logging

**Endpoints:**
- API: http://localhost:3000/api
- Swagger: http://localhost:3000/swagger
- Health: http://localhost:3000/api/menu-items

### 2. Production Deployment

Best for: Production environments, load balancing, SSL termination

```bash
docker-compose up -d
```

**Features:**
- Multi-container setup (API + Nginx)
- Nginx reverse proxy with rate limiting
- Production optimizations
- SSL ready (requires certificate configuration)
- Enhanced security headers

**Endpoints:**
- API: http://localhost:3000/api (via Nginx)
- Direct API: http://localhost:3000/api (bypasses Nginx)
- Health: http://localhost/health

### 3. Custom Deployment

For specific requirements, create your own docker-compose override:

```yaml
# docker-compose.override.yml
version: '3.8'
services:
  quickbite-api:
    environment:
      - CUSTOM_SETTING=value
    volumes:
      - ./custom-config:/app/config
```

## 🛠️ Management Scripts

### Windows (docker.bat)

```cmd
docker.bat build     # Build Docker image
docker.bat run       # Start production mode
docker.bat dev       # Start development mode
docker.bat stop      # Stop all containers
docker.bat logs      # View logs
docker.bat status    # Show container status
docker.bat clean     # Clean up resources
docker.bat shell     # Enter container shell
docker.bat migrate   # Run database migrations
```

### Linux/Mac (docker.sh)

```bash
./docker.sh build     # Build Docker image
./docker.sh run       # Start production mode
./docker.sh dev       # Start development mode
./docker.sh stop      # Stop all containers
./docker.sh logs      # View logs
./docker.sh status    # Show container status
./docker.sh clean     # Clean up resources
./docker.sh shell     # Enter container shell
./docker.sh migrate   # Run database migrations
```

### Manual Commands

```bash
# Build image
docker build -t quickbite-api:latest .

# Start development
docker-compose -f docker-compose.dev.yml up -d

# Start production
docker-compose up -d

# View logs
docker logs quickbite-api -f

# Enter container
docker exec -it quickbite-api /bin/bash

# Stop containers
docker-compose down

# Remove everything
docker-compose down -v --rmi all
```

## 🔍 Troubleshooting

### Common Issues

#### 1. Port Already in Use
```bash
# Find process using port 3000
netstat -tulpn | grep :3000

# Kill process (Linux/Mac)
sudo lsof -ti:3000 | xargs kill -9

# Windows
netstat -ano | findstr :3000
taskkill /F /PID <PID>
```

#### 2. Permission Denied (Database)
```bash
# Fix database permissions
docker exec -it quickbite-api chown -R appuser:appuser /app/data
```

#### 3. Container Won't Start
```bash
# Check container logs
docker logs quickbite-api

# Check system resources
docker system df
docker system prune -f
```

#### 4. Database Issues
```bash
# Reset database
docker volume rm quickbite_quickbite-data

# Run migrations manually
docker exec quickbite-api dotnet ef database update
```

### Debugging Commands

```bash
# Container status
docker ps -a

# Resource usage
docker stats

# Network inspection
docker network ls
docker network inspect quickbite_quickbite-network

# Volume inspection
docker volume ls
docker volume inspect quickbite_quickbite-data

# Image information
docker images
docker inspect quickbite-api:latest
```

## 🚀 Production Considerations

### Security

1. **Use HTTPS**: Configure SSL certificates in nginx.conf
2. **Network Security**: Use custom networks, avoid host networking
3. **Secrets Management**: Use Docker secrets or external secret management
4. **Regular Updates**: Keep base images and dependencies updated

### Performance

1. **Resource Limits**: Set memory and CPU limits
```yaml
services:
  quickbite-api:
    deploy:
      resources:
        limits:
          memory: 512M
          cpus: '0.5'
```

2. **Health Checks**: Configure proper health checks
3. **Logging**: Use centralized logging solutions
4. **Monitoring**: Implement monitoring and alerting

### Scaling

1. **Horizontal Scaling**:
```yaml
services:
  quickbite-api:
    deploy:
      replicas: 3
```

2. **Load Balancing**: Use external load balancers
3. **Database**: Consider external database for multi-instance deployments

### Backup and Recovery

```bash
# Backup database
docker run --rm -v quickbite_quickbite-data:/data -v $(pwd):/backup alpine tar czf /backup/quickbite-backup.tar.gz -C /data .

# Restore database
docker run --rm -v quickbite_quickbite-data:/data -v $(pwd):/backup alpine tar xzf /backup/quickbite-backup.tar.gz -C /data
```

## 📊 Monitoring and Logs

### Log Management

```bash
# View real-time logs
docker-compose logs -f

# View specific service logs
docker-compose logs -f quickbite-api

# Configure log rotation
docker run --log-driver json-file --log-opt max-size=10m --log-opt max-file=3
```

### Health Monitoring

The containers include health checks:

```bash
# Check health status
docker inspect --format='{{.State.Health.Status}}' quickbite-api

# View health check logs
docker inspect --format='{{range .State.Health.Log}}{{.Output}}{{end}}' quickbite-api
```

## 🎉 Success Verification

After starting the containers, verify everything is working:

1. **API Health**: http://localhost:3000/api/menu-items
2. **Swagger UI**: http://localhost:3000/swagger
3. **Container Status**: `docker ps`
4. **Logs**: `docker-compose logs`

### Test API Endpoints

```bash
# Get all menu items
curl http://localhost:3000/api/menu-items

# Create a menu item
curl -X POST http://localhost:3000/api/menu-items \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test Pizza",
    "description": "Docker test pizza",
    "category": "mains",
    "price": 15.99,
    "dietaryTag": "vegetarian"
  }'

# Search menu items
curl http://localhost:3000/api/menu-items/search?searchTerm=pizza
```

---

## 📞 Support

If you encounter issues:

1. Check the troubleshooting section above
2. Review container logs: `docker-compose logs`
3. Verify system resources: `docker system df`
4. Ensure ports are available: `netstat -tulpn | grep 3000`

**Happy containerizing! 🐳✨**