---
title: What do the ACID properties guarantee, and how does SQL Server provide them?
level: junior
summary: All or nothing, valid data, transactions that do not interfere with each other, and changes that survive a failure. SQL Server achieves this mainly with the transaction log, locks and row versions.
tags: [acid, transactions, sql-server]
related: [data-access/isolation-levels, data-access/transactions-with-retries, architecture/cap-theorem]
---

Think of a transfer: take 100 from one account and add 100 to another.

| Property | In the transfer | How it is achieved |
| --- | --- | --- |
| **Atomicity** | Both changes happen or neither does | The log allows changes to be undone |
| **Consistency** | No rule is broken, such as a balance below zero | Constraints, keys and your own logic |
| **Isolation** | Nobody sees the money halfway | Locks or row versions |
| **Durability** | After the commit, it survives a power cut | The log is written to disk first |

**Write-ahead logging** is the central piece. The description of the change is written to the log before the data pages. After a failure, SQL Server replays what was committed and undoes what was not.

**Isolation is adjustable.** The other three are yes or no, but here you choose how much interference you accept in exchange for less waiting.

## Example

```sql
SET XACT_ABORT ON; -- a runtime error cancels the whole transaction

BEGIN TRANSACTION;
UPDATE dbo.Accounts SET Balance -= 100 WHERE Id = 1;
UPDATE dbo.Accounts SET Balance += 100 WHERE Id = 2;
COMMIT;
```

## Likely follow-up

**Is the C in ACID the same as the C in CAP?** No. In ACID it means that the rules of the data are respected. In CAP it means that every node returns the latest value.

**Do NoSQL databases have transactions?** Many do, with limits. Cosmos DB guarantees them within one logical partition, and MongoDB also supports transactions across several documents.

**Can you give up some durability to go faster?** Yes. With delayed durability, SQL Server confirms before writing the log to disk. A failure can lose the last transactions, so it is only for data you can afford to lose.

## Official documentation

- [Transaction locking and row versioning guide](https://learn.microsoft.com/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide)
- [Write-ahead logging in SQL Server](https://learn.microsoft.com/sql/relational-databases/sql-server-storage-guide#write-ahead-logging)
- [Control transaction durability](https://learn.microsoft.com/sql/relational-databases/logs/control-transaction-durability)
