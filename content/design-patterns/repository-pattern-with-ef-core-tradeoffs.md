---
title: How would you explain the trade-offs of the Repository pattern with an ORM like Entity Framework already providing abstraction?
level: senior
summary: EF Core's DbSet<T> already offers collection-like querying, so a hand-rolled Repository can be redundant ceremony — but it still earns its keep for swapping persistence, centralizing complex queries, or fully isolating domain code from EF.
tags: [design-patterns, repository, ef-core, architecture]
related: [design-patterns/repository-pattern, design-patterns/when-a-pattern-is-the-wrong-solution]
---

This is a genuinely debated trade-off in the .NET community, not a settled question — a senior answer steelmans both sides rather than declaring a universal winner.

**The case against a hand-rolled Repository on top of EF Core:**

- **`DbSet<T>` already is a repository.** It exposes `Add`, `Remove`, `Find`, and full LINQ querying — a collection-like interface over persisted data, which is precisely what Repository promises. Wrapping it in `IOrderRepository.GetById(id)` that just calls `_context.Orders.Find(id)` adds a file and an interface without adding capability. See `Repository pattern, and is it a "real" GoF pattern?` for the pattern’s origin.
- **It can hide EF Core’s genuinely useful features behind a leaky, narrower abstraction.** Change tracking, `Include()` for eager loading, compiled queries, and `IQueryable`’s composability (building a query incrementally across layers) are all easy to use directly against `DbSet<T>` and awkward to replicate faithfully behind a generic `IRepository<T>.Find(predicate)` — the abstraction often ends up either leaking EF-specific types back out (defeating its purpose) or providing an incomplete subset of what EF already does well.
- **`DbContext` already gives you swappability at the test boundary** via EF Core’s in-memory or SQLite providers — a common justification for Repository (“so we can swap out the database in tests”) is often achievable without introducing the extra layer at all.

**The case for a Repository layer anyway:**

- **True persistence-technology swaps** (not just “a different database,” but “away from EF Core entirely” — a different ORM, a document store, an external API) are only cheap if domain code never referenced `DbContext`/`IQueryable` directly — a real, if infrequent, need.
- **Centralizing complex, reused query logic in one named, testable place** rather than duplicating a multi-`Include()`, multi-`Where()` LINQ expression across several call sites.
- **Keeping the domain/application layer’s dependencies pointing only at the domain**, per Hexagonal/Clean Architecture — even if EF Core is never actually swapped out, some teams still value the domain layer having zero compile-time reference to `Microsoft.EntityFrameworkCore`.

## Where and how is this used in practice?

```csharp
// Thin repository that adds nothing DbSet<T> didn't already provide — arguably not worth it.
public interface IOrderRepository { Order? GetById(int id); void Add(Order order); }

// A repository that earns its keep: centralizes a genuinely complex, reused query,
// and keeps the multi-Include() EF-specific shape out of every calling layer.
public interface IOrderRepository
{
    IEnumerable<Order> GetOverdueOrdersWithCustomerAndLines(); // One name for a real query.
}
public class EfOrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;
    public EfOrderRepository(AppDbContext context) => _context = context;
    public IEnumerable<Order> GetOverdueOrdersWithCustomerAndLines() =>
        _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Lines)
            .Where(o => o.DueDate < DateTime.UtcNow && o.Status != OrderStatus.Paid)
            .ToList();
}
```

The practical rule of thumb: reach for a Repository when it wraps meaningful, reused query logic or genuinely isolates the domain layer’s dependencies — skip it when it would just be a one-to-one, no-value passthrough to `DbSet<T>` methods that already exist.
