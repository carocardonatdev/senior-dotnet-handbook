# Project notes: Senior .NET Handbook

Working notes so this project can be continued in a new session (with Claude or anyone else) without losing context. Last updated: 2026-12-22.

## Goal

A personal study site to prepare for **senior .NET developer interviews**: technical questions with answers you can say out loud, organised by topic and level, plus the other parts of a selection process (behavioral, English, live coding, system design).

## Where things are

| What | Where |
|---|---|
| Local folder | `D:\carolina\Interview\whiteboard-ready` |
| GitHub | `carocardonatdev/senior-dotnet-handbook` (personal account, history restarted to one commit) |
| Live site | https://senior-dotnet-handbook.carocardonatirado.workers.dev/ |
| Hosting | Cloudflare Workers, Worker name `senior-dotnet-handbook` |
| Sister project | `english-path` (same tech and design) |

## History

1. Started from a friend's site, DevInterviewHub. He gave permission to reuse the content and said credit was not needed, so all credit lines were removed. Keep his permission message saved in case anyone asks.
2. Migrated all of his content with an importer tool (`tools/Importer`), which was later removed from the repository. A local `tools` folder may still exist on disk; it is not part of the repo.
3. Added many more questions at every level for every topic, focused on senior .NET roles.
4. Added the selection-process sections: behavioral, interview English, live coding, system design, DevOps and security, AI engineering, Angular.
5. Pushed to the personal GitHub account without touching the company Git credentials.
6. Deployed on Cloudflare Workers from the dashboard.
7. Restyled to a cleaner design (cards, Inter, Lucide icons, indigo accent).
8. Restarted the Git history to a single commit: `81d9517 Senior .NET Handbook`.
9. Compared the site with a real .NET job posting and added 42 questions: three new topics (`api-protocols`, `messaging`, `aws`) and more in csharp, data-access, architecture, security, testing, devops and ai-engineering. The new ones end with an "Official documentation" section.
10. Added 21 introductory questions for the less familiar topics: Docker, Kubernetes, Terraform, Kafka, RabbitMQ, AWS, GraphQL, SignalR and Rx.NET.
11. Moved the 12 Docker and Kubernetes questions from `devops` to a new topic, `containers`, so they are visible on the home page. Added 7 architecture questions, from the basics (layers, DDD, microservices) to queries across services and ADRs.

## What exists today

- **21 topics, 449 questions**, each with level junior / mid / senior.
- Topics: ai-engineering, angular, api-protocols, architecture, aspnet-core, aws, azure, behavioral, containers, csharp, data-access, design-patterns, devops, interview-english, live-coding, messaging, oop, security, solid, system-design, testing.
- Features: topic pages by level, question pages, search, practice mode (random question, show answer, mark as known or to review), progress in the browser, 404 page.
- `private/mi-preparacion.md` (git-ignored): personal pitch, STAR story templates, a 4-week plan and before/after interview checklists. It never goes to GitHub.
- `private/vacante-pragma.md` (git-ignored): the requirements of that posting, mapped to the questions that cover them, with a study order.
- `private/ruta-fundamentos.md` (git-ignored): a study path from the basics for those topics, with exercises.

## Decisions we made

- .NET 10, Blazor static SSR, Markdown with front matter, Markdig with raw HTML disabled, static export to `dist/`, Cloudflare Workers static assets.
- Each topic is a folder in `content/` with a `_topic.md` (title, summary, `group`, `icon`) and one Markdown file per question.
- Progress is stored in the browser only.
- GitHub Actions runs build, test and validate only. GitHub Pages is not used.
- Design: zinc neutrals, indigo accent `#4338ca`, dark mode, Inter for text and JetBrains Mono for code, Lucide icons in `wwwroot/icons.svg`. English Path uses the same design system.

## Code map

```
content/<topic>/_topic.md         topic: title, summary, group, icon
content/<topic>/<question>.md     question: title, level, summary, answer
src/WhiteboardReady.Core/         models, ContentLoader, FrontMatter, MarkdownRenderer, QuestionTemplate
src/WhiteboardReady.Web/          Razor pages, commands (new, validate, export), wwwroot
tests/WhiteboardReady.Tests/
scripts/cloudflare-build.sh       installs .NET on Cloudflare and exports to dist/
private/                          personal notes, git-ignored
```

The code still uses the original project name `WhiteboardReady`; the site name is "Senior .NET Handbook".

## Everyday commands

```bash
dotnet run --project src/WhiteboardReady.Web                                      # local site on http://localhost:5080
dotnet run --project src/WhiteboardReady.Web -- new <topic> <junior|mid|senior> "Question?"   # new question from a template
dotnet run --project src/WhiteboardReady.Web -- validate                          # check all content
git add . && git commit -m "..." && git push                                      # Cloudflare builds and publishes
```

Git for this repo uses **local** `user.name` / `user.email` (personal account) and a remote URL with the personal user name. Never use `--global`; `--force` only on this personal repo.

## Deployment notes

- Cloudflare settings: build command `bash scripts/cloudflare-build.sh`, deploy command `npx wrangler deploy`, production branch `main`. The Worker name must match `name` in `wrangler.jsonc`.
- On 22 Dec 2026 the `english-path` Worker turned out to be disconnected from Git, so its pushes were not published. If this site stops updating, check Settings → Builds for the same message (*"This project is disconnected from your Git account"*) and reconnect.
- Optional, not done: protect the site with Cloudflare Access (Settings → Domains & Routes), or make the repo private.

## Next steps / ideas

- Keep adding questions after each real interview (what they asked, and a better answer).
- Rename the code from `WhiteboardReady` to `SeniorDotnetHandbook` if it starts to be confusing.
- Link from interview-english questions to English Path lessons.

## How to continue with Claude

Start a new chat with something like:

> I'm continuing my Senior .NET Handbook project (repo `carocardonatdev/senior-dotnet-handbook`, folder `D:\carolina\Interview\whiteboard-ready`). Read `docs/PROJECT-NOTES.md` and the README first. Then [what you want to do].
