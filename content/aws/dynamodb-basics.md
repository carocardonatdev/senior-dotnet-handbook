---
title: How does DynamoDB work, and how do you design a key for it?
level: mid
summary: It is a key-value and document database without servers to manage. The partition key decides where each item is stored, and the sort key orders the items that share it. Design both from the queries you need.
tags: [aws, dynamodb, nosql, partition-key]
related: [azure/cosmos-partition-key, data-access/sql-or-nosql, data-access/embed-or-reference]
---

| DynamoDB | Cosmos DB |
| --- | --- |
| Table | Container |
| Item, up to 400 KB | Item, up to 2 MB |
| Partition key | Partition key |
| Sort key | No direct equivalent |
| Global secondary index (GSI) | Automatic indexes, or another container |
| Streams | Change feed |

The biggest difference: Cosmos DB indexes every property by default, and lets you query almost anything. In DynamoDB, **you can only search efficiently by the key or by an index you have created**.

- `GetItem`: one item, with its complete key. The cheapest.
- `Query`: all those of one partition, optionally with a condition on the sort key.
- `Scan`: reads the entire table. In production, it is almost always a design error.

## Example

"Give me the orders of this customer, the most recent first":

```csharp
[DynamoDBTable("orders")]
public sealed class Order
{
    [DynamoDBHashKey] public string CustomerId { get; set; } = "";   // partition key
    [DynamoDBRangeKey] public string CreatedAt { get; set; } = "";   // sort key, ISO 8601 text
    public decimal Total { get; set; }
}

var orders = await context // IDynamoDBContext
    .QueryAsync<Order>("customer-17", new QueryConfig { BackwardQuery = true })
    .GetRemainingAsync(cancellationToken);
```

`GetRemainingAsync` brings **all** the pages. For a screen, request only the first one.

## Likely follow-up

**Now you also need the orders by status. What do you do?** Create a GSI with the status in its key. Its data arrives a moment later than in the table, and you pay for storing it. If almost everything has the same status, that partition becomes hot, so combine it with the date.

**How do you avoid two users overwriting each other?** With a conditional write: save only if the version is the one you read. It is the optimistic concurrency of EF Core.

**When would you not choose it?** When you do not know the queries yet, or when you need reports and joins. RDS is more flexible.

## Official documentation

- [Core components of DynamoDB](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/HowItWorks.CoreComponents.html)
- [Best practices for partition keys](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/bp-partition-key-design.html)
