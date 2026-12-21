---
title: How do you guarantee that messages for the same customer are processed in order?
level: senior
summary: Use Service Bus sessions. Messages with the same SessionId are handled by one receiver at a time and in order, while different sessions run in parallel.
tags: [service-bus, sessions, ordering]
related: [azure/duplicate-messages, azure/queue-or-topic]
---

A normal queue does not guarantee processing order as soon as there are two consumers. One may be slower, or a message may fail and return after the next was completed.

Set the `SessionId` to the smallest unit that needs order. With the order ID you get plenty of parallelism. With the country you would have a few very long lines.

The cost is that a message that fails blocks the ones behind it in the same session until it succeeds or goes to the dead-letter queue. That is precisely what ordering means, but you need to monitor it.

## Example

```csharp
await sender.SendMessageAsync(new ServiceBusMessage(body) { SessionId = order.CustomerId });

await using var processor = client.CreateSessionProcessor("orders", new ServiceBusSessionProcessorOptions
{
    MaxConcurrentSessions = 20,          // customers in parallel
    MaxConcurrentCallsPerSession = 1     // one message at a time for each
});
```

The queue must be created with sessions enabled. It cannot be changed afterwards.

## Likely follow-up

**Can you avoid needing order?** Often, and it is preferable. Include a version number in each message and ignore anything older than what you have already applied. If the message carries the full current state, only the latest one matters.
