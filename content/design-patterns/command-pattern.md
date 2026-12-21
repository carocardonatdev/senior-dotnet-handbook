---
title: What is the Command pattern?
level: mid
summary: Command turns a request into a standalone object carrying everything needed to perform it, decoupling the code that triggers an action from the code that executes it, and enabling queuing, logging, and undo.
tags: [design-patterns, behavioral, command]
related: [design-patterns/observer-pattern, design-patterns/mediator-pattern]
---

Command is a **behavioral pattern** that encapsulates a request — an action plus the data it needs — as an object implementing a common interface (typically one `Execute()` method). The code that *invokes* a command (a button, a menu item, a scheduler) depends only on that interface; it doesn’t need to know what the command actually does, what data it needs, or how it’s implemented.

Turning a request into an object, rather than a direct method call, unlocks several things a direct call can’t do as naturally:

- **Queuing and deferred execution** — commands can be stored in a list and executed later, or on a different thread, since they’re just data plus a method.
- **Undo/redo** — a command can implement an `Undo()` alongside `Execute()`, and a history stack of executed commands enables reversing them in order.
- **Logging and replay** — every command executed can be logged (as data) and replayed later for debugging or auditing.
- **Decoupling invoker from receiver** — a UI button doesn’t need a direct reference to the business logic it triggers; it just holds an `ICommand` and calls `Execute()`.

## Where and how is this used in practice?

```csharp
public interface ICommand
{
    void Execute();
    void Undo();
}

public class AddTextCommand : ICommand
{
    private readonly StringBuilder _document;
    private readonly string _text;
    public AddTextCommand(StringBuilder document, string text) { _document = document; _text = text; }
    public void Execute() => _document.Append(_text);
    public void Undo() => _document.Length -= _text.Length;
}

public class CommandHistory
{
    private readonly Stack<ICommand> _history = new();
    public void Execute(ICommand command) { command.Execute(); _history.Push(command); }
    public void UndoLast() { if (_history.Count > 0) _history.Pop().Undo(); }
}

var doc = new StringBuilder();
var history = new CommandHistory();
history.Execute(new AddTextCommand(doc, "Hello"));
history.UndoLast(); // doc is empty again — Undo() reverses exactly what Execute() did.
```

This is the same idea behind WPF/MVVM’s `ICommand` interface (binding a UI button to a ViewModel action without a direct method reference) and behind message queues in general, where a “command message” is quite literally this pattern serialized across a network boundary instead of kept in memory.
