---
title: Why does pagination with Skip and Take get slower on later pages, and what is the alternative?
level: mid
summary: The database has to read and discard every skipped row. Keyset pagination asks for the rows after the last one seen, so with the right index every page costs the same.
tags: [pagination, performance, api-design]
related: [data-access/composite-index-order]
---

`Skip(100000).Take(20)` reads 100,020 rows to return 20. There is a correctness problem too: if a row is inserted while someone is browsing, items move and appear twice or are missed.

Keyset pagination uses the values of the last row as the starting point. The order must be **unique**, so add the key as a tiebreaker.

| | Offset | Keyset |
| --- | --- | --- |
| Cost of page 5,000 | High | Same as page 1 |
| Jump to any page | Yes | No |
| Stable when data changes | No | Yes |

## Example

```csharp
var page = await db.Orders
    .Where(o => o.CreatedAt < last.CreatedAt
        || (o.CreatedAt == last.CreatedAt && o.Id < last.Id))
    .OrderByDescending(o => o.CreatedAt)
    .ThenByDescending(o => o.Id)
    .Take(20)
    .ToListAsync(cancellationToken);
```

## Likely follow-up

**Is offset pagination always wrong?** No. For an internal screen with a few thousand rows and numbered pages it is simple and works well. Keyset suits feeds, exports and public APIs over large tables.
