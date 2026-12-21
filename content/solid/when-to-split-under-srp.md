---
title: How do you tell if a class genuinely needs to be split under SRP, or if it's already well designed?
level: mid
summary: Check whether its members serve one reason to change and one actor — not whether it has more than one method or more than a handful of lines.
tags: [solid, srp]
related: [solid/single-responsibility-principle, solid/reason-to-change]
---

A class having multiple methods, or even multiple *kinds* of logic, doesn’t automatically mean it violates SRP — SRP is about **reasons to change**, not method count or line count. A well-designed class can have several methods that all exist to serve one cohesive responsibility.

Practical tests to tell the two apart:

- **Name the actor for each method.** If every method answers to the same stakeholder/concern (all of them change only because tax rules change, say), it’s one responsibility even if there are ten methods. If different methods answer to different stakeholders, split.
- **Imagine two unrelated feature requests landing in the same sprint.** Would both plausibly require editing this same class, for unrelated reasons? If yes, that’s the SRP violation surfacing directly.
- **Check whether the methods share the same state.** Methods that all read/write the same fields are usually genuinely cohesive; methods that touch entirely disjoint fields on the same class are a sign two responsibilities are living under one roof.
- **Try to describe the class’s purpose in one sentence, without “and.”** If the honest description needs “and” to cover what it does, that’s usually two responsibilities.

## Where and how is this used in practice?

```csharp
// Looks big, but is genuinely one responsibility: everything here exists to answer
// "how do I validate an order," all driven by the same stakeholder (business rules).
public class OrderValidator
{
    public bool HasItems(Order order) => order.Items.Count > 0;
    public bool WithinCreditLimit(Order order, Customer customer) =>
        order.Total <= customer.CreditLimit;
    public bool AllItemsInStock(Order order) => order.Items.All(i => i.Quantity <= i.Stock);
    public ValidationResult Validate(Order order, Customer customer) => new(
        HasItems(order) && WithinCreditLimit(order, customer) && AllItemsInStock(order));
}
```

Despite having four methods, `OrderValidator` doesn’t need splitting — every method serves the same responsibility (order validation) and would only ever change for the same reason (a change to validation rules). Splitting it further into `HasItemsValidator`, `CreditLimitValidator`, etc. would be over-applying SRP without a real second reason to change driving the split.
