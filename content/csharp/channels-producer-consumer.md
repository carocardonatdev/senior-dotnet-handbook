---
title: How would you build a producer/consumer queue inside a .NET service?
level: senior
summary: Use a bounded Channel<T>. Producers write, a background service reads, and the capacity limit makes producers wait when consumers fall behind instead of letting memory grow without control.
tags: [concurrency, channels, background-work]
related: [csharp/async-streams, aspnet-core/captive-dependency]
---

`Channel<T>` is a thread-safe queue designed for `async`. The important decision is the limit. An unbounded channel turns a slow consumer into a memory problem. A bounded one applies **backpressure**, and you choose what happens when it is full: wait, or drop items.

## Example

```csharp
var channel = Channel.CreateBounded<ImageJob>(new BoundedChannelOptions(capacity: 100)
{
    FullMode = BoundedChannelFullMode.Wait
});

// Producer
await channel.Writer.WriteAsync(job, cancellationToken);

// Consumer, in a BackgroundService
await foreach (var next in channel.Reader.ReadAllAsync(stoppingToken))
{
    try
    {
        await ResizeAsync(next, stoppingToken);
    }
    catch (Exception exception) when (exception is not OperationCanceledException)
    {
        logger.LogError(exception, "Could not resize {ImageId}", next.ImageId);
    }
}
```

The `catch` is inside the loop so that one bad item does not stop the consumer.

## Likely follow-up

**When is a channel not enough?** When losing work is unacceptable. The items live in memory and disappear if the process restarts or is redeployed. Use a durable queue such as Service Bus for those, and keep channels for work that can be repeated or lost.
