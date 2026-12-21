---
title: What is abstraction?
level: junior
summary: Abstraction exposes only what a consumer needs to know to use something — a name, its inputs and outputs — while hiding the implementation details behind it, so callers depend on WHAT something does, not HOW it does it.
tags: [csharp, oop, abstraction]
related: [csharp/four-pillars-of-oop, csharp/interface-vs-abstract-class]
---

Abstraction means presenting a **simplified, essential interface** to something complex, and hiding the implementation details that consumers don’t need to know about to use it correctly. When you call `list.Sort()`, you don’t need to know which sorting algorithm `List<T>` uses internally, how it handles the comparison, or how it swaps elements — you only need to know *what* calling `Sort()` does. That’s abstraction: the complexity still exists, it’s just not something the caller has to think about.

This is closely related to, but distinct from, encapsulation: **encapsulation** is the mechanism (restricting access, bundling data with behavior) that *makes* abstraction possible; **abstraction** is the *result* — a simplified mental model consumers can rely on without needing to understand the internals. In C#, abstraction is expressed through interfaces, abstract classes, and simply well-designed public APIs that hide implementation details behind meaningful method names.

## Where and how is this used in practice?

```csharp
public interface IEmailSender
{
    void Send(string to, string subject, string body); // The essential WHAT — nothing about HOW.
}

public class SmtpEmailSender : IEmailSender
{
    public void Send(string to, string subject, string body)
    {
        // SMTP connection setup, authentication, retry logic, encoding — all hidden.
        // Callers never see or think about any of this.
    }
}

public class OrderService
{
    private readonly IEmailSender _emailSender;
    public OrderService(IEmailSender emailSender) => _emailSender = emailSender;

    public void NotifyCustomer(string email)
    {
        _emailSender.Send(email, "Order confirmed", "Thank you for your order!");
        // OrderService has NO idea whether this goes over SMTP, an HTTP API, or anything else.
    }
}
```

`OrderService` depends only on `IEmailSender`’s abstraction — three method parameters, one clear purpose — and is completely insulated from every detail of how `SmtpEmailSender` actually delivers an email. If the SMTP implementation is swapped for a third-party email API tomorrow, `OrderService` doesn’t need to change at all, because it was only ever written against the abstraction, never the implementation.
