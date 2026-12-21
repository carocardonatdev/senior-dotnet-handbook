---
title: A pull request adds a fourth branch to a switch over payment types. Do you ask for a refactoring?
level: senior
summary: It depends on the evidence. Four cases in one place are readable. The same switch repeated in several files, or a new case every month, does justify a common abstraction.
tags: [code-review, solid, trade-offs]
related: [solid/solid-over-engineering-tradeoffs, solid/spotting-subtle-isp-violations]
---

The textbook answer is that it violates the open/closed principle. A senior answer weighs the cost first:

- **How many places repeat the decision?** If adding a type means editing the fee, the validation and the receipt, it is easy to forget one. That is the real problem.
- **How often does it change?** A list that has been stable for two years does not need an extension point.
- **Do the branches differ in one value or in behaviour?** For a different percentage, a dictionary is enough.

If you decide to change it, propose it in a separate pull request. Mixing refactoring and functionality makes both harder to review.

## Example

```csharp
// Clear, and the whole decision is in one place
decimal Fee(PaymentType type, decimal amount) => type switch
{
    PaymentType.Card => amount * 0.029m,
    PaymentType.Transfer => 0.50m,
    PaymentType.Wallet => amount * 0.015m,
    PaymentType.Cash => 0m,
    _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
};
```

One detail: the `_` branch hides the compiler's warning about values that are not handled, so a missing case only appears at run time. A test that goes through every value of the enum covers it.

## Likely follow-up

**How do you write that comment without imposing your taste?** Explain the consequence and not the principle: "this decision is also in `ReceiptBuilder` and `RefundService`, so the next type will need three changes". Say whether it blocks the pull request or is only a suggestion.
