---
title: Call an API for 1,000 IDs with at most 10 calls at a time, and return the results in order.
level: senior
summary: Use Parallel.ForEachAsync with a maximum degree of parallelism, and write each result in its own position of an array. That keeps the order without locks.
tags: [async, concurrency, semaphore]
related: [csharp/lock-or-semaphoreslim, csharp/task-whenall-vs-whenany]
---

**Ask first:** What should happen if one fails: stop everything, or return the rest? Does the API have a rate limit?

`Task.WhenAll` over the 1,000 calls starts them all at once. It can exhaust connections and get you blocked by the API. A `foreach` with `await` is safe but slow, because it makes one call at a time.

## Example

```csharp
static async Task<TResult[]> SelectAsync<TItem, TResult>(
    IReadOnlyList<TItem> items,
    Func<TItem, CancellationToken, Task<TResult>> operation,
    int maxConcurrency,
    CancellationToken cancellationToken)
{
    var results = new TResult[items.Count];
    var options = new ParallelOptions
    {
        MaxDegreeOfParallelism = maxConcurrency,
        CancellationToken = cancellationToken
    };

    await Parallel.ForEachAsync(Enumerable.Range(0, items.Count), options, async (i, token) =>
    {
        results[i] = await operation(items[i], token);
    });

    return results;
}
```

Each iteration writes to a different position, so there is no conflict between threads.

## Likely follow-up

**One call fails. What happens?** `Parallel.ForEachAsync` cancels the token, starts no more items and throws. To get partial results, catch the exception inside the lambda and store a success or an error in each position.

**How would you do it before .NET 6?** With a `SemaphoreSlim(10)`: wait before each call, release in `finally` and use `Task.WhenAll` on all the tasks.

**The limit is 10 per second, not 10 at a time. Is it the same?** No. If each call takes 100 ms, 10 at a time gives 100 per second. You need a rate limiter as well.
