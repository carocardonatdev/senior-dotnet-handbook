---
title: What is the Dependency Inversion Principle (DIP)?
level: junior
summary: High-level modules shouldn't depend on low-level modules — both should depend on abstractions, so business logic isn't wired to implementation details.
tags: [solid, dip]
related: [solid/dip-vs-dependency-injection, solid/open-closed-principle]
---

The Dependency Inversion Principle has two parts:

1. High-level modules (business logic) should not depend on low-level modules (implementation details like databases, file systems, or third-party APIs). Both should depend on **abstractions** (interfaces).
2. Abstractions should not depend on details — details should depend on abstractions.

It’s called “inversion” because it flips the naive, natural dependency direction: normally you’d have business logic directly `new`-ing up a `SqlServerRepository` and calling it. DIP says business logic should instead depend on an `IRepository` interface, and the concrete `SqlServerRepository` should implement that interface — the dependency arrow points from the detail toward the abstraction the high-level code defines, not the other way around.

## Where and how is this used in practice?

```csharp
// Violates DIP: OrderProcessor (high-level) is hard-wired to SqlOrderRepository (low-level).
public class OrderProcessor
{
    private readonly SqlOrderRepository _repository = new();
    public void Process(Order order) => _repository.Save(order);
}

// Follows DIP: OrderProcessor depends on an abstraction it owns; SqlOrderRepository implements it.
public interface IOrderRepository { void Save(Order order); }

public class SqlOrderRepository : IOrderRepository
{
    public void Save(Order order) { /* Entity Framework / Dapper / ADO.NET */ }
}

public class OrderProcessor
{
    private readonly IOrderRepository _repository;
    public OrderProcessor(IOrderRepository repository) => _repository = repository;
    public void Process(Order order) => _repository.Save(order);
}
```

Now `OrderProcessor` can be unit tested with an in-memory fake `IOrderRepository`, and switching from SQL Server to Cosmos DB means writing a new implementation of `IOrderRepository` without touching `OrderProcessor` at all — the business rule and the storage detail are decoupled.
