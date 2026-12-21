---
title: What is retrieval-augmented generation, and when would you use it?
level: junior
summary: RAG searches your own data for passages relevant to the question and gives them to the model along with it. Use it when answers depend on private or changing information.
tags: [rag, embeddings, llm]
related: [ai-engineering/evaluate-llm-feature]
---

A language model only knows its training data and what you send in the prompt. RAG adds a search step before generation:

1. **Prepare.** Split documents into chunks, create an embedding for each one and store them in an index.
2. **Retrieve.** Search the index for the chunks closest to the question. Combining keyword and vector search usually works better than either alone.
3. **Generate.** Send the question with those chunks, and ask for an answer based on them with citations.

It is a better fit than fine-tuning when facts change often or users have different permissions, because you update an index instead of a model.

## Likely follow-up

**The answers are wrong. Where do you look first?** At retrieval. If the right passage was not among the chunks sent, no prompt will fix the answer. Measure separately whether the passage was found and whether the model used it well.

**How do you handle permissions?** Filter in the search itself, using the identity of the user. Never retrieve everything and rely on the prompt to hide part of it.
