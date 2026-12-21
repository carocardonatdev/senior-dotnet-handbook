---
title: Is 80% code coverage a good goal?
level: mid
summary: Coverage tells you what is not tested, not whether the tests are good. It is useful to find gaps in important code. As a target it encourages tests that execute lines without checking anything.
tags: [coverage, quality, ci]
related: [testing/unit-or-integration]
---

A test without assertions raises coverage. So does testing getters while the discount calculation stays uncovered.

Better uses:

- Look at the uncovered branches in the code that would hurt the most if it failed.
- Check the coverage of **changed** code in each pull request, instead of a global number.
- Watch the trend rather than the absolute value.

**Mutation testing** answers the real question. A tool such as Stryker.NET introduces small changes, like `>` for `>=`, and checks whether any test fails. If none does, that code is covered but not verified. It is slow, so apply it to critical modules.

## Likely follow-up

**Your manager wants 90% everywhere. What do you say?** Ask what worry is behind the number, which is usually defects in production. Propose something that addresses it: strong coverage of critical paths, a test for every bug fixed and tracking of how many defects escape. Generated code and simple mappings do not deserve the same effort.
