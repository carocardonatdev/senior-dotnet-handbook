---
title: How would you modernise a legacy system that the business cannot stop using?
level: senior
summary: Replace it piece by piece. Put a facade in front, move one capability at a time to the new system, check it with real traffic and retire the old part. A complete rewrite delays all value until the end.
tags: [legacy, migration, modernization]
related: [architecture/bounded-contexts, testing/legacy-code]
---

This is the **strangler fig** pattern. The facade, which can be a reverse proxy, decides whether each request goes to the old system or the new one.

1. Choose a first piece that is valuable but contained.
2. Write tests that describe what it does today, including behaviour that looks odd.
3. Build it, and compare results by sending both systems the same requests without using the new answers yet.
4. Move traffic gradually, with the option of going back.
5. Delete the old code. If this step never comes, you end up maintaining two systems.

The hardest part is usually the data. While both systems are alive, define which one owns each piece of data and how the other is updated.

## Example

```json
{
  "ReverseProxy": {
    "Routes": {
      "invoices": { "ClusterId": "new", "Match": { "Path": "/invoices/{**rest}" } },
      "everything-else": { "ClusterId": "legacy", "Match": { "Path": "/{**rest}" } }
    }
  }
}
```

This is YARP configuration, a reverse proxy that runs inside an ASP.NET Core app.

## Likely follow-up

**When would you do a full rewrite?** When the system is small enough to replace in a few weeks, or its technology makes coexistence impossible. Even then, deliver it in parts whenever you can.
