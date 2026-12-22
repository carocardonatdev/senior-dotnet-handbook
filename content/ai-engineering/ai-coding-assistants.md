---
title: How do you use an AI coding assistant without lowering the quality of the code?
level: mid
summary: Give it context and a way to check itself, ask for small changes and review the result as if it came from a new colleague. You are responsible for what you merge, whoever wrote it.
tags: [ai, github-copilot, claude-code, code-review, productivity]
related: [behavioral/how-you-use-ai, ai-engineering/prompt-injection, testing/test-driven-development]
---

**Before:** write the rules of the repository in a file that the tool reads, such as `.github/copilot-instructions.md` or `CLAUDE.md`. Include the architecture, the conventions and the commands to build and test.

**During:** ask for a plan first in large changes. Keep each change small enough to review. Give it a test that must pass, since a tool that can check its work corrects many of its own mistakes.

**After**, review what usually fails:

| Look for | Example |
| --- | --- |
| Invented or outdated APIs | A method that does not exist in your version |
| Correct-looking logic at the limits | `>` in place of `>=` |
| Security | SQL built with text, an endpoint without authorisation |
| Unknown packages | A name that does not exist, or that someone has registered with bad intentions |
| Tests that prove nothing | They repeat the implementation, or were changed to pass |
| Too much code | An abstraction that nobody asked for |

**What does not go in the prompt:** secrets, customer data and whatever your company does not allow.

## Example

```markdown
# .github/copilot-instructions.md
- .NET 10, nullable enabled, warnings are errors.
- The Domain project references nothing. EF Core stays in Infrastructure.
- Every async method receives and passes on a CancellationToken.
- Do not add packages without asking.
- Before finishing: `dotnet build` and `dotnet test`.
```

## Likely follow-up

**How do you know if it makes the team more productive?** Not by lines of code or accepted suggestions. Look at the time from the start to production, the defects and the time spent on reviews. If reviews grow, you have only moved the work.

**The assistant can execute commands. What worries you?** That it follows instructions hidden in a file or a web page, or that it deletes something. Give it minimum permissions, no production credentials, and confirm actions that cannot be undone.

**A junior developer submits code that they cannot explain. What do you do?** I do not approve it yet. We go through it together, because whoever merges it will have to maintain it.

## Official documentation

- [GitHub Copilot: custom instructions](https://docs.github.com/copilot/customizing-copilot/adding-repository-custom-instructions-for-github-copilot)
- [Copilot agent mode in Visual Studio](https://learn.microsoft.com/visualstudio/ide/copilot-agent-mode)
- [Claude Code documentation](https://code.claude.com/docs)
