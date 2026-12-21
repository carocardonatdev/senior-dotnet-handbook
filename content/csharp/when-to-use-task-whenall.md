---
title: When would you use Task.WhenAll()?
level: junior
summary: Use Task.WhenAll() when you have several independent asynchronous operations that don't depend on each other's results, and want to run them concurrently and wait for all of them to finish together, rather than awaiting each one sequentially.
tags: [csharp, async-await, task]
related: [csharp/task-whenall-vs-whenany, csharp/how-async-await-works]
---

`Task.WhenAll(...)` takes a collection of `Task`s (already started, running concurrently) and returns a single `Task` that completes once **every** one of them has completed — awaiting that combined task waits for the whole group together, rather than one at a time.

The key benefit is **concurrency**: if you `await` several independent asynchronous calls one after another, each one starts only after the previous one has fully completed — the total time is the *sum* of each call’s duration. Starting all of them first (without awaiting immediately), then awaiting `Task.WhenAll(...)` on the whole group, lets them run **concurrently** — since they’re independent, the total time is closer to the *slowest single one*, not the sum of all of them.

`Task.WhenAll` is the right choice specifically when the operations are **independent of each other’s results** — none of them needs a value produced by another to start. If one operation’s input depends on another’s output, they have to run sequentially regardless, and `WhenAll` doesn’t apply.

## Where and how is this used in practice?

```csharp
async Task<string> FetchAsync(HttpClient client, string url) => await client.GetStringAsync(url);

// Sequential — each request waits for the PREVIOUS one to finish. Total time ~= sum of all three.
async Task FetchSequentiallyAsync(HttpClient client)
{
    string a = await FetchAsync(client, "https://api.example.com/a"); // Waits fully before starting b.
    string b = await FetchAsync(client, "https://api.example.com/b");
    string c = await FetchAsync(client, "https://api.example.com/c");
}

// Concurrent — all three start immediately, run in parallel. Total time ~= the SLOWEST of the three.
async Task FetchConcurrentlyAsync(HttpClient client)
{
    Task<string> taskA = FetchAsync(client, "https://api.example.com/a"); // Started, NOT awaited yet.
    Task<string> taskB = FetchAsync(client, "https://api.example.com/b"); // Also started immediately.
    Task<string> taskC = FetchAsync(client, "https://api.example.com/c"); // Also started immediately.

    string[] results = await Task.WhenAll(taskA, taskB, taskC); // Waits for ALL to complete, together.
}
```

If each of the three requests takes about 1 second, `FetchSequentiallyAsync` takes roughly 3 seconds total (one after another), while `FetchConcurrentlyAsync` takes roughly 1 second (all three running at the same time) — `Task.WhenAll` is exactly the tool for capturing that speedup whenever a batch of independent async operations doesn’t need to happen one after another.
