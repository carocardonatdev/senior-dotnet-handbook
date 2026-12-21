---
title: What is inheritance?
level: junior
summary: A mechanism where a class derives fields, properties, and methods from another class, enabling reuse and specialization.
tags: [inheritance, oop-fundamentals]
related: [oop/composition-over-inheritance, oop/when-not-to-use-inheritance]
---

Inheritance lets a class (the **derived** or **subclass**) acquire the members — fields, properties, methods — of another class (the **base** or **superclass**), and add or override behavior of its own. It models an **is-a** relationship: a `Manager` *is an* `Employee`, so it makes sense for `Manager` to inherit from `Employee` rather than duplicate its members.

```csharp
public class Employee
{
    public string Name { get; set; }
    public virtual decimal CalculateBonus() => 0m;
}

public class Manager : Employee
{
    public int TeamSize { get; set; }
    public override decimal CalculateBonus() => TeamSize * 100m;
}
```

`Manager` automatically has a `Name` property and can override `CalculateBonus` with its own logic, without re-declaring anything `Employee` already provides.

## Where and how is this used in practice?

Inheritance is useful when a family of types shares both structure and a genuine conceptual hierarchy — for example, UI frameworks where every visual element extends a common `Control` base providing position, size, and rendering hooks:

```csharp
public abstract class Control
{
    public int X { get; set; }
    public int Y { get; set; }
    public abstract void Render();
}

public class Button : Control
{
    public string Label { get; set; }
    public override void Render() => Console.WriteLine($"[{Label}]");
}
```

Every `Control` subclass reuses positioning logic for free and only implements what’s specific to it. The trade-off — tighter coupling to the base class and the risk of forcing unrelated types into one hierarchy — is why inheritance should be reserved for stable, genuine “is-a” relationships, with composition preferred for everything else.
