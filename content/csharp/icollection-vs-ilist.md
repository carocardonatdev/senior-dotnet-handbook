---
title: What is the difference between ICollection<T> and IList<T>?
level: junior
summary: IList<T> extends ICollection<T> with positional access — an index-based indexer, Insert, RemoveAt — meaning the collection guarantees a meaningful order and elements addressable by position, which ICollection<T> alone doesn't promise.
tags: [csharp, collections]
related: [csharp/ienumerable-vs-icollection]
---

`IList<T>` **extends** `ICollection<T>`, adding **positional/index-based access**:

- **`ICollection<T>`** guarantees `Count`, `Add`, `Remove`, `Contains`, `Clear` — a modifiable, countable set of elements, but with **no guarantee of order or index-based access**. A `HashSet<T>` implements `ICollection<T>` but has no meaningful “element at position 2” — its internal order is an implementation detail, not something callers should rely on.
- **`IList<T>`** adds an **indexer** (`this[int index]` for get/set), plus `Insert(index, item)` and `RemoveAt(index)` — meaning the collection has a genuine, stable order, and elements can be read, replaced, or inserted **by position**. `List<T>` is the most common implementation, but arrays (`T[]`) also implement `IList<T>`.

The practical distinction: does the code need to reason about **position** (“the third element,” “insert before index 2”), or only about **membership and count** (“does it contain this,” “how many are there”)? A method that just needs to add items and check membership should accept the broader `ICollection<T>`, accepting both ordered and unordered collections; a method that needs `items[2]` specifically requires `IList<T>`.

## Where and how is this used in practice?

```csharp
List<string> orderedNames = new() { "Alice", "Bob", "Charlie" };
HashSet<string> uniqueNames = new() { "Alice", "Bob", "Charlie" };

void AddIfMissing(ICollection<string> names, string name) // Only needs Add/Contains — works for BOTH.
{
    if (!names.Contains(name)) names.Add(name);
}
AddIfMissing(orderedNames, "Dave"); // Fine — List<T> is an ICollection<T>.
AddIfMissing(uniqueNames, "Dave");  // Also fine — HashSet<T> is an ICollection<T> too.

void PrintSecond(IList<string> names) => Console.WriteLine(names[1]); // Needs positional access.
PrintSecond(orderedNames); // Fine — List<T> implements IList<T>.
// PrintSecond(uniqueNames); // Compile error — HashSet<T> does NOT implement IList<T>; no meaningful index.
```

`HashSet<string>` failing to compile against `IList<string>` isn’t an oversight — a hash-based set genuinely has no stable “element at index 1,” so the type system correctly prevents code from depending on positional access that the collection was never designed to support.
