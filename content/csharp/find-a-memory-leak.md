---
title: How can a .NET application leak memory, and how do you find the cause in production?
level: senior
summary: The GC only frees what nothing references, so a leak is usually a reference someone forgot. Compare two memory dumps taken some time apart, find the type that grows and follow what is keeping it alive.
tags: [memory, diagnostics, production]
related: [csharp/gc-generations, csharp/disposable-pattern]
---

Typical causes:

- A static collection or cache without a size limit.
- An event subscription on a long-lived object. The publisher keeps every subscriber alive.
- Timers and `CancellationToken` registrations that are never disposed.
- Unmanaged memory held by objects that are not disposed. In that case the process grows while the managed heap stays flat.

An investigation in order:

1. **Confirm it is a leak.** Memory that rises and settles is normal. Look at the size of generation 2 after full collections. If it keeps climbing under steady traffic, something is being retained.
2. **Take two dumps** with `dotnet-gcdump`, separated by enough traffic.
3. **Compare them** and find the types whose count grows.
4. **Follow the path to the root** to see which object holds the reference.

## Example

```csharp
// Leaks: the singleton publisher holds every handler, and each handler holds its view
public OrderView(OrderHub hub) => hub.OrderPlaced += OnOrderPlaced;

// Fixed: the subscription ends with the view
public void Dispose() => _hub.OrderPlaced -= OnOrderPlaced;
```

## Likely follow-up

**The container is killed for memory, but the managed heap is small. Where do you look?** At native memory: undisposed streams, image or compression libraries, and too many threads, since each one has its own stack. Also check that the container limit is realistic for the workload.
