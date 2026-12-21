---
title: Is an OrderService with 25 methods a violation of single responsibility?
level: senior
summary: Probably. Being about orders is a topic, not a responsibility. If different people ask for changes to different methods and each uses different dependencies, there are several classes living together.
tags: [srp, cohesion, handlers]
related: [architecture/vertical-slices, solid/too-many-constructor-parameters]
---

Signs that can be checked without discussing definitions:

- The constructor receives twelve dependencies and each method uses two.
- Pull requests about unrelated topics conflict in the same file.
- To test one method you have to configure objects it does not use.

Splitting by use case solves it. `PlaceOrder` and `CancelOrder` each have their own dependencies and tests. What they share, which are the rules of an order, belongs in the `Order` entity and not in a common service.

## Example

```csharp
public sealed class CancelOrder(OrdersDbContext db, TimeProvider time)
{
    public async Task<bool> HandleAsync(int orderId, CancellationToken cancellationToken)
    {
        var order = await db.Orders.FindAsync([orderId], cancellationToken);
        if (order is null)
        {
            return false;
        }

        order.Cancel(time.GetUtcNow()); // the rule lives in the entity
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
```

## Likely follow-up

**Do you need MediatR for this?** No. A class with one method, registered in the container, is enough. A mediator adds a pipeline for validation or logging around every use case, but also a level of indirection. Decide whether you will use that pipeline.
