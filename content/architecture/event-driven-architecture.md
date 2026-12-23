---
title: What is event-driven architecture, and what does eventual consistency mean for the user?
level: mid
summary: Services announce what has happened, and whoever is interested reacts. The sender does not know the receivers. In exchange, for a moment some data has not been updated yet, and the interface must be designed for it.
tags: [event-driven, eventual-consistency, messaging, choreography]
related: [messaging/what-is-a-message-broker, architecture/domain-or-integration-events, architecture/saga-pattern, architecture/sync-or-async-communication]
---

First, two words that are often confused:

| | Command | Event |
| --- | --- | --- |
| Says | "Do this" | "This happened" |
| Name | `SendInvoice` | `OrderConfirmed` |
| Receivers | One | None, one or many |
| Can it be rejected? | Yes | No, it is in the past |

**What you gain:** you add a loyalty programme by listening to `OrderConfirmed`, without touching orders. And a slow service does not slow down the sale.

**Eventual consistency** means that all the services will agree, but not at the same instant. The order is confirmed now, and the points appear two seconds later. It is not an error. It is part of the design, and the business must know it.

**Choreography or orchestration:** in the first, each service reacts to events and nobody directs. In the second, one component gives the orders. Choreography is lighter with two or three steps. With more, nobody can see the complete process, and an orchestrator is clearer.

## Example

What does the user see after buying?

- **Bad:** they go to "My orders" and the new one is not there. They buy again.
- **Good:** the screen shows the order that was just sent, with the status "Processing", and changes when the notification arrives.

```csharp
app.MapPost("/orders", async (CreateOrder request, OrderService orders, CancellationToken ct) =>
{
    var id = await orders.PlaceAsync(request, ct); // saves the order and the event in the outbox
    return Results.Accepted($"/orders/{id}", new { id, status = "Processing" });
});
```

## Likely follow-up

**Where should you not accept eventual consistency?** Where a brief difference causes real harm: the balance of an account, or the last seat on a flight. Keep that decision inside one service and one transaction.

**How do you follow a process that crosses five services?** With a correlation identifier in each message and distributed traces. Without them, "what happened to order 81?" has no answer.

**Events or a REST API between two services?** Both exist together. If you need an answer to continue, a call. If you are only informing, an event.

## Official documentation

- [Event-driven architecture style](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/event-driven)
- [Choreography pattern](https://learn.microsoft.com/azure/architecture/patterns/choreography)
