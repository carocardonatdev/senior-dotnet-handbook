---
title: How do you change an event that other teams already consume?
level: senior
summary: Treat it as a public contract. Add optional fields and never rename, remove or change the meaning of existing ones. For an incompatible change, publish a new version alongside the old one until everybody has moved.
tags: [events, versioning, contracts]
related: [architecture/outbox-pattern, data-access/zero-downtime-migrations]
---

You cannot deploy all consumers at once, and there may be old messages in queues or in stored history. New consumers must read old events, and old consumers must survive new ones.

- **Compatible:** adding a field that consumers may ignore.
- **Incompatible:** renaming, removing, changing a type or giving a field a different meaning. The last is the most dangerous, because nothing fails visibly.

Consumers should ignore fields they do not know and read only what they need.

## Example

```csharp
public sealed record OrderPlacedV1(Guid OrderId, decimal Total);

// The currency was implicit and now matters: a new contract
public sealed record OrderPlacedV2(Guid OrderId, decimal Amount, string Currency);

// During the transition the producer publishes both
await publisher.PublishAsync(new OrderPlacedV1(order.Id, order.Total.Amount));
await publisher.PublishAsync(new OrderPlacedV2(order.Id, order.Total.Amount, order.Total.Currency));
```

A consumer must subscribe to only one of them, or it will process the order twice.

## Likely follow-up

**Should an event carry all the data or only an ID?** With only an ID, each consumer calls back for the details, which creates load and coupling. With all the data, consumers are autonomous but the contract is larger. A good middle ground is to include what most consumers need at the moment the event happened.
