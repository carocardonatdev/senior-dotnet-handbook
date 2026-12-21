---
title: Group the words that are anagrams of each other.
level: mid
summary: Give every word a key that is the same for all its anagrams, such as its letters in order, and group by it.
tags: [dictionary, strings, linq]
related: [live-coding/big-o, csharp/what-is-linq]
---

**Ask first:** Do upper and lower case matter? Accents? Does the order of the groups matter?

The core idea is to transform a comparison between pairs into a **key**. It applies to many problems: finding duplicates, joining data from two sources or counting by category.

## Example

```csharp
static List<List<string>> GroupAnagrams(IEnumerable<string> words) =>
    words
        .GroupBy(word => string.Concat(word.ToLowerInvariant().Order()))
        .Select(group => group.ToList())
        .ToList();

// ["roma", "amor", "sol", "Mora"] returns [["roma", "amor", "Mora"], ["sol"]]
```

**Cost:** with n words of length k, O(n · k log k) time because of sorting each word.

## Likely follow-up

**Can you avoid sorting?** Count the letters. If there are only 26, an array of 26 counters converted to text works as a key and gives O(n · k). For short words the difference is small, so mention it and implement it only if they ask.

**Write it without LINQ.** A `Dictionary<string, List<string>>`: look for the key, create the list if it does not exist and add the word.
