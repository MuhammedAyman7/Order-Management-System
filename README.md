# Order Management System

A REST API for a small shop's products, customers and orders, built with ASP.NET Core 9, EF Core and SQL Server. It is a learning project: the point is practice in layered design, EF Core, MediatR and testing, so each layer is written out by hand and every use case is a class you can read on its own.

The API covers the product catalogue, user registration and management, and orders from creation to delivery, including stock handling and the rules for what may change at which status. Authentication is the next step, so today the endpoints are open and the role on a new user is always `Customer`.

## Tech stack

| Area | What it uses |
| --- | --- |
| Framework | .NET 9 (`net9.0`) ASP.NET Core Web API |
| Data | EF Core 9 with SQL Server, LocalDB for local development |
| Application layer | MediatR 12, one handler per use case |
| Mapping | AutoMapper 17, in the user and order handlers; the product handlers map by hand |
| Passwords | ASP.NET Core Identity's `PasswordHasher<User>`, which is PBKDF2 with a per-password salt |
| API description | Swashbuckle 10: the OpenAPI document and Swagger UI, served in Development only |
| Tests | xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing, coverlet |
| CI | GitHub Actions: build and test on every push and pull request to main |

## Architecture

Five projects in one solution, with dependencies pointing inward, from the API toward the domain:

| Project | What it holds |
| --- | --- |
| `OMS_Domain` | Entities (`Product`, `User`, `Order`, `OrderItem`) on a small base hierarchy, the enums, and the business rules that need no database: `Rules/OrderStatusRules`. No project references. |
| `OMS_Application` | Use cases and the contracts they need. `Feature/Products`, `Feature/User` and `Feature/Orders`, each with one folder per command or query next to its handler. `Interface/` has `IRepository<T>` and `IUnitOfWork`, `DTO/` the request and response shapes, `Profiles/` the AutoMapper profiles, `Common/` `ResultResponse<T>` and `PagedResponse<T>`. |
| `OMS_Infrastructure` | The EF Core implementation: `Context/AppDbContext`, one `IEntityTypeConfiguration` per entity in `Configurations/`, `Repositories/Repository<T>` and `Repositories/UnitOfWork`, and the migrations. |
| `Order-Management-System` | The API project: `Program.cs` wires up the DbContext, MediatR, AutoMapper, the repositories and the password hasher, and `Controllers/` holds `ProductsController`, `UsersController` and `OrderController`. |
| `Order-Management-System.Tests` | xUnit tests for the handlers, plus one integration test for the health endpoint. |

Dependencies point inward: the API references Infrastructure and Application, Infrastructure references Application and Domain, Application references Domain, and Domain references nothing.

The entities share a base hierarchy in `OMS_Domain/Entities/Base`. `BaseEntity` holds `Id` and `CreatedAt`, `AuditableEntity` adds `UpdatedAt`, and `SoftDeletableEntity` adds `IsDeleted` and `DeletedAt`. Products and users are soft deletable; orders are only auditable. The repository is constrained to `where T : BaseEntity`, which is why every root entity inherits from it.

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

The migrations in order are `InitialCreate`, `AddIsDeleteFlage`, `AddBaseEntityToOrderAndUser`, `AddUserAndOrderFields`, `FilteredUserUniqueIndexes`, `AddCancelledAt` and `AddDeliveredAt`. To change the model, add a migration the same way and commit the generated files together with the model snapshot.

Run the API:

```powershell
dotnet run --project Order-Management-System
```

It listens on `http://localhost:5203` and `https://localhost:7152`. In Development the Swagger UI is at `/swagger`, which is the quickest way to call the endpoints. The requests in `Order-Management-System/Order-Management-System.http` cover the products and users endpoints and the paging clamps; the orders endpoints are not in that file yet.

Run the tests:

```powershell
dotnet test
```

## Endpoints

### Products

