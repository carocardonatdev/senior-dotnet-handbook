---
title: Given a list of time ranges, merge the ones that overlap.
level: mid
summary: Sort them by start. Then go through them once and compare each with the last merged range: extend it if they touch, or begin a new one.
tags: [sorting, intervals]
related: [live-coding/how-to-approach, system-design/booking-system]
---

**Ask first:** Are they sorted? Do 9-10 and 10-11 count as overlapping? Can I modify the input?

Without sorting you would compare all with all. Once they are sorted by start, a range can only overlap the last one in the result.

## Example

```csharp
public readonly record struct Range(int Start, int End);

static List<Range> Merge(IEnumerable<Range> ranges)
{
    var merged = new List<Range>();
    foreach (var range in ranges.OrderBy(r => r.Start))
    {
        if (merged.Count > 0 && range.Start <= merged[^1].End)
        {
            var last = merged[^1];
            merged[^1] = last with { End = Math.Max(last.End, range.End) };
        }
        else
        {
            merged.Add(range);
        }
    }

    return merged;
}

// (1,4) (2,3) (6,8) (8,9) returns (1,4) (6,9)
```

`Math.Max` handles a range completely inside another, as (2,3) inside (1,4).

**Cost:** O(n log n) because of the sorting.

## Likely follow-up

**How would you find the free time between meetings?** Merge first. The gaps between consecutive merged ranges are the free time.

**How many rooms are needed at the same time?** Put all the starts and ends in order, add one at each start and subtract one at each end. The highest value is the answer.
