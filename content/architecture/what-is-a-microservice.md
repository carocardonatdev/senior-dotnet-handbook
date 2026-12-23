---
title: What is a microservice, and what makes it different from a small API?
level: junior
summary: It is a service that covers one business capability, owns its data and can be deployed without coordinating with the others. Independence is what defines it, not its size.
tags: [microservices, autonomy, deployment]
related: [architecture/monolith-or-microservices, architecture/bounded-contexts, architecture/sync-or-async-communication]
---

If you have to deploy three services at the same time for a change to work, they are not three microservices. They are one application divided by the network.

| | Monolith | Microservices |
| --- | --- | --- |
| Deployment | All together | Each one separately |
| Database | Shared | **One for each service** |
| Communication | Method calls | Network: HTTP, gRPC, messages |
| Transactions | Simple | Eventual consistency, sagas |
| Finding an error | A stack trace | Traces across services |
| Teams | They coordinate | More autonomous |

**The rule about data is the most important.** If inventory reads the tables of orders directly, orders cannot change a column without breaking it. It has to ask through the API or listen to its events.

**What you need before starting:** automated deployment, centralised logs and traces, and teams able to look after what they publish. Without that, each new service multiplies the problems.

## Example

```text
             +--> Catalogue  --> its database
Client --> Gateway
             +--> Orders     --> its database --(OrderConfirmed)--> Broker
                                                                      |
                                                 Inventory <----------+--------> Billing
```

If billing is down for ten minutes, orders keeps selling and the messages wait.

## Likely follow-up

**How small should it be?** The size of a business capability that one team can maintain. If two services always change together, they should probably be one.

**Can they share code?** Technical libraries, such as logging, yes. Sharing the domain classes couples them again: changing one forces everyone to update.

**What is a modular monolith?** One deployment with well-separated internal modules, each with its own tables. It gives you a good part of the order without the network. For many teams it is the best starting point.

## Official documentation

- [Microservices architecture style](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/microservices)
- [.NET microservices: architecture for containerized applications](https://learn.microsoft.com/dotnet/architecture/microservices/)
