---
title: What is the Unit of Work pattern?
level: mid
summary: Unit of Work tracks a set of changes made during a business transaction and commits (or rolls back) all of them together as one atomic operation, coordinating multiple repositories against a single transaction.
tags: [design-patterns, unit-of-work, ef-core]
related: [design-patterns/repository-pattern, design-patterns/specification-pattern]
---

Unit of Work is a pattern (also from Fowler’s *Patterns of Enterprise Application Architecture*, alongside Repository) that tracks every change made during a single business operation — inserts, updates, deletes across potentially several aggregates/repositories — and commits them all together as **one atomic transaction** at the end, or rolls all of them back together if anything fails.

It solves a coordination problem that a single repository can’t solve on its own: a business operation frequently needs to touch several different aggregates in one go — “place an order” might insert an `Order`, decrement `Inventory`, and insert a `PaymentRecord`. If each repository saved its own changes independently, a failure partway through could leave the database in an inconsistent state (order saved, inventory not decremented). Unit of Work wraps all of that in one transaction boundary: nothing is actually written to the database until `Commit()` is called, and if anything throws before that, nothing is written at all.

## Where and how is this used in practice?

```csharp
public interface IUnitOfWork
{
    IOrderRepository Orders { get; }
    IInventoryRepository Inventory { get; }
    void Commit(); // Everything staged so far is persisted together, or not at all.
}

public class EfUnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public IOrderRepository Orders { get; }
    public IInventoryRepository Inventory { get; }

    public EfUnitOfWork(AppDbContext context)
    {
        _context = context;
        Orders = new EfOrderRepository(context);
        Inventory = new EfInventoryRepository(context);
    }

    public void Commit() => _context.SaveChanges(); // One transaction across BOTH repositories.
}

// Usage — a business operation spanning two aggregates, committed atomically.
public void PlaceOrder(IUnitOfWork uow, Order order)
{
    uow.Orders.Add(order);
    uow.Inventory.Decrement(order.Sku, order.Quantity);
    uow.Commit(); // Both writes succeed together, or neither does.
}
```

In an EF Core codebase, `DbContext` already **is** a Unit of Work — `SaveChanges()` persists every tracked change across every `DbSet` in one transaction — which is why many teams pass the `DbContext` around (or a thin wrapper over it) instead of building a separate Unit of Work abstraction: EF already provides the coordination this pattern exists to solve.
