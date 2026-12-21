---
title: Which transaction isolation level would you use, and what does each one prevent?
level: senior
summary: Read committed is the default and fits most work, preferably with row versioning so that readers and writers do not block each other. Raise the level only for operations whose decision depends on data that must not change.
tags: [transactions, isolation, sql-server]
related: [data-access/deadlocks, data-access/optimistic-concurrency]
---

| Level | Dirty read | Row changes between reads | New rows appear |
| --- | --- | --- | --- |
| Read uncommitted | Possible | Possible | Possible |
| Read committed | No | Possible | Possible |
| Repeatable read | No | No | Possible |
| Snapshot | No | No | No |
| Serializable | No | No | No |

With the option `READ_COMMITTED_SNAPSHOT`, each statement reads the last committed version instead of waiting for locks. It is on by default in Azure SQL Database and off by default in SQL Server.

**Snapshot is not the same as serializable.** Two transactions can each read a consistent picture, write different rows and together break a rule. For example, two doctors go off call because each saw that the other was still available. This is called *write skew*, and serializable prevents it.

## Example

```csharp
await using var transaction = await db.Database.BeginTransactionAsync(
    IsolationLevel.Serializable, cancellationToken);

if (await db.Shifts.CountAsync(s => s.Date == date && s.OnCall, cancellationToken) > 1)
{
    await db.Shifts.Where(s => s.DoctorId == doctorId && s.Date == date)
        .ExecuteUpdateAsync(u => u.SetProperty(s => s.OnCall, false), cancellationToken);
}

await transaction.CommitAsync(cancellationToken);
```

## Likely follow-up

**What do you think of using `NOLOCK` to speed up queries?** It reads uncommitted data and can even skip rows or return them twice. For a rough count it may be acceptable. If the problem is blocking, row versioning solves it without incorrect results.
