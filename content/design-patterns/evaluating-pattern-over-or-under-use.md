---
title: How would you evaluate whether your team is over-relying on patterns vs. under-using them?
level: senior
summary: Look for observable symptoms on both sides — indirection that never gets exercised vs. duplicated conditionals and copy-pasted logic — rather than a subjective feeling about how much abstraction is 'too much.'
tags: [design-patterns, over-engineering, code-review, judgment]
related: [design-patterns/when-a-pattern-is-the-wrong-solution, design-patterns/avoiding-resume-driven-pattern-misuse]
---

Both over-use and under-use of patterns are observable in a codebase — the evaluation shouldn’t rest on a vague feeling, but on concrete, checkable signals:

**Signals of over-reliance:**

- **Interfaces with exactly one implementation, that have had exactly one implementation since the day they were written.** Not every single-implementation interface is wrong (some exist for legitimate testability), but a codebase where *most* interfaces are permanently single-implementation is paying an indirection tax for flexibility nobody uses.
- **“Jump to definition” chains three or more layers deep** for a change that’s conceptually simple — a new engineer taking 20 minutes to trace where a value actually gets computed through several Decorator/Strategy layers is a real cost, measurable in onboarding friction and PR review time.
- **Pattern names used as the goal rather than the tool** — a PR description that says “added the Factory pattern” rather than “made X configurable,” where the pattern is the point instead of a means to an end.

**Signals of under-use:**

- **The same conditional logic duplicated across multiple call sites**, drifting out of sync when the rule changes in only one place — a sign that logic should have been named and centralized (often via Strategy or Specification) rather than copy-pasted.
- **Deeply nested `if/else`/`switch` chains that grow every time a new case is added**, each addition risking breaking an unrelated branch — a sign Chain of Responsibility, Strategy, or polymorphism was avoided when it would have isolated each case.
- **Constructors doing complex, branching setup work inline**, repeated with variations at every call site — a sign a Builder or Factory would have centralized that logic once.

## Where and how is this used in practice?

A practical audit technique: pick a recent PR that added a new business rule, and ask two questions. **“How many files did this change touch?”** — if a single new discount tier required touching five files across three unrelated layers, that’s a signal of under-use (no seam existed to add it cleanly). **“How many of those files existed purely to route to eventual logic, without containing any logic themselves?”** — if three of those five files were pure pass-through indirection, that’s a signal of over-use.

```csharp
// Under-use symptom: this exact block, or a near-copy of it, appears in six different places.
if (customer.Type == "vip" && order.Total > 1000) { /* apply special handling */ }

// Over-use symptom: five interfaces and three factories to reach the one line that matters.
var handler = _handlerFactory.Create(_strategySelector.Select(_ruleEngine.Evaluate(order)));
handler.Process(order); // ...which, when traced through, is still just one `if` underneath.
```

Neither symptom is about counting classes — it’s about whether the structure a team chose matches the actual variability and change-frequency of the underlying problem. That match, not the raw amount of abstraction, is what the audit is really measuring.
