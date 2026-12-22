---
title: How do you work with TDD, and when do you not use it?
level: mid
summary: Write a test that fails, the minimum code to pass it, and then improve the design with the tests as protection. It works best with clear rules, and less well when you are still exploring.
tags: [tdd, unit-testing, refactoring]
related: [testing/unit-or-integration, testing/bdd-with-reqnroll, testing/mock-stub-fake]
---

1. **Red:** a small test that fails, for the reason you expect.
2. **Green:** the simplest code that passes it.
3. **Refactor:** remove duplication and improve names, without changing behaviour.

Each cycle lasts minutes. The main benefit is not having tests, but **designing from the point of view of whoever uses the code**. If a test is difficult to write, the class probably does too much or has hidden dependencies.

The step most often skipped is the third. Without it, you get code with many tests and a poor design.

**Where it helps:** business rules, calculations, validations, and reproducing a bug before fixing it.

**Where it helps less:** a prototype, visual details, or an integration that you do not understand yet. Explore first, and write the tests when you know what you want.

## Example

```csharp
[Theory]
[InlineData(99, 0)]
[InlineData(100, 10)]   // the limit: this test forces you to decide between > and >=
[InlineData(250, 25)]
public void Orders_from_100_get_ten_percent_off(decimal total, decimal expected) =>
    Assert.Equal(expected, Discount.For(total));

public static class Discount
{
    public static decimal For(decimal total) => total >= 100 ? total * 0.10m : 0;
}
```

## Likely follow-up

**Does TDD not make you slower?** At the beginning, yes. You recover it with fewer regressions and less debugging. Be honest: it depends on the type of code, and it is not equally profitable everywhere.

**The tests break with every refactoring. What is wrong?** They check how the code works and not what it achieves. Usually there are too many mocks verifying internal calls. Test through the public interface.

**Is TDD the same as having unit tests?** No. TDD is an order of work. You can have good tests written afterwards, and you can also do TDD with integration tests.

## Official documentation

- [Test-driven development with Test Explorer](https://learn.microsoft.com/visualstudio/test/quick-start-test-driven-development-with-test-explorer)
- [Unit testing best practices for .NET](https://learn.microsoft.com/dotnet/core/testing/unit-testing-best-practices)
