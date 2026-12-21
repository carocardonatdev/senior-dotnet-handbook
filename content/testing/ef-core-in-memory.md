---
title: Why is the EF Core in-memory provider a poor stand-in for SQL Server?
level: mid
summary: It is not a relational database. It does not enforce foreign keys, run SQL or support real transactions, so tests can pass with code that fails in production.
tags: [ef-core, integration-tests, containers]
related: [testing/unit-or-integration]
---

The in-memory provider runs LINQ over objects. A query that cannot be translated to SQL can succeed there and throw in production. String comparison is case-sensitive, while a typical SQL Server collation is not. Raw SQL does not work at all.

SQLite in memory is closer, since it is relational, but its types and SQL dialect still differ.

The most faithful option is the same engine you deploy. **Testcontainers** starts a real SQL Server in Docker for the test run.

## Example

```csharp
public sealed class DatabaseFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container = new MsSqlBuilder(
        "mcr.microsoft.com/mssql/server:2022-latest").Build();

    public string ConnectionString => _container.GetConnectionString();

    public Task InitializeAsync() => _container.StartAsync();

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}
```

## Likely follow-up

**Isn't that too slow?** Starting the container is the slow part, so share it across tests through a fixture. Reset the data between tests with a tool such as Respawn, or run each test in a transaction that is rolled back.
