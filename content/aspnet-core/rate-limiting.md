---
title: How would you implement rate limiting in an API that runs on several instances?
level: senior
summary: Choose who is being limited and which algorithm fits. The built-in middleware counts per instance, so a strict global limit needs a shared counter or a gateway in front.
tags: [rate-limiting, scalability, security]
related: [aspnet-core/middleware-order, aspnet-core/resilient-http-calls]
---

| Algorithm | Behaviour | Good for |
| --- | --- | --- |
| Fixed window | N per minute, resets at once | Simple quotas |
| Sliding window | Smooths the edge between windows | Avoiding bursts at the reset |
| Token bucket | Allows short bursts, then a steady rate | Public APIs |
| Concurrency | N at the same time | Protecting a slow resource |

Partition by something the caller cannot easily change: the authenticated user or the API key, and the IP address only for anonymous traffic. Many people can share one address behind a company network.

With four instances and a limit of 100 per instance, a client may reach 400. For protection against overload that is often fine. For a quota someone pays for it is not, and the count must be kept in one place, such as API Management or Redis.

## Example

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("per-user", context => RateLimitPartition.GetTokenBucketLimiter(
        context.User.Identity?.Name ?? context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new TokenBucketRateLimiterOptions
        {
            TokenLimit = 50,
            TokensPerPeriod = 10,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1)
        }));
});
```

## Likely follow-up

**What should the client receive?** A `429` with a `Retry-After` header, so that well-behaved clients know when to try again. Document the limits, and measure rejections to notice when a legitimate customer is affected.
