---
title: When would you use composition instead of inheritance?
level: junior
summary: Reach for composition when the relationship is 'has-a'/'uses-a' rather than a genuine 'is-a', when you need to combine independent behaviors, or when a deep inheritance chain would make the design fragile and hard to change safely.
tags: [csharp, oop, composition, inheritance]
related: [csharp/what-is-inheritance, csharp/interface-vs-abstract-class]
---

**Composition** builds a type by holding references to other objects and delegating to them, rather than inheriting their members. Instead of `class Car : Engine`, you write `class Car { private readonly Engine _engine; }` — a `Car` *has an* `Engine`, rather than *is an* `Engine`.

Reasons to prefer composition over inheritance:

- **The relationship isn’t genuinely “is-a.”** A `Car` having an `Engine` is a “has-a” relationship — a `Car` is not a more specific kind of `Engine`. Modeling it with inheritance anyway (to reuse the `Engine`’s methods) produces a class hierarchy that doesn’t match reality and tends to confuse readers and break substitutability.
- **You need to combine multiple independent behaviors.** A class can only inherit from one base class, so if a type needs several unrelated capabilities, composing several small collaborator objects (or implementing several interfaces) fits better than trying to force them all into one inheritance chain.
- **You want to swap behavior at runtime.** A composed dependency (`Car._engine`) can be replaced with a different `Engine` implementation, or even swapped after construction; an inherited base class is fixed at compile time for the entire lifetime of the derived type.
- **You want to avoid fragile, deep hierarchies.** Every level of an inheritance chain is coupled to the implementation details of everything above it — changing a base class can silently break behavior in distant subclasses. Composition keeps collaborators behind an interface, so changes to one don’t ripple upward or sideways the same way.

This is the reasoning behind the well-known guidance “favor composition over inheritance”: use inheritance when there’s a genuine, stable is-a relationship worth modeling; reach for composition for everything else, especially when reuse (not a real taxonomy) is the actual goal.

## Where and how is this used in practice?

```csharp
// Inheritance misused for reuse: Car is NOT a kind of Engine.
public class Engine { public void Start() { } }
public class Car : Engine { } // Awkward — "a Car IS an Engine"? No.

// Composition: Car HAS an Engine — matches reality, and the engine can be swapped.
public class Car
{
    private readonly IEngine _engine;
    public Car(IEngine engine) => _engine = engine; // Injected — could be electric, gas, etc.
    public void Start() => _engine.Start();          // Delegates, doesn't inherit.
}

public interface IEngine { void Start(); }
public class GasEngine : IEngine { public void Start() => Console.WriteLine("Vroom"); }
public class ElectricEngine : IEngine { public void Start() => Console.WriteLine("Silent hum"); }

var gasCar = new Car(new GasEngine());
var electricCar = new Car(new ElectricEngine()); // Swappable — impossible with inheritance.
```

The composed version lets `Car` work with any `IEngine` implementation, including ones that don’t exist yet, without `Car` itself ever changing — exactly the flexibility a rigid inheritance relationship (`Car : GasEngine`) could never offer.
