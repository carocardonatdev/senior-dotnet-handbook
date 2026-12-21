---
title: When should you NOT apply SOLID strictly?
level: senior
summary: When the code is genuinely stable and unlikely to change, in throwaway/prototype code, and when a variability point is purely speculative rather than evidenced.
tags: [solid, trade-offs, pragmatism]
related: [solid/solid-over-engineering-tradeoffs, solid/solid-vs-yagni-and-kiss]
---

SOLID is a set of heuristics for managing the cost of *change*, not an absolute standard of code quality — it should be applied where change is expected or already evidenced, and relaxed where it isn’t:

- **Prototype or throwaway code** (a spike to validate an idea, a one-off migration script) — investing in abstractions for code that will be deleted or rewritten within weeks is pure sunk cost.
- **Genuinely stable, low-variability code** — a class implementing a fixed mathematical formula or a well-established standard (e.g. a CRC32 checksum) has no realistic “second implementation” to abstract toward; wrapping it behind an interface “for testability” when it has no external dependencies to fake adds ceremony with no payoff.
- **When the abstraction cost is paid by many and the benefit is speculative** — introducing an interface used by a single implementation across a large codebase, purely on the chance a second implementation might appear, means every reader pays the indirection tax today for a benefit that may never materialize.
- **Small, short-lived internal tools** where the team maintaining it is also the team using it, and the cost of a future rewrite is well understood and acceptable.

The senior judgment call isn’t “SOLID vs. not SOLID” — it’s recognizing that **evidence of variability** (a second real case, an actual reason to change already showing up) is the signal that justifies the abstraction’s cost, not the mere possibility of future variability.

## Where and how is this used in practice?

```csharp
// Over-applying DIP for a stable, dependency-free calculation:
public interface ITaxRateCalculator { decimal CalculateRate(decimal amount); }
public class StandardTaxRateCalculator : ITaxRateCalculator
{
    public decimal CalculateRate(decimal amount) => amount * 0.08m;
}

// Right-sized: this calculation has no external dependency to abstract, and no
// second tax jurisdiction is planned — a plain static method is honest about that.
public static class TaxRateCalculator
{
    public static decimal CalculateRate(decimal amount) => amount * 0.08m;
}
```

If a second tax jurisdiction becomes a real requirement, extracting an interface at that point is a small, mechanical refactor — deferring the abstraction until there’s real evidence for it is almost always cheaper than carrying it speculatively from day one.