| Method | Route | Purpose |
| --- | --- | --- |
| `POST` | `/api/Products` | Create a product and return its id with a `Location` header. |
| `GET` | `/api/Products/{id}` | Get one product by id. A deleted product answers `404`. |
| `GET` | `/api/Products?page=1&pageSize=10` | Get one page of products. Deleted products are left out. |
| `PUT` | `/api/Products/{id}` | Update a product's name, description, price and stock, and return the updated product. |
| `DELETE` | `/api/Products/{id}` | Soft delete a product. |

### Users

| Method | Route | Purpose |
| --- | --- | --- |
| `POST` | `/api/Users` | Register a user. The role is always set to `Customer` here, whatever the body says. Returns `201` with the new id, or `409` when the email or the username is taken. |
| `GET` | `/api/Users/{id}` | Get one user as a `UserDto`, which leaves the password hash out. |
| `GET` | `/api/Users?page=1&pageSize=10` | Get one page of active users. |
| `PUT` | `/api/Users/{id}` | Update the full name, phone and address, and the password when one is sent. Returns the updated `UserDto`. |
| `DELETE` | `/api/Users/{id}` | Soft delete a user and answer `204`. |

Registration validates the body: full name up to 100 characters, username up to 50, a valid email address, a password of at least 8 characters, a phone number of 11 to 20 characters, and an optional address up to 500. `Users.Email` and `Users.Username` each have a unique index filtered to `IsDeleted = 0`, so a soft-deleted user frees its email and username for a new one.

### Orders

| Method | Route | Purpose |
| --- | --- | --- |
| `POST` | `/api/Order` | Create an order from a list of products and quantities. Returns `201` with the order. |
| `GET` | `/api/Order/{id}` | Get one order with its items and product names. |
| `GET` | `/api/Order?page=1&pageSize=10` | Get one page of order summaries: id, date, status and total. |
| `PUT` | `/api/Order/{id}` | Change the shipping address while the order allows it. |
| `PUT` | `/api/Order/{id}/status` | Move the order to its next status. |

Creating an order:

```json
POST /api/Order
{
  "userId": 1,
  "items": [
    { "productId": 3, "quantity": 2 },
    { "productId": 5, "quantity": 1 }
  ],
  "shippingAddress": "12 Nile Street, Giza"
}
```

`shippingAddress` is optional in the body: when it is missing the user's own `Address` is used, and when neither exists the request is rejected with `400`. The unit price of every line comes from the product row, never from the client, and the total is worked out from those prices.

Changing a status:

```json
PUT /api/Order/7/status
{ "status": "Shipped" }
```

`status` is the enum name as a string, one of `Pending`, `Processing`, `Shipped`, `OutForDelivery`, `Delivered` or `Cancelled`. An order may only move along these transitions:

| From | Allowed next |
| --- | --- |
| `Pending` | `Processing`, `Cancelled` |
| `Processing` | `Shipped`, `Cancelled` |
| `Shipped` | `OutForDelivery` |
| `OutForDelivery` | `Delivered` |
| `Delivered`, `Cancelled` | nothing, they are final |

Any other move answers `400` and leaves the order alone. Cancelling sets `CancelledAt` and puts every item's quantity back into product stock; delivering sets `DeliveredAt`.

Changing the address:

```json
PUT /api/Order/7
{ "shippingAddress": "4 El Nasr Road, Cairo" }
```

The address can change while the order is `Pending`, `Processing` or `Shipped`. Once it is `OutForDelivery`, `Delivered` or `Cancelled` the address is locked and the request answers `400`.

### Health

| Method | Route | Purpose |
| --- | --- | --- |
| `GET` | `/health` | Health check, mapped directly in `Program.cs`. It answers without touching the database. |

### Response shape

A handler returns `ResultResponse<T>`, and the controller turns its status into the HTTP status in one place:

```json
{
  "statusCode": "NotFound",
  "message": "Order not found",
  "data": null,
  "errors": null
}
```

