---
title: When would you create a custom exception?
level: junior
summary: Create a custom exception type when a failure represents a specific, domain-meaningful condition that calling code needs to catch and react to distinctly — not for every error, and not as a substitute for expected, routine outcomes.
tags: [csharp, exceptions, best-practices]
related: [csharp/why-avoid-catching-exception-directly]
---

A custom exception type (a class deriving from `Exception`, or a more specific built-in exception type) is worth creating when:

- **The failure represents a distinct, domain-specific condition** that calling code might want to catch and handle *differently* from other failures — `InsufficientFundsException` versus a generic `InvalidOperationException` lets a caller specifically catch and react to “not enough money” without accidentally also catching unrelated `InvalidOperationException`s from elsewhere in the same `try` block.
- **The exception needs to carry extra, structured data** relevant to that specific failure — an `InsufficientFundsException` can carry the `RequestedAmount` and `AvailableBalance` as properties, giving the catching code (or a log) structured detail a generic exception’s `Message` string alone wouldn’t provide.
- **The type name itself documents intent.** `catch (OrderAlreadyShippedException)` in calling code is immediately self-explanatory, in a way `catch (InvalidOperationException)` (which could mean many different things across a codebase) isn’t.

**When not to**: don’t create a new exception type for every possible failure — if nothing in the codebase will ever catch it specifically (by its exact type) rather than just logging and reporting it generically, a built-in type (`ArgumentException`, `InvalidOperationException`) is simpler and communicates just as much. Custom exceptions earn their existence when they change how calling code actually behaves, not as a matter of course.

## Where and how is this used in practice?

```csharp
public class InsufficientFundsException : Exception
{
    public decimal RequestedAmount { get; }
    public decimal AvailableBalance { get; }

    public InsufficientFundsException(decimal requested, decimal available)
        : base($"Cannot withdraw {requested:C}; only {available:C} available.")
    {
        RequestedAmount = requested;
        AvailableBalance = available;
    }
}

public class BankAccount
{
    public decimal Balance { get; private set; }
    public void Withdraw(decimal amount)
    {
        if (amount > Balance)
            throw new InsufficientFundsException(amount, Balance); // Carries structured detail.
        Balance -= amount;
    }
}

try
{
    account.Withdraw(500);
}
catch (InsufficientFundsException ex) // Caught SPECIFICALLY — not lumped in with other failures.
{
    Console.WriteLine($"Short by {ex.RequestedAmount - ex.AvailableBalance:C}"); // Uses the extra data.
}
```

`InsufficientFundsException` lets calling code react specifically to *this* failure — offering a top-up flow, say — without that logic accidentally triggering for an unrelated `InvalidOperationException` thrown elsewhere in the same method, and the `RequestedAmount`/ `AvailableBalance` properties give the catch block structured data a generic exception’s message string couldn’t provide as cleanly.
