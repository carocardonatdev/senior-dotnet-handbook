---
title: What are generics?
level: junior
summary: Generics let a class, interface, or method be written once with a placeholder type parameter, and instantiated for any concrete type later — giving type-safe, reusable code without duplicating logic per type or falling back to object and casts.
tags: [csharp, generics]
related: [csharp/advantages-of-generics, csharp/generic-constraints]
---

Generics let you write a class, interface, method, or delegate with one or more **type parameters** — placeholders like `T` — that get filled in with a real, concrete type when the generic is actually used. `List<T>` is a generic class: the same `List` code works identically for `List<int>`, `List<string>`, or `List<Customer>`, without that logic being written separately for each type, and without needing to store everything as `object` and cast it back out.

Before generics (pre-C# 2.0), the only way to write reusable collection code was to store everything as `object` — which meant boxing for value types, and unsafe casts that could fail at runtime with no compile-time warning. Generics solve both problems: the type parameter is checked by the compiler at every usage site, so putting the wrong type into a `List<int>` is a **compile error**, not a runtime surprise, and value types stored in a generic collection never need to be boxed.

## Where and how is this used in practice?

```csharp
// A generic class — T is a placeholder, filled in wherever Box<T> is used.
public class Box<T>
{
    private T _value;
    public Box(T value) => _value = value;
    public T GetValue() => _value; // No cast needed — this really IS the right type, guaranteed.
}

Box<int> intBox = new Box<int>(42);
Box<string> stringBox = new Box<string>("hello");
int value = intBox.GetValue();     // No cast, no boxing — compiler already knows this is an int.

// A generic method — works for ANY type, written once.
static T FindMax<T>(T a, T b) where T : IComparable<T> =>
    a.CompareTo(b) > 0 ? a : b;

int maxInt = FindMax(3, 7);               // T inferred as int.
string maxString = FindMax("apple", "banana"); // T inferred as string — SAME method body.
```

`FindMax<T>` is written exactly once but works correctly and type-safely for `int`, `string`, or any type implementing `IComparable<T>` — without generics, achieving the same reuse would require either duplicating this method per type, or accepting `object` parameters and losing all compile-time type safety.
