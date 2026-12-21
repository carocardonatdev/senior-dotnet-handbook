---
title: You are given a method that charges pending orders. How do you review it?
level: senior
summary: Read it completely before speaking, then order your comments by impact: first what loses money or data, then what breaks under load, and style last.
tags: [code-review, async, ef-core]
related: [csharp/async-deadlock, data-access/n-plus-one]
---

Try it before reading the list below. There are at least ten problems.

```csharp
public class OrderService
{
    private static readonly OrdersDbContext _db = new OrdersDbContext();

    public async void ProcessPending()
    {
        var orders = _db.Orders.ToList().Where(o => o.Status == "Pending");
        foreach (var order in orders)
        {
            try
            {
                var customer = _db.Customers.First(c => c.Id == order.CustomerId);
                var result = new HttpClient().PostAsync("https://pay.example/charge",
                    JsonContent.Create(new { order.Id, order.Total, customer.Card })).Result;
                order.Status = "Paid";
                _db.SaveChanges();
            }
            catch (Exception)
            {
            }
        }
    }
}
```

**Serious**

1. The response is never checked. With a `500`, the order is still marked as **paid**.
2. If the process stops between charging and saving, the next run **charges again**. An idempotency key is missing.
3. The empty `catch` hides every failure.
4. `async void` means the caller cannot wait or see errors.
5. A static `DbContext` is shared between threads, and it is not thread-safe.
6. Card data is read from the database and sent on. The system should store a token from the payment provider instead.

**Performance**

7. `ToList()` before `Where` loads the entire table.
8. One query per customer, which is an N+1.
9. `.Result` blocks the thread, and a new `HttpClient` for each order exhausts ports.

**Maintenance**

10. The status is free text, and the dependencies cannot be replaced in a test.

## Likely follow-up

**Which one would you fix first?** The unchecked response, because it is a small change and the system is losing money right now. Then the idempotency key. Rewriting the class can wait.

**How would you say this to the author?** Start with what is at risk instead of a list of ten defects, and offer to work on it together.
