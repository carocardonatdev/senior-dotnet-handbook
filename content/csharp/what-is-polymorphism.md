---
title: What is polymorphism?
level: junior
summary: Polymorphism lets code call the same method through a common type (a base class or interface) and have the correct, type-specific behavior run automatically, without the caller needing to know or check which concrete type it's actually dealing with.
tags: [csharp, oop, polymorphism]
related: [csharp/four-pillars-of-oop, csharp/method-overloading-vs-overriding]
---

Polymorphism (“many forms”) is the ability for the same method call to produce different, correct behavior depending on the actual runtime type of the object it’s called on, even when the calling code only knows about a common base type or interface. The caller writes `shape.CalculateArea()` once; which specific calculation actually runs depends on whether `shape` is really a `Circle`, a `Square`, or any other subtype — resolved automatically at runtime, without an `if`/`switch` on type anywhere in the calling code.

C# achieves this mainly through:

- **Runtime (dynamic) polymorphism** — a base class declares a member `virtual` (or an interface declares it at all), a derived class provides its own version via `override`, and calls made through a base-type or interface reference are dispatched to the *actual* runtime type’s implementation — this is what people usually mean by “polymorphism” in OOP discussions.
- **Compile-time polymorphism** — method overloading, where the *same method name* has multiple signatures and the compiler picks which one to call based on the argument types at compile time (a different mechanism from runtime polymorphism, resolved earlier and differently).

## Where and how is this used in practice?

```csharp
public abstract class Shape
{
    public abstract double CalculateArea(); // No implementation — every subclass provides its own.
}
public class Circle : Shape
{
    public double Radius { get; set; }
    public override double CalculateArea() => Math.PI * Radius * Radius;
}
public class Square : Shape
{
    public double Side { get; set; }
    public override double CalculateArea() => Side * Side;
}

List<Shape> shapes = new() { new Circle { Radius = 2 }, new Square { Side = 3 } };
foreach (var shape in shapes)
    Console.WriteLine(shape.CalculateArea()); // Correct calculation runs for EACH concrete type.
```

The `foreach` loop never mentions `Circle` or `Square` — it only knows `Shape`, and yet each iteration calls the exact right `CalculateArea()` implementation. This is precisely what lets new shape types be added later (`Triangle`, `Hexagon`) without touching this loop at all — it will automatically dispatch to whatever `CalculateArea()` the new type provides, because the dispatch happens at runtime based on the object’s actual type, not the compile-time `Shape` reference.
