---
title: What is the difference between Hexagonal, Onion and Clean Architecture?
level: mid
summary: They share one rule, that dependencies point towards the domain. Hexagonal speaks of ports and adapters, Onion of concentric layers and Clean adds use cases as an explicit layer. In a .NET solution the result is almost the same.
tags: [hexagonal-architecture, onion-architecture, clean-architecture, ports-and-adapters]
related: [architecture/clean-architecture, oop/oop-and-hexagonal-architecture, architecture/vertical-slices]
---

| | Hexagonal | Onion | Clean |
| --- | --- | --- | --- |
| Author | Alistair Cockburn | Jeffrey Palermo | Robert C. Martin |
| Central image | Inside and outside | Rings around the domain | Rings, with use cases |
| Emphasis | Any input or output can be replaced | The domain model is the centre | What the system does |
| Internal layers | It does not define them | Domain, domain services, application | Entities, use cases, adapters |

**Hexagonal adds a useful distinction:**

- **Driving side:** those who call your application, such as an API, a message consumer or a test. They use an *input port*.
- **Driven side:** what your application calls, such as a database or a payment provider. It implements an *output port*.

The traditional layered design is different: the business layer references the data layer, so the rules depend on the database.

## Example

```csharp
// Input port: what the application offers
public interface IConfirmOrder { Task<Result> ExecuteAsync(Guid orderId, CancellationToken ct); }

// Output port: what the application needs, in its own words
public interface IOrderStore { Task<Order?> FindAsync(Guid id, CancellationToken ct); }

// Two driving adapters for the same use case
app.MapPost("/orders/{id}/confirm", (Guid id, IConfirmOrder useCase, CancellationToken ct) =>
    useCase.ExecuteAsync(id, ct));

public sealed class PaymentReceivedConsumer(IConfirmOrder useCase) { /* reads from the queue */ }
```

## Likely follow-up

**How do you prevent someone from breaking the rule?** With project references: the domain project references nothing. For finer rules, add architecture tests with NetArchTest or ArchUnitNET to the pipeline.

**Which one do you prefer?** Avoid choosing by name. Say what you would protect, how many use cases there are and whether the rules are complex. For a simple CRUD, none of them.

## Official documentation

- [Common web application architectures](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)
- [Hexagonal architecture, by Alistair Cockburn](https://alistair.cockburn.us/hexagonal-architecture/)
- [The Clean Architecture, by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
