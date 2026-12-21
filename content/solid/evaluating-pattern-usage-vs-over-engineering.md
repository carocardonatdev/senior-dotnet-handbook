---
title: How would you evaluate whether a design pattern is being used to satisfy SOLID, or applied unnecessarily (over-engineering)?
level: senior
summary: Trace the pattern back to a specific principle it's supposed to satisfy and a specific, evidenced variability point — if neither exists, the pattern is decoration, not design.
tags: [solid, design-patterns, over-engineering, code-review]
related: [solid/solid-over-engineering-tradeoffs, solid/strategy-pattern-and-ocp]
---

A useful review question: for any design pattern in the code, ask **“which SOLID principle is this satisfying, and what specific variability point earns that?”** If a clear, concrete answer exists, the pattern is doing real work. If the honest answer is “it might be useful someday” or “this is just how you’re supposed to structure it,” it’s likely over-engineering wearing a pattern’s clothing.

Concrete evaluation checklist:

- **Count the real implementations.** A Strategy or Factory pattern with exactly one concrete implementation, and no second one on a realistic near-term roadmap, isn’t satisfying OCP yet — it’s paying OCP’s indirection cost with none of its benefit.
- **Check whether the abstraction’s shape is driven by actual variability, or guessed at.** An interface designed by imagining hypothetical future implementations often ends up with the wrong seams (missing a parameter a real second implementation would need, or including one no implementation actually varies on) — a sign it was speculative rather than evidence-driven.
- **Ask who benefits from the pattern.** If applying it reduces test friction, isolates a genuine external dependency, or has already prevented a modification to shared code once — that’s a concrete payoff. If nobody can point to a benefit realized so far, it’s speculative.
- **Look for patterns applied “because the book/interview prep said so”** rather than in response to the specific code’s actual pressures — e.g. a Singleton for a stateless helper class, an Observer pattern for an event that only ever has one subscriber, a Builder for a type with three constructor parameters.

## Where and how is this used in practice?

```csharp
// Pattern without a corresponding principle payoff: a Factory + Strategy for logic
// that has exactly one real implementation and no second one on any roadmap.
public interface IDiscountStrategy { decimal Apply(decimal price); }
public interface IDiscountStrategyFactory { IDiscountStrategy Create(); }
public class StandardDiscountStrategyFactory : IDiscountStrategyFactory
{
    public IDiscountStrategy Create() => new StandardDiscountStrategy();
}
public class StandardDiscountStrategy : IDiscountStrategy
{
    public decimal Apply(decimal price) => price * 0.95m;
}

// Right-sized until a second discount type is a real, evidenced requirement:
public class DiscountCalculator
{
    public decimal Apply(decimal price) => price * 0.95m;
}
```

In a design review, calling out “what’s the second implementation this Strategy pattern is meant to support?” and getting no concrete answer is usually enough to justify collapsing it back to a plain method — the pattern can always be reintroduced cheaply once a real second case shows up, the same trade-off covered by applying SOLID too aggressively in general.
