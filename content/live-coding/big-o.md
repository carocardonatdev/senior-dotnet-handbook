---
title: How do you estimate the complexity of your solution?
level: junior
summary: Count how the work grows with the input. One pass is O(n), a loop inside another is O(n²), and halving the data each time is O(log n). Say both the time and the extra memory.
tags: [complexity, collections, performance]
related: [live-coding/two-sum, csharp/when-to-use-dictionary]
---

| Operation in .NET | Cost |
| --- | --- |
| `list[i]`, `array[i]` | O(1) |
| `List.Add` | O(1) on average |
| `List.Contains`, `List.Insert(0, x)` | O(n) |
| `Dictionary` and `HashSet` lookup | O(1) on average |
| `Sort`, `OrderBy` | O(n log n) |
| `SortedDictionary` lookup | O(log n) |
| `BinarySearch` on sorted data | O(log n) |

The most frequent hidden cost is calling `Contains` on a list inside a loop. It looks like one loop and is O(n²).

## Example

```csharp
// O(n * m): the inner search goes through the whole list
static List<int> CommonSlow(List<int> a, List<int> b) =>
    a.Where(x => b.Contains(x)).ToList();

// O(n + m): one pass to build the set, one to search
static List<int> Common(List<int> a, List<int> b)
{
    var lookup = b.ToHashSet();
    return a.Where(lookup.Contains).ToList();
}
```

## Likely follow-up

**Is the solution with better complexity always faster?** Not with small inputs. For 20 elements, going through an array can beat a dictionary. Complexity describes growth, so measure if the size is small and the code is critical.
