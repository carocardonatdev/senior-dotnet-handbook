---
title: How do you estimate the size of a system during an interview?
level: mid
summary: Round everything and calculate three things: requests per second, storage per year and the peak. You need the order of magnitude, because that is what changes the design.
tags: [estimation, scalability, storage]
related: [system-design/how-to-run-the-interview, architecture/vertical-or-horizontal-scaling]
---

Numbers worth remembering:

- A day has about **100,000 seconds** (86,400, rounded).
- One million requests per day is about **12 per second**.
- The peak is usually between 2 and 10 times the average.
- Reading from memory takes nanoseconds, a call inside a data centre under a millisecond, and between continents about 100 milliseconds.

## Example

```text
A system with 2 million orders per day

Writes:    2,000,000 / 100,000    = 20 per second
Peak:      20 x 10                = 200 per second
Reads:     50 per order           = 1,000 per second on average
Storage:   2 KB x 2 million       = 4 GB per day, about 1.5 TB per year
```

What you conclude from this matters more than the calculation:

- 200 writes per second is comfortable for **one** relational database. You do not need to split it.
- 1,000 reads per second, with much repetition, suggests a cache.
- 1.5 TB per year requires a plan for archiving old orders.

## Likely follow-up

**What would change with 100 times more?** 20,000 writes per second at the peak no longer fit comfortably on one server. That is when you would talk about partitioning, a queue in front of the writes and separate read models. Saying when your design stops working is one of the best things you can do.
