---
title: What is Object-Oriented Programming?
level: junior
summary: A programming paradigm that models software as interacting objects, built on encapsulation, inheritance, polymorphism, and abstraction.
tags: [oop-fundamentals, paradigms]
related: [oop/class-vs-object, oop/encapsulation-vs-abstraction]
---

Object-Oriented Programming (OOP) is a paradigm that organizes code around **objects** — bundles of state (data) and behavior (methods) — instead of around a sequence of instructions acting on loose data, as in procedural programming.

It rests on four pillars:

- **Encapsulation** — hiding an object’s internal state behind a controlled interface.
- **Abstraction** — exposing only what’s relevant, hiding implementation complexity.
- **Inheritance** — deriving new types from existing ones to reuse and specialize behavior.
- **Polymorphism** — treating different types uniformly through a shared interface, letting each provide its own behavior.

The goal is to model a problem domain as a set of collaborating objects that mirror real-world (or domain) concepts, making large systems easier to reason about, extend, and maintain than a flat collection of functions operating on shared data.

## Where and how is this used in practice?

Most mainstream business software — from e-commerce platforms to banking systems — is built with OOP because domains naturally map to objects with identity and behavior:

```csharp
public class Order
{
    private readonly List<OrderLine> _lines = new();
    public OrderStatus Status { get; private set; } = OrderStatus.Draft;

    public void AddLine(Product product, int quantity)
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException("Cannot modify a submitted order.");
        _lines.Add(new OrderLine(product, quantity));
    }

    public void Submit() => Status = OrderStatus.Submitted;
}
```

`Order` encapsulates its lines and status, and enforces its own rules (you can’t add a line to a submitted order) instead of exposing raw data for external code to mutate however it wants. That self-contained responsibility is the core practical payoff of OOP: behavior lives next to the data it protects.
