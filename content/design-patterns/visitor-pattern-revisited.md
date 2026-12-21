---
title: What is the Visitor pattern (revisited with more nuance)?
level: mid
summary: Visitor separates an algorithm from the object structure it operates on using double dispatch, letting you add new operations over a fixed set of types without modifying those types — at the cost of making new types expensive to add.
tags: [design-patterns, behavioral, visitor]
related: [oop/visitor-pattern, design-patterns/composite-pattern]
---

Visitor is a **behavioral pattern** that lets you define a new operation over a set of related types **without modifying those types**, by moving the operation’s logic into a separate “visitor” class and using **double dispatch** to route each element to the right piece of visitor logic for its concrete type.

The mechanism is what makes Visitor distinct from a simple type check: each element in the structure implements an `Accept(IVisitor visitor)` method that calls `visitor.Visit(this)` — since `this` is statically typed as the concrete class inside that method, the compiler resolves the correct overload of `Visit` at compile time, without any `if (x is Circle)` / `switch` type-testing anywhere. That’s “double dispatch”: which method runs depends on *both* the concrete element type and the concrete visitor type.

**The trade-off Visitor makes explicit** — and this is the nuance beyond the basic definition — is that it inverts which side is easy to extend, relative to normal polymorphism:

- **Adding a new operation** (a new visitor) is easy — write one new class, touch nothing existing.
- **Adding a new element type** is hard — every existing visitor needs a new `Visit` overload added, because the visitor interface itself must change.

This makes Visitor a good fit exactly when the object structure (the set of types) is stable and operations over it grow over time — the opposite situation from most polymorphic designs, where new subclasses are expected to be added freely.

## Where and how is this used in practice?

```csharp
public interface IShapeVisitor
{
    void Visit(Circle circle);
    void Visit(Square square);
}

public interface IShape { void Accept(IShapeVisitor visitor); }

public class Circle : IShape
{
    public double Radius { get; init; }
    public void Accept(IShapeVisitor visitor) => visitor.Visit(this); // Double dispatch.
}
public class Square : IShape
{
    public double Side { get; init; }
    public void Accept(IShapeVisitor visitor) => visitor.Visit(this);
}

// A new OPERATION — no existing Shape class was touched to add this.
public class AreaVisitor : IShapeVisitor
{
    public double TotalArea;
    public void Visit(Circle circle) => TotalArea += Math.PI * circle.Radius * circle.Radius;
    public void Visit(Square square) => TotalArea += square.Side * square.Side;
}
```

A C# `switch` expression on a type pattern (`shape switch { Circle c => ..., Square s => ... }`) achieves the same result with far less ceremony when the operation is defined in one place and the type set is small — which is why in modern C# codebases, full Visitor is usually reserved for larger, plugin-like systems (compilers walking an AST, serializers) where operations are added independently across different files/assemblies and a `switch` isn’t a realistic option.
