---
title: What is the Strategy pattern, and how does it help satisfy OCP?
level: mid
summary: Strategy encapsulates interchangeable algorithms behind a common interface, so new behavior is added as a new class instead of editing existing conditional logic.
tags: [solid, ocp, design-patterns]
related: [solid/open-closed-principle, solid/ocp-and-factory-pattern]
---

The Strategy pattern defines a family of interchangeable algorithms behind a common interface, and lets the algorithm used by a class be selected — and swapped — at runtime, typically by injecting the chosen strategy through a constructor or method parameter.

It’s one of the most direct implementations of OCP: instead of a class containing conditional logic that branches on which algorithm to run (which must be edited every time a new algorithm is needed), the class depends only on the strategy interface. Adding a new algorithm means writing a new class that implements the interface — the class using the strategy is never modified.

## Where and how is this used in practice?

```csharp
public interface IPricingStrategy
{
    decimal CalculatePrice(Order order);
}

public class StandardPricing : IPricingStrategy
{
    public decimal CalculatePrice(Order order) => order.Items.Sum(i => i.Price * i.Quantity);
}

public class LoyaltyMemberPricing : IPricingStrategy
{
    public decimal CalculatePrice(Order order) =>
        order.Items.Sum(i => i.Price * i.Quantity) * 0.9m;
}

public class Checkout
{
    private readonly IPricingStrategy _pricingStrategy;
    public Checkout(IPricingStrategy pricingStrategy) => _pricingStrategy = pricingStrategy;
    public decimal GetTotal(Order order) => _pricingStrategy.CalculatePrice(order);
}
```

Introducing a “seasonal promotion” pricing rule means writing `SeasonalPromotionPricing : IPricingStrategy` and injecting it wherever needed — `Checkout` never changes. This is exactly the same shape as OCP’s shape-area example, just with a name attached: Strategy is what people usually mean when they say “use polymorphism to satisfy OCP.”
