---
title: How does Dependency Injection relate to design patterns as a category?
level: mid
summary: DI is a technique/mechanism for supplying an object's dependencies from outside rather than having it construct them itself — it's what makes many GoF patterns easy to wire up and test, but it isn't one of the 23 GoF patterns itself.
tags: [design-patterns, dependency-injection, solid]
related: [design-patterns/factory-method-pattern, solid/dip-vs-dependency-injection]
---

Dependency Injection (DI) is a **technique**, not one of the Gang of Four’s 23 catalogued design patterns — it predates that catalog’s popularization and sits at a different level of abstraction. Where a design pattern is a specific structural solution to a recurring design problem (Factory Method, Decorator, Observer), DI is a general **mechanism**: supply a class’s dependencies from outside — via constructor parameters, properties, or a method — rather than having the class construct or look up those dependencies itself.

The relationship to patterns as a category is closer to “enabling infrastructure” than “sibling pattern”:

- **DI is what makes Strategy, Decorator, Observer, and similar patterns practical to wire up.** Those patterns all depend on a class holding a reference to an *interface* rather than a concrete type — DI (usually via a container) is the mechanism that actually decides which concrete implementation gets plugged into that interface reference at runtime, and manages its lifetime.
- **A DI container itself often implements Factory Method/Abstract Factory internally** — when a container resolves `IOrderRepository`, it’s running creation logic that decides which concrete type to instantiate, exactly the problem those creational patterns solve — the container is just a generalized, configuration-driven version of writing that factory logic by hand.
- **DI is the practical expression of the Dependency Inversion Principle** — DIP says “depend on abstractions”; DI is one concrete way code achieves that in practice, alongside patterns like Factory Method and Adapter, which also help satisfy DIP.

## Where and how is this used in practice?

```csharp
// Without DI: OrderService constructs its own dependency — hard-coded, hard to test.
public class OrderService
{
    private readonly SqlOrderRepository _repository = new(); // Concrete type, self-constructed.
}

// With DI: the dependency is supplied from outside via the constructor.
public class OrderService
{
    private readonly IOrderRepository _repository;
    public OrderService(IOrderRepository repository) => _repository = repository;
}

// A DI container wires the concrete implementation to the interface — this line is
// where "which Strategy/Factory-produced-type gets used" actually gets decided.
services.AddScoped<IOrderRepository, SqlOrderRepository>();
```

`OrderService` here doesn’t know or care whether `IOrderRepository` is backed by SQL Server, an in-memory fake for tests, or a Strategy-selected implementation chosen by feature flag — that’s exactly the decoupling DI provides, and exactly what lets the Strategy, Observer, and Decorator patterns compose cleanly in a real, container-managed application instead of needing every collaborator wired up by hand.
