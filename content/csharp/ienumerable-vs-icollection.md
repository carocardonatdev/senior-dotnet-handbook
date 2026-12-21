---
title: What is the difference between IEnumerable<T> and ICollection<T>?
level: junior
summary: IEnumerable<T> only guarantees you can iterate over a sequence; ICollection<T> extends it with a known Count and the ability to Add/Remove/Contains — the difference is whether the interface promises a fixed, countable set of elements you can modify.
tags: [csharp, collections]
related: [csharp/array-vs-list-vs-ienumerable, csharp/icollection-vs-ilist]
---

`ICollection<T>` **extends** `IEnumerable<T>`, adding a specific set of guarantees on top of “can be iterated”:

- **`IEnumerable<T>`** — the minimal contract: you can `foreach` over it, once, from start to finish. It doesn’t guarantee a known count, that the elements already exist in memory, or that iterating twice even gives you the same values (a generator sequence could compute different values each time it’s iterated).
- **`ICollection<T>`** — adds `Count` (a known, immediately-available element count, not requiring a full iteration to compute), `Add`, `Remove`, `Contains`, and `Clear` — meaning the underlying data genuinely exists as a modifiable, countable set in memory, not a lazily-computed sequence.

The practical difference is what a method signature *promises* about what it will do, and what capabilities it needs from its caller:

- A parameter typed `IEnumerable<T>` says “I will only read through this once” — and accepts literally anything iterable, including lazy LINQ queries.
- A parameter typed `ICollection<T>` says “I might need to know how many elements there are without a separate full iteration, or actually add/remove elements” — which rules out lazy sequences that don’t materialize a real backing collection.

## Where and how is this used in practice?

```csharp
void PrintCount(ICollection<int> items) => Console.WriteLine(items.Count); // Instant — no iteration needed.
void PrintCountSlow(IEnumerable<int> items) => Console.WriteLine(items.Count()); // May enumerate ENTIRE sequence.

List<int> list = new() { 1, 2, 3 };       // Implements BOTH IEnumerable<T> and ICollection<T>.
PrintCount(list);                           // Fine — List<T> IS an ICollection<T>.

IEnumerable<int> lazySequence = Enumerable.Range(1, 1_000_000).Where(x => x % 2 == 0);
// PrintCount(lazySequence); // Compile error — a lazy Where() result isn't an ICollection<T>.
PrintCountSlow(lazySequence); // Compiles, but Count() here has to ITERATE THE WHOLE SEQUENCE to count it.

ICollection<int> modifiable = list;
modifiable.Add(4); // Fine — ICollection<T> guarantees Add exists.
```

`PrintCount`’s `ICollection<T>.Count` is an O(1) property read on most real implementations, while `PrintCountSlow`’s `IEnumerable<T>.Count()` (a LINQ extension method) has to walk the entire sequence unless the runtime type happens to implement `ICollection<T>` internally (LINQ’s `Count()` does check for that as an optimization) — which is exactly why choosing the more specific interface when you genuinely need its guarantees avoids an accidental full-sequence iteration.
