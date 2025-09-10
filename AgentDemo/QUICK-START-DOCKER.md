# Quick Start Guide - Docker Deployment

## ?? Local Development

### Prerequisites
- Docker Desktop installed
- .NET 9 SDK (for local development)

### Option 1: Docker Compose (Recommended for local development)
```bash
# Start the complete environment (API + PostgreSQL)
docker-compose up -d

# View application logs
docker-compose logs -f agentdemo-api

# Access the application
# API: http://localhost:8080
# Swagger: http://localhost:8080/swagger  
# Health: http://localhost:8080/health

# Stop the environment
docker-compose down
```

### Option 2: Docker Build & Run
```bash
# Build the Docker image
docker build -t agentdemo-api .

# Run with environment variables (requires external PostgreSQL)
docker run -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  -e "ConnectionStrings__DefaultConnection=Host=host.docker.internal;Database=AgentDemoDb;Username=postgres;Password=admin" \
  agentdemo-api
```

## ?? Azure Deployment

### Quick Deploy to Azure Container Apps
```powershell
# Clone and navigate to project
git clone <your-repo>
cd AgentDemo

# Login to Azure
az login

# Run deployment script (update variables first!)
.\deploy-azure.ps1
```

### Quick Deploy to Azure App Service
```powershell
# Run App Service deployment script
.\deploy-appservice.ps1
```

## ?? Customization

### Update Deployment Variables
Edit the deployment scripts and update these variables:
```powershell
$RESOURCE_GROUP="your-resource-group"
$LOCATION="your-preferred-location"  
$APP_NAME="your-app-name"
$ACR_NAME="your-acr-name"
```

### Database Configuration
After deployment, configure your database connection:
```bash
# For Container Apps
az containerapp update \
  --name your-app-name \
  --resource-group your-resource-group \
  --set-env-vars "ConnectionStrings__DefaultConnection=your-connection-string"

# Run migrations
az containerapp exec \
  --name your-app-name \
  --resource-group your-resource-group \
  --command "dotnet ef database update"
```

## ? Verification

After deployment, verify these endpoints:
- **Health Check**: `https://your-app.com/health` (should return "Healthy")
- **Swagger UI**: `https://your-app.com/swagger` 
- **API Test**: `GET https://your-app.com/api/incentiveperiod`

## ?? Troubleshooting

### Common Issues:
1. **Port issues**: Ensure port 8080 is properly exposed
2. **Database connection**: Verify connection string format and network access
3. **Health check failures**: Check application logs for database connectivity

### Get Logs:
```bash
# Container Apps
az containerapp logs show --name your-app --resource-group your-rg

# App Service  
az webapp log tail --name your-app --resource-group your-rg
```

## ?? Testing Your Deployment

```bash
# Health check
curl https://your-app.com/health

# Get incentive periods
curl https://your-app.com/api/incentiveperiod

# Register a user
curl -X POST https://your-app.com/api/user/register \
  -H "Content-Type: application/json" \
  -d '{"name":"Test User","email":"test@example.com"}'
```

Your AgentDemo API is now running in the cloud! ??