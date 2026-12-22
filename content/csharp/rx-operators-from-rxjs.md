---
title: What are the Rx.NET equivalents of the RxJS operators you use in Angular?
level: mid
summary: Most follow the LINQ names, so map is Select and filter is Where. Be careful with two of them. Throttle in Rx.NET is the debounceTime of RxJS, and SelectMany is mergeMap.
tags: [rx, rxjs, operators, reactive]
related: [csharp/what-is-rx-net, csharp/reactive-extensions, angular/choose-rxjs-operator]
---

| RxJS | Rx.NET | What it does |
| --- | --- | --- |
| `map` | `Select` | Transforms |
| `filter` | `Where` | Filters |
| `mergeMap` | `SelectMany` | Runs everything in parallel |
| `switchMap` | `Select(...).Switch()` | Leaves the previous one, keeps the latest |
| `concatMap` | `Select(...).Concat()` | One after another, in order |
| `debounceTime` | **`Throttle`** | Waits for a silence |
| `throttleTime` | No direct equivalent. `Sample` is close | Limits the frequency |
| `combineLatest` | `CombineLatest` | Combines the latest values |
| `tap` | `Do` | A side effect |
| `catchError` | `Catch` | Replaces an error with another sequence |
| `shareReplay(1)` | `Replay(1).RefCount()` | Shares, and remembers the last value |

**`Throttle` is the trap.** Someone coming from RxJS expects it to let the first value through and ignore the rest. In Rx.NET it does the opposite: it waits until values stop arriving, and gives you the last one.

## Example

```csharp
// Search as you type. The same as valueChanges.pipe(debounceTime, distinctUntilChanged, switchMap)
IObservable<IReadOnlyList<Product>> results = searchText
    .Throttle(TimeSpan.FromMilliseconds(300))
    .DistinctUntilChanged()
    .Select(text => Observable
        .FromAsync(token => api.SearchAsync(text, token)) // cancels the token if it is abandoned
        .Catch(Observable.Return<IReadOnlyList<Product>>([])))
    .Switch();
```

`FromAsync` connects Rx with `async`: when `Switch` leaves the previous search, its `CancellationToken` is cancelled.

## Likely follow-up

**Why is `Catch` on the inside?** For the same reason as in RxJS. An error ends the sequence it reaches. On the outside, the first failure would leave the search box without results for good.

**On which thread does your code run?** On the one that produces the value, which with `Throttle` is one from the thread pool. In a desktop application, use `ObserveOn` to return to the interface thread.

## Official documentation

- [Rx.NET on GitHub](https://github.com/dotnet/reactive)
- [Introduction to Rx.NET: time-based sequences](https://introtorx.com/)
- [RxJS operators](https://rxjs.dev/guide/operators)
