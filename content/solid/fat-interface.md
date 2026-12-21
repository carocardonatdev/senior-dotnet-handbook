---
title: What is a "fat interface"?
level: junior
summary: An interface with too many unrelated members, forcing implementers to support methods they don't need — the specific problem ISP addresses.
tags: [solid, isp]
related: [solid/interface-segregation-principle]
---

A “fat interface” (also called a “bloated” or “god” interface) is an interface with too many members covering multiple, only loosely related responsibilities. It grows over time as new methods are tacked on for whichever feature needed them, until implementing it means supporting capabilities that have nothing to do with each other.

The practical symptom is implementers with methods that throw `NotImplementedException`, return dummy values, or contain a comment like `// not applicable for this type` — a strong signal the interface is asking for more than any single consumer actually needs.

## Where and how is this used in practice?

```csharp
// A fat interface: printing, scanning, and faxing are unrelated capabilities
// bundled into one contract.
public interface IMultiFunctionDevice
{
    void Print(Document doc);
    void Scan(out Document doc);
    void Fax(Document doc, string number);
}

// A simple, cheap network printer is forced to fake support for scan/fax.
public class NetworkPrinter : IMultiFunctionDevice
{
    public void Print(Document doc) { /* real implementation */ }
    public void Scan(out Document doc) => throw new NotSupportedException();
    public void Fax(Document doc, string number) => throw new NotSupportedException();
}
```

Segregating this into `IPrinter`, `IScanner`, and `IFaxMachine` lets `NetworkPrinter` implement only `IPrinter`, an actual all-in-one office device implement all three, and callers depend on exactly the capability they need — nobody is holding a reference to fax functionality that a printer can never provide.
