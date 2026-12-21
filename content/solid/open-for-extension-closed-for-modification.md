---
title: What does "open for extension, closed for modification" mean?
level: junior
summary: The two halves of OCP: new behavior should be addable (open), without editing code that already works and is already tested (closed).
tags: [solid, ocp]
related: [solid/open-closed-principle, solid/identifying-ocp-violations]
---

The phrase has two halves, both about the same piece of code at the same time:

- **Open for extension** — new behavior can be added as the requirements grow. You are not stuck with only what the class currently does.
- **Closed for modification** — adding that new behavior doesn’t require editing the class’s existing, already-shipped source code.

The trick is that these sound contradictory (how do you add behavior without changing code?) until you separate the *stable* part from the *variable* part. The stable part is an abstraction (interface or base class) that callers depend on; the variable part is new implementations of that abstraction. The abstraction stays closed; new implementations are how you stay open.

## Where and how is this used in practice?

```csharp
// The abstraction is closed — it never needs to change to support a new discount type.
public interface IDiscountStrategy
{
    decimal Apply(decimal price);
}

public class NoDiscount : IDiscountStrategy
{
    public decimal Apply(decimal price) => price;
}

public class PercentageDiscount : IDiscountStrategy
{
    public decimal Percentage { get; init; }
    public decimal Apply(decimal price) => price * (1 - Percentage);
}

// The consumer depends only on the abstraction — open to any new strategy.
public class Checkout
{
    public decimal GetFinalPrice(decimal price, IDiscountStrategy discount) => discount.Apply(price);
}
```

When marketing asks for a “buy one get one free” promotion next quarter, you add a new `BogoDiscount : IDiscountStrategy` class. `Checkout` and `IDiscountStrategy` are untouched — the system was open to that extension without anyone needing to modify code that was already in production and already tested.
