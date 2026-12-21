---
title: What is the difference between Select and SelectMany?
level: junior
summary: Select transforms each element into exactly one new element, preserving the same overall shape (a sequence of sequences stays a sequence of sequences); SelectMany transforms each element into a sequence and flattens all those sequences into one single, combined sequence.
tags: [csharp, linq]
related: [csharp/what-is-linq]
---

Both project each element of a sequence through a transformation function, but they differ in what that function is expected to return and how the results are combined:

- **`Select`** applies a function that returns **one value per input element**, producing a sequence of the same length as the input. If that “one value” happens to itself be a collection (e.g. mapping each `Order` to its `List<OrderLine>`), `Select` gives you a **sequence of collections** — one nested list per order — not a flat combined list.
- **`SelectMany`** applies a function that returns a **sequence per input element**, and then **flattens** all of those resulting sequences into one single, combined sequence. This is the tool for “give me all the order lines across all orders,” collapsing the one-list-per-order shape into one flat list of every line.

A useful mental shortcut: if the transformation naturally returns “a collection for each item” and you want one flat result rather than a collection of collections, that’s `SelectMany`, not `Select`.

## Where and how is this used in practice?

```csharp
public record Order(string CustomerName, List<string> LineItems);

List<Order> orders = new()
{
    new("Alice", new List<string> { "Widget", "Gadget" }),
    new("Bob", new List<string> { "Sprocket" }),
};

// Select — one result PER order: a sequence of List<string>, i.e. a "list of lists."
IEnumerable<List<string>> nested = orders.Select(o => o.LineItems);
// nested = [ ["Widget", "Gadget"], ["Sprocket"] ] — still grouped by order.

// SelectMany — flattens every order's LineItems into ONE combined sequence.
IEnumerable<string> flat = orders.SelectMany(o => o.LineItems);
// flat = [ "Widget", "Gadget", "Sprocket" ] — no more grouping by order.

int totalLineItems = orders.SelectMany(o => o.LineItems).Count(); // 3 — flat count across all orders.
```

Trying to get “total line items across every order” with `Select` instead of `SelectMany` would require an extra `.Sum(list => list.Count)` step, or manually flattening afterward — `SelectMany` does the “transform into a sequence, then flatten” step in one operation, which is exactly the shape needed whenever a projection naturally produces a collection per element that should be combined into one.
