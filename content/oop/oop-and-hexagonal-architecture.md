---
title: How does OOP relate to Hexagonal/Clean Architecture?
level: senior
summary: Hexagonal and Clean Architecture are structural applications of OOP's polymorphism and dependency inversion at the scale of an entire system.
tags: [architecture, hexagonal-architecture, dependency-inversion]
related: [oop/dependency-inversion-principle, oop/oop-in-microservices]
---

Hexagonal Architecture (Ports & Adapters) and Clean Architecture are both, at their core, large-scale applications of a single OOP idea: the Dependency Inversion Principle. The domain and application logic (the “inside”) defines interfaces — **ports** — describing what it needs (`IOrderRepository`, `IPaymentGateway`), and technology-specific implementations — **adapters** (a SQL repository, a Stripe client) — depend on those ports from the “outside,” never the reverse.

```csharp
// domain layer (the "inside") — owns the port, has zero framework/infrastructure references
namespace Domain
{
    public interface IOrderRepository { Task SaveAsync(Order order); }
}

// infrastructure layer (the "outside") — depends inward on the domain's port
namespace Infrastructure
{
    public class SqlOrderRepository : Domain.IOrderRepository { /* EF Core, ADO.NET, etc. */ }
}
```

Polymorphism is what makes the whole architecture work at runtime: the application core calls `IOrderRepository.SaveAsync` without knowing (or needing to know) which adapter is actually plugged in — exactly the same mechanism as calling `shape.Area()` without knowing if it’s a `Circle` or a `Square`, just applied at the scale of entire subsystems instead of individual classes.

## Where and how is this used in practice?

This structure is what lets teams swap infrastructure — switch databases, replace a payment provider, move from REST to gRPC — by writing a new adapter, without touching the domain or application layer at all:

```csharp
// composition root — the only place that knows about concrete adapters
services.AddScoped<Domain.IOrderRepository, Infrastructure.SqlOrderRepository>();
services.AddScoped<Domain.IPaymentGateway, Infrastructure.StripePaymentGateway>();
```

It’s also what makes the domain layer trivially testable: unit tests for `OrderService` can inject an in-memory fake `IOrderRepository` instead of a real database, because the domain never depends on a concrete implementation — only on the abstraction it defined for its own use.
