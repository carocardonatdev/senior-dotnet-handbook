---
title: How do you avoid tying a .NET application to one AI provider?
level: mid
summary: Depend on an abstraction such as IChatClient from Microsoft.Extensions.AI and add logging, caching or limits around it. The code becomes portable, but prompts still need to be tested again for each model.
tags: [llm, dotnet, microsoft-extensions-ai]
related: [ai-engineering/tool-calling, solid/dip-in-layered-architecture]
---

`IChatClient` represents a conversation with a model, and different providers implement it. Your services receive the interface, and the choice is made at the composition root. It also makes unit tests simple, since you can use a fake client.

It works like middleware. Each layer adds something without the rest knowing about it: telemetry, a cache, tool calls.

What the abstraction does not solve is behaviour. Another model interprets the same prompt differently. To change provider with confidence you need a set of evaluation cases, not only an interface.

## Example

```csharp
builder.Services.AddChatClient(services => CreateProviderClient(services))
    .UseDistributedCache()
    .UseOpenTelemetry();

public sealed class TicketSummarizer(IChatClient chat)
{
    public async Task<string> SummarizeAsync(string ticket, CancellationToken cancellationToken)
    {
        var response = await chat.GetResponseAsync(
        [
            new ChatMessage(ChatRole.System, "Summarise the support ticket in two sentences."),
            new ChatMessage(ChatRole.User, ticket)
        ], cancellationToken: cancellationToken);

        return response.Text;
    }
}
```

## Likely follow-up

**When does this abstraction get in the way?** When a specific feature of a provider is the reason you chose it. Use its SDK there, behind an interface of your own with the language of your domain, such as `ITicketSummarizer`.
