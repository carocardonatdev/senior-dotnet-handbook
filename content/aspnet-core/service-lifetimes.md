---
title: What is the difference between transient, scoped and singleton services?
level: junior
summary: Transient creates an instance every time it is requested, scoped creates one per request, and singleton creates one for the whole life of the application.
tags: [dependency-injection, lifetimes]
related: [aspnet-core/captive-dependency]
---

- **Transient** suits lightweight services without state.
- **Scoped** suits anything tied to one unit of work. `DbContext` is the usual example, because everything in the request should share the same tracked entities.
- **Singleton** suits caches, configuration and clients that are expensive to create. It is used by many requests at once, so it must be thread-safe.

## Example

```csharp
builder.Services.AddTransient<IPriceFormatter, PriceFormatter>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddSingleton<IClock, SystemClock>();
```

## Likely follow-up

**Who disposes these services?** The container does, for every instance it creates: when the scope ends for transient and scoped services, and when the app shuts down for singletons. An instance you create yourself and pass to `AddSingleton(instance)` is yours to dispose.
