---
title: What problem does SRP solve in a class with multiple responsibilities?
level: junior
summary: Multiple responsibilities in one class couple unrelated reasons to change together, so an edit for one concern risks breaking another and the class resists reuse and testing.
tags: [solid, srp]
related: [solid/single-responsibility-principle, solid/reason-to-change]
---

A class handling multiple responsibilities creates several concrete problems, all stemming from coupling unrelated concerns together in one place:

- **Change risk** — modifying behavior for one responsibility (e.g. tweaking the report format) can accidentally break another (e.g. billing calculation), because they share the same class, the same state, and the same deploy unit.
- **Poor testability** — testing one responsibility in isolation is hard when it’s entangled with another (e.g. testing pricing logic requires also mocking database access if persistence lives in the same class).
- **Merge conflicts and unclear ownership** — two teams or developers working on unrelated features end up editing the same file for unrelated reasons, increasing conflicts and making it unclear who “owns” the class.
- **Poor reusability** — a class bundling business logic with, say, console logging can’t be reused in a context where you don’t want that logging behavior without dragging it along.

SRP solves this by giving each responsibility its own class, so each one can change, be tested, and be reasoned about independently.

## Where and how is this used in practice?

```csharp
// One class, three responsibilities: validation, persistence, notification.
public class UserRegistrationService
{
    public void Register(User user)
    {
        if (string.IsNullOrEmpty(user.Email)) throw new ArgumentException("Email required.");
        using var conn = new SqlConnection("...");
        conn.Execute("INSERT INTO Users ...", user);
        new SmtpClient().Send(user.Email, "Welcome!");
    }
}
```

Testing `Register` here means standing up a real database connection and an SMTP client just to verify the email-validation rule. Splitting into `UserValidator`, `UserRepository`, and `WelcomeEmailSender` — each with a single responsibility — lets the validation rule be unit tested with zero infrastructure, and lets the persistence and notification pieces be swapped or reused independently.
