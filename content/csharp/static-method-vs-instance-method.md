---
title: What is the difference between a static method and an instance method?
level: junior
summary: A static method belongs to the type and is called without any object; an instance method belongs to a specific object, is called through a variable holding that object, and has implicit access to that object's state via 'this'.
tags: [csharp, fundamentals, static]
related: [csharp/static-keyword]
---

- **An instance method** operates on **a specific object’s state**. It’s called through a variable holding an instance (`myAccount.Withdraw(100)`), and inside the method, `this` refers to that particular object — the method can read and modify that instance’s fields and properties directly. Two different instances calling the same instance method operate on their own independent state.
- **A static method** operates on **no particular instance** — it’s called through the type name (`Math.Sqrt(16)`), has no `this`, and cannot directly access any instance’s fields (there isn’t one to access). It can only work with its parameters and other static members.

The choice between them is really a question about what the method conceptually needs: does this operation belong to *one specific object’s* behavior/state, or is it a general-purpose operation that doesn’t depend on any particular instance at all?

## Where and how is this used in practice?

```csharp
public class BankAccount
{
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount) // Instance method — operates on THIS account's Balance.
    {
        Balance += amount; // Implicitly `this.Balance` — refers to the specific instance.
    }

    public static BankAccount CreateWithBonus(decimal initialDeposit) // Static — no instance yet.
    {
        var account = new BankAccount();
        account.Deposit(initialDeposit + 10); // Creates and returns a NEW instance — a factory.
        return account;
    }
}

var a = new BankAccount();
var b = new BankAccount();
a.Deposit(100);   // Instance method — only affects `a`'s Balance.
b.Deposit(50);    // Only affects `b`'s Balance — completely independent from `a`.

var bonusAccount = BankAccount.CreateWithBonus(100); // Called on the TYPE, not an instance.
```

`Deposit` needs a specific account’s balance to modify, so it’s an instance method; `CreateWithBonus` doesn’t operate on any existing account’s state (it creates a new one), so it’s static — this is the same reasoning that makes most factory-style creation methods static, while any method that reads or mutates “this particular object’s data” needs to be an instance method.
