---
title: What problems can arise from overusing the Singleton pattern?
level: junior
summary: Singleton introduces hidden global state, hides real dependencies from constructors, makes unit testing hard (no isolated instances, no easy mocking), and can hide concurrency bugs behind shared mutable state.
tags: [design-patterns, singleton, testing]
related: [design-patterns/singleton-pattern]
---

Singleton is one of the most controversial patterns in the catalog, because its two core features — global access and a single shared instance — are also its two biggest liabilities:

- **Hidden dependencies.** A class that reaches for `AppConfiguration.Instance` internally isn’t declaring that dependency anywhere visible — it doesn’t show up in the constructor signature. Anyone reading the class’s public API has no idea it depends on global configuration state until they read the method bodies.
- **Hard to test in isolation.** Because there’s exactly one shared instance, tests can’t easily substitute a fake/mock version, and tests that mutate the singleton’s state can leak that state into other tests that run afterward — producing order-dependent, flaky test suites.
- **Implicit global mutable state.** If the singleton holds mutable state, every part of the codebase that touches it is implicitly coupled to every other part that touches it — a change in one place can have effects far away that are difficult to trace.
- **Concurrency hazards.** A shared instance accessed from multiple threads needs careful synchronization for anything mutable; getting that wrong produces intermittent, hard-to-reproduce bugs.
- **Violates the Single Responsibility Principle, informally.** A Singleton class often accumulates unrelated responsibilities over time, precisely *because* it’s globally reachable — it’s the path of least resistance for “just stick it on the singleton” rather than designing a proper collaborator.

## Where and how is this used in practice?

```csharp
// Hard to test: OrderService secretly depends on AppConfiguration.Instance,
// and a unit test has no way to substitute a different configuration.
public class OrderService
{
    public void PlaceOrder(Order order)
    {
        var taxRate = AppConfiguration.Instance.TaxRate; // Hidden dependency.
        // ...
    }
}

// Testable alternative: the dependency is explicit, and a DI container can register
// the "real" implementation as a singleton lifetime WITHOUT hand-rolling the pattern.
public class OrderService
{
    private readonly IAppConfiguration _config;
    public OrderService(IAppConfiguration config) => _config = config;

    public void PlaceOrder(Order order)
    {
        var taxRate = _config.TaxRate; // Explicit, mockable in tests.
    }
}

// services.AddSingleton<IAppConfiguration, AppConfiguration>();
```

The second version keeps the “one shared instance for the app’s lifetime” *behavior* — that’s still a legitimate need — but achieves it through DI container lifetime management instead of a hard-coded static accessor, which fixes every problem above: the dependency is visible in the constructor, and a test can inject a fake `IAppConfiguration` freely.
