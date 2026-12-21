---
title: What are nullable reference types?
level: junior
summary: A compile-time annotation feature (C# 8+) where reference types are treated as non-nullable by default, and a type must be explicitly marked with ? to be allowed to hold null — the compiler then warns wherever a possibly-null reference is used unsafely.
tags: [csharp, fundamentals, nullable, null-safety]
related: [csharp/nullable-value-types]
---

Before C# 8, every reference type variable could always hold `null`, with no compiler help tracking whether a given reference actually might be null at a given point — every `NullReferenceException` was a runtime surprise. **Nullable reference types** (NRT) is a compile-time-only annotation feature, enabled per-project (`<Nullable>enable</Nullable>` in the `.csproj`) or per-file (`#nullable enable`), that flips the default: once enabled, a plain reference type like `string` is treated as **non-nullable** — the compiler expects it to always hold a real instance — and a type must be explicitly written `string?` to signal “this can legitimately be null.”

With NRT enabled, the compiler tracks null-state through your code via static flow analysis and emits **warnings** (not compile errors, by default) at the specific points where a possibly-null reference is dereferenced without a check, or where a `null` is assigned to a non-nullable variable. This surfaces a large class of null-reference bugs *at compile time* — as warnings the author is expected to address — instead of leaving every dereference as a potential runtime crash.

**Important nuance**: NRT is purely a compile-time analysis. It doesn’t change runtime behavior at all — a non-nullable `string` can still technically be assigned `null` (e.g. via `null!`, deserialization, or an unannotated external library), and dereferencing it would still throw a real `NullReferenceException`. NRT is a static-analysis safety net, not a runtime guarantee.

## Where and how is this used in practice?

```csharp
#nullable enable

public class Customer
{
    public string Name { get; set; } = "";       // Non-nullable — compiler expects this is never null.
    public string? MiddleName { get; set; }        // Nullable — explicitly allowed to be null.
}

void PrintMiddleName(Customer c)
{
    Console.WriteLine(c.MiddleName.Length); // COMPILER WARNING: MiddleName may be null here.
}

void PrintMiddleNameSafely(Customer c)
{
    if (c.MiddleName is not null)
        Console.WriteLine(c.MiddleName.Length); // No warning — compiler tracked the null-check.
}
```

The warnings from `PrintMiddleName` show up directly in the IDE and build output, pushing the author to add a null check (or use `?.`/`??`) before the code is even run — catching a bug class that used to only surface as a `NullReferenceException` in production, now visible right where the unsafe dereference happens.
