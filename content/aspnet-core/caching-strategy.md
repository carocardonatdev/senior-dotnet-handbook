---
title: How would you add caching to a busy endpoint without serving wrong data?
level: senior
summary: Decide first how stale the data may be. Then cache with a short expiry, invalidate on write, and protect against a stampede when a popular entry expires.
tags: [caching, redis, performance]
related: [csharp/getoradd-race, architecture/cap-theorem]
---

Caching trades freshness for speed, so the first question is for the business. A catalogue may be a minute old. An account balance used to approve a payment may not.

- **In memory** is the fastest, but each instance has its own copy and they can differ.
- **Distributed**, like Redis, is shared by all instances and costs a network call.
- **`HybridCache`** combines both. It also makes simultaneous requests for the same key wait for a single load within each instance.

A **stampede** occurs when an entry requested by hundreds of users expires and they all query the database together.

## Example

```csharp
public ValueTask<ProductDto> GetAsync(int id, CancellationToken cancellationToken) =>
    cache.GetOrCreateAsync(
        $"product:{id}",
        async token => await LoadAsync(id, token),
        new HybridCacheEntryOptions
        {
            Expiration = TimeSpan.FromMinutes(5),
            LocalCacheExpiration = TimeSpan.FromSeconds(30)
        },
        tags: ["products"],
        cancellationToken: cancellationToken);
```

## Likely follow-up

**After an update, one server still shows the old value. Why?** Its local copy has not expired. Removing the entry clears the distributed cache and the server that ran the update, not the memory of the others. A short local expiry limits how long that can last.

**What is a dangerous cache key?** One that omits something the result depends on, such as the tenant, the user or the language. That is how one customer ends up seeing another's data.
