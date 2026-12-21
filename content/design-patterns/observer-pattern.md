---
title: What is the Observer pattern?
level: junior
summary: Observer defines a one-to-many dependency where a subject notifies all registered observers automatically whenever its state changes, decoupling the thing that changes from the things that react to it.
tags: [design-patterns, behavioral, observer]
related: [design-patterns/strategy-pattern, design-patterns/design-pattern-categories]
---

Observer is a **behavioral pattern** that defines a one-to-many relationship between a **subject** (the object whose state changes) and any number of **observers** (objects that need to react to that change). The subject exposes a way to subscribe/unsubscribe, and notifies every current observer automatically when relevant state changes — without needing to know anything about what each observer actually does with that notification.

This decouples the subject from its observers: the subject only depends on a small subscription/notification interface, not on the concrete classes reacting to it. New reactions to a state change are added by registering a new observer, not by modifying the subject — which also makes Observer a common way to satisfy the Open/Closed Principle for “who reacts when X happens.”

## Where and how is this used in practice?

```csharp
public interface IOrderObserver
{
    void OnOrderPlaced(Order order);
}

public class Order
{
    private readonly List<IOrderObserver> _observers = new();
    public void Subscribe(IOrderObserver observer) => _observers.Add(observer);

    public void Place()
    {
        // ... order placement logic ...
        foreach (var observer in _observers)
            observer.OnOrderPlaced(this); // Notify every registered observer.
    }
}

public class EmailReceiptSender : IOrderObserver
{
    public void OnOrderPlaced(Order order) => Console.WriteLine($"Emailing receipt for {order}");
}

public class InventoryUpdater : IOrderObserver
{
    public void OnOrderPlaced(Order order) => Console.WriteLine($"Decrementing stock for {order}");
}

var order = new Order();
order.Subscribe(new EmailReceiptSender());
order.Subscribe(new InventoryUpdater());
order.Place(); // Both observers react — Order never mentions either concrete class.
```

C#‘s built-in `event` keyword is a language-level implementation of this exact pattern — any number of handlers can subscribe to an event without the publisher knowing who they are. The same idea scales up to pub/sub messaging systems (a message queue notifying multiple downstream services of an event) — the mechanism is identical, just distributed across processes instead of objects in memory.
