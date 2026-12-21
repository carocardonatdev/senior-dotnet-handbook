---
title: What is the Repository pattern, and is it a 'real' GoF pattern?
level: mid
summary: Repository provides a collection-like interface for accessing domain objects, hiding persistence details behind it — it comes from Martin Fowler's enterprise patterns and DDD, not the original 1994 Gang of Four catalog.
tags: [design-patterns, repository, ddd, ef-core]
related: [design-patterns/unit-of-work-pattern, design-patterns/dependency-injection-and-patterns]
---

Repository is a pattern that mediates between the domain layer and data-access logic, exposing an interface that looks like an **in-memory collection** of domain objects (`Add`, `Remove`, `GetById`, `Find(predicate)`) while hiding the actual persistence mechanism — SQL, an ORM, a document store — behind it. Calling code works against the collection-like abstraction and never mentions `SqlConnection`, a specific ORM’s session object, or a table name.

**No, it isn’t in the original Gang of Four catalog.** The GoF’s 23 patterns (1994) are almost entirely about in-memory object collaboration and creation — none of them addresses persistence at all. Repository comes from a later source: Martin Fowler’s *Patterns of Enterprise Application Architecture* (2002) catalogued it as a data-access pattern, and Eric Evans’ *Domain-Driven Design* (2003) gave it its now-common framing as “a collection-like interface for accessing aggregate roots.” Both are legitimate, widely-cited pattern catalogs — Repository just isn’t part of the *specific* 23-pattern GoF book people usually mean by “the design patterns book.”

The distinction matters practically: someone citing “Repository is a GoF pattern” in an interview or a design doc is making a small factual error worth correcting gently — but the pattern itself is entirely legitimate and extremely common in real .NET codebases, especially ones using DDD.

## Where and how is this used in practice?

```csharp
// Domain-facing interface — looks like a collection, hides persistence entirely.
public interface IOrderRepository
{
    Order? GetById(int id);
    void Add(Order order);
    IEnumerable<Order> FindByCustomer(string customerId);
}

// Concrete implementation — the only place that knows EF Core / SQL exists.
public class EfOrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;
    public EfOrderRepository(AppDbContext context) => _context = context;

    public Order? GetById(int id) => _context.Orders.Find(id);
    public void Add(Order order) => _context.Orders.Add(order);
    public IEnumerable<Order> FindByCustomer(string customerId) =>
        _context.Orders.Where(o => o.CustomerId == customerId).ToList();
}
```

Domain and application-layer code depends only on `IOrderRepository` — swapping EF Core for Dapper, or for an in-memory fake in tests, means writing a new implementation class, not touching any code that queries orders. In practice, EF Core’s `DbSet<T>` already provides much of this collection-like abstraction directly, which is why some teams skip a hand-rolled Repository layer entirely and query `DbSet<T>` (often via a thin abstraction) instead of duplicating what EF already offers.
