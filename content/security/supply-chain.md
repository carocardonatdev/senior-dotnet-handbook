---
title: How do you manage the risk of the packages your application depends on?
level: senior
summary: Know what you use, find out about vulnerabilities automatically, update often in small steps and make sure that what you install is what you reviewed. Most of your code was written by strangers.
tags: [dependencies, nuget, supply-chain]
related: [devops/ci-cd-pipeline, security/leaked-secret]
---

There are two different risks:

- **Known vulnerabilities** in a package, often an indirect one that you did not choose.
- **Malicious packages:** a name similar to a popular one, or a legitimate project whose account was stolen.

**What works**

1. **Alerts and automatic updates** with Dependabot or Renovate. Updating one package per week is easy, and forty per year is a project.
2. **NuGet audit,** which warns of vulnerable packages when restoring, including indirect ones.
3. **A lock file** with `RestoreLockedMode` in the pipeline, so that the versions cannot change without a commit.
4. **Package source mapping,** which defines from where each package may come. It prevents someone from publishing one with the name of your internal package.
5. **Fewer dependencies.** Ask whether you need a package for something that takes twenty lines.

## Example

```bash
dotnet list package --vulnerable --include-transitive
```

## Likely follow-up

**There is a critical vulnerability in an indirect package, and the direct one has not been updated. What do you do?** Check whether your code reaches the vulnerable part. You can add a direct reference to the corrected version of the indirect package, which takes precedence, and test it. Write down why it is there, so it can be removed later.

**Would you update everything on the day it is published?** Security fixes, quickly. For the rest, waiting a few days reduces the risk of installing a compromised version, since those are usually discovered soon.
