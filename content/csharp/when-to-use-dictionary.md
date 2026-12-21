---
title: When would you use Dictionary<TKey,TValue>?
level: junior
summary: Reach for Dictionary<TKey,TValue> whenever lookup by a key is the dominant access pattern — it gives average O(1) lookup, insertion, and removal by key via hashing, versus O(n) scanning a List for a matching element.
tags: [csharp, collections, dictionary]
related: [csharp/dictionary-vs-hashset]
---

`Dictionary<TKey, TValue>` stores key-value pairs and uses **hashing** internally (computing a hash of the key to jump nearly directly to the right storage bucket) to provide **average O(1)** time complexity for looking up, inserting, or removing an entry **by key** — dramatically faster than scanning a `List<T>` for a matching element, which is O(n) since it has to check elements one by one.

Reach for `Dictionary<TKey,TValue>` specifically when:

- **Lookup by a unique identifier is the dominant operation** — “find the customer with this ID,” “find the price for this SKU” — rather than “process every element in order.”
- **You need to associate two pieces of data** — a key and a value — rather than store a flat collection of single values (for which `List<T>`/`HashSet<T>` fit better).
- **Keys are unique** — a `Dictionary` enforces one value per key; inserting a duplicate key throws (`Add`) or silently overwrites (`[]` indexer/`TryAdd`), depending on the method used.

It’s the wrong tool when order matters (a plain `Dictionary`’s enumeration order isn’t guaranteed to be insertion order, though in practice it often is for small dictionaries — this shouldn’t be relied on) or when you don’t actually need key-based lookup at all, in which case the extra hashing overhead and memory cost buys nothing over a simpler `List<T>`.

## Where and how is this used in practice?

```csharp
// O(n) — scans every element looking for a match.
List<Product> products = GetAllProducts();
Product? found = products.FirstOrDefault(p => p.Sku == "SKU-123"); // Checks every item, worst case.

// O(1) average — direct hash-based lookup, no scanning.
Dictionary<string, Product> productsBySku = products.ToDictionary(p => p.Sku);
Product? found2 = productsBySku.TryGetValue("SKU-123", out var product) ? product : null;

// Building and using a dictionary directly:
var inventory = new Dictionary<string, int>();
inventory["SKU-123"] = 50;              // Add or overwrite.
inventory.TryAdd("SKU-124", 20);        // Add only if the key doesn't already exist.
if (inventory.TryGetValue("SKU-123", out int quantity))
    Console.WriteLine(quantity); // 50 — no exception risk, unlike inventory["missing-key"].
```

For a product catalog looked up thousands of times by SKU, the difference between `Dictionary`’s O(1) average lookup and a `List`’s O(n) scan is the difference between a lookup that stays fast regardless of catalog size and one that gets linearly slower as the catalog grows — which is exactly the scenario `Dictionary<TKey,TValue>` exists to solve.
