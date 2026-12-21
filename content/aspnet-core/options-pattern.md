---
title: What is the options pattern, and what is the difference between its three interfaces?
level: junior
summary: It binds a configuration section to a class that you inject. IOptions reads it once, IOptionsSnapshot reads it once per request, and IOptionsMonitor always gives the current value and can notify changes.
tags: [configuration, options, validation]
related: [aspnet-core/service-lifetimes]
---

The class gives names and types to your settings, and code depends on it instead of on strings scattered through the project.

| Interface | Lifetime | Sees changes |
| --- | --- | --- |
| `IOptions<T>` | Singleton | No |
| `IOptionsSnapshot<T>` | Scoped | On the next request |
| `IOptionsMonitor<T>` | Singleton | Immediately |

Validate at startup. A deployment that fails because of a missing setting is much easier to fix than one that fails when the first customer pays.

## Example

```csharp
public sealed class PaymentOptions
{
    [Required, Url]
    public required string BaseUrl { get; init; }

    [Range(1, 60)]
    public int TimeoutSeconds { get; init; } = 10;
}

builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

## Likely follow-up

**Which one do you inject in a background service?** `IOptionsMonitor<T>`. A hosted service is a singleton, so it cannot take the scoped `IOptionsSnapshot<T>`, and `IOptions<T>` would never see a change.
