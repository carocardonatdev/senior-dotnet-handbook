---
title: How should you approach a live coding exercise?
level: junior
summary: Understand first, agree on examples, write the simplest solution that works and then improve it. The interviewer evaluates how you work at least as much as the result.
tags: [method, communication, interview]
related: [interview-english/thinking-aloud, live-coding/big-o]
---

Reserve your time, for example in 45 minutes:

1. **Clarify (5 min).** Sizes, empty input, duplicates, what to return when there is no answer.
2. **Examples (3 min).** Write one normal case and one difficult case. They will be your tests.
3. **Plan (5 min).** Explain the simple solution and its cost. Ask whether they want you to continue with it.
4. **Write (20 min).** Clear names and small functions.
5. **Check (7 min).** Go through your example line by line. Fix what you find before they mention it.
6. **Improve (5 min).** Talk about complexity, tests and what you would change in production.

What makes a bad impression:

- Starting to write without asking anything.
- Silence for several minutes.
- Defending a solution when they give you a hint. A hint is help, so use it.

## Likely follow-up

**Can you use LINQ?** Usually yes, and in .NET it shows fluency. Be ready to write the same thing with a loop, and to say how many times it goes through the collection.

**You did not finish. Have you failed?** Not necessarily. Leave something that works for the simple case, and explain clearly what is missing and how you would do it.
