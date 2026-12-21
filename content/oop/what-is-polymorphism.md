---
title: What is polymorphism?
level: junior
summary: The ability to treat different types through a common interface, letting each one respond to the same call with its own behavior.
tags: [polymorphism, oop-fundamentals]
related: [oop/duck-typing, oop/generics-parametric-polymorphism]
---

Polymorphism (“many forms”) is the ability to call the same method on different types and have each one execute its own specific behavior, without the caller needing to know which concrete type it’s dealing with. In mainstream OOP languages this is most commonly achieved through inheritance and interfaces: code depends on a base type or interface, and the runtime dispatches the call to whichever concrete implementation the object actually is.

```csharp
public abstract class Shape
{
    public abstract double Area();
}

public class Circle : Shape
{
    public double Radius { get; set; }
    public override double Area() => Math.PI * Radius * Radius;
}

public class Square : Shape
{
    public double Side { get; set; }
    public override double Area() => Side * Side;
}

Shape[] shapes = { new Circle { Radius = 2 }, new Square { Side = 3 } };
foreach (var shape in shapes)
    Console.WriteLine(shape.Area());   // each calls its own Area() implementation
```

The loop doesn’t know or care whether `shape` is a `Circle` or a `Square` — it just calls `Area()` and the correct implementation runs.

## Where and how is this used in practice?

Polymorphism is what makes plugin-style extensibility possible: a system can support new behavior by adding new types that implement an existing interface, without changing any code that already depends on that interface. A common example is a notification pipeline:

```csharp
public interface INotificationChannel
{
    Task SendAsync(string message);
}

public async Task NotifyAllAsync(IEnumerable<INotificationChannel> channels, string message)
{
    foreach (var channel in channels)
        await channel.SendAsync(message);   // polymorphic dispatch per channel
}
```

Adding `SlackChannel` or `PushNotificationChannel` later requires zero changes to `NotifyAllAsync` — that method already works polymorphically with anything implementing `INotificationChannel`.
