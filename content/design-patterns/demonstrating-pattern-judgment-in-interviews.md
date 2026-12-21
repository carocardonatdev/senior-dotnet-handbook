---
title: In a senior interview, how would you demonstrate that you understand when to use a pattern, not just how to implement it?
level: senior
summary: Lead with the problem and the trade-off, not the pattern's name — describe a real case where you chose a pattern deliberately, one where you deliberately avoided one, and how you'd recognize which situation you're in next time.
tags: [design-patterns, interviewing, judgment]
related: [design-patterns/when-a-pattern-is-the-wrong-solution, design-patterns/avoiding-resume-driven-pattern-misuse]
---

Reciting a pattern’s structure (“Strategy has an interface and interchangeable implementations”) signals you’ve read the catalog; it doesn’t signal you know when reaching for it is the right call. What distinguishes a senior answer is demonstrating **judgment about the decision itself**, not just fluency with the mechanics — concretely, that means being ready to:

- **Lead with the problem, not the pattern’s name.** Describe the actual symptom first — “we had five nearly-identical `if/else` chains that kept drifting out of sync when a new discount tier was added” — and only then name the pattern you reached for as the *consequence* of that diagnosis, not the starting point.
- **Give an example of a pattern you deliberately did NOT use**, and explain why the simpler version was correct — this is the single strongest signal of judgment, because reciting only successful pattern applications can’t distinguish “knows when to apply patterns” from “applies patterns reflexively and it happened to work out.” See the deeper discussion of recognizing when a pattern is the wrong call despite technically fitting.
- **Name the cost you accepted, not just the benefit you gained.** Every pattern trades some readability/indirection for some flexibility — naming that trade explicitly (“this added a factory and an interface; in exchange, adding a new payment provider is now a one-file change instead of touching six call sites”) shows you weighed it, rather than treating the pattern as strictly beneficial.
- **Connect the decision to team and codebase context, not just the code in isolation** — the same pattern can be the right call on one team (familiar, well-tested, matches existing conventions) and the wrong call on another (unfamiliar, adds onboarding friction, inconsistent with the rest of the codebase) — recognizing that context matters is itself part of the judgment being assessed.

## Where and how is this used in practice?

A strong senior answer to “tell me about a design pattern you’ve used” might sound like:

> “We had a notification system with three channels — email, SMS, push — each added as a new `if` branch in one method that kept growing. I extracted a Strategy per channel because we had a concrete, current need: a fourth channel was already on the roadmap, and the existing branches already differed enough in setup logic that testing one channel meant working around the other two’s setup code in the same test. But on the same project, I *didn’t* introduce an Abstract Factory for our two database providers, even though ‘multiple related object families’ is textbook Abstract Factory territory — because in practice we only ever ran against one provider per environment, never swapped at runtime, and a straightforward `if (useSqlServer)` at startup was clearer for the two people who’d actually maintain it than a family-of-factories abstraction would have been.”

That answer demonstrates the mechanics are understood, but leads with the diagnosis, names a case where the pattern was deliberately skipped, and ties the decision to concrete, verifiable context (a roadmap item, a testing pain point, team size) — which is what interviewers calibrating for a senior hire are listening for over a correct definition alone.
