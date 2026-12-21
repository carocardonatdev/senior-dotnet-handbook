---
title: How would you explain to a junior team why "more interfaces" doesn't always mean "better design" (related to ISP)?
level: senior
summary: ISP means splitting an interface that's actually forcing unrelated dependencies on unrelated consumers — not adding an interface to every class regardless of whether more than one implementation, or more than one caller, exists.
tags: [solid, isp, mentoring]
related: [solid/interface-segregation-principle, solid/interface-bloat-prevention]
---

A common junior misreading of ISP is “small interfaces are good, so every class should have an interface, and interfaces should be as granular as possible.” The principle actually says the opposite of “always add more” — it says “don’t force a consumer to depend on methods it doesn’t use,” which is a reason to **split an interface that’s already too wide**, not a mandate to fragment every class into many tiny interfaces regardless of whether that solves a real problem.

The explanation that tends to land with junior engineers:

- **An interface with one implementation and one consumer, split into three tiny interfaces, hasn’t reduced any coupling** — it’s added three extra files and three extra layers of indirection to navigate, for zero actual benefit, since there was no unused-methods problem to begin with.
- **ISP solves a specific, observable symptom**: a consumer that depends on (and has to fake, in tests) methods it never calls. If that symptom isn’t present, splitting the interface is cosmetic, not principled.
- **Every interface has a real cost**: an extra level of indirection for readers to follow, an extra file, an extra layer in the DI registration. That cost needs to be paid for by an actual benefit — testability, multiple implementations, or genuinely decoupling unrelated consumers.

## Where and how is this used in practice?

```csharp
// Junior over-application of ISP: this class has one implementation, one consumer,
// and every consumer uses every method — splitting it adds files, not value.
public interface IOrderIdGenerator { string Generate(); }
public interface IOrderTotalCalculator { decimal Calculate(Order order); }
public interface IOrderStamper { void StampCreatedDate(Order order); }
// ... all implemented by ONE class, ALL used together by the ONE caller that exists.

// Correct-sized: one cohesive interface, because nothing is forcing unused
// dependencies on anyone — there's no ISP problem here to solve yet.
public interface IOrderFactory
{
    Order Create(IEnumerable<OrderLine> lines);
}
```

The mentoring point: ask “what unused-dependency problem does this split actually fix?” before adding an interface boundary. If the honest answer is “none yet, but it might later,” that’s over-engineering territory, not ISP — ISP is a response to an observed coupling problem, not a default posture toward interface granularity.
