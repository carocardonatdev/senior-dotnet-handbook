---
title: What is the difference between First, FirstOrDefault, Single, and SingleOrDefault?
level: junior
summary: First/Single throw if no match is found; FirstOrDefault/SingleOrDefault return the type's default (often null) instead. First accepts any number of matches and takes the first one; Single demands EXACTLY one match and throws if there are two or more.
tags: [csharp, linq]
related: [csharp/where-vs-any-vs-all]
---

These four LINQ methods retrieve a single element from a sequence, but they differ along two independent axes: **what happens when nothing matches**, and **how many matches are allowed**.

|  | Zero matches | Exactly one match | Two+ matches |
| --- | --- | --- | --- |
| `First()` | throws `InvalidOperationException` | returns it | returns the **first** one |
| `FirstOrDefault()` | returns `default` (often `null`) | returns it | returns the **first** one |
| `Single()` | throws `InvalidOperationException` | returns it | **throws** `InvalidOperationException` |
| `SingleOrDefault()` | returns `default` | returns it | **throws** `InvalidOperationException` |

The key distinction: **`First`/`FirstOrDefault` tolerate multiple matches** and silently take the first one in sequence order — appropriate when “more than one could exist, and any one is fine, or order determines which one matters.” **`Single`/`SingleOrDefault` actively enforce uniqueness** — they throw if more than one match exists, which is exactly the right behavior when finding more than one should be treated as a bug (e.g. querying by a value that’s supposed to be unique, like a primary key).

## Where and how is this used in practice?

```csharp
List<Customer> customers = GetCustomers();

// First — order matters, multiple matches are expected and fine, take the first.
Customer firstActive = customers.First(c => c.IsActive); // Throws if NONE are active.

// FirstOrDefault — same, but tolerates zero matches by returning null instead of throwing.
Customer? maybeActive = customers.FirstOrDefault(c => c.IsActive); // null if none are active.

// Single — asserts EXACTLY one match; a lookup by something that's SUPPOSED to be unique.
Customer byId = customers.Single(c => c.Id == "cust-42"); // Throws if 0 OR 2+ match — both are bugs.

// SingleOrDefault — same uniqueness guarantee, but tolerates zero matches gracefully.
Customer? maybeById = customers.SingleOrDefault(c => c.Id == "cust-42"); // null if not found;
                                                                          // still THROWS if somehow 2+ exist.
```

Using `Single`/`SingleOrDefault` when querying by a supposedly-unique key (an ID, an email address expected to be unique) is a deliberate defensive choice: if a data-integrity bug ever produces two customers with the same ID, `Single` surfaces that as a loud, immediate exception right at the query site — where `First` would silently paper over the bug by quietly returning whichever matched first, hiding a real problem.
