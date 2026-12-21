---
title: How does SRP relate to cohesion and coupling?
level: mid
summary: SRP is a direct route to high cohesion (each class does one focused thing) and, as a side effect, lower coupling (fewer unrelated reasons for other code to depend on it).
tags: [solid, srp, coupling-cohesion]
related: [solid/single-responsibility-principle, solid/srp-refactoring-mixed-concerns]
---

**Cohesion** measures how closely the responsibilities within a single module belong together; **coupling** measures how much one module depends on the internals or behavior of another. Good design aims for high cohesion and low coupling — SRP is essentially a rule of thumb for achieving the first, which tends to produce the second as a byproduct.

A class following SRP is, by definition, highly cohesive: every method and field exists to serve the single responsibility the class owns, so there’s a strong, obvious relationship between all of its members. Because that class does one focused thing, other code only needs to depend on it for that one thing — it doesn’t accumulate incidental dependents who only care about an unrelated method that happens to live in the same class. Fewer, narrower reasons to depend on a class naturally lowers overall coupling in the system.

## Where and how is this used in practice?

```csharp
// Low cohesion: OrderManager bundles pricing, persistence, and PDF export — three
// unrelated concerns. Every consumer of ANY one of these becomes coupled to all three.
public class OrderManager
{
    public decimal CalculateTotal(Order order) { /* ... */ return 0m; }
    public void Save(Order order) { /* ... */ }
    public byte[] ExportPdf(Order order) { /* ... */ return []; }
}

// High cohesion via SRP: each class does one thing; consumers depend only on what they need.
public class OrderPricing { public decimal CalculateTotal(Order order) { /* ... */ return 0m; } }
public class OrderRepository { public void Save(Order order) { /* ... */ } }
public class OrderPdfExporter { public byte[] Export(Order order) { /* ... */ return []; } }
```

A checkout screen that only needs `OrderPricing` no longer has to reference (or be recompiled because of a change to) `OrderPdfExporter` — the coupling between “code that prices an order” and “code that exports a PDF” has been eliminated entirely, simply by making each class cohesive.
