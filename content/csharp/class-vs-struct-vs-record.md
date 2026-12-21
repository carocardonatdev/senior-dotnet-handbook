---
title: What is the difference between class, struct, and record?
level: junior
summary: class is a reference type built for identity and mutable behavior; struct is a value type built for small, copyable data; record (class or struct) adds compiler-generated value-based equality and immutability-friendly syntax on top of either.
tags: [csharp, fundamentals, class, struct, record]
related: [csharp/value-types-vs-reference-types, csharp/equality-operator-vs-equals]
---

- **`class`** is a **reference type**. Instances live on the heap, variables hold references, and equality (`==`/`.Equals()`) defaults to **reference identity** — two `class` instances are equal only if they’re the exact same object in memory. Classes are the right default for anything with identity and behavior that changes over its lifetime (a `Customer`, an `OrderService`).
- **`struct`** is a **value type**. Instances are copied by value on assignment and parameter-passing, and equality defaults to **comparing every field** (via a reflection-based default `Equals` unless you override it). Structs fit small, immutable-ish data where copy semantics and avoiding heap allocation matter (a `Point`, a `Money` amount).
- **`record`** (introduced in C# 9) isn’t a third storage kind — it’s a **modifier** you can apply to either `class` (`record class`, or just `record`) or `struct` (`record struct`) that makes the compiler generate: **value-based equality** (two records are equal if all their properties are equal, not by reference identity), a readable `ToString()`, and `with` expression support for non-destructive copy-and-modify. A plain `record` is still a reference type underneath (heap allocated, unless you write `record struct`); it just gets equality and copy semantics that feel closer to a value type.

## Where and how is this used in practice?

```csharp
public class Customer         // Reference type, identity-based equality, mutable over its lifetime.
{
    public string Name { get; set; } = "";
}

public struct Point           // Value type, copied on assignment, field-based equality by default.
{
    public int X, Y;
}

public record Money(decimal Amount, string Currency); // Reference type, but VALUE-based equality.

var c1 = new Customer { Name = "Alice" };
var c2 = new Customer { Name = "Alice" };
Console.WriteLine(c1 == c2); // False — different objects, class defaults to reference equality.

var m1 = new Money(10, "USD");
var m2 = new Money(10, "USD");
Console.WriteLine(m1 == m2); // True — record compares VALUES, not references.

var m3 = m1 with { Amount = 20 }; // Non-destructive copy — m1 itself is untouched.
```

The practical rule of thumb: reach for `class` when identity matters and the object changes over time; reach for `struct` for small, frequently-copied data where allocation cost matters; reach for `record` when a type’s entire meaning *is* its data — two instances with the same values should be treated as interchangeable, which is exactly what `Money`/DTOs/value objects need.
