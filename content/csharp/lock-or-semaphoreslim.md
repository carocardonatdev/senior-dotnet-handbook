---
title: Why can't you await inside a lock, and what do you use instead?
level: mid
summary: A lock belongs to the thread that took it, and after an await the method may continue on another thread. Use SemaphoreSlim, which has no owner and can be awaited.
tags: [concurrency, threads, async]
related: [csharp/task-vs-thread, csharp/getoradd-race]
---

The compiler rejects `await` inside a `lock` block. The other reason is just as important: holding a lock during I/O makes every other thread wait for a slow operation.

- **`lock`** fits short sections that only touch memory.
- **`SemaphoreSlim`** with a count of one gives mutual exclusion around asynchronous work. With a higher count it limits how many operations run at once.
- **`Interlocked`** is enough for a counter or for swapping a reference.

## Example

```csharp
private readonly SemaphoreSlim _gate = new(1, 1);

public async Task<string> GetTokenAsync(CancellationToken cancellationToken)
{
    await _gate.WaitAsync(cancellationToken);
    try
    {
        if (_token is null || _token.ExpiresAt <= _clock.GetUtcNow())
        {
            _token = await RequestTokenAsync(cancellationToken);
        }

        return _token.Value;
    }
    finally
    {
        _gate.Release();
    }
}
```

`WaitAsync` is outside the `try` on purpose. If it is cancelled, the semaphore was never taken and must not be released.

## Likely follow-up

**Does this protect you with three instances of the service?** No. It only works inside one process. Across instances you need something shared, such as a unique constraint, optimistic concurrency or a distributed lock with an expiry.
