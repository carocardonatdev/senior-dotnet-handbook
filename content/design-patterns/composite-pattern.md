---
title: What is the Composite pattern?
level: mid
summary: Composite lets you treat individual objects and groups of objects (built from those same objects) through one uniform interface, so client code can work with a single leaf or an entire tree without special-casing either.
tags: [design-patterns, structural, composite]
related: [design-patterns/decorator-pattern, design-patterns/visitor-pattern-revisited]
---

Composite is a **structural pattern** for representing part-whole hierarchies — trees — where individual objects (“leaves”) and groups of objects (“composites,” which themselves contain leaves or other composites) share a **common interface**. Client code calls the same method on a single leaf or on an entire subtree, without needing to know or check which one it’s holding.

The key mechanism: the composite implements the same interface as the leaf, and its implementation of each operation simply **delegates to every child** and combines the results (or just forwards the call to each child in turn). This makes recursion implicit — calling an operation on the root of a tree automatically cascades through every node, without the client writing any traversal logic itself.

It’s the right fit whenever a domain is naturally hierarchical (file systems, UI component trees, organizational structures, nested menus) and code needs to treat “one thing” and “a group of things” identically.

## Where and how is this used in practice?

```csharp
public interface IFileSystemItem
{
    long GetSize();
}

// Leaf: a single file.
public class File : IFileSystemItem
{
    private readonly long _size;
    public File(long size) => _size = size;
    public long GetSize() => _size;
}

// Composite: a folder — implements the SAME interface, delegates to its children.
public class Folder : IFileSystemItem
{
    private readonly List<IFileSystemItem> _children = new();
    public void Add(IFileSystemItem item) => _children.Add(item);
    public long GetSize() => _children.Sum(child => child.GetSize()); // Recurses implicitly.
}

var root = new Folder();
root.Add(new File(100));
var subfolder = new Folder();
subfolder.Add(new File(50));
subfolder.Add(new File(25));
root.Add(subfolder);

long totalSize = root.GetSize(); // 175 — client never wrote any tree-walking code.
```

Calling `root.GetSize()` doesn’t need to know how deep the tree is or how many files versus folders it contains — every `Folder` in the tree forwards the call downward automatically. This is exactly the shape used by UI frameworks’ visual trees (a `Panel` containing other `Panel`s and individual controls, all implementing the same base `Control` type) and by `System.IO`’s own directory-traversal APIs conceptually mirroring this structure.
