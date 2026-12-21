---
title: Implement a cache with a maximum size that removes the least recently used item.
level: senior
summary: Combine a dictionary for finding items and a linked list for their order of use. Both operations are O(1).
tags: [data-structures, linked-list, cache]
related: [aspnet-core/caching-strategy, csharp/getoradd-race]
---

**Ask first:** Will several threads use it? Does reading count as using? What should a missing key return?

Each structure covers what the other cannot do. The dictionary finds quickly but does not know the order. The linked list moves a node to the front in O(1), but only if you already have the node. So the dictionary stores the **node**.

## Example

```csharp
public sealed class LruCache<TKey, TValue>(int capacity) where TKey : notnull
{
    private readonly Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _nodes = new();
    private readonly LinkedList<(TKey Key, TValue Value)> _byUse = new();

    public bool TryGet(TKey key, out TValue? value)
    {
        if (!_nodes.TryGetValue(key, out var node))
        {
            value = default;
            return false;
        }

        _byUse.Remove(node);
        _byUse.AddFirst(node);
        value = node.Value.Value;
        return true;
    }

    public void Set(TKey key, TValue value)
    {
        if (_nodes.Remove(key, out var existing))
        {
            _byUse.Remove(existing);
        }
        else if (_nodes.Count >= capacity)
        {
            _nodes.Remove(_byUse.Last!.Value.Key);
            _byUse.RemoveLast();
        }

        _nodes[key] = _byUse.AddFirst((key, value));
    }
}
```

The key is stored in the node too. Without it, you could not remove the oldest item from the dictionary.

## Likely follow-up

**Make it thread-safe.** Even reading changes the list, so a lock for readers and writers does not help. Use a simple `lock` around both methods. `ConcurrentDictionary` alone is not enough, because the two structures must change together.

**What would you use in a real project?** `MemoryCache` with `SizeLimit`, which also has expiry. This exercise checks that you can combine structures.

**What is missing for production?** Validating that the capacity is positive, tests and metrics for hits and misses.
