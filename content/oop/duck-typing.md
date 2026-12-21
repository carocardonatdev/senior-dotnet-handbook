---
title: What is duck typing, and how does it relate to polymorphism?
level: mid
summary: Treating an object as usable based on the methods/properties it has, rather than its declared type or inheritance chain.
tags: [polymorphism, language-design]
related: [oop/what-is-polymorphism]
---

Duck typing (“if it walks like a duck and quacks like a duck, it’s a duck”) is a style of polymorphism where an object’s suitability for an operation is determined by whether it has the right members, not by what interface it declares or what class it inherits from. It’s the default model in dynamically typed languages like Python or JavaScript:

```python
def make_it_speak(animal):
    animal.speak()   # works on any object with a speak() method, whatever its type

class Dog:
    def speak(self): print("Woof")

class Robot:
    def speak(self): print("Beep")

make_it_speak(Dog())
make_it_speak(Robot())   # no shared base type or interface needed
```

This contrasts with the polymorphism used in statically-typed OOP languages like C#, where a type must explicitly declare that it implements an interface (or extends a base class) before it’s considered compatible — the compiler checks the relationship exists, rather than checking members match at call time.

## Where and how is this used in practice?

C# doesn’t support duck typing for general polymorphism, but it does in a couple of specific, compiler-recognized spots — most notably `foreach`, which works on any type that has a `GetEnumerator()` method with the right shape, even without implementing `IEnumerable`:

```csharp
public class NumberRange
{
    public IEnumerator<int> GetEnumerator()
    {
        for (int i = 1; i <= 5; i++) yield return i;
    }
}

foreach (var n in new NumberRange())   // works via duck typing, no IEnumerable implemented
    Console.WriteLine(n);
```

The trade-off duck typing makes explicit: dynamic languages gain flexibility (any object with the right shape works, no interface plumbing needed) at the cost of catching mismatches only at runtime, whereas C#‘s interface-based polymorphism catches a missing capability at compile time.
