---
title: How do you compare two options in English like a senior engineer?
level: mid
summary: Give your answer first, then the reason, then the cost. Phrases for contrast and condition do most of the work.
tags: [trade-offs, comparison, connectors]
related: [behavioral/technical-decision, interview-english/describing-an-architecture]
---

A pattern that always works:

> **I would choose** Service Bus, **because** we can't lose messages. **The downside is** that it's more expensive. **If** we only needed notifications, **I would** use Event Grid.

**Phrases by function**

| Function | Phrases |
| --- | --- |
| Give an opinion | I'd go with... / I'd lean towards... |
| Give the reason | mainly because... / the main reason is... |
| Contrast | on the other hand... / whereas... / however... |
| Admit a cost | the downside is... / the price we pay is... |
| Put a condition | it depends on... / as long as... / unless... |
| Dismiss something | it's not worth it / it would be overkill |

*Overkill* means "matar moscas a cañonazos". *As long as* means "siempre y cuando".

**It depends** is a good beginning and a bad ending. Continue with what it depends on, and what you would choose in each case.

## Practice

Use the pattern for these pairs, with 30 seconds for each: SQL or NoSQL, monolith or microservices, REST or messaging, EF Core or Dapper.

## Likely follow-up

**Grammar: "I will choose" or "I would choose"?** Use *would* for a hypothetical situation, which is what interview questions normally are: "If traffic **grew** ten times, I **would add** a cache". The past form goes after *if*, and *would* goes in the other part.
