# ORS Demo — OpenRouteService C# Clean Architecture Demo

A production-ready ASP.NET Core 8 Web API that covers **all** OpenRouteService endpoints, structured with **Clean Architecture**, **SOLID principles**, and design patterns from **[refactoring.guru](https://refactoring.guru/design-patterns)**.

---

## Architecture

```
OrsDemo/
├── src/
│   ├── OrsDemo.Domain/           ← Entities, Value Objects, Repository interfaces, Enums
│   ├── OrsDemo.Application/      ← MediatR Queries/Commands, Validators, Pipeline Behaviors
│   ├── OrsDemo.Infrastructure/   ← HTTP client, Repository implementations, Decorators, Factory
│   └── OrsDemo.Api/              ← ASP.NET Core controllers, Middleware, Swagger
├── Dockerfile
├── docker-compose.yml
└── .env.example
```

### Dependency Flow (Clean Architecture)

```
Api ──► Application ──► Domain
         ▲
Infrastructure ──────────►
```

Infrastructure depends on Domain interfaces — the Domain has **zero** external dependencies.

---

## Design Patterns Implemented

| Pattern | Location | Purpose |
|---------|----------|---------|
| **Repository** | `Domain/Interfaces/` + `Infrastructure/Repositories/` | Abstracts ORS HTTP calls behind domain interfaces |
| **Decorator** | `Infrastructure/Decorators/` | Adds in-memory caching to Directions, Isochrone, Geocoding repositories without touching originals |
| **Factory Method** | `Infrastructure/Factories/RepositoryFactory.cs` | Constructs decorated repository chains |
| **Facade** | `Infrastructure/Http/OrsHttpClient.cs` | Single entry point for all ORS HTTP calls (auth, error mapping, serialisation) |
| **Mediator (CQRS)** | `Application/**/Queries/` + `Application/**/Commands/` | MediatR decouples controllers from handlers |
| **Chain of Responsibility** | `Application/Common/Behaviors/` + `Api/Middleware/` | `LoggingBehavior` → `ValidationBehavior` → handler; global exception middleware |
| **Strategy** | `Domain/ValueObjects/RouteProfile.cs` | Routing profile is a pluggable value-object strategy |
| **Value Object** | `Domain/ValueObjects/` | `Coordinate`, `BoundingBox`, `RouteProfile` — immutable, self-validating |
| **Command/Query Separation** | Application layer | Queries are read-only; Optimization uses `Command` |

---

## ORS APIs Covered

| Endpoint | Method | Controller |
|----------|--------|------------|
| `/v2/directions/{profile}` GET | Simple two-point route | `DirectionsController` |
| `/v2/directions/{profile}` POST | Full options route | `DirectionsController` |
| `/v2/isochrones/{profile}` | Reachability polygons | `IsochronesController` |
| `/v2/matrix/{profile}` | Duration/distance matrix | `MatrixController` |
| `/v2/snap/{profile}/geojson` | Snap to road network | `SnappingController` |
| `/v2/export/{profile}/json` | Export graph | `ExportController` |
| `/pois` | Points of interest | `PoisController` |
| `/optimization` | Vehicle routing (VRP) | `OptimizationController` |
| `/elevation/point` GET+POST | Point elevation | `ElevationController` |
| `/elevation/line` | Line elevation | `ElevationController` |
| `/geocode/search` | Forward geocode | `GeocodingController` |
| `/geocode/autocomplete` | Autocomplete | `GeocodingController` |
| `/geocode/search/structured` | Structured geocode | `GeocodingController` |
| `/geocode/reverse` | Reverse geocode | `GeocodingController` |

---

## Quick Start

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- A free [ORS API key](https://openrouteservice.org/dev/#/signup)

### Run locally

```bash
# 1. Clone / open the project
cd OrsDemo

# 2. Set your API key
$env:OpenRouteService__ApiKey = "YOUR_API_KEY"   # PowerShell
# or
export OpenRouteService__ApiKey=YOUR_API_KEY      # bash

# 3. Run
dotnet run --project src/OrsDemo.Api

# Swagger UI → http://localhost:5000
```

### Run with Docker

```bash
# 1. Copy .env file
cp .env.example .env
# Edit .env and add your ORS_API_KEY

# 2. Build & start
docker compose up --build

# API → http://localhost:8080
# Swagger UI → http://localhost:8080 (root)
# Health check → http://localhost:8080/health
```

---

## Example Requests

### Directions
```http
POST /api/directions/driving-car
Content-Type: application/json

{
  "coordinates": [[8.681495, 49.41461], [8.687872, 49.420318]],
  "alternativeRoutes": false,
  "instructions": true
}
```

### Isochrones
```http
POST /api/isochrones/foot-walking
Content-Type: application/json

{
  "locations": [[8.681495, 49.41461]],
  "range": [300, 600],
  "rangeType": "time"
}
```

### Matrix
```http
POST /api/matrix/driving-car
Content-Type: application/json

{
  "locations": [[9.70093, 48.477473], [9.207916, 49.153868], [37.573242, 55.801281]],
  "metrics": ["duration", "distance"]
}
```

### Geocode
```http
GET /api/geocoding/search?text=Heidelberg&size=5
GET /api/geocoding/reverse?lon=8.6821&lat=49.4094
GET /api/geocoding/autocomplete?text=Heidel
GET /api/geocoding/search/structured?city=Heidelberg&country=Germany
```

### Elevation
```http
GET /api/elevation/point?lon=13.349762&lat=38.112952

POST /api/elevation/line
{ "geometry": [[13.349762, 38.112952], [12.638397, 37.645772]] }
```

### POIs
```http
POST /api/pois
{
  "geoJson": "{\"type\":\"Point\",\"coordinates\":[8.8034,53.0756]}",
  "buffer": 500,
  "categoryGroupIds": [560],
  "limit": 20
}
```

### Optimization (VRP)
```http
POST /api/optimization
{
  "vehicles": [{ "id": 0, "start": [2.35044, 48.71764], "end": [2.35044, 48.71764], "capacity": [4] }],
  "jobs": [
    { "id": 1, "location": [1.98935, 48.701], "delivery": [1] },
    { "id": 2, "location": [2.03655, 48.61128], "delivery": [1] }
  ],
  "shipments": []
}
```

### Snapping
```http
POST /api/snapping/driving-car
{ "locations": [[8.681495, 49.41461]], "radius": 350 }
```

### Graph Export
```http
POST /api/export/driving-car
{ "bbox": [8.6, 49.4, 8.7, 49.5], "format": "json" }
```

---

## SOLID Principles

| Principle | How applied |
|-----------|-------------|
| **S**ingle Responsibility | Each class has one job: Repository fetches, Decorator caches, Behavior logs |
| **O**pen/Closed | New services → new repository + interface; existing code unchanged |
| **L**iskov Substitution | `CachingDirectionsRepository` is a drop-in for `IDirectionsRepository` |
| **I**nterface Segregation | 9 focused repository interfaces instead of one monolithic `IOrsClient` |
| **D**ependency Inversion | Application depends on `IDirectionsRepository`; Infrastructure provides the impl |
