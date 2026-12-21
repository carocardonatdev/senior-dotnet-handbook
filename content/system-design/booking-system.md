---
title: Design a booking system where the same slot can never be sold twice.
level: senior
summary: The guarantee must be in the database, not in the application. A unique constraint per slot prevents double booking, and a temporary hold with an expiry covers the time the customer takes to pay.
tags: [concurrency, consistency, transactions]
related: [data-access/isolation-levels, live-coding/merge-intervals]
---

**Requirements to clarify:** fixed slots (cinema seats) or free ranges (meeting rooms), how long a hold lasts, whether overbooking is allowed.

**Why checking first is not enough:** two requests can ask "is it free?", both get "yes" and both book. This race appears in almost all incorrect solutions.

**With fixed slots,** a unique index on the event and the seat. The second insert fails, and the customer sees that the seat is taken.

**Hold and payment**

1. Hold the seat for ten minutes: `held`, with an expiry date.
2. The customer pays with an idempotency key.
3. If the payment succeeds, change it to `sold`, but only if the hold is still theirs.
4. If it expires, another customer can take it.

## Example

```sql
-- Takes the seat if it is free or its hold has expired
UPDATE dbo.Seats
SET Status = 'held', HeldBy = @customerId, HeldUntil = DATEADD(MINUTE, 10, SYSUTCDATETIME())
WHERE EventId = @eventId AND SeatNumber = @seat
  AND (Status = 'free' OR (Status = 'held' AND HeldUntil < SYSUTCDATETIME()));
-- 1 row: it is yours. 0 rows: someone was faster
```

One statement checks and changes at once, so there is no gap for a second request.

## Likely follow-up

**The payment arrives when the hold has already expired. What do you do?** If the seat is still free, assign it. If not, refund automatically and tell the customer. Extending the hold when the payment starts makes this case rare.

**And with free ranges, such as 10:00 to 11:30?** A unique index cannot express overlapping. Use a serializable transaction that searches for overlaps before inserting, or lock the row of the room, so that bookings for that room go one at a time.
