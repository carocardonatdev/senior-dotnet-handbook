---
title: How do the five SOLID principles relate to each other (not as isolated rules)?
level: mid
summary: SRP creates the focused units that OCP extends, LSP keeps trustworthy, ISP narrows for consumers, and DIP decouples from — each principle sets up the next.
tags: [solid, design-principles]
related: [solid/what-is-solid, solid/solid-and-maintainability]
---

The five principles aren’t independent checkboxes — applying one well tends to set up the conditions for applying the next, and violating one often causes violations of the others:

- **SRP first** produces small, focused classes — the basic unit everything else operates on. You can’t meaningfully apply OCP or ISP to a class doing five unrelated things; you’d just be extending or segregating a muddle.
- **OCP builds on SRP** by extending those focused units through new implementations rather than edits — but OCP’s abstraction (an interface with multiple implementations) only works reliably if…
- **LSP holds**, because OCP’s whole premise (callers work with any implementation interchangeably) collapses if a new implementation isn’t actually substitutable for the ones already in use. LSP is what makes OCP’s polymorphism trustworthy rather than a source of subtle bugs.
- **ISP shapes the interfaces** that OCP and LSP operate on — a fat interface makes it harder to write a substitutable implementation (more surface area to get right) and forces consumers to depend on more than the specific extension point they need.
- **DIP ties it together at the architecture level** — high-level modules depend on the abstractions that ISP kept narrow, that LSP keeps trustworthy, and that OCP extends, instead of depending on low-level details directly. DIP is, in a sense, “apply SRP/OCP/ISP/LSP’s benefits at the boundary between architectural layers, not just within a single class.”

## Where and how is this used in practice?

```csharp
// SRP: PricingEngine has one responsibility.
public class PricingEngine
{
    private readonly IPricingRule _rule; // DIP: depends on an abstraction
    public PricingEngine(IPricingRule rule) => _rule = rule;
    public decimal Price(Order order) => _rule.Apply(order); // OCP: new rules = new classes
}

// ISP: IPricingRule is narrow — one method, one purpose — easy to implement correctly.
public interface IPricingRule { decimal Apply(Order order); }

// LSP: every implementation must honor the same contract (never negative, never throws
// for a valid Order) so PricingEngine can trust ANY IPricingRule interchangeably.
public class StandardPricingRule : IPricingRule
{
    public decimal Apply(Order order) => order.Items.Sum(i => i.Price * i.Quantity);
}
```

Weakening any one principle here degrades the others: if `PricingEngine` had five responsibilities (SRP violation), OCP’s “add a new rule as a new class” wouldn’t cleanly apply; if `IPricingRule` were fat (ISP violation), writing a correct, substitutable implementation (LSP) would get harder; and if `PricingEngine` depended on `StandardPricingRule` directly instead of `IPricingRule` (DIP violation), OCP’s extensibility would disappear entirely. They reinforce each other by design.
