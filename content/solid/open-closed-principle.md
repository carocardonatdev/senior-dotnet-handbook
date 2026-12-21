---
title: What is the Open/Closed Principle (OCP)?
level: junior
summary: Software entities should be open for extension but closed for modification — add new behavior without editing tested, working code.
tags: [solid, ocp]
related: [solid/open-for-extension-closed-for-modification, solid/identifying-ocp-violations]
---

The Open/Closed Principle states that software entities (classes, modules, functions) should be **open for extension, but closed for modification**: you should be able to add new behavior without changing existing, already-tested source code.

In practice this is achieved through abstraction — polymorphism, interfaces, or composition — so that new behavior is added by writing new code (a new class implementing an interface) rather than editing an existing class’s internals. This matters because every edit to working code risks reintroducing bugs it already didn’t have.

## Where and how is this used in practice?

A classic OCP violation is a method with a growing `switch`/`if` chain over a type, edited every time a new case is added:

```csharp
// Violates OCP: adding a new shape means editing this method again.
public decimal CalculateArea(object shape) => shape switch
{
    Circle c => Math.PI * c.Radius * c.Radius,
    Rectangle r => r.Width * r.Height,
    _ => throw new NotSupportedException(),
};

// Follows OCP: new shapes extend the system without touching existing code.
public interface IShape { decimal Area(); }
public class Circle : IShape
{
    public decimal Radius { get; init; }
    public decimal Area() => (decimal)Math.PI * Radius * Radius;
}
public class Rectangle : IShape
{
    public decimal Width { get; init; }
    public decimal Height { get; init; }
    public decimal Area() => Width * Height;
}
```

With `IShape`, adding `Triangle` means writing a new class — `CalculateArea`’s caller just calls `shape.Area()` and never changes. This is the same pattern behind plugin systems, payment gateway integrations, and strategy-based pricing engines: the core stays untouched while new implementations plug in.
