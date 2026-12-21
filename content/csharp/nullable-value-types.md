---
title: What are nullable value types?
level: junior
summary: Nullable<T> (written T?) wraps a value type to add a 'no value' state — value types normally can't be null, so Nullable<T> gives them an explicit HasValue/Value pair instead of overloading a sentinel like -1 or 0.
tags: [csharp, fundamentals, nullable]
related: [csharp/nullable-reference-types, csharp/value-types-vs-reference-types]
---

Value types (`int`, `bool`, `DateTime`, `struct`s) always hold an actual value — there’s no built-in way for a plain `int` to represent “no value,” unlike reference types, which can hold `null`. `Nullable<T>` (almost always written using the shorthand `T?`, e.g. `int?`) solves this by wrapping a value type `T` together with an explicit `bool HasValue` flag — the pair together can represent either “a real value of type `T`” or “no value at all,” without needing a fake sentinel value like `-1` or `int.MinValue` to mean “missing.”

Key members and behaviors:

- **`HasValue`** — `true` if the nullable holds a real value, `false` if it’s “null.”
- **`Value`** — the underlying value; throws `InvalidOperationException` if accessed when `HasValue` is `false`.
- **`??` (null-coalescing operator)** — provides a fallback when the nullable has no value, without needing an explicit `HasValue` check.
- **`GetValueOrDefault()`** — returns the value, or the type’s default (`0` for `int`, etc.) if there isn’t one, without throwing.

This matters most for modeling genuinely optional data — a database column that allows `NULL`, an “end date” that may not have happened yet, a form field the user left blank — where the domain truly has three states (a real value, and “no value”), not just two.

## Where and how is this used in practice?

```csharp
int? age = null;             // Nullable<int> — can represent "no age given."
Console.WriteLine(age.HasValue); // False

age = 30;
Console.WriteLine(age.HasValue); // True
Console.WriteLine(age.Value);     // 30

int safeAge = age ?? 0;           // Null-coalescing — 0 if age has no value.
int safeAge2 = age.GetValueOrDefault(); // Same idea, method form.

// A very common real-world use: an entity's optional field.
public class Subscription
{
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; } // null means "still active."
}

var sub = new Subscription { StartDate = DateTime.Today };
bool isActive = sub.EndDate is null || sub.EndDate > DateTime.Today;
```

Without `DateTime?`, `Subscription.EndDate` would need a magic sentinel value (like `DateTime.MaxValue`) to mean “no end date,” which is easy to forget to check for correctly and doesn’t communicate intent nearly as clearly as an explicit nullable type does.
