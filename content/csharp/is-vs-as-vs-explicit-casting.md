---
title: What is the difference between is, as, and explicit casting?
level: junior
summary: is checks compatibility and returns a bool (optionally with pattern-matched binding); as attempts a conversion and returns null on failure instead of throwing; an explicit cast attempts the same conversion but throws InvalidCastException on failure.
tags: [csharp, casting, type-checking]
related: [csharp/what-is-pattern-matching]
---

All three deal with checking or converting an object’s type, but they differ in what happens on failure:

- **`is`** checks whether an object is compatible with a given type and returns a **`bool`** — it never throws. Modern C# (`is` pattern matching) also lets it declare and bind a variable of the checked type in the same expression, avoiding a separate cast afterward.
- **`as`** attempts a conversion and returns the converted reference on success, or **`null`** on failure — it never throws for a failed reference-type conversion (it only works for reference types and nullable value types, since it needs to be able to represent “failed” as `null`).
- **An explicit cast** — `(TargetType)expression` — attempts the same conversion, but **throws an `InvalidCastException`** if the object isn’t actually compatible with the target type. It works for both reference and value types.

The practical choice depends on what you expect and want to happen: use `is` when you just need to branch on type; use `as` (or `is` with pattern binding) when the conversion might legitimately fail and you want to handle that gracefully; use an explicit cast when you’re confident the conversion will succeed and want a loud, immediate failure if that assumption turns out to be wrong.

## Where and how is this used in practice?

```csharp
object obj = "hello";

// is — just a check, no conversion, no exception risk.
if (obj is string) { /* ... */ }

// is with pattern binding — check AND bind in one expression (idiomatic modern C#).
if (obj is string text) Console.WriteLine(text.Length);

// as — attempts conversion, null on failure, no exception.
string? maybeText = obj as string;
if (maybeText is not null) Console.WriteLine(maybeText.Length);

int number = 5;
object boxedNumber = number;
string? wrongCast = boxedNumber as string; // null — no exception, just a failed conversion.

// Explicit cast — throws if the assumption is wrong.
string definitelyText = (string)obj;         // Fine — obj really is a string.
// string bad = (string)boxedNumber;         // Throws InvalidCastException — boxedNumber is an int.
```

`is` with pattern binding (`obj is string text`) has become the idiomatic default for “check and use” in one step in modern C#, since it avoids both the exception risk of an explicit cast and the extra null-check step `as` requires — reaching for a bare explicit cast is best reserved for cases where a failed conversion should genuinely be treated as a programming error worth crashing on.
