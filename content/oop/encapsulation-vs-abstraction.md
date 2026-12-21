---
title: What is the difference between encapsulation and abstraction?
level: junior
summary: Hiding implementation details vs hiding complexity behind a simpler interface.
tags: [encapsulation, abstraction, oop-principles]
related: [oop/composition-over-inheritance]
---

**Encapsulation** is about bundling data and the methods that operate on it into a single unit (a class), and restricting direct access to its internal state — usually via access modifiers (`private`, `protected`) and exposing controlled entry points (properties, methods).

**Abstraction** is about hiding *complexity*, not just *access*. It defines a simplified, high-level interface (often an `interface` or `abstract class`) so callers can work with “what an object does” without knowing “how it does it.”

The two are related but answer different questions:

- Encapsulation asks: “Who is allowed to touch this state?”
- Abstraction asks: “How much of this system’s complexity does the caller need to see?”

## Where and how is this used in practice?

A payment processing service is a good example. Client code depends on an abstraction:

```csharp
public interface IPaymentProcessor
{
    Task<PaymentResult> ChargeAsync(Money amount, string customerId);
}
```

The concrete implementation encapsulates all the messy details — API keys, retry logic, provider-specific request shapes — behind private fields and methods:

```csharp
public class StripePaymentProcessor : IPaymentProcessor
{
    private readonly string _apiKey; // encapsulated: no external code touches this directly
    private readonly HttpClient _client;

    public async Task<PaymentResult> ChargeAsync(Money amount, string customerId)
    {
        // implementation details fully hidden from the caller
        var request = BuildStripeRequest(amount, customerId);
        var response = await _client.PostAsync("/charges", request);
        return ParseResult(response);
    }

    private HttpRequestMessage BuildStripeRequest(Money amount, string customerId) => /* ... */ null!;
    private PaymentResult ParseResult(HttpResponseMessage response) => /* ... */ null!;
}
```

Callers only ever see `IPaymentProcessor.ChargeAsync` — the abstraction. Swapping Stripe for another provider later doesn’t ripple through the codebase, because the complexity was never exposed in the first place.
