# ── Stage 1: Build ────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first (Docker layer caching)
COPY OrsDemo.sln ./
COPY src/OrsDemo.Domain/OrsDemo.Domain.csproj            src/OrsDemo.Domain/
COPY src/OrsDemo.Application/OrsDemo.Application.csproj  src/OrsDemo.Application/
COPY src/OrsDemo.Infrastructure/OrsDemo.Infrastructure.csproj src/OrsDemo.Infrastructure/
COPY src/OrsDemo.Api/OrsDemo.Api.csproj                  src/OrsDemo.Api/

# Restore NuGet packages
RUN dotnet restore

# Copy all source code
COPY . .

# Build & publish in Release mode
RUN dotnet publish src/OrsDemo.Api/OrsDemo.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ── Stage 2: Runtime ──────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Create a non-root user for security
RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser
USER appuser

COPY --from=build /app/publish .

# Expose HTTP port
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "OrsDemo.Api.dll"]
