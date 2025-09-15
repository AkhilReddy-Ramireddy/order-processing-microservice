# Real-Time Order Processing Microservice (Detailed Implementation)

This repository contains a sample **detailed** implementation of a real-time order processing microservice:
- ASP.NET Core Web API (`OrderProcessing.Api`) that receives orders and writes them to a SQL Server database.
- A Worker Service (`OrderProcessing.Worker`) using `BackgroundService` and `async/await` to parallel-validate and process orders.
- Shared Core project (`OrderProcessing.Core`) containing EF Core `DbContext` and domain models.
- Dockerfiles for API and Worker, `docker-compose.yml` for local testing.
- `azure-pipelines.yml` template for CI/CD deployment to AKS (needs secrets/configuration).

## How to use

1. Ensure you have .NET SDK (7.0+), Docker, and Docker Compose installed.
2. (Optional) Set up SQL Server and configure `ConnectionStrings__DefaultConnection` environment variable.
3. Build & run locally:
   - `dotnet build`
   - `dotnet run --project src/OrderProcessing.Api`
   - `dotnet run --project src/OrderProcessing.Worker`
4. Or use Docker Compose:
   - `docker compose up --build`
5. CI/CD:
   - Edit `azure-pipelines.yml` to include your Azure subscription and AKS details.

## Notes
- This sample uses EF Core with SQL Server by default. For quick local dev you can point connection string to a local SQL Server container included in `docker-compose`.
- The worker demonstrates parallel validation using `Task.WhenAll` and `SemaphoreSlim` to bound concurrency.
