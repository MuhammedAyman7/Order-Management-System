# Order Management System

REST API for managing products and orders for a single shop, with Admin and Client roles.

> **Status:** Early development. This is a practice project.

---

## Features

### Implemented
- ASP.NET Core Web API project setup
- `/health` endpoint (smoke test with xUnit and `WebApplicationFactory` in progress)

### Planned
- JWT login and registration with refresh tokens
- Product management (Admin only)
- Order creation with stock checks inside a transaction
- Optimistic concurrency on stock (`RowVersion`) to prevent race conditions
- GitHub Actions CI (build and test on every push and Pull Request)
- Dockerfile, caching, deployment

## Tech Stack

| Area | Technology |
|---|---|
| Framework | .NET <!-- TODO: version -->, ASP.NET Core Web API |
| Data | EF Core |
| Testing | xUnit |
| CI/CD | GitHub Actions (planned) |

## Getting Started

```bash
git clone https://github.com/MuhammedAyman7/Order-Management-System
cd Order-Management-System
dotnet restore
dotnet run --project <API project folder>
dotnet test
```

## API Endpoints

To be added as they are built.
