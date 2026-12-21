---
title: What advantages do generics provide?
level: junior
summary: Generics give compile-time type safety (catching type mismatches before runtime), eliminate boxing/unboxing for value types, avoid code duplication across types, and improve performance versus object-based alternatives.
tags: [csharp, generics, performance]
related: [csharp/what-are-generics, csharp/boxing-and-unboxing]
---

Generics provide several concrete benefits over the pre-generics alternative of writing code against `object`:

- **Compile-time type safety.** Putting the wrong type into `List<int>` is caught by the compiler immediately — with `ArrayList` (storing everything as `object`), the same mistake compiles fine and only fails at runtime, as an `InvalidCastException`, potentially far from where the actual mistake was made.
- **No boxing/unboxing for value types.** A generic collection like `List<int>` stores `int`s directly in its internal array — no heap allocation per element. A non-generic collection like `ArrayList` has to box every value type into an `object`, allocating on the heap for every single element and adding GC pressure that a generic collection never incurs.
- **No code duplication.** One generic method or class (`FindMax<T>`, `Repository<T>`) replaces what would otherwise require either duplicating near-identical code per concrete type, or falling back to `object` and losing type safety to get the reuse.
- **Better performance overall**, as a direct consequence of the above — no boxing allocations, no runtime cast checks on every access, and (for value types especially) better memory locality since the actual values are stored inline rather than as heap-allocated boxes referenced from an array of `object` references.
- **Clearer, self-documenting APIs.** `Dictionary<string, decimal> pricesBySku` tells a reader exactly what’s stored, at a glance — a `Hashtable` (non-generic) reveals nothing about what types its keys and values actually are without reading the code that populates it.

## Where and how is this used in practice?

```csharp
// Non-generic (old-style): no type safety, boxing for every int, casts required to read back.
ArrayList untyped = new ArrayList();
untyped.Add(5);           // Boxes the int — heap allocation.
untyped.Add("oops");      // Compiles fine — ArrayList has no idea this is "wrong."
int sum = 0;
foreach (var item in untyped)
    sum += (int)item;     // Throws InvalidCastException at runtime on "oops" — caught FAR too late.

// Generic: caught immediately, no boxing, no cast needed.
List<int> typed = new List<int>();
typed.Add(5);              // No boxing — stored directly.
// typed.Add("oops");      // Compile error — caught IMMEDIATELY, not at runtime.
int sum2 = typed.Sum();    // No cast needed anywhere.
```

The `ArrayList` version’s bug — a `string` accidentally added to what was meant to be a list of `int`s — only surfaces when that specific element is later iterated and cast, potentially long after and far away from where it was actually inserted; the generic version makes that exact mistake impossible to compile in the first place.
