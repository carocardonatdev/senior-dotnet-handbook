---
title: What is a message broker, and why put one between two services?
level: junior
summary: It is a server that receives messages from some applications and delivers them to others. The sender does not have to wait for the receiver, or even know who it is. Service Bus, RabbitMQ and Kafka are examples.
tags: [messaging, broker, pub-sub, decoupling]
related: [messaging/what-is-rabbitmq, messaging/what-is-kafka, architecture/sync-or-async-communication, azure/queue-or-topic]
---

Without a broker, the orders service calls email, inventory and billing one after another. If billing is down, the order fails, although billing could have been done a minute later.

With a broker, the orders service leaves a message and finishes. Each receiver processes it when it can.

| Term | Meaning |
| --- | --- |
| Producer or publisher | The one that sends |
| Consumer or subscriber | The one that receives |
| Queue | Each message goes to **one** consumer |
| Publish and subscribe | Each subscriber receives **its own copy** |
| Acknowledgement | "I have finished with this message, you can forget it" |
| Dead-letter queue | Where messages that fail repeatedly are put aside |

**What you gain:** the services do not depend on each other to be available, a peak of work waits in the queue, and you can add receivers without touching the sender.

**What you pay:** the result is not immediate, messages can arrive twice, and following an error through several services is harder.

## Example

If you know Service Bus, you already know most of this:

| Service Bus | RabbitMQ | Kafka |
| --- | --- | --- |
| Queue | Queue | Topic with one consumer group |
| Topic | Exchange | Topic |
| Subscription | Queue bound to the exchange | Consumer group |
| Complete the message | Ack | Commit the offset |

## Likely follow-up

**When would you not use a broker?** When the user needs the answer now, such as checking a password or a price. A direct call is simpler.

**Why can a message arrive twice?** The consumer may finish the work and fail just before confirming. The broker does not know it was done, so it delivers it again. That is why consumers must be idempotent: repeating a message must not repeat its effect.

## Official documentation

- [Asynchronous messaging options in Azure](https://learn.microsoft.com/azure/architecture/guide/technology-choices/messaging)
- [Asynchronous message-based communication in .NET](https://learn.microsoft.com/dotnet/architecture/microservices/architect-microservice-container-applications/asynchronous-message-based-communication)
