---
title: What is encapsulation?
level: junior
summary: Encapsulation bundles an object's data with the behavior that operates on it, and restricts direct outside access to that data — so the object itself controls how and whether its internal state can be changed.
tags: [csharp, oop, encapsulation]
related: [csharp/four-pillars-of-oop, csharp/access-modifiers-overview]
---

Encapsulation is the practice of **bundling data together with the methods that operate on it**, and hiding that data behind a controlled interface rather than exposing raw fields directly to outside code. The object itself decides what changes to its own state are allowed — external code can only affect that state through the methods/properties the object chooses to expose, never by reaching in and setting a field directly.

This matters because it lets a class **enforce its own invariants**. A `BankAccount` that exposes `Balance` as a public settable field can have that balance set to any value, including a negative one, by any code that touches it — nothing stops an invalid state. A `BankAccount` that only allows balance changes through a `Withdraw` method can validate every change (reject an overdraft) in exactly one place, guaranteeing the balance is always in a valid state no matter how many different places in the codebase call `Withdraw`.

## Where and how is this used in practice?

```csharp
// Without encapsulation: nothing prevents an invalid state.
public class UnsafeAccount
{
    public decimal Balance; // Public field — anyone can set it to anything.
}
var unsafeAcc = new UnsafeAccount();
unsafeAcc.Balance = -500; // Perfectly legal, and silently wrong.

// With encapsulation: the class controls every path that can change its state.
public class Account
{
    public decimal Balance { get; private set; } // Readable externally, only settable internally.

    public void Withdraw(decimal amount)
    {
        if (amount > Balance)
            throw new InvalidOperationException("Insufficient funds.");
        Balance -= amount; // The ONLY code path that can reduce Balance.
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit must be positive.");
        Balance += amount;
    }
}
var acc = new Account();
// acc.Balance = -500; // Compile error — no public setter exists.
acc.Withdraw(100); // Throws — validated, can never leave Balance in an invalid state.
```

`Account.Balance` can never become negative through any path, because there’s exactly one gate (`Withdraw`) controlling reductions, and that gate always validates — encapsulation is what makes that guarantee possible to state and trust, rather than something every caller has to remember to check for themselves.
