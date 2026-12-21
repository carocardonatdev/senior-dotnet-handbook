---
title: What does static mean?
level: junior
summary: static ties a member (or a whole class) to the type itself rather than to any instance — there's exactly one copy of a static field shared across the entire application, and static members are accessed through the type name, not an instance.
tags: [csharp, fundamentals, static]
related: [csharp/static-method-vs-instance-method, csharp/const-vs-readonly-vs-static-readonly]
---

`static` means a member belongs to the **type itself**, not to any particular instance of it — there’s exactly one copy of a static field for the whole application’s lifetime (per app domain), shared by every piece of code that touches it, rather than one copy per object like instance fields.

Consequences of that:

- **Access is through the type name**, not a variable — `Math.PI`, not `mathInstance.PI` — because there’s no instance to hold it on.
- **A static field’s value is shared globally.** Changing it from one place is visible everywhere else that reads it — this is powerful for genuinely shared state (a counter of total instances created) and risky for state that different callers might expect to be independent.
- **A `static` method can’t access instance members** (`this`, instance fields) directly, because it isn’t tied to any particular instance — it only has access to other static members and whatever’s passed in as parameters.
- **A whole class can be `static`** — meaning it can never be instantiated at all and can only contain static members. This is the shape used for pure utility/helper classes with no state of their own (`Math`, `Console`, `Convert`).

## Where and how is this used in practice?

```csharp
public class Counter
{
    private static int _totalInstancesCreated; // ONE shared value across every Counter instance.
    public Counter() => _totalInstancesCreated++;
    public static int TotalInstancesCreated => _totalInstancesCreated; // Accessed via the TYPE.
}

var a = new Counter();
var b = new Counter();
var c = new Counter();
Console.WriteLine(Counter.TotalInstancesCreated); // 3 — shared across all three instances.

public static class MathHelpers // Static class — cannot be instantiated, pure utility.
{
    public static int Square(int x) => x * x; // No instance state to operate on.
}
// var helper = new MathHelpers(); // Compile error — static classes can't be instantiated.
int result = MathHelpers.Square(5);
```

`_totalInstancesCreated` demonstrates the defining trait: every `Counter` instance shares that exact same field — it isn’t reset or duplicated per object, which is precisely why `static` is the right tool for tracking state that’s meaningful at the type level rather than the individual instance level.
