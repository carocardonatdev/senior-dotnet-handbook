---
title: How does tool calling work, and who actually runs the tool?
level: mid
summary: Your code does. The model only returns the name of a tool and its arguments as text. The application decides whether to run it, runs it and sends back the result so the model can continue.
tags: [llm, tools, agents]
related: [ai-engineering/prompt-injection, ai-engineering/workflow-or-agent]
---

The cycle is:

1. You send the question and a description of the available tools.
2. The model answers, or asks for a tool with some arguments.
3. Your code validates the arguments and permissions, and runs it.
4. You send the result, and the cycle repeats until there is an answer.

Because the arguments are generated text, treat them like any input from a user. They can be invalid, or refer to something this person may not see.

Good tools have a clear name, a description that says when to use them, few parameters and errors that help the model to correct itself.

## Example

```csharp
[Description("Gets the status of an order that belongs to the current customer.")]
async Task<string> GetOrderStatus([Description("Order number, for example 1042")] int orderId)
{
    // The customer comes from the session, never from the model
    var order = await orders.FindAsync(orderId, currentUser.CustomerId);
    return order is null ? "There is no order with that number." : $"Status: {order.Status}";
}

IChatClient client = new ChatClientBuilder(innerClient).UseFunctionInvocation().Build();

var response = await client.GetResponseAsync(
    "Where is my order 1042?",
    new ChatOptions { Tools = [AIFunctionFactory.Create(GetOrderStatus)] });
```

This uses `Microsoft.Extensions.AI`, where `UseFunctionInvocation` runs the cycle for you.

## Likely follow-up

**Which tools need confirmation from a person?** The ones that are hard to undo: paying, deleting, sending something to third parties. Show exactly what will be done, with its data, and run that and nothing else.
