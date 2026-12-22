---
title: A message always fails when it is processed. How do you stop it from blocking the rest?
level: senior
summary: Tell temporary errors from permanent ones. Retry the first with increasing waits and a limit, and set the second aside in a dead-letter queue with the reason. Then have an alert and a way to send them again.
tags: [messaging, dead-letter, retries, resilience]
related: [azure/duplicate-messages, messaging/rabbitmq-exchanges-and-acks, messaging/kafka-offsets]
---

| Error | Example | What to do |
| --- | --- | --- |
| Temporary | Timeout, database restarting | Retry with a wait |
| Permanent | Invalid JSON, a customer that does not exist | Set it aside at once |
| Our bug | `NullReferenceException` | Set it aside, fix it and send it again |

Retrying a permanent error five times only delays the others.

**It depends on the broker:**

- **Service Bus:** counts deliveries and moves the message to its dead-letter queue.
- **RabbitMQ:** you configure a dead-letter exchange.
- **SQS:** a redrive policy with a maximum number of receives.
- **Kafka and Event Hubs:** nothing is included. A message that you do not get past **blocks its partition**, so you publish it to another topic and advance.

## Example

```csharp
try
{
    await handler.HandleAsync(message, cancellationToken);
}
catch (Exception exception) when (exception is JsonException or ValidationException)
{
    await deadLetters.SendAsync(message, reason: exception.Message, cancellationToken);
}
// Anything else leaves here: the message is not confirmed and will be retried
```

Save the reason, the original topic or queue, the time and the trace identifier. Without them, nobody will know what to do with the message a week later.

## Likely follow-up

**If order matters, can you set one aside and continue?** Not always. If "created" fails, "paid" will fail too. Set aside the following messages with the same key, or stop that partition and raise an alert.

**The database is down and everything fails. Do you send it all to dead-letter?** No. If the dependency is down, stop consuming with a circuit breaker. The messages are safe in the broker.

**What do you do with the dead-letter queue?** Give it an owner, an alert when it receives something and a tested procedure to resubmit. A queue that nobody looks at is a silent way of losing data.

## Official documentation

- [Service Bus dead-letter queues](https://learn.microsoft.com/azure/service-bus-messaging/service-bus-dead-letter-queues)
- [RabbitMQ: dead letter exchanges](https://www.rabbitmq.com/docs/dlx)
- [Amazon SQS: dead-letter queues](https://docs.aws.amazon.com/AWSSimpleQueueService/latest/SQSDeveloperGuide/sqs-dead-letter-queues.html)
