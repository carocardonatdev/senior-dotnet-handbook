---
title: How do you rename a column without stopping the application?
level: senior
summary: Never in one step. During a deployment the old and new versions run together, so expand first, move the data, switch the code and remove the old column in a later release.
tags: [migrations, deployment, ef-core]
related: [azure/deployment-slots, architecture/event-versioning]
---

A direct rename breaks the version that is still running, and it also prevents you from going back. The **expand and contract** approach keeps the database compatible with both versions at all times:

1. **Expand.** Add the new column, allowing nulls. The old code ignores it.
2. **Write to both.** Deploy code that writes both columns and still reads the old one.
3. **Backfill** existing rows in small batches.
4. **Switch reads** to the new column, and check.
5. **Contract.** Stop writing the old column, and delete it in a later release.

It is more work, so use it for tables in active use. For a small internal tool, a short maintenance window is reasonable.

## Example

```sql
-- Step 1: quick, since existing rows are not rewritten
ALTER TABLE dbo.Customers ADD FullName nvarchar(200) NULL;

-- Step 3: repeat until no rows are affected
UPDATE TOP (5000) dbo.Customers
SET FullName = Name
WHERE FullName IS NULL AND Name IS NOT NULL;
```

## Likely follow-up

**Would you run `Database.Migrate()` when the app starts?** Not in production with several instances. The app would need permission to change the schema, and a failed migration would stop every instance from starting. Generate a script or a migration bundle and run it as its own step in the pipeline.
