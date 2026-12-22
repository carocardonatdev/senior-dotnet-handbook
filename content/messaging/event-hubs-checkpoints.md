---
title: How do you process events from Azure Event Hubs without falling behind or losing any?
level: senior
summary: Use EventProcessorClient, which shares the partitions among instances. Save a checkpoint every so many events and not on each one, and accept that some will be repeated after a restart.
tags: [event-hubs, checkpointing, partitions, azure]
related: [azure/choose-messaging-service, messaging/kafka-offsets, azure/duplicate-messages]
---

Event Hubs works like Kafka: partitions, consumer groups and a position for each reader. The **checkpoint** is that position, saved in Blob Storage.

`EventProcessorClient` solves the difficult part. Each instance claims partitions, renews its claim and takes over those of an instance that stops.

**How often should you save?** After a failure, you repeat everything since the last checkpoint. Saving on each event writes to Blob Storage constantly, which is slow and expensive. If you feel that you need it, you may be looking for a queue like Service Bus.

## Example

```csharp
var processor = new EventProcessorClient(
    new BlobContainerClient(new Uri(checkpointContainer), credential),
    consumerGroup: "telemetry", "contoso.servicebus.windows.net", "readings", credential);

var pending = new ConcurrentDictionary<string, int>();

processor.ProcessEventAsync += async args =>
{
    if (!args.HasEvent) return;

    await handler.HandleAsync(args.Data, args.CancellationToken); // idempotent

    var count = pending.AddOrUpdate(args.Partition.PartitionId, 1, (_, n) => n + 1);
    if (count >= 100)
    {
        await args.UpdateCheckpointAsync(args.CancellationToken);
        pending[args.Partition.PartitionId] = 0;
    }
};
processor.ProcessErrorAsync += args =>
{
    logger.LogError(args.Exception, "Partition {Partition}", args.PartitionId);
    return Task.CompletedTask;
};

await processor.StartProcessingAsync(stoppingToken);
```

Within a partition, events arrive one at a time. Different partitions run in parallel, so anything they share must be safe for several threads.

## Likely follow-up

**An event throws an exception. Does the processor retry it?** No. The handler is responsible for its own errors. Catch the exception, retry if it makes sense and, if not, send the event to another place and continue.

**You are falling behind. What do you do?** Add instances, up to one per partition. Then process in batches, and check that the slow part is not the database. The number of partitions decides the limit, and in the lower tiers it cannot be changed later.

**Does each application need its own consumer group?** Yes. If two different applications share one, they compete for the partitions and each sees only part of the events.

## Official documentation

- [Balance partition load across instances](https://learn.microsoft.com/azure/event-hubs/event-processor-balance-partition-load)
- [Event Hubs features and terminology](https://learn.microsoft.com/azure/event-hubs/event-hubs-features)
- [Event Processor client library for .NET](https://learn.microsoft.com/dotnet/api/overview/azure/messaging.eventhubs.processor-readme)
