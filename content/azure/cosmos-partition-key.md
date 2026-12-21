---
title: How do you choose a partition key in Cosmos DB?
level: senior
summary: Choose a property with many different values that spreads the load evenly and appears in most of your queries. Test it against your real access patterns, because changing it later means moving the data.
tags: [cosmos-db, partitioning, data-modeling]
related: [architecture/cap-theorem, data-access/composite-index-order]
---

Cosmos DB groups items by the value of the key. Each logical partition can store up to 20 GB, and each physical partition serves up to 10,000 RU per second.

- **Hot partition:** with `/date`, everything written today goes to the same place. You get throttled with `429` errors while the rest of your capacity is idle.
- **Queries across partitions:** a query without the key goes to all of them, and its cost grows with the data.
- **Transactions** only work within one logical partition.

For orders, `/customerId` works well if most queries are "the orders of this customer". If one customer is enormous, a hierarchical key such as `/tenantId` then `/customerId` spreads it.

## Example

```csharp
// Cheapest operation: ID and partition key, without a query
var response = await container.ReadItemAsync<Order>(
    orderId, new PartitionKey(customerId), cancellationToken: cancellationToken);

logger.LogDebug("Cost: {RequestCharge} RU", response.RequestCharge);
```

## Likely follow-up

**You also need to search by product. What do you do?** If it is occasional, accept the more expensive query. If it is frequent, keep a second container with the same data partitioned by product and update it from the change feed.

**When would you not use Cosmos DB?** When you do not know the queries yet, or need joins, reports and transactions across many entities. Azure SQL is simpler and usually cheaper for that.
