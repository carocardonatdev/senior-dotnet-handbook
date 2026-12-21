---
title: What is object equality (Equals/GetHashCode) and why does it break if done wrong?
level: mid
summary: How types define what 'equal' means, and why overriding one of Equals/GetHashCode without the other silently breaks hash-based collections.
tags: [equality, oop-fundamentals]
related: [oop/value-object-vs-entity, oop/immutable-objects]
---

By default, reference types in C# use **reference equality** — two objects are `Equal` only if they’re literally the same instance in memory, even if all their fields match. Overriding `Equals(object)` lets a type define **value equality** instead, so two distinct objects with the same data compare equal.

The critical rule: **if you override `Equals`, you must also override `GetHashCode`**, so that any two objects considered equal always return the same hash code. Collections like `Dictionary<TKey, TValue>` and `HashSet<T>` use the hash code to find the right bucket *before* calling `Equals` — if the hash codes disagree for equal objects, the collection will fail to find an item that’s genuinely present.

```csharp
public class Point
{
    public int X, Y;
    public override bool Equals(object? obj) =>
        obj is Point p && p.X == X && p.Y == Y;
    public override int GetHashCode() => HashCode.Combine(X, Y);   // must match Equals
}

var set = new HashSet<Point>();
set.Add(new Point { X = 1, Y = 2 });
set.Contains(new Point { X = 1, Y = 2 });   // true, only because GetHashCode is consistent with Equals
```

## Where and how is this used in practice?

Forgetting `GetHashCode` (or implementing it inconsistently with `Equals`) is one of the most common silent bugs in C#: code compiles fine, works in simple tests, and then mysteriously fails to find “equal” items in a `Dictionary` or deduplicate correctly with `Distinct()`:

```csharp
public class Money
{
    public decimal Amount;
    public string Currency;
    public override bool Equals(object? obj) =>
        obj is Money m && m.Amount == Amount && m.Currency == Currency;
    // Bug: GetHashCode not overridden — still uses reference-based hash
}

var seen = new HashSet<Money>();
seen.Add(new Money { Amount = 10, Currency = "USD" });
seen.Contains(new Money { Amount = 10, Currency = "USD" });   // false! hash codes don't match
```

Modern C# `record` types sidestep this entirely by generating a correct, consistent `Equals`/ `GetHashCode` pair automatically based on their properties — one of the strongest practical reasons to model value-like types as records instead of hand-rolled classes.
