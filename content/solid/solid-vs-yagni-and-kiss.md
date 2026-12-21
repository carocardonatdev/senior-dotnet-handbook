---
title: How do you balance SOLID with YAGNI and KISS under tight deadlines?
level: senior
summary: Apply SOLID reactively to evidenced pain (an actual second reason to change, an actual second implementation), and let YAGNI/KISS govern everything that's still speculative.
tags: [solid, yagni, kiss, trade-offs]
related: [solid/when-not-to-apply-solid-strictly, solid/solid-over-engineering-tradeoffs]
---

SOLID, YAGNI (“You Aren’t Gonna Need It”), and KISS (“Keep It Simple”) aren’t actually in tension when applied correctly — the friction people feel comes from applying SOLID *speculatively* (abstracting for hypothetical future needs) rather than *reactively* (abstracting once a real need appears). The practical rule under deadline pressure:

- **Write the simplest thing that solves today’s problem** (KISS/YAGNI) — a concrete class, no interface, no dependency injection, if there’s only one real implementation and no test-isolation need yet.
- **Let evidence trigger the SOLID refactor**, not speculation: a second real implementation appears → extract an interface (OCP/DIP); a class picks up a second real reason to change → split it (SRP); a consumer starts needing to mock methods it doesn’t use → segregate the interface (ISP). This keeps the codebase simple until complexity is *earned*, then applies SOLID exactly where it now pays for itself.
- **Reserve deadline “cutting corners” for genuinely low-risk areas** (a one-off admin script, a feature flag that will be deleted in a month) rather than the core domain model, where skipping SRP/DIP compounds into real technical debt that’s expensive to unwind later.
- **Refactor toward SOLID in the next iteration**, once the deadline passes, rather than treating “we shipped it simple” as permanent — YAGNI defers the abstraction, it doesn’t forbid it forever.

## Where and how is this used in practice?

```csharp
// Week 1, tight deadline: KISS/YAGNI — one provider, no abstraction needed yet.
public class CheckoutService
{
    private readonly StripeClient _stripe = new();
    public void Charge(Order order) => _stripe.CreateCharge(order.Total, order.CustomerId);
}

// Month 3, a second provider becomes a real requirement — NOW the evidence
// justifies extracting the abstraction (DIP/OCP), not before.
public interface IPaymentGateway { void Charge(decimal amount, string customerId); }
public class StripeGateway : IPaymentGateway { public void Charge(decimal amount, string customerId) { } }
public class AdyenGateway : IPaymentGateway { public void Charge(decimal amount, string customerId) { } }

public class CheckoutService
{
    private readonly IPaymentGateway _gateway;
    public CheckoutService(IPaymentGateway gateway) => _gateway = gateway;
    public void Charge(Order order) => _gateway.Charge(order.Total, order.CustomerId);
}
```

Shipping the Week 1 version under deadline pressure wasn’t a SOLID violation — it was the correct call given the evidence available at the time. The senior skill is recognizing *when* the evidence threshold has been crossed and refactoring promptly, rather than either abstracting prematurely or letting a genuinely multi-provider system stay hard-wired to one vendor indefinitely.
