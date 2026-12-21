# Senior .NET Handbook

Interview questions for .NET engineers, organised by topic and level, with a practice mode that hides the answer until you ask for it.

Each question is a Markdown file. A .NET 10 app renders the files with Blazor server-side rendering and can export the whole site as static HTML, so it can be hosted for free.

## Run it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/WhiteboardReady.Web
```

Open http://localhost:5080. Edit a file in `content/` and refresh the page to see the change.

## Add a question

```bash
dotnet run --project src/WhiteboardReady.Web -- new csharp senior "How does the garbage collector use generations?"
```

This creates a file in `content/csharp/` for you to fill in:

```markdown
---
title: How does the garbage collector use generations?
level: senior
summary: The answer in one or two sentences. It appears in bold above the explanation.
tags: [memory, garbage-collector]
related: [csharp/class-struct-or-record]
---

The full answer, in Markdown.
```

`title`, `level` and `summary` are required. The levels are `junior`, `mid` and `senior`. Entries in `related` use `topic/file-name`.

Check your changes before pushing:

```bash
dotnet run --project src/WhiteboardReady.Web -- validate
dotnet test
```

## Add a topic

Create a folder in `content/` with a `_topic.md` file. Topics are sorted by `order`, and the home page shows them by `group`. The available names for `icon` are in `src/WhiteboardReady.Web/wwwroot/icons.svg`.

```markdown
---
title: System design
order: 90
description: Capacity, caching, availability and trade-offs.
group: Architecture and cloud
icon: workflow
---
```

## Deploy

Cloudflare Workers builds and publishes the site on every push to `main`. The Worker is connected to this repository with these settings:

| Setting | Value |
| --- | --- |
| Build command | `bash scripts/cloudflare-build.sh` |
| Deploy command | `npx wrangler deploy` |

`scripts/cloudflare-build.sh` installs .NET and exports the site, and `wrangler.jsonc` tells Cloudflare what to publish. GitHub Actions builds, tests and validates the content separately.

To produce the static files yourself, use an absolute output path:

```bash
dotnet run --project src/WhiteboardReady.Web -- export --out "$PWD/dist" --base-path /
```

The app also runs as a normal ASP.NET Core site, for example on Azure App Service. Use `dotnet publish src/WhiteboardReady.Web -c Release`; the questions are included in the output.

## Project layout

| Path | Contents |
| --- | --- |
| `content/` | Topics and questions |
| `src/WhiteboardReady.Core` | Reads and validates the content, renders Markdown |
| `src/WhiteboardReady.Web` | Pages, styles, and the `new`, `validate` and `export` commands |
| `tests/WhiteboardReady.Tests` | Tests for the content rules |
| `scripts/`, `wrangler.jsonc` | Build and deployment on Cloudflare |
| `.github/workflows/ci.yml` | Build, tests and content checks |

The site name, author and description are in `src/WhiteboardReady.Web/appsettings.json`.

## Third-party assets

The Inter and JetBrains Mono fonts (SIL Open Font License), the Lucide icons (ISC) and highlight.js (BSD 3-Clause) are included with their licences.
