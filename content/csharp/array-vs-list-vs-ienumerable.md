---
title: What is the difference between Array, List<T>, and IEnumerable<T>?
level: junior
summary: Array is a fixed-size, contiguous block of memory; List<T> is a resizable wrapper around an array that grows as needed; IEnumerable<T> is the most general abstraction — just 'something you can iterate over,' with no promise about size or storage.
tags: [csharp, collections]
related: [csharp/ienumerable-vs-icollection, csharp/what-is-deferred-execution]
---

These three sit at different points on a spectrum from “concrete and fixed” to “abstract and general”:

- **`T[]` (Array)** — a **fixed-size**, contiguous block of memory allocated once at creation. Its length can never change after creation (you can reassign elements, but not add/remove). Fastest and most memory-efficient of the three for a known, unchanging size, since there’s no wrapper overhead.
- **`List<T>`** — a resizable collection backed internally by an array. When it grows beyond its current internal array’s capacity, `List<T>` allocates a new, larger array and copies the existing elements over automatically — giving you `Add`/`Remove`/dynamic sizing at the cost of occasional reallocation.
- **`IEnumerable<T>`** — the most general abstraction: just “a sequence of values you can iterate over with `foreach`.” It makes **no promise** about size, storage, or even whether the values exist yet — an `IEnumerable<T>` could be backed by an array, a `List<T>`, a database cursor, or a computation that generates values lazily one at a time as you iterate (see deferred execution).

## Where and how is this used in practice?

```csharp
int[] fixedArray = new int[3] { 1, 2, 3 };
// fixedArray[3] = 4; // No such thing — can't grow an array; would need a new, bigger array.

List<int> growable = new() { 1, 2, 3 };
growable.Add(4); // Fine — List<T> resizes its internal array automatically.

IEnumerable<int> sequence = growable; // Both array and List<T> satisfy IEnumerable<T>.
foreach (var n in sequence) Console.WriteLine(n); // Only iteration is guaranteed — no indexer, no Add.

// A method parameter typed as IEnumerable<T> accepts arrays, Lists, or lazily-generated sequences:
void PrintAll(IEnumerable<int> items)
{
    foreach (var item in items) Console.WriteLine(item);
}
PrintAll(fixedArray);  // Works.
PrintAll(growable);    // Works.
PrintAll(Enumerable.Range(1, 5)); // Also works — a lazily-generated sequence, no array/List behind it at all.
```

Choosing the right one is a question of what a method actually needs: use `IEnumerable<T>` for parameters when you only need to iterate (accepting the widest range of callers); use `List<T>` when you need to add/remove elements; use an array when size is fixed and known, and the small performance edge over `List<T>` genuinely matters.
