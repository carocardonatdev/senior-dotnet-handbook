---
title: What is the Visitor pattern, and when is its complexity justified?
level: senior
summary: Separates an algorithm from the object structure it operates on, letting you add new operations without modifying the element classes.
tags: [design-patterns, behavioral-patterns]
related: [oop/open-closed-principle, oop/what-is-polymorphism]
---

The Visitor pattern separates an operation from the object structure it acts on: instead of adding a new method to every class in a hierarchy each time you need a new operation, you define a `Visitor` interface with one `Visit` method per element type, and each element class implements a single `Accept(visitor)` method that calls back into the right `Visit` overload. This uses **double dispatch** — the concrete element type and the concrete visitor both participate in choosing which code runs.

```csharp
public interface IShapeVisitor
{
    void Visit(Circle circle);
    void Visit(Square square);
}

public interface IShape { void Accept(IShapeVisitor visitor); }

public class Circle : IShape
{
    public double Radius;
    public void Accept(IShapeVisitor visitor) => visitor.Visit(this);
}

public class AreaVisitor : IShapeVisitor
{
    public double TotalArea;
    public void Visit(Circle circle) => TotalArea += Math.PI * circle.Radius * circle.Radius;
    public void Visit(Square square) => TotalArea += square.Side * square.Side;
}
```

Adding a new operation (e.g. `PerimeterVisitor`, `ExportVisitor`) requires no changes to `Circle` or `Square` at all — just a new visitor class.

## Where and how is this used in practice?

Visitor earns its complexity when the **set of element types is stable** but **new operations are added frequently** — the inverse of the usual OCP scenario. Compilers are the textbook example: an AST’s node types (`BinaryExpression`, `Literal`, `VariableReference`) rarely change, but new passes over that tree (type checking, optimization, code generation) are added constantly:

```csharp
public interface INodeVisitor
{
    void Visit(BinaryExpression node);
    void Visit(Literal node);
}

public class TypeCheckVisitor : INodeVisitor { /* ... */ }
public class CodeGenVisitor : INodeVisitor { /* ... */ }
```

If instead the *element types* change often and the *operations* are stable, Visitor is the wrong choice — every new element type requires updating every existing visitor, which is exactly the maintenance burden the pattern is meant to avoid. In that case, plain virtual methods on the elements (ordinary polymorphism) are the simpler, better fit.
