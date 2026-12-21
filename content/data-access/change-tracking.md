---
title: What is change tracking in EF Core, and when would you turn it off?
level: junior
summary: EF Core remembers the original values of the entities it loads so that SaveChanges can update only what changed. For queries that only read, AsNoTracking avoids that work and memory.
tags: [ef-core, performance, tracking]
related: [data-access/dbcontext-lifetime, data-access/bulk-updates]
---

For each tracked entity, the context keeps a snapshot. On `SaveChanges` it compares and generates the necessary `UPDATE` statements. It also guarantees that the same row is represented by a single object within the context.

None of that is useful when you are only going to return the data. Projecting to a DTO with `Select` is even better, because it reads fewer columns and DTOs are not tracked.

## Example

```csharp
// Read only
var products = await db.Products.AsNoTracking()
    .Where(p => p.IsActive)
    .ToListAsync(cancellationToken);

// Update: tracking does the work
var product = await db.Products.FirstAsync(p => p.Id == id, cancellationToken);
product.Price = newPrice;
await db.SaveChangesAsync(cancellationToken); // updates only Price
```

## Likely follow-up

**You changed an entity and `SaveChanges` did nothing. Why?** The most likely reason is that it was loaded with `AsNoTracking` or by another context, so this one does not know about it.
