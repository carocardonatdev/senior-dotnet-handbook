---
title: In a senior interview, how would you demonstrate mastery of SOLID beyond the textbook definition?
level: senior
summary: Show judgment, not recitation: name trade-offs, explain when NOT to apply a principle, connect it to a real incident, and reason about it at the architecture/team level, not just inside one class.
tags: [solid, interviewing]
related: [solid/when-not-to-apply-solid-strictly, solid/how-solid-principles-relate]
---

Reciting the five definitions signals junior-level familiarity; what distinguishes a senior answer is demonstrating **judgment about when and how much to apply each principle**, and connecting the principles to real consequences rather than treating them as abstract rules. Concretely, that means being ready to:

- **Give a concrete example from real experience**, including what went wrong before the principle was applied (a production incident caused by an LSP violation, a release that got delayed because two teams had to coordinate a change to one bloated service) — not just a textbook shapes-and-areas example.
- **Explain a time you deliberately did NOT apply a principle strictly**, and why that was the right call — this signals you understand SOLID as a cost/benefit tool, not dogma (see knowing when not to apply SOLID strictly and how to balance it against YAGNI/KISS).
- **Reason at more than one scale** — connect a principle to its class-level definition *and* its service/architecture-level analogue (e.g. SRP at the class level and at the microservice level, per the earlier discussion of SRP at the microservice level) — showing the principle as a transferable way of thinking, not a rule bound to one syntax.
- **Discuss how the five principles interact**, not just in isolation (see rather than in isolation) — e.g. explaining why OCP’s polymorphism is only safe when LSP holds, or why DIP without ISP just produces fat abstractions instead of narrow ones.
- **Name a trade-off explicitly** — performance cost of abstraction, the risk of over-engineering, the cost paid by every reader of an interface — rather than presenting SOLID as strictly beneficial with no downside.

## Where and how is this used in practice?

A strong senior answer to “tell me about SRP” might sound like:

> “SRP means a class should have one reason to change — but the useful version of that question for me in practice is ‘who is the actor driving this change, and would a second actor’s change ever require touching the same code?’ I used that to split a `ReportGenerator` that mixed business calculations with PDF layout — two teams kept blocking each other on unrelated PR reviews because they shared one file. But I’ve also deliberately *not* split a validator class with eight methods, because all eight served one stakeholder and one reason to change — splitting it further would’ve just scattered one cohesive concern across eight files for no real benefit.”

That answer demonstrates the textbook definition, a real applied example, the underlying diagnostic question used to apply it, and the judgment to recognize when *not* to split further — which is what interviewers calibrating for a senior (not mid-level) hire are actually listening for.
