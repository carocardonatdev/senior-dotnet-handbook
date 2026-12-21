---
title: What is a "silent" LSP violation (compiles fine but breaks behavior)?
level: mid
summary: A subclass that type-checks correctly but subtly changes behavior the base type's callers relied on — no exception, no compiler error, just a wrong result somewhere downstream.
tags: [solid, lsp]
related: [solid/liskov-substitution-principle, solid/detecting-lsp-violation-statically]
---

A “silent” LSP violation is one where the subclass satisfies the compiler completely — correct signatures, no new exceptions thrown, no obvious `NotImplementedException` — but still changes observable behavior in a way that breaks assumptions the base type’s callers relied on. Unlike a throwing override (loud, easy to spot in a stack trace), a silent violation produces a *wrong result*, discovered only much later, often far from the actual cause.

The usual culprits are mutable shared state and side effects that differ subtly between the base class and the override — ordering guarantees, idempotency, whether a collection is copied or referenced, or numeric precision.

## Where and how is this used in practice?

```csharp
public class Account
{
    public decimal Balance { get; protected set; }

    // Contract (implied by every caller): withdrawing more than the balance throws.
    public virtual void Withdraw(decimal amount)
    {
        if (amount > Balance) throw new InvalidOperationException("Insufficient funds.");
        Balance -= amount;
    }
}

// Silent LSP violation: compiles fine, never throws, but silently allows an
// overdraft the base contract promised was impossible.
public class OverdraftAccount : Account
{
    public override void Withdraw(decimal amount) => Balance -= amount;
}
```

Code written as `account.Withdraw(1000); Assert(account.Balance >= 0);` passes for every real `Account`, but silently produces a negative balance for `OverdraftAccount` — no exception, no compiler warning, just a number that’s wrong somewhere downstream in a report or a reconciliation job. These are the most expensive LSP violations to debug precisely because nothing fails loudly at the point of substitution.
