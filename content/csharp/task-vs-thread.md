---
title: What is the difference between a Task and a Thread?
level: junior
summary: A Thread is a real, OS-level unit of execution — a scarce, relatively expensive resource; a Task is a higher-level abstraction representing a unit of (possibly asynchronous) work, which may or may not use a dedicated thread, and is typically scheduled onto a shared thread pool.
tags: [csharp, async-await, task, threading]
related: [csharp/what-is-a-task, csharp/does-async-create-a-new-thread]
---

- **`Thread`** is a real, **operating-system-level** execution context — creating one allocates a genuine OS thread, with its own call stack (typically ~1 MB by default) and scheduling overhead. Threads are a **scarce, relatively expensive** resource — an application can realistically only run a few thousand of them at once before overhead (memory, context-switching cost) becomes a real problem.
- **`Task`** is a **higher-level abstraction** representing a unit of work that may complete asynchronously — it does **not** necessarily correspond to a dedicated thread. A `Task` representing CPU-bound work is typically scheduled onto the shared **thread pool** (reusing a small set of threads across many tasks); a `Task` representing I/O (a network call, a file read) often uses **no thread at all** while the operation is in progress — the OS handles it asynchronously, and a thread only gets involved briefly to handle the completion callback.

This is exactly why `Task`-based asynchronous code scales to handling thousands of concurrent operations (e.g. a web server serving many simultaneous requests), while spawning one dedicated `Thread` per operation would exhaust available threads long before reaching that same scale.

## Where and how is this used in practice?

```csharp
// Thread — a real, dedicated OS thread, relatively expensive, blocks while waiting.
Thread thread = new Thread(() =>
{
    Thread.Sleep(1000); // BLOCKS this entire dedicated thread for 1 second, doing nothing useful.
    Console.WriteLine("Thread finished.");
});
thread.Start();

// Task with Task.Delay — no dedicated thread sits blocked for the 1 second.
async Task RunAsync()
{
    await Task.Delay(1000); // The underlying wait uses a TIMER, not a blocked thread.
    Console.WriteLine("Task finished.");
}
await RunAsync();

// Task.Run explicitly schedules CPU-bound work onto the THREAD POOL (a Task, using a pooled thread).
Task<int> cpuTask = Task.Run(() =>
{
    int sum = 0;
    for (int i = 0; i < 1_000_000; i++) sum += i; // Genuine CPU work — DOES need a thread.
    return sum;
});
int result = await cpuTask;
```

Spinning up 10,000 `Thread`s to handle 10,000 concurrent web requests would exhaust system resources quickly; 10,000 `Task`s representing those same requests’ I/O-bound work (mostly waiting on a database or another service) can be handled by a small, shared thread-pool, precisely because a `Task` waiting on I/O doesn’t need a thread dedicated to it for the duration of that wait.
