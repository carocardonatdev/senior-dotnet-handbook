---
title: What is the difference between string and StringBuilder?
level: junior
summary: string is immutable — every 'modification' actually allocates a brand new string; StringBuilder maintains a mutable internal buffer that can be appended to repeatedly without reallocating on every single change.
tags: [csharp, string, performance]
related: [csharp/why-string-is-immutable]
---

`string` is **immutable** — once created, its contents never change. Every operation that looks like it “modifies” a string (`+=`, `.Replace()`, `.ToUpper()`, string interpolation) actually allocates a **brand new** string object and leaves the original untouched. For a handful of concatenations this is fine, but inside a loop it means allocating and immediately discarding a new string on every iteration — O(n) allocations for n operations, each copying the growing content all over again.

`StringBuilder` solves that specific problem: it maintains a **mutable internal character buffer** that can grow and be appended to in place, without creating a new object on every single append. Only when you finally call `.ToString()` does it produce one immutable `string` from the accumulated content. This turns what would be O(n) allocations into effectively O(1) amortized allocations for the buffer itself (it occasionally resizes, like `List<T>` does internally).

## Where and how is this used in practice?

```csharp
// string concatenation in a loop: allocates a NEW string on every iteration.
string result = "";
for (int i = 0; i < 10000; i++)
    result += i.ToString() + ","; // Each += discards the old string, allocates a new, longer one.

// StringBuilder: one mutable buffer, appended to in place.
var sb = new StringBuilder();
for (int i = 0; i < 10000; i++)
    sb.Append(i).Append(",");     // No new string allocated per iteration.
string result2 = sb.ToString();    // ONE final string produced at the end.
```

For 10,000 iterations, the `string +=` version allocates roughly 10,000 intermediate strings of growing size (a classic O(n²) total-copy cost), while `StringBuilder` allocates a small, bounded number of buffer resizes — this difference is exactly why `StringBuilder` is the standard recommendation for building strings inside loops or from many pieces, while plain string concatenation is perfectly fine, and more readable, for a handful of one-off concatenations outside a loop (e.g. `$"{firstName} {lastName}"`).
