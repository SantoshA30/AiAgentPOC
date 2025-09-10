# Multi-stage Dockerfile for AgentDemo.Api
# Stage 1: Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution file (if exists) and project files
COPY *.sln ./
COPY AgentDemo.Api/AgentDemo.Api.csproj AgentDemo.Api/
COPY AgentDemo.Tests/AgentDemo.Tests.csproj AgentDemo.Tests/

# Restore dependencies
RUN dotnet restore AgentDemo.Api/AgentDemo.Api.csproj

# Copy source code
COPY AgentDemo.Api/ AgentDemo.Api/
COPY AgentDemo.Tests/ AgentDemo.Tests/

# Build the application
WORKDIR /src/AgentDemo.Api
RUN dotnet build AgentDemo.Api.csproj -c Release -o /app/build

# Stage 2: Publish stage
FROM build AS publish
RUN dotnet publish AgentDemo.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Create a non-root user for security
RUN adduser --disabled-password --gecos '' --uid 1001 appuser && chown -R appuser /app
USER appuser

# Copy published application
COPY --from=publish /app/publish .

# Expose port 8080 for Azure App Service
EXPOSE 8080

# Set environment variables for Azure App Service
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Configure logging for Azure
ENV Logging__Console__FormatterName=simple

# Health check (optional but recommended for production)
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

# Entry point
ENTRYPOINT ["dotnet", "AgentDemo.Api.dll"]