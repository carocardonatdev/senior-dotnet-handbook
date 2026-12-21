---
title: What is the Single Responsibility Principle (SRP)?
level: junior
summary: A class should have one, and only one, reason to change — one job, one owner, one axis of change.
tags: [solid, srp]
related: [solid/reason-to-change, solid/srp-multiple-responsibilities]
---

The Single Responsibility Principle states that a class should have **one, and only one, reason to change**. “Responsibility” here means an axis of change driven by a specific actor or concern — not “does one thing” in a narrow, literal sense, but “answers to one stakeholder or one reason for being modified.”

A class that both calculates an invoice total and formats it as a PDF has two reasons to change: a change in tax rules, and a change in report layout. Those are independent concerns owned by different people (accounting vs. design), and coupling them in one class means a layout tweak risks breaking billing logic, and vice versa.

## Where and how is this used in practice?

```csharp
// Violates SRP: pricing logic and PDF rendering are two unrelated reasons to change.
public class Invoice
{
    public decimal CalculateTotal(IEnumerable<LineItem> items) =>
        items.Sum(i => i.Price * i.Quantity * (1 + i.TaxRate));

    public byte[] RenderAsPdf(IEnumerable<LineItem> items) { /* PDF layout code */ return []; }
}

// Follows SRP: each class owns one concern.
public class InvoiceCalculator
{
    public decimal CalculateTotal(IEnumerable<LineItem> items) =>
        items.Sum(i => i.Price * i.Quantity * (1 + i.TaxRate));
}

public class InvoicePdfRenderer
{
    public byte[] Render(Invoice invoice) { /* PDF layout code */ return []; }
}
```

Splitting responsibilities this way means a change to tax calculation only touches `InvoiceCalculator`, and a rebrand of the PDF template only touches `InvoicePdfRenderer` — each change is isolated, easier to review, and easier to unit test in isolation.
