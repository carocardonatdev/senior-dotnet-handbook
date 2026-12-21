---
title: What is the isolated worker model in Azure Functions?
level: mid
summary: Your code runs in its own process, separate from the Functions host. You choose the .NET version, control startup and can use middleware. It is the model to use, because support for the in-process one ended on 10 November 2026.
tags: [functions, isolated-worker, dotnet]
related: [azure/functions-hosting-plan]
---

In the old in-process model, your code was loaded inside the host. It had to use the same .NET version as the host and could conflict with its libraries.

With isolation you get:

- Any supported .NET version, without waiting for the host.
- A normal `Program.cs` with dependency injection and configuration.
- Middleware, for concerns such as correlation or error handling.

The price is communication between two processes, and some rich binding types work differently from before.

## Example

```csharp
public sealed class OrderFunctions(IOrderService orders, ILogger<OrderFunctions> logger)
{
    [Function("ProcessOrder")]
    public async Task Run(
        [ServiceBusTrigger("orders", Connection = "ServiceBus")] ServiceBusReceivedMessage message,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Processing {MessageId}", message.MessageId);
        await orders.ProcessAsync(message.Body.ToObjectFromJson<OrderPlaced>()!, cancellationToken);
    }
}
```

## Likely follow-up

**What would you check when migrating an old function app?** The trigger packages, which have different names (`Microsoft.Azure.Functions.Worker.*`), the logging configuration, JSON serialization differences and Durable Functions, whose orchestrator types changed. Finish or drain running orchestrations before switching.
