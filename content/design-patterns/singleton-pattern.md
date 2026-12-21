---
title: What is the Singleton pattern?
level: junior
summary: Singleton ensures a class has exactly one instance and provides a single global access point to it — useful for shared, expensive-to-create resources, but easy to misuse as a global-state escape hatch.
tags: [design-patterns, creational, singleton]
related: [design-patterns/singleton-pattern-problems, design-patterns/design-pattern-categories]
---

Singleton is a **creational pattern** that guarantees a class has **exactly one instance** for the lifetime of the application, and provides a single well-known point to access it. It’s built from two ingredients:

1. A **private constructor**, so no other code can call `new` on the class.
2. A **static accessor** (a property or method) that creates the instance on first access and returns that same instance on every subsequent call.

Typical use cases are things that genuinely only make sense as one shared instance: a logging sink, an application-wide configuration object, a connection pool manager, or a cache. The pattern solves two problems at once — controlled instantiation (nobody can accidentally create a second, inconsistent instance) and global access (any part of the codebase can reach it without it being passed around explicitly).

## Where and how is this used in practice?

```csharp
public sealed class AppConfiguration
{
    private static readonly Lazy<AppConfiguration> _instance =
        new(() => new AppConfiguration());

    public static AppConfiguration Instance => _instance.Value;

    public string ConnectionString { get; }

    private AppConfiguration()
    {
        // Expensive to build (reads files, env vars) — done once, lazily, thread-safely.
        ConnectionString = Environment.GetEnvironmentVariable("DB_CONNECTION") ?? "";
    }
}

// Usage anywhere in the codebase:
var connectionString = AppConfiguration.Instance.ConnectionString;
```

`Lazy<T>` gives thread-safe, on-first-access initialization for free, which is why it’s the idiomatic C# way to implement Singleton rather than manual double-checked locking. In modern .NET applications, though, this hand-rolled Singleton is often replaced by registering the class as a **singleton lifetime service** in the DI container (`services.AddSingleton<AppConfiguration>()`), which gets the same “one shared instance” guarantee while keeping the class constructible and testable — a trade-off explored further in the Singleton overuse question.
