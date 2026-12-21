---
title: When is it acceptable to use async void?
level: junior
summary: Essentially only for top-level UI event handlers (button clicks, etc.), because their delegate signature is fixed by the framework and can't return a Task — everywhere else, async Task (or async Task<T>) is the correct choice.
tags: [csharp, async-await, best-practices]
related: [csharp/problems-with-async-void]
---

There’s essentially **one legitimate use case**: **top-level UI event handlers** (a button’s `Click` handler in WPF/WinForms, a similar event handler in other UI frameworks). These have a signature fixed by the framework’s delegate type (typically `void Handler(object sender, EventArgs e)`) — you can’t change it to return a `Task`, because the framework’s event-invocation code doesn’t know how to `await` a return value from an event handler it raises. `async void` is the only way to write an `async` method that fits that specific, framework-imposed signature.

Even here, the risk described in the problems with async void question doesn’t disappear — an exception thrown inside an `async void` event handler still can’t be caught by an ordinary `try/catch` around wherever the event gets raised. Event handlers commonly mitigate this by wrapping their own body in an internal `try/catch` that handles or logs failures itself, since nothing external can catch on their behalf.

**Everywhere else** — regular methods, anything you call directly, library code — `async Task` (or `async Task<TResult>` when a value is returned) is the correct choice, even when the method conceptually “returns nothing,” because it’s the `Task` itself that gives callers the ability to `await` it, catch its exceptions normally, and compose it with `Task.WhenAll`/`WhenAny`.

## Where and how is this used in practice?

```csharp
// Acceptable — a WPF button Click handler; the framework's delegate signature requires void.
private async void OnSaveButtonClick(object sender, RoutedEventArgs e)
{
    try
    {
        await SaveDataAsync(); // Regular async Task method, properly awaitable and catchable internally.
    }
    catch (Exception ex) // MUST be handled HERE — nothing external can catch it for this method.
    {
        MessageBox.Show($"Save failed: {ex.Message}");
    }
}

// The actual work is a normal async Task method — awaitable, testable, composable.
private async Task SaveDataAsync()
{
    await Task.Delay(500); // Simulated I/O.
    // ... actual save logic, might throw ...
}

// Everywhere else — always async Task, never async void, even for "fire and forget"-feeling code.
public async Task ProcessQueueAsync() // NOT async void — callers can await and catch normally.
{
    await Task.Delay(100);
}
```

`OnSaveButtonClick` is `async void` only because the UI framework’s `Click` event forces that signature — but it immediately delegates the real work to `SaveDataAsync`, an ordinary `async Task` method, and wraps the one unavoidable `async void` call in its own internal `try/catch` — containing the risk to exactly the one place it can’t be avoided, rather than letting it spread.
