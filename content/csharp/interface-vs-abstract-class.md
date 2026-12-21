---
title: What is the difference between an interface and an abstract class?
level: junior
summary: An interface is a pure contract a type opts into — a class can implement any number of them; an abstract class is a real base class that can hold shared state and implemented behavior, but a class can only inherit from one.
tags: [csharp, oop, interface, abstract]
related: [csharp/abstract-keyword, csharp/what-is-abstraction]
---

Both let you define a shape that multiple types can conform to, but they differ in what they can contain and how many a single class can use:

- **Interface** — a pure contract: a set of member signatures with (traditionally) no implementation and no instance state of their own. A class implements **any number** of interfaces. Modern C# (8+) allows interfaces to include **default implementations**, but they still can’t hold instance fields — interfaces describe *capabilities* a type has, not *what it fundamentally is*.
- **Abstract class** — a real class that can hold **fields, constructors, and fully-implemented methods** alongside abstract ones. A class can inherit from **only one** base class (abstract or not) — C# doesn’t support multiple class inheritance. Abstract classes describe *what a type fundamentally is*, as part of a single-inheritance hierarchy.

Practical decision criteria:

- Need to share actual **implementation and state** across related types? → abstract class.
- Need a type to conform to **multiple, unrelated capabilities** at once (a class that’s both `IDisposable` and `IComparable`)? → interfaces, since a class can only have one base class.
- Modeling “is-a” with meaningful shared internals? → abstract class. Modeling “can-do” with no shared internals? → interface.

## Where and how is this used in practice?

```csharp
public interface IFlyable { void Fly(); }         // Pure capability — no state.
public interface ISwimmable { void Swim(); }        // Another, unrelated capability.

public abstract class Animal                          // Shared state + implementation.
{
    public string Name { get; set; } = "";
    public void Sleep() => Console.WriteLine($"{Name} is sleeping."); // Shared, concrete.
    public abstract void MakeSound();                                   // Must vary per type.
}

// A Duck IS an Animal (single inheritance) AND CAN Fly AND CAN Swim (multiple interfaces).
public class Duck : Animal, IFlyable, ISwimmable
{
    public override void MakeSound() => Console.WriteLine("Quack!");
    public void Fly() => Console.WriteLine($"{Name} flies.");
    public void Swim() => Console.WriteLine($"{Name} swims.");
}
```

`Duck` shows both mechanisms working together: it can only inherit from **one** class (`Animal`, to get `Name` and `Sleep()` for free), but it can implement **as many interfaces as needed** (`IFlyable`, `ISwimmable`) to declare the capabilities it has — a shape that a single abstract class alone, or a single interface alone, couldn’t express as cleanly.
