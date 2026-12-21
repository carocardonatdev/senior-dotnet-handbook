---
title: When does a LINQ query actually execute?
level: junior
summary: A LINQ query built from deferred operators executes the moment it's enumerated — a foreach, a call to a materializing method like ToList/ToArray/ToDictionary, or an aggregation like Count()/Sum()/First() — never at the line where the query itself is declared.
tags: [csharp, linq, deferred-execution]
related: [csharp/what-is-deferred-execution, csharp/what-happens-when-you-call-tolist]
---

For a query built from deferred operators (`Where`, `Select`, `OrderBy`, etc.), execution is triggered by whatever code actually **pulls elements out of the sequence**, not by the line where the query variable was assigned. Concretely, that means:

- **`foreach`** — pulling one element at a time via the enumerator, running the deferred logic incrementally, element by element, as the loop progresses.
- **Materializing methods** — `.ToList()`, `.ToArray()`, `.ToDictionary()`, `.ToHashSet()` — these immediately enumerate the entire query to build the concrete collection, executing all the deferred logic in one go, right there.
- **Aggregation/single-value methods** — `.Count()`, `.Sum()`, `.Average()`, `.First()`, `.FirstOrDefault()`, `.Any()`, `.Single()` — these also force immediate, full or partial enumeration (some, like `.First()`/`.Any()`, only need to enumerate until they find what they’re looking for, then stop).

Until one of these happens, a chain like `items.Where(...).Select(...).OrderBy(...)` is just a description — no filtering, projecting, or sorting has actually happened yet.

## Where and how is this used in practice?

```csharp
List<int> numbers = new() { 5, 3, 8, 1 };

// Nothing executes on this line — just builds a description of the pipeline.
var pipeline = numbers.Where(n => n > 2).OrderBy(n => n).Select(n => n * 10);

Console.WriteLine("Before enumeration"); // Prints first — pipeline hasn't run yet.

foreach (var value in pipeline)          // NOW the Where, OrderBy, and Select all actually run.
    Console.WriteLine(value);            // 30, 50, 80

// .ToList() forces immediate execution, right at this line.
List<int> materialized = numbers.Where(n => n > 2).OrderBy(n => n).ToList(); // Runs NOW, not later.

// .Count() forces execution too — has to see every matching element to produce the total.
int total = numbers.Where(n => n > 2).Count(); // Runs NOW.

// .First() only enumerates as far as it needs to — stops at the first match.
int firstBig = numbers.First(n => n > 4); // Runs NOW, but may stop before checking every element.
```

Recognizing exactly which call triggers execution matters for debugging performance and correctness issues alike — a query that “does nothing” when you’d expect a side effect (like a `Console.WriteLine` inside a `Select`) to have already run is almost always a deferred-execution surprise: the projection simply hasn’t been enumerated yet.
