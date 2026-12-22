---
title: What is Rx.NET, explained to someone who has used RxJS in Angular?
level: junior
summary: It is the same idea in C#. An IObservable<T> sends you values over time, you transform them with operators and you react when you subscribe. Rx began in .NET, and RxJS is its version for JavaScript.
tags: [rx, reactive, iobservable, observer]
related: [csharp/reactive-extensions, csharp/rx-operators-from-rxjs, design-patterns/observer-pattern, csharp/delegate-vs-event]
---

With a `List<T>`, you ask for each item. With an `IObservable<T>`, the items come to you when they happen: a click, a reading from a sensor, a message.

A subscriber can receive three things:

| Method | Meaning | How many times |
| --- | --- | --- |
| `OnNext(value)` | A new value | Zero or more |
| `OnError(exception)` | It failed, and has ended | At most one |
| `OnCompleted()` | It ended normally | At most one |

After an error or the end, no more values arrive.

**Compared with an `event` in C#:** an event only notifies. An observable can be stored in a variable, passed to a method, filtered, combined with another and cancelled.

The subscription returns an `IDisposable`. Calling `Dispose` is the equivalent of `unsubscribe()`, and forgetting it causes the same memory leaks as in Angular.

## Example

```csharp
// dotnet add package System.Reactive
using System.Reactive.Linq;

IObservable<long> ticks = Observable.Interval(TimeSpan.FromSeconds(1));

IDisposable subscription = ticks
    .Where(n => n % 2 == 0)
    .Select(n => $"Even second: {n}")
    .Subscribe(
        text => Console.WriteLine(text),
        error => Console.WriteLine($"Failed: {error.Message}"),
        () => Console.WriteLine("Finished"));

Console.ReadLine();
subscription.Dispose(); // stops receiving
```

Nothing happens until `Subscribe`, just as in RxJS.

## Likely follow-up

**Where is it used in .NET?** Mostly in desktop applications, in systems with sensors or market prices, and in libraries. In a normal web API you will rarely see it, because `async`/`await` is enough. It is better to say so than to force an example.

**What is a `Subject`?** An object that is an observable and an observer at once: you push values into it, and it passes them on. It is useful as a bridge from code that is not reactive.

## Official documentation

- [Rx.NET on GitHub](https://github.com/dotnet/reactive)
- [Introduction to Rx.NET (free book)](https://introtorx.com/)
- [Observer design pattern in .NET](https://learn.microsoft.com/dotnet/standard/events/observer-design-pattern)
