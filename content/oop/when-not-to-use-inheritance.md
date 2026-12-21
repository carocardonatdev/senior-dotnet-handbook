---
title: When should you NOT use inheritance?
level: senior
summary: When the relationship isn't a genuine, stable 'is-a', when it's used purely for code reuse, or when it locks you into a fragile hierarchy.
tags: [inheritance, design-principles]
related: [oop/composition-over-inheritance, oop/deep-inheritance-maintainability, oop/liskov-substitution-principle]
---

Inheritance should be avoided whenever it’s reached for as a shortcut to reuse code rather than to model a genuine, stable “is-a” relationship. Concrete warning signs:

- **The relationship is really “has-a” or “can-do”, not “is-a”.** A `Car` is not a kind of `Engine` — it *has* one. Modeling this as inheritance couples the two for no conceptual reason.
- **You’re overriding a method just to make it a no-op or throw.** If a subclass needs to disable or reject part of its base’s contract, it violates Liskov Substitution — a sign the hierarchy is wrong, not that the subclass needs another override.
- **The behavior needs to change at runtime.** Inheritance fixes behavior at compile time (via the concrete type); if an object needs to switch behavior dynamically, composition (holding a swappable strategy object) is required instead.
- **Multiple, independent axes of variation exist.** If a `Vehicle` needs to vary independently by both “propulsion type” and “cargo capacity,” a single inheritance chain forces an awkward combinatorial hierarchy (`ElectricCargoVan`, `GasCargoVan`, …) that composition avoids entirely.

## Where and how is this used in practice?

A common real mistake: modeling a `PremiumUser` as inheriting from `User` purely to reuse fields, then needing a user to become premium and non-premium repeatedly — impossible with inheritance, since an object’s class is fixed at construction:

```csharp
// Wrong: inheritance can't express a user changing tier at runtime
public class PremiumUser : User { }

// Right: tier is a value that can change, held via composition
public class User
{
    public MembershipTier Tier { get; set; }
}
```

The fix, in almost every one of these cases, is composition: inject the varying behavior as a collaborator (a strategy, a policy object, a value) instead of encoding it into the type hierarchy. Reserve inheritance for relationships that are genuinely stable and won’t need to vary at runtime — which, in most business domains, is a smaller set of cases than it first appears.
