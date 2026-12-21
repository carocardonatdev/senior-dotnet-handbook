---
title: What is the difference between POST, PUT and PATCH, and which status codes would you return?
level: junior
summary: POST creates something new and is not safe to repeat. PUT replaces a resource and can be repeated with the same result. PATCH changes part of it.
tags: [rest, http, api-design]
related: [aspnet-core/idempotent-post, aspnet-core/error-handling]
---

| Method | Meaning | Repeating it | Typical success |
| --- | --- | --- | --- |
| `GET` | Read | Safe | `200` |
| `POST` | Create or start something | May create duplicates | `201` with a `Location` header |
| `PUT` | Replace | Same result | `200` or `204` |
| `PATCH` | Change some fields | Depends on the change | `200` or `204` |
| `DELETE` | Remove | Same result | `204` |

Common errors are `400` for an invalid request, `401` when the caller is not authenticated, `403` when they are but lack permission, `404` when it does not exist and `409` when the change conflicts with the current state.

## Example

```csharp
app.MapPost("/orders", async (CreateOrder request, IOrderService orders, CancellationToken cancellationToken) =>
{
    var order = await orders.CreateAsync(request, cancellationToken);
    return TypedResults.Created($"/orders/{order.Id}", order);
});
```

## Likely follow-up

**Should you return `403` or `404` when a user asks for someone else's order?** `404` is often preferred, because `403` confirms that the order exists. Whichever you choose, be consistent.
