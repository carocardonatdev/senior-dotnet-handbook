---
title: What is Docker Compose, and how would you use it in a .NET project?
level: mid
summary: It is a YAML file that describes several containers and starts them with one command. It is ideal for having the database, the broker and the API on your machine. In production, an orchestrator is normally used.
tags: [docker, docker-compose, local-development]
related: [containers/what-is-docker, containers/docker-network-and-volumes, testing/api-integration-tests]
---

Without Compose, a new colleague installs SQL Server, RabbitMQ and Redis, and spends the morning on it. With Compose, they run `docker compose up`.

- Each **service** is a container, or several identical ones.
- All of them share a network, and **find each other by the name of the service**. The API connects to `db`, not to `localhost`.
- **Volumes** keep the data when you recreate the containers.

**The order of startup is the classic problem.** `depends_on` alone only waits until the container has started, not until the database accepts connections. Add a `healthcheck` and the condition `service_healthy`.

## Example

```yaml
services:
  api:
    build: .
    ports: ["5000:8080"]
    environment:
      ConnectionStrings__Orders: "Host=db;Database=orders;Username=app;Password=${DB_PASSWORD}"
      RabbitMq__Host: broker
    depends_on:
      db: { condition: service_healthy }
      broker: { condition: service_started }

  db:
    image: postgres:17
    environment:
      POSTGRES_USER: app
      POSTGRES_DB: orders
      POSTGRES_PASSWORD: ${DB_PASSWORD}
    volumes: ["orders-data:/var/lib/postgresql/data"]
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U app -d orders"]
      interval: 5s
      retries: 10

  broker:
    image: rabbitmq:4-management
    ports: ["15672:15672"]

volumes:
  orders-data:
```

`DB_PASSWORD` comes from a `.env` file that is not in Git.

## Likely follow-up

**Can the API do without `depends_on`?** It should be able to. In production, the database can restart at any time, so the application needs retries anyway. `depends_on` only makes local startup more comfortable.

**How is it different from Aspire?** Aspire describes the same thing in C#, and adds a dashboard with logs and traces and the configuration of connections. Compose works with any language and is better known.

**What is the difference between `down` and `down -v`?** Both remove the containers. The second also deletes the volumes, and with them the data.

## Official documentation

- [Docker Compose](https://docs.docker.com/compose/)
- [Control startup order in Compose](https://docs.docker.com/compose/how-tos/startup-order/)
