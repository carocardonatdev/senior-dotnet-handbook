---
title: What is the Single Responsibility Principle (SRP)?
level: mid
summary: A class should have exactly one reason to change — one clear responsibility, not several unrelated concerns bundled together.
tags: [solid, design-principles]
related: [oop/open-closed-principle, oop/liskov-substitution-principle, oop/interface-segregation-principle, oop/dependency-inversion-principle, oop/coupling-and-cohesion]
---

The Single Responsibility Principle (the “S” in SOLID) states that a class should have only one reason to change — it should own exactly one responsibility, rather than bundling several unrelated concerns that each might need to evolve independently. “Responsibility” here means an axis of change tied to a specific actor or concern, not literally “one method.”

```csharp
// Violates SRP: three unrelated reasons to change (business rules, persistence, formatting)
public class Invoice
{
    public decimal CalculateTotal() => /* ... */ 0m;
    public void SaveToDatabase() => /* ... */ ;
    public string GenerateHtmlReport() => /* ... */ "";
}
```

`CalculateTotal` changes when pricing rules change, `SaveToDatabase` changes when the persistence technology changes, and `GenerateHtmlReport` changes when the report layout changes — three independent reasons for the same class to be modified, which means changes to one concern risk breaking or requiring retesting of the others.

## Where and how is this used in practice?

Splitting by responsibility yields smaller, more stable and more testable classes:

```csharp
public class Invoice
{
    public decimal CalculateTotal() => /* ... */ 0m;
}

public class InvoiceRepository
{
    public void Save(Invoice invoice) => /* ... */ ;
}

public class InvoiceHtmlReportGenerator
{
    public string Generate(Invoice invoice) => /* ... */ "";
}
```

Now a change to how invoices are persisted (switching databases) touches only `InvoiceRepository`, and a change to report styling touches only `InvoiceHtmlReportGenerator` — the core `Invoice` business logic is untouched by either. This is also what keeps unit tests focused: testing `CalculateTotal` no longer requires a database or an HTML renderer to be involved at all.
