---
title: A service you depend on becomes slow. How do you keep it from taking yours down?
level: senior
summary: Set short timeouts, retry only what is safe and with random delays, and stop calling when failures pile up. Slow is worse than down, because waiting requests consume your own resources.
tags: [resilience, retries, circuit-breaker]
related: [aspnet-core/httpclient-factory, design-patterns/circuit-breaker-pattern]
---

A failed call returns quickly. A slow one holds a connection, memory and the caller's patience, and those accumulate until your service stops responding as well.

The measures work together:

- **Timeout** for each attempt and another for the whole operation.
- **Retries** for transient errors, with exponential backoff and jitter. Without jitter all clients retry at the same moment and knock the service down again.
- **Circuit breaker**, which stops calls for a while after too many failures.
- **Concurrency limit**, so one dependency cannot use up everything.
- **Fallback**, if the business allows one: a cached value, or a page without recommendations.

## Example

```csharp
builder.Services.AddHttpClient<ShippingClient>()
    .AddStandardResilienceHandler(options =>
    {
        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(2);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(8);
        options.Retry.MaxRetryAttempts = 2;
        options.Retry.DisableForUnsafeHttpMethods(); // no automatic retry of POST
    });
```

## Likely follow-up

**What happens if three services in a chain each retry three times?** The calls multiply. One request can become 27 at the last service, exactly when it is struggling. Retry at one level only, normally the closest to the failure or the outermost one.
