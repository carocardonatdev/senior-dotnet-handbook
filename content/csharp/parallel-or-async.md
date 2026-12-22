---
title: When do you use Parallel.ForEach, Parallel.ForEachAsync or Task.WhenAll?
level: mid
summary: Parallel.ForEach for work that uses the processor, Parallel.ForEachAsync for many I/O operations with a limit, and Task.WhenAll for a few independent operations. The key is whether the work computes or waits.
tags: [tpl, parallelism, concurrency, async]
related: [csharp/task-whenall-vs-whenany, live-coding/limited-concurrency, csharp/threadpool-starvation]
---

**Concurrency** is having several operations in progress. **Parallelism** is running several at the same instant, on several cores. A web API waiting for ten HTTP responses is concurrent, and may use no thread at all while it waits.

| Tool | Work | Limit |
| --- | --- | --- |
| `Task.WhenAll` | A few asynchronous operations | None: they all start |
| `Parallel.ForEachAsync` | Many asynchronous operations | You choose it. By default, the number of cores |
| `Parallel.For` / `ForEach` | Computation: images, calculations | Uses the cores available |

**The classic mistake:** passing an `async` lambda to `Parallel.ForEach`. It becomes `async void`. The loop ends before the work does, and exceptions can bring down the process.

Parallel is not always faster. With few items or very little work in each, dividing and coordinating costs more than it saves.

## Example

```csharp
// CPU: each thread has its own subtotal, and they are added at the end
long total = 0;
Parallel.ForEach(files,
    () => 0L,
    (file, _, subtotal) => subtotal + CountWords(file),
    subtotal => Interlocked.Add(ref total, subtotal));

// I/O: at most 20 calls at a time
await Parallel.ForEachAsync(customerIds,
    new ParallelOptions { MaxDegreeOfParallelism = 20, CancellationToken = cancellationToken },
    async (id, token) => await SyncCustomerAsync(id, token));
```

## Likely follow-up

**Would you use `Parallel.ForEach` in an API request?** Rarely. It takes threads from other requests. Heavy computation belongs in a background worker.

**Why not lock a shared total inside the loop?** It is correct, but the threads spend their time waiting for each other. A subtotal per thread needs synchronisation only once per thread.

## Official documentation

- [Parallel programming in .NET](https://learn.microsoft.com/dotnet/standard/parallel-programming/)
- [Potential pitfalls in data and task parallelism](https://learn.microsoft.com/dotnet/standard/parallel-programming/potential-pitfalls-in-data-and-task-parallelism)
- [Write a Parallel.ForEach loop with partition-local variables](https://learn.microsoft.com/dotnet/standard/parallel-programming/how-to-write-a-parallel-foreach-loop-with-partition-local-variables)
