---
title: How do you find the right boundaries between services?
level: senior
summary: Follow the language and rules of the business, not the tables. When the same word means different things to different teams, there is a boundary. A good one lets a typical change stay inside a single service.
tags: [ddd, bounded-context, boundaries]
related: [architecture/monolith-or-microservices, oop/coupling-between-aggregates-ddd]
---

"Product" is a description and photos for the catalogue, weight and location for the warehouse, and price and tax for billing. A single `Product` class shared by all three grows without control and forces them to coordinate every change. Each **bounded context** should have its own model, connected by the identifier.

Ways to find them:

- Listen for terms that change meaning.
- Map the events of the process with people from the business, as in event storming.
- Look at who asks for the changes, and what has to change together.
- Look at which data must be consistent immediately. That belongs together.

A common mistake is a service per entity: `CustomerService`, `OrderService`, `ProductService`. Every use case then crosses all of them.

## Likely follow-up

**What do you do when you must integrate with a legacy system that has a bad model?** Put an anti-corruption layer in between, which translates its model to yours. Its concepts and strange codes stay on the other side.

**What if you get the boundary wrong?** It will happen, so start with modules inside one deployment. Moving a boundary there is a refactoring. Between services it is a data migration with two teams involved.
