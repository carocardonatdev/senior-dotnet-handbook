---
title: What happens to the thread when you await a task?
level: mid
summary: If the task is not finished, the method returns to its caller and the thread is free to do other work. The rest of the method runs later, when the task completes.
tags: [async, threads, task]
related: [csharp/async-deadlock]
---

`await` does not start a thread, and it does not block one. The compiler turns the method into a state machine. At each `await` there are two paths:

1. The task is already complete, so execution continues synchronously.
2. The task is pending, so the method registers the remaining code as a continuation and returns.

During real I/O, such as a database query, no thread is waiting for the answer. That is why async lets a web server handle more concurrent requests. It does not make any single query faster.

## Example

```csharp
public async Task<Order?> GetOrderAsync(int id, CancellationToken cancellationToken)
{
    // The request thread goes back to the pool while SQL Server works.
    return await db.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
}
```

## Likely follow-up

**When would you use `Task.Run`?** For CPU-bound work that must not hold the current thread, mostly in desktop apps. In an ASP.NET Core action it only moves the work from one pool thread to another, so it adds overhead without adding capacity.
