---
title: What is the difference between value types and reference types?
level: junior
summary: Value types store their data directly on the stack (or inline) and are copied by value on assignment; reference types store a reference on the stack pointing to data on the heap, and assignment copies the reference, not the data.
tags: [csharp, fundamentals, value-types, reference-types]
related: [csharp/class-vs-struct-vs-record, csharp/boxing-and-unboxing]
---

In C#, every type is either a **value type** or a **reference type**, and the distinction is about how a variable of that type stores and copies its data:

- **Value types** (`struct`, all the built-in numeric types, `bool`, `enum`) hold their data directly wherever the variable lives — typically the stack, or inline inside whatever object contains them. Assigning one value-type variable to another **copies the entire value**; the two variables are now completely independent, and mutating one never affects the other.
- **Reference types** (`class`, `interface`, `delegate`, arrays, `string`) store their actual data on the **heap**, and the variable itself only holds a **reference** (an address) pointing to that heap data. Assigning one reference-type variable to another **copies the reference, not the data** — both variables now point to the exact same object, and mutating the object through one variable is visible through the other.

The practical consequence is about **assignment and parameter-passing semantics**: value types give you independent copies by default; reference types give you shared access to one object by default.

## Where and how is this used in practice?

```csharp
// Value type: assignment copies the data — independent variables.
struct Point { public int X, Y; }
Point p1 = new Point { X = 1, Y = 2 };
Point p2 = p1;         // COPY of p1's data.
p2.X = 99;
Console.WriteLine(p1.X); // 1 — p1 is untouched.

// Reference type: assignment copies the reference — shared object.
class PointRef { public int X, Y; }
PointRef r1 = new PointRef { X = 1, Y = 2 };
PointRef r2 = r1;       // COPY of the REFERENCE — both point to the same object.
r2.X = 99;
Console.WriteLine(r1.X); // 99 — r1 sees the change through the shared object.
```

This distinction is exactly why `List<int>` (a `class`) passed into a method can have its elements mutated by that method and the caller sees the change, while an `int` or a custom `struct` passed the same way cannot — the method received a copy of the value, not a reference to the caller’s original variable, unless it was explicitly passed with `ref`.
