---
title: What is the difference between var, dynamic, and object?
level: junior
summary: var is compile-time type inference — the actual static type is fixed at compile time, just not written out; object is a static type that erases specific type information; dynamic defers type checking to runtime entirely.
tags: [csharp, fundamentals, typing]
related: [csharp/is-vs-as-vs-explicit-casting]
---

These three look similar (none of them name a specific type at the declaration site) but behave very differently:

- **`var`** is pure **compile-time type inference** — the compiler figures out the actual, specific static type from the right-hand side of the assignment, and the variable is exactly that type from then on, with full compile-time type checking and IntelliSense. `var x = 5;` is indistinguishable from `int x = 5;` after compilation — `var` is just syntax sugar for not writing the type name explicitly.
- **`object`** is the **actual base type** every type in .NET derives from. A variable declared as `object` genuinely only exposes `object`’s members (`ToString()`, `Equals()`, `GetType()`, etc.) at compile time — to call anything more specific, you need an explicit cast, and that cast is checked at compile time (does the target type even exist?) and runtime (does the actual object match?).
- **`dynamic`** bypasses compile-time type checking **entirely** — the compiler doesn’t verify member access at all; instead, it emits code that resolves what member to call **at runtime**, based on the object’s actual type at that moment. Calling a nonexistent method on a `dynamic` variable compiles fine and only fails with a `RuntimeBinderException` when that line actually executes.

## Where and how is this used in practice?

```csharp
var name = "Alice";        // Compiler infers `string` — fully type-checked from here on.
// name = 5;                // Compile error — name IS a string, just written without saying so.

object anything = "Alice"; // Statically typed as `object` — most members are hidden.
// anything.Length;         // Compile error — object has no Length; must cast first.
int length = ((string)anything).Length; // Explicit cast required to access string members.

dynamic mystery = "Alice";
Console.WriteLine(mystery.Length); // Compiles — resolved at RUNTIME, works because it IS a string.
mystery = 5;
// Console.WriteLine(mystery.Length); // Compiles, but throws RuntimeBinderException at runtime —
                                       // int has no Length, and nothing caught that until now.
```

`dynamic`’s main legitimate use cases are interoperating with genuinely dynamic sources — COM interop, reading dynamic JSON/XML shapes, or scripting scenarios — where the shape truly isn’t known until runtime. For everyday application code, `var` (inference with full compile-time safety) and explicit types are strongly preferred, since `dynamic` trades away the compiler’s ability to catch typos and type mismatches before the code ever runs.
