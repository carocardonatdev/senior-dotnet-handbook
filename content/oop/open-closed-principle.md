---
title: What is the Open/Closed Principle, and how do you apply it in a real design?
level: senior
summary: Software entities should be open for extension but closed for modification — add new behavior without editing existing, working code.
tags: [solid, design-principles]
related: [oop/single-responsibility-principle, oop/liskov-substitution-principle, oop/interface-segregation-principle, oop/dependency-inversion-principle]
---

The Open/Closed Principle (the “O” in SOLID) states that a class should be **open for extension** (new behavior can be added) but **closed for modification** (existing, tested code doesn’t need to change to support that new behavior). In practice this is achieved through polymorphism: depend on an abstraction, and add new behavior by adding a new implementation of it, not by editing a growing `switch` statement inside existing code.

```csharp
// Violates OCP: adding a shape means editing this method
public double CalculateArea(object shape) => shape switch
{
    Circle c => Math.PI * c.Radius * c.Radius,
    Square s => s.Side * s.Side,
    // every new shape requires touching this method again
    _ => throw new NotSupportedException()
};

// Follows OCP: new shapes extend the system without modifying existing code
public interface IShape { double Area(); }
public class Circle : IShape { public double Radius; public double Area() => Math.PI * Radius * Radius; }
public class Square : IShape { public double Side; public double Area() => Side * Side; }

public double CalculateArea(IShape shape) => shape.Area();   // never needs to change again
```

## Where and how is this used in practice?

Payment processing is a common real-world case: adding a new payment provider shouldn’t require touching the order checkout logic that already works and is already tested.

```csharp
public interface IPaymentProcessor
{
    Task<PaymentResult> ChargeAsync(Money amount);
}

public class CheckoutService
{
    private readonly IPaymentProcessor _processor;
    public CheckoutService(IPaymentProcessor processor) => _processor = processor;

    public Task<PaymentResult> Checkout(Money total) => _processor.ChargeAsync(total);
    // Adding PayPalProcessor, ApplePayProcessor, etc. never touches this class
}
```

The principle isn’t absolute — some modification is inevitable as requirements genuinely evolve — but the goal is to identify the axes most likely to change (payment providers, notification channels, export formats) and design those specifically behind an abstraction, so growth happens by addition rather than by risky edits to code that already works.
