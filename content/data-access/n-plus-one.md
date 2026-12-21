---
title: What is the N+1 query problem and how do you fix it in EF Core?
level: mid
summary: One query loads a list and then each item triggers another query. Load the related data up front, ideally by projecting only the columns you need.
tags: [ef-core, performance, sql]
related: [data-access/slow-query]
---

With lazy loading, reading a navigation property inside a loop sends one query per item. It goes unnoticed with ten rows on a laptop and becomes a serious problem with a thousand rows and network latency.

There are three common fixes:

- **Projection** with `Select` is usually the best for read screens, since it brings back only the needed columns.
- **`Include`** fits when you need the full entities, for example to modify them.
- **`AsSplitQuery`** helps when including several collections, because a single join would multiply the rows.

## Example

```csharp
// One query, and only the columns the page shows
var orders = await db.Orders
    .Where(o => o.CustomerId == customerId)
    .Select(o => new OrderSummary(
        o.Id,
        o.CreatedAt,
        o.Lines.Sum(l => l.Quantity * l.UnitPrice)))
    .ToListAsync(cancellationToken);
```

## Likely follow-up

**How do you detect it?** Look at the SQL that EF Core logs, or at the number of database calls per request in your tracing tool. Many identical statements that differ only in one parameter are the sign.

**What is the cost of split queries?** More round trips, and the queries may see different data if another transaction commits between them.
