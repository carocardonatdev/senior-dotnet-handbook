---
title: What is a lambda expression?
level: junior
summary: A lambda expression is a concise, inline syntax for writing a small anonymous method — parameters followed by =>, then a body — used almost everywhere a delegate (Func<>, Action<>, or a custom delegate type) is expected, without declaring a separate named method.
tags: [csharp, delegates, lambda]
related: [csharp/what-is-a-delegate, csharp/func-action-predicate]
---

A lambda expression is a compact way to write an **anonymous method** inline, using the `=>` (“goes to”) syntax: parameters on the left, the method body on the right. Anywhere a delegate type is expected (`Func<>`, `Action<>`, a custom `delegate`, an event handler), a lambda can be written directly at that point instead of defining a separate, named method elsewhere and referencing it by name.

Two forms:

- **Expression lambda** — `x => x * 2` — the body is a single expression, whose value is automatically returned (no `return` keyword, no braces).
- **Statement lambda** — `x => { Console.WriteLine(x); return x * 2; }` — braces and an explicit `return`, for a body needing more than one statement.

Lambdas can also **capture variables** from the enclosing scope (forming a **closure**) — a lambda can reference a local variable from the method it’s declared in, and that variable’s value (or, for a mutable variable, its current value at invocation time) is captured and remains accessible even after the enclosing method returns.

## Where and how is this used in practice?

```csharp
// Expression lambda — implicit return, no braces.
Func<int, int> square = x => x * x;
Console.WriteLine(square(5)); // 25

// Statement lambda — multiple statements, explicit return.
Func<int, string> describe = x =>
{
    if (x % 2 == 0) return "even";
    return "odd";
};

// The everyday use case — inline, unnamed, used exactly once, right where it's needed.
List<int> numbers = new() { 1, 2, 3, 4, 5 };
var evens = numbers.Where(n => n % 2 == 0).ToList(); // Lambda passed directly as Func<int, bool>.

// Closure — captures `threshold` from the enclosing scope.
int threshold = 3;
var aboveThreshold = numbers.Where(n => n > threshold).ToList(); // "threshold" captured from outside.
threshold = 4; // Changing it AFTER the lambda was created still affects it, if re-evaluated later.
```

Without lambdas, `numbers.Where(n => n % 2 == 0)` would require declaring a separate named method (`static bool IsEven(int n) => n % 2 == 0;`) just to pass as `numbers.Where(IsEven)` — for one-off, short predicates used exactly once, a lambda expresses the same logic inline, right where it’s used, without the ceremony of a separate named method declared elsewhere.
