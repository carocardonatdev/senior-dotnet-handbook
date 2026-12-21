---
title: When would you choose Dapper or ADO.NET over EF Core?
level: mid
summary: EF Core by default, for its productivity, change tracking and migrations. Dapper when you want to write the SQL yourself, such as complex reports or very hot queries. They can be used together.
tags: [ef-core, dapper, ado-net]
related: [data-access/n-plus-one, data-access/sql-injection]
---

- **EF Core** generates SQL, tracks changes and manages the schema. Its cost is that someone has to look at the SQL it generates.
- **Dapper** maps the result of your SQL to objects and little else. You have full control and also full responsibility for the queries.
- **ADO.NET** is the base of both. Today it is justified for bulk copy, streaming very large results or legacy code.

A common design uses EF Core for writes, where business rules and transactions matter, and Dapper for a few demanding reads.

## Example

```csharp
// Dapper over the same connection and transaction as EF Core
var connection = db.Database.GetDbConnection();
var report = await connection.QueryAsync<MonthlySales>(
    """
    SELECT YEAR(CreatedAt) AS [Year], MONTH(CreatedAt) AS [Month], SUM(Total) AS Total
    FROM dbo.Orders
    WHERE CustomerId = @customerId
    GROUP BY YEAR(CreatedAt), MONTH(CreatedAt)
    """,
    new { customerId },
    db.Database.CurrentTransaction?.GetDbTransaction());
```

## Likely follow-up

**Is EF Core slow?** Rarely the library itself. The usual causes are loading too many columns, N+1 queries and missing indexes, and those would be just as slow with Dapper. Measure before changing tools.
