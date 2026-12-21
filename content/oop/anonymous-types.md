---
title: What is an anonymous object/class?
level: mid
summary: A compiler-generated, unnamed type created on the fly to hold a fixed set of properties, typically for short-lived, local data shaping.
tags: [oop-fundamentals, classes]
related: [oop/class-vs-object]
---

An anonymous type is a class the compiler generates automatically, with a name you never see and can’t reference explicitly, created purely to hold a fixed set of read-only properties inferred from an object initializer expression. It exists to avoid declaring a throwaway named class just to carry a few values locally.

```csharp
var product = new { Name = "Laptop", Price = 999m };
Console.WriteLine(product.Name);   // "Laptop"

var results = orders.Select(o => new { o.Id, o.Total, ItemCount = o.Lines.Count });
```

Because the type has no name, anonymous objects can only be used locally — as a method’s local variable, or as the element type of a sequence within the same method (thanks to `var` and type inference) — they can’t be a method’s declared return type or a public API’s parameter type.

## Where and how is this used in practice?

Anonymous types are most common in LINQ projections, where you only need a temporary, shaped view of data for a specific query and don’t want to define a dedicated DTO class for it:

```csharp
var summary = orders
    .Where(o => o.Status == OrderStatus.Completed)
    .Select(o => new { o.CustomerName, o.Total, o.CompletedDate })
    .OrderByDescending(o => o.Total)
    .Take(10);

foreach (var item in summary)
    Console.WriteLine($"{item.CustomerName}: {item.Total:C}");
```

If that same shape needs to cross a method boundary — be returned from a public method, serialized, or passed to another layer — it should become a proper named class (or `record`) instead; anonymous types are strictly a convenience for data that never needs to leave the method it was created in.
