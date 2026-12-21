---
title: Does ConcurrentDictionary.GetOrAdd run its factory only once per key?
level: senior
summary: No. Several threads can run the factory at the same time for the same key, and only one result is stored. If the factory is expensive or has side effects, store a Lazy<T> instead.
tags: [concurrency, collections, thread-safety]
related: [csharp/lock-or-semaphoreslim, csharp/when-to-use-dictionary]
---

`ConcurrentDictionary` protects its own structure. The factory runs outside its locks, so the dictionary guarantees one stored value, not one execution.

More generally, a thread-safe collection makes each **operation** atomic, but not a sequence of them. Calling `ContainsKey` and then adding has the same race as with an ordinary dictionary.

With `Lazy<T>`, several threads may still create a `Lazy` object, which costs almost nothing. Everyone receives the stored one, and its factory runs once.

## Example

```csharp
private readonly ConcurrentDictionary<string, Lazy<Task<Rates>>> _rates = new();

public Task<Rates> GetRatesAsync(string currency) =>
    _rates.GetOrAdd(currency, key => new Lazy<Task<Rates>>(() => LoadRatesAsync(key))).Value;
```

## Likely follow-up

**What is wrong with that code if the load fails?** The failed task stays cached, so every later call fails too. Remove the entry when the task faults, or use a cache that handles this for you, such as `HybridCache`.
