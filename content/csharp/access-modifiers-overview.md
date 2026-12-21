---
title: What is the difference between private, protected, internal, protected internal, and public?
level: junior
summary: These five access modifiers control visibility along two independent axes — inheritance (protected) and assembly boundary (internal) — from private (declaring type only) up to public (anywhere).
tags: [csharp, fundamentals, access-modifiers, encapsulation]
related: [csharp/sealed-class]
---

Access modifiers control **where a member can be accessed from**, along two independent dimensions: whether a derived class can see it, and whether code in another assembly can see it.

- **`private`** — visible only within the **declaring type itself** (including nested types). The most restrictive, and the sensible default for implementation details that shouldn’t leak anywhere else.
- **`protected`** — visible within the declaring type **and any type that inherits from it**, regardless of which assembly the derived type lives in. Not visible to unrelated code, even within the same assembly.
- **`internal`** — visible to **any code in the same assembly**, but not to other assemblies (unless explicitly exposed via `InternalsVisibleTo`). Useful for members that need to be shared across classes within one project without becoming part of its public API surface.
- **`protected internal`** — the **union** of `protected` OR `internal`: visible to derived types (anywhere) **or** to any code in the same assembly (even without inheriting). Broader than either alone.
- **`public`** — visible from **anywhere**: any type, in any assembly, with no restriction.

There’s also `private protected` (C# 7.2+, easy to mix up with `protected internal`) — the **intersection**, not the union: visible only to derived types that are *also* in the same assembly, narrower than either `protected` or `internal` alone.

## Where and how is this used in practice?

```csharp
public class Account
{
    private decimal _balance;                 // Implementation detail — only Account itself.
    protected void LogTransaction(string msg)  // Derived classes can use this, external code can't.
        => Console.WriteLine(msg);
    internal void ResetForTesting()            // Same-assembly test code can call this.
        => _balance = 0;
    protected internal decimal RawBalance => _balance; // Derived classes OR same-assembly code.
    public decimal Balance => _balance;        // The actual public API surface.
}

public class SavingsAccount : Account
{
    public void ApplyInterest(decimal rate)
    {
        LogTransaction("Interest applied"); // OK — protected, and this IS a derived class.
    }
}
```

The general design guidance: default to `private` for everything, and widen access only when a specific, identified need exists (a derived class needs a hook, another class in the same project needs coordinated access, or external consumers genuinely need this as part of the public API) — narrower access is what keeps a class’s implementation free to change without breaking anything outside it.
