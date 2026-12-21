---
title: Design a rate limiter shared by 50 API servers.
level: senior
summary: Keep the counters in Redis and update them with an atomic operation. Decide what happens when Redis fails, and reduce the cost of a network call per request with a local allowance.
tags: [rate-limiting, redis, distributed-systems]
related: [aspnet-core/rate-limiting, live-coding/sliding-window-limiter]
---

**Requirements to clarify:** by user, key or address; a strict limit or an approximate one; one region or several.

**Basic design:** each server asks Redis before processing. Reading the counter and then writing it has a race condition, so do both in one atomic step, with a small script or an increment operation with expiry.

**Algorithm:** a token bucket stores two values per user, the available tokens and the last update. It allows short bursts, uses little memory and is easy to explain to customers.

**Decisions that matter**

- **If Redis does not answer,** do you allow or reject? To protect against overload, allow and use a local limit in the meantime. For a login endpoint, prefer to reject.
- **Latency.** Each server can reserve 50 tokens at once and use them locally. It makes fewer calls, and in exchange the limit is slightly less exact.
- **Popular keys.** One customer with enormous traffic always goes to the same Redis node. The local allowance helps here too.

## Example

```text
request -> local allowance > 0 ?  yes -> process
                                  no  -> ask Redis for 50 more (atomic)
                                         granted -> process
                                         denied  -> 429 with Retry-After
```

## Likely follow-up

**Do you need to build it?** Azure API Management and most gateways include it. Build your own if you need rules the gateway cannot express, such as limits by the cost of each operation.

**How do you deal with several regions?** An exact global limit needs a call between continents for each request. Divide the limit among regions, or synchronise the counters every few seconds and accept a small excess.
