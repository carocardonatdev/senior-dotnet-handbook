---
title: How do you decide between a relational database and a NoSQL one?
level: mid
summary: Relational by default, because it adapts to questions you do not know yet. NoSQL when you know the access patterns and need its strength, such as scale, very low latency or a flexible structure.
tags: [nosql, sql, data-modeling, cosmos-db]
related: [data-access/embed-or-reference, azure/cosmos-partition-key, architecture/cap-theorem]
---

NoSQL is not one thing. Each family solves a different problem:

| Type | Good for | Examples |
| --- | --- | --- |
| Document | Catalogues, profiles, orders read as a whole | Cosmos DB, MongoDB |
| Key-value | Cache, sessions, counters | Redis, DynamoDB |
| Wide-column | Huge volumes of writes, time series | Cassandra, HBase |
| Graph | Relationships: fraud, recommendations | Neo4j |

**Questions that decide it**

- Do you know the queries? Document databases are designed around them. In SQL you can add an index and a new query tomorrow.
- Do rules span several entities? Transactions and foreign keys favour relational.
- How much do you need to scale writes? Partitioning is natural in NoSQL.
- Is delayed data acceptable? Many NoSQL databases let you choose the consistency.

## Example

An online store often uses both. Orders and payments go in SQL Server, for their transactions. The catalogue goes in a document database, since a shoe and a laptop have different attributes. The basket goes in Redis, with an expiry time.

Each additional database must be operated, secured and backed up. Begin with one, and add another when you have a concrete problem.

## Likely follow-up

**"NoSQL has no schema." Do you agree?** No. The schema moves to the code. The application has to understand old and new documents at the same time.

**Does SQL Server support JSON?** Yes. For a few flexible attributes, a JSON column avoids adding another database.

## Official documentation

- [Relational vs. NoSQL data](https://learn.microsoft.com/dotnet/architecture/cloud-native/relational-vs-nosql-data)
- [Understand data store models](https://learn.microsoft.com/azure/architecture/data-guide/technology-choices/understand-data-store-models)
