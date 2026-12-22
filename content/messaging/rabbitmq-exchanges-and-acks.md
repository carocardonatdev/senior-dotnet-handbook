---
title: How does RabbitMQ route messages, and how do you avoid losing them?
level: mid
summary: The producer publishes to an exchange, which copies the message to the queues that match its rules. To avoid losses you need all three: publisher confirms, durable replicated queues and manual acknowledgement.
tags: [rabbitmq, exchanges, acknowledgements, quorum-queues]
related: [messaging/kafka-or-rabbitmq, messaging/poison-messages, azure/queue-or-topic]
---

| Exchange | Sends to | Example |
| --- | --- | --- |
| Direct | The queue whose key is equal | `invoice.create` |
| Topic | Keys that match a pattern | `order.*.colombia` |
| Fanout | All the queues | Clear a cache on every server |
| Headers | According to headers | Uncommon |

**A message can be lost at three points:**

1. **On the way to the broker.** With *publisher confirms*, the broker replies when it has the message safe.
2. **In the broker.** A **quorum queue** keeps copies on several nodes. The old mirrored queues disappeared in RabbitMQ 4.0.
3. **In the consumer.** With automatic acknowledgement, the message is deleted when it is sent. With manual, when you say so.

**Prefetch** limits how many unconfirmed messages each consumer has. Without a limit, one consumer can take the whole queue. The documentation suggests between 100 and 300 for most cases, and less if each message is slow.

## Example

```csharp
await channel.QueueDeclareAsync("invoices", durable: true, exclusive: false, autoDelete: false,
    arguments: new Dictionary<string, object?>
    {
        ["x-queue-type"] = "quorum",
        ["x-dead-letter-exchange"] = "invoices.failed"
    });
await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 100, global: false);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (_, delivery) =>
{
    try
    {
        await handler.HandleAsync(delivery.Body.ToArray());
        await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false);
    }
    catch (Exception exception)
    {
        logger.LogError(exception, "Invoice failed");
        await channel.BasicNackAsync(delivery.DeliveryTag, multiple: false, requeue: false);
    }
};
await channel.BasicConsumeAsync("invoices", autoAck: false, consumer);
```

## Likely follow-up

**Why not `requeue: true`?** If the error is permanent, the message returns immediately and fails again, in an endless loop. Quorum queues have a delivery limit of 20 by default since version 4.0, but which returns count towards it has changed between versions, so do not use it as your retry policy.

**No queue matches the key. What happens?** The message is discarded without an error. Publish with `mandatory: true` to have it returned to you.

**Can you receive one twice?** Yes, if the connection drops after the work and before the acknowledgement. The handler must be idempotent.

## Official documentation

- [Consumer acknowledgements and publisher confirms](https://www.rabbitmq.com/docs/confirms)
- [Quorum queues](https://www.rabbitmq.com/docs/quorum-queues)
- [RabbitMQ tutorials for .NET](https://www.rabbitmq.com/tutorials)
