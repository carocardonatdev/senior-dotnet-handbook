---
title: What are Func<>, Action<>, and Predicate<>?
level: junior
summary: Built-in generic delegate types covering the most common method shapes so you rarely need to declare a custom delegate: Func<> returns a value, Action<> returns nothing (void), and Predicate<> is a Func<T,bool> specifically meant for a true/false test.
tags: [csharp, delegates]
related: [csharp/what-is-a-delegate, csharp/what-is-a-lambda-expression]
---

Before these existed, using a delegate meant declaring your own custom delegate type for every distinct method shape you needed. .NET provides three generic delegate families that cover almost every common case, so a custom `delegate` declaration is rarely needed anymore:

- **`Func<T1, ..., TResult>`** — represents a method that takes zero or more parameters and **returns a value** of type `TResult` (always the *last* type parameter). `Func<int, int, int>` is a method taking two `int`s and returning an `int`.
- **`Action<T1, ...>`** — represents a method that takes zero or more parameters and **returns nothing** (`void`). `Action<string>` is a method taking a `string` and returning nothing; parameterless `Action` (no type arguments) takes nothing and returns nothing.
- **`Predicate<T>`** — represents a method taking one parameter of type `T` and returning `bool` — functionally identical to `Func<T, bool>`, but with a name that communicates intent (“this is a yes/no test”). LINQ generally uses `Func<T, bool>` instead of `Predicate<T>` for its predicates, which is why `Predicate<T>` shows up mostly in older APIs like `List<T>.Find`.

## Where and how is this used in practice?

```csharp
Func<int, int, int> add = (a, b) => a + b;         // Takes 2 ints, returns an int.
Console.WriteLine(add(3, 4));                        // 7

Action<string> log = message => Console.WriteLine($"[LOG] {message}"); // Takes a string, returns nothing.
log("Application started");

Predicate<int> isEven = n => n % 2 == 0;             // One parameter, returns bool.
List<int> numbers = new() { 1, 2, 3, 4, 5, 6 };
List<int> evens = numbers.FindAll(isEven);            // [2, 4, 6] — List<T>.Find/FindAll use Predicate<T>.

// LINQ methods use the equivalent Func<T, bool> shape instead of Predicate<T>:
IEnumerable<int> evensLinq = numbers.Where(n => n % 2 == 0); // Same shape as Predicate<int>, different name.

// Passing behavior as a parameter without declaring any custom delegate type:
void ProcessNumbers(List<int> nums, Func<int, bool> filter, Action<int> onEach)
{
    foreach (var n in nums)
        if (filter(n)) onEach(n);
}
ProcessNumbers(numbers, n => n > 3, n => Console.WriteLine($"Kept: {n}"));
```

`ProcessNumbers` needed two different behaviors passed in — a filter and an action to run per element — and neither required declaring a custom delegate type at all; `Func<int, bool>` and `Action<int>` already describe exactly the shapes needed, which is why these three generic delegate types cover the vast majority of everyday delegate use in modern C#.
