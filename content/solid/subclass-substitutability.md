---
title: What does it mean for a subclass to be "substitutable" for its base class?
level: junior
summary: Any code written against the base type must keep behaving correctly when given a subclass instance — same preconditions, same guarantees, no surprises.
tags: [solid, lsp]
related: [solid/liskov-substitution-principle]
---

“Substitutable” means a subclass instance can be dropped in anywhere a base class instance is expected, and every piece of code that only knows about the base class keeps working exactly as it did before — same results, same exceptions (or lack of them), same side effects it can rely on.

Concretely, a substitutable subclass must not:

- **Require more** than the base class did (e.g. throwing `ArgumentException` on inputs the base class accepted fine — a strengthened precondition).
- **Promise less** than the base class did (e.g. returning `null` where the base class guaranteed a non-null result — a weakened postcondition).
- **Introduce new failure modes** the caller was never told to expect (e.g. throwing a new exception type the base class’s contract never mentioned).

## Where and how is this used in practice?

```csharp
public class FileReader
{
    // Contract: accepts any existing path, returns the file's contents.
    public virtual string Read(string path) => File.ReadAllText(path);
}

// Violates substitutability: adds a new precondition (must be .txt) the base
// class never had, so code that worked with any FileReader now breaks for this subtype.
public class TextOnlyFileReader : FileReader
{
    public override string Read(string path)
    {
        if (!path.EndsWith(".txt"))
            throw new NotSupportedException("Only .txt files are supported.");
        return base.Read(path);
    }
}
```

Any code written as `void Process(FileReader reader) => Console.WriteLine(reader.Read(somePath));` worked for every `.csv` or `.json` path with a plain `FileReader`, but throws if handed a `TextOnlyFileReader` and the same path. The subclass isn’t a true substitute — it silently narrows what callers can rely on, which is exactly what LSP is designed to catch before it ships.
