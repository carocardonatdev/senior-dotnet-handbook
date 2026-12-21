---
title: What is the difference between Dictionary and HashSet?
level: junior
summary: Both use hashing for average O(1) operations, but Dictionary<TKey,TValue> stores key-value PAIRS for lookup by key, while HashSet<T> stores unique VALUES with no associated data — its purpose is fast membership testing and deduplication.
tags: [csharp, collections, dictionary, hashset]
related: [csharp/when-to-use-dictionary]
---

`Dictionary<TKey, TValue>` and `HashSet<T>` are both built on the same hash-table mechanism internally, which is why both offer average **O(1)** performance for their core operations — but they store fundamentally different shapes of data:

- **`Dictionary<TKey, TValue>`** stores **key-value pairs**. Each unique key maps to an associated value, and the point is retrieving that value by key — “what’s the price for this SKU.”
- **`HashSet<T>`** stores just **unique values**, with no associated data attached — there’s no “value for a value.” The point is answering “is this element present?” (`Contains`) or “eliminate duplicates from this collection” — both in average O(1) time, versus a `List<T>`’s O(n) linear scan for the same check.

If you find yourself creating a `Dictionary<T, bool>` where the `bool` is always `true` and never actually inspected, that’s a strong signal you actually want a `HashSet<T>` — the value slot isn’t carrying any real information.

## Where and how is this used in practice?

```csharp
// Dictionary — needs an associated VALUE per key.
Dictionary<string, decimal> pricesBySku = new()
{
    ["SKU-1"] = 9.99m,
    ["SKU-2"] = 14.99m,
};
decimal price = pricesBySku["SKU-1"]; // Retrieves the associated VALUE.

// HashSet — only cares about PRESENCE, no associated value needed.
HashSet<string> processedOrderIds = new();
void ProcessOrder(string orderId)
{
    if (!processedOrderIds.Add(orderId)) // Add() returns false if it was already present.
    {
        Console.WriteLine("Already processed — skipping duplicate.");
        return;
    }
    // ... process the order ...
}

// Deduplication — a classic HashSet use case.
List<int> withDuplicates = new() { 1, 2, 2, 3, 3, 3 };
HashSet<int> unique = new(withDuplicates); // { 1, 2, 3 } — duplicates removed via hashing, O(n) total.
```

`processedOrderIds.Add(orderId)` doubles as both an O(1) membership check and an insertion in one call — exactly the kind of “have I seen this before” idempotency check `HashSet<T>` is optimized for, without needing to attach or care about any value beyond the key’s mere presence.
