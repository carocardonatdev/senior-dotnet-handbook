---
title: When should a class implement IDisposable, and when IAsyncDisposable?
level: mid
summary: Implement IDisposable when the class owns something that must be released, such as a connection or a timer. Add IAsyncDisposable when releasing it involves I/O, like flushing a stream or rolling back a transaction.
tags: [idisposable, memory, resources]
related: [csharp/find-a-memory-leak, csharp/try-catch-finally]
---

The GC frees memory, but it does not know when to close a connection or a file. `Dispose` releases them at a predictable moment instead of at some later collection.

The key word is **owns**. A class disposes what it creates. Something received through the constructor normally belongs to whoever created it, which is usually the dependency injection container.

Most classes need only a simple `Dispose` that calls `Dispose` on their fields. A finalizer is needed only if the class holds an unmanaged resource directly, and even then a `SafeHandle` is the better option.

## Example

```csharp
public sealed class CsvExport(string path) : IAsyncDisposable
{
    private readonly StreamWriter _writer = new(path);

    public Task WriteRowAsync(string row) => _writer.WriteLineAsync(row);

    // Disposing flushes the buffer, so it should not block a thread
    public ValueTask DisposeAsync() => _writer.DisposeAsync();
}

await using var export = new CsvExport("orders.csv");
await export.WriteRowAsync("id;total");
```

## Likely follow-up

**What happens if you resolve a disposable transient service from the root container?** The container keeps a reference so that it can dispose it, and the root lives until the app shuts down. Every instance accumulates, which is a memory leak. Resolve it from a scope.
