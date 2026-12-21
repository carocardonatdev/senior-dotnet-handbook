---
title: Find the length of the longest substring without repeated characters.
level: mid
summary: Keep a window without repetitions. Move the end forward one by one, and when a character repeats, jump the start to just after its previous position.
tags: [sliding-window, strings]
related: [live-coding/two-sum]
---

**Ask first:** Is upper case different from lower case? Can the text be empty?

Checking every substring is O(n²) or worse. The **sliding window** avoids starting again. If the window has no repetitions and the next character is new, the longer window is valid too.

It is useful whenever you look for a **contiguous** segment that meets a condition.

## Example

```csharp
static int LongestUnique(string text)
{
    var lastSeen = new Dictionary<char, int>();
    var start = 0;
    var longest = 0;

    for (var end = 0; end < text.Length; end++)
    {
        if (lastSeen.TryGetValue(text[end], out var previous) && previous >= start)
        {
            start = previous + 1;
        }

        lastSeen[text[end]] = end;
        longest = Math.Max(longest, end - start + 1);
    }

    return longest;
}

// "abcabcbb" gives 3, "bbbb" gives 1, "abba" gives 2, "" gives 0
```

**Cost:** O(n) time. Memory depends on the number of different characters.

## Likely follow-up

**Why is `previous >= start` necessary?** In "abba", when the last `a` arrives, its previous position is already outside the window. Without the condition, the start would move backwards and give 3. It is the classic mistake in this exercise, so use this case to check your code.
