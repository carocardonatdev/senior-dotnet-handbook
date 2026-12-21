---
title: What is a "reason to change"?
level: junior
summary: The core unit SRP is built on: a distinct source of requirements — a stakeholder, actor, or concern — that can independently trigger a modification to a class.
tags: [solid, srp]
related: [solid/single-responsibility-principle, solid/srp-multiple-responsibilities]
---

A “reason to change” is a distinct source of requirements that can independently force a modification to a piece of code — typically tied to a specific actor, stakeholder, or business concern. It’s the unit the Single Responsibility Principle is defined in terms of: “one reason to change” doesn’t mean one method or one line of logic, it means one *origin* of change.

Two pieces of logic have separate reasons to change if they can be modified independently, driven by different people, for different purposes, at different times. If a change to one would never require touching the other, they belong to different responsibilities — and probably different classes.

## Where and how is this used in practice?

Asking “who would ask for this to change, and why?” is a practical test for spotting SRP violations during design or code review:

```csharp
public class Employee
{
    public decimal CalculatePay() { /* ... */ return 0m; }          // Reason: Finance/payroll rules change
    public void SaveToDatabase() { /* ... */ }                       // Reason: DBA changes schema/storage
    public string GenerateReport() { /* ... */ return ""; }          // Reason: Reporting team changes format
}
```

`CalculatePay`, `SaveToDatabase`, and `GenerateReport` each answer to a different stakeholder — payroll, the database team, and reporting. A change in tax law shouldn’t require touching persistence code, and a switch from SQL Server to PostgreSQL shouldn’t require touching pay calculation. Naming the reason to change for each method is exactly how you decide where the class boundaries should be drawn.
