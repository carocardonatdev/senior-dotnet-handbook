---
title: What is the Strategy pattern?
level: junior
summary: Strategy encapsulates a family of interchangeable algorithms behind one interface, letting the algorithm used vary independently from the code that uses it, without conditional logic scattered through the caller.
tags: [design-patterns, behavioral, strategy]
related: [design-patterns/observer-pattern, design-patterns/template-method-pattern]
---

Strategy is a **behavioral pattern** that defines a family of interchangeable algorithms, each implementing the same interface, and lets the calling code select and swap between them at runtime — without the caller containing conditional logic for each variant. The class that *uses* the algorithm (the “context”) holds a reference to the strategy interface, not to any specific implementation, so new algorithms can be added without modifying the context.

The pattern directly replaces the common anti-pattern of a large `switch`/`if-else` chain selecting behavior by type or flag: each branch of that conditional becomes its own class implementing the shared strategy interface, and the conditional itself disappears — replaced by whichever concrete strategy was injected or selected.

## Where and how is this used in practice?

```csharp
public interface IDiscountStrategy
{
    decimal Apply(decimal subtotal);
}

public class NoDiscount : IDiscountStrategy
{
    public decimal Apply(decimal subtotal) => subtotal;
}

public class PercentageDiscount : IDiscountStrategy
{
    private readonly decimal _percent;
    public PercentageDiscount(decimal percent) => _percent = percent;
    public decimal Apply(decimal subtotal) => subtotal * (1 - _percent);
}

// The context depends only on the interface — it has no idea which strategy it holds.
public class PriceCalculator
{
    private readonly IDiscountStrategy _discount;
    public PriceCalculator(IDiscountStrategy discount) => _discount = discount;
    public decimal CalculateTotal(decimal subtotal) => _discount.Apply(subtotal);
}

// Swapping behavior is just passing a different strategy — no conditional in PriceCalculator.
var regular = new PriceCalculator(new NoDiscount());
var blackFriday = new PriceCalculator(new PercentageDiscount(0.3m));
```

Adding a `LoyaltyTierDiscount` later means writing one new class implementing `IDiscountStrategy` — `PriceCalculator` never changes. This is the same shape used by .NET’s `IComparer<T>` (interchangeable sort algorithms passed into `List<T>.Sort`) and by dependency injection in general, where the “strategy” being swapped is often an entire service implementation selected at startup rather than per call.
