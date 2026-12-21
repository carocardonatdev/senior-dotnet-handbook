---
title: Production logs show deadlocks. How do you diagnose and fix them?
level: senior
summary: Get the deadlock graph to see which statements and locks are involved. Then make transactions shorter, access tables in the same order and add the index that avoids locking too many rows. Retry, because some will always happen.
tags: [sql-server, deadlocks, concurrency]
related: [data-access/isolation-levels, data-access/bulk-updates]
---

A deadlock is a cycle: A holds what B needs, and B holds what A needs. SQL Server detects it, chooses a victim and ends it with error 1205.

The graph is recorded by the built-in `system_health` session. It shows both statements, so you do not have to guess.

Fixes, roughly in order of value:

1. **Add the missing index.** An `UPDATE` that scans the table locks rows it does not need.
2. **Shorten the transaction.** No HTTP calls or user interaction while it is open.
3. **Use a consistent order**, for example always `Orders` before `Inventory`.
4. **Use row versioning** if the conflict is between readers and writers.

The victim was rolled back completely, so it is safe to repeat the **whole** transaction.

## Example

```csharp
var strategy = db.Database.CreateExecutionStrategy();
await strategy.ExecuteAsync(async () =>
{
    db.ChangeTracker.Clear(); // start each attempt clean
    await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
    await ReserveStockAsync(orderId, cancellationToken);
    await transaction.CommitAsync(cancellationToken);
});
```

This needs `EnableRetryOnFailure()` in the SQL Server configuration.

## Likely follow-up

**What is the difference between blocking and a deadlock?** Blocking ends by itself when the other transaction finishes. A deadlock never would, which is why the engine has to cancel one of them.
