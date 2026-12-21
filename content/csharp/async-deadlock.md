---
title: Why can calling .Result on a task freeze an application?
level: senior
summary: Blocking holds the thread that the continuation needs. With a synchronization context that is a deadlock. Without one, as in ASP.NET Core, it leads to thread pool starvation under load.
tags: [async, deadlock, threads]
related: [csharp/what-await-does]
---

There are two different failures behind the same line of code.

**Deadlock.** UI frameworks and classic ASP.NET have a synchronization context that runs continuations one at a time. `.Result` blocks that context while the awaited method waits to get back onto it. Neither can move.

**Thread pool starvation.** ASP.NET Core has no synchronization context, so the classic deadlock does not occur. Each blocked call still holds a pool thread. Under load, requests consume threads faster than the pool adds them, and latency climbs while CPU usage stays low.

## Example

```csharp
// Blocks a thread for the whole call
public Customer Get(int id) => client.GetCustomerAsync(id).Result;

// Async all the way up
public Task<Customer> GetAsync(int id) => client.GetCustomerAsync(id);
```

## Likely follow-up

**How would you confirm starvation in production?** Watch the thread pool counters with `dotnet-counters`: a growing thread count and queue length with low CPU is the typical signature. Then capture stacks with `dotnet-stack` or a dump and look for many threads blocked in `Task.Wait` or `GetResult`.

**Does `ConfigureAwait(false)` solve it?** It can avoid the deadlock when every await in the chain uses it, which is why libraries do. It does nothing for starvation, because the thread is still blocked.
