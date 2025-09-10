# Docker and Azure Deployment Guide for AgentDemo API

## Overview

This document provides comprehensive instructions for containerizing and deploying the AgentDemo API to Azure using Docker containers.

## ?? Docker Configuration

### ? Multi-Stage Dockerfile

The project includes a production-ready Dockerfile with the following features:

#### **Stage 1: Build**
- Uses `mcr.microsoft.com/dotnet/sdk:9.0` for building
- Restores NuGet packages efficiently
- Builds the application in Release mode

#### **Stage 2: Publish**
- Publishes the application for deployment
- Optimizes for runtime deployment

#### **Stage 3: Runtime**
- Uses lightweight `mcr.microsoft.com/dotnet/aspnet:9.0` runtime image
- Creates non-root user for security
- Exposes port 8080 for Azure App Service compatibility
- Includes health check configuration

### ? Docker Features

```dockerfile
# Key configurations
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3
```

### ? .dockerignore

Optimizes build performance by excluding:
- Build artifacts (`bin/`, `obj/`)
- IDE files (`.vs/`, `.vscode/`)
- Test results and coverage reports
- Documentation files
- Development configuration files

## ?? Local Development with Docker

### Build and Run Locally

```bash
# Build the Docker image
docker build -t agentdemo-api .

# Run the container
docker run -p 8080:8080 agentdemo-api
```

### Docker Compose Development Environment

```bash
# Start the complete development environment
docker-compose up -d

# View logs
docker-compose logs -f agentdemo-api

# Stop the environment
docker-compose down
```

#### Services Included:
- **PostgreSQL Database**: Port 5432
- **AgentDemo API**: Port 8080
- **Health Checks**: Automatic health monitoring
- **Persistent Storage**: Database data preserved

## ?? Azure Deployment Options

### Option 1: Azure Container Apps (Recommended)

**Features:**
- ? Serverless container hosting
- ? Automatic scaling (1-3 replicas)
- ? Built-in load balancing
- ? HTTPS termination
- ? Custom domain support

**Deployment:**
```powershell
# Run the deployment script
.\deploy-azure.ps1
```

**Resource Configuration:**
- **CPU**: 0.5 cores
- **Memory**: 1 GB
- **Min Replicas**: 1
- **Max Replicas**: 3
- **Port**: 8080

### Option 2: Azure App Service

**Features:**
- ? Managed PaaS hosting
- ? Application Insights integration
- ? Easy scaling options
- ? Custom domains and SSL
- ? Deployment slots

**Deployment:**
```powershell
# Run the App Service deployment script
.\deploy-appservice.ps1
```

## ?? Health Monitoring

### Health Check Endpoint

The application includes a comprehensive health check system:

```csharp
// Health check configuration
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>();

// Health endpoint
app.MapHealthChecks("/health");
```

### Health Check Features:
- ? **Database connectivity** validation
- ? **Application readiness** verification  
- ? **Docker health check** integration
- ? **Azure monitoring** compatible

### Accessing Health Checks:
- **Local**: `http://localhost:8080/health`
- **Azure**: `https://your-app.azurecontainerapps.io/health`

## ?? Monitoring and Logging

### Application Configuration

#### Production Settings (`appsettings.Production.json`):
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    },
    "Console": {
      "FormatterName": "simple"
    }
  }
}
```

### Azure Integration:
- ? **Application Insights** ready
- ? **Azure Monitor** compatible
- ? **Structured logging** enabled
- ? **Health check monitoring**

## ?? Environment Configuration

### Required Environment Variables

| Variable | Description | Example |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Application environment | `Production` |
| `ConnectionStrings__DefaultConnection` | Database connection | `Host=...` |
| `ASPNETCORE_URLS` | Application URLs | `http://+:8080` |

### Azure Configuration:

#### Container Apps:
```bash
az containerapp update \
  --name agentdemo-api \
  --set-env-vars "ConnectionStrings__DefaultConnection=<your-connection-string>"
```

#### App Service:
```bash
az webapp config appsettings set \
  --name agentdemo-api \
  --settings "ConnectionStrings__DefaultConnection=<your-connection-string>"
```

## ??? Database Setup

### Migration in Docker

Add this to your deployment script after container deployment:

```bash
# Run database migrations
az containerapp exec \
  --name agentdemo-api \
  --resource-group rg-agentdemo \
  --command "dotnet ef database update"
```

## ?? Deployment Checklist

### Pre-Deployment:
- [ ] Build and test Docker image locally
- [ ] Verify health checks work
- [ ] Test database connectivity
- [ ] Update connection strings
- [ ] Configure environment variables

### Post-Deployment:
- [ ] Verify application health endpoint
- [ ] Run database migrations
- [ ] Test API endpoints
- [ ] Configure custom domain (if needed)
- [ ] Set up monitoring alerts
- [ ] Configure backup strategy

### Monitoring:
- [ ] Application is healthy: `/health`
- [ ] Swagger documentation accessible: `/swagger`
- [ ] API endpoints responding correctly
- [ ] Database connectivity verified
- [ ] Logs are properly collected

## ?? Troubleshooting

### Common Issues:

#### Port Configuration:
```bash
# Verify port 8080 is exposed and configured
docker run -p 8080:8080 agentdemo-api
curl http://localhost:8080/health
```

#### Database Connection:
```bash
# Check connection string format
# Ensure database is accessible from container network
# Verify firewall rules in Azure
```

#### Health Check Failures:
```bash
# Check application logs
az containerapp logs show --name agentdemo-api --resource-group rg-agentdemo

# Verify database connectivity
curl https://your-app.azurecontainerapps.io/health
```

## ?? Performance Optimization

### Docker Image Optimization:
- ? Multi-stage build reduces image size
- ? .dockerignore excludes unnecessary files
- ? Non-root user for security
- ? Efficient layer caching

### Azure Optimization:
- ? Container Apps auto-scaling
- ? Health-based load balancing
- ? Efficient resource allocation
- ? CDN integration ready

## ?? Security Considerations

### Container Security:
- ? Non-root user execution
- ? Minimal attack surface
- ? No sensitive data in image
- ? Regular base image updates

### Azure Security:
- ? HTTPS by default
- ? Managed identity support
- ? Network isolation
- ? Secret management integration

The AgentDemo API is now fully containerized and ready for production deployment to Azure with comprehensive monitoring, scaling, and security features! ??