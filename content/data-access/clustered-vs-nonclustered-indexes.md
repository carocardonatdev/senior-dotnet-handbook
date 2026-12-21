---
title: Clustered vs non-clustered indexes, what's the difference?
level: junior
summary: How each index type affects reads and writes.
tags: [indexes, sql-server]
related: []
---

A **clustered** index determines the physical order in which a table’s data is stored on disk — that’s why a table can only have one (usually on the primary key). A **non-clustered** index is a separate structure that keeps a sorted copy of the indexed columns plus a pointer back to the actual row; a table can have several of these.

This creates a trade-off: indexes speed up reads (`SELECT`), but every `INSERT`, `UPDATE`, or `DELETE` has to keep all existing indexes up to date, so adding too many indexes can slow down writes.

## Where and how is this used in practice?

In an orders table with millions of rows, it’s common to have the clustered index on `OrderId` (the primary key, almost always used to look up a single record) and a non-clustered index on `CustomerId` and `Date`, which are the columns most reports filter by:

```sql
CREATE NONCLUSTERED INDEX IX_Orders_CustomerId_Date
ON Orders (CustomerId, OrderDate DESC);
```

Without that index, a query filtering by customer and sorting by date would force a full table scan across millions of rows every time it runs.
