---
title: What goes wrong when a singleton depends on a scoped service?
level: mid
summary: The scoped service is captured and lives as long as the singleton, so one instance ends up shared by every request. With a DbContext that means stale data and concurrency errors.
tags: [dependency-injection, lifetimes, background-services]
related: [aspnet-core/service-lifetimes]
---

This is called a captive dependency. The general rule is that a service should not depend on another with a shorter lifetime.

In the Development environment, ASP.NET Core validates scopes and throws at startup or on first use. Validation is off by default in Production, so a code path that was never exercised locally can still reach users.

When a singleton really needs scoped work, as a background service does, it should create a scope for each unit of work.

## Example

```csharp
public sealed class OutboxWorker(IServiceScopeFactory scopes) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await using var scope = scopes.CreateAsyncScope();
            var outbox = scope.ServiceProvider.GetRequiredService<IOutbox>();
            await outbox.PublishPendingAsync(stoppingToken);
        }
    }
}
```

## Likely follow-up

**What if you only need a `DbContext`?** Register `AddDbContextFactory` and inject `IDbContextFactory<T>`. The factory is a singleton by default, and each context is created and disposed where it is used.
