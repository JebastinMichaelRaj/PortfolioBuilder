# =====================================================
# Portfolio Builder — Dockerfile
# Multi-stage build: Build → Runtime
# =====================================================

# ── Stage 1: Build ──────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files first (layer-cache friendly)
COPY PortfolioBuilder.Core/PortfolioBuilder.Core.csproj               PortfolioBuilder.Core/
COPY PortfolioBuilder.Security/PortfolioBuilder.Security.csproj        PortfolioBuilder.Security/
COPY PortfolioBuilder.Infrastructure/PortfolioBuilder.Infrastructure.csproj PortfolioBuilder.Infrastructure/
COPY PortfolioBuilder.Services/PortfolioBuilder.Services.csproj        PortfolioBuilder.Services/
COPY PortfolioBuilder.Web/PortfolioBuilder.Web.csproj                  PortfolioBuilder.Web/

# Restore all packages
RUN dotnet restore PortfolioBuilder.Web/PortfolioBuilder.Web.csproj

# Copy all source files
COPY . .

# Publish in Release mode
RUN dotnet publish PortfolioBuilder.Web/PortfolioBuilder.Web.csproj \
    -c Release -o /app/publish --no-restore

# ── Stage 2: Runtime ────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Create upload directory
RUN mkdir -p /app/wwwroot/uploads/profiles

# Copy published output
COPY --from=build /app/publish .

# Expose HTTP port
EXPOSE 8080

# Non-root user for security
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

ENTRYPOINT ["dotnet", "PortfolioBuilder.Web.dll"]
