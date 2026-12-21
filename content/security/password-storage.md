---
title: How should an application store passwords?
level: junior
summary: It should not store them, but a hash made with a slow algorithm designed for passwords and a different salt for each user. Better still, delegate login to an identity provider.
tags: [passwords, hashing, authentication]
related: [aspnet-core/jwt-security, security/oauth-and-openid-connect]
---

- **Encrypting is not the right tool.** What is encrypted can be decrypted, and whoever steals the database may also have the key.
- **SHA-256 is too fast.** A graphics card tests billions of combinations per second.
- **A password algorithm** such as Argon2id, bcrypt or PBKDF2 is slow on purpose, and you can increase the cost over time.
- **The salt** is a random value for each user. It makes two equal passwords have different hashes, so precalculated tables do not work. It does not need to be secret.

## Example

```csharp
var hasher = new PasswordHasher<User>();

user.PasswordHash = hasher.HashPassword(user, password); // includes the salt

var result = hasher.VerifyHashedPassword(user, user.PasswordHash, attempt);
if (result == PasswordVerificationResult.SuccessRehashNeeded)
{
    user.PasswordHash = hasher.HashPassword(user, attempt); // updates to the current cost
}
```

This class is part of ASP.NET Core Identity, and uses PBKDF2.

## Likely follow-up

**What else protects a login?** Multi-factor authentication or passkeys, limiting attempts, rejecting passwords known from leaks and giving the same message whether the user exists or not.
