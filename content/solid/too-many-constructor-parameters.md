---
title: What is the "constructor with too many parameters" smell, and which SOLID principle helps resolve it?
level: mid
summary: A constructor needing many injected dependencies is usually a proxy for a class that has taken on too many responsibilities — SRP is the principle that actually fixes it.
tags: [solid, srp, code-smells, dependency-injection]
related: [solid/single-responsibility-principle, solid/code-smell-and-solid]
---

A constructor that needs six, eight, or more injected dependencies is a well-known code smell — but the fix isn’t really about the constructor itself; it’s a **symptom of an SRP violation**. A class only needs many collaborators because it’s coordinating many unrelated pieces of work, each requiring its own dependency. The parameter list is just where that overload becomes visible and countable.

It’s tempting to treat this as a DI-container problem (“use property injection instead,” “use a parameter object to bundle them”) — those hide the symptom without addressing the cause. The actual fix is splitting the class along its responsibilities: each smaller class ends up needing only the two or three dependencies relevant to *its* single job.

## Where and how is this used in practice?

```csharp
// Smell: 6 dependencies because OrderProcessor does validation, pricing, persistence,
// notification, auditing, and inventory — six separate responsibilities.
public class OrderProcessor
{
    public OrderProcessor(
        IOrderValidator validator, IPricingEngine pricing, IOrderRepository repository,
        IEmailSender emailSender, IAuditLogger auditLogger, IInventoryService inventory)
    { /* ... */ }
}

// Fixed via SRP: each responsibility becomes its own class with its own small set
// of dependencies; OrderProcessor becomes a thin orchestrator over 2-3 of them.
public class OrderProcessor
{
    private readonly IOrderValidationService _validation; // wraps validator + inventory check
    private readonly IOrderFulfillmentService _fulfillment; // wraps pricing + repository + audit

    public OrderProcessor(IOrderValidationService validation, IOrderFulfillmentService fulfillment)
    { /* ... */ }
}
```

Once each class has one job, its constructor naturally shrinks to the two or three collaborators that job actually needs — a large constructor parameter list is best read as a metric, a proxy for “this class has too many reasons to change,” with SRP as the principle that resolves the root cause rather than just rearranging where the dependencies are listed.
