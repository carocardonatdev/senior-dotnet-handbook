---
title: Some tests fail at random in the pipeline. How do you deal with it?
level: senior
summary: Treat it as a real defect, because a team that gets used to re-running stops believing in its tests. Isolate the test quickly, find the source of the randomness and fix that instead of adding retries.
tags: [flaky-tests, ci, reliability]
related: [testing/time-dependent-code, testing/api-integration-tests]
---

The usual causes:

- **Shared state:** tests that use the same database rows, static variables or files, and pass or fail depending on the order.
- **Time:** `Task.Delay(500)` hoping that something has finished. The build server is slower than your laptop.
- **The real clock**, time zones or culture.
- **Order that nobody promised**, such as a query without `ORDER BY`.
- **A real race condition in the product.** This is the reason not to ignore them.

To fix a wait, wait for the **condition** with a time limit, not for a fixed time.

## Example

```csharp
static async Task EventuallyAsync(Func<Task<bool>> condition, TimeSpan timeout)
{
    using var cancellation = new CancellationTokenSource(timeout);
    while (!await condition())
    {
        await Task.Delay(50, cancellation.Token); // fails when the timeout is reached
    }
}

await EventuallyAsync(() => OrderIsPaidAsync(orderId), TimeSpan.FromSeconds(10));
```

## Likely follow-up

**Would you allow automatic retries in the pipeline?** As a temporary measure, provided that each retry is recorded and someone reviews them. Hidden retries turn an intermittent bug into something customers discover.
