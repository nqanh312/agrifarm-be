# AgriFarm_BE (Backend)

This is the backend for the Rice Cultivation Process Management System (GlobalG.A.P. compliant).

## Features
- Modular .NET Core microservices for farm management, disease tracking, checklist (GlobalG.A.P.), and more.
- API Gateway (Ocelot) for unified routing.
- Message bus (RabbitMQ) for event-driven communication.
- PostgreSQL support (see docker-compose for DB setup).

## Main Services
- Service.ChecklistGlobalGAP: Manage GlobalG.A.P. compliance checklists.
- Service.Disease: Disease data and diagnosis integration.
- Service.FarmRegistration, Service.FarmSite, Service.Identity, etc.

## Project Structure
```
src/
  Core/           # Shared domain, CQRS, middleware, etc.
  Gateways/       # API Gateway (Ocelot)
  Infrastructure/ # Data access, integration, domain infra
  Services/       # Business microservices
```

## Quick Start (Development)
1. Clone repo, open `AgriFarm_BE.sln` in Visual Studio or VS Code.
2. Copy `docker-compose.yml` to your dev environment.
3. Run:
   ```bash
   docker-compose up -d
   ```
4. Build and run services from Visual Studio or with `dotnet run` in each service folder.

## Deployment
- Use the main `docker-compose.yml` for local/dev orchestration.
- For production, configure environment variables and secrets as needed.