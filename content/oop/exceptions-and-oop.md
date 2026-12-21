---
title: What are exceptions, and how do they relate to OOP?
level: mid
summary: Objects representing an error condition, propagated up the call stack, that use the same class hierarchy and polymorphism as any other type.
tags: [exceptions, oop-fundamentals]
related: [oop/designing-exception-hierarchies]
---

An exception is an object representing an error or unexpected condition, thrown at the point it occurs and propagated up the call stack until some caller catches and handles it. Exceptions are plain OOP objects: they’re organized in a class hierarchy rooted at `System.Exception`, and `catch` blocks use polymorphism and inheritance to decide what to handle — catching a base type also catches any of its derived exception types.

```csharp
public class InsufficientFundsException : Exception
{
    public decimal Shortfall { get; }
    public InsufficientFundsException(decimal shortfall)
        : base($"Insufficient funds, short by {shortfall:C}")
        => Shortfall = shortfall;
}

try
{
    account.Withdraw(500m);
}
catch (InsufficientFundsException ex)   // catches this specific type
{
    Console.WriteLine($"Add {ex.Shortfall:C} to proceed.");
}
catch (Exception ex)                     // catches anything else derived from Exception
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}
```

## Where and how is this used in practice?

Custom exception types let calling code react differently to different, specific failure modes, while still being catchable generically by code that doesn’t care about the distinction:

```csharp
public abstract class PaymentException : Exception
{
    protected PaymentException(string message) : base(message) { }
}

public class CardDeclinedException : PaymentException
{
    public CardDeclinedException() : base("Card was declined.") { }
}

public class PaymentGatewayTimeoutException : PaymentException
{
    public PaymentGatewayTimeoutException() : base("Payment gateway timed out.") { }
}
```

A retry policy can catch just `PaymentGatewayTimeoutException` (worth retrying), while a UI layer can catch the broader `PaymentException` to show a generic “payment failed” message for anything in that family — the same inheritance-based dispatch used everywhere else in OOP applies directly to error handling.
