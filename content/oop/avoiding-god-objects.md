---
title: How would you avoid a "God Object"?
level: senior
summary: A class that knows and does too much, becoming a single point of coupling for the whole system — avoided by splitting along responsibilities.
tags: [design-principles, architecture]
related: [oop/single-responsibility-principle, oop/coupling-and-cohesion]
---

A “God Object” is a class that has accumulated far too many responsibilities — it knows about large parts of the system, coordinates many unrelated operations, and ends up depended on by almost everything else. It’s the natural end state of repeatedly choosing the path of least resistance (“I’ll just add this method to the existing manager class”) instead of introducing a new, appropriately scoped class each time a genuinely new responsibility appears.

```csharp
// God Object: knows about orders, payments, emails, inventory, reporting...
public class ApplicationManager
{
    public void CreateOrder(...) { }
    public void ProcessPayment(...) { }
    public void SendConfirmationEmail(...) { }
    public void UpdateInventory(...) { }
    public void GenerateSalesReport(...) { }
    // hundreds more methods, dozens of dependencies, changed by every team
}
```

Every unrelated feature touches this one class, so it becomes both a merge-conflict magnet and effectively untestable in isolation — testing `ProcessPayment` still requires setting up everything `ApplicationManager` depends on for its unrelated responsibilities.

## Where and how is this used in practice?

The fix is applying the Single Responsibility Principle relentlessly at the point a class starts picking up an unrelated concern, splitting by responsibility and wiring the pieces together through composition instead of one shared class:

```csharp
public class OrderService { public void CreateOrder(...) { } }
public class PaymentService { public void ProcessPayment(...) { } }
public class EmailService { public void SendConfirmationEmail(...) { } }
public class InventoryService { public void UpdateInventory(...) { } }
public class SalesReportGenerator { public void Generate(...) { } }
```

Each service now has one reason to change, can be tested with only its own direct dependencies, and can be owned by a specific team without stepping on unrelated code. Catching this early — during code review, watching for classes that keep growing new, unrelated methods — is far cheaper than untangling a God Object after the fact, since by then most of the codebase depends on it.
