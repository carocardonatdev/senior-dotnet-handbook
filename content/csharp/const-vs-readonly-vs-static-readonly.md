---
title: What is the difference between const, readonly, and static readonly?
level: junior
summary: const is a compile-time constant baked directly into every call site; readonly is an instance field that can be set once, in the constructor, per instance; static readonly is one shared value set once, typically at class load time.
tags: [csharp, fundamentals, const, readonly]
related: [csharp/static-keyword]
---

All three prevent reassignment after initial setup, but they differ in **when** the value is fixed and **where** it lives:

- **`const`** — the value must be known at **compile time** (a literal or an expression of only other `const`s) and is substituted directly into every place it’s used, at compile time. There’s no runtime storage for it at all in the consuming assembly — it’s baked in like a literal. This has a real consequence: if a `const` is declared in a different assembly (a NuGet package, a shared library) and that library’s value changes, consuming code must be **recompiled** to pick up the new value — the old baked-in value keeps being used otherwise.
- **`readonly`** — an **instance field** that can be assigned either at declaration or inside the declaring class’s **constructor**, and never again after that. Its value is determined at **runtime** (it can depend on constructor parameters, computation, configuration), and each instance can have a different value.
- **`static readonly`** — combines `static` (one value, shared across all instances, tied to the type rather than any instance) with the “set once” behavior of `readonly` — set either at declaration or inside a **static constructor**, at runtime, once, when the type is first used.

## Where and how is this used in practice?

```csharp
public class AppConstants
{
    public const int MaxRetries = 3;              // Compile-time, baked into every call site.

    public readonly Guid InstanceId;                // Runtime, per-instance, set once in the constructor.
    public AppConstants() => InstanceId = Guid.NewGuid();

    public static readonly DateTime StartupTime = DateTime.UtcNow; // Runtime, ONE value, shared.
}

var a = new AppConstants();
var b = new AppConstants();
Console.WriteLine(a.InstanceId == b.InstanceId);       // False — each instance got its own value.
Console.WriteLine(a.StartupTime == b.StartupTime);     // True — one shared static value.
```

The rule of thumb: reach for `const` only for values that are truly fixed forever and known at compile time (mathematical constants, protocol version numbers); reach for `readonly` for per-instance values that depend on construction-time input; reach for `static readonly` for one shared value computed once at runtime (a `DateTime`, a `Guid`, anything a `const` can’t legally hold) rather than a hard-coded literal.
