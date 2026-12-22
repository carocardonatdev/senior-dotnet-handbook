---
title: What is BDD, and which tool would you use in .NET today?
level: mid
summary: It is agreeing on the behaviour with the business through concrete examples, before writing code. In .NET the current tool is Reqnroll. SpecFlow reached the end of its life in December 2024.
tags: [bdd, gherkin, reqnroll, specflow, karate]
related: [testing/test-driven-development, testing/api-integration-tests, testing/contract-testing]
---

The valuable part is the **conversation** between business, development and QA. The examples that result are written in Gherkin, and can be automated.

| Tool | For | Notes |
| --- | --- | --- |
| **Reqnroll** | .NET | Continues from SpecFlow, by its original creator |
| SpecFlow | .NET | Retired on 31 December 2024 |
| Cucumber | Java, JavaScript, Ruby and others | The origin of Gherkin |
| Karate | Testing APIs | Runs on Java, and its steps are already written |

If the job description mentions SpecFlow, show that you know it and mention Reqnroll. The knowledge is the same, and migration is mostly changing packages and namespaces.

## Example

```gherkin
Feature: Free shipping

  Scenario: The order reaches the minimum
    Given a basket worth 120 dollars
    When the customer confirms the order
    Then the shipping cost is 0 dollars
```

```csharp
[Binding]
public sealed class ShippingSteps
{
    private Basket _basket = null!;
    private Order _order = null!;

    [Given("a basket worth {int} dollars")]
    public void GivenABasket(int total) => _basket = Basket.WithTotal(total);

    [When("the customer confirms the order")]
    public void WhenConfirmed() => _order = _basket.Confirm();

    [Then("the shipping cost is {int} dollars")]
    public void ThenShippingIs(int expected) => Assert.Equal(expected, _order.ShippingCost);
}
```

## Likely follow-up

**What is a badly written scenario?** One that describes clicks: "press the blue button, write in the field". It breaks with any change in the screen, and says nothing about the rule. Describe the intention.

**When is Gherkin not worth it?** When only developers read it. You maintain an additional layer of text without the conversation that justifies it. Use normal tests with good names.

**How is it different from TDD?** TDD guides the design of the code, in cycles of minutes. BDD defines which behaviour is needed, with the business. They combine well: a scenario on the outside, and several TDD cycles on the inside.

## Official documentation

- [Reqnroll: quickstart](https://docs.reqnroll.net/latest/quickstart/index.html)
- [Migrating from SpecFlow to Reqnroll](https://docs.reqnroll.net/latest/guides/migrating-from-specflow.html)
- [Gherkin reference](https://cucumber.io/docs/gherkin/reference/)
- [Karate](https://karatelabs.github.io/karate/)
