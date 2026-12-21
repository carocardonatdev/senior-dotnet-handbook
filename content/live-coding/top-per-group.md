---
title: Write a SQL query that returns the two most recent orders of each customer.
level: mid
summary: Number the rows of each customer from newest to oldest with ROW_NUMBER, and keep the ones numbered 1 and 2.
tags: [sql, window-functions]
related: [data-access/composite-index-order, data-access/slow-query]
---

**Ask first:** What happens with ties? Should customers without orders appear?

`GROUP BY` gives you one row per customer, with aggregates such as the latest date, but not the complete rows. A **window function** calculates over a group and keeps every row.

The filter goes in an outer query because `WHERE` is evaluated before window functions.

## Example

```sql
WITH ranked AS (
    SELECT
        o.CustomerId,
        o.Id,
        o.CreatedAt,
        o.Total,
        ROW_NUMBER() OVER (
            PARTITION BY o.CustomerId
            ORDER BY o.CreatedAt DESC, o.Id DESC
        ) AS Position
    FROM Orders AS o
)
SELECT CustomerId, Id, CreatedAt, Total
FROM ranked
WHERE Position <= 2
ORDER BY CustomerId, Position;
```

Adding `Id` to the order makes the result stable when two orders have the same date.

## Likely follow-up

**What is the difference between `ROW_NUMBER`, `RANK` and `DENSE_RANK`?** With a tie for first place, `ROW_NUMBER` gives 1, 2, 3. `RANK` gives 1, 1, 3. `DENSE_RANK` gives 1, 1, 2.

**Which index would help?** `(CustomerId, CreatedAt DESC, Id DESC) INCLUDE (Total)`, because the rows arrive already grouped and sorted.

**How do you include customers without orders?** Start from `Customers` and use a `LEFT JOIN` with the numbered rows, putting `Position <= 2` in the `ON` clause.
