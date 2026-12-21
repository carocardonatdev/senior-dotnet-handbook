---
title: When would you return ValueTask instead of Task?
level: senior
summary: When a method usually completes synchronously and is called so often that allocating a Task each time shows up in measurements. In every other case Task is simpler and safer.
tags: [async, performance, valuetask]
related: [csharp/what-await-does, csharp/what-is-a-task]
---

`Task<T>` is a class, so a method that already has its result still has to allocate one, apart from a few cached values. `ValueTask<T>` is a struct that can hold the result directly.

That saving comes with rules. A `ValueTask` may be backed by a pooled object that is reused, so you must not:

- await it more than once
- await it from several places at the same time
- block on it with `.Result` before it completes

If you need any of these, call `.AsTask()` once and use that task.

## Example

```csharp
public ValueTask<Product?> GetAsync(int id, CancellationToken cancellationToken)
{
    // Cache hit: no Task is allocated
    if (_cache.TryGetValue(id, out Product? product))
    {
        return ValueTask.FromResult(product);
    }

    return new ValueTask<Product?>(LoadAsync(id, cancellationToken));
}
```

## Likely follow-up

**Why not use it everywhere?** The struct is larger to copy, and misuse causes bugs that are hard to reproduce. If the method normally waits for I/O, there is no gain at all, because the asynchronous path allocates anyway.
