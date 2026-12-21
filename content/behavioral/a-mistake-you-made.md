---
title: Tell me about a mistake you made.
level: mid
summary: Choose a real mistake with consequences, say clearly that it was yours, and spend most of the answer on how you fixed it and what you changed so that it could not happen again.
tags: [ownership, learning, failure]
related: [behavioral/star-method, behavioral/production-incident-story]
---

**What they want to know:** do you take responsibility, or do you look for someone to blame?

A good choice is a technical decision that seemed reasonable and went wrong. A typo is too small. Something careless with customer data, without a strong change afterwards, is too much.

For a senior role, the last part must go beyond you. "I'm more careful now" is weak. A test, an alert or a change of process protects everybody.

## Example

> I ran a migration that added an index to a large table during working hours. I had tested it, but with a small copy of the data. It blocked orders for eight minutes.
>
> I cancelled it, told support what had happened and wrote the review myself. The next week I added a check to our pipeline that measures migrations against a copy of realistic size. It has stopped three risky changes since then.

## Likely follow-up

**How did your manager react?** They are checking whether you told people early. The best answer is that they heard it from you, with a plan, before anyone else mentioned it.
