---
title: What are boxing and unboxing?
level: junior
summary: Boxing copies a value type onto the heap, wrapping it in an object so it can be used wherever a reference type is expected; unboxing copies it back out into a value-type variable. Both are implicit-looking but carry a real allocation/cast cost.
tags: [csharp, fundamentals, boxing, performance]
related: [csharp/value-types-vs-reference-types]
---

**Boxing** is the conversion of a value type (e.g. `int`, `struct`) into `object` (or an interface it implements) — the runtime allocates a new object on the **heap**, copies the value into it, and hands back a reference to that box. **Unboxing** is the reverse: extracting the value back out of the boxed object into a value-type variable, which requires an explicit cast and copies the data back out.

Both operations happen wherever a value type needs to be treated as a reference type — passing an `int` to a method expecting `object`, storing value types in a non-generic collection like the old `ArrayList`, or storing them behind an interface reference. The cost is easy to miss because the syntax looks like a normal assignment or cast, but each boxing operation is a **heap allocation** (adding GC pressure) and each unboxing is a **type-checked cast** (which throws `InvalidCastException` if the boxed type doesn’t match).

## Where and how is this used in practice?

```csharp
int number = 42;
object boxed = number;       // Boxing — heap allocation, copies 42 into a new object.
int unboxed = (int)boxed;    // Unboxing — explicit cast required, copies the value back out.

// A classic hidden-boxing trap: ArrayList stores everything as `object`.
ArrayList list = new ArrayList();
for (int i = 0; i < 1000; i++)
    list.Add(i); // Boxes EVERY int — 1000 heap allocations for what should be simple ints.

// Generics avoid this entirely — List<int> stores ints directly, no boxing.
List<int> typed = new List<int>();
for (int i = 0; i < 1000; i++)
    typed.Add(i); // No boxing — int stored directly in the list's internal array.

// Unboxing to the wrong type throws at runtime:
object boxedInt = 5;
// double d = (double)boxedInt; // InvalidCastException — must unbox to the EXACT boxed type first.
```

This is exactly why generic collections (`List<T>`, `Dictionary<TKey,TValue>`) replaced their non-generic predecessors (`ArrayList`, `Hashtable`) as the default choice in modern C# — generics let value types stay unboxed throughout, which is both faster and avoids the accidental `InvalidCastException` risk that comes with unboxing to the wrong type.
