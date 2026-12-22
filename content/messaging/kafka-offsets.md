---
title: When should a Kafka consumer commit its offset?
level: senior
summary: After processing. If you commit before, a failure loses the message, and if you commit after, a failure repeats it. Prefer repeating, and make the handler idempotent.
tags: [kafka, offsets, delivery-semantics, idempotency]
related: [messaging/kafka-partitions-and-groups, azure/duplicate-messages, architecture/outbox-pattern]
---

| Order | On a failure | Guarantee |
| --- | --- | --- |
| Commit, then process | The message is lost | At most once |
| Process, then commit | The message is repeated | At least once |

The .NET client commits by default **in the background, every few seconds**, and marks a message as soon as it hands it to you. If the process stops while you are working on it, it may already be committed.

A good balance is to keep the automatic commit but decide yourself which messages are ready, with `StoreOffset`. You get at least once without waiting for the broker on each message.

## Example

```csharp
var config = new ConsumerConfig
{
    BootstrapServers = "kafka:9092",
    GroupId = "billing",
    EnableAutoCommit = true,        // sends the stored offsets periodically
    EnableAutoOffsetStore = false,  // but I decide which ones are stored
    AutoOffsetReset = AutoOffsetReset.Earliest
};
using var consumer = new ConsumerBuilder<string, string>(config).Build();
consumer.Subscribe("orders");

try
{
    while (!stoppingToken.IsCancellationRequested)
    {
        var result = consumer.Consume(stoppingToken);
        await handler.HandleAsync(result.Message, stoppingToken); // idempotent
        consumer.StoreOffset(result);
    }
}
catch (OperationCanceledException) { /* the application is stopping */ }
finally
{
    consumer.Close(); // commits what is pending and leaves the group
}
```

`Consume` blocks the thread. In a `BackgroundService`, run the loop on its own thread so that it does not delay the start of the application.

## Likely follow-up

**Does Kafka not offer exactly once?** Yes, with transactions, when you read from Kafka and write to Kafka. If the result goes to SQL Server, Kafka cannot include it. Save the offset or the message identifier in the same transaction as your data.

**Processing one message takes ten minutes. What happens?** If you exceed `max.poll.interval.ms`, five minutes by default, the group assumes that you are stuck and gives your partition to another. Make the work shorter, or take it out of the loop.

**How do you know if consumers are keeping up?** With the **lag**: the difference between the last offset and the committed one. Set an alert if it keeps growing.

## Official documentation

- [Confluent .NET client: consumer](https://docs.confluent.io/kafka-clients/dotnet/current/overview.html)
- [Apache Kafka: message delivery semantics](https://kafka.apache.org/44/design/design/)
