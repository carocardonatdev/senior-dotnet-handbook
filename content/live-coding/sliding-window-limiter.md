---
title: Write a rate limiter that allows N requests per user in any one-minute period.
level: senior
summary: Keep the times of the recent requests of each user in a queue. Discard the old ones, and allow the request if fewer than N remain.
tags: [rate-limiting, concurrency, queue]
related: [aspnet-core/rate-limiting, system-design/distributed-rate-limiter]
---

**Ask first:** One server or several? Does a rejected request count? How many users?

"In any period" rules out a simple counter that resets every minute, since that would allow 2N requests around the change of minute.

## Example

```csharp
public sealed class SlidingWindowLimiter(int limit, TimeSpan window, TimeProvider time)
{
    private readonly ConcurrentDictionary<string, Queue<DateTimeOffset>> _requests = new();

    public bool TryAcquire(string user)
    {
        var now = time.GetUtcNow();
        var recent = _requests.GetOrAdd(user, _ => new Queue<DateTimeOffset>());

        lock (recent)
        {
            while (recent.TryPeek(out var oldest) && now - oldest >= window)
            {
                recent.Dequeue();
            }

            if (recent.Count >= limit)
            {
                return false;
            }

            recent.Enqueue(now);
            return true;
        }
    }
}
```

The lock is per user, so users do not wait for each other. `TimeProvider` lets you test it without waiting a minute.

**Cost:** O(1) on average per request. Memory is up to N times per user.

## Likely follow-up

**What problem does this code have in production?** Users who never return stay in the dictionary, so memory grows. Remove inactive ones periodically. That is not trivial either, because someone may be using the queue you are removing.

**With a limit of 10,000 per minute it uses a lot of memory. What would you do?** Use a token bucket, which stores only a number and a date per user, and accept that it allows short bursts.
