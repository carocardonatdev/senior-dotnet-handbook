---
title: What is an abstract class, and when to use it instead of an interface?
level: mid
summary: An abstract class can share both contract and implementation; an interface is a pure contract with (traditionally) no shared state or code.
tags: [interfaces, inheritance, abstraction]
related: [oop/what-is-an-interface]
---

An abstract class is a class that can’t be instantiated directly and may mix fully implemented members with `abstract` members that derived classes must implement. Unlike an interface, it can hold state (fields), provide default behavior, and define constructors — but a class can only inherit from **one** abstract (or any) base class, while it can implement **many** interfaces.

```csharp
public abstract class Shape
{
    public string Name { get; set; }              // shared state
    public void PrintName() => Console.WriteLine(Name);  // shared implementation
    public abstract double Area();                 // must be implemented by subclasses
}

public class Circle : Shape
{
    public double Radius { get; set; }
    public override double Area() => Math.PI * Radius * Radius;
}
```

Choose an **abstract class** when types share both a contract and meaningful common implementation (and a genuine “is-a” hierarchy exists). Choose an **interface** when you only need to declare a capability that unrelated types can implement — especially if a type might need to satisfy several such capabilities at once.

## Where and how is this used in practice?

A common combination: an abstract base class provides shared plumbing, while interfaces declare cross-cutting capabilities a subclass may or may not have.

```csharp
public abstract class RepositoryBase<T>
{
    protected DbContext Context { get; }
    protected RepositoryBase(DbContext context) => Context = context;
    public abstract Task<T> GetByIdAsync(int id);
}

public interface IAuditable
{
    DateTime LastModified { get; }
}

public class OrderRepository : RepositoryBase<Order>, IAuditable
{
    public DateTime LastModified { get; private set; }
    public override Task<Order> GetByIdAsync(int id) => /* ... */ null!;
}
```

`RepositoryBase<T>` gives every repository shared connection-handling logic (one hierarchy), while `IAuditable` is a capability that only some repositories opt into — a relationship an abstract class alone couldn’t express, since `OrderRepository` already used its one base class slot.
