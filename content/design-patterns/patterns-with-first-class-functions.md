---
title: How do design patterns show up differently in a language with first-class functions (lambdas/delegates) vs. classic GoF C++/Java-era design?
level: senior
summary: Many GoF patterns exist to work around the lack of a way to pass behavior as a value — with delegates and lambdas, that ceremony (an interface plus a class per variant) often collapses to a single method parameter.
tags: [design-patterns, functional-programming, csharp]
related: [design-patterns/strategy-and-higher-order-functions, design-patterns/command-pattern]
---

The original 1994 GoF catalog was written against C++ and early Java, languages without a first-class way to pass “a piece of behavior” as a value — the only way to parameterize an algorithm was to wrap that behavior in an object implementing an interface. A large share of the 23 patterns are, at their core, workarounds for that missing language feature: define an interface with one method, write a class per variant, instantiate and pass an object where you really just wanted to pass a function.

C# has had delegates since 1.0 and lambdas since C# 3 — first-class functions are a language feature, not something that has to be built out of objects. That collapses several “interface-plus-class-per-variant” patterns down to a parameter:

- **Strategy** → a `Func<T, TResult>` parameter instead of an `IStrategy` interface and one class per algorithm.
- **Command** → an `Action` (plus, for undo, a paired `Action` for the reverse) instead of an `ICommand` interface and one class per command.
- **Template Method**’s customizable steps → optional delegate parameters with default implementations, instead of `virtual`/`abstract` methods requiring a subclass.
- **Observer** → C#‘s `event` keyword (itself sugar over delegates) instead of a hand-rolled `IObserver` interface and a list of subscriber objects.

**What survives unchanged** is *intent* and *structure at the collaboration level* — Visitor’s double dispatch, Composite’s recursive tree traversal, and Decorator’s stacking still require real classes, because they’re about object *identity* and *composition*, not just parameterizing one call. The lesson isn’t “GoF is obsolete in C#” — it’s that the *pattern’s problem* is still real, but the *implementation ceremony* the original book prescribed is often no longer the cheapest way to solve it in a language with functions as values.

## Where and how is this used in practice?

```csharp
// Classic GoF-style Strategy: interface + one class per algorithm.
public interface IDiscountStrategy { decimal Apply(decimal subtotal); }
public class PercentageDiscount : IDiscountStrategy
{
    private readonly decimal _pct;
    public PercentageDiscount(decimal pct) => _pct = pct;
    public decimal Apply(decimal subtotal) => subtotal * (1 - _pct);
}
var calc = new PriceCalculator(new PercentageDiscount(0.1m));

// Same intent, using a first-class function — no interface, no class, no `new`.
public class PriceCalculator
{
    private readonly Func<decimal, decimal> _discount;
    public PriceCalculator(Func<decimal, decimal> discount) => _discount = discount;
    public decimal CalculateTotal(decimal subtotal) => _discount(subtotal);
}
var calc = new PriceCalculator(subtotal => subtotal * 0.9m);
```

Both versions satisfy the same design goal — the discount logic varies independently from `PriceCalculator` — but the second has no interface to navigate and no class to instantiate, which is why idiomatic modern C# tends to reach for `Func`/`Action` first, and only promotes a lambda to a full interface-and-class Strategy when the “algorithm” genuinely needs more than one method or carries meaningful state of its own.
