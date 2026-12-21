---
title: What is a value object vs an entity?
level: mid
summary: An entity is defined by a persistent identity across changes; a value object is defined entirely by its attributes.
tags: [ddd, immutability, design-principles]
related: [oop/immutable-objects, oop/equals-and-gethashcode]
---

An **entity** has a distinct, persistent identity that stays the same across its lifetime, even as its attributes change — a `Customer` with `Id = 42` is still the same customer after changing their email address. Equality for entities is based on identity (usually an ID), not on comparing every field.

A **value object** has no identity of its own — it’s defined entirely by its attributes, and two value objects with the same attributes are considered equal (and interchangeable). Value objects are typically immutable.

```csharp
// Entity: identity matters, attributes can change
public class Customer
{
    public int Id { get; }
    public string Email { get; set; }
    public override bool Equals(object? obj) => obj is Customer c && c.Id == Id;
}

// Value object: no identity, equality is by value
public record Address(string Street, string City, string PostalCode);

var a1 = new Address("Main St 1", "Springfield", "12345");
var a2 = new Address("Main St 1", "Springfield", "12345");
Console.WriteLine(a1 == a2);   // true — same values, considered equal
```

## Where and how is this used in practice?

Domain-Driven Design leans heavily on this distinction to decide how to model each concept: an `Order` is an entity (it has a lifecycle and identity that persists as its status changes), while its shipping `Address` or line-item `Money` amounts are value objects — replacing an `Order`’s address with an identical one should be a no-op, but replacing its identity should never happen.

```csharp
public class Order   // entity
{
    public int Id { get; }
    public Address ShippingAddress { get; private set; }   // value object field

    public void UpdateShippingAddress(Address newAddress) => ShippingAddress = newAddress;
}
```

Getting this modeling choice right avoids subtle bugs: treating a value object like an entity leads to unnecessary identity tracking and awkward equality checks; treating an entity like a value object can cause two genuinely different real-world things to be silently treated as interchangeable.
