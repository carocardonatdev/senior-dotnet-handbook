---
title: You see "timeout expired prior to obtaining a connection from the pool". What do you check?
level: senior
summary: Every connection in the pool is in use. Look for connections that are never returned, held during slow work or multiplied by parallel queries before raising the limit.
tags: [connections, performance, diagnostics]
related: [csharp/async-deadlock, data-access/dbcontext-lifetime]
---

By default the pool allows 100 connections per connection string and process. Opening one normally takes it from the pool, and disposing it returns it. The message means that nobody returned one in time.

Usual causes:

- **Leaks:** a connection or reader without `using`, often on the error path.
- **Slow work in the middle:** a transaction that stays open during an HTTP call.
- **Slow queries:** the traffic did not grow, but each connection is busy for longer.
- **Blocked threads:** `.Result` in a hot path, so the code that would release the connection cannot run.
- **Different connection strings**, one per user for example, which create a pool each.

Raising `Max Pool Size` without understanding the cause moves the problem to the database. It has its own limits, and ten instances with 500 connections each add up to 5,000.

## Example

```csharp
// The connection stays taken while the payment provider answers
await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
await payments.ChargeAsync(order, cancellationToken);
await db.SaveChangesAsync(cancellationToken);
await transaction.CommitAsync(cancellationToken);
```

## Likely follow-up

**How would you fix that example?** Save the order as pending and commit, call the provider outside the transaction with an idempotency key, and then record the result in a second, short transaction.
