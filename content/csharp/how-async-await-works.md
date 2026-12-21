---
title: How does async/await work?
level: junior
summary: async marks a method as containing asynchronous operations; await suspends that method at a specific point until the awaited Task completes, freeing up the current thread in the meantime rather than blocking it — execution resumes later, often on a different thread.
tags: [csharp, async-await]
related: [csharp/what-is-a-task, csharp/does-async-create-a-new-thread]
---

`async`/`await` let you write code that performs asynchronous, potentially long-running operations (I/O, network calls, waiting on another `Task`) in a style that reads like ordinary sequential code, without manually managing callbacks or blocking a thread while waiting.

- **`async`** marks a method as containing one or more `await` expressions. It doesn’t make the method run on a new thread by itself — it enables the compiler to transform the method’s body into a **state machine** that can pause and resume at each `await` point.
- **`await`** suspends execution of the *current async method* at that point, until the awaited `Task` completes. Crucially, this suspension does **not block the underlying thread** — the thread is released back to do other work (handle another web request, respond to UI input) while the awaited operation is in progress. When the `Task` completes, execution of the method resumes from right after the `await` — potentially on a different thread than it started on (unless a `SynchronizationContext`, like a UI thread’s, requires resuming on the original one).

Under the hood, the compiler rewrites an `async` method into a state machine that captures local variables and “where to resume” at each `await`, roughly analogous to how `yield return` compiles an iterator method — you write sequential-looking code, and the compiler handles the mechanics of suspending and resuming it around asynchronous operations.

## Where and how is this used in practice?

```csharp
public async Task<string> FetchDataAsync(HttpClient client, string url)
{
    Console.WriteLine("Starting request...");
    string result = await client.GetStringAsync(url); // Suspends HERE — thread is freed meanwhile.
    Console.WriteLine("Request completed, resuming...");
    return result;
}

public async Task ProcessAsync()
{
    var client = new HttpClient();
    string data = await FetchDataAsync(client, "https://example.com"); // Awaiting another async method.
    Console.WriteLine($"Got {data.Length} characters.");
}
```

While `client.GetStringAsync(url)` is waiting on the network, the thread that called `FetchDataAsync` is **not** sitting idle blocked on that call — it’s returned to the thread pool (or, for a web server, free to handle another incoming request) until the HTTP response actually arrives, at which point execution resumes from right after that `await` line. This is exactly why `async`/`await` scales dramatically better than synchronous blocking I/O for server applications handling many concurrent requests — threads aren’t tied up waiting.
