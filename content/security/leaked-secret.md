---
title: Someone pushed a connection string to GitHub. What do you do?
level: senior
summary: Revoke it first. Deleting the commit does not help, because it may already have been copied. Then check whether it was used, and change the system so that the secret does not need to exist.
tags: [secrets, incident-response, git]
related: [azure/passwordless-access, devops/ci-cd-pipeline]
---

1. **Revoke and rotate now.** In a public repository, automated scanners find secrets within minutes.
2. **Tell the security team.** It is an incident, even if nothing seems to have happened.
3. **Check the use.** Look for access from unknown addresses since the date of the commit, not since the moment you noticed.
4. **Deploy the new secret,** without interrupting the service if two keys can coexist.
5. **Clean the history** only after that, and only if it is worth it. Copies and forks will still have it.
6. **Prevent it.** Scanning that blocks the push, managed identities instead of passwords, and `dotnet user-secrets` for development.

The tone is part of the answer. If people are afraid of saying "I pushed a secret", next time you will find out from the attacker.

## Likely follow-up

**How do you rotate a key without an outage?** Services such as Storage have two keys. Move the application to the second, regenerate the first and leave it as the spare. With managed identities the problem disappears.

**The repository was private. Is it still serious?** Yes. Everyone with access has it, as do the pipelines, the copies on laptops and any integration. Rotate it anyway, although with less urgency than a public one.
