---
title: What is "interface bloat," and how do you prevent it from the initial design?
level: mid
summary: The gradual accumulation of unrelated methods on one interface as features are added; prevented by designing interfaces around a single client role from the start.
tags: [solid, isp]
related: [solid/fat-interface, solid/splitting-fat-interfaces-safely]
---

Interface bloat is the gradual process by which an interface accumulates more and more members over time — usually because it’s the path of least resistance to add “just one more method” to an interface that already exists, rather than asking whether the new method belongs on a different interface entirely. Each addition is individually reasonable; the cumulative result is a fat interface no single consumer fully uses.

Preventing it is a design habit more than a one-time fix:

- **Design interfaces around a consumer/role, not around a concrete class.** Ask “what does *this specific caller* need?” rather than “what can this object do?” — the latter naturally produces one interface per class that grows without bound.
- **Default to a new interface when a new method serves a different caller.** The instinct to reuse an existing interface for convenience is exactly what causes bloat; a few small interfaces cost little and keep each one honest about its purpose.
- **Review interface growth in PRs the same way you’d review a class growing new responsibilities** — a new method on a widely-implemented interface is a bigger design decision than it looks, since every implementer must now deal with it.

## Where and how is this used in practice?

```csharp
// Bloat forming: each feature team added "just one more method" over a year.
public interface IUserService
{
    User GetById(int id);                    // profile team
    void UpdateProfile(User user);           // profile team
    void ResetPassword(int userId);          // auth team
    void SendPasswordResetEmail(int userId); // auth team
    IEnumerable<AuditEntry> GetAuditLog(int userId); // compliance team
}

// Prevented by role-based design from the start:
public interface IUserProfile { User GetById(int id); void UpdateProfile(User user); }
public interface IUserAuthentication { void ResetPassword(int userId); void SendPasswordResetEmail(int userId); }
public interface IUserAuditLog { IEnumerable<AuditEntry> GetAuditLog(int userId); }
```

With role-based interfaces in place from the start, the compliance team’s audit feature never needed to touch `IUserService` at all — it added `IUserAuditLog` as its own small, focused contract, which is what keeps bloat from accumulating in the first place.
