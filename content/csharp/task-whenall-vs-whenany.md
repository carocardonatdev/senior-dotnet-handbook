---
title: What is the difference between Task.WhenAll() and Task.WhenAny()?
level: junior
summary: Task.WhenAll() completes only once EVERY given task has finished, giving you all their results together; Task.WhenAny() completes as soon as THE FIRST of the given tasks finishes, giving you just that one — the rest keep running in the background.
tags: [csharp, async-await, task]
related: [csharp/when-to-use-task-whenall]
---

Both take a collection of concurrently-running `Task`s and return a single `Task` you can `await`, but they wait for different conditions:

- **`Task.WhenAll(...)`** completes only when **all** of the given tasks have completed — `await`ing it gives you an array of every task’s result (or throws if any of them faulted). Right tool when you need every result before proceeding.
- **`Task.WhenAny(...)`** completes as soon as **the first** of the given tasks finishes — `await`ing it gives you back that one completed `Task` (you then typically `await` it again to get its actual result/exception). The other tasks are **not** cancelled automatically — they keep running in the background unless you explicitly cancel them.

`WhenAny` is useful for patterns like: **timeouts** (race an operation against a `Task.Delay`, and react to whichever finishes first), or **“take whichever result comes back fastest”** (query several redundant sources and use the first one to respond).

## Where and how is this used in practice?

```csharp
// WhenAll — need EVERY result before continuing.
Task<string> dataTask = FetchDataAsync();
Task<int> countTask = FetchCountAsync();
await Task.WhenAll(dataTask, countTask); // Waits for BOTH.
Console.WriteLine($"{dataTask.Result} - {countTask.Result}"); // Both are ready here.

// WhenAny — implementing a timeout pattern.
async Task<string> FetchWithTimeoutAsync(HttpClient client, string url, TimeSpan timeout)
{
    Task<string> fetchTask = client.GetStringAsync(url);
    Task timeoutTask = Task.Delay(timeout);

    Task completedFirst = await Task.WhenAny(fetchTask, timeoutTask); // Whichever finishes FIRST.

    if (completedFirst == timeoutTask)
        throw new TimeoutException("Request took too long.");

    return await fetchTask; // The actual fetch WAS the one that finished first — get its result.
}
```

`FetchWithTimeoutAsync` demonstrates `WhenAny`’s signature use case: it doesn’t wait for the real request AND the delay both to finish (that would defeat the purpose of a timeout) — it reacts the instant whichever one finishes *first*, which is exactly the “race two operations against each other” pattern `WhenAll` isn’t designed for.
