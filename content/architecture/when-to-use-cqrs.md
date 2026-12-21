---
title: When should you use CQRS in an API?
level: senior
summary: Separating commands and queries, and the real trade-offs involved.
tags: [cqrs, architecture]
related: []
---

CQRS (Command Query Responsibility Segregation) separates operations that **change** state (commands) from those that **read** state (queries), using distinct models for each instead of a single shared CRUD-style model.

The main trade-off: you gain flexibility to optimize reads and writes independently (for example, a denormalized read model for fast queries, and a normalized write model that protects business invariants), but you pay for it with more structural complexity — more classes, more layers, and potentially syncing between the two models if you use separate databases.

## Where and how is this used in practice?

CQRS makes sense when write-side business rules are complex and very different from read needs — for example, an e-commerce system where placing an order involves validating inventory, applying discounts, and firing events, while showing the catalog just needs a fast, flat query:

```csharp
// Command: validates business rules
public record CreateOrderCommand(int CustomerId, List<OrderItem> Items);

// Query: optimized purely for reading, no business logic
public record OrderSummaryQuery(int OrderId);
```

It does **not** make sense for a simple CRUD entity with no complex business rules — there, CQRS just adds layers without any real benefit. It’s a decision made module by module, not a global standard applied across the whole application.
