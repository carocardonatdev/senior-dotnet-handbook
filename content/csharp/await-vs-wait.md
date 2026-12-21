---
title: What is the difference between await MethodAsync() and MethodAsync().Wait()?
level: junior
summary: await suspends the current method without blocking the underlying thread and correctly propagates exceptions; .Wait() BLOCKS the calling thread until the task completes, and wraps any exception in an AggregateException — and can deadlock in UI/ASP.NET contexts with a SynchronizationContext.
tags: [csharp, async-await, task]
related: [csharp/how-async-await-works, csharp/task-vs-thread]
---

Both wait for a `Task` to complete, but they differ in a way that matters a great deal in practice:

- **`await`** suspends the *current async method* at that point, **without blocking the underlying thread** — the thread is freed to do other work while the task is in progress, and execution resumes from after the `await` once it completes. If the task faulted, `await` **rethrows the original exception directly**, preserving its type for normal `catch` handling.
- **`.Wait()`** (or `.Result` for `Task<T>`) **synchronously blocks the calling thread** until the task completes — the thread sits idle, doing nothing, for the entire duration. If the task faulted, the exception is wrapped in an **`AggregateException`**, requiring callers to unwrap it (or check `.InnerException`) to get at the original exception type, rather than catching it directly.

The more serious problem with `.Wait()`/`.Result` is **deadlock risk** in contexts with a `SynchronizationContext` (classic ASP.NET, WPF, WinForms UI threads): calling `.Wait()` on the UI thread blocks that thread while it waits for the task to complete — but the task’s continuation (the code after its own internal `await`) may need to resume back on that *same* UI thread, which is now blocked waiting for it. Neither side can proceed — a deadlock. `await` avoids this because it doesn’t block the thread that would be needed for the continuation to resume.

## Where and how is this used in practice?

```csharp
public async Task<string> FetchDataAsync() => await Task.FromResult("data");

// Recommended: await — non-blocking, exception surfaces directly, no deadlock risk.
public async Task UseAwaitAsync()
{
    try
    {
        string data = await FetchDataAsync(); // Thread is free while this is pending.
    }
    catch (InvalidOperationException ex) // Catches the ORIGINAL exception type directly.
    {
        Console.WriteLine(ex.Message);
    }
}

// Discouraged: .Wait() / .Result — blocks the calling thread, can deadlock in UI/ASP.NET contexts.
public void UseWaitBlocking()
{
    try
    {
        FetchDataAsync().Wait(); // BLOCKS this thread entirely until completion.
    }
    catch (AggregateException ex) // Must unwrap — the real exception is ex.InnerException.
    {
        Console.WriteLine(ex.InnerException?.Message);
    }
}
```

The general rule in modern C# is **“async all the way down”**: once a call chain starts using `async`/`await`, avoid mixing in synchronous blocking (`.Wait()`, `.Result`) anywhere in that chain — doing so reintroduces exactly the thread-blocking and deadlock risk that `async`/`await` exists to eliminate in the first place.
