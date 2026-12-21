---
title: How do try, catch, and finally work?
level: junior
summary: try wraps code that might throw; catch intercepts a thrown exception (optionally filtered by type) and handles it, preventing it from propagating further; finally runs unconditionally afterward — whether an exception was thrown, caught, or not — typically for cleanup.
tags: [csharp, exceptions]
related: [csharp/when-to-use-throw, csharp/exception-propagation]
---

- **`try`** — a block wrapping code that might throw an exception. It doesn’t do anything by itself; it just marks the region the following `catch`/`finally` blocks apply to.
- **`catch`** — runs if an exception is thrown inside the `try` block **and** matches the `catch`’s exception type (or one of its base types). Once a matching `catch` handles the exception, execution continues after the whole `try/catch/finally` block — the exception stops propagating (unless the `catch` itself rethrows it). Multiple `catch` blocks can be stacked, each testing a different, more-specific-to-less-specific exception type, and the first matching one runs.
- **`finally`** — runs **unconditionally** after the `try` (and any matching `catch`) completes, whether an exception was thrown or not, whether it was caught or not, and even if the `try` block returned early. It’s used for cleanup that must happen no matter what — releasing a resource, closing a connection — since it’s the one place guaranteed to run regardless of how the `try` block exits.

## Where and how is this used in practice?

```csharp
try
{
    Console.WriteLine("Attempting operation...");
    int result = 10 / int.Parse("0"); // Throws DivideByZeroException at runtime.
    Console.WriteLine("This line never runs.");
}
catch (FormatException ex) // Tested FIRST — doesn't match (Parse succeeded), skipped.
{
    Console.WriteLine($"Invalid number format: {ex.Message}");
}
catch (DivideByZeroException ex) // Tested SECOND — matches.
{
    Console.WriteLine($"Cannot divide by zero: {ex.Message}");
}
finally
{
    Console.WriteLine("This always runs — cleanup, regardless of what happened above.");
}
Console.WriteLine("Execution continues here — the exception was fully handled.");

// A realistic finally use case: guaranteed resource cleanup.
FileStream? file = null;
try
{
    file = File.OpenRead("data.txt");
    // ... read from file, might throw ...
}
finally
{
    file?.Dispose(); // Runs whether reading succeeded, failed, or threw — resource always released.
}
```

The `FileStream` example shows `finally`’s defining purpose: whether the read inside `try` succeeds, throws a handled exception, or throws an exception nobody catches at this level, the `file?.Dispose()` line still runs before control leaves this method — which is exactly why `finally` (or the equivalent `using` statement, which wraps this same pattern automatically) is the standard way to guarantee cleanup in C#.
