---
title: What is the difference between OAuth 2.0 and OpenID Connect, and which flow would you use?
level: mid
summary: OAuth gives an application permission to access something. OpenID Connect adds who the user is on top of it. For applications with users, use the authorization code flow with PKCE, and client credentials between services.
tags: [oauth, openid-connect, authentication]
related: [aspnet-core/jwt-security, azure/passwordless-access]
---

| Token | For whom | Use |
| --- | --- | --- |
| ID token | The application | Knowing who signed in |
| Access token | The API | Authorising each call |
| Refresh token | The application | Getting new access tokens |

Sending the ID token to an API is a frequent mistake. It was not issued for it.

**Authorization code with PKCE, step by step**

1. The app sends the user to the identity provider with the hash of a random secret.
2. The user signs in there. The app never sees the password.
3. The provider returns a code to the app.
4. The app exchanges the code for tokens, and proves with the original secret that it started the process.

If someone intercepts the code, it is useless without that secret.

**Client credentials** is for a service that acts on its own behalf, without a user. In Azure, a managed identity does it without you storing anything.

## Likely follow-up

**A service receives a request from a user and must call another API as that user. What do you use?** The on-behalf-of flow. It exchanges the received token for one intended for the second API and keeps the identity of the user. Forwarding the same token does not work if each API checks its audience, as it should.

**Would you write your own login?** No. Recovery, multi-factor and attack detection are a product in themselves. Use Microsoft Entra ID or another proven provider.
