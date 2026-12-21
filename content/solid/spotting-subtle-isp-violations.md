---
title: How would you spot a subtle ISP violation during a code review?
level: senior
summary: Look past NotImplementedException — the subtler tells are optional/nullable parameters that only matter to some callers, and mock setups in tests that stub methods the test never calls.
tags: [solid, isp, code-review]
related: [solid/interface-segregation-principle, solid/fat-interface]
---

The obvious ISP violation — a method throwing `NotSupportedException` — is easy to catch. Subtler violations require reading a bit deeper:

- **Test setups that mock methods the test never exercises.** If unit-testing `ClassA` against `IService` requires configuring a mock for `IService.MethodX`, `MethodY`, and `MethodZ`, but the test only ever calls `MethodX`, that’s ISP leaking into test friction — `ClassA` is coupled to an interface broader than what it uses.
- **Optional or nullable parameters that only some callers ever populate.** A method taking a `bool? sendNotification = null` that only matters to one specific caller is often a sign the interface bundled two different use cases into one method signature instead of splitting them.
- **Consumers that reference an interface but only ever call one or two of its many members** across the whole codebase. Grep for actual call sites of each method on a wide interface — if a method has exactly one caller, ask whether it belongs on a narrower, purpose-specific interface instead.
- **A parameter object or DTO passed into an interface method where most fields are ignored by most implementations** — same root cause as a fat interface, just shifted from methods to a shared data shape.
- **New methods added to a widely-implemented interface for the benefit of exactly one implementer**, forcing every other implementer to add a no-op or default implementation.

## Where and how is this used in practice?

```csharp
public interface INotificationService
{
    void SendEmail(string to, string body);
    void SendSms(string to, string body);           // added for ONE caller
    void SendPushNotification(string userId, string body); // added for ONE OTHER caller
}

// Every consumer is coupled to all three, even though each only ever uses one:
public class OrderConfirmationSender
{
    private readonly INotificationService _notifications;
    public OrderConfirmationSender(INotificationService notifications) => _notifications = notifications;
    public void Send(Order order) => _notifications.SendEmail(order.CustomerEmail, "Order confirmed.");
}
```

In review, the tell is in `OrderConfirmationSender`’s unit test: mocking `INotificationService` requires setting up `SendSms` and `SendPushNotification` even though the test never asserts anything about them. That test friction is the subtle signal — the fix is splitting into `IEmailNotifier`, `ISmsNotifier`, `IPushNotifier`, so `OrderConfirmationSender` depends (and its test mocks) only `IEmailNotifier`.
