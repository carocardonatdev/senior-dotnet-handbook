---
title: What is a delegate?
level: junior
summary: A delegate is a type-safe reference to one or more methods with a matching signature, letting you pass a method as a value — store it in a variable, pass it as a parameter, invoke it later — the foundation events, LINQ, and lambdas are built on.
tags: [csharp, delegates]
related: [csharp/func-action-predicate, csharp/what-is-a-lambda-expression]
---

A delegate is a **type that represents a method signature** — a return type and parameter list — and a variable of that delegate type can hold a reference to any method matching that signature. This lets you treat a method like a value: store it in a variable, pass it as a parameter to another method, return it from a method, and invoke it later through the delegate variable rather than calling the method by name directly.

Declaring a delegate type defines the “shape” a method must have to be assignable to it:

```csharp
public delegate int MathOperation(int a, int b); // Any method taking (int, int), returning int.
```

Delegates are **type-safe** — the compiler checks that any method assigned to a delegate variable actually matches its signature, unlike, say, calling a method by a string name via reflection. They’re also **multicast** — a single delegate variable can hold references to *multiple* methods at once (combined with `+=`), and invoking the delegate calls every one of them in order.

Delegates are the foundation several other C# features are built on: **events** are a delegate-based publish/subscribe mechanism; **`Func<>`/`Action<>`/`Predicate<>`** are generic, pre-defined delegate types covering the most common shapes so you rarely need to declare a custom delegate type yourself; and **lambda expressions** are a concise syntax for creating a method to assign to a delegate inline.

## Where and how is this used in practice?

```csharp
public delegate int MathOperation(int a, int b);

static int Add(int a, int b) => a + b;
static int Multiply(int a, int b) => a * b;

MathOperation operation = Add;       // The delegate now REFERENCES the Add method.
Console.WriteLine(operation(3, 4));   // 7 — invokes Add through the delegate.

operation = Multiply;                // Reassigning — now references a DIFFERENT method.
Console.WriteLine(operation(3, 4));   // 12 — invokes Multiply instead.

// Passing a method AS A VALUE into another method — this is the real payoff.
static void PerformOperation(int a, int b, MathOperation op)
    => Console.WriteLine(op(a, b));

PerformOperation(5, 6, Add);      // 11
PerformOperation(5, 6, Multiply); // 30
```

`PerformOperation` doesn’t know or care whether it’s given `Add` or `Multiply` — it just invokes whatever method the caller passed in as the `MathOperation` delegate — which is exactly the mechanism that makes passing behavior around as a first-class value possible in C#, well before LINQ or lambdas layer more convenient syntax on top of it.
