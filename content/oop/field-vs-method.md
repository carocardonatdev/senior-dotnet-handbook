---
title: What's the difference between a field/attribute and a method?
level: junior
summary: A field stores an object's state; a method defines its behavior and can act on that state.
tags: [oop-fundamentals, classes]
related: [oop/properties-getters-setters, oop/class-vs-object]
---

A **field** (also called an attribute or member variable) is a piece of data stored directly on an object — it represents state. A **method** is a function defined on a class that represents behavior; it can read and modify the object’s fields, take parameters, and return a result.

```csharp
public class BankAccount
{
    private decimal _balance;   // field: state

    public void Deposit(decimal amount)   // method: behavior
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive.");
        _balance += amount;
    }
}
```

`_balance` is data that persists as part of every `BankAccount` object. `Deposit` is an action that operates on that data, enforcing a rule (`amount` must be positive) that a plain field could never enforce by itself.

## Where and how is this used in practice?

The distinction matters most for encapsulation: exposing raw fields lets any caller set invalid state directly, while methods act as guarded entry points that keep the object always valid.

```csharp
public class BankAccount
{
    private decimal _balance;

    public decimal Balance => _balance;   // read-only exposure, no external mutation

    public void Withdraw(decimal amount)
    {
        if (amount > _balance)
            throw new InvalidOperationException("Insufficient funds.");
        _balance -= amount;
    }
}
```

Here `_balance` is never directly settable from outside `BankAccount` — every change goes through `Deposit`/`Withdraw`, which enforce the account’s rules. Fields hold the truth; methods are the only sanctioned way to change it.
