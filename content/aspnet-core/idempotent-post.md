---
title: How would you make a POST endpoint safe to retry?
level: senior
summary: Ask the client for an idempotency key, store it in the same transaction as the change, and return the saved response when the same key arrives again.
tags: [idempotency, api-design, reliability]
related: [architecture/outbox-pattern, azure/duplicate-messages]
---

A client that times out cannot know whether the server finished. If it retries a payment, a plain `POST` charges twice.

The important steps are:

1. The client generates a key per operation and reuses it on every retry.
2. The server inserts the key into a table with a **unique constraint**, in the same transaction as the business change.
3. If the insert fails because the key exists, the server returns the stored response instead of doing the work again.
4. The server also stores a hash of the request, and rejects a known key that arrives with a different body.

Checking whether the key exists and then inserting it is not enough. Two simultaneous retries can both pass the check. The unique constraint is what settles the race.

## Example

```csharp
await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

db.IdempotencyKeys.Add(new IdempotencyKey(key, requestHash));
db.Payments.Add(payment);
await db.SaveChangesAsync(cancellationToken); // a duplicate key throws DbUpdateException

await transaction.CommitAsync(cancellationToken);
```

## Likely follow-up

**What if the work calls an external payment provider?** The database transaction does not cover it. Pass the same key to the provider if it supports one. Record the operation as pending before calling, so an interrupted attempt can be reconciled afterwards.
