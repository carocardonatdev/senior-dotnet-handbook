---
title: How would you use the Mediator pattern to manage complexity in a large UI or workflow engine?
level: senior
summary: As the number of interacting screens/steps grows, route all cross-component communication through a central mediator/orchestrator so components only depend on the mediator, not on each other, keeping interaction logic in one place.
tags: [design-patterns, mediator, architecture, ui]
related: [design-patterns/mediator-pattern, design-patterns/observer-and-event-driven-architecture]
---

Large UIs and workflow/orchestration engines both face the same growth problem Mediator was designed for: as the number of interacting pieces grows, direct peer-to-peer references between them grow faster than linearly, and any single piece’s behavior becomes hard to reason about without tracing its entire web of direct collaborators. In both domains, the fix is the same structural move — route interaction through one coordinating object instead of letting pieces reference each other directly.

**In a large UI** (a multi-panel form, a dashboard with interdependent widgets): instead of a “customer selector” dropdown holding a direct reference to a “shipping address” panel, which holds a reference to a “shipping cost” widget, each component reports events (or exposes commands) to a central mediator/controller, which decides what should happen next and calls into whichever other components need updating. Adding a new panel that reacts to customer selection means teaching the mediator about it — not wiring a new direct reference into the customer selector.

**In a workflow engine** (a multi-step approval process, an order-fulfillment saga): each step doesn’t call the next step directly — a central orchestrator (the mediator) owns the sequencing, decides which step runs next based on the previous step’s outcome, and handles branching/retry/ compensation logic in one place, rather than that logic being scattered across steps that each know about their neighbors.

The trade-off worth naming explicitly: the mediator itself can become a **new kind of God Object** if all coordination logic piles into one class unchecked — the pattern moves complexity out of N peer objects into one place, which is a net win only if that one place stays organized (e.g., broken into per-workflow or per-screen mediators rather than one mediator for an entire application).

## Where and how is this used in practice?

```csharp
public interface IWorkflowStep
{
    StepResult Execute(WorkflowContext context);
}

// The mediator/orchestrator — owns sequencing; steps don't know about each other.
public class OrderFulfillmentWorkflow
{
    private readonly List<IWorkflowStep> _steps;
    public OrderFulfillmentWorkflow(List<IWorkflowStep> steps) => _steps = steps;

    public void Run(WorkflowContext context)
    {
        foreach (var step in _steps)
        {
            var result = step.Execute(context);
            if (!result.Success)
            {
                RunCompensation(context, _steps.TakeWhile(s => s != step)); // Central rollback logic.
                return;
            }
        }
    }

    private void RunCompensation(WorkflowContext context, IEnumerable<IWorkflowStep> completedSteps) { /* ... */ }
}
```

`ReserveInventoryStep`, `ChargePaymentStep`, and `ShipOrderStep` never reference each other — `OrderFulfillmentWorkflow` owns the entire sequencing, branching, and compensation logic in one place, so adding a fourth step means adding it to the list, not rewiring references inside three existing step classes.
