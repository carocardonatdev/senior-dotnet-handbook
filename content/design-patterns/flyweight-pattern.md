---
title: What is the Flyweight pattern?
level: mid
summary: Flyweight minimizes memory use by sharing immutable, common state across many objects instead of storing it redundantly in each one — each object holds only the state that's unique to it.
tags: [design-patterns, structural, flyweight]
related: [design-patterns/composite-pattern, design-patterns/singleton-pattern]
---

Flyweight is a **structural pattern** for supporting a very large number of fine-grained objects efficiently, by splitting each object’s state into two parts:

- **Intrinsic state** — data shared and identical across many instances (a character glyph’s shape, a tree species’ texture and mesh). This is stored **once**, in a shared “flyweight” object, and reused by reference.
- **Extrinsic state** — data unique to each individual usage (a character’s position on a page, a tree’s x/y coordinates in a forest). This stays with the *caller*, passed into the flyweight’s methods rather than stored on the flyweight itself.

A **flyweight factory** typically manages the pool of shared flyweight instances, returning an existing one for state that’s already been created instead of allocating a new one.

The pattern earns its complexity specifically when object count is very large and instances share significant state — a text editor with millions of character objects, a game world with millions of tree/particle instances. For smaller object counts, the extra indirection isn’t worth it.

## Where and how is this used in practice?

```csharp
// Intrinsic state: shared, identical for every tree of the same species — created ONCE.
public class TreeType
{
    public string Species { get; }
    public string Texture { get; }
    public TreeType(string species, string texture) { Species = species; Texture = texture; }
    public void Render(int x, int y) => Console.WriteLine($"{Species} at ({x},{y})"); // extrinsic
}

// Flyweight factory: reuses an existing TreeType instead of allocating a new one per tree.
public class TreeTypeFactory
{
    private readonly Dictionary<string, TreeType> _cache = new();
    public TreeType GetTreeType(string species, string texture)
    {
        var key = species + texture;
        if (!_cache.TryGetValue(key, out var type))
        {
            type = new TreeType(species, texture);
            _cache[key] = type;
        }
        return type;
    }
}

// A million Tree objects share a handful of TreeType instances instead of duplicating them.
public class Tree
{
    private readonly int _x, _y;              // Extrinsic — unique per tree.
    private readonly TreeType _type;           // Intrinsic — shared reference.
    public Tree(int x, int y, TreeType type) { _x = x; _y = y; _type = type; }
    public void Render() => _type.Render(_x, _y);
}
```

Instead of a million `Tree` objects each duplicating a species name and a texture byte array, a million `Tree`s share a reference to one of a handful of `TreeType` instances — a memory reduction from O(millions × textureSize) to O(handful × textureSize). String interning in .NET (`string.Intern`) applies the exact same idea to string literals.
