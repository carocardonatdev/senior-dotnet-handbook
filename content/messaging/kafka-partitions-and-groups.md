---
title: How do partitions and consumer groups work in Kafka?
level: mid
summary: A topic is divided into partitions, and order is only guaranteed inside each one. In a consumer group, each partition is read by a single consumer, so the number of partitions limits how many can work in parallel.
tags: [kafka, partitions, consumer-groups, ordering]
related: [messaging/kafka-offsets, messaging/kafka-or-rabbitmq, azure/service-bus-ordering]
---

Kafka is a **log**, not a queue. Messages are added at the end and remain there until their retention ends, even if they have been read. Each group remembers its position, called the **offset**.

- **Same key, same partition.** With `customerId` as the key, the events of one customer stay in order.
- **Different groups are independent.** Billing and analytics each receive everything.
- **Inside a group, the partitions are shared out.** With 6 partitions and 3 consumers, each gets 2. With 8 consumers, 2 do nothing.

When a consumer joins or leaves, the partitions are distributed again. This is a **rebalance**, and it can cause pauses and repeated messages.

## Example

```csharp
var config = new ProducerConfig
{
    BootstrapServers = "kafka:9092",
    Acks = Acks.All,            // waits for the replicas that are in sync
    EnableIdempotence = true    // the producer's own retries do not duplicate
};
using var producer = new ProducerBuilder<string, string>(config).Build();

await producer.ProduceAsync("orders", new Message<string, string>
{
    Key = order.CustomerId.ToString(), // keeps the order for each customer
    Value = JsonSerializer.Serialize(order)
}, cancellationToken);
```

## Likely follow-up

**Can you add partitions later?** Yes, but the key is assigned by a calculation that depends on their number. The same customer can move to another partition, and the order is lost at that moment. Choose with some margin from the beginning.

**One customer generates half of the traffic. What happens?** Their partition falls behind and adding consumers does not help. Use a more specific key, such as customer plus account, if you can relax the order.

**Is `Acks.All` enough not to lose messages?** Not by itself. If only one replica is in sync, "all" means one. Set `min.insync.replicas` to 2 with three replicas.

**What are share groups?** A newer way of consuming, in which several consumers share a partition and confirm each message separately, like a queue. You lose the order. Check that your .NET client supports them.

## Official documentation

- [Apache Kafka: design](https://kafka.apache.org/44/design/design/)
- [Confluent .NET client](https://docs.confluent.io/kafka-clients/dotnet/current/overview.html)
