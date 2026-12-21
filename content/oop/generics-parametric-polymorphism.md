---
title: What is parametric polymorphism (generics)?
level: mid
summary: Writing code that operates uniformly over any type, with the specific type supplied as a parameter, without losing type safety.
tags: [polymorphism, generics]
related: [oop/what-is-polymorphism]
---

Parametric polymorphism — generics in C#, Java, and similar languages — lets you write a class or method that works with a type parameter instead of a concrete type, so the same code operates correctly over many different types while the compiler still enforces type safety at each use site.

```csharp
public class Stack<T>
{
    private readonly List<T> _items = new();
    public void Push(T item) => _items.Add(item);
    public T Pop()
    {
        var item = _items[^1];
        _items.RemoveAt(_items.Count - 1);
        return item;
    }
}

var intStack = new Stack<int>();
var stringStack = new Stack<string>();
```

This differs from subtype polymorphism (inheritance/interfaces): there, different types share a common base and provide different behavior; here, the *same* code and the *same* behavior work across unrelated types, with `T` filled in at compile time — no boxing, no casting, and full compile-time type checking.

## Where and how is this used in practice?

Generic repositories and collections are the most common real-world use — one implementation covers every entity type instead of duplicating the same CRUD logic per type:

```csharp
public interface IRepository<T> where T : class
{
    Task<T> GetByIdAsync(int id);
    Task AddAsync(T entity);
}

public class Repository<T> : IRepository<T> where T : class
{
    public Task<T> GetByIdAsync(int id) => /* ... */ null!;
    public Task AddAsync(T entity) => /* ... */ Task.CompletedTask;
}

IRepository<Order> orders = new Repository<Order>();
IRepository<Customer> customers = new Repository<Customer>();
```

Without generics, this would mean either an `OrderRepository` and `CustomerRepository` with duplicated logic, or a single repository working on `object` and losing all compile-time type safety — generics give the reuse of the first option with the safety of neither.
