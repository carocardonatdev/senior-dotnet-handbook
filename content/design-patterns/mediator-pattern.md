---
title: What is the Mediator pattern?
level: mid
summary: Mediator centralizes communication between a set of objects into one mediator object, so those objects reference only the mediator instead of each other directly — replacing many-to-many coupling with one-to-many.
tags: [design-patterns, behavioral, mediator]
related: [design-patterns/observer-pattern, design-patterns/command-pattern]
---

Mediator is a **behavioral pattern** that centralizes how a set of objects communicate. Instead of each object holding direct references to every other object it needs to talk to (a tangled many-to-many web of dependencies), every object holds a reference to just **one mediator**, and routes all communication through it. The mediator knows about all the participants and coordinates their interaction; the participants only know about the mediator.

This directly targets a specific growth problem: as a set of interacting objects grows, direct peer-to-peer references between them grow roughly quadratically, and any single object’s behavior becomes hard to change without understanding its entire web of direct collaborators. Mediator replaces that web with a hub-and-spoke shape — coupling becomes linear (each participant to the mediator), and interaction logic lives in one place instead of being scattered across every participant.

## Where and how is this used in practice?

```csharp
public interface IChatMediator
{
    void SendMessage(string message, User sender);
}

public class ChatRoom : IChatMediator
{
    private readonly List<User> _users = new();
    public void Register(User user) => _users.Add(user);

    public void SendMessage(string message, User sender)
    {
        foreach (var user in _users.Where(u => u != sender))
            user.Receive(message, sender); // Mediator routes — users never reference each other.
    }
}

public class User
{
    private readonly IChatMediator _mediator;
    public string Name { get; }
    public User(string name, IChatMediator mediator) { Name = name; _mediator = mediator; }
    public void Send(string message) => _mediator.SendMessage(message, this);
    public void Receive(string message, User sender) => Console.WriteLine($"{Name} got '{message}' from {sender.Name}");
}

var room = new ChatRoom();
var alice = new User("Alice", room);
var bob = new User("Bob", room);
room.Register(alice);
room.Register(bob);
alice.Send("Hi Bob!"); // Alice never holds a direct reference to Bob.
```

`User` instances hold zero references to each other — only to `IChatMediator` — so adding a third, fourth, or hundredth user never requires wiring new direct connections between existing users. This is precisely the coordination role played by a UI dialog’s code-behind (mediating between its buttons, text fields, and validation logic) and by application-level event aggregators/message buses in larger systems.
