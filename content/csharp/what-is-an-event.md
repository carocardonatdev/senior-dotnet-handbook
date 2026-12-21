---
title: What is an event?
level: junior
summary: An event is a delegate-based publish/subscribe mechanism — a class exposes an event that other code can subscribe handler methods to, and the class raises it (invoking every subscribed handler) when something notable happens, without knowing who's listening.
tags: [csharp, events, delegates]
related: [csharp/what-is-a-delegate, csharp/delegate-vs-event]
---

An `event` is a language feature built on top of delegates that implements the **publish/subscribe** pattern: a class declares an event (backed by a delegate type), other code **subscribes** methods to it using `+=`, and the declaring class **raises** the event (invoking every subscribed method) whenever something relevant happens — without the declaring class needing to know anything about who’s subscribed or how many subscribers there are.

The declaring class is the only one that can **raise** the event (invoke it) — subscribers outside the class can only `+=`/`-=` to add or remove their own handler, not trigger the event themselves or clear other subscribers’ handlers. This one-directional control is exactly what distinguishes `event` from a plain public delegate field (see delegate vs. event for the specifics).

Multiple independent pieces of code can subscribe to the same event simultaneously — when it’s raised, every subscribed handler runs, in subscription order, letting many unrelated parts of a system react to the same notification without knowing about each other.

## Where and how is this used in practice?

```csharp
public class Button
{
    // The event — backed by the EventHandler delegate type (a common .NET convention).
    public event EventHandler? Clicked;

    public void SimulateClick()
    {
        Clicked?.Invoke(this, EventArgs.Empty); // Raises the event — calls every subscribed handler.
    }
}

public class Logger
{
    public void OnButtonClicked(object? sender, EventArgs e) => Console.WriteLine("Button was clicked (logged).");
}

public class Analytics
{
    public void OnButtonClicked(object? sender, EventArgs e) => Console.WriteLine("Click tracked for analytics.");
}

var button = new Button();
var logger = new Logger();
var analytics = new Analytics();

button.Clicked += logger.OnButtonClicked;      // Subscribe.
button.Clicked += analytics.OnButtonClicked;    // Subscribe — multiple independent subscribers.

button.SimulateClick(); // Both handlers run — Button has no idea Logger or Analytics even exist.
```

`Button` never references `Logger` or `Analytics` directly — it just raises `Clicked`, and whatever happens to be subscribed at that moment reacts. This is exactly the same relationship the Observer design pattern describes, expressed through C#‘s built-in `event` language feature rather than a hand-rolled `IObserver` interface and subscriber list.
