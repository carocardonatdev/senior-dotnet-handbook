---
title: What is the Liskov Substitution Principle (LSP)?
level: mid
summary: Subtypes must be usable anywhere their base type is expected, without breaking the caller's expectations.
tags: [solid, inheritance, design-principles]
related: [oop/single-responsibility-principle, oop/open-closed-principle, oop/interface-segregation-principle, oop/dependency-inversion-principle]
---

The Liskov Substitution Principle (the “L” in SOLID) states that objects of a subtype must be substitutable for objects of their base type without altering the correctness of the program. In practice: a subclass should honor the *behavioral contract* of its base class, not just its method signatures — it shouldn’t strengthen preconditions, weaken postconditions, or throw new exceptions the caller wasn’t expecting.

The classic violation is the “Rectangle/Square” problem:

```csharp
public class Rectangle
{
    public virtual double Width { get; set; }
    public virtual double Height { get; set; }
    public double Area => Width * Height;
}

public class Square : Rectangle
{
    public override double Width { get => base.Width; set { base.Width = value; base.Height = value; } }
    public override double Height { get => base.Height; set { base.Width = value; base.Height = value; } }
}

void Resize(Rectangle r) { r.Width = 5; r.Height = 10; Debug.Assert(r.Area == 50); }
Resize(new Square(0, 0));   // fails: Area is 100, not 50 — Square breaks Rectangle's contract
```

`Square` is a valid mathematical specialization of `Rectangle`, but it violates the *behavioral* contract callers of `Rectangle` rely on (setting `Width` doesn’t affect `Height`) — that’s exactly what LSP flags as a design problem.

## Where and how is this used in practice?

LSP violations often show up as a subclass throwing `NotSupportedException` for a method its base type promised:

```csharp
public class ReadOnlyList<T> : IList<T>
{
    public void Add(T item) => throw new NotSupportedException();   // breaks the IList<T> contract
}
```

Any code that generically works with `IList<T>` and calls `Add` will crash on a `ReadOnlyList<T>`, even though it compiles fine. The LSP-respecting fix is to model the real capability with a narrower interface (e.g. `IReadOnlyList<T>`) instead of implementing a richer one you can’t fully honor — which is also why .NET itself ships separate `IReadOnlyList<T>` and `IList<T>` interfaces.
