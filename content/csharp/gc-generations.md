---
title: How does the garbage collector use generations, and why does it matter for your code?
level: mid
summary: Most objects die young, so the GC checks new objects often and old ones rarely. Code is cheap when its objects die in generation 0 and expensive when they survive just long enough to reach generation 2.
tags: [memory, garbage-collector, performance]
related: [csharp/find-a-memory-leak, csharp/value-types-vs-reference-types]
---

New objects start in generation 0. The ones that survive a collection move to generation 1 and then to generation 2. A generation 2 collection examines the whole managed heap, so it costs the most.

Objects of 85,000 bytes or more go to the **large object heap**, which is collected only with generation 2 and is not compacted by default. Allocating large buffers per request therefore causes full collections and can fragment memory.

What this means in practice:

- Short-lived allocations are cheap, but not free. Millions per second still cause frequent collections.
- The worst pattern is medium-lived objects, such as a cache whose entries expire after a few minutes. They reach generation 2 and then die there.
- Reuse large buffers instead of allocating them again.

## Example

```csharp
byte[] buffer = ArrayPool<byte>.Shared.Rent(128 * 1024);
try
{
    int read = await stream.ReadAsync(buffer, cancellationToken);
    Process(buffer.AsSpan(0, read)); // Rent may return a larger array than requested
}
finally
{
    ArrayPool<byte>.Shared.Return(buffer);
}
```

## Likely follow-up

**Would you call `GC.Collect()`?** Almost never in a service. It forces a full collection and promotes objects that were about to die. The GC already adapts to the allocation pattern of the app.

**What is server GC?** A mode with several heaps and GC threads that favours throughput over memory use. Since .NET 9 it adapts the number of heaps to the size of the application by default.
