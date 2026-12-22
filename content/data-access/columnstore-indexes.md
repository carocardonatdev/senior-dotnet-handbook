---
title: Reports over a table of 200 million rows are slow. When would a columnstore index help?
level: senior
summary: When queries read many rows but few columns, to add or group. It stores data by column, compresses it about ten times and skips the blocks it does not need. To find one order by its key, a normal index is still better.
tags: [sql-server, columnstore, performance, indexes]
related: [data-access/clustered-vs-nonclustered-indexes, data-access/slow-query, architecture/when-to-use-cqrs]
---

A normal table stores complete rows. To add up one column, SQL Server also reads the other thirty. A columnstore keeps each column separately, so it only reads the ones in the query.

Its speed comes from three things:

- **Compression:** the values of one column are similar.
- **Segment elimination:** each block records its minimum and maximum, and is skipped if it cannot contain what you are looking for.
- **Batch mode:** it processes groups of rows and not one at a time.

| | Rowstore (B-tree) | Columnstore |
| --- | --- | --- |
| Find a few rows | Very good | Poor |
| Add up millions | Slow | Very good |
| Frequent updates | Good | Expensive |

## Example

```sql
-- The table still serves orders. The reports use a copy by column
CREATE NONCLUSTERED COLUMNSTORE INDEX NCCI_Orders_Reports
    ON dbo.Orders (CreatedAt, CountryCode, Status, Total)
    WHERE Status = 'Closed'; -- rows that no longer change

SELECT CountryCode, SUM(Total)
FROM dbo.Orders
WHERE CreatedAt >= '2026-01-01' AND Status = 'Closed'
GROUP BY CountryCode;
```

The filter keeps the index away from active orders, which are updated all the time.

## Likely follow-up

**Clustered or nonclustered?** Clustered when the whole table is for analysis, like a fact table. Nonclustered when a transactional table must also support reports.

**What else would you consider?** A read replica, so reports do not compete with orders. Summary tables updated periodically, if the figures can be a few minutes old. Or a warehouse, when there are many reports and sources.

## Official documentation

- [Columnstore indexes: overview](https://learn.microsoft.com/sql/relational-databases/indexes/columnstore-indexes-overview)
- [Columnstore for real-time operational analytics](https://learn.microsoft.com/sql/relational-databases/indexes/get-started-with-columnstore-for-real-time-operational-analytics)
