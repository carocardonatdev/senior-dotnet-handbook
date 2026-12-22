---
title: What is PLINQ, and when does AsParallel make a query slower?
level: mid
summary: PLINQ runs a LINQ to Objects query on several cores. It helps with many items and expensive work per item. With small collections, trivial operations or a need to keep the order, it can be slower than normal LINQ.
tags: [plinq, linq, parallelism]
related: [csharp/parallel-or-async, csharp/what-is-deferred-execution]
---

`AsParallel()` divides the source into partitions, processes each one on a different thread and merges the results. Dividing, coordinating and merging have a cost, and the work must be large enough to pay for it.

It is only for data **in memory**. Adding it to an EF Core query does not make the database faster. It brings the rows to the application and processes them there.

- **Order:** results arrive in any order unless you use `AsOrdered()`, which costs performance.
- **Shared state:** `ForAll(x => total += x)` loses additions, because several threads write at once. Use `Sum` or `Aggregate`.
- **Sequential by decision:** PLINQ may choose not to parallelise a query if its shape suggests that it would be slower.

## Example

```csharp
var scores = applications
    .AsParallel()
    .WithDegreeOfParallelism(4)
    .WithCancellation(cancellationToken)
    .Select(a => new { a.Id, Score = riskModel.Evaluate(a) }) // expensive, and has no side effects
    .Where(x => x.Score > 0.8)
    .ToList();
```

## Likely follow-up

**What happens if one item throws an exception?** You receive an `AggregateException`, since several threads may have failed. Other items may already have been processed.

**PLINQ or `Parallel.ForEach`?** PLINQ when you transform data and want a result. `Parallel.ForEach` when you execute an action for each item.

**How do you decide if it is worth it?** By measuring with BenchmarkDotNet and realistic data, and remembering that the server has other requests to attend to.

## Official documentation

- [Introduction to PLINQ](https://learn.microsoft.com/dotnet/standard/parallel-programming/introduction-to-plinq)
- [Potential pitfalls with PLINQ](https://learn.microsoft.com/dotnet/standard/parallel-programming/potential-pitfalls-with-plinq)
- [Understanding speedup in PLINQ](https://learn.microsoft.com/dotnet/standard/parallel-programming/understanding-speedup-in-plinq)
