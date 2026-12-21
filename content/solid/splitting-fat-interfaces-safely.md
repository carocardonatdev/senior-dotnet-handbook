---
title: How do you split a "fat interface" into smaller ones without breaking existing code?
level: mid
summary: Extract role-based sub-interfaces, have the original interface (or its implementers) compose them, and migrate callers to the narrow interface incrementally.
tags: [solid, isp, refactoring]
related: [solid/fat-interface, solid/interface-bloat-prevention]
---

The safe path is incremental, not a big-bang rewrite:

1. **Identify the natural groupings** of methods on the fat interface — which methods are always used together by the same kind of caller (e.g. all the “read” methods vs. all the “write” methods vs. all the “admin” methods).
2. **Extract each group into its own narrow interface** (`IReader`, `IWriter`, `IAdmin`).
3. **Have existing implementers implement all the narrow interfaces**, and optionally keep the original fat interface around as a composition of the new ones (`interface IEverything : IReader, IWriter, IAdmin`) so existing code referencing the old type keeps compiling unchanged.
4. **Migrate callers incrementally** to depend on the narrowest interface they actually need, at whatever pace is practical — each migration is a small, low-risk, independently reviewable change.
5. Once no callers depend on the fat interface anymore, it can be deleted.

## Where and how is this used in practice?

```csharp
// Original fat interface — kept as a composition so nothing referencing it breaks.
public interface IDeviceManager : IDeviceReader, IDeviceWriter, IDeviceAdmin { }

public interface IDeviceReader { DeviceStatus GetStatus(string deviceId); }
public interface IDeviceWriter { void SendCommand(string deviceId, Command cmd); }
public interface IDeviceAdmin { void Decommission(string deviceId); }

// Old callers compile unchanged:
public class LegacyDashboard
{
    private readonly IDeviceManager _devices;
    public LegacyDashboard(IDeviceManager devices) => _devices = devices;
}

// New/migrated callers depend only on what they use:
public class StatusWidget
{
    private readonly IDeviceReader _devices;
    public StatusWidget(IDeviceReader devices) => _devices = devices;
}
```

`StatusWidget` never needs a fake `SendCommand` or `Decommission` in its unit tests, while `LegacyDashboard` keeps working untouched — the split happened without a coordinated rewrite of every consumer at once, which is what makes this approach safe in a codebase that can’t tolerate a single risky “flag day” migration.
