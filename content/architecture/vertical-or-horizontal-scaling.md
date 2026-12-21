---
title: What is the difference between scaling up and scaling out?
level: junior
summary: Scaling up means a bigger machine. Scaling out means more machines. Scaling out goes further and tolerates failures, but it requires that any instance can serve any request.
tags: [scalability, stateless, load-balancing]
related: [architecture/cap-theorem, azure/choose-compute]
---

**Scaling up** needs no code changes, which makes it a good first step, especially for databases. It has a ceiling, usually involves a restart and leaves a single point of failure.

**Scaling out** needs a **stateless** application. Anything a later request needs must live outside the process:

| Kept in memory | Move it to |
| --- | --- |
| User session | Distributed cache or a signed cookie |
| Uploaded files | Blob storage |
| Scheduled jobs | One dedicated worker or a lock, so they do not run on every instance |

## Likely follow-up

**You add instances and it does not get faster. Why?** The limit is probably somewhere shared, usually the database. More instances then make it worse, because they open more connections. Find the bottleneck before scaling.
