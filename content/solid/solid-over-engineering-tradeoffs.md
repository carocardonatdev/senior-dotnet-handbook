---
title: What trade-offs exist when applying SOLID too aggressively (over-engineering)?
level: mid
summary: Premature abstraction layers, interface explosion, and indirection that outpaces actual variability — added complexity that isn't earning its keep yet.
tags: [solid, over-engineering, trade-offs]
related: [solid/what-is-solid, solid/solid-and-maintainability]
---

SOLID principles are heuristics for managing change, not rules to maximize regardless of context — applied without judgment, they introduce real costs:

- **Premature abstraction** — introducing an interface for a dependency that has (and is ever likely to have) exactly one implementation adds a layer of indirection with no corresponding flexibility payoff; readers now have to jump through an interface to find the one class that actually does the work.
- **Interface/class explosion** — splitting responsibilities too finely (a class per method) can scatter a single conceptual operation across many tiny classes, making the overall flow harder to trace even though each individual piece looks “clean.”
- **Speculative generality** — building an OCP-friendly plugin architecture for a piece of logic that has never changed and has no known future variants is solving a problem that doesn’t exist yet, at the cost of real complexity today.
- **DIP applied to stable, unlikely-to-change dependencies** (e.g. wrapping `DateTime.Now` or a math utility behind an interface “just in case”) adds ceremony without a realistic swap scenario.

## Where and how is this used in practice?

```csharp
// Over-engineered: an interface, a factory, and a strategy for logic that has one
// implementation and no realistic second one on the horizon.
public interface ITaxCalculationStrategy { decimal Calculate(decimal amount); }
public interface ITaxCalculationStrategyFactory { ITaxCalculationStrategy Create(); }
public class StandardTaxCalculationStrategy : ITaxCalculationStrategy
{
    public decimal Calculate(decimal amount) => amount * 0.08m;
}

// Right-sized: a plain method, revisited if a second tax jurisdiction actually appears.
public class TaxCalculator
{
    public decimal Calculate(decimal amount) => amount * 0.08m;
}
```

The practical guideline teams use: apply SRP/OCP/DIP where there’s **evidence of change** (a second implementation is already needed, or the class already has multiple reasons to change today) rather than where change is merely conceivable. Refactoring toward an abstraction when a second real case shows up is cheap; carrying speculative abstractions for years, across an entire codebase, is not.
