---
title: Design a URL shortener.
level: mid
summary: It is a key-value lookup with many more reads than writes. The interesting parts are how to generate unique short codes, how to make redirects fast and how to count clicks without slowing them down.
tags: [caching, key-generation, scalability]
related: [system-design/estimating-capacity, aspnet-core/caching-strategy]
---

**Requirements:** create a short link, redirect, count visits. Links do not change. Assume 1 million new links per day and 100 reads for each one.

**Numbers:** about 12 writes and 1,200 reads per second. With 500 bytes per link, around 180 GB per year.

**Code generation**

| Option | Advantage | Problem |
| --- | --- | --- |
| Random, 7 characters | Hard to guess | Check for collisions with a unique index |
| Counter in base 62 | Never collides | Predictable, so people can go through your links |
| Hash of the address | The same address gives the same code | Collisions when you shorten it |

With 62 characters, 7 positions give 3.5 trillion combinations. I would choose random codes and retry in the rare case of a collision.

**Redirect:** look in the cache and then in the database. Since links never change, they can stay in the cache for a long time.

**Visits:** publish an event and answer immediately. A separate process adds them up. Losing a few visits is acceptable, while a slow redirect is not.

## Likely follow-up

**`301` or `302`?** With `301` (permanent) the browser remembers the destination and may not come back, so you lose visits. Use `302` if you need statistics or want to be able to disable a link.

**What about abuse?** Limit creation per user, check addresses against lists of dangerous sites and make it possible to block a link quickly. Mentioning it without being asked is a sign of seniority.
