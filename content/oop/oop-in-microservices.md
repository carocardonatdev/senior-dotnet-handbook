---
title: How would you apply OOP in a microservice while keeping the domain isolated from infrastructure?
level: senior
summary: Model the domain in plain OOP with no framework references, and confine infrastructure concerns to adapters at the service's edges.
tags: [architecture, microservices, dependency-inversion]
related: [oop/oop-and-hexagonal-architecture, oop/dependency-inversion-principle]
---

Inside a single microservice, the same dependency-inversion discipline used in any well-structured monolith applies: the domain model — entities, value objects, domain services — is written in plain OOP with **zero references** to ASP.NET Core, Entity Framework, message brokers, or any other infrastructure concern. Those concerns live in an outer layer that depends inward on the domain, never the reverse.

```csharp
// Domain project: no framework references at all
namespace OrderService.Domain
{
    public class Order
    {
        public void Submit() { /* pure business logic */ }
    }

    public interface IOrderRepository { Task SaveAsync(Order order); }
    public interface IEventPublisher { Task PublishAsync(object domainEvent); }
}
```

```csharp
// Infrastructure project: depends on Domain, brings in EF Core, a message broker, etc.
namespace OrderService.Infrastructure
{
    public class EfOrderRepository : Domain.IOrderRepository { /* EF Core specifics here */ }
    public class RabbitMqEventPublisher : Domain.IEventPublisher { /* broker specifics here */ }
}
```

## Where and how is this used in practice?

This isolation pays off specifically in the microservices context because it’s what keeps the service’s public contract (its API, its published events) stable even as its internal infrastructure changes — swapping databases or message brokers becomes a change confined to the `Infrastructure` project, invisible to the domain and to any other service:

```csharp
// composition root — the only place infrastructure is wired to the domain
services.AddScoped<Domain.IOrderRepository, Infrastructure.EfOrderRepository>();
services.AddScoped<Domain.IEventPublisher, Infrastructure.RabbitMqEventPublisher>();
```

It also keeps the domain testable without spinning up a database or a broker: unit tests for `Order.Submit()` run against the plain domain class directly, with fakes standing in for `IOrderRepository`/`IEventPublisher` where needed — the same benefit dependency inversion provides in any OOP codebase, just applied at the boundary of an independently deployable service.
