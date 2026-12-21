---
title: Is it a good practice to use exceptions for normal control flow?
level: junior
summary: No — exceptions are relatively expensive to throw (stack unwinding, stack trace capture) and are meant for genuinely exceptional situations; using them for expected, routine outcomes hurts performance and readability compared to a plain return value or Try-pattern.
tags: [csharp, exceptions, best-practices, performance]
related: [csharp/when-to-use-throw, csharp/exception-propagation]
---

No — using exceptions to implement normal, expected branching logic is considered an anti-pattern in .NET, for two concrete reasons:

- **Performance.** Throwing an exception is substantially more expensive than a normal method return — the runtime has to capture a stack trace, unwind the call stack looking for a matching `catch`, and construct the exception object. For a failure that happens routinely (e.g. “does this key exist” checked in a hot loop), that cost adds up in a way a simple `bool` return never would.
- **Readability and intent.** Exceptions are meant to signal something *exceptional* — a violated precondition, an unrecoverable failure. Using `throw`/`catch` for an outcome that’s actually a normal, expected part of the method’s behavior (like “the user’s input didn’t parse, please tell them”) obscures that this is routine, expected logic behind machinery designed for rare, abnormal situations — a reader sees a `try/catch` and reasonably assumes something unusual is being guarded against.

.NET’s own standard library reflects this distinction directly: `int.Parse` throws `FormatException` for invalid input (treating it as exceptional), while `int.TryParse` returns a `bool` and uses an `out` parameter for the same operation (treating “invalid input” as a normal, expected outcome) — both exist specifically so callers can choose the right one for their situation.

## Where and how is this used in practice?

```csharp
// Using exceptions for routine, expected control flow — an anti-pattern.
int ParseOrZeroBad(string input)
{
    try { return int.Parse(input); }
    catch (FormatException) { return 0; } // "Invalid input" is a ROUTINE outcome here, not exceptional.
}

// The idiomatic alternative — a normal return value for an expected outcome.
int ParseOrZeroGood(string input)
{
    return int.TryParse(input, out int result) ? result : 0; // No exception involved at all.
}

// Checking dictionary membership in a hot loop — exceptions here would be genuinely costly.
Dictionary<string, int> cache = GetCache();
if (cache.TryGetValue("key", out int value)) // Normal return value, checked routinely.
{
    // ...
}
// vs. the anti-pattern: wrapping cache["key"] in try/catch(KeyNotFoundException) on every lookup.
```

`ParseOrZeroBad` treats malformed user input — something that happens routinely and is entirely expected — as an exceptional event requiring the overhead and machinery of exception handling; `ParseOrZeroGood` expresses the exact same logic as a normal conditional branch, which is both faster and reads as what it actually is: expected, everyday control flow, not crisis handling.
