---
title: An API becomes very slow under load, but the CPU is almost idle. What do you suspect?
level: senior
summary: Thread pool starvation. Threads are blocked waiting, usually because of .Result or .Wait() on asynchronous code, and none are left for new requests. Confirm it with dotnet-counters and find the blocking call with dotnet-stack.
tags: [thread-pool, performance, diagnostics, async]
related: [csharp/async-deadlock, csharp/await-vs-wait, azure/production-incident]
---

A blocked thread does nothing, but it is not available either. Requests wait for a free thread. .NET adds more, but gradually, so a burst of traffic is faster than the growth of the pool.

This explains the strange symptom: high response times with low CPU.

**How to confirm it**

1. `dotnet-counters`: `dotnet.thread_pool.thread.count` rises without stopping while the CPU stays low. The queue length may also be above zero.
2. `dotnet-stack`: many threads show the same call waiting.
3. `dotnet-trace`, if the blocking is occasional. Since .NET 9 there is a `WaitHandleWait` event that shows who blocked.

**Usual causes:** `.Result`, `.Wait()`, `GetAwaiter().GetResult()`, synchronous database calls, `Thread.Sleep` and a `lock` held during slow work.

## Example

```bash
dotnet-counters monitor -n Orders.Api
dotnet-stack report -n Orders.Api
```

```csharp
// Occupies a thread for the whole call
var customer = client.GetCustomerAsync(id).Result;

// Returns the thread while it waits
var customer = await client.GetCustomerAsync(id, cancellationToken);
```

## Likely follow-up

**Is it the same as a deadlock?** No. In a deadlock nobody advances. Here everything advances, slowly, and recovers when the load drops. ASP.NET Core has no synchronisation context, so the classic `.Result` deadlock does not occur, but starvation does.

**Can you fix it with `ThreadPool.SetMinThreads`?** It relieves the symptom while you prepare the real solution. It costs memory, and the problem returns with more traffic.

## Official documentation

- [Debug ThreadPool starvation](https://learn.microsoft.com/dotnet/core/diagnostics/debug-threadpool-starvation)
- [ASP.NET Core best practices: avoid blocking calls](https://learn.microsoft.com/aspnet/core/fundamentals/best-practices#avoid-blocking-calls)
- [Synchronous wrappers for asynchronous methods](https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/synchronous-wrappers-for-asynchronous-methods)
