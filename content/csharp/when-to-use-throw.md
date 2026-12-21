---
title: When would you use throw?
level: junior
summary: Use throw to signal that a method cannot complete its contract — an invalid argument, a violated precondition, an unrecoverable failure — reserving it for genuinely exceptional situations rather than expected, routine outcomes.
tags: [csharp, exceptions]
related: [csharp/try-catch-finally, csharp/exceptions-for-control-flow]
---

`throw` raises an exception, signaling that the current method **cannot fulfill its contract** and that normal execution should stop, propagating up the call stack until something catches and handles it (or the program terminates if nothing does). Reach for `throw` specifically when:

- **An argument violates a precondition the method requires** — a negative amount passed to `Withdraw`, a `null` passed where a value was required — typically via `ArgumentException`, `ArgumentNullException`, or `ArgumentOutOfRangeException`.
- **An object is in an invalid state for the requested operation** — calling `Start()` on a connection that’s already started — typically via `InvalidOperationException`.
- **A genuinely unrecoverable or unexpected failure occurs** — data that should be impossible to encounter given prior validation, a “this should never happen” branch reached anyway.
- **A method’s documented contract is being violated** by the caller, and continuing would produce silently wrong behavior rather than a loud, immediate failure.

The distinguishing question is whether the situation is genuinely **exceptional** — something the caller isn’t expected to hit as part of normal, correct usage — versus an **expected, routine outcome** that calling code should handle as a normal branch (a user typing invalid input, a file that legitimately might not exist) — the latter case is better served by a return value (`bool`, `TryParse`-style `out`, a nullable/Result type) than an exception (see the deeper discussion of using exceptions for control flow).

## Where and how is this used in practice?

```csharp
public class BankAccount
{
    public decimal Balance { get; private set; }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be positive.", nameof(amount));

        if (amount > Balance)
            throw new InvalidOperationException("Insufficient funds.");

        Balance -= amount;
    }
}

var account = new BankAccount();
try
{
    account.Withdraw(-50); // Violates the method's precondition — genuinely exceptional.
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message); // "Withdrawal amount must be positive."
}
```

`Withdraw` throws rather than silently doing nothing or returning a sentinel value, because a negative withdrawal amount represents a programming error at the call site — something that should never happen with correct calling code — and a loud, immediate exception makes that bug impossible to silently ignore, unlike a return value the caller might forget to check.
