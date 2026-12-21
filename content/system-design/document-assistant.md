---
title: Design an assistant that answers questions about a company's internal documents.
level: senior
summary: Separate the preparation of the documents from answering. Apply each user's permissions in the search, always show the sources and measure quality with a set of real questions from the first day.
tags: [rag, llm, search]
related: [ai-engineering/what-is-rag, ai-engineering/prompt-injection]
---

**Requirements to clarify:** number of documents and how often they change, who can see each one, what happens if an answer is wrong.

**Preparation, in the background**

1. Detect new, changed and **deleted** documents.
2. Extract the text and divide it by sections, keeping the title and the permissions.
3. Create the embeddings and update the index.

**Answering**

1. Rewrite the question using the conversation, if it needs context.
2. Search by keywords and by meaning, **filtered by the groups of the user**.
3. Reorder the results and keep the best few.
4. Ask the model for an answer with quotes from those passages, or to say that it did not find it.
5. Show the answer as it is generated, with links to the documents.

**Decisions that matter**

- **Permissions in the search,** not in the prompt. The model cannot reveal what it never received.
- **"I don't know" is a valid answer.** If the search finds nothing relevant, do not call the model.
- **Documents are untrusted content.** One could contain instructions, so the assistant should not have tools that send or delete.

## Example

```text
documents -> queue -> extract -> divide -> embeddings -> search index
question  -> search (keywords + vectors + permissions) -> rerank -> model -> answer + sources
```

## Likely follow-up

**How do you know if it works?** With 50 to 100 real questions and their expected documents. Measure two things separately: whether the search found the right passage, and whether the answer is faithful to it. Run it on every change.

**Someone loses access to a document. When does it stop appearing?** Store the groups in the index and compare them with the user's current groups in each search. If the change is in the document itself, it depends on how quickly you update the index, so agree on a maximum delay.
