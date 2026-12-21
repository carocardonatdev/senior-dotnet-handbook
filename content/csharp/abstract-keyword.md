---
title: What does abstract mean for a class or method?
level: junior
summary: An abstract class can't be instantiated directly and exists to be inherited from; an abstract method has no implementation in that class and forces every non-abstract subclass to provide one — together they define a required shape without prescribing behavior.
tags: [csharp, fundamentals, abstract, inheritance]
related: [csharp/interface-vs-abstract-class, csharp/sealed-class]
---

`abstract` marks something as incomplete on purpose, to be finished by a subclass:

- **An `abstract` class** cannot be instantiated directly (`new AbstractClass()` is a compile error) — it only exists to be a base class that other classes inherit from. It can still contain fully-implemented members (regular fields, concrete methods, constructors that run when a subclass is constructed) alongside abstract ones — it’s not required to be entirely empty of behavior, unlike an interface (in older C# versions).
- **An `abstract` method** has **no body** in the class that declares it — just a signature, ending in a semicolon. Any concrete (non-abstract) subclass **must** provide an implementation via `override`, or the compiler won’t allow the subclass to be instantiated either. This lets a base class declare “every subclass must be able to do this specific thing,” without dictating what that implementation actually looks like.

The combination is useful whenever there’s genuinely **shared behavior and state** across a family of related types, plus **one or more operations that must vary per concrete type** — the shared part lives as regular members on the abstract class, the varying part is declared abstract and implemented differently by each subclass.

## Where and how is this used in practice?

```csharp
public abstract class Shape
{
    public string Color { get; set; } = "black";     // Concrete, shared state.

    public void Describe()                            // Concrete, shared behavior.
        => Console.WriteLine($"A {Color} shape with area {CalculateArea():F2}");

    public abstract double CalculateArea();            // No implementation — every subclass MUST provide one.
}

public class Circle : Shape
{
    public double Radius { get; set; }
    public override double CalculateArea() => Math.PI * Radius * Radius; // Required implementation.
}

public class Square : Shape
{
    public double Side { get; set; }
    public override double CalculateArea() => Side * Side;
}

// var s = new Shape();     // Compile error — Shape is abstract, cannot be instantiated.
Shape circle = new Circle { Radius = 5, Color = "red" };
circle.Describe(); // "A red shape with area 78.54" — uses the SHARED Describe(), calling the OVERRIDDEN CalculateArea().
```

`Describe()` demonstrates why this differs from a plain interface: `Shape` provides real, inherited behavior (`Describe`) that every subclass gets for free, while still forcing each subclass to supply the one piece (`CalculateArea`) that genuinely differs between shapes.
