---
title: How do you avoid pattern misuse driven by "resume-driven development"?
level: senior
summary: Anchor every pattern decision to an observable problem it solves in THIS codebase, ask what a reader gains vs. loses, and make pattern choices visible in code review so they're justified on merit rather than novelty.
tags: [design-patterns, over-engineering, code-review, judgment]
related: [design-patterns/when-a-pattern-is-the-wrong-solution, design-patterns/evaluating-pattern-over-or-under-use]
---

“Resume-driven development” is choosing a technology or pattern because it looks impressive on a resume or in a portfolio, rather than because the problem in front of you actually calls for it — introducing Abstract Factory, a full CQRS split, or a plugin architecture into a small feature because it’s interesting to build, not because the codebase needs that flexibility. It’s a subtler version of general over-engineering, specifically motivated by the author’s incentives rather than the project’s.

Concrete practices that push back on it:

- **Require the justification to name a concrete, present problem, not a hypothetical future one.** “This uses Strategy because we currently need three interchangeable pricing rules selected by tier” is verifiable; “this uses Strategy because we might need more pricing rules someday” is not — and that phrasing is the single biggest tell in code review. See judging whether a pattern technically fits vs. is warranted for the deeper version of this question.
- **Ask “what would the simplest version of this look like, and what does the pattern-based version cost relative to it?”** explicitly, in the PR description or design doc — forcing the comparison surfaces cases where the pattern adds three files and one layer of indirection to solve a problem the simple version handles in five lines. Reference evaluating whether a team over- or under-relies on patterns for the team-wide version of this audit.
- **Make pattern choices visible and reviewable, not just implementation details.** A PR that introduces a new architectural pattern or a significant new abstraction should be flagged and discussed explicitly in review — not slipped in as an implementation detail of an unrelated feature — so the decision gets scrutinized on its actual merits by someone other than its author.
- **Weight familiarity and team context, not just textbook elegance.** A pattern that’s unfamiliar to the rest of the team has a real onboarding/maintenance cost that a resume-driven choice tends to discount, because the author already knows how it works.

## Where and how is this used in practice?

```csharp
// Resume-driven: full plugin architecture with reflection-based discovery, for
// a feature that has exactly two hard-coded notification channels and no product
// requirement for a third, ever.
public interface INotificationPlugin { /* ... */ }
public class PluginLoader { public IEnumerable<INotificationPlugin> DiscoverPlugins() { /* reflection over assemblies */ } }

// Right-sized for the actual, current requirement:
public interface INotifier { void Send(string message); }
public class EmailNotifier : INotifier { public void Send(string message) { /* ... */ } }
public class SmsNotifier : INotifier { public void Send(string message) { /* ... */ } }
```

The right-sized version still uses a pattern (Strategy, via `INotifier`) — the point isn’t “avoid patterns,” it’s that the plugin/reflection-discovery machinery in the first version solves a problem (“channels added by third parties without a code change”) that was never actually asked for, and exists mainly because it was more interesting to build than the two-line switch the actual requirement warranted.
