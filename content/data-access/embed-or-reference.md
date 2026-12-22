---
title: In a document database, when do you embed related data and when do you reference it?
level: mid
summary: Embed what is read together, changes little and has a limited size. Reference what grows without limit, changes often or is shared by many documents.
tags: [nosql, cosmos-db, mongodb, data-modeling]
related: [data-access/sql-or-nosql, azure/cosmos-partition-key]
---

In SQL you normalise first and combine with joins afterwards. Here it is the other way round: you start from the query and store the data as you will read it.

| Embed | Reference |
| --- | --- |
| One to few | One to many, or without a limit |
| Always read together | Read separately |
| Rarely changes | Changes frequently |
| Belongs to the parent | Shared by many |

**The most common trap is a list that grows forever**, such as the comments of a post. The document reaches its maximum size (2 MB in Cosmos DB, 16 MB in MongoDB), and long before that each small change rewrites a large document.

**The intermediate solution** is to embed a summary and reference the rest: the last three comments in the post, and all of them in separate documents.

## Example

```json
{
  "id": "order-81",
  "customerId": "c-17",
  "customerName": "Ana Ruiz",
  "lines": [
    { "productId": "p-3", "name": "Keyboard", "unitPrice": 45.00, "quantity": 2 }
  ]
}
```

The lines are embedded, because an order is always read with them. The customer is referenced, with a copy of the name to show it without another read. The price is a copy **on purpose**: the order must keep what was paid, even if the product changes later.

## Likely follow-up

**The customer changes their name. What happens to the copies?** First ask if it matters. In an old invoice, probably not. If it does, react to the change with the change feed and update the copies. They will be out of date for a moment.

**How do you guarantee that two documents change together?** Put them in the same logical partition and use a transactional batch. If you need it often between partitions, the model or the database is not the right one.

## Official documentation

- [Data modeling in Azure Cosmos DB](https://learn.microsoft.com/azure/cosmos-db/modeling-data)
- [MongoDB: data modeling](https://www.mongodb.com/docs/manual/data-modeling/)
