---
title: You must change a 2,000-line class with no tests. What do you do first?
level: senior
summary: Capture its current behaviour with characterization tests around the part you will change, then make small refactorings and only then the change. Do not try to clean the whole class.
tags: [legacy, refactoring, characterization-tests]
related: [architecture/strangler-fig, design-patterns/refactoring-legacy-code-toward-a-pattern]
---

Without tests you cannot know whether you broke something. But the code resists testing, because it creates its own dependencies. The way out is a sequence of small, safe steps:

1. **Limit the scope** to what this change needs.
2. **Find a seam**, a place where you can replace a dependency with minimal edits. Often it is enough to pass it as a parameter or extract a virtual method.
3. **Write characterization tests.** They record what the code does today, not what it should do. If you find a bug, ask before fixing it, since someone may depend on it.
4. **Extract** the logic you will touch into a new class with proper tests.
5. **Make the change**, in a separate commit from the refactoring.

## Example

```csharp
// Before: impossible to test without sending real email
public void Close(int invoiceId) => new SmtpClient("mail").Send(BuildMessage(invoiceId));

// A seam with one small edit: existing callers do not change
public void Close(int invoiceId, IEmailSender? sender = null) =>
    (sender ?? new SmtpEmailSender("mail")).Send(BuildMessage(invoiceId));
```

## Likely follow-up

**How do you justify that time?** Relate it to this change: how long it takes now to verify by hand, and what the last failure in that class cost. A few hours around code that changes every month pays for itself. Code nobody touches can stay as it is.
