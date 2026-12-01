# ProjectBuilder

A local web tool that sets up new software projects **step by step**: it shows each step,
explains why it exists, and runs the commands for you, so you learn the setup instead of
copying it.

> **Status:** templates can be browsed. Running them comes next (see the roadmap below).

The first built-in template is the one this repository was built with:
**.NET 10 + Aspire + Blazor**. Every step you see in the app is a step that was taken by hand
here and committed separately, so `git log` reads like the template itself.

## Architecture

```
Browser --> Web (Blazor Server) --HTTP--> Api (Minimal API) --EF Core--> PostgreSQL
                    |                          |
                    +---- Contracts (DTOs) ----+
            Aspire AppHost starts and wires all of it together locally
```

| Project | Role |
|---|---|
| `ProjectBuilder.AppHost` | Aspire orchestration: PostgreSQL container, Api, Web, service discovery |
| `ProjectBuilder.ServiceDefaults` | OpenTelemetry, health checks, resilience, shared by Api and Web |
| `ProjectBuilder.Api` | Domain, persistence and HTTP endpoints, organised as vertical slices |
| `ProjectBuilder.Contracts` | Request/response types shared by Api and Web |
| `ProjectBuilder.Web` | Blazor UI; talks to the Api through a typed `HttpClient` |

### Key decisions
- **.NET 10 LTS target, SDK 11 toolchain.** Build with the newest SDK, run on the long-term-support runtime.
- **Vertical slices** instead of layered services: each use case lives in one file under `Features/`.
- **Run snapshots.** Starting a run copies the template's steps, so history never changes when a template does.
- **Commands only from server-side templates.** The app runs programs on your machine, so the UI can
  never send a command. The only user input that reaches a command, the project name, is restricted to
  `Name` or `Name.Part` identifiers and covered by injection tests.
- **Real PostgreSQL in tests** through Testcontainers, not an in-memory substitute.

## Running locally

Prerequisites: [.NET SDK 11](https://dotnet.microsoft.com/download) and Docker Desktop.

```bash
dotnet tool restore
dotnet run --project src/ProjectBuilder.AppHost --launch-profile http
```

The Aspire dashboard opens with links to the Web UI and the Api. In Development the Api applies
migrations and seeds the built-in templates on startup.

## Tests

```bash
dotnet test
```

The tests start a throwaway PostgreSQL container, run the real Api in memory against it, and
remove the container afterwards. Docker must be running.

## API

| Method | Route | Result |
|---|---|---|
| `GET` | `/api/templates` | All templates with their step counts |
| `GET` | `/api/templates/{key}` | One template with its ordered steps, or 404 |

## Working with Claude Code

This repo is set up for [Claude Code](https://code.claude.com) with two agents in
`.claude/agents/` (a `project-lead` main agent and a read-only `reviewer`) and skills in
`.claude/skills/` (code, security and localization review checklists, and `update-docs`).
See "Working with agents and skills" in `CLAUDE.md`.

## Roadmap

- [x] Solution, Aspire, PostgreSQL, domain model, template browsing, tests, CI
- [x] Hardening before runs: project-name validation rejects a trailing newline
      (`ProjectRun.IsValidProjectName` anchors with `\A...\z`), the remaining framework pages
      (`ReconnectModal`, `Error`, `NotFound`) are localized
- [ ] Start a run: choose a template, project name and folder
- [ ] Execute steps in the background and stream their output live to the UI
- [ ] Run history, retry a failed step, cancel a run
- [ ] AI assistant that explains a failed step's output and suggests a fix: one agent loop
      with skills and tools (subagents only where evals show a gain), built against an eval set
      of failed-step examples first
- [ ] MCP server so AI agents can use ProjectBuilder

### Engineering

- [x] Claude Code setup: `project-lead` and `reviewer` agents, review and docs skills
- [ ] CI lead review: run the `reviewer` agent on every PR with `anthropics/claude-code-action`
      and make it a required check on `main` (postponed; needs the Claude GitHub App and a secret)
