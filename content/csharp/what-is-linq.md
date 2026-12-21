---
title: What is LINQ?
level: junior
summary: LINQ (Language Integrated Query) is a set of query operators built into C# that let you filter, project, sort, group, and aggregate data from any IEnumerable<T> (or IQueryable<T>) source using a consistent, declarative syntax.
tags: [csharp, linq]
related: [csharp/select-vs-selectmany, csharp/what-is-deferred-execution]
---

LINQ (Language Integrated Query) is a set of standard query operators — `Where`, `Select`, `OrderBy`, `GroupBy`, `Sum`, `Any`, and many more — available as extension methods on any `IEnumerable<T>` (and, for database queries, on `IQueryable<T>`), giving a **consistent, declarative syntax** for filtering, transforming, sorting, grouping, and aggregating data, no matter what the underlying source actually is: an in-memory `List<T>`, an XML document, a database table via Entity Framework, or any custom sequence.

Two syntax styles express the same operations:

- **Method syntax** — chaining extension methods: `items.Where(x => x.IsActive).Select(x => x.Name)`.
- **Query syntax** — SQL-like keywords: `from x in items where x.IsActive select x.Name`. Both compile to the same underlying method calls; query syntax is just sugar for a subset of them.

The value of LINQ is **declarative expressiveness**: instead of writing a manual loop with an accumulator and conditional logic, you describe *what* result you want, and the query operators handle *how* to produce it — usually in fewer lines, and often more directly readable as intent.

## Where and how is this used in practice?

```csharp
List<Order> orders = GetOrders();

// Without LINQ — manual loop, explicit accumulator, more lines to express the same intent.
var highValueCustomerNames = new List<string>();
foreach (var order in orders)
{
    if (order.Total > 100)
        highValueCustomerNames.Add(order.CustomerName);
}

// With LINQ (method syntax) — declarative, same result, reads as "what," not "how."
var highValueCustomerNames2 = orders
    .Where(o => o.Total > 100)
    .Select(o => o.CustomerName)
    .ToList();

// Query syntax — same operation, SQL-like readability.
var highValueCustomerNames3 =
    (from o in orders
     where o.Total > 100
     select o.CustomerName).ToList();

decimal totalRevenue = orders.Sum(o => o.Total);
bool hasOverdueOrders = orders.Any(o => o.IsOverdue);
var ordersByCustomer = orders.GroupBy(o => o.CustomerName);
```

The `Where`/`Select`/`ToList()` chain expresses exactly the same logic as the manual loop, but reads as a direct description of the transformation (“filter to high-value orders, then take their customer names”) rather than a sequence of imperative steps a reader has to mentally execute to understand the intent.
