---
title: How does exception propagation work?
level: junior
summary: An unhandled exception unwinds the call stack one frame at a time, aborting each method's remaining execution, until it reaches a matching catch block somewhere in the chain — or, if none exists anywhere, terminates the program (or the thread that raised it).
tags: [csharp, exceptions]
related: [csharp/try-catch-finally, csharp/throw-vs-throw-ex]
---

When an exception is thrown and not immediately caught in the current method, the runtime **unwinds the call stack**: it abandons the rest of the current method’s execution, checks whether the *calling* method has a `try/catch` around the call that could handle this exception type, and if not, repeats the process one level further up the call chain — continuing until either:

- **A matching `catch` block is found** somewhere up the chain, at which point that `catch` block runs, and normal execution resumes from right after its enclosing `try/catch/finally`.
- **No matching `catch` exists anywhere in the chain**, in which case the exception is **unhandled** — for the main thread, this terminates the application (printing the exception and stack trace); on a background thread, it typically crashes just that thread (or the whole process, depending on the runtime/host).

Along the way, **every `finally` block** in every frame the exception passes through still runs, even though the exception itself isn’t handled there — `finally` guarantees cleanup regardless of whether the exception is ultimately caught anywhere.

## Where and how is this used in practice?

```csharp
void MethodA()
{
    try
    {
        MethodB();
    }
    catch (InvalidOperationException ex) // Catches it HERE — 2 levels up from where it was thrown.
    {
        Console.WriteLine($"Caught in MethodA: {ex.Message}");
    }
}

void MethodB()
{
    Console.WriteLine("MethodB starting...");
    MethodC(); // Propagates through here — MethodB has no try/catch of its own.
    Console.WriteLine("This line never runs — MethodC threw, and MethodB didn't catch it.");
}

void MethodC()
{
    try
    {
        throw new InvalidOperationException("Something broke in MethodC.");
    }
    finally
    {
        Console.WriteLine("MethodC's finally still runs, even though MethodC itself didn't catch it.");
    }
}

MethodA();
// Output:
// "MethodB starting..."
// "MethodC's finally still runs, even though MethodC itself didn't catch it."
// "Caught in MethodA: Something broke in MethodC."
```

Notice `MethodB`’s final `Console.WriteLine` never runs at all — the exception aborted the rest of `MethodB`’s execution the instant it propagated through, while `MethodC`’s `finally` still ran on the way up — exactly the combination of “abandon remaining code, but still run cleanup” that propagation guarantees at every frame between where an exception is thrown and where it’s finally caught.
