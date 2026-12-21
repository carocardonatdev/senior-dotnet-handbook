---
title: Why is string immutable in C#?
level: junior
summary: Immutability makes strings safe to share freely without defensive copying, enables interning (reusing identical literals), makes them safe as dictionary keys and across threads, and avoids an entire class of aliasing bugs.
tags: [csharp, string, immutability]
related: [csharp/string-vs-stringbuilder]
---

`string` was deliberately designed as immutable, and that decision pays for itself in several concrete ways:

- **Safe sharing without defensive copying.** Because a string can never change after creation, passing a reference to it around the codebase never risks some other piece of code mutating it out from under you — unlike a mutable reference type, no method receiving a `string` needs to copy it defensively just to protect against surprise mutation.
- **Thread safety for free.** Multiple threads can read the same `string` instance concurrently with zero synchronization, since there’s no mutation to race against — a mutable string type would need locking or copying to be shared safely across threads.
- **Safe as a dictionary key / hash-based lookup.** A hash code computed once for a string will never go stale, because the string’s content can’t change after that hash was computed — a mutable key type used in a `Dictionary` or `HashSet` risks corrupting the internal bucket structure if it’s mutated after being inserted.
- **String interning.** Because two identical string literals can never diverge, the runtime can safely have them **share the same underlying object** (interning) rather than allocating a duplicate — an optimization that would be unsafe if strings were mutable, since mutating one “copy” would unexpectedly mutate every other reference to what looked like a separate string.
- **Predictability.** A method that takes a `string` parameter can never accidentally corrupt the caller’s variable — eliminating an entire category of aliasing bugs common with mutable reference-type parameters.

## Where and how is this used in practice?

```csharp
string a = "hello";
string b = a;
b += " world";           // This does NOT mutate `a` — it creates a brand-new string for `b`.
Console.WriteLine(a);    // "hello" — completely unaffected.
Console.WriteLine(b);    // "hello world"

// Interning: two identical literals can safely share one object, because neither can ever change.
string x = "shared";
string y = "shared";
Console.WriteLine(ReferenceEquals(x, y)); // True — the runtime interned the literal.

// Thread safety: any number of threads can read `message` concurrently with no lock needed.
string message = "status: ok";
Parallel.For(0, 10, i => Console.WriteLine(message.Length)); // Safe — nothing can mutate it.
```

The cost of this design is exactly what motivates `StringBuilder`: since every “modification” must produce a new object rather than mutate in place, code that builds up a string incrementally in a tight loop needs a genuinely mutable buffer instead — which is precisely the gap `StringBuilder` fills.
