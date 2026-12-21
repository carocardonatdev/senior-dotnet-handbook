---
title: How would you apply SOLID end-to-end when designing a payment processing system with multiple providers?
level: senior
summary: SRP splits validation/routing/settlement, OCP+DIP add providers via a common gateway abstraction, LSP keeps providers interchangeable, and ISP keeps each provider's contract minimal.
tags: [solid, architecture, payments]
related: [solid/dependency-inversion-principle, solid/plugin-system-ocp-and-dip]
---

A multi-provider payment system is a good end-to-end SOLID exercise because every principle earns its place for a concrete reason, not as an academic exercise:

- **SRP** — separate concerns that change for different reasons: `PaymentValidator` (business rules: amount limits, currency support), `PaymentRouter` (which provider handles this payment), `PaymentGateway` implementations (provider-specific API calls), `SettlementRecorder` (bookkeeping). A new provider shouldn’t touch validation; a new validation rule shouldn’t touch provider wiring.
- **OCP + DIP together** — define an `IPaymentGateway` abstraction owned by the domain, with each provider (Stripe, Adyen, PayPal) implementing it. Adding a new provider means adding a new class, never editing `PaymentRouter` or the checkout flow.
- **LSP** — every `IPaymentGateway` implementation must honor the same contract: same meaning for a successful charge, the same set of exceptions for declines vs. network failures. A provider that silently succeeds on what should be a decline breaks every caller’s assumptions.
- **ISP** — `IPaymentGateway` stays narrow (`Charge`, `Refund`) rather than bundling unrelated capabilities like fraud scoring or provider-specific reporting into the same interface, so a provider that doesn’t support refunds isn’t forced to fake one.

## Where and how is this used in practice?

```csharp
public interface IPaymentGateway
{
    PaymentResult Charge(PaymentRequest request);
    PaymentResult Refund(string transactionId, decimal amount);
}

public class StripeGateway : IPaymentGateway { /* Stripe SDK calls */ public PaymentResult Charge(PaymentRequest r) => new(); public PaymentResult Refund(string id, decimal amount) => new(); }
public class AdyenGateway : IPaymentGateway { /* Adyen SDK calls */ public PaymentResult Charge(PaymentRequest r) => new(); public PaymentResult Refund(string id, decimal amount) => new(); }

public class PaymentRouter
{
    private readonly IReadOnlyDictionary<string, IPaymentGateway> _gateways;
    public PaymentRouter(IReadOnlyDictionary<string, IPaymentGateway> gateways) => _gateways = gateways;

    public PaymentResult Route(PaymentRequest request) =>
        _gateways[request.PreferredProvider].Charge(request);
}

public class CheckoutService
{
    private readonly PaymentValidator _validator;
    private readonly PaymentRouter _router;
    private readonly SettlementRecorder _settlement;

    public CheckoutService(PaymentValidator validator, PaymentRouter router, SettlementRecorder settlement)
    { _validator = validator; _router = router; _settlement = settlement; }

    public PaymentResult ProcessPayment(PaymentRequest request)
    {
        _validator.Validate(request);
        var result = _router.Route(request);
        _settlement.Record(result);
        return result;
    }
}
```

Adding a “PayPal” provider next quarter means writing `PayPalGateway : IPaymentGateway` and registering it in the dictionary at the composition root — `CheckoutService`, `PaymentValidator`, and `PaymentRouter` are never touched, and because every gateway honors the same LSP contract, `CheckoutService` can swap providers per-transaction (e.g. for regional routing or failover) without any conditional logic keyed on provider type.
