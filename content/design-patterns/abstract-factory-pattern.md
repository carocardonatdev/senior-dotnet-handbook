---
title: What is the Abstract Factory pattern, and how does it differ from Factory Method?
level: mid
summary: Abstract Factory produces an entire family of related objects that are guaranteed to work together, while Factory Method produces one product via one overridable creation method.
tags: [design-patterns, creational, abstract-factory]
related: [design-patterns/factory-method-pattern, design-patterns/prototype-pattern]
---

Abstract Factory is a **creational pattern** that provides an interface for creating **families of related objects** without specifying their concrete classes. Where Factory Method centers on one method producing one kind of product, Abstract Factory centers on one interface with several creation methods, each producing a different but *related* product — and a concrete factory implementation guarantees that everything it produces belongs to the same consistent family.

The distinction in practice:

- **Factory Method**: one creation method, one product hierarchy. “Give me a notification sender” — you get back one `INotifier`.
- **Abstract Factory**: several creation methods on one interface, one product *family* per concrete factory. “Give me a UI toolkit” — you get back a button, a checkbox, and a text field that are all guaranteed to be visually and behaviorally consistent with each other (all “Dark theme” or all “Light theme”), because one concrete factory produced all of them.

Abstract Factory is often implemented internally *using* several Factory Methods — one per product type on the family — so the two patterns frequently appear together rather than as alternatives.

## Where and how is this used in practice?

```csharp
public interface IButton { void Render(); }
public interface ICheckbox { void Render(); }

// One interface, multiple related creation methods — a FAMILY of products.
public interface IUiFactory
{
    IButton CreateButton();
    ICheckbox CreateCheckbox();
}

public class DarkThemeFactory : IUiFactory
{
    public IButton CreateButton() => new DarkButton();
    public ICheckbox CreateCheckbox() => new DarkCheckbox();
}

public class LightThemeFactory : IUiFactory
{
    public IButton CreateButton() => new LightButton();
    public ICheckbox CreateCheckbox() => new LightCheckbox();
}

// Calling code depends only on IUiFactory — swapping factories swaps the ENTIRE family
// at once, guaranteeing a button and checkbox are never mismatched (dark button, light checkbox).
public class SettingsScreen
{
    public SettingsScreen(IUiFactory factory)
    {
        var button = factory.CreateButton();
        var checkbox = factory.CreateCheckbox();
    }
}
```

The guarantee Abstract Factory provides — that `CreateButton()` and `CreateCheckbox()` called on the *same* factory instance always produce a matched, compatible pair — is exactly what a single, unrelated Factory Method per product type can’t offer, since nothing would enforce that both factories were configured for the same theme.
