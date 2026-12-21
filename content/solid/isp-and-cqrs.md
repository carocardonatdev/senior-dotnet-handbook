---
title: What's the relationship between ISP and CQRS?
level: mid
summary: CQRS (Command Query Responsibility Segregation) is ISP applied at the architectural level: splitting a read/write contract into two so each caller depends only on the half it uses.
tags: [solid, isp, cqrs]
related: [solid/interface-segregation-principle, solid/isp-and-generic-repository]
---

CQRS (Command Query Responsibility Segregation) separates operations that **read** data (queries) from operations that **change** data (commands) into distinct models or interfaces, instead of one combined “service” or “repository” handling both. This is ISP applied one level up, from methods on an interface to entire read/write responsibilities in an architecture.

The same motivation applies at both scales: a component that only ever reads data shouldn’t be coupled to (or forced to implement/mock) the write side, and vice versa. Bundling both into one fat contract means every consumer — even a pure read-only reporting screen — ends up depending on write capabilities it will never call.

## Where and how is this used in practice?

```csharp
// Without CQRS/ISP: one interface bundling reads and writes.
public interface IOrderService
{
    Order GetById(int id);
    IEnumerable<Order> GetByCustomer(int customerId);
    void PlaceOrder(Order order);
    void CancelOrder(int id);
}

// With CQRS/ISP: reads and writes segregated into their own contracts.
public interface IOrderQueries
{
    Order GetById(int id);
    IEnumerable<Order> GetByCustomer(int customerId);
}

public interface IOrderCommands
{
    void PlaceOrder(Order order);
    void CancelOrder(int id);
}
```

A reporting dashboard only depends on `IOrderQueries` — it’s never coupled to (or able to accidentally call) order cancellation logic, and a mock for testing it only needs to implement two methods instead of four. At larger scale, this same split is what lets teams optimize reads and writes independently (e.g. a denormalized read database alongside a normalized write database) — CQRS is ISP’s “don’t force a consumer to depend on methods it doesn’t use” applied to whole subsystems.
