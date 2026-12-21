---
title: What is CancellationToken?
level: junior
summary: CancellationToken is the standard .NET mechanism for cooperatively signaling that an in-progress asynchronous operation should stop — it's a lightweight, checkable flag passed down through a call chain, produced and triggered by a CancellationTokenSource.
tags: [csharp, async-await, cancellation]
related: [csharp/how-to-cancel-an-async-operation]
---

`CancellationToken` is .NET’s standard, cooperative mechanism for requesting that a running operation stop before it would naturally finish — used consistently across the framework’s async APIs (`HttpClient`, `Task.Delay`, EF Core queries, and more), rather than every method inventing its own cancellation convention.

Two pieces work together:

- **`CancellationTokenSource`** — the object that owns the ability to **trigger** cancellation. It exposes `.Cancel()` (call it to request cancellation) and `.Token` (a `CancellationToken` derived from it, to hand to the operation you want to be cancellable).
- **`CancellationToken`** — a lightweight, read-only struct passed **into** the method that should respect cancellation. Code checks it periodically (`token.ThrowIfCancellationRequested()` or `token.IsCancellationRequested`) and stops early if cancellation was requested. It doesn’t forcibly interrupt the operation — cancellation is **cooperative**: the running code has to actually check the token and choose to stop.

## Where and how is this used in practice?

```csharp
async Task DoWorkAsync(CancellationToken token)
{
    for (int i = 0; i < 100; i++)
    {
        token.ThrowIfCancellationRequested(); // Cooperative check — throws OperationCanceledException if requested.
        await Task.Delay(100, token);          // Many built-in async APIs accept a token directly, too.
        Console.WriteLine($"Step {i}");
    }
}

var cts = new CancellationTokenSource();
Task workTask = DoWorkAsync(cts.Token); // Hand the token down into the operation.

// Elsewhere — trigger cancellation, e.g. from a "Cancel" button, or a timeout.
cts.CancelAfter(TimeSpan.FromSeconds(2)); // Or cts.Cancel() to trigger it immediately.

try
{
    await workTask;
}
catch (OperationCanceledException)
{
    Console.WriteLine("Work was cancelled.");
}
```

`token.ThrowIfCancellationRequested()` inside the loop is the “cooperative” part in action — nothing forcibly stops `DoWorkAsync` mid-iteration; it stops only because the loop body itself checks the token and chooses to throw. This is exactly why long-running or CPU-bound code has to check the token periodically to actually be cancellable — a `CancellationToken` handed to code that never checks it has no effect at all.
