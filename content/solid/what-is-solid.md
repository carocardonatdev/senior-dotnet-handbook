---
title: What does the SOLID acronym stand for, and why does it exist?
level: junior
summary: Five object-oriented design principles — SRP, OCP, LSP, ISP, DIP — aimed at code that's easier to change, test, and extend without breaking.
tags: [solid, design-principles]
related: [solid/single-responsibility-principle, solid/solid-and-maintainability]
---

SOLID is an acronym for five object-oriented design principles, popularized by Robert C. Martin:

- **S** — Single Responsibility Principle: a class should have one reason to change.
- **O** — Open/Closed Principle: open for extension, closed for modification.
- **L** — Liskov Substitution Principle: subtypes must be substitutable for their base types.
- **I** — Interface Segregation Principle: don’t force clients to depend on methods they don’t use.
- **D** — Dependency Inversion Principle: depend on abstractions, not concrete implementations.

They exist because early object-oriented code tends to rot in predictable ways: classes that grow to do too much, changes that ripple across unrelated features, and modules that are hard to test because they’re tightly wired to their dependencies. SOLID names those failure modes and gives a rule of thumb for avoiding each one.

## Where and how is this used in practice?

SOLID isn’t a checklist to apply mechanically to every class — it’s a set of warning signs used during code review and refactoring. A common trigger is a pull request that touches a class for a reason unrelated to its original purpose:

```csharp
// Before: OrderService handles orders AND emails AND logging — three reasons to change.
public class OrderService
{
    public void PlaceOrder(Order order)
    {
        // ... order logic ...
        SmtpClient.Send(order.CustomerEmail, "Order placed");
        File.AppendAllText("log.txt", $"Order {order.Id} placed");
    }
}
```

Recognizing that `OrderService` mixes order logic, notification, and logging is exactly SOLID (specifically SRP) at work — the fix is to extract `INotifier` and `ILogger` collaborators so each class has a single, focused responsibility. Teams use SOLID vocabulary like this daily to explain *why* a design change is worth making, not just that it “feels messy.”
