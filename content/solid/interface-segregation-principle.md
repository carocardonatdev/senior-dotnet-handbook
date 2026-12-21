---
title: What is the Interface Segregation Principle (ISP)?
level: junior
summary: No client should be forced to depend on methods it doesn't use — prefer several small, focused interfaces over one large general-purpose one.
tags: [solid, isp]
related: [solid/fat-interface, solid/single-responsibility-principle]
---

The Interface Segregation Principle states that **no client should be forced to depend on methods it doesn’t use**. Instead of one large, general-purpose interface covering everything a type might ever need, prefer several small, focused interfaces that clients implement or consume only the pieces relevant to them.

The problem it targets: when an interface bundles unrelated capabilities, every implementer must provide (or stub out) methods it has no real use for, and every consumer becomes coupled to methods it never calls — so a change to an unrelated method can still force a recompile or a review of code that logically has nothing to do with it.

## Where and how is this used in practice?

```csharp
// Violates ISP: a read-only report generator is forced to implement Save/Delete too.
public interface IDataStore
{
    void Save(Document doc);
    Document Load(int id);
    void Delete(int id);
}

public class ReadOnlyReportSource : IDataStore
{
    public Document Load(int id) => /* fetch */ new Document();
    public void Save(Document doc) => throw new NotSupportedException();
    public void Delete(int id) => throw new NotSupportedException();
}

// Follows ISP: split into focused interfaces; implement only what applies.
public interface IDocumentReader { Document Load(int id); }
public interface IDocumentWriter { void Save(Document doc); void Delete(int id); }

public class ReadOnlyReportSource : IDocumentReader
{
    public Document Load(int id) => /* fetch */ new Document();
}
```

`ReadOnlyReportSource` no longer has to throw `NotSupportedException` from methods it can’t meaningfully support — it simply doesn’t implement `IDocumentWriter`. Callers that only read documents depend on `IDocumentReader` alone, so a change to how deletion works never touches their code path.
