---
title: Check whether the brackets in a text are balanced.
level: junior
summary: Use a stack. Push every opening bracket, and when a closing one arrives, it must match the last one that was opened. At the end the stack must be empty.
tags: [stack, strings, parsing]
related: [live-coding/how-to-approach]
---

**Ask first:** Which brackets? Is there other text in between? Is an empty text valid?

The last bracket opened must be the first one closed. That order, last in and first out, is exactly what a stack gives you.

## Example

```csharp
static bool IsBalanced(string text)
{
    var expected = new Stack<char>();
    foreach (var c in text)
    {
        switch (c)
        {
            case '(': expected.Push(')'); break;
            case '[': expected.Push(']'); break;
            case '{': expected.Push('}'); break;
            case ')' or ']' or '}':
                if (!expected.TryPop(out var closing) || closing != c)
                {
                    return false;
                }

                break;
        }
    }

    return expected.Count == 0;
}

// "a(b[c])" is balanced, "(]" and "((" and ")" are not
```

Storing the **expected closing** bracket instead of the opening one makes the comparison direct.

**Cost:** O(n) time, and O(n) memory in the worst case.

## Likely follow-up

**Which cases do people forget?** A closing bracket with an empty stack, and opening brackets that are never closed. `TryPop` covers the first, and the final check covers the second.

**Return the position of the error.** Store the position together with the expected bracket, and return it when there is a mismatch or something is left.
