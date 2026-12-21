---
title: What is a static class/member vs an instance?
level: junior
summary: Static members belong to the type itself and are shared across all instances; instance members belong to each individual object.
tags: [oop-fundamentals, classes]
related: [oop/class-vs-object]
---

An **instance member** belongs to a specific object — each object has its own copy of instance fields, and instance methods operate on that particular object’s state. A **static member** belongs to the class itself, is shared by every instance (and accessible without creating any instance at all), and cannot access instance members directly since there’s no specific object to act on.

```csharp
public class Counter
{
    public static int TotalInstancesCreated;   // shared across all Counter objects
    public int Value;                           // unique per object

    public Counter() => TotalInstancesCreated++;
}

var c1 = new Counter();
var c2 = new Counter();
Console.WriteLine(Counter.TotalInstancesCreated);   // 2 — one shared counter
```

A **static class** (`static class Foo`) takes this further: it can’t be instantiated at all and can only contain static members — used when a type is purely a grouping of stateless, related functions.

## Where and how is this used in practice?

Static classes are the natural home for pure utility/helper functions that don’t need any per-instance state, like `Math` or `string`-manipulation helpers in the BCL:

```csharp
public static class PriceCalculator
{
    public static decimal ApplyTax(decimal price, decimal taxRate) => price * (1 + taxRate);
}

var total = PriceCalculator.ApplyTax(100m, 0.08m);   // no instance needed
```

Instance state is the right choice whenever behavior depends on data that varies per object — a `ShoppingCart` needs an instance because every customer has their own cart; `PriceCalculator` needs none because the calculation is the same regardless of who’s asking.
