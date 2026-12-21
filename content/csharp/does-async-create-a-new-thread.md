---
title: Does an async method automatically create a new thread?
level: junior
summary: No — marking a method async doesn't spawn a new thread by itself. What actually happens depends on what's being awaited: I/O-bound awaits (network, file, database calls) typically use no dedicated thread at all; only explicit CPU-bound work via Task.Run uses the thread pool.
tags: [csharp, async-await, threading]
related: [csharp/task-vs-thread, csharp/how-async-await-works]
---

No. The `async` keyword by itself doesn’t create a thread — it just tells the compiler to transform the method into a state machine that can suspend and resume at `await` points. Whether a thread gets involved at all, and how, depends entirely on **what’s actually being awaited**:

- **Awaiting I/O-bound work** (`HttpClient.GetAsync`, `File.ReadAllTextAsync`, a database call, `Task.Delay`) typically uses **no dedicated thread while waiting**. The operation is handed off to the OS (via I/O completion ports on Windows, or equivalent mechanisms), and the calling thread is released back to the thread pool to do other work in the meantime. When the I/O completes, a thread-pool thread picks up execution again from after the `await` — but no thread was ever sitting blocked, dedicated to that one operation, for its duration.
- **Awaiting `Task.Run(...)`** — explicitly scheduling CPU-bound work — genuinely *does* use a thread-pool thread, because actual computation has to happen somewhere; this is the one common case where an `async`/`await` chain does involve dedicated thread usage for the work itself.

The common misconception is treating `async` as “runs on a background thread automatically” — for I/O-bound code (the overwhelming majority of real-world `async`/`await` usage: web requests, database queries, file access), that’s simply not what happens.

## Where and how is this used in practice?

```csharp
// I/O-bound async — NO dedicated thread sits blocked waiting for the network response.
public async Task<string> FetchAsync(HttpClient client, string url)
{
    Console.WriteLine($"Calling on thread {Environment.CurrentManagedThreadId}");
    string result = await client.GetStringAsync(url); // No thread dedicated to "waiting" here.
    Console.WriteLine($"Resuming on thread {Environment.CurrentManagedThreadId}"); // Often a DIFFERENT thread.
    return result;
}

// CPU-bound work explicitly offloaded to the thread pool via Task.Run — THIS uses a real thread.
public async Task<int> ComputeAsync()
{
    return await Task.Run(() =>
    {
        int sum = 0;
        for (int i = 0; i < 100_000_000; i++) sum += i; // Genuine computation — needs a thread.
        return sum;
    });
}
```

The two `Console.WriteLine` calls in `FetchAsync` frequently print **different** thread IDs — which confirms no single thread was dedicated to and blocked on the wait; execution resumed on whatever thread-pool thread happened to be available when the response arrived, not necessarily the one that started the call.
