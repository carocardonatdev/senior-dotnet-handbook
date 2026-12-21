---
title: What is the Law of Demeter, and how is it commonly violated?
level: senior
summary: "'Only talk to your immediate friends' — avoid reaching through a chain of objects to call a method on something several hops away."
tags: [coupling, design-principles]
related: [oop/coupling-and-cohesion, oop/encapsulation-vs-abstraction]
---

The Law of Demeter (“principle of least knowledge”) says a method should only call methods on: the object itself, its own fields, objects passed as parameters, or objects it creates directly — not on objects returned by any of those. Informally: “only talk to your immediate friends, not to strangers reached through a friend.” The most common violation is a long chain of property/method access, sometimes called a “train wreck”:

```csharp
// Violation: reaches through Order -> Customer -> Address -> City
var city = order.Customer.Address.City;
```

This couples the calling code to the entire internal structure of `Order`, `Customer`, and `Address` simultaneously — if `Address` is later refactored (say, `City` moves into a `PostalInfo` sub-object), every caller with a chain like this one breaks, even though those callers only ever cared about a city name.

## Where and how is this used in practice?

The fix is to add a method on the immediate collaborator that hides the traversal, so callers ask for what they need instead of navigating to it themselves:

```csharp
public class Order
{
    private Customer _customer;
    public string GetShippingCity() => _customer.GetCity();   // Order asks Customer, not the caller
}

public class Customer
{
    private Address _address;
    public string GetCity() => _address.City;
}

var city = order.GetShippingCity();   // caller only talks to Order
```

Now a refactor inside `Address` only requires updating `Customer.GetCity()` — every caller of `Order.GetShippingCity()` is unaffected. This is also why “tell, don’t ask” is often mentioned alongside the Law of Demeter: instead of reaching into an object’s internals to read data and act on it externally, tell the object what you want done and let it coordinate its own collaborators.
