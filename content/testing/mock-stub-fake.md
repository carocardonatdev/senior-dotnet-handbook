---
title: What is the difference between a stub, a mock and a fake?
level: junior
summary: A stub returns prepared answers. A mock also checks that it was called as expected. A fake is a simple working implementation, such as a repository that keeps its data in memory.
tags: [unit-tests, mocks, test-doubles]
related: [testing/unit-or-integration]
---

The practical difference is what the test verifies:

- With a **stub** you check the **result**: given this price, the total is this.
- With a **mock** you check the **interaction**: an email was sent.

Prefer checking results. A test full of verified calls describes how the code works inside, so it fails when you refactor even if the behaviour is the same. Reserve mocks for effects that leave the system, where the call is the result.

## Example

```csharp
public sealed class FakeEmailSender : IEmailSender
{
    public List<string> SentTo { get; } = [];

    public Task SendAsync(string to, string body, CancellationToken cancellationToken)
    {
        SentTo.Add(to);
        return Task.CompletedTask;
    }
}

[Fact]
public async Task Placing_an_order_notifies_the_customer()
{
    var email = new FakeEmailSender();
    await new OrderService(email).PlaceAsync(new Order("ana@example.com"), CancellationToken.None);

    Assert.Equal(["ana@example.com"], email.SentTo);
}
```

## Likely follow-up

**Would you mock `HttpClient`?** Not directly, since its methods are not designed for it. Give it a test `HttpMessageHandler`, or put a small interface of your own around the external service and use a fake of that.
