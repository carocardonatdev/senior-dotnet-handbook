---
title: What is the Iterator pattern?
level: junior
summary: Iterator provides a standard way to access the elements of a collection sequentially without exposing how that collection is stored internally, so consuming code and collection implementation can vary independently.
tags: [design-patterns, behavioral, iterator]
related: [design-patterns/template-method-pattern, design-patterns/design-pattern-categories]
---

Iterator is a **behavioral pattern** that provides a uniform way to traverse the elements of a collection one at a time, without exposing the collection’s internal structure (array, linked list, tree, database cursor) to the code doing the traversal. The consuming code only depends on a small “give me the next element” interface — it has no idea whether that’s backed by a contiguous array, a hash map’s buckets, or rows streamed from a database.

This decoupling matters for two reasons: the collection’s internal representation can change without breaking every piece of code that iterates over it, and multiple independent iterations over the same collection can happen concurrently, each tracking its own position.

## Where and how is this used in practice?

```csharp
public class OrderCollection : IEnumerable<Order>
{
    private readonly List<Order> _orders = new(); // Internal storage — could change later.

    public void Add(Order order) => _orders.Add(order);

    // IEnumerable<T> IS the Iterator pattern: GetEnumerator returns an object that
    // exposes MoveNext()/Current without revealing the List<Order> underneath.
    public IEnumerator<Order> GetEnumerator() => _orders.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

// Consuming code only ever uses the iteration contract — it never sees List<Order>.
var orders = new OrderCollection();
foreach (var order in orders)
{
    Console.WriteLine(order);
}
```

C#‘s `foreach` loop is syntactic sugar over exactly this pattern — any type implementing `IEnumerable<T>` (backed by an array, a `Dictionary`, a lazily-computed `yield return` sequence, or rows from a database reader) can be iterated with identical calling code. This is what lets `OrderCollection` switch its internal storage from a `List<Order>` to something else entirely later without breaking a single `foreach` loop anywhere that consumes it.
