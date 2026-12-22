---
title: How do you decide what belongs inside an aggregate?
level: senior
summary: Only what must be consistent immediately, in the same transaction. Start with a small aggregate, enlarge it when a rule demands it, and connect the others by identifier and events.
tags: [ddd, aggregates, invariants, consistency]
related: [oop/coupling-between-aggregates-ddd, architecture/domain-or-integration-events, data-access/optimistic-concurrency]
---

An aggregate protects **invariants**: rules that can never be broken, not even for an instant. Everything outside talks to its **root**, which checks them.

For each relationship, ask: *if this is out of date for two seconds, is there a real problem?*

- "The total must match the lines": yes. The lines go **inside** the order.
- "The customer earns points when they buy": no. The customer goes **outside**.

| Aggregate too large | Aggregate too small |
| --- | --- |
| Conflicts between users who touch different things | Rules spread across services |
| Loads data it does not use | Nobody guarantees the invariant |

## Example

```csharp
public sealed class Order
{
    private readonly List<OrderLine> _lines = [];

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }           // identifier, not Customer
    public OrderStatus Status { get; private set; }
    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();

    public void AddLine(Guid productId, Money price, int quantity)
    {
        if (Status != OrderStatus.Draft) throw new DomainException("The order is already closed");
        if (_lines.Count == 50) throw new DomainException("An order allows 50 lines");

        _lines.Add(new OrderLine(productId, price, quantity));
    }
}
```

EF Core can fill the `_lines` field without a public setter, so persistence does not force you to open the model.

## Likely follow-up

**Two people add a line at the same time and exceed the limit. What do you do?** Put a concurrency token on the root and make sure that adding a line also modifies it. The second save fails, is retried and finds the limit.

**A rule involves two aggregates. What are the options?** Check whether the boundary is wrong. If it is right, accept eventual consistency with an event and a compensation. As an exception, use one transaction in the same database, and know that you are coupling them.

**Do you use aggregates to read?** No. For a list, project directly to a DTO.

## Official documentation

- [Tactical domain-driven design](https://learn.microsoft.com/azure/architecture/microservices/model/tactical-domain-driven-design)
- [Implement a microservice domain model with .NET](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/net-core-microservice-domain-model)
- [EF Core: backing fields](https://learn.microsoft.com/ef/core/modeling/backing-field)
