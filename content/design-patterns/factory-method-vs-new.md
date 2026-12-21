---
title: What is the difference between Factory Method and simply using new?
level: junior
summary: new binds calling code to one concrete class at compile time; Factory Method binds it to an abstraction, deferring the concrete-type decision to a method that can change or vary without touching every call site.
tags: [design-patterns, factory-method, creational]
related: [design-patterns/factory-method-pattern]
---

Calling `new ConcreteClass()` directly hard-codes the exact type being created at that call site, at compile time. Every place that needs an instance repeats that same concrete type name, and every place is coupled to that specific class — if the type needs to change (a different implementation, a different constructor, extra setup logic), every call site that used `new` has to be found and edited.

Factory Method replaces those scattered `new` calls with a single method that returns an **abstraction** (an interface or base class). Calling code depends only on that abstraction; the decision of which concrete type to instantiate — and any setup logic that decision requires — lives in exactly one place.

The concrete differences:

- **Coupling**: `new` couples the caller to one concrete class; Factory Method couples the caller to an interface, and the concrete class only to the factory itself.
- **Flexibility**: `new` can’t decide between multiple types at runtime without a conditional at the call site; Factory Method encapsulates that decision once.
- **Testability**: code that calls `new SmtpEmailSender()` internally can’t be tested without a real `SmtpEmailSender`; code that receives an `IEmailSender` from a factory (or via DI) can be tested with a fake implementation.
- **Cost**: Factory Method adds an interface, a factory class/method, and a layer of indirection — real overhead that isn’t worth paying when a type is simple, has one implementation, and will never reasonably need to vary or be mocked.

## Where and how is this used in practice?

```csharp
// Direct `new`: works, but every caller is coupled to SmtpEmailSender specifically,
// and a unit test can't substitute a fake without touching real SMTP infrastructure.
public class OrderService
{
    public void NotifyCustomer(Order order)
    {
        var sender = new SmtpEmailSender(); // Concrete type, hard-coded here.
        sender.Send(order.CustomerEmail, "Your order shipped!");
    }
}

// Factory Method: OrderService depends on the interface; the factory owns the `new`.
public class OrderService
{
    private readonly IEmailSenderFactory _senderFactory;
    public OrderService(IEmailSenderFactory senderFactory) => _senderFactory = senderFactory;

    public void NotifyCustomer(Order order)
    {
        IEmailSender sender = _senderFactory.Create(); // Concrete type decided elsewhere.
        sender.Send(order.CustomerEmail, "Your order shipped!");
    }
}
```

The rule of thumb: reach for plain `new` when a type is simple and unlikely to vary or need mocking (a `List<T>`, a small value object); reach for Factory Method when the concrete type needs to vary by context, or when isolating that `new` call behind an interface is what makes the calling class unit-testable.
