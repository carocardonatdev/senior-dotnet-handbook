---
title: How does the Strategy pattern relate to functional programming's higher-order functions?
level: senior
summary: Strategy's object-oriented shape (interface + one class per algorithm) is one way to make an algorithm swappable; a higher-order function achieves the identical goal by taking the algorithm as a plain function parameter, with less ceremony.
tags: [design-patterns, strategy, functional-programming]
related: [design-patterns/strategy-pattern, design-patterns/patterns-with-first-class-functions]
---

A higher-order function — a function that takes another function as a parameter or returns one — is the functional-programming answer to the exact problem Strategy solves in object-oriented design: **letting behavior vary independently from the code that uses it**. Strategy achieves that by wrapping each algorithm in a class implementing a shared interface; a higher-order function achieves the same goal by taking the algorithm directly as a function value — no interface, no class, no `new`.

The two aren’t in competition so much as **the same idea expressed at two different levels of ceremony**:

- Where OOP Strategy needs an interface (`IDiscountStrategy`) and one class per variant (`PercentageDiscount`, `NoDiscount`), a higher-order function needs a function type (`Func<decimal, decimal>`) and one lambda per variant — no class, no interface declaration.
- Where OOP Strategy’s `Context` holds a reference to `IDiscountStrategy`, the higher-order version’s context just holds a `Func<decimal, decimal>` — the “context” is any function that accepts a function parameter.
- **They converge when the strategy needs more than one operation or carries meaningful internal state** — a single `Func` covers “one operation, no persistent state cleanly encapsulated in the strategy itself”; the moment a “strategy” needs two related methods, or needs to hold onto configuration/state beyond what a closure conveniently captures, promoting it to a proper class implementing an interface becomes the clearer choice again.

## Where and how is this used in practice?

```csharp
// OOP Strategy: interface + class per variant.
public interface ISortStrategy { void Sort(List<int> data); }
public class BubbleSort : ISortStrategy { public void Sort(List<int> data) { /* ... */ } }
var sorter = new Sorter(new BubbleSort());

// Higher-order function: the exact same "swap the algorithm" goal, no interface/class needed.
public class Sorter
{
    private readonly Action<List<int>> _sortAlgorithm;
    public Sorter(Action<List<int>> sortAlgorithm) => _sortAlgorithm = sortAlgorithm;
    public void Sort(List<int> data) => _sortAlgorithm(data);
}
var sorter = new Sorter(data => data.Sort()); // Or any other Action<List<int>>.

// .NET's own APIs lean on the higher-order-function version pervasively:
var sorted = data.OrderBy(x => x.Priority);           // Comparison strategy, as a lambda.
var filtered = data.Where(x => x.IsActive);            // Selection strategy, as a lambda.
```

`OrderBy`/`Where` are Strategy in spirit — the comparison and predicate logic vary independently from the collection code that uses them — implemented as higher-order functions rather than a `IComparer`/`IPredicate` class hierarchy, which is why idiomatic C# LINQ code rarely needs to reach for a formal Strategy class at all for simple, single-operation cases.
