---
title: What is a property (getter/setter)?
level: junior
summary: A member that exposes controlled read/write access to a field, looking like a field but behaving like a method.
tags: [encapsulation, oop-fundamentals]
related: [oop/access-modifiers, oop/field-vs-method]
---

A property is a class member that looks like a field from the outside (`obj.Name`) but is backed by a getter and/or setter method under the hood, letting you add validation, computed logic, or change notifications without changing how callers use it.

```csharp
public class Person
{
    private int _age;

    public int Age
    {
        get => _age;
        set
        {
            if (value < 0) throw new ArgumentException("Age can't be negative.");
            _age = value;
        }
    }
}

var p = new Person();
p.Age = 30;     // goes through the setter, validated
```

Properties give you the ergonomics of a field with the control of a method — you can start with a plain auto-property (`public int Age { get; set; }`) and add logic later without breaking any existing caller, since the syntax stays identical.

## Where and how is this used in practice?

Read-only (computed) properties are common for values derived from other state, so the derived value can never drift out of sync:

```csharp
public class Order
{
    public List<OrderLine> Lines { get; } = new();

    public decimal Total => Lines.Sum(l => l.Price * l.Quantity);   // always up to date
}
```

`Total` can never be set directly and can never be stale — it’s recomputed from `Lines` every time it’s read. This is a common pattern for keeping an object’s public surface both convenient (`order.Total`) and provably correct (no separate `_total` field to forget to update).
