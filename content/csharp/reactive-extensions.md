---
title: What is reactive programming with Rx.NET, and when would you use it instead of async streams?
level: senior
summary: Rx treats events as sequences that you can filter, combine and group by time. Use it when events are pushed to you and time matters. If you simply read items at your own pace, IAsyncEnumerable is easier.
tags: [rx, reactive, iobservable, functional]
related: [csharp/async-streams, design-patterns/observer-pattern, angular/choose-rxjs-operator, oop/oop-vs-functional-programming]
---

If you know RxJS from Angular, you already know the idea. The names change: `map` is `Select`, `switchMap` is `Select` plus `Switch`, and `debounceTime` is `Throttle`.

| | `IEnumerable<T>` | `IAsyncEnumerable<T>` | `IObservable<T>` |
| --- | --- | --- | --- |
| Who sets the pace | The consumer | The consumer | **The producer** |
| Waits without blocking | No | Yes | Yes |
| Operators for time | No | Few | Many |

`IObservable<T>` and `IObserver<T>` are part of .NET. The operators come from the `System.Reactive` package.

**Cold or hot:** a cold sequence starts again for each subscriber, like an HTTP call. A hot one exists with or without subscribers, like the price of a share, and whoever arrives late misses what came before.

## Example

```csharp
// Alert when a sensor averages more than 80 degrees over 10 seconds
using var subscription = readings
    .GroupBy(r => r.SensorId)
    .SelectMany(sensor => sensor
        .Buffer(TimeSpan.FromSeconds(10))
        .Where(window => window.Count > 0)
        .Select(window => (sensor.Key, Average: window.Average(r => r.Celsius))))
    .Where(x => x.Average > 80)
    .Subscribe(
        x => logger.LogWarning("Sensor {Id}: {Average}", x.Key, x.Average),
        error => logger.LogError(error, "The sequence ended"));
```

## Likely follow-up

**What happens if the subscriber is slower than the producer?** Rx has no automatic backpressure. You decide what to lose or group, with `Sample`, `Throttle` or `Buffer`. If you cannot lose anything, use a bounded `Channel` or a broker.

**Can you pass an `async` lambda to `Subscribe`?** It compiles, but it is `async void`. Put the asynchronous work inside the sequence, with `SelectMany` or `Concat`.

**How do you test code that depends on time?** With `TestScheduler`, which advances a virtual clock without real waiting.

## Official documentation

- [Rx.NET repository and documentation](https://github.com/dotnet/reactive)
- [Introduction to Rx.NET (free book)](https://introtorx.com/)
- [Observer design pattern, and when to consider alternatives](https://learn.microsoft.com/dotnet/standard/events/observer-design-pattern)
