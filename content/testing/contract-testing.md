---
title: How do you test that two services still understand each other without deploying both?
level: senior
summary: With contract tests. The consumer records what it needs from the provider, and the provider checks in its own pipeline that it still delivers it. The break shows up before the deployment.
tags: [contract-testing, microservices, integration-tests]
related: [architecture/event-versioning, architecture/sync-or-async-communication]
---

End-to-end tests with all services are slow, fail for unrelated reasons and need an environment that someone has to maintain. A mock written by the consumer has another problem: it keeps passing after the provider has changed.

In **consumer-driven contracts**, with a tool such as Pact:

1. The consumer writes a test with the request it makes and the fields it uses.
2. That generates a contract file, which is shared.
3. The provider runs those requests against its real code in its pipeline.
4. If a change breaks a consumer, the provider's build fails and says who is affected.

The contract includes only what the consumer really uses, so the provider knows which fields it can change.

## Likely follow-up

**Do they replace end-to-end tests?** Most of them. Keep a few for the critical journeys, such as buying something. Contracts verify the shape of the communication, not that the complete business process works.

**When are they not worth it?** With one team that deploys both sides together, or when you do not know your consumers, as with a public API. There, comparing the OpenAPI document of each version to detect incompatible changes is more practical.
