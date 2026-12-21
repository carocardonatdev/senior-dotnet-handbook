---
title: What problems can async void cause?
level: junior
summary: An async void method's exceptions can't be caught by the caller's try/catch — they escape directly to the SynchronizationContext (often crashing the process); it can't be awaited, so the caller has no way to know when it finishes; and it can't be composed with WhenAll/WhenAny.
tags: [csharp, async-await, best-practices]
related: [csharp/when-async-void-is-acceptable, csharp/task-vs-thread]
---

An `async void` method looks similar to `async Task`, but behaves very differently in ways that cause real problems:

- **Exceptions can’t be caught by the caller.** An `async Task` method’s exceptions are captured on the returned `Task` and rethrown when it’s `await`ed — a caller’s `try/catch` around the `await` catches them normally. An `async void` method has no `Task` to carry the exception on — it’s thrown directly onto whatever `SynchronizationContext` was active when the method was invoked, which for most application types **crashes the process**, completely bypassing any `try/catch` the caller wrote around the call.
- **The caller can’t know when it finishes.** There’s no `Task` to `await`, so calling code has no reliable way to wait for an `async void` method to complete before proceeding — it effectively fires and forgets, whether that was intended or not.
- **It can’t be composed.** `Task.WhenAll`/`Task.WhenAny` and other `Task`-based composition tools need an actual `Task` to work with — an `async void` method can’t participate in any of them.
- **It’s hard to unit test**, for the same reason it’s hard to await — a test has no reliable signal for when the operation under test has actually finished.

## Where and how is this used in practice?

```csharp
async void RiskyOperationAsync() // async void — the trap.
{
    await Task.Delay(100);
    throw new InvalidOperationException("This crashes the app, uncatchable by the caller!");
}

try
{
    RiskyOperationAsync(); // Looks like this SHOULD be caught below...
}
catch (Exception ex)
{
    Console.WriteLine("This catch block will NEVER run for the exception above.");
}
// The exception surfaces asynchronously, on the SynchronizationContext, later — often crashing the app.

// The fix — async Task instead, exception IS catchable normally.
async Task SafeOperationAsync()
{
    await Task.Delay(100);
    throw new InvalidOperationException("This one CAN be caught properly.");
}

try
{
    await SafeOperationAsync(); // Awaited — the Task carries the exception correctly.
}
catch (Exception ex)
{
    Console.WriteLine($"Caught: {ex.Message}"); // This DOES run.
}
```

The `try/catch` around `RiskyOperationAsync()` silently does nothing useful — the exception, once thrown asynchronously inside the method, has no `Task` to travel back on, so it escapes the `try/catch` entirely and surfaces elsewhere, often as an unhandled, process-crashing exception — exactly why `async Task` (even for a method that returns nothing meaningful, aside from the special case below) is almost always the correct choice over `async void`.
