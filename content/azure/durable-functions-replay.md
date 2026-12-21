---
title: Why must an orchestrator in Durable Functions be deterministic?
level: senior
summary: Because it is replayed. After each wait the function runs again from the beginning, using the saved history to restore its state. If the code takes a different path from the first time, it no longer matches the history.
tags: [durable-functions, orchestration, determinism]
related: [architecture/saga-pattern, azure/functions-isolated-worker]
---

An orchestrator can last for days, but it is not in memory all that time. At each `await` it is saved and can be unloaded. When there is news it starts again, and activities that already finished return their recorded result without running.

So inside an orchestrator you must avoid:

- `DateTime.UtcNow`, and use `context.CurrentUtcDateTime`
- `Guid.NewGuid()` and random numbers, and use `context.NewGuid()` or an activity
- HTTP calls, database access or reading configuration, which belong in activities
- `Task.Delay` and `Task.Run`, and use durable timers

## Example

```csharp
[Function(nameof(ProcessOrder))]
public static async Task ProcessOrder([OrchestrationTrigger] TaskOrchestrationContext context)
{
    var order = context.GetInput<Order>()!;
    await context.CallActivityAsync("ReserveStock", order);
    try
    {
        await context.CallActivityAsync("ChargeCard", order);
    }
    catch (TaskFailedException)
    {
        await context.CallActivityAsync("ReleaseStock", order); // compensation
        throw;
    }
}
```

## Likely follow-up

**Do activities run exactly once?** No, at least once. The process can stop after charging the card and before saving the result. Activities with external effects need an idempotency key.

**How do you deploy a change while orchestrations are running?** Changing the order of activities breaks the replay of the ones in progress. Publish the new version alongside the old one and let existing instances finish with the code they started with.
