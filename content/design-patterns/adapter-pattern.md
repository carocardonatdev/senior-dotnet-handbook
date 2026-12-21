---
title: What is the Adapter pattern?
level: junior
summary: Adapter wraps an existing class with an incompatible interface behind the interface your code expects, letting two otherwise-incompatible pieces of code work together without modifying either one.
tags: [design-patterns, structural, adapter]
related: [design-patterns/facade-pattern, design-patterns/decorator-pattern]
---

Adapter is a **structural pattern** that converts the interface of one class into another interface that calling code expects, without modifying either the caller or the class being adapted. It’s the software equivalent of a physical power-plug adapter: it doesn’t change either side, it just translates between them.

The typical trigger is integrating a **third-party library or legacy class** whose method signatures don’t match an interface your application already depends on. Rather than rewriting either the third-party code (which you may not own) or every caller (which may be extensive), you write a thin adapter class that implements your interface and internally delegates to the incompatible one, translating calls and data shapes as needed.

## Where and how is this used in practice?

```csharp
// Your application's interface — everything in your codebase depends on this.
public interface IPaymentGateway
{
    PaymentResult Charge(decimal amount, string currency);
}

// A third-party SDK you don't control, with a totally different shape.
public class LegacyPaymentSdk
{
    public LegacyResponse ProcessPayment(int amountInCents, string currencyCode) { /* ... */ }
}

// Adapter: implements YOUR interface, translates to THEIR shape internally.
public class LegacyPaymentAdapter : IPaymentGateway
{
    private readonly LegacyPaymentSdk _sdk;
    public LegacyPaymentAdapter(LegacyPaymentSdk sdk) => _sdk = sdk;

    public PaymentResult Charge(decimal amount, string currency)
    {
        var response = _sdk.ProcessPayment((int)(amount * 100), currency);
        return new PaymentResult(response.Success, response.TransactionId);
    }
}
```

Everywhere else in the application, code depends only on `IPaymentGateway` — it has no idea `LegacyPaymentSdk` exists. If the payment provider is swapped later, only a new adapter is written; nothing that calls `IPaymentGateway.Charge` needs to change. This is the same mechanism used by `.NET`’s own `ILogger` implementations that wrap third-party logging libraries (Serilog, NLog) behind one common interface.
