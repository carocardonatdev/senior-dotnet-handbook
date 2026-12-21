---
title: How do you decide the order of columns in a composite index?
level: mid
summary: Put the columns compared with equality first, then the one used for a range or for sorting. An index can only be used for a seek from its first column onwards.
tags: [sql-server, indexes, performance]
related: [data-access/clustered-vs-nonclustered-indexes, data-access/slow-query]
---

Think of a phone book sorted by last name and then first name. It is perfect for "Gómez, Ana", good for all the "Gómez" and useless for finding everyone called "Ana".

For the query below, `(CustomerId, CreatedAt)` goes straight to the customer and reads their orders already sorted. With `(CreatedAt, CustomerId)` it would have to read every order in the date range, from all customers.

Columns that are only returned belong in `INCLUDE`. They avoid the lookup without making the key larger.

## Example

```sql
SELECT Id, Total
FROM dbo.Orders
WHERE CustomerId = @customerId AND CreatedAt >= @from
ORDER BY CreatedAt DESC;

CREATE INDEX IX_Orders_Customer_Created
    ON dbo.Orders (CustomerId, CreatedAt DESC)
    INCLUDE (Total);
```

## Likely follow-up

**Why might SQL Server ignore a suitable index?** A function on the column (`YEAR(CreatedAt) = 2026`), an implicit conversion between `varchar` and `nvarchar`, or a filter that matches so many rows that reading the table is cheaper.
