---
title: What is the State pattern, and how does it differ from Strategy?
level: mid
summary: State and Strategy share the same structure — delegate behavior to an interchangeable object behind an interface — but differ in intent: State models an internal state machine that transitions itself; Strategy is a client-chosen algorithm.
tags: [design-patterns, behavioral, state, strategy]
related: [design-patterns/strategy-pattern, design-patterns/template-method-pattern]
---

State is a **behavioral pattern** that lets an object alter its behavior when its internal state changes, by delegating state-dependent behavior to separate state objects implementing a common interface — the object appears to change its class at runtime. A `Context` object holds a reference to a “current state” object and forwards behavior-dependent calls to it; each concrete state implements those calls according to what makes sense for that state, and — this is the key mechanic — a state object can itself trigger a **transition** by telling the context to swap in a different state.

Structurally, State and Strategy are nearly identical: both wrap interchangeable behavior behind one interface, held via composition in a context/client class. They differ in **intent and control**:

- **Strategy**: the *client* explicitly chooses which strategy to use, typically once, from outside; strategies are usually stateless and don’t know about each other.
- **State**: the *state objects themselves* drive transitions between each other, as part of modeling one coherent internal state machine; the context’s current state changes over time as a consequence of its own behavior, not because external code re-selected it.

## Where and how is this used in practice?

```csharp
public interface IOrderState
{
    void Next(OrderContext context); // The state decides what "next" means AND transitions itself.
}

public class PendingState : IOrderState
{
    public void Next(OrderContext context) { Console.WriteLine("Paid."); context.SetState(new PaidState()); }
}
public class PaidState : IOrderState
{
    public void Next(OrderContext context) { Console.WriteLine("Shipped."); context.SetState(new ShippedState()); }
}
public class ShippedState : IOrderState
{
    public void Next(OrderContext context) => Console.WriteLine("Already shipped — no further transition.");
}

public class OrderContext
{
    private IOrderState _state = new PendingState();
    public void SetState(IOrderState state) => _state = state;
    public void Advance() => _state.Next(this); // Delegates — the STATE decides what happens next.
}

var order = new OrderContext();
order.Advance(); // Pending -> Paid
order.Advance(); // Paid -> Shipped
```

Notice `PendingState.Next` calls `context.SetState(new PaidState())` — the state object drives its own transition. A Strategy implementation would never do this; a `PercentageDiscount` strategy has no business deciding to swap itself for a different discount strategy. That one difference — who initiates the swap — is the practical test for telling the two patterns apart when the code’s shape alone looks identical.
