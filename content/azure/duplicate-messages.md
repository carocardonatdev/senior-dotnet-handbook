---
title: Why can a Service Bus message be processed twice, and what do you do about it?
level: senior
summary: In peek-lock mode a message returns to the queue if its lock expires or it is never completed, even when the work was done. Make the handler idempotent instead of trying to prevent every duplicate.
tags: [service-bus, idempotency, messaging]
related: [architecture/outbox-pattern, aspnet-core/idempotent-post]
---

In peek-lock mode the receiver locks a message, does the work and then completes it. If the process stops after the work but before completing, the lock expires and another receiver gets the same message. The same happens when processing takes longer than the lock and nothing renews it.

The reliable solution is an **idempotent handler**: record the message ID in the same transaction as its effects, with a unique constraint, and skip an ID that is already there.

Service Bus also offers duplicate detection. It discards messages *sent* with a repeated `MessageId` during a time window. It covers a sender that retries, not a message that is redelivered to a receiver.

## Example

```csharp
if (await db.ProcessedMessages.AnyAsync(m => m.Id == message.MessageId, cancellationToken))
{
    return; // already handled
}

db.ProcessedMessages.Add(new ProcessedMessage(message.MessageId));
inventory.Reserve(orderPlaced.Lines);
await db.SaveChangesAsync(cancellationToken); // the unique key settles any race
```

## Likely follow-up

**What happens to a message that always fails?** After the maximum delivery count it moves to the dead-letter queue. Someone has to look at it, so set an alert on that queue and prepare a way to resubmit messages after a fix.
