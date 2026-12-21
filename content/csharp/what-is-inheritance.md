---
title: What is inheritance?
level: junior
summary: Inheritance lets one class (a derived/child class) reuse the members of another class (its base/parent) and extend or specialize them, building a hierarchy of increasingly specific types without duplicating shared state and behavior.
tags: [csharp, oop, inheritance]
related: [csharp/four-pillars-of-oop, csharp/composition-vs-inheritance]
---

Inheritance lets a class (the **derived** or **child** class) automatically acquire the members — fields, properties, methods — of another class (the **base** or **parent** class), and then add new members or **override** existing ones to specialize its behavior. C# supports single inheritance for classes (a class can have exactly one direct base class, though that base class can itself inherit from another, building a chain) and expresses the relationship with `:`.

The core motivation is avoiding duplication for types that share genuine structure and behavior: if `Manager` and `Developer` are both kinds of `Employee` — both have a name, both get paid, both clock hours — that shared shape belongs in one `Employee` base class, written once, rather than copy-pasted into every specific employee type.

**When it’s the right tool**: inheritance models a genuine **“is-a” relationship**, where the derived type really is a more specific version of the base type, and substituting a derived instance wherever the base type is expected should always make sense (the Liskov Substitution Principle). Overusing inheritance for code reuse alone, without a genuine is-a relationship, tends to produce fragile hierarchies — which is exactly why composition is often the better default (see composition vs. inheritance).

## Where and how is this used in practice?

```csharp
public class Employee // Base class — shared shape and behavior.
{
    public string Name { get; set; } = "";
    public virtual decimal CalculatePay() => 3000m; // Can be overridden by derived classes.
}

public class Manager : Employee // Derived class — "a Manager IS an Employee."
{
    public decimal Bonus { get; set; }
    public override decimal CalculatePay() => base.CalculatePay() + Bonus; // Reuses AND extends.
}

var manager = new Manager { Name = "Alice", Bonus = 1000 };
Console.WriteLine(manager.Name);          // Inherited directly from Employee — no duplication.
Console.WriteLine(manager.CalculatePay()); // 4000 — base behavior extended, not replaced.

Employee asEmployee = manager; // Valid — a Manager can always be used wherever an Employee is expected.
```

`Manager` inherits `Name` without redeclaring it, and `CalculatePay()` reuses `Employee`’s base implementation via `base.CalculatePay()` rather than duplicating the `3000m` logic — the hierarchy captures “every employee has pay; managers additionally get a bonus” in exactly the shape that relationship actually has.
