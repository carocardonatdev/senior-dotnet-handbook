---
title: What is the difference between ref, out, and in?
level: junior
summary: All three pass a parameter by reference instead of by value, but differ in the contract: ref requires the argument to be initialized before the call, out requires the method to assign it before returning, and in passes a read-only reference to avoid copying.
tags: [csharp, fundamentals, parameters]
related: [csharp/value-types-vs-reference-types]
---

By default, C# passes arguments **by value** — the method receives a copy (of the value for value types, of the reference for reference types). `ref`, `out`, and `in` all change this to pass the **variable itself by reference**, so the method operates directly on the caller’s storage location — but each comes with a different contract:

- **`ref`** — the argument must be **initialized before the call** (the caller is expected to already have a meaningful value), and the method **may** read and/or reassign it. Changes made inside the method are visible to the caller after the call returns.
- **`out`** — the argument does **not** need to be initialized before the call, but the method **must** assign it before returning (the compiler enforces this — every code path has to set it). This signals “this parameter is really a second return value,” which is exactly how patterns like `int.TryParse(text, out var result)` use it.
- **`in`** (C# 7.2+) — passes a **read-only reference**: the method can read the argument but the compiler prevents it from modifying it. This exists purely for **performance** with large value types (big `struct`s) — it avoids copying the whole struct into the method (like `ref` would avoid), while the read-only contract prevents accidental mutation that `ref` would otherwise allow.

## Where and how is this used in practice?

```csharp
// ref — caller must initialize; method may read AND modify.
void Increment(ref int value) => value++;
int x = 5;
Increment(ref x);
Console.WriteLine(x); // 6

// out — caller doesn't need to initialize; method MUST assign before returning.
bool TryParseAge(string input, out int age)
{
    if (int.TryParse(input, out age)) return true;
    age = 0; // Every path must assign `age`.
    return false;
}
if (TryParseAge("30", out int result)) Console.WriteLine(result); // 30

// in — read-only reference, avoids copying a large struct, compiler blocks mutation.
readonly struct LargeVector { public readonly double X, Y, Z, W; /* ... */ }
double Magnitude(in LargeVector v) => Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z + v.W * v.W);
// v.X = 5; // Compile error if attempted inside Magnitude — `in` is read-only.
```

`TryParseAge` demonstrates the idiomatic .NET “Try” pattern built entirely on `out`: instead of throwing an exception for invalid input, the method returns a `bool` for success/failure and uses `out` to deliver the actual parsed value only when it succeeded — a common, allocation-free alternative to exception-based control flow for expected failure cases.
