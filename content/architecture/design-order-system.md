---
title: Design an order system for a sale with 50 times the usual traffic. Where do you start?
level: senior
summary: Clarify the requirements and numbers first. Then accept orders quickly, put them in a durable queue and process them at a rate the database and payment provider can sustain. Protect stock, because that is where the contention is.
tags: [system-design, scalability, messaging]
related: [architecture/saga-pattern, aspnet-core/idempotent-post]
---

**1. Ask before drawing.** How many orders per second at the peak? Can we sell more than we have? How long may the confirmation take? Assume 20 orders per second normally and 1,000 at the peak, with no overselling.

**2. Separate reads and writes.** Most of the traffic is people looking. A CDN and a cache serve the catalogue without reaching the database.

**3. Absorb the peak.** The API validates, stores the order as pending, answers `202` and lets workers continue from a queue. The queue grows for a few minutes instead of the system failing.

**4. Protect the stock.** Thousands of requests for one product compete for one row. A conditional update avoids overselling without reading first.

**5. Expect failures.** Idempotency keys for repeated clicks, the outbox pattern for events and a limit on concurrent calls to the payment provider.

## Example

```sql
UPDATE dbo.Stock
SET Available = Available - @quantity
WHERE ProductId = @productId AND Available >= @quantity;
-- 0 rows affected means it is sold out
```

## Likely follow-up

**That row becomes the bottleneck. What now?** Split the stock of the popular product into several rows and choose one at random, or reserve it in batches. Another option is a waiting room that lets people in at a controlled rate.

**How do you know it will hold?** A load test with realistic data and the same mix of traffic before the date, and a plan of what to switch off if it does not.
