---
title: How does the Observer pattern relate to event-driven architecture and message brokers?
level: senior
summary: Event-driven architecture is Observer's subject/observer relationship scaled from in-process objects to distributed services, with a message broker replacing the in-memory subscriber list — and inheriting new failure modes as a result.
tags: [design-patterns, observer, event-driven-architecture, messaging]
related: [design-patterns/observer-pattern, design-patterns/architectural-patterns-vs-design-patterns-vs-idioms]
---

Event-driven architecture is Observer’s core relationship — a subject that notifies interested parties without knowing who they are — scaled up from **in-process objects** to **independent services communicating across process/network boundaries**. The conceptual mapping is direct:

- Observer’s **subject** → the **publisher/producer** service that raises a domain event (`OrderPlaced`).
- Observer’s **observers** → **consumer** services subscribed to that event type.
- Observer’s **in-memory subscriber list** → a **message broker** (a queue or topic — Kafka, RabbitMQ, Azure Service Bus) that decouples publishers from consumers, tracks subscriptions, and delivers messages.

But scaling the pattern across a network boundary introduces failure modes that simply don’t exist for an in-memory `List<IObserver>`, and a senior-level understanding of the relationship is mostly about naming those new failure modes and how they’re addressed:

- **Delivery isn’t instantaneous or guaranteed by default.** An in-memory `foreach` over observers either completes or throws synchronously; a message on a broker can be delayed, redelivered, or (without care) lost — requiring explicit at-least-once/exactly-once delivery guarantees the in-memory version never had to think about.
- **Ordering isn’t guaranteed across partitions/consumers** the way a synchronous `foreach` loop guarantees observers run in list order.
- **One failing observer no longer blocks the others implicitly** — in-memory, an exception in one observer’s handler (unless caught) can prevent subsequent observers from running; with a broker, each consumer processes independently, and a failing consumer typically retries or dead-letters without affecting other consumers.
- **The “subject” no longer knows if anyone received the notification** — true fire-and-forget, versus the in-memory version where the subject’s call stack is still directly involved until every observer’s handler returns.

## Where and how is this used in practice?

```csharp
// In-process Observer — synchronous, subject blocks until every observer runs.
public class Order
{
    public event Action<Order>? Placed;
    public void Place() { /* ... */ Placed?.Invoke(this); }
}

// Distributed equivalent — same INTENT, different mechanics.
public class OrderService
{
    private readonly IEventBus _bus; // Wraps a message broker client.
    public void PlaceOrder(Order order)
    {
        // ... persist the order ...
        _bus.Publish(new OrderPlacedEvent(order.Id)); // Fire-and-forget; no idea who's listening.
    }
}

// A separate service, deployed independently, subscribed to the SAME event type.
public class InventoryService : IEventHandler<OrderPlacedEvent>
{
    public void Handle(OrderPlacedEvent e) { /* decrement stock, with its own retry/dead-letter policy */ }
}
```

Recognizing this as “Observer, scaled” is useful in system design discussions specifically because it tells you which new failure modes to design for explicitly — idempotent handlers (to tolerate redelivery), dead-letter queues (for handlers that keep failing), and eventual rather than immediate consistency — none of which the original in-memory pattern ever had to solve.
