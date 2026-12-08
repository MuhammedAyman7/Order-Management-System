# Order Management System

A REST API for managing a shop's products, built with ASP.NET Core 9, EF Core and SQL Server. It is a learning project: the point is practice in layered design, EF Core and testing, so the API currently covers products while the domain model already holds users and orders.

## Tech stack

| Area | What it uses |
| --- | --- |
| Framework | .NET 9 (`net9.0`) ASP.NET Core Web API |
| Data | EF Core 9 with SQL Server, LocalDB for local development |
| Application layer | MediatR 12 |
| API description | Microsoft.AspNetCore.OpenApi, mapped only in Development |
| Tests | xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing, coverlet |
| CI | GitHub Actions: build and test on every push and pull request to main |

## Architecture

Five projects in one solution, with dependencies pointing inward, from the API toward the domain:

| Project | What it holds |
| --- | --- |
| `OMS_Domain` | Entities (`Product`, `User`, `Order`, `OrderItem`) and enums. No project references. |
| `OMS_Application` | Use cases and the contracts they need. `Feature/Products/Commands` and `Feature/Products/Queries` hold one folder per use case with its handler. `Interface/` has `IRepository<T>` and `IUnitOfWork`, `DTO/` has `ProductDto` and `PagedRequest`, `Common/` has `ResultResponse<T>` and `PagedResponse<T>`. |
| `OMS_Infrastructure` | The EF Core implementation: `Context/AppDbContext`, one `IEntityTypeConfiguration` per entity in `Configurations/`, `Repositories/Repository<T>` and `Repositories/UnitOfWork`, and the migrations. |
| `Order-Management-System` | The API project: `Program.cs` wires up the DbContext, MediatR and the repositories, and `Controllers/ProductsController.cs` exposes the endpoints. |
| `Order-Management-System.Tests` | xUnit tests for the handlers and one test for the health endpoint. |

Dependencies point inward: the API references Infrastructure and Application, Infrastructure references Application and Domain, Application references Domain, and Domain references nothing.

## Getting started

Prerequisites:

- .NET 9 SDK
- Visual Studio 2022 with the ASP.NET and web development workload
- SQL Server LocalDB, which ships with Visual Studio on Windows

The connection string lives in `Order-Management-System/appsettings.json` under the key `DC`. It points at `(localdb)\mssqllocaldb` and the database `OMSDb`, and contains no secrets.

Apply the migrations once. This project uses the EF Core Package Manager Console inside Visual Studio, not `dotnet ef`:

```powershell
# Tools > NuGet Package Manager > Package Manager Console
# Set the "Default project" dropdown to OMS_Infrastructure, then:
Update-Database
```

Run the API:

```powershell
dotnet run --project Order-Management-System
```

It listens on `http://localhost:5203` and `https://localhost:7152`, and the OpenAPI document is mapped in Development only. The requests in `Order-Management-System/Order-Management-System.http` cover the endpoints and the paging clamps.

Run the tests:

```powershell
dotnet test
```

## Endpoints

| Method | Route | Purpose |
| --- | --- | --- |
| `POST` | `/api/products` | Create a product and return its id. |
| `GET` | `/api/products/{id}` | Get one product by id. |
| `GET` | `/api/products?page=1&pageSize=10` | Get one page of products. Deleted products are left out. |
| `PUT` | `/api/products/{id}` | Update a product's name, description, price and stock. |
| `DELETE` | `/api/products/{id}` | Soft delete a product. |
| `GET` | `/health` | Health check, mapped directly in `Program.cs`. |

## Design decisions

- Generic repository and unit of work: the handlers depend on `IRepository<Product>` and `IUnitOfWork` instead of `DbContext`, so a handler can be tested with a mock and the persistence details stay in Infrastructure.
- `ResultResponse<T>`: a handler returns an application status such as Success, Created, NotFound or InvalidData with its data or errors, and the controller turns that into the HTTP status in one place, including the response for invalid model state.
- Soft delete: delete sets `IsDeleted` and `DeletedAt` instead of removing the row, and every read filters on `IsDeleted`, so a product that was removed from sale is still there in the data.
- Audit columns: the create handler sets `CreatedAt` (the column also has a `SYSUTCDATETIME()` default) and the update handler sets `UpdatedAt`, so the timestamps record when the change happened rather than when the row was saved.
- Pagination: `PagedRequest` comes in and `PagedResponse<T>` goes out with the items, the page, the page size and the total count. The list handler keeps the page at 1 or above, sets the page size to 10 when it is below 1, and caps it at 50, so one request cannot pull the whole table.

## Testing

The test project covers two levels. The handler tests use Moq to fake the repository and the unit of work, and check the paths that matter: create, get by id for a product that exists and one that does not, update for a live product and for a deleted one, soft delete, an already deleted product, the paged list, and the page size clamp. The integration test starts the real application in memory with `WebApplicationFactory` and calls `/health`.

Run them with `dotnet test`, or from the Test Explorer in Visual Studio. The workflow in `.github/workflows/CI.yml` restores, builds in Release and runs the tests on `ubuntu-latest` with the .NET 9 SDK for every push and pull request to `main`.

## Project structure

```
Order-Management-System.sln
├── OMS_Domain/                     entities and enums
│   ├── Entities/                   Product, User, Order, OrderItem
│   └── Enums/                      OrderStatus, UserRole, AppStatusCodesEnum
├── OMS_Application/                use cases and their contracts
│   ├── Feature/Products/           one folder per command or query
│   ├── Interface/                  IRepository<T>, IUnitOfWork
│   ├── DTO/                        ProductDto, PagedRequest
│   └── Common/                     ResultResponse<T>, PagedResponse<T>
├── OMS_Infrastructure/             the EF Core implementation
│   ├── Context/                    AppDbContext
│   ├── Configurations/             one config class per entity
│   ├── Repositories/               Repository<T>, UnitOfWork
│   └── Migrations/                 InitialCreate, AddIsDeleteFlage
├── Order-Management-System/        the API project
│   ├── Controllers/                ProductsController
│   ├── Program.cs                  DI, DbContext, MediatR, pipeline
│   └── appsettings.json            connection string "DC"
├── Order-Management-System.Tests/  xUnit tests
├── .github/workflows/CI.yml        build and test on push and PR
└── terms.md                        glossary of backend terms
```
