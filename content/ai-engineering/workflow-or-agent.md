---
title: When would you build an agent instead of a fixed workflow?
level: senior
summary: When you cannot know the steps in advance. If you can draw the process, write it as code that calls the model at specific points. It is cheaper, faster and easier to test.
tags: [agents, workflows, orchestration]
related: [ai-engineering/tool-calling, ai-engineering/evaluate-llm-feature]
---

- **Workflow:** your code decides the order. The model classifies, extracts or writes at defined points.
- **Agent:** the model decides which tool to use next, in a loop, until it reaches the goal.

Processing an invoice is a workflow: extract the data, validate the totals, find the supplier and save. Investigating why a build fails suits an agent, because each finding changes the next step.

The cost of an agent is that errors accumulate. With 95% reliability per step, ten steps in a row succeed about 60% of the time. It needs:

- limits on steps, time and money
- few tools, with minimal permissions
- a way to check its own work, such as running the tests
- a complete trace of each decision
- a point at which it hands over to a person

## Example

```text
Fixed workflow with one AI step per stage

email -> classify (model) -> route (code) -> draft reply (model) -> review (person) -> send (code)
```

## Likely follow-up

**When do several agents make sense?** When parts can be done in parallel or need separate contexts, like researching five suppliers at once. Each one adds cost and coordination, so first check that a single agent with good tools is not enough.
