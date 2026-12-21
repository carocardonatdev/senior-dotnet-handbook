---
title: What are tokens and the context window, and why do they matter to a developer?
level: junior
summary: Tokens are the pieces of text a model reads and writes, and you pay for each one. The context window is the maximum it can consider at once, including instructions, history, documents and the answer.
tags: [llm, tokens, context-window]
related: [ai-engineering/what-is-rag, ai-engineering/cost-and-latency]
---

A token is often a short word or part of one. The number varies by language, and the same text in Spanish usually takes more tokens than in English.

Consequences for your code:

- The model remembers nothing between calls. A chat works because you send the history each time, so every turn costs more than the previous one.
- When the window fills up, you must decide what to remove or summarise.
- More context is not always better. Irrelevant text raises the cost and can distract the model from what matters.
- Set a limit on the output, and check whether the answer ended because it was complete or because it reached the limit.

## Likely follow-up

**What does temperature do?** It controls how much the choice of each token varies. Low values give more repeatable answers, which suits extracting data. Even at zero, identical output is not guaranteed, so tests should not depend on the exact text.
