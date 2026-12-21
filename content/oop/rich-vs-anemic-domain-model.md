---
title: How would you design a rich domain model vs. an anemic one?
level: senior
summary: A rich model puts behavior on the entities themselves; an anemic model reduces entities to data bags manipulated by external services.
tags: [ddd, design-principles, architecture]
related: [oop/single-responsibility-principle, oop/encapsulation-vs-abstraction]
---

An **anemic domain model** consists of classes that are mostly public properties with little or no behavior — all business logic lives in separate “service” classes that operate on that data from the outside. Martin Fowler called this an anti-pattern because it throws away the core benefit of OOP: it separates data from the behavior that should protect it, so nothing stops any service from putting the object into an invalid state.

```csharp
// Anemic: Order is just a data bag
public class Order
{
    public List<OrderLine> Lines { get; set; }
    public OrderStatus Status { get; set; }
}

public class OrderService
{
    public void Submit(Order order)
    {
        order.Status = OrderStatus.Submitted;   // no validation, nothing stops invalid transitions
    }
}
```

A **rich domain model** puts behavior directly on the entities: `Order` itself enforces its own invariants and exposes intention-revealing methods instead of raw setters.

```csharp
// Rich: Order protects its own invariants
public class Order
{
    private readonly List<OrderLine> _lines = new();
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;

    public void Submit()
    {
        if (!_lines.Any()) throw new InvalidOperationException("Cannot submit an empty order.");
        Status = OrderStatus.Submitted;
    }
}
```

## Where and how is this used in practice?

Rich models are the default recommendation in Domain-Driven Design for any system with meaningful business rules, because invariants can only be violated through the object’s own methods — `order.Submit()` either succeeds with a valid order or throws, there’s no path to an invalid `Submitted` order with zero lines.

Anemic models are sometimes a reasonable, deliberate choice for CRUD-heavy systems with little real business logic (a simple settings screen, a basic content management system), where the overhead of rich behavior-bearing entities buys little — the trade-off should be a conscious decision based on how much real domain logic exists, not a default born from convenience.