`statusCode` is the name of the `AppStatusCodesEnum` value, because the enum is serialized as a string. `Success` becomes `200`, `Created` becomes `201` with a `Location` header, `InvalidData` becomes `400`, `NotFound` becomes `404`, `Conflict` becomes `409`, and anything else becomes `500`. An invalid model state is rendered with the same envelope through `InvalidModelStateResponseFactory` in `Program.cs`, with the validation messages in `errors`.

The paged endpoints return `PagedResponse<T>` in `data`: `items`, `page`, `pageSize`, `totalCount` and a computed `totalPages`. Every endpoint returns that envelope, with one exception: a successful delete answers `204` with no body.

## Design decisions

- Generic repository and unit of work: the handlers depend on `IRepository<T>` and `IUnitOfWork` instead of `DbContext`, so a handler can be tested with a mock and the persistence details stay in Infrastructure. `IRepository<T>` has the reads the use cases need, including `FirstOrDefaultAsync` and `AnyAsync` for existence checks, `ListAsync` for a set of rows in one query, `GetPagedAsync` with an optional filter, and `GetByIdWithIncludesAsync` for the order handlers that need the items and their products.
- `ResultResponse<T>`: a handler returns an application status such as Success, Created, NotFound, InvalidData or Conflict with its data or message, and the controller maps it to the HTTP status in one place, including the response for invalid model state. Failures are values the handler returns, not exceptions it throws.
- Validation with data annotations: the commands carry `[Required]`, `[StringLength]`, `[MaxLength]`, `[Range]` and `[EmailAddress]`, and ASP.NET Core rejects the request before the handler runs. The id always comes from the route, so it is marked `[JsonIgnore]` on the command and the controller copies it across, which stops a client from changing the row it targets in the body.
- Business rules in the domain: `OMS_Domain/Rules/OrderStatusRules` answers two questions, whether a status may change to another and whether the address may still change. The domain holds the rule and the order handlers ask it, so the rule lives in one place, and the tests reach it through those handlers.
- Soft delete: delete sets `IsDeleted` and `DeletedAt` instead of removing the row, and every read filters on `IsDeleted`, so a product or user that was removed is still there in the data. Deleting something already deleted answers `404`, which keeps a repeat delete harmless.
- Filtered unique index: the unique indexes on `Users.Email` and `Users.Username` carry `HasFilter("[IsDeleted] = 0")`, so a soft-deleted user drops out of the index and the address becomes free, while two active users still cannot share one. The handler also checks for a duplicate first and answers `409` with the field that clashed.
- Audit columns: the create handler sets `CreatedAt` (the column also has a `SYSUTCDATETIME()` default) and the update handlers set `UpdatedAt`, so the timestamps record when the change happened rather than when the row was saved. `CancelledAt` and `DeliveredAt` record the two status changes that matter later.
- Pagination: `PagedRequest` comes in and `PagedResponse<T>` goes out with the items, the page, the page size, the total count and the total pages. The list handlers keep the page at 1 or above and cap it at 10,000, default the page size to 10 when it is below 1, and cap it at 50, so one request cannot pull the whole table. The repository orders by `Id`, so paging is stable.
- Order creation is one save: the handler loads the user, works out the address, merges duplicate lines for the same product, loads the products in one query, rejects the order when one is missing (`404`) or short of stock (`400`), then writes the order with its items and decrements stock in the same `SaveChangesAsync`, which EF Core runs in a single transaction. Either the order and the stock change both land or neither does.
- Concurrency: `Product.RowVersion` is an EF Core rowversion, so a stock decrement that loses a race throws `DbUpdateConcurrencyException` and the order handler answers `409` instead of selling stock twice. The status handler catches the same exception, so two requests changing one order at once cannot silently overwrite each other.
- Passwords: `PasswordHasher<User>` hashes the password with PBKDF2 and a per-password salt, and the hash is the only thing stored. `UserDto` has no password field, so a hash never leaves the API.
- Mapping: AutoMapper profiles in `OMS_Application/Profiles` map `User` to `UserDto` and `Order` and `OrderItem` to their DTOs, including the enum to its string name. The product handlers still map by hand, which is the older code and is left as it is on purpose: it shows both ways side by side.

