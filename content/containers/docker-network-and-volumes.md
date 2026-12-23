---
title: How do containers communicate with each other, and where do you keep their data?
level: mid
summary: On a network created by you, containers find each other by name. Data is kept in volumes, because the file system of a container disappears with it. Inside a container, localhost is the container itself.
tags: [docker, networking, volumes, storage]
related: [containers/docker-compose, containers/docker-commands, security/data-protection-keys]
---

**Networks**

| From | To | Address |
| --- | --- | --- |
| Container | Container on the same network | `http://inventory:8080` |
| Your machine | Container | `localhost` and the port published with `-p` |
| Container | Your machine | `host.docker.internal` in Docker Desktop |

The error everyone makes once: the API works on your machine with `localhost:5432`, you put it in a container and it no longer finds the database. **`localhost` now means the container of the API.**

Between containers, use the internal port. The one published with `-p` is only for those coming from outside.

**Data**

| Option | What it is | Use |
| --- | --- | --- |
| Volume | A space managed by Docker | Databases |
| Bind mount | A folder of your machine | Development |
| tmpfs | Memory | Temporary data |

## Example

```bash
docker network create shop
docker volume create orders-data

docker run -d --name db --network shop \
  -v orders-data:/var/lib/postgresql/data \
  -e POSTGRES_PASSWORD="$DB_PASSWORD" postgres:17

docker run -d --name api --network shop -p 5000:8080 \
  -e ConnectionStrings__Orders="Host=db;Password=$DB_PASSWORD;..." orders-api:1.0
```

The database does not publish any port, so it cannot be reached from outside. Only the API can see it.

## Likely follow-up

**Do names work on the default network?** No. Docker only resolves names on networks that you create. Compose creates one for you.

**Where would you store files uploaded by users?** Not in a volume of the container if there will be several copies, since each might see different files. In Blob Storage or S3.

**The app runs without root and cannot write to the volume. Why?** The folder belongs to another user. Give permission to the user of the container, `app` in .NET images, instead of returning to root.

## Official documentation

- [Docker: networking](https://docs.docker.com/engine/network/)
- [Docker: volumes](https://docs.docker.com/engine/storage/volumes/)
