---
title: How do you correctly cancel an asynchronous operation?
level: junior
summary: Create a CancellationTokenSource, pass its Token down through every layer of the async call chain that should respect cancellation, have each layer check it periodically, and call Cancel() (or CancelAfter for a timeout) to actually request cancellation.
tags: [csharp, async-await, cancellation]
related: [csharp/what-is-cancellationtoken]
---

Correctly implementing cancellation requires cooperation at **every layer** of the async call chain, not just at the top level requesting it:

1. **Create a `CancellationTokenSource`** at the point that owns the decision to cancel — a UI button handler, a request-scoped timeout, an ASP.NET Core request’s built-in `HttpContext.RequestAborted` token.
2. **Pass the `.Token` down through every method** in the call chain that performs work worth cancelling — as an explicit `CancellationToken` parameter, conventionally the last parameter, often with a default value so callers who don’t care about cancellation aren’t forced to pass one.
3. **Each layer checks the token** — either by passing it into a framework API that already accepts one (`HttpClient.GetAsync(url, token)`, `Task.Delay(ms, token)`), or by calling `token.ThrowIfCancellationRequested()` periodically in a manual loop.
4. **Trigger cancellation** via `cts.Cancel()` (immediately) or `cts.CancelAfter(timeout)` (after a delay — a common way to implement an overall operation timeout).
5. **Catch `OperationCanceledException`** (or its more specific subtype `TaskCanceledException`) at the appropriate level to handle the cancellation gracefully, rather than letting it propagate as an unhandled error.

A common, important detail: cancellation is **cooperative**, not forced — a method that never checks its token, or that calls a synchronous, non-cancellable operation internally, simply won’t respond to cancellation, no matter how correctly the caller requested it.

## Where and how is this used in practice?

```csharp
async Task<string> FetchWithRetryAsync(HttpClient client, string url, CancellationToken token)
{
    for (int attempt = 0; attempt < 3; attempt++)
    {
        token.ThrowIfCancellationRequested(); // Checked at each layer of retry logic.
        try
        {
            return await client.GetStringAsync(url, token); // Token passed THROUGH to the framework API.
        }
        catch (HttpRequestException) when (attempt < 2)
        {
            await Task.Delay(1000, token); // Even the retry delay respects cancellation.
        }
    }
    throw new InvalidOperationException("All retries failed.");
}

var cts = new CancellationTokenSource();
cts.CancelAfter(TimeSpan.FromSeconds(5)); // Overall timeout for the whole operation.

try
{
    string result = await FetchWithRetryAsync(new HttpClient(), "https://example.com", cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Operation was cancelled or timed out.");
}
```

The token flows through every layer here — the retry loop, the `Task.Delay` between retries, and the underlying `HttpClient` call itself — which is exactly what makes `cts.CancelAfter(5s)` actually able to stop the whole chain promptly, rather than only cancelling one layer while the others keep running regardless.
