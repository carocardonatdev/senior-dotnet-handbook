---
title: How would you design exception hierarchies for a large system?
level: senior
summary: Group exceptions by how callers need to react to them, not by how the error was internally caused, and keep the hierarchy shallow.
tags: [exceptions, architecture, design-principles]
related: [oop/exceptions-and-oop, oop/liskov-substitution-principle]
---

A good exception hierarchy is designed around **how callers need to react**, not around internal implementation detail. If two errors require the same handling from every caller, they probably shouldn’t be different exception types; if they require genuinely different handling, they should be distinguishable by type so a `catch` clause can target exactly one of them.

A common, effective shape: one base exception per bounded context/module, with a small number of meaningful subtypes underneath it — deep hierarchies (`PaymentGatewayCardDeclinedTimeoutException`) add ceremony without adding any real catch-site value.

```csharp
public abstract class PaymentException : Exception
{
    protected PaymentException(string message, Exception? inner = null) : base(message, inner) { }
}

public class CardDeclinedException : PaymentException
{
    public CardDeclinedException() : base("Card was declined.") { }
}

public class PaymentProviderUnavailableException : PaymentException
{
    public PaymentProviderUnavailableException(Exception inner)
        : base("Payment provider is unavailable.", inner) { }
}
```

`CardDeclinedException` needs a different reaction (tell the user, don’t retry) than `PaymentProviderUnavailableException` (retry with backoff) — that’s the actual criterion for splitting them into distinct types, not just “these happen for different technical reasons.”

## Where and how is this used in practice?

At API/service boundaries, internal exception hierarchies are typically translated into a smaller, stable public contract, so internal refactoring of the exception hierarchy never becomes a breaking change for consumers:

```csharp
try
{
    await _paymentGateway.ChargeAsync(amount);
}
catch (CardDeclinedException)
{
    return Results.BadRequest(new { error = "card_declined" });
}
catch (PaymentException ex)   // catches everything else in the payment family generically
{
    _logger.LogError(ex, "Unhandled payment failure.");
    return Results.Problem("Payment failed.");
}
```

This layering — specific types where callers genuinely branch, a common base for everything else — is what keeps exception handling code manageable as a system grows, instead of every call site needing to know about every possible failure mode individually.
