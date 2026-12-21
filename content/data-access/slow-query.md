---
title: A query was fast yesterday and is slow today. How do you investigate?
level: senior
summary: Find out what changed before touching the code. Compare execution plans, and check blocking, statistics, data volume and parameter sniffing.
tags: [sql-server, performance, execution-plans]
related: [data-access/n-plus-one]
---

A good answer shows an order of work, not a list of tricks.

1. **Confirm the symptom.** Is it slow for everyone or for certain parameters? Constantly or at certain times?
2. **Check waits.** A query that is blocked by another transaction is not a tuning problem.
3. **Compare plans.** Query Store keeps earlier plans, so you can see whether SQL Server switched to a worse one.
4. **Read the actual plan.** Large gaps between estimated and actual rows point to stale statistics or parameter sniffing. Then look for scans and key lookups over many rows.
5. **Fix the cause and measure again**, with logical reads as well as time.

**Parameter sniffing** means the cached plan was built for the first parameter values received. A plan that is ideal for a customer with five orders can be terrible for one with five million.

## Example

```sql
SET STATISTICS IO, TIME ON;

-- A covering index avoids one key lookup per matching row
CREATE INDEX IX_Orders_CustomerId_CreatedAt
    ON dbo.Orders (CustomerId, CreatedAt DESC)
    INCLUDE (Status, Total);
```

## Likely follow-up

**How do you restore service quickly?** Force the last good plan in Query Store. That gives you time to work on the real fix, such as updating statistics, changing the index or adding `OPTION (RECOMPILE)` to that query.

**Why not add an index for every slow query?** Each index is maintained on every write and takes up space. Extending an existing index is often better than adding another.
