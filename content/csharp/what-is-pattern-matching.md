---
title: What is pattern matching?
level: junior
summary: Pattern matching lets you test a value against a shape (a type, a constant, a set of property values, a range) and extract data from it in one expression, replacing chains of type checks and casts or nested if statements.
tags: [csharp, pattern-matching]
related: [csharp/is-vs-as-vs-explicit-casting]
---

Pattern matching is a language feature (expanded significantly from C# 7 through C# 11+) that lets you test whether a value matches a particular **shape** — a type, a specific constant, a range, a set of property values, a positional deconstruction — and, when it matches, bind parts of it to new variables, all in one concise expression. It replaces what used to require a chain of `is`/cast/`if` checks or nested `switch` statements on a single property.

Common pattern forms:

- **Type pattern** — `obj is Circle c`, tests the type and binds a variable in one step.
- **Constant pattern** — `x is 5`, `status is "Active"`.
- **Relational pattern** — `age is >= 18`.
- **Property pattern** — `order is { Status: OrderStatus.Paid, Total: > 100 }`, matches based on property values without needing a chain of `&&` conditions.
- **Positional pattern** (with deconstruction) — `point is (0, 0)`.
- **Logical combinators** — `is Circle or Square`, `is > 0 and < 100`, `is not null`.
- **`switch` expressions** — combine many patterns into one exhaustive, value-producing expression rather than a statement full of `break`s.

## Where and how is this used in practice?

```csharp
public record Order(OrderStatus Status, decimal Total, string CustomerTier);

// Property pattern — matches without a chain of separate && checks.
static bool IsHighValuePaidOrder(Order order) =>
    order is { Status: OrderStatus.Paid, Total: > 1000 };

// switch expression combining type, constant, and property patterns into one exhaustive expression.
static decimal CalculateShipping(Order order) => order switch
{
    { CustomerTier: "VIP" } => 0m,
    { Total: > 500 } => 0m,
    { Total: > 100 } => 5.99m,
    _ => 12.99m,
};

// Type pattern with binding, replacing an is-then-cast chain.
object shape = new Circle(Radius: 5);
if (shape is Circle { Radius: > 0 } c)
    Console.WriteLine($"Valid circle, radius {c.Radius}");
```

`CalculateShipping` shows the practical payoff most clearly: what would otherwise be a chain of `if/else if` statements checking `order.CustomerTier`, then `order.Total` in two different ranges, becomes one exhaustive, readable expression that the compiler can check for missing cases (with `_` as the required fallback) — pattern matching turns conditional logic that’s spread across statements into a single, declarative expression.
