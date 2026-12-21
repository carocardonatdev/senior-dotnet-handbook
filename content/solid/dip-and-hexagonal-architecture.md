---
title: How does DIP relate to Clean/Hexagonal Architecture?
level: senior
summary: Hexagonal Architecture is DIP applied as the organizing principle of an entire codebase: the domain core defines ports, and every technology detail is an adapter depending inward on them.
tags: [solid, dip, hexagonal-architecture, clean-architecture]
related: [solid/dependency-inversion-principle, solid/dip-in-layered-architecture]
---

Hexagonal Architecture (Ports and Adapters) and Clean Architecture are both, at their core, DIP applied consistently as the organizing principle for an entire codebase rather than for one dependency at a time.

- The **domain/application core** defines **ports** — interfaces expressed entirely in domain terms (`IOrderRepository`, `IPaymentGateway`), with zero knowledge of databases, message queues, HTTP frameworks, or any other technology.
- **Adapters** — the concrete implementations of those ports (a SQL repository, a Stripe gateway, a REST controller) — live in outer layers and depend *inward* on the core’s interfaces. The core has zero compile-time dependency on any adapter.
- The dependency rule (“dependencies point inward, toward the domain”) is exactly DIP’s “high-level modules shouldn’t depend on low-level modules; both depend on abstractions” — generalized so that *every* technology detail (not just one repository) is a low-level, swappable adapter.

The practical benefit mirrors DIP’s benefit at the class level, scaled up: the domain core can be unit tested with zero infrastructure, and swapping a technology (REST to gRPC, SQL Server to Postgres) means writing a new adapter without touching business logic.

## Where and how is this used in practice?

```plaintext
                     ┌────────────────────────────┐
   HTTP Adapter ───► │        Domain Core          │ ◄─── SQL Adapter
   (Controller)      │  (Order, IOrderRepository,   │      (SqlOrderRepository)
                      │   OrderService — ports live  │
   CLI Adapter ─────► │   here, owned by the core)   │ ◄─── Message Queue Adapter
                      └────────────────────────────┘      (RabbitMqEventPublisher)
```

```csharp
// Domain core — no reference to ASP.NET, Entity Framework, or RabbitMQ.
namespace Domain;
public interface IOrderRepository { void Save(Order order); }
public interface IEventPublisher { void Publish(OrderPlaced e); }

public class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IEventPublisher _publisher;
    public OrderService(IOrderRepository repository, IEventPublisher publisher)
    { _repository = repository; _publisher = publisher; }

    public void PlaceOrder(Order order)
    {
        _repository.Save(order);
        _publisher.Publish(new OrderPlaced(order.Id));
    }
}

// Adapters — reference Domain to implement its ports; Domain never references them.
namespace Adapters.Sql;
public class SqlOrderRepository : Domain.IOrderRepository { public void Save(Domain.Order order) { } }

namespace Adapters.Messaging;
public class RabbitMqEventPublisher : Domain.IEventPublisher { public void Publish(Domain.OrderPlaced e) { } }
```

Replacing RabbitMQ with Kafka, or the HTTP API with a gRPC one, means writing new adapters — `OrderService` and the rest of `Domain` never change, because DIP was applied not just to one repository but as the architecture’s fundamental dependency rule.
