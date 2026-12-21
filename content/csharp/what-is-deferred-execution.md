---
title: What is deferred execution?
level: junior
summary: Most LINQ query operators don't run their logic when they're written — they build up a description of the query, and that logic only actually executes when the resulting sequence is enumerated (a foreach, ToList(), etc.).
tags: [csharp, linq, deferred-execution]
related: [csharp/when-does-a-linq-query-execute, csharp/what-happens-when-you-call-tolist]
---

Deferred execution means that writing a LINQ query — `var query = items.Where(x => x.IsActive)` — does **not** actually run the filtering logic at that line. Instead, it builds up a description of *what to do* (an object representing “iterate `items`, and for each one, test `x.IsActive`”), and that logic only actually executes **when the resulting sequence is enumerated** — a `foreach` loop, a call to `.ToList()`/`.ToArray()`, or anything else that pulls elements out one at a time.

This applies to most of LINQ’s query operators (`Where`, `Select`, `OrderBy`, `SelectMany`, and others) but **not all of them** — methods that need to see every element to produce a scalar result (`Count()`, `Sum()`, `First()`, `ToList()`) execute **immediately** when called, because there’s no way to defer producing a single number or a materialized list.

The practical consequences:

- **The query re-runs from scratch every time you enumerate it.** If the underlying data changes between two `foreach` loops over the same deferred query variable, the second loop sees the updated data — because the filtering logic actually re-executes on each enumeration, it isn’t cached.
- **The query doesn’t run at all if never enumerated.** A deferred query built but never iterated costs nothing at runtime beyond the small object describing it.

## Where and how is this used in practice?

```csharp
List<int> numbers = new() { 1, 2, 3 };

var query = numbers.Where(n => n > 1); // NOT executed yet — just a description of the filter.

numbers.Add(4); // Mutating the source AFTER building the query, but BEFORE enumerating it.

foreach (var n in query) // THIS is when the filtering logic actually runs.
    Console.WriteLine(n); // Prints 2, 3, 4 — includes the 4 added after `query` was built!

// Immediate execution: Count() has to run right away to produce a number.
int count = numbers.Where(n => n > 1).Count(); // Executes THIS call, doesn't defer.

// Re-execution on every enumeration — a common trap:
var expensiveQuery = numbers.Where(n => { Console.WriteLine("Filtering..."); return n > 1; });
foreach (var n in expensiveQuery) { }  // Prints "Filtering..." for each element — once.
foreach (var n in expensiveQuery) { }  // Prints "Filtering..." AGAIN — the whole query re-runs.
```

Seeing `4` appear in the first loop’s output despite being added *after* `query` was declared is the clearest demonstration of deferred execution: `query` isn’t a snapshot of the filtered results at the moment it was written — it’s a re-runnable description that reflects whatever `numbers` contains at the moment it’s actually enumerated.
