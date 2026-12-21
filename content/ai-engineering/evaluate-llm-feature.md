---
title: How do you test a feature whose output changes on every run?
level: senior
summary: Build a set of representative cases with clear pass criteria, run it on every prompt or model change, and compare pass rates instead of exact text.
tags: [evaluation, testing, llm]
related: [ai-engineering/what-is-rag, testing/unit-or-integration]
---

Asserting on exact text does not work, but the output can still be judged. Separate the parts:

- **Deterministic code** around the model, such as parsing, permissions and tools, gets normal unit tests with a fake model client.
- **Checks in code** cover what has a right answer: valid JSON, the correct category, a citation that exists.
- **A model as judge** covers qualities such as tone or completeness. It needs a specific rubric, and its verdicts should be compared with human ones before you trust it.

Real failures are the best source of cases. Each one reported by a user should enter the set, so the same mistake cannot return unnoticed.

## Example

```csharp
var passed = 0;
foreach (var testCase in cases)
{
    var category = await classifier.ClassifyAsync(testCase.Text, cancellationToken);
    if (category == testCase.ExpectedCategory)
    {
        passed++;
    }
}

var passRate = (double)passed / cases.Count;
Assert.True(passRate >= 0.95, $"Pass rate fell to {passRate:P0}");
```

## Likely follow-up

**What do you monitor after release?** Cost and latency per request, the rate of invalid outputs and user signals such as corrections or retries. Keep the prompt version and model name with each trace so that a change in quality can be tied to its cause.
