---
title: What does a good CI/CD pipeline do between a pull request and production?
level: mid
summary: It builds once, tests in order from fast to slow, and promotes the same artifact through the environments. Every step must be repeatable, and going back must be as easy as deploying.
tags: [ci-cd, github-actions, automation]
related: [devops/release-strategies, testing/flaky-tests]
---

**In the pull request (under ten minutes)**

1. Build with warnings as errors.
2. Unit tests, then integration tests.
3. Analysis of dependencies and secrets.

**After merging**

4. Create the artifact or image **once**, with the version of the commit.
5. Deploy it to staging, and run a few tests against it.
6. Deploy **the same artifact** to production, with an approval if you need one.
7. Check the health, and go back if it fails.

Rebuilding for each environment is a frequent error: what you tested is not exactly what you publish.

## Example

```yaml
permissions:
  id-token: write   # signs in to Azure without a stored password
  contents: read

jobs:
  deploy:
    environment: production
    runs-on: ubuntu-latest
    steps:
      - uses: azure/login@v3
        with:
          client-id: ${{ vars.AZURE_CLIENT_ID }}
          tenant-id: ${{ vars.AZURE_TENANT_ID }}
          subscription-id: ${{ vars.AZURE_SUBSCRIPTION_ID }}
```

With a federated identity, Azure trusts the token of that repository and environment, so there is no secret to steal or renew.

## Likely follow-up

**The pipeline takes 40 minutes. How do you reduce it?** Measure each step first. Then cache packages, run test projects in parallel, move the slow tests to after the merge and run only what is affected by the change.

**What is the difference between continuous delivery and continuous deployment?** With delivery, each change is ready to publish and a person decides. With deployment, it goes to production automatically if it passes the checks.
