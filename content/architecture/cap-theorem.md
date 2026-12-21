---
title: What does the CAP theorem mean in practice?
level: mid
summary: When the network between replicas fails, you must choose between answering with possibly old data and refusing to answer. Partitions will happen, so the real choice is what to sacrifice during one, and it can differ for each operation.
tags: [consistency, availability, distributed-systems]
related: [data-access/isolation-levels, architecture/saga-pattern]
---

CAP stands for consistency, availability and partition tolerance. "Choose two of three" is misleading, since nobody can opt out of network failures.

- **Prefer consistency** when a wrong answer costs more than no answer, as with payments or the last seat on a flight.
- **Prefer availability** when an old answer is acceptable, as with a catalogue or a number of likes.

Even without failures there is a trade between **latency** and consistency, because confirming a write in several regions takes time. That affects you every day, while partitions are rare.

## Likely follow-up

**Where do you see this in Azure?** Cosmos DB lets you choose among five consistency levels, from strong to eventual. Session, the default, guarantees that a user reads their own writes, which is what most applications need.

**A user saves and the change does not appear. What happened?** They probably read from a replica that was still behind. Read from the primary right after a write, or show the saved value without querying again.
