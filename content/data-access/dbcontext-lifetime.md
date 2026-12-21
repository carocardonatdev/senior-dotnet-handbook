---
title: Why is DbContext scoped, and what happens if you use it from two threads?
level: mid
summary: It represents one unit of work, so one per request fits. It is not thread-safe: running two queries at once on the same instance throws, and in worse cases corrupts its state.
tags: [ef-core, concurrency, lifetimes]
related: [aspnet-core/service-lifetimes, data-access/change-tracking]
---

A context holds a connection and a set of tracked entities. A long-lived one accumulates entities, becomes slower and returns old values. A shared one mixes the changes of several users in a single `SaveChanges`.

The usual way to hit the threading problem is `Task.WhenAll` with two queries on the injected context. To run them in parallel, each needs its own context, which also means its own connection.

## Example

```csharp
// Throws: a second operation was started on this context instance
await Task.WhenAll(db.Orders.CountAsync(), db.Customers.CountAsync());

// Works: one context per operation
async Task<int> CountOrdersAsync()
{
    await using var context = await factory.CreateDbContextAsync();
    return await context.Orders.CountAsync();
}
```

## Likely follow-up

**Is it worth running those queries in parallel?** Often not. Each request then uses several connections, and under load the pool runs out sooner. Measure first, and consider a single query that returns both numbers.
