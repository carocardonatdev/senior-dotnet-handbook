---
title: Each microservice has its own database. How do you show a list that combines data from three of them?
level: senior
summary: For a few items, ask each service and combine the answers. For lists with filters and sorting, keep a copy prepared for reading, updated with events. Never read the database of another service.
tags: [microservices, cqrs, materialized-view, api-composition]
related: [architecture/when-to-use-cqrs, architecture/event-driven-architecture, architecture/api-gateway-and-bff]
---

What used to be a `JOIN` is now a design decision.

| Option | Good for | Problem |
| --- | --- | --- |
| **Composition:** call the services and join | The detail of one order | Adds latency, and fails if one fails |
| **Local copy** of a few fields | Showing the name of the customer | Can be a little out of date |
| **Read model:** a table prepared for that screen | Lists with filters, dashboards | One more piece to maintain |
| **Analytical warehouse** | Reports | Delay of minutes or hours |

**Why composition fails with lists.** "Orders over 100 dollars from customers in Colombia, sorted by date". The country is in one service and the total in another. You would have to bring thousands of rows and join them in memory to show 20.

## Example

A read model listens to the events and saves one row ready to display:

```csharp
public sealed class OrderListProjection(ReadContext db)
{
    public async Task HandleAsync(OrderConfirmedV1 e, CancellationToken ct)
    {
        if (await db.OrderList.AnyAsync(o => o.OrderId == e.OrderId, ct)) return; // repeated message

        var customer = await db.Customers.FindAsync([e.CustomerId], ct); // copy kept with events
        db.OrderList.Add(new OrderListRow(e.OrderId, e.Total, e.ConfirmedAt,
            customer?.Name ?? "(pending)", customer?.Country));
        await db.SaveChangesAsync(ct);
    }
}
```

The case of a customer who has not arrived yet is not strange: events from different services have no order between them. When the event of the customer arrives, it must complete the pending rows.

## Likely follow-up

**The read model has an error or a new column. How do you rebuild it?** By reading the events again if the broker keeps them, or by exporting the data from the source. Think about this on the first day, because you will need it.

**One of the three services does not answer. What do you show?** The rest, with a notice in that part. Use short time limits and decide which data is essential.

**If you need this on every screen, what does it tell you?** That perhaps the boundaries are wrong. Services that always need each other's data may be only one.

## Official documentation

- [Data considerations for microservices](https://learn.microsoft.com/azure/architecture/microservices/design/data-considerations)
- [Materialized View pattern](https://learn.microsoft.com/azure/architecture/patterns/materialized-view)
- [CQRS pattern](https://learn.microsoft.com/azure/architecture/patterns/cqrs)
