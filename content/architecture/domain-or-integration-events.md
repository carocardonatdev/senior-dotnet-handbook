---
title: What is the difference between a domain event and an integration event?
level: senior
summary: A domain event stays inside the service and can be handled in the same transaction. An integration event is a public contract for other services, travels through a broker and must only be sent when the change is certain.
tags: [ddd, domain-events, integration-events, messaging]
related: [architecture/outbox-pattern, architecture/aggregate-design, architecture/event-versioning]
---

| | Domain event | Integration event |
| --- | --- | --- |
| Audience | The same service | Other services |
| Transport | In memory | Kafka, Service Bus, RabbitMQ |
| Content | Domain types | Simple data, with a version |
| Changing it | A refactoring | Breaks other teams |
| Failure | Cancels the operation, if you want | Retries and duplicates |

A frequent mistake is publishing the domain event directly to the broker. Your internal model becomes a public contract, and you can no longer rename a property without asking.

**Before or after saving?**

- **Before `SaveChanges`:** the effects go in the same transaction. Simple, and all or nothing. If a handler fails, everything fails.
- **After:** each handler has its own transaction. If the process stops in between, the effect is lost unless you stored it.

## Example

```csharp
// The aggregate records what happened
public void Confirm()
{
    Status = OrderStatus.Confirmed;
    _events.Add(new OrderConfirmed(Id, CustomerId));
}

// The handler translates it into the public contract, and stores it in the outbox
public sealed class PublishOrderConfirmed(OrdersContext db) : IDomainEventHandler<OrderConfirmed>
{
    public Task HandleAsync(OrderConfirmed e, CancellationToken cancellationToken)
    {
        db.Outbox.Add(OutboxMessage.From(new OrderConfirmedV1(e.OrderId, e.CustomerId)));
        return Task.CompletedTask; // it is saved together with the order
    }
}
```

## Likely follow-up

**Do you need MediatR?** No. A collection in the entity and a loop before `SaveChanges`, or an EF Core interceptor, are enough.

**How much data does an integration event carry?** With only the identifier, each consumer has to call you back. With everything, you expose too much. Include what most consumers need and is stable.

## Official documentation

- [Domain events: design and implementation](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/domain-events-design-implementation)
- [EF Core: interceptors](https://learn.microsoft.com/ef/core/logging-events-diagnostics/interceptors)
