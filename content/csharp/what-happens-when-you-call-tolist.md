---
title: What happens when you call ToList()?
level: junior
summary: ToList() immediately enumerates the entire source sequence and copies every resulting element into a brand-new List<T> — converting a deferred, re-runnable query into a fixed, in-memory snapshot that won't change even if the original source does.
tags: [csharp, linq, deferred-execution]
related: [csharp/when-does-a-linq-query-execute, csharp/what-is-deferred-execution]
---

`.ToList()` does two things at the exact moment it’s called:

1. **Forces immediate execution** of whatever deferred query precedes it — every `Where`, `Select`, `OrderBy` in the chain runs right now, fully, for the entire sequence.
2. **Materializes the results into a brand-new `List<T>`** — a real, concrete, in-memory collection holding a **snapshot** of whatever the query produced at that specific moment.

That snapshot is disconnected from the original source going forward: mutating the source sequence afterward has **no effect** on the already-materialized list, and re-reading the list doesn’t re-run any of the original filtering/projection logic — it just returns whatever was captured at the time `.ToList()` ran.

This is the key difference from a deferred query variable: a deferred `IEnumerable<T>` re-executes its logic fresh on every enumeration and reflects the source’s *current* state each time; a `List<T>` produced by `.ToList()` is fixed the moment it’s created and never changes on its own.

## Where and how is this used in practice?

```csharp
List<int> source = new() { 1, 2, 3 };

var deferredQuery = source.Where(n => n > 1); // Deferred — re-runs on each enumeration.
List<int> snapshot = source.Where(n => n > 1).ToList(); // Executed and captured RIGHT NOW.

source.Add(4); // Mutate the source AFTER both were set up.

Console.WriteLine(string.Join(",", deferredQuery)); // "2,3,4" — re-ran, sees the new element.
Console.WriteLine(string.Join(",", snapshot));       // "2,3" — frozen at the moment ToList() ran.

// Common reason to force materialization: avoid re-running an EXPENSIVE query multiple times.
var expensive = database.Orders.Where(o => o.Total > 1000); // Deferred — a DB query, not yet run.
List<Order> results = expensive.ToList(); // Runs the DB query ONCE, right here.
foreach (var order in results) { /* ... */ }   // Iterates the in-memory list — no extra DB calls.
foreach (var order in results) { /* ... */ }   // Iterates it AGAIN — still no extra DB calls.
```

Calling `.ToList()` once and reusing the result, rather than iterating a deferred `IQueryable<T>` multiple times, is a common and deliberate performance choice specifically because each enumeration of a deferred database query would otherwise re-issue the query against the database — materializing once with `.ToList()` runs it exactly one time and keeps the rest of the code working against a cheap, in-memory snapshot.
