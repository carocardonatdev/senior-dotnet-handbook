---
title: What is Dependency Inversion (DIP), and how does it relate to OOP?
level: senior
summary: High-level modules should depend on abstractions, not on low-level implementation details — inverting the naive dependency direction.
tags: [solid, design-principles, architecture]
related: [oop/open-closed-principle, oop/single-responsibility-principle, oop/interface-segregation-principle, oop/liskov-substitution-principle, oop/what-is-an-interface]
---

The Dependency Inversion Principle (the “D” in SOLID) states two things: high-level modules should not depend on low-level modules — both should depend on abstractions; and abstractions should not depend on details — details should depend on abstractions. “Inversion” refers to flipping the naive dependency direction, where business logic would otherwise depend directly on infrastructure concerns like a specific database or email provider.

```csharp
// Without DIP: high-level OrderService depends directly on a low-level detail
public class OrderService
{
    private readonly SqlOrderRepository _repository = new();   // concrete, low-level dependency
}

// With DIP: both depend on an abstraction owned by the high-level module
public interface IOrderRepository { Task SaveAsync(Order order); }

public class OrderService
{
    private readonly IOrderRepository _repository;   // depends on an abstraction
    public OrderService(IOrderRepository repository) => _repository = repository;
}

public class SqlOrderRepository : IOrderRepository { /* implements the abstraction */ }
```

Note who “owns” the interface: `IOrderRepository` is defined for `OrderService`’s needs, and `SqlOrderRepository` depends on it — not the other way around. The dependency arrow between high-level policy and low-level detail has been inverted.

## Where and how is this used in practice?

DIP is the principle behind Dependency Injection containers and the entire premise of Clean/ Hexagonal Architecture: the domain layer defines the interfaces (ports) it needs, and infrastructure implementations (adapters — a specific database, message queue, or third-party API client) are plugged in at the outer edge of the application, at startup:

```csharp
// domain layer defines the port
public interface IEmailSender { Task SendAsync(string to, string subject, string body); }

// infrastructure layer provides the adapter
public class SendGridEmailSender : IEmailSender { /* ... */ }

// composition root wires it up
services.AddScoped<IEmailSender, SendGridEmailSender>();
```

This is what makes it possible to swap SendGrid for another provider, or substitute a fake sender in tests, without ever touching the domain logic that depends only on `IEmailSender` — the practical payoff DIP is chasing.
