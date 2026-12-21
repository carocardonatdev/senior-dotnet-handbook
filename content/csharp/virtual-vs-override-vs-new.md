---
title: What is the difference between virtual, override, and new?
level: junior
summary: virtual marks a base member as overridable; override replaces that implementation polymorphically (calls resolve to the actual runtime type); new hides the base member instead, and calls resolve based on the COMPILE-TIME reference type, not the runtime type.
tags: [csharp, oop, inheritance, polymorphism]
related: [csharp/method-overloading-vs-overriding]
---

- **`virtual`** — used on a base class member to mark it as **overridable**. Without it, a derived class cannot participate in polymorphic dispatch for that member at all (it can still be hidden via `new`, but not properly overridden).
- **`override`** — used on a derived class member with the same signature as a `virtual` (or `abstract`) base member, to **replace** its implementation. Calls made through a base-type reference are dispatched **polymorphically** — the actual runtime type’s `override` always runs, regardless of what compile-time type the calling code is looking through.
- **`new`** — used on a derived class member that shares a name with a base member that is **not** marked `virtual` (or that you deliberately don’t want to participate in polymorphism). This doesn’t override anything — it **hides** the base member with an entirely separate one. Crucially, which version runs is decided by the **compile-time type of the reference**, not the object’s actual runtime type — the opposite of `override`’s behavior.

This distinction — runtime dispatch (`override`) vs. compile-time resolution based on the reference’s declared type (`new`) — is the single most important, and most commonly misunderstood, difference between the two.

## Where and how is this used in practice?

```csharp
public class Base
{
    public virtual string OverrideMe() => "Base.OverrideMe";
    public string HideMe() => "Base.HideMe"; // Not virtual.
}

public class Derived : Base
{
    public override string OverrideMe() => "Derived.OverrideMe"; // Polymorphic replacement.
    public new string HideMe() => "Derived.HideMe";               // Hides, does NOT override.
}

Derived derived = new Derived();
Base baseRef = derived; // Same object, viewed through a Base-typed reference.

Console.WriteLine(derived.OverrideMe()); // "Derived.OverrideMe"
Console.WriteLine(baseRef.OverrideMe()); // "Derived.OverrideMe" — override: RUNTIME type wins.

Console.WriteLine(derived.HideMe());     // "Derived.HideMe"
Console.WriteLine(baseRef.HideMe());     // "Base.HideMe" — new: COMPILE-TIME reference type wins!
```

`baseRef.HideMe()` returning `"Base.HideMe"` — even though `baseRef` actually points to a `Derived` object at runtime — is the exact trap `new` introduces: two variables holding the *same* object can report *different* results for the *same* method call, depending only on how each variable happened to be typed. This is precisely why `override` (polymorphic, consistent regardless of reference type) is almost always what’s actually intended, and `new` is reserved for rare, deliberate cases of intentionally hiding an unrelated base member.
