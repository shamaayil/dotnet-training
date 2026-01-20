# Inventory Web API – Project V2

## Design Decisions
- Reused domain and services from Week 1
- Controllers are thin; logic resides in services
- DTOs isolate API contracts from domain
- Model validation handled by ASP.NET Core
- Correct HTTP status codes enforced

## Architecture
- Domain: Immutable business models
- Services: Business logic
- API: HTTP concerns only

## How to Run
dotnet run --project Inventory.Api
