# Azure Container Apps Deployment Script
# Run this script to deploy AgentDemo API to Azure Container Apps

# Variables - Update these values for your environment
$RESOURCE_GROUP="rg-agentdemo"
$LOCATION="East US"
$CONTAINER_APP_ENV="agentdemo-env"
$CONTAINER_APP_NAME="agentdemo-api"
$ACR_NAME="agentdemoacr"
$IMAGE_NAME="agentdemo-api"
$IMAGE_TAG="latest"

Write-Host "?? Starting Azure Container Apps deployment for AgentDemo API..." -ForegroundColor Green

# Create resource group
Write-Host "?? Creating resource group..." -ForegroundColor Yellow
az group create --name $RESOURCE_GROUP --location $LOCATION

# Create Azure Container Registry
Write-Host "?? Creating Azure Container Registry..." -ForegroundColor Yellow
az acr create --resource-group $RESOURCE_GROUP --name $ACR_NAME --sku Basic --admin-enabled true

# Build and push Docker image to ACR
Write-Host "?? Building and pushing Docker image..." -ForegroundColor Yellow
az acr build --registry $ACR_NAME --image "${IMAGE_NAME}:${IMAGE_TAG}" .

# Create Container Apps Environment
Write-Host "?? Creating Container Apps Environment..." -ForegroundColor Yellow
az containerapp env create --name $CONTAINER_APP_ENV --resource-group $RESOURCE_GROUP --location $LOCATION

# Deploy Container App
Write-Host "?? Deploying Container App..." -ForegroundColor Yellow
az containerapp create `
  --name $CONTAINER_APP_NAME `
  --resource-group $RESOURCE_GROUP `
  --environment $CONTAINER_APP_ENV `
  --image "${ACR_NAME}.azurecr.io/${IMAGE_NAME}:${IMAGE_TAG}" `
  --registry-server "${ACR_NAME}.azurecr.io" `
  --target-port 8080 `
  --ingress external `
  --min-replicas 1 `
  --max-replicas 3 `
  --cpu 0.5 `
  --memory 1Gi `
  --env-vars "ASPNETCORE_ENVIRONMENT=Production"

# Get the application URL
$APP_URL = az containerapp show --name $CONTAINER_APP_NAME --resource-group $RESOURCE_GROUP --query "properties.configuration.ingress.fqdn" -o tsv

Write-Host "? Deployment completed successfully!" -ForegroundColor Green
Write-Host "?? Application URL: https://$APP_URL" -ForegroundColor Cyan
Write-Host "?? Health Check: https://$APP_URL/health" -ForegroundColor Cyan
Write-Host "?? Swagger UI: https://$APP_URL/swagger" -ForegroundColor Cyan

Write-Host "`n?? Next steps:" -ForegroundColor Yellow
Write-Host "1. Configure database connection string in Azure" -ForegroundColor White
Write-Host "2. Run database migrations" -ForegroundColor White
Write-Host "3. Configure application settings and secrets" -ForegroundColor White