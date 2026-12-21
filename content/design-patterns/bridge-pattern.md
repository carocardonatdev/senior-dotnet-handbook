---
title: What is the Bridge pattern?
level: mid
summary: Bridge splits a class hierarchy into two independent hierarchies — an abstraction and an implementation — connected by composition, so either side can vary and be extended without touching the other.
tags: [design-patterns, structural, bridge]
related: [design-patterns/composite-pattern, design-patterns/adapter-pattern]
---

Bridge is a **structural pattern** that decouples an abstraction from its implementation so the two can vary independently, by replacing inheritance between them with **composition**. It’s aimed at a specific failure mode: when a class hierarchy has two independent dimensions of variation (say, “what kind of shape” and “what kind of rendering engine”), modeling both with a single inheritance tree produces a combinatorial explosion of subclasses — `VectorCircle`, `RasterCircle`, `VectorSquare`, `RasterSquare`, and so on, one class per combination.

Bridge splits this into two separate hierarchies:

- The **abstraction** hierarchy (`Shape`, `Circle`, `Square`) — the high-level concept, holding a reference to an implementation object.
- The **implementation** hierarchy (`IRenderer`, `VectorRenderer`, `RasterRenderer`) — the low-level mechanics, invoked by the abstraction via composition, not inheritance.

Adding a new shape means one new class in the abstraction hierarchy; adding a new renderer means one new class in the implementation hierarchy — the two dimensions no longer multiply against each other.

## Where and how is this used in practice?

```csharp
// Implementation hierarchy — HOW rendering actually happens.
public interface IRenderer
{
    void RenderCircle(float radius);
}
public class VectorRenderer : IRenderer
{
    public void RenderCircle(float radius) => Console.WriteLine($"Drawing vector circle r={radius}");
}
public class RasterRenderer : IRenderer
{
    public void RenderCircle(float radius) => Console.WriteLine($"Drawing raster circle r={radius}");
}

// Abstraction hierarchy — WHAT is being drawn — holds a renderer via composition (the "bridge").
public abstract class Shape
{
    protected readonly IRenderer Renderer;
    protected Shape(IRenderer renderer) => Renderer = renderer;
    public abstract void Draw();
}
public class Circle : Shape
{
    private readonly float _radius;
    public Circle(IRenderer renderer, float radius) : base(renderer) => _radius = radius;
    public override void Draw() => Renderer.RenderCircle(_radius);
}

// Any shape can be combined with any renderer — no VectorCircle/RasterCircle subclass needed.
var vectorCircle = new Circle(new VectorRenderer(), 5);
var rasterCircle = new Circle(new RasterRenderer(), 5);
```

Adding a `Square` shape or a `GpuRenderer` implementation each requires exactly one new class — neither addition multiplies against the other, which is the practical payoff Bridge provides over a single combined inheritance hierarchy.
