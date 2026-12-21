---
title: What is the Prototype pattern?
level: mid
summary: Prototype creates new objects by cloning an existing, fully-configured instance rather than constructing from scratch — useful when construction is expensive or when an object's exact runtime type isn't known upfront.
tags: [design-patterns, creational, prototype]
related: [design-patterns/abstract-factory-pattern, design-patterns/builder-pattern]
---

Prototype is a **creational pattern** where new objects are created by **copying an existing instance** (the “prototype”) instead of instantiating a class and running its constructor logic from scratch. The object being copied exposes a `Clone()` method that knows how to produce an independent copy of itself, including any subclass-specific state — so calling code can clone an object without knowing its exact concrete type.

Prototype is worth reaching for when:

- **Construction is expensive** — the object was built from an expensive computation, a network call, or heavy initialization, and cloning an already-built instance is cheaper than repeating that work.
- **The exact runtime type isn’t known statically** — you have an `IShape` reference at runtime and want “another one just like this,” without a chain of `if (shape is Circle) ... else if (shape is Square)` to figure out which constructor to call.
- **An object needs to be duplicated with minor variations** — clone, then tweak the copy, instead of re-specifying every field from scratch (which overlaps with what Builder solves, but Prototype starts from an existing instance rather than building up from nothing).

A key implementation detail: **deep vs. shallow copy**. A shallow clone copies reference fields as references (both objects would share the same nested object) — usually wrong for mutable nested state, which is why `Clone()` implementations typically need to explicitly deep-copy any mutable reference members.

## Where and how is this used in practice?

```csharp
public abstract class Shape
{
    public string Color { get; set; } = "black";
    public abstract Shape Clone(); // Prototype contract.
}

public class Circle : Shape
{
    public int Radius { get; set; }
    public override Shape Clone() => new Circle { Color = Color, Radius = Radius };
}

// Caller doesn't need to know it's cloning a Circle specifically.
Shape template = new Circle { Color = "red", Radius = 10 };
Shape copy = template.Clone();
((Circle)copy).Radius = 20; // Mutating the copy never affects `template`.
```

.NET’s `ICloneable` interface (and, more commonly today, copy constructors or `with` expressions on `record` types) are direct expressions of this pattern — a `record`’s `with { Radius = 20 }` is essentially a built-in, compiler-generated Prototype clone-and-modify operation.
