---
title: What performance trade-offs can the abstractions required by DIP/OCP introduce?
level: senior
summary: Virtual dispatch overhead, lost inlining/JIT optimizations, extra allocations from wrapper objects, and cache-unfriendly indirection — usually negligible, but worth knowing where they matter.
tags: [solid, dip, ocp, performance]
related: [solid/dependency-inversion-principle, solid/open-closed-principle]
---

The abstractions DIP and OCP rely on — interfaces, virtual methods, indirection through dependency-injected collaborators — aren’t free. In most business applications the cost is negligible relative to I/O (database calls, network requests), but it’s worth understanding where it’s real:

- **Virtual dispatch overhead** — calling a method through an interface reference requires a vtable lookup rather than a direct call, which also blocks certain compiler optimizations (inlining in particular) that are available for `sealed` classes or direct calls. In tight, CPU-bound loops (game engines, numerical code, hot paths processed millions of times per second) this can be measurable.
- **Lost devirtualization opportunities** — the JIT can sometimes devirtualize a call when it can prove the concrete type at compile time (e.g. a `sealed` class), but polymorphism through DI — where the concrete type is only known at runtime — defeats that optimization.
- **Extra allocations** — wrapper/adapter objects introduced purely to satisfy an interface (especially in hot paths, or per-request in high-throughput services) add garbage collection pressure that a direct call wouldn’t.
- **Indirection hurting cache locality** — chains of interface calls jumping between objects scattered across the heap are less cache-friendly than tightly-packed data processed sequentially, which matters in performance-critical data processing (this is part of why data-oriented/ECS designs in game engines often deliberately avoid heavy OOP abstraction).

## Where and how is this used in practice?

```csharp
// General business logic: the DIP overhead here is irrelevant next to the
// database round-trip this method performs — abstract freely.
public interface IOrderRepository { Order? FindById(int id); }
public class OrderService
{
    private readonly IOrderRepository _repository;
    public OrderService(IOrderRepository repository) => _repository = repository;
    public Order? GetOrder(int id) => _repository.FindById(id); // I/O dominates any vtable cost
}

// A tight, hot numerical loop: here, virtual dispatch per-iteration can matter —
// a concrete, sealed type (or a struct) avoids it where profiling shows it's worth it.
public sealed class VectorMath
{
    public static double DotProduct(ReadOnlySpan<double> a, ReadOnlySpan<double> b)
    {
        double sum = 0;
        for (int i = 0; i < a.Length; i++) sum += a[i] * b[i]; // no interface indirection
        return sum;
    }
}
```

The senior judgment call is applying DIP/OCP by default in ordinary business logic (where I/O and readability dominate), and reserving direct, concrete, non-abstracted code for **profiled hot paths** where the overhead has been measured to actually matter — never removing abstraction preemptively based on a theoretical concern alone.
