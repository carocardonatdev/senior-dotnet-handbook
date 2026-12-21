---
title: When is a design pattern the wrong solution, even if it "technically fits"?
level: senior
summary: A pattern being structurally applicable doesn't mean it's warranted — the real question is whether the flexibility it buys is worth its added indirection, given how likely that flexibility is to actually be exercised.
tags: [design-patterns, over-engineering, judgment]
related: [design-patterns/evaluating-pattern-over-or-under-use, design-patterns/avoiding-resume-driven-pattern-misuse]
---

Almost any pattern can be made to “technically fit” a piece of code — there’s usually *some* interface you could extract, *some* factory you could introduce. “Technically fits” is a low bar; the real question a senior engineer asks is: **does the flexibility this pattern buys get exercised, or does it just sit there as unused ceremony that every future reader now has to pay the cost of navigating?**

Concrete signals a pattern is the wrong call despite fitting structurally:

- **Speculative variability.** Strategy is justified when multiple algorithms genuinely exist or are clearly coming; introducing it for “just in case we need a second implementation someday” pays the interface-and-indirection cost today for a benefit that may never arrive.
- **The problem is already simple.** A five-line `if/else` doesn’t need Chain of Responsibility; a class with one implementation and one caller doesn’t need a Factory Method — the pattern adds a file, an interface, and a layer of navigation for zero present benefit.
- **The team pays the readability cost more than they gain the flexibility benefit.** A junior engineer tracing a bug through four Decorator layers when the concern could’ve been three sequential lines in one method is a net loss, even though the code is more “extensible” on paper.
- **The pattern optimizes for a change that’s unlikely, at the cost of a change that’s likely.** Abstracting heavily for “swap the database someday” when that never happens, while making the actually-frequent change (adding a new field) harder because it now has to thread through three layers of abstraction.

## Where and how is this used in practice?

```csharp
// "Technically fits" Strategy — but there is exactly one tax calculation in the entire
// codebase, no plan to add a second, and no configuration driving a choice between them.
public interface ITaxStrategy { decimal Calculate(decimal amount); }
public class UsSalesTax : ITaxStrategy { public decimal Calculate(decimal amount) => amount * 0.08m; }
public class TaxCalculator
{
    private readonly ITaxStrategy _strategy;
    public TaxCalculator(ITaxStrategy strategy) => _strategy = strategy;
    public decimal Calculate(decimal amount) => _strategy.Calculate(amount);
}

// Simpler, equally correct, and honest about the current reality:
public class TaxCalculator
{
    public decimal Calculate(decimal amount) => amount * 0.08m;
}
```

The second version isn’t “less senior” — recognizing that the interface, the strategy class, and the constructor injection are all pure overhead when there’s only ever been one tax rule *is* the senior judgment call. The pattern gets reintroduced the moment a second tax jurisdiction actually shows up — at that point the refactor is cheap and well-motivated, rather than speculative.
