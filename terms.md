# Terms

A running glossary of backend terms learned while building this project. Each term is defined in one plain line.

| Term | Meaning |
|---|---|
| CI (Continuous Integration) | A server automatically builds and tests your code every time you push or open a Pull Request. |
| Job | A group of steps in a CI workflow that runs on one machine. |
| Step | A single command or action inside a job, such as `dotnet build`. |
| Smoke test | A quick basic test that checks the app starts and works at all. |
| Integration test | A test that runs several parts together (for example the real API pipeline) instead of one class alone. |
| WebApplicationFactory | A test helper that starts your ASP.NET Core app in memory so tests can call it with an `HttpClient`. |
| Arrange-Act-Assert | The test layout of setting up data, running the code, then checking the result. |
| Race condition | A bug where the result depends on which of two simultaneous operations finishes first, such as two orders buying the last item. |
| Optimistic concurrency | Let everyone work, and on save fail if someone else changed the row first. |
| Pessimistic concurrency | Lock the row while you work so nobody else can change it until you finish. |
| RowVersion | A column the database changes on every update, which EF Core uses to detect that a row changed since you read it. |
| Pull Request (PR) | A request to merge your branch into another branch, where others can review the changes first. |
| BaseEntity | An abstract base class that holds the columns every entity shares (`Id`, `CreatedAt`, `UpdatedAt`, `IsDeleted`, `DeletedAt`), so each entity inherits them instead of repeating them. |
| Generic constraint (`where T : BaseEntity`) | A rule on a type parameter that promises T is an entity with an `Id`, so the compiler lets a generic repository write a key selector for ordering; without it the repository cannot know the shape of the entity at all. |
| Deterministic ordering | An `ORDER BY` before `Skip` and `Take`, because without it the database is free to return rows in any order, so the same row can appear on two pages or be missed, and the bug only shows once the table grows. |
| Offset pagination | `page` and `pageSize` translated into `Skip` and `Take`; `page` is unbounded so the skip arithmetic can overflow, and total pages must guard against a page size of zero. Keyset pagination is the alternative when offset gets slow on deep pages. |
