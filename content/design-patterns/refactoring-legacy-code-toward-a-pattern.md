---
title: How would you refactor legacy code toward a pattern incrementally, without a big rewrite?
level: senior
summary: Introduce the target interface around the existing implementation first (so nothing breaks), get tests passing against that seam, then extract new implementations one at a time behind it — never a stop-the-world rewrite.
tags: [design-patterns, refactoring, legacy-code]
related: [design-patterns/when-a-pattern-is-the-wrong-solution, design-patterns/testing-decorator-and-chain-of-responsibility]
---

A big-bang rewrite toward a pattern is risky precisely because it changes structure and behavior at the same time, over a large surface area, with no working checkpoint until the very end. The incremental path separates those concerns into small, independently-shippable, always-green steps:

1. **Introduce the target interface around the existing code first, changing nothing about its behavior.** Wrap the current concrete implementation behind the new interface (Adapter-style), with the interface shaped around what the *pattern* needs, not necessarily what the legacy class already exposes. At this point, the system behaves identically — only a new seam exists.
2. **Get the calling code to depend on the interface, not the concrete class**, one call site at a time if needed. This is safe to do gradually because the interface currently has exactly one implementation — the old one — so nothing observable changes yet.
3. **Add characterization tests against the interface** before extracting anything further, if the legacy code lacks coverage — this is the checkpoint that makes every subsequent step verifiable.
4. **Extract the actual pattern structure behind the interface incrementally** — e.g., split one sprawling `if/else` into individual Strategy classes one branch at a time, keeping the seam green after each extraction, rather than rewriting the whole conditional in one commit.
5. **Delete the old code path only once every caller has moved to the new structure and both paths have run in parallel long enough to build confidence** — not as the first step.

## Where and how is this used in practice?

```csharp
// Step 0: legacy — one big method, no seam, hard to test any one branch in isolation.
public class DiscountCalculator
{
    public decimal Calculate(string customerType, decimal subtotal)
    {
        if (customerType == "vip") return subtotal * 0.8m;
        if (customerType == "loyal") return subtotal * 0.9m;
        return subtotal;
    }
}

// Step 1: wrap with the target interface — behavior IDENTICAL, seam now exists.
public interface IDiscountStrategy { decimal Apply(decimal subtotal); }
public class LegacyDiscountAdapter : IDiscountStrategy
{
    private readonly DiscountCalculator _legacy = new();
    private readonly string _customerType;
    public LegacyDiscountAdapter(string customerType) => _customerType = customerType;
    public decimal Apply(decimal subtotal) => _legacy.Calculate(_customerType, subtotal);
}

// Step 2-4 (later commits): extract one branch at a time into its own IDiscountStrategy,
// each extraction independently tested and shipped, until DiscountCalculator is unused
// and can finally be deleted.
```

This sequencing means every commit leaves the system in a working, deployable state — the pattern emerges gradually behind a stable seam instead of requiring a single large, high-risk PR that changes everything at once.
