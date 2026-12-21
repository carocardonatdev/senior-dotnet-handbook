---
title: How do patterns compose together in a real system (e.g., Factory + Strategy)?
level: mid
summary: Real systems rarely use one pattern in isolation — a Factory typically decides WHICH Strategy to hand back, an Observer often notifies via Command objects, and a Facade frequently sits in front of a Composite — patterns solve narrow problems that combine naturally.
tags: [design-patterns, architecture]
related: [design-patterns/factory-method-pattern, design-patterns/strategy-pattern, design-patterns/dependency-injection-and-patterns]
---

Textbook examples show each pattern in isolation because that’s the clearest way to teach one idea at a time — but real systems almost always combine several patterns, because each pattern solves one narrow problem (creation, composition, or coordination) and real features usually need more than one of those solved at once. Some combinations recur often enough to be worth knowing by name:

- **Factory + Strategy** — a factory’s whole job is often “decide which strategy implementation to hand back,” based on configuration or runtime input. The factory owns the selection logic; the strategy interface is what makes the selected object interchangeable with any other.
- **Observer + Command** — an event notification (Observer) is frequently handled by wrapping the reaction itself as a Command object, so the same reaction can be queued, logged, retried, or undone rather than executed inline inside the notification handler.
- **Facade + Composite** — a Facade often sits in front of a Composite tree specifically to give callers one simple entry point (“render the whole document”) without exposing the tree structure underneath.
- **Decorator + Factory Method** — a factory frequently returns an object that’s already wrapped in one or more decorators (e.g. a logging-decorated, caching-decorated repository), so the caller gets the fully composed object without knowing how many layers were stacked.
- **Dependency Injection wiring most of the above together** — the DI container is usually *where* the decision of “which strategy,” “which decorators,” and “which concrete factory” actually gets made, at startup, rather than that logic being hand-written at every call site.

## Where and how is this used in practice?

```csharp
public interface IDiscountStrategy { decimal Apply(decimal subtotal); }
public class NoDiscount : IDiscountStrategy { public decimal Apply(decimal s) => s; }
public class PercentageDiscount : IDiscountStrategy
{
    private readonly decimal _pct;
    public PercentageDiscount(decimal pct) => _pct = pct;
    public decimal Apply(decimal s) => s * (1 - _pct);
}

// Factory Method deciding WHICH Strategy to hand back — the two patterns compose directly.
public class DiscountStrategyFactory
{
    public IDiscountStrategy Create(CustomerTier tier) => tier switch
    {
        CustomerTier.Vip => new PercentageDiscount(0.2m),
        CustomerTier.Loyal => new PercentageDiscount(0.1m),
        _ => new NoDiscount(),
    };
}

public class PriceCalculator
{
    private readonly IDiscountStrategy _discount;
    // The factory's OUTPUT is exactly the type Strategy's context depends on.
    public PriceCalculator(DiscountStrategyFactory factory, CustomerTier tier) =>
        _discount = factory.Create(tier);

    public decimal CalculateTotal(decimal subtotal) => _discount.Apply(subtotal);
}
```

`PriceCalculator` never mentions `PercentageDiscount` or the tier-selection logic — Factory Method owns “which one,” Strategy owns “how it’s used once selected.” Recognizing these recurring combinations is often more useful in real design work than knowing any single pattern in isolation, since production features almost never map cleanly onto exactly one pattern from the catalog.