## Testing

The test project covers two levels. The handler tests use Moq to fake the repository, the unit of work and, for the mapped handlers, `IMapper`. They check the paths that matter:

- Products: create, get by id for a product that exists and one that does not, update for a live product and for a deleted one, soft delete, an already deleted product, the paged list, and the page size and page number clamps plus the `totalPages` guard.
- Users: create with a duplicate email and with valid data, which checks that the password was hashed rather than stored, that the role defaults to `Customer` and that nothing is added on a conflict; get by id for a missing and a deleted user; the paged list; delete for a live, missing and already deleted user; and update with and without a password and for a missing user.
- Orders: the status handler for a missing order, an illegal move from a final status, a legal move, cancelling (which restores stock and sets `CancelledAt`), delivering (which sets `DeliveredAt`), a concurrency conflict, and cancelling twice. The address handler for a missing order, the three locked statuses and the three that allow a change, which also checks `UpdatedAt`.

The HTTP smoke test starts the API with `WebApplicationFactory` and calls `/health` without a database. CI on Ubuntu runs this test and the unit tests with `dotnet test --filter "Category!=Integration"`.

On Windows with SQL Server LocalDB installed, run `dotnet test --filter "Category=Integration"` for the SQL Server tests, or `dotnet test` for the full suite. The concurrency test creates a unique `OMSDb_Tests_<guid>` database, applies migrations, seeds its own user and order, checks the winning address after a stale write, and drops only its temporary database. No existing application data is needed.

In the Docker phase, move the SQL Server tests to Testcontainers and remove the temporary CI filter.

## Not built yet

- Authentication and authorization. JWT and refresh tokens are the next step, and the middleware place for them is already marked in `Program.cs`. Until then no endpoint checks who is calling it, `POST /api/Users` forces the role to `Customer` (with a `TODO` in the controller), and an order can be created for any `userId`.
- An exception-handling middleware, so an unexpected error answers in the same envelope as everything else.
- The EF Core global query filter for soft delete. The handlers filter deleted rows themselves today.
- Integration tests beyond `/health`, and handler tests for order creation.

## Project structure

```
Order-Management-System.sln
├── OMS_Domain/                     entities, enums and rules
│   ├── Entities/                   Product, User, Order, OrderItem
│   │   └── Base/                   BaseEntity, AuditableEntity, SoftDeletableEntity
│   ├── Enums/                      OrderStatus, UserRole, AppStatusCodesEnum
│   └── Rules/                      OrderStatusRules
├── OMS_Application/                use cases and their contracts
│   ├── Feature/Products/           one folder per command or query
│   ├── Feature/User/
│   ├── Feature/Orders/
│   ├── Interface/                  IRepository<T>, IUnitOfWork
│   ├── DTO/                        ProductDto, UserDto, OrderDto, OrderSummaryDto, PagedRequest
│   ├── Profiles/                   UserProfile, OrderProfile
│   └── Common/                     ResultResponse<T>, PagedResponse<T>
├── OMS_Infrastructure/             the EF Core implementation
│   ├── Context/                    AppDbContext
│   ├── Configurations/             one config class per entity
│   ├── Repositories/               Repository<T>, UnitOfWork
│   └── Migrations/                 InitialCreate through AddDeliveredAt
├── Order-Management-System/        the API project
│   ├── Controllers/                ProductsController, UsersController, OrderController
│   ├── Program.cs                  DI, DbContext, MediatR, AutoMapper, pipeline
│   ├── appsettings.json            connection string "DC"
│   └── Order-Management-System.http  manual requests
├── Order-Management-System.Tests/  xUnit tests
├── .github/workflows/CI.yml        build and test on push and PR
├── terms.md                        glossary of backend terms
└── terms.html                      the same glossary as a page to open in a browser
```

The glossary is in `terms.md`, and `terms.html` is the same glossary as a page you can open in a browser.
