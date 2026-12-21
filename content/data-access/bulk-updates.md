---
title: How would you update a million rows from a .NET application?
level: mid
summary: Do it in the database with a set-based statement, in batches. Loading entities to change them one by one wastes memory and network, and one huge transaction blocks everyone else.
tags: [ef-core, performance, bulk]
related: [data-access/change-tracking, data-access/deadlocks]
---

`ExecuteUpdateAsync` translates to a single `UPDATE` without loading anything. It runs immediately, ignores the change tracker and does not go through `SaveChanges`, so interceptors that fill audit fields will not run.

A single statement over a million rows has its own problems. It holds many locks, and SQL Server may escalate them to the whole table. It also produces a large transaction that takes just as long to roll back. Batches of a few thousand let other work continue.

## Example

```csharp
int affected;
do
{
    affected = await db.Orders
        .Where(o => o.Status == OrderStatus.Pending && o.CreatedAt < cutoff)
        .OrderBy(o => o.Id)
        .Take(5_000)
        .ExecuteUpdateAsync(
            update => update.SetProperty(o => o.Status, OrderStatus.Expired),
            cancellationToken);
}
while (affected > 0);
```

Updated rows no longer match the filter, so the loop advances and can be resumed if it is interrupted.

## Likely follow-up

**And to insert a million rows?** `SqlBulkCopy`, which streams the rows with a protocol made for it. `AddRange` with `SaveChanges` groups statements into batches, which is fine for thousands but slow for millions.
