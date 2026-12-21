---
title: Write a method that retries an asynchronous operation with exponential backoff.
level: mid
summary: A loop with a maximum number of attempts that waits longer each time, adds randomness, respects cancellation and rethrows the last error. Only retry what is transient.
tags: [async, resilience, delegates]
related: [aspnet-core/resilient-http-calls, testing/time-dependent-code]
---

**Ask first:** Which errors deserve a retry? Is there a total time limit? Is the operation safe to repeat?

It is a very common exercise for backend roles, because it combines `async`, delegates, cancellation and exceptions.

## Example

```csharp
static async Task<T> RetryAsync<T>(
    Func<CancellationToken, Task<T>> operation,
    Func<Exception, bool> isTransient,
    int maxAttempts,
    TimeSpan baseDelay,
    CancellationToken cancellationToken)
{
    ArgumentOutOfRangeException.ThrowIfLessThan(maxAttempts, 1);

    for (var attempt = 1; ; attempt++)
    {
        try
        {
            return await operation(cancellationToken);
        }
        catch (Exception exception) when (attempt < maxAttempts && isTransient(exception))
        {
            var delay = baseDelay * Math.Pow(2, attempt - 1);
            var jitter = delay * Random.Shared.NextDouble() * 0.5;
            await Task.Delay(delay + jitter, cancellationToken);
        }
    }
}
```

The `when` filter matters. On the last attempt or with a permanent error the exception is not caught, so it reaches the caller with its original stack trace.

## Likely follow-up

**Why the random part?** If a thousand clients fail together, without it they all retry at the same moment and bring the service down again.

**Would you use this in production?** No. Polly or `Microsoft.Extensions.Http.Resilience` are tested and include timeouts, circuit breakers and telemetry. Saying so shows judgment.

**How would you test it without waiting?** Pass a `TimeProvider` to `Task.Delay` and move the clock from the test.
