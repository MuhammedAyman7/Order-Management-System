# Terms

A running glossary of backend terms learned while building this project. Each term is defined in one plain line.

| Term | Meaning |
|---|---|
| CI (Continuous Integration) | A server automatically builds and tests your code every time you push or open a Pull Request. |
| Job | A group of steps in a CI workflow that runs on one machine. |
| Step | A single command or action inside a job, such as `dotnet build`. |
| Smoke test | A quick basic test that checks the app starts and works at all. |
| Unit test vs integration test | A unit test calls the handler directly with mocks and never touches HTTP. An integration test runs several parts together, starting the API with `WebApplicationFactory` and sending a real request, so a wrong parameter binding or status code fails it. |
| `WebApplicationFactory` | A test helper that starts your ASP.NET Core app in memory so tests can call it with an `HttpClient`. |
| Arrange-Act-Assert | The test layout of setting up data, running the code, then checking the result. |
| Mock (Moq `Mock<T>`) | A fake implementation of an interface that records the calls made to it, so a handler can be tested without a database; the OMS tests mock `IRepository<T>` and `IUnitOfWork`. |
| Moq `Setup` / `Returns` / `Callback` / `Verify` / `Times` / `It.IsAny` | `Setup(...).Returns(...)` sets what a call returns, `Callback` runs code at the call (used to snapshot the request), `Verify(..., Times.Once)` asserts the call happened the expected number of times, and `It.IsAny<T>()` or `It.Is<T>(...)` match any argument or a condition. |
| Race condition | A bug where the result depends on which of two simultaneous operations finishes first, such as two orders buying the last item. |
| Optimistic concurrency | Let everyone work, and on save fail if someone else changed the row first. |
| Pessimistic concurrency | Lock the row while you work so nobody else can change it until you finish. |
| `RowVersion` | A column the database changes on every update, which EF Core uses to detect that a row changed since you read it. |
| Pull Request (PR) | A request to merge your branch into another branch, where others can review the changes first. |
| Soft delete | Deleting by setting a flag instead of removing the row: `IsDeleted` marks the row and `DeletedAt` records when, so nothing that points at it breaks. In OMS deleted products and users stay in the table, the by-id and update handlers return 404 for them, and the paged list filters `!p.IsDeleted`. |
| Idempotent (idempotency) | Doing the same request again produces the same result and never a second effect: a second DELETE finds `IsDeleted = true`, returns 404 and changes nothing more, and a payment request carries an idempotency key so a retry cannot charge twice. |
| `BaseEntity` | An abstract base class that holds the columns every entity shares (`Id`, `CreatedAt`, `UpdatedAt`, `IsDeleted`, `DeletedAt`), so each entity inherits them instead of repeating them. |
| Audit columns | Columns that record when a row was created or changed (`CreatedAt`, `UpdatedAt`, `DeletedAt`). They answer "when did this happen?" without extra code. |
| Generic constraint (`where T : BaseEntity`) | A rule on a type parameter that promises T is an entity with an `Id`, so the compiler lets a generic repository write a key selector for ordering; without it the repository cannot know the shape of the entity at all. |
| Deterministic ordering | An `ORDER BY` before `Skip` and `Take`, because without it the database is free to return rows in any order, so the same row can appear on two pages or be missed, and the bug only shows once the table grows. |
| Pagination | Sending a long list in small pages instead of all at once: the client asks for page 1, then page 2, and so on. |
| `Skip`/`Take` | `Skip(n)` jumps over the first n rows and `Take(n)` returns the next n rows. Together they select one page. |
| Offset pagination | `page` and `pageSize` translated into `Skip` and `Take`. `Skip((page - 1) * pageSize)` overflows `int` when the page is very large, so the value turns negative and SQL Server rejects it, which is why OMS caps the page at 10,000; total pages also has to guard against a page size of zero. Keyset pagination is the alternative when offset gets slow on deep pages. |
| `totalCount` vs page size | `totalCount` is how many rows exist in the whole list; page size is how many rows one page holds. You need both to know how many pages there are. |
| Clamping | Forcing a value into an allowed range: here a page below 1 becomes 1 and a `pageSize` above 50 becomes 50, so a client cannot ask for 1000 rows at once. |
| `AsNoTracking` | Tells EF Core not to watch the rows it reads, because they are only shown and never changed. It is faster and uses less memory. |
| DTO (Data Transfer Object) | A class shaped for what the client sends or gets back, separate from the entity; `ProductDto` for products and `UserDto` for users, which leaves `PasswordHash` out. The entity is the database row (`Product`), and we do not send it, so the client never sees columns like `IsDeleted`. |
| Model binding | ASP.NET Core filling action parameters from the request: `[FromBody]` from the JSON body, `[FromQuery]` from the query string (`page`, `pageSize`), `[FromRoute]` from the URL. `[JsonIgnore]` keeps a property out of binding and JSON, so `UpdateUserCommand.Id` cannot be sent in the body. |
| HTTP status codes | `200` for a successful read or update, `201` plus a `Location` header when a POST created a row (`CreatedAtAction`), `204` for a delete with nothing to return, `400` for an invalid body, `404` for an id that does not exist, `409` for a duplicate email or username on register. |
| Unique index | A database index that refuses a second row with the same value; `Users.Email` and `Users.Username` each have one, so a duplicate is stopped by the database even when the handler check is missed. |
| Filtered unique index | A unique index with a `WHERE` filter, so it only covers some rows: `HasFilter("[IsDeleted] = 0")` on `Users.Email` and `Users.Username`. A soft-deleted user drops out of the index, so the email and username become free for a new user, while two active users still cannot share them. |
| Composite index | One index over two or more columns, for queries that filter on them together, such as an order list by `UserId` and `OrderDate`; OMS does not have one yet. |
| Transaction | A group of writes that must all succeed or all fail together; creating an order will insert the order and decrement product stock in one, so a failure rolls both back. |
| Unit of Work | An object that tracks what the repositories changed and saves it once; `IUnitOfWork` in OMS wraps `SaveChangesAsync` plus the begin, commit and rollback calls. |
| `SaveChanges` | The EF Core call that turns tracked changes into SQL in one transaction; each OMS handler calls it once, so one request is one save. |
| `DbUpdateConcurrencyException` | The error EF Core throws on save when the row's `RowVersion` no longer matches the one you read, meaning someone else changed it first; the order flow will catch it and return `409 Conflict` instead of overwriting. |
| Expression tree | The structure an `Expression<Func<T,bool>>` is stored as: the lambda as data that EF can read and translate to SQL. A `Func<T,bool>` is compiled code EF cannot see inside, so repository filters and `AnyAsync` take the `Expression` form. |
| Optional filter expression | A parameter of type `Expression<Func<T,bool>>` that can be null. When it is given, the query keeps only the rows that match it, like `p => !p.IsDeleted`. |
| `AnyAsync` to EXISTS | `AnyAsync(predicate)` becomes `SELECT CASE WHEN EXISTS (...)` in SQL, so the database stops at the first match and sends back a bool instead of the rows. |
| `IQueryable` vs `IEnumerable` | `IQueryable` holds a query the provider translates to SQL when you enumerate it; `IEnumerable` holds data already in memory. `Where`, `OrderBy`, `Skip` and `Take` on `IQueryable` run in the database, on `IEnumerable` they run after every row is loaded. |
| Global query filter | An EF Core rule that is added to every query automatically, for example only products where `IsDeleted = false`. |
| AutoMapper `Profile`, `Map<T>` vs `ProjectTo<T>` | A `Profile` holds the mapping rules (`UserProfile`). `Map<T>` copies an object already loaded in memory; `ProjectTo<T>` puts the mapping into the SQL `SELECT` so only the needed columns are read. OMS uses `Map<T>` for `UserDto`; the Products handlers still map by hand. |
| Computed property (expression-bodied, `=>`) | A property worked out from other properties instead of stored in a column; `OrderItem.TotalPrice` is computed in code and ignored by EF, and `PagedResponse.TotalPages` divides the count by the page size with a guard for zero. |
| Tracked vs detached entity | A tracked entity is one the `DbContext` is watching, so it saves your changes; a detached entity is not watched, so your changes are lost. |
| `DbSet.Update` | Tells EF Core "this entity changed" and starts tracking it. We do not need it when the entity is already tracked. |
| Positional record | A record written on one line, like `record DeleteProductCommand(int Id)`. The constructor parameters are in the brackets, so you do not write the class and constructor by hand. |
| Ambiguous call cast | When the compiler cannot choose between two overloads (for example with `null`), we cast the value to the right type. |
| `IPasswordHasher` | ASP.NET Core's password hashing service, used as `PasswordHasher<User>` and registered in `Program.cs`; it salts and hashes with PBKDF2 and packs the version, salt and hash into one string, so the algorithm is never written by hand. |
| Salt | Random bytes added to a password before hashing and stored with the hash, so the same password hashes differently for every user and precomputed hash tables stop working. |
| PBKDF2 | A hashing function that repeats the hash many times on purpose (100,000 iterations in `PasswordHasher`), so every guess costs real work. |
| Migration `Up` / `Down` | `Up` applies a schema change and `Down` reverses it; both live in the same generated migration file, which is what makes `Update-Database` and a rollback possible. |
| Model snapshot | `AppDbContextModelSnapshot.cs`, EF Core's record of the model as of the last migration; the next migration is the diff against it, so the snapshot has to be committed with the migration. |
| Webhook | An HTTP call a payment provider makes to our API when something happens on its side, such as a payment succeeding, instead of us polling for the status. |
| Replay | Sending the same event or request again after it was already handled; the handler must recognise it by its key and do nothing the second time. |
