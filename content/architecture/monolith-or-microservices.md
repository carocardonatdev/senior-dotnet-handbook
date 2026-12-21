---
title: When would you split a monolith into microservices?
level: mid
summary: When parts of the system need to be deployed, scaled or owned independently and that need outweighs the cost of a distributed system. Clear module boundaries should come first.
tags: [microservices, monolith, boundaries]
related: [architecture/outbox-pattern]
---

Good reasons are about independence: teams that block each other's releases, one component with very different scaling needs, or a part with stricter security or availability requirements.

Messy code is not a good reason. Splitting it replaces method calls with network calls and leaves the same coupling in place, now with partial failures.

What you take on:

- Data that used to change in one transaction becomes eventually consistent.
- Every call can be slow, fail or happen twice.
- You need distributed tracing, contract versioning and automated deployments from the first day.

A **modular monolith** is often the best intermediate step. Each module owns its tables and exposes a small interface, so extracting one later is a contained change.

## Likely follow-up

**Which part would you extract first?** One with a clear boundary, few incoming dependencies and a real benefit from being separate. Notifications are a common choice. Put a facade in front, move traffic gradually and keep a way back.

**How do you spot a distributed monolith?** Services must be deployed together, share a database, or need long chains of synchronous calls to answer one request.
