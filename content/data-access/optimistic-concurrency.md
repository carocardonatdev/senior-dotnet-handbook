---
title: Two users edit the same record at the same time. How do you avoid losing changes?
level: mid
summary: Use optimistic concurrency. Add a version column that is checked in the WHERE clause of the UPDATE. If someone changed the row first, no rows match and you tell the user instead of overwriting.
tags: [ef-core, concurrency, rowversion]
related: [data-access/isolation-levels, aspnet-core/http-methods-and-status-codes]
---

Without control, the last to save wins and the other person's work disappears without anyone noticing.

- **Optimistic** assumes conflicts are rare. It does not lock anything and detects the conflict when saving. It fits web applications.
- **Pessimistic** locks the row while it is being edited. It suits short, highly contended operations inside a transaction, not a form left open during lunch.

The version must travel to the client and back. If you read it again just before saving, you will compare against the latest version and never detect a conflict.

## Example

```csharp
public class Product
{
    public int Id { get; set; }
    public decimal Price { get; set; }

    [Timestamp]
    public byte[] Version { get; set; } = [];
}

// The version the user saw when opening the form
db.Entry(product).Property(p => p.Version).OriginalValue = request.Version;
product.Price = request.Price;

try
{
    await db.SaveChangesAsync(cancellationToken);
}
catch (DbUpdateConcurrencyException)
{
    return TypedResults.Conflict("Someone else changed this product. Reload it and try again.");
}
```

## Likely follow-up

**How would you express this in a REST API?** Return the version as an `ETag`, require it in the `If-Match` header of the update, and answer `412 Precondition Failed` when it no longer matches.
