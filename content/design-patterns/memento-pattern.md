---
title: What is the Memento pattern?
level: mid
summary: Memento captures and externalizes an object's internal state so it can be restored later, without violating encapsulation — the object that took the snapshot doesn't get to see or manipulate the memento's contents.
tags: [design-patterns, behavioral, memento]
related: [design-patterns/command-pattern, design-patterns/prototype-pattern]
---

Memento is a **behavioral pattern** for capturing an object’s internal state at a point in time — a snapshot — so it can be restored to that state later, most commonly to implement undo. Three roles cooperate:

- The **originator** — the object whose state is being saved (e.g. a text document). It knows how to create a memento of itself and how to restore itself from one.
- The **memento** — an immutable snapshot object holding the originator’s state. Crucially, it exposes that state only to the originator (often via a narrow or private interface) — no other code can read or mutate what’s inside it.
- The **caretaker** — holds onto mementos (often in a stack, for undo history) but never looks inside them; it only knows *when* to ask the originator for a snapshot and *when* to hand one back for restoration.

The distinguishing constraint versus “just serialize the object’s public state somewhere” is **encapsulation**: a memento can capture private state that isn’t exposed through the originator’s public API at all, without breaking that encapsulation, because only the originator itself can create and consume its own mementos.

## Where and how is this used in practice?

```csharp
public class Memento // Immutable snapshot — opaque to everyone except TextDocument.
{
    public string Content { get; }
    internal Memento(string content) => Content = content;
}

public class TextDocument // Originator.
{
    public string Content { get; private set; } = "";
    public void Type(string text) => Content += text;
    public Memento Save() => new(Content);
    public void Restore(Memento memento) => Content = memento.Content;
}

public class History // Caretaker — never inspects memento contents.
{
    private readonly Stack<Memento> _snapshots = new();
    public void Push(Memento m) => _snapshots.Push(m);
    public Memento Pop() => _snapshots.Pop();
}

var doc = new TextDocument();
var history = new History();
doc.Type("Hello");
history.Push(doc.Save());   // Snapshot taken before the next risky edit.
doc.Type(" World");
doc.Restore(history.Pop()); // Back to "Hello" — History never touched doc.Content directly.
```

This is the mechanism behind most undo/redo stacks in editors, and pairs naturally with the Command pattern: a command’s `Undo()` implementation often works by restoring a memento captured right before `Execute()` ran, rather than trying to compute the inverse operation manually.
