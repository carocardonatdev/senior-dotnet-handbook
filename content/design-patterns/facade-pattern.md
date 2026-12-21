---
title: What is the Facade pattern?
level: junior
summary: Facade provides one simplified, higher-level interface in front of a complex subsystem of many classes, so most callers can interact with a single entry point instead of learning the whole subsystem.
tags: [design-patterns, structural, facade]
related: [design-patterns/adapter-pattern, design-patterns/decorator-pattern]
---

Facade is a **structural pattern** that puts one simple, higher-level interface in front of a complex subsystem made up of many interacting classes. Callers that only need the common-case behavior talk to the facade; the subsystem’s individual classes, their initialization order, and their interactions stay hidden behind it. Callers with unusual needs can still reach past the facade to the subsystem classes directly — the facade doesn’t remove access, it just removes the *requirement* to understand everything to do the common thing.

Unlike Adapter (which translates one interface into another that a caller already expects), Facade doesn’t translate — it **simplifies**, by picking the common path through several classes and exposing it as one method call.

## Where and how is this used in practice?

```csharp
// The subsystem: several classes that must be coordinated correctly, in the right order,
// to place an order — validation, pricing, inventory, payment, notification.
public class OrderValidator { public void Validate(Order order) { /* ... */ } }
public class PricingEngine { public decimal CalculateTotal(Order order) => 0m; }
public class InventoryService { public void Reserve(Order order) { /* ... */ } }
public class PaymentProcessor { public void Charge(Order order, decimal amount) { /* ... */ } }
public class NotificationService { public void NotifyPlaced(Order order) { /* ... */ } }

// Facade: one entry point for the common case — "place an order."
public class OrderFacade
{
    private readonly OrderValidator _validator = new();
    private readonly PricingEngine _pricing = new();
    private readonly InventoryService _inventory = new();
    private readonly PaymentProcessor _payment = new();
    private readonly NotificationService _notifier = new();

    public void PlaceOrder(Order order)
    {
        _validator.Validate(order);
        var total = _pricing.CalculateTotal(order);
        _inventory.Reserve(order);
        _payment.Charge(order, total);
        _notifier.NotifyPlaced(order);
    }
}

// Most callers only need this:
new OrderFacade().PlaceOrder(order);
```

Callers that just want to place an order never need to learn the correct sequencing of five subsystem classes, or that pricing must happen before charging — the facade encodes that knowledge once. This is the same role played by a `HttpClient` wrapper class in many applications: the raw `HttpClient`/`HttpRequestMessage`/serialization API is still there for edge cases, but most call sites just use the simplified facade method.
