---
title: What is RabbitMQ, and what are exchanges, queues and bindings?
level: junior
summary: It is a message broker based on queues. The producer sends to an exchange, the exchange decides which queues receive a copy according to its bindings, and consumers read from the queues.
tags: [rabbitmq, exchanges, queues, amqp]
related: [messaging/what-is-a-message-broker, messaging/rabbitmq-exchanges-and-acks, azure/queue-or-topic]
---

Think of a post office. You do not put the letter in the mailbox of the recipient. You hand it in, and the office reads the address and decides where it goes.

| Term | In the post office | In Service Bus |
| --- | --- | --- |
| Exchange | The office that classifies | Topic |
| Binding | The rule: "letters for this area go here" | Filter of a subscription |
| Queue | The mailbox | Queue or subscription |
| Routing key | The address on the envelope | A property used in the filter |

A detail that confuses beginners: **messages always pass through an exchange**. If you publish directly to a queue, you are using the default exchange, which delivers to the queue with that name.

It is open source and you can run it anywhere, so it is common in companies with their own servers or several clouds.

## Example

`docker run -d -p 5672:5672 -p 15672:15672 rabbitmq:4-management` starts it with a web console on port 15672, where you can see messages arrive. The user and password are `guest`, only for local use.

```csharp
var factory = new ConnectionFactory { HostName = "localhost" };
await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

await channel.ExchangeDeclareAsync("orders", ExchangeType.Topic, durable: true);
await channel.QueueDeclareAsync("billing", durable: true, exclusive: false, autoDelete: false);
await channel.QueueBindAsync("billing", "orders", routingKey: "order.created");

await channel.BasicPublishAsync("orders", "order.created", Encoding.UTF8.GetBytes("order 81"));
```

A second queue with the same binding would receive its own copy. Two consumers on the same queue would share the messages.

## Likely follow-up

**What is the difference between a connection and a channel?** The connection is the TCP connection, which is expensive to open. A channel is a light session inside it. Keep one connection per application, and do not share a channel between threads.

**Would you use the client directly or a library such as MassTransit?** The client to learn and for simple cases. A library adds retries, serialisation and outbox. Before choosing one, check its current licence.

## Official documentation

- [RabbitMQ tutorials](https://www.rabbitmq.com/tutorials)
- [AMQP concepts explained](https://www.rabbitmq.com/tutorials/amqp-concepts)
- [.NET client guide](https://www.rabbitmq.com/client-libraries/dotnet-api-guide)
