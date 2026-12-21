---
title: Why does SOLID help with code maintainability?
level: junior
summary: Each principle reduces a specific kind of coupling or fragility, so changes stay local, testing gets easier, and the codebase tolerates growth better over time.
tags: [solid, maintainability]
related: [solid/what-is-solid, solid/code-smell-and-solid]
---

SOLID helps maintainability because each principle attacks a specific way that code becomes fragile or hard to change as a system grows:

- **SRP** keeps a change to one concern from requiring edits to unrelated logic bundled in the same class — changes stay small and localized.
- **OCP** lets new behavior be added by writing new code instead of editing existing, working code — reducing the risk of regressions in already-tested paths.
- **LSP** keeps polymorphism trustworthy — code written against a base type keeps working correctly as new subtypes are introduced, instead of needing type-checks sprinkled everywhere.
- **ISP** keeps consumers decoupled from capabilities they don’t use, so unrelated interface changes don’t ripple into code that never called those methods.
- **DIP** keeps business logic independent of specific technologies, making it possible to test in isolation and to swap infrastructure (a database, an external API) without rewriting core logic.

Together, they reduce **coupling** (how much one part of the code depends on the internals of another) and increase **cohesion** (how focused each part is) — the two properties most directly correlated with how expensive a codebase is to change safely.

## Where and how is this used in practice?

Teams feel the payoff most concretely in code review and testing:

```csharp
// SOLID-aligned: PricingEngine only depends on an abstraction, is easy to unit test,
// and adding a new pricing rule doesn't touch this class.
public class PricingEngine
{
    private readonly IEnumerable<IPricingRule> _rules;
    public PricingEngine(IEnumerable<IPricingRule> rules) => _rules = rules;

    public decimal CalculatePrice(Order order) =>
        _rules.Aggregate(order.BasePrice, (price, rule) => rule.Apply(price, order));
}
```

A test for `PricingEngine` can pass in fake `IPricingRule` implementations with no database, no network calls, and no need to touch unrelated pricing logic — and a Black Friday promotion ships as a new `IPricingRule` implementation, not a risky edit to a method everyone else’s pricing already depends on. That’s the maintainability payoff made concrete: smaller diffs, safer changes, faster reviews.
