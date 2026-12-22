---
title: What is Apache Kafka, explained to someone who knows Service Bus?
level: junior
summary: It is a distributed log of events. Messages are added at the end of a topic and stay there for a time even after being read, so several applications can read the same events, each at its own pace.
tags: [kafka, topics, consumer-groups, event-streaming]
related: [messaging/what-is-a-message-broker, messaging/kafka-partitions-and-groups, azure/choose-messaging-service]
---

Picture a notebook in which you only write at the end. Each reader has a bookmark. Reading does not tear out the page, it only moves the bookmark.

In Service Bus, the message disappears when you complete it. In Kafka it remains until its retention ends, for example seven days, and you can go back and read again.

| Term | Meaning |
| --- | --- |
| Topic | The notebook, such as `orders` |
| Partition | One of the parts into which a topic is divided, to share the work |
| Offset | The position of a message within its partition |
| Consumer group | An application that reads. It has its own bookmark |
| Broker | One of the servers of the cluster |
| Key | Decides the partition. Same key, same partition, order kept |

The nearest equivalent in Azure is **Event Hubs**, not Service Bus.

**Typical uses:** clicks and telemetry, changes from a database, events that several teams consume, and copying data between systems.

## Example

Start a server on your machine with `docker run -d -p 9092:9092 apache/kafka`, and use the `Confluent.Kafka` package:

```csharp
// Send
using var producer = new ProducerBuilder<string, string>(
    new ProducerConfig { BootstrapServers = "localhost:9092" }).Build();
await producer.ProduceAsync("orders", new() { Key = "customer-17", Value = "order created" });

// Read
using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
{
    BootstrapServers = "localhost:9092",
    GroupId = "billing",                         // the name of the bookmark
    AutoOffsetReset = AutoOffsetReset.Earliest   // without a bookmark, begin at the start
}).Build();
consumer.Subscribe("orders");

var result = consumer.Consume(TimeSpan.FromSeconds(10));
Console.WriteLine($"{result?.Message.Key}: {result?.Message.Value} at {result?.TopicPartitionOffset}");
```

Run the consumer with `GroupId = "analytics"` and it receives the same messages again, because it is another bookmark.

## Likely follow-up

**Why is it so fast?** It writes at the end of a file, which is the fastest thing a disk does, it sends messages in batches and it divides the work among partitions.

**When is Kafka too much?** When you only need to send some tasks to a worker. A queue in Service Bus or RabbitMQ is easier to operate and handles each message separately.

## Official documentation

- [Apache Kafka: introduction](https://kafka.apache.org/intro)
- [Confluent: getting started with .NET](https://developer.confluent.io/get-started/dotnet/)
- [What is Azure Event Hubs?](https://learn.microsoft.com/azure/event-hubs/event-hubs-about)
