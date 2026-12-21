---
title: How would you identify an OCP violation in simple code?
level: junior
summary: Look for conditional chains keyed on a type or category that grow every time a new case is added — the tell-tale sign existing code must be edited to support new behavior.
tags: [solid, ocp]
related: [solid/open-closed-principle, solid/open-for-extension-closed-for-modification]
---

The most reliable tell-tale sign of an OCP violation is a conditional block — `if/else if` or `switch` — branching on a **type, category, or enum value**, where you can predict that adding a new case in the future means coming back to edit this exact method again. Ask: “if a new variant appears next month, do I have to modify this code, or can I add a new class instead?” If the answer is “modify,” it’s an OCP violation.

Other signals worth checking for:

- The same type-checking conditional (`if (shape is Circle) ... else if (shape is Rectangle)`) repeated in multiple places across the codebase — each new type means updating every one of those places.
- A method that keeps growing every sprint as “just one more case” is added, with no corresponding change in its actual purpose.
- Comments like `// TODO: add support for X here later` sitting inside a conditional branch.

## Where and how is this used in practice?

```csharp
public class ShippingCostCalculator
{
    public decimal Calculate(string shippingMethod, decimal weight)
    {
        if (shippingMethod == "standard") return weight * 0.5m;
        if (shippingMethod == "express") return weight * 1.2m + 5m;
        if (shippingMethod == "overnight") return weight * 2.0m + 15m;
        throw new NotSupportedException();
    }
}
```

Every new shipping method the business adds means opening this file and adding another `if`. The fix follows the same pattern used for OCP generally: introduce an `IShippingStrategy` interface with `Calculate(decimal weight)`, one implementation per method (`StandardShipping`, `ExpressShipping`, `OvernightShipping`), and have `ShippingCostCalculator` accept an `IShippingStrategy` instead of a string. A new “SameDay” method becomes a new class — `ShippingCostCalculator` itself is never touched again.
