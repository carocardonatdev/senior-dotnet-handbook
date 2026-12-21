---
title: What is the difference between Count() and Any() when checking whether a collection contains elements?
level: junior
summary: Count() > 0 must enumerate the ENTIRE sequence to produce an exact count before comparing; Any() short-circuits and returns true the instant it finds a single element — for a simple 'is this empty' check, Any() is both clearer and faster.
tags: [csharp, linq, performance]
related: [csharp/where-vs-any-vs-all, csharp/what-is-deferred-execution]
---

Both can be used to check “does this sequence have anything in it,” but they take very different paths to answer that question:

- **`Count() > 0`** computes the **exact number** of elements in the sequence, which — for a plain `IEnumerable<T>` that isn’t already a known-size collection — means iterating through **every single element** to count them all, then comparing that total to zero. For a lazily-generated LINQ query or a large sequence, this is genuinely wasteful work when all you actually needed to know was “is it empty or not.”
- **`Any()`** (no predicate) simply asks for the **first** element and returns `true` the instant it finds one, `false` if the sequence has none — it **short-circuits**, never examining more than one element regardless of how large the underlying sequence actually is.

There’s a nuance worth knowing: LINQ’s `Count()` extension method *does* check whether the underlying object already implements `ICollection<T>` (which exposes an O(1) `Count` property, like `List<T>` or an array) and uses that directly when available, rather than manually iterating. So for a `List<T>`, `Count() > 0` and `Any()` perform similarly. The real cost shows up specifically for **lazy sequences without a known count** — a filtered LINQ query, a database-backed `IQueryable<T>`, or a generator — where `Count()` has no shortcut and must fully enumerate.

## Where and how is this used in practice?

```csharp
IEnumerable<int> lazySequence = Enumerable.Range(1, 1_000_000).Where(x => x % 7 == 0);

// Count() > 0 — must generate and filter ALL 1,000,000 numbers to know the exact count first.
bool hasAnySlow = lazySequence.Count() > 0;

// Any() — stops at the FIRST matching element (14, in this case) — vastly less work.
bool hasAnyFast = lazySequence.Any();

// Even for a List<T> (where Count() is O(1) via ICollection<T>), Any() is still the clearer intent.
List<int> orders = GetOrderIds();
if (orders.Count() > 0) { /* ... */ } // Works, but reads as "compute a count, then compare."
if (orders.Any())        { /* ... */ } // Reads directly as "is this non-empty" — the actual question.
```

Beyond the performance difference on lazy sequences, `Any()` is also simply the more direct way to express the actual question being asked — “is there anything here” doesn’t need an exact count as an intermediate step, which is why static analysis tools in most IDEs specifically flag `Count() > 0` / `Count() == 0` and suggest `Any()` / `!Any()` instead.
