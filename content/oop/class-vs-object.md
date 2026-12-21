---
title: What is a class and what is an object?
level: junior
summary: A class is a blueprint; an object is a concrete instance of that blueprint at runtime.
tags: [oop-fundamentals, classes]
related: [oop/what-is-oop, oop/what-is-a-constructor]
---

A **class** is a blueprint: it defines what fields (state) and methods (behavior) instances of it will have, but it doesn’t hold any data by itself. An **object** is a concrete instance of a class, created at runtime, with its own actual values for the fields the class defines.

```csharp
public class Product   // the blueprint
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}

var laptop = new Product { Name = "Laptop", Price = 999m };  // an object
var mouse = new Product { Name = "Mouse", Price = 19m };     // another, independent object
```

`laptop` and `mouse` are both instances of `Product`, but each has its own independent state — changing `laptop.Price` has no effect on `mouse`. The class defines the shape; every object is a separate instantiation of that shape.

## Where and how is this used in practice?

This distinction matters most when reasoning about identity and mutation. A single class can produce thousands of objects during a program’s execution — for example, one `Order` class backing every order placed by every customer:

```csharp
var order1 = new Order(customerId: 42);
var order2 = new Order(customerId: 43);
// order1 and order2 are different objects of the same class, tracked and persisted independently
```

Understanding “class = definition, object = runtime instance” is the foundation for everything else in OOP: encapsulation protects an *object’s* state, polymorphism dispatches to the right *object’s* implementation, and inheritance relates *classes* to each other, not individual objects.
