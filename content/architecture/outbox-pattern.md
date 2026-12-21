---
title: How do you update a database and publish an event without losing either?
level: senior
summary: Use the outbox pattern. Save the event in the same transaction as the data, and let a separate process publish it. Delivery is at least once, so consumers must handle duplicates.
tags: [outbox, messaging, consistency]
related: [azure/duplicate-messages, aspnet-core/idempotent-post]
---

A database and a message broker do not share a transaction. If you save first and the process stops, the event is never sent. If you publish first and the save fails, you have announced something that did not happen.

The outbox turns two writes into one. The event is a row in the same database, so both are saved or neither is. A publisher then reads pending rows, sends them and marks them as sent.

The publisher can stop between sending and marking. The event will then be sent again, which is why this pattern guarantees **at least once** and not exactly once.

## Example

```csharp
order.MarkAsPaid();

db.Outbox.Add(new OutboxMessage(
    Id: Guid.CreateVersion7(),
    Type: "order-paid",
    Payload: JsonSerializer.Serialize(new OrderPaid(order.Id))));

await db.SaveChangesAsync(cancellationToken); // the order and the event, together
```

## Likely follow-up

**What happens with several publisher instances?** They need to claim rows without colliding. In SQL Server, `READPAST` and `UPDLOCK` hints let each instance skip the rows another has locked. If order matters, publish each aggregate's events in sequence.

**What else needs attention?** Deleting old rows, and an alert on the age of the oldest pending message.
