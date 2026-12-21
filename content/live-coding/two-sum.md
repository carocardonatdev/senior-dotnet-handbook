---
title: Given a list of numbers, find two that add up to a target.
level: junior
summary: Go through the list once and remember what you have already seen in a dictionary. For each number, check whether the one you are missing has appeared before.
tags: [dictionary, arrays]
related: [live-coding/big-o, live-coding/longest-unique-substring]
---

**Ask first:** Is there always an answer? Can I use the same element twice? Do you want the values or the positions?

The simple solution compares all pairs, which is O(n²). For each number you know exactly which one you need: `target - number`. With a dictionary, finding it is O(1).

## Example

```csharp
static (int First, int Second)? FindPair(int[] numbers, int target)
{
    var positions = new Dictionary<int, int>();
    for (var i = 0; i < numbers.Length; i++)
    {
        if (positions.TryGetValue(target - numbers[i], out var other))
        {
            return (other, i);
        }

        positions[numbers[i]] = i;
    }

    return null;
}

// FindPair([2, 7, 11, 15], 9) returns (0, 1)
// FindPair([3, 3], 6)         returns (0, 1)
// FindPair([3], 6)            returns null
```

Searching **before** adding is what avoids using the same element twice.

**Cost:** O(n) time and O(n) memory.

## Likely follow-up

**And if the list is sorted?** Use two positions, one at each end. If the sum is too small, move the left one. If it is too large, move the right one. It needs no extra memory.

**What could go wrong with very large numbers?** `target - numbers[i]` can overflow an `int`. Use `long` if the values allow it.
