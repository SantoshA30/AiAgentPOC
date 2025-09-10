# Azure App Service Deployment Script
# Run this script to deploy AgentDemo API to Azure App Service

# Variables - Update these values for your environment
$RESOURCE_GROUP="rg-agentdemo"
$LOCATION="East US"
$APP_SERVICE_PLAN="asp-agentdemo"
$WEB_APP_NAME="agentdemo-api"
$ACR_NAME="agentdemoacr"
$IMAGE_NAME="agentdemo-api"
$IMAGE_TAG="latest"

Write-Host "?? Starting Azure App Service deployment for AgentDemo API..." -ForegroundColor Green

# Create resource group
Write-Host "?? Creating resource group..." -ForegroundColor Yellow
az group create --name $RESOURCE_GROUP --location $LOCATION

# Create Azure Container Registry
Write-Host "?? Creating Azure Container Registry..." -ForegroundColor Yellow
az acr create --resource-group $RESOURCE_GROUP --name $ACR_NAME --sku Basic --admin-enabled true

# Build and push Docker image to ACR
Write-Host "?? Building and pushing Docker image..." -ForegroundColor Yellow
az acr build --registry $ACR_NAME --image "${IMAGE_NAME}:${IMAGE_TAG}" .

# Create App Service Plan
Write-Host "?? Creating App Service Plan..." -ForegroundColor Yellow
az appservice plan create --name $APP_SERVICE_PLAN --resource-group $RESOURCE_GROUP --is-linux --sku B1

# Create Web App with container
Write-Host "?? Creating Web App..." -ForegroundColor Yellow
az webapp create `
  --resource-group $RESOURCE_GROUP `
  --plan $APP_SERVICE_PLAN `
  --name $WEB_APP_NAME `
  --deployment-container-image-name "${ACR_NAME}.azurecr.io/${IMAGE_NAME}:${IMAGE_TAG}"

# Configure container registry credentials
Write-Host "?? Configuring container registry..." -ForegroundColor Yellow
$ACR_USERNAME = az acr credential show --name $ACR_NAME --query "username" -o tsv
$ACR_PASSWORD = az acr credential show --name $ACR_NAME --query "passwords[0].value" -o tsv

az webapp config container set `
  --name $WEB_APP_NAME `
  --resource-group $RESOURCE_GROUP `
  --docker-custom-image-name "${ACR_NAME}.azurecr.io/${IMAGE_NAME}:${IMAGE_TAG}" `
  --docker-registry-server-url "https://${ACR_NAME}.azurecr.io" `
  --docker-registry-server-user $ACR_USERNAME `
  --docker-registry-server-password $ACR_PASSWORD

# Configure app settings
Write-Host "?? Configuring app settings..." -ForegroundColor Yellow
az webapp config appsettings set `
  --resource-group $RESOURCE_GROUP `
  --name $WEB_APP_NAME `
  --settings `
    "ASPNETCORE_ENVIRONMENT=Production" `
    "WEBSITES_PORT=8080" `
    "WEBSITES_CONTAINER_START_TIME_LIMIT=600"

# Enable container logging
az webapp log config `
  --resource-group $RESOURCE_GROUP `
  --name $WEB_APP_NAME `
  --docker-container-logging filesystem

# Get the application URL
$APP_URL = az webapp show --name $WEB_APP_NAME --resource-group $RESOURCE_GROUP --query "defaultHostName" -o tsv

Write-Host "? Deployment completed successfully!" -ForegroundColor Green
Write-Host "?? Application URL: https://$APP_URL" -ForegroundColor Cyan
Write-Host "?? Health Check: https://$APP_URL/health" -ForegroundColor Cyan
Write-Host "?? Swagger UI: https://$APP_URL/swagger" -ForegroundColor Cyan

Write-Host "`n?? Next steps:" -ForegroundColor Yellow
Write-Host "1. Configure database connection string in App Service Configuration" -ForegroundColor White
Write-Host "2. Run database migrations" -ForegroundColor White
Write-Host "3. Configure application insights for monitoring" -ForegroundColor White
Write-Host "4. Set up custom domain and SSL certificate" -ForegroundColor White