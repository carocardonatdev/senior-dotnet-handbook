---
title: What does it mean when a class is sealed?
level: junior
summary: sealed prevents a class from being inherited from at all — it's the final link in that hierarchy, which locks in its behavior, can enable JIT devirtualization optimizations, and communicates that the type was never designed to be extended.
tags: [csharp, fundamentals, inheritance, sealed]
related: [csharp/abstract-keyword, csharp/virtual-vs-override-vs-new]
---

A `sealed` class **cannot be inherited from** — attempting `class Derived : SealedClass` is a compile error. It’s the opposite end of the spectrum from `abstract` (a class that *must* be inherited from to be useful): `sealed` says this class is complete and final exactly as written.

Reasons to seal a class:

- **Communicate design intent.** Marking a class `sealed` tells other developers explicitly “this wasn’t designed with extension in mind — don’t try to override its behavior via inheritance,” which prevents accidental misuse of a class that would break if subclassed incorrectly.
- **Lock in invariants.** A class that carefully enforces certain guarantees in its methods can have those guarantees silently broken by an override in a subclass; sealing removes that risk entirely.
- **Performance.** The JIT compiler can sometimes **devirtualize** calls to a sealed class’s members — since no subclass can exist, a virtual method call can potentially be resolved and inlined directly, skipping the usual virtual-dispatch lookup, which a non-sealed class can’t benefit from.
- **A method can also be individually sealed** — `sealed override` on a specific method prevents *that one method* from being overridden further down an inheritance chain, even though the class itself might still be inheritable.

## Where and how is this used in practice?

```csharp
public sealed class EmailValidator // Complete as written — not meant to be extended.
{
    public bool IsValid(string email) => email.Contains('@');
}
// public class StrictEmailValidator : EmailValidator { } // Compile error — EmailValidator is sealed.

public class ReportGenerator
{
    public virtual void Generate() { /* ... */ }
}
public class PdfReportGenerator : ReportGenerator
{
    public sealed override void Generate() { /* ... */ } // Locks THIS override — no further overriding.
}
// public class SpecialPdfReportGenerator : PdfReportGenerator
// {
//     public override void Generate() { } // Compile error — Generate() was sealed in PdfReportGenerator.
// }
```

Many built-in .NET types are `sealed` for exactly these reasons — `string` is `sealed`, precisely because its immutability guarantee (a core part of its design) would be at risk if a subclass could override its behavior; sealing it is what lets every piece of code in the framework rely on that guarantee holding unconditionally.
