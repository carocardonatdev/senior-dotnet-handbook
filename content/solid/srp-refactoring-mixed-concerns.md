---
title: How would you apply SRP to refactor a class mixing business logic, persistence, and notifications?
level: mid
summary: Extract each concern behind its own collaborator, orchestrated by a thin coordinator, so each piece changes for exactly one reason.
tags: [solid, srp, refactoring]
related: [solid/single-responsibility-principle, solid/srp-cohesion-and-coupling]
---

The refactor follows a consistent recipe: identify each distinct reason to change, extract it into its own class behind an interface, then have the original class shrink down to an **orchestrator** that coordinates those collaborators via constructor-injected dependencies rather than doing the work itself.

Concretely, for a class mixing business logic, persistence, and notifications:

1. Extract persistence into a repository (`IOrderRepository`), owned by whoever maintains data access/schema concerns.
2. Extract notification into a sender (`IOrderNotifier`), owned by whoever maintains messaging/email templates.
3. Leave the original class with only the business rule and calls to its collaborators — its only remaining reason to change is the business rule itself.

## Where and how is this used in practice?

```csharp
// Before: three reasons to change tangled in one class.
public class OrderService
{
    public void PlaceOrder(Order order)
    {
        if (order.Items.Count == 0) throw new InvalidOperationException("Order has no items.");
        using var conn = new SqlConnection("...");
        conn.Execute("INSERT INTO Orders ...", order);
        new SmtpClient().Send(order.CustomerEmail, "Your order was placed.");
    }
}

// After: SRP applied — one orchestrator, two focused collaborators.
public interface IOrderRepository { void Save(Order order); }
public interface IOrderNotifier { void NotifyPlaced(Order order); }

public class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IOrderNotifier _notifier;

    public OrderService(IOrderRepository repository, IOrderNotifier notifier)
    {
        _repository = repository;
        _notifier = notifier;
    }

    public void PlaceOrder(Order order)
    {
        if (order.Items.Count == 0) throw new InvalidOperationException("Order has no items.");
        _repository.Save(order);
        _notifier.NotifyPlaced(order);
    }
}
```

Now a change to how confirmation emails look only touches `IOrderNotifier`’s implementation, a database migration only touches `IOrderRepository`’s implementation, and `OrderService` can be unit tested with in-memory fakes for both — no SQL connection or SMTP client required to verify the “order must have items” rule.
