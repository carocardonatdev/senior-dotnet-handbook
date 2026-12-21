---
title: What is an interface and what is it for?
level: mid
summary: A contract declaring what members a type must implement, without dictating how — enabling polymorphism without inheritance.
tags: [interfaces, polymorphism, abstraction]
related: [oop/abstract-class-vs-interface, oop/interface-segregation-principle]
---

An interface declares a set of members — methods, properties, events — that an implementing type must provide, without specifying any implementation itself. It’s a pure contract: “anything that implements `IPaymentProcessor` must have a `ChargeAsync` method,” with no assumption about how that method works internally.

```csharp
public interface IPaymentProcessor
{
    Task<PaymentResult> ChargeAsync(Money amount, string customerId);
}

public class StripePaymentProcessor : IPaymentProcessor
{
    public Task<PaymentResult> ChargeAsync(Money amount, string customerId) => /* ... */ null!;
}
```

Interfaces enable polymorphism without requiring a shared base class, and a single class can implement multiple interfaces — sidestepping the single-inheritance limitation. They’re also the foundation of dependency inversion: high-level code depends on the interface, not on any specific implementation.

## Where and how is this used in practice?

Interfaces are the backbone of dependency injection: services declare dependencies as interfaces, and the concrete implementation is supplied (and swappable) at composition time.

```csharp
public class OrderService
{
    private readonly IPaymentProcessor _paymentProcessor;

    public OrderService(IPaymentProcessor paymentProcessor)
        => _paymentProcessor = paymentProcessor;
}

// composition root
services.AddScoped<IPaymentProcessor, StripePaymentProcessor>();
```

`OrderService` never knows or cares whether it’s talking to Stripe, PayPal, or a test double — it only depends on the `IPaymentProcessor` contract, which is exactly what makes the implementation swappable (for a different provider, or for a mock in unit tests) without touching `OrderService`.
