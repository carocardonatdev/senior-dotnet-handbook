---
title: How would you avoid excessive coupling between aggregates in DDD?
level: senior
summary: Reference other aggregates by ID rather than by object reference, and keep transactional consistency boundaries small.
tags: [ddd, architecture, coupling]
related: [oop/coupling-and-cohesion, oop/value-object-vs-entity]
---

In Domain-Driven Design, an aggregate is a cluster of entities and value objects treated as a single consistency boundary, with one designated **aggregate root** that’s the only object the outside world is allowed to reference directly. A common source of excessive coupling is holding direct object references between different aggregates — it makes it easy to accidentally load an entire object graph and mutate multiple aggregates within a single operation, breaking the consistency boundaries the pattern is meant to establish.

```csharp
// Tightly coupled: Order holds a full Customer object reference
public class Order
{
    public Customer Customer { get; set; }   // loads/couples the entire Customer aggregate
}

// Loosely coupled: Order references Customer by identity only
public class Order
{
    public CustomerId CustomerId { get; set; }   // just an ID, no object graph coupling
}
```

Referencing by ID means loading an `Order` never accidentally pulls in (or risks modifying) the `Customer` aggregate — each aggregate can be loaded, validated, and persisted independently, which is exactly the isolation DDD aggregates are meant to provide.

## Where and how is this used in practice?

This matters most for transactional boundaries: each aggregate should be the unit of a single transaction, and operations spanning multiple aggregates should go through domain events rather than direct method calls that couple them together at write time:

```csharp
public class Order
{
    public CustomerId CustomerId { get; }
    private readonly List<object> _domainEvents = new();

    public void Submit()
    {
        Status = OrderStatus.Submitted;
        _domainEvents.Add(new OrderSubmittedEvent(Id, CustomerId));
    }
}

// a separate handler, in its own transaction, reacts to the event
public class UpdateCustomerLoyaltyPointsHandler
{
    public Task Handle(OrderSubmittedEvent e) => /* update the Customer aggregate independently */ Task.CompletedTask;
}
```

`Order.Submit()` never directly touches `Customer` — it raises an event, and a separate handler updates the `Customer` aggregate in its own transaction. This keeps each aggregate’s consistency boundary small and avoids one giant transaction that locks multiple, unrelated aggregates at once.
