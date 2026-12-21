---
title: What is the difference between throw; and throw ex;?
level: junior
summary: throw; (no operand) rethrows the CURRENT exception and preserves its original stack trace; throw ex; rethrows the SAME exception object but resets the stack trace to this line, destroying the information about where it actually originated.
tags: [csharp, exceptions]
related: [csharp/exception-propagation]
---

Both re-throw an exception from inside a `catch` block, but they differ in what happens to the exception’s **stack trace** — the record of exactly where the exception originated and what call chain led there, which is often the most useful piece of information for debugging.

- **`throw;`** (bare, no operand) — rethrows the **exact same exception object**, and the runtime **preserves its original stack trace**, appending to it rather than replacing it. Anyone examining the exception later still sees exactly where it was first thrown.
- **`throw ex;`** — rethrows the same exception object by explicitly naming the caught variable, but this **resets the stack trace** to start from this `throw ex;` line — the information about where the exception actually originated (deep inside whatever method first threw it) is lost, replaced with “it was thrown here, in this catch block.”

For rethrowing an exception unmodified, `throw;` is almost always what you actually want — it preserves the diagnostic information that makes tracking down the real cause possible. `throw ex;` is rarely intentional; it’s a common, easy-to-make mistake that quietly destroys debugging information.

## Where and how is this used in practice?

```csharp
void MethodA() => MethodB();
void MethodB() => throw new InvalidOperationException("Something went wrong in MethodB.");

void CallerUsingThrow()
{
    try { MethodA(); }
    catch (Exception ex)
    {
        Console.WriteLine("Logging, then rethrowing...");
        throw; // Stack trace still shows MethodB -> MethodA -> here.
    }
}

void CallerUsingThrowEx()
{
    try { MethodA(); }
    catch (Exception ex)
    {
        Console.WriteLine("Logging, then rethrowing...");
        throw ex; // Stack trace now starts HERE — MethodB and MethodA are gone from the trace!
    }
}
```

If `CallerUsingThrowEx`’s exception eventually reaches a top-level error log, that log will show the exception as having originated inside `CallerUsingThrowEx` itself — with no indication it actually started three calls deeper, inside `MethodB` — which is exactly the debugging information `throw;` would have preserved. This is why most style guides and static analyzers explicitly flag `throw ex;` and recommend `throw;` for any unmodified rethrow.
