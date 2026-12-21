---
title: How do you deploy a new version to App Service without downtime?
level: mid
summary: Deploy to a staging slot, let it warm up and swap it with production. The swap changes the routing after the new version is ready, and swapping again takes you back.
tags: [app-service, deployment, blue-green]
related: [data-access/zero-downtime-migrations, aspnet-core/health-checks]
---

A slot is a running copy of the app with its own address. During the swap, App Service applies the production settings to the staging instances, waits for them to respond and only then redirects traffic.

Mark as **slot settings** the values that must stay with their environment, such as the staging database. The rest travels with the code.

The part people forget is the database. For a while both versions use the same schema, and after a rollback the old code uses the new one. Migrations have to be compatible with both.

## Example

```bash
az webapp deploy --resource-group shop --name shop-api --slot staging --src-path app.zip
curl --fail https://shop-api-staging.azurewebsites.net/health/ready
az webapp deployment slot swap --resource-group shop --name shop-api --slot staging
```

## Likely follow-up

**How would you try the new version with only some users?** App Service can send a percentage of traffic to a slot. For control by user or feature, use feature flags, which also separate deploying code from releasing it.

**What happens to background work in the staging slot?** It runs. If it reads the same queue as production, it will process real messages with unreleased code. Give it its own queue or disable it there.
