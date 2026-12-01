# ProjectBuilder

A local web tool that creates new software projects step by step, showing what each step
does and why, and running the commands for you. It is also a learning/portfolio project:
favour clear, idiomatic modern .NET over cleverness, and explain decisions in comments.

## Stack
- SDK 11 (pinned in `global.json`), **target framework `net10.0` (LTS)** for every project
- ASP.NET Core Minimal API + Blazor Web App (Server interactivity)
- EF Core 10 + PostgreSQL 18 (Npgsql), snake_case naming
- Aspire 17 orchestrates Postgres, Api and Web locally (needs Docker)
- xUnit v3 on Microsoft.Testing.Platform, Testcontainers for a real PostgreSQL in tests
- Central package management: versions only in `Directory.Packages.props`

## Layout
```
src/ProjectBuilder.AppHost          Aspire: postgres + "projectbuilder" db, api, web
src/ProjectBuilder.ServiceDefaults  Telemetry, health checks, service discovery (shared)
src/ProjectBuilder.Contracts        DTOs shared by Api and Web; no dependencies
src/ProjectBuilder.Api
  Domain/                           Entities with behaviour; no EF or HTTP types
  Persistence/                      AppDbContext, Configurations/, Migrations/, Seeding/
  Features/<Area>/<UseCase>.cs      One file per use case (vertical slice)
src/ProjectBuilder.Web
  Components/Pages/                 Blazor pages
  Services/ProjectBuilderApiClient  Typed HttpClient for the Api ("https+http://api")
tests/ProjectBuilder.Api.Tests      Domain/, Features/ (HTTP), Persistence/, Localization/, Infrastructure/
```

## Commands
```
dotnet build
dotnet test                                                        # needs Docker running
dotnet run --project src/ProjectBuilder.AppHost --launch-profile http
dotnet tool restore                                                # once, for dotnet-ef
dotnet ef migrations add <Name> --project src/ProjectBuilder.Api --output-dir Persistence/Migrations
dotnet ef migrations script --project src/ProjectBuilder.Api       # read the SQL before applying
```

## Conventions
- **Vertical slices.** A use case is one static class with an `internal static Handle(...)`.
  Handlers use `AppDbContext` directly (no repositories, no MediatR) and return `TypedResults`.
- **Reads** use `AsNoTracking()` and project straight into Contracts DTOs.
- **Domain:** private setters, static `Create` factories that enforce rules, `Guid.CreateVersion7()`
  ids, time from an injected `TimeProvider`. Domain types never leave the Api; Web only sees Contracts.
- **Persistence:** one `IEntityTypeConfiguration<T>` per entity, explicit `ToTable("plural_name")`,
  enums stored as strings.
- **Code is English and ASCII only**, string literals included (UI text, seed data, test data).
  No Turkish characters in `.cs`, `.razor`, `.csproj`, `.json`, `.yml`, `.css` or `.md` files.
  `eng/check-ascii.sh` enforces this in CI; run it before committing.
- **User-facing text is localized.** English is written in code (it is the default/fallback);
  Turkish lives in `.tr.resx` files under `Resources/`. Web: `IStringLocalizer<SharedResource>`.
  Api: built-in template texts are translated at read time from `Resources/TemplateTexts.tr.resx`
  using the request's `Accept-Language`. Tests that need non-ASCII values use `\uXXXX` escapes.
- Async everywhere; pass the `CancellationToken` into every EF/HTTP call (in tests:
  `TestContext.Current.CancellationToken`).

## Security rules (this app runs commands on the user's machine)
- Commands come **only** from templates defined on the server. Never add an endpoint or UI that
  accepts a free-form command, executable or argument string.
- User input that reaches a command (project name) must pass `ProjectRun.IsValidProjectName`.
  Keep the injection tests in `ProjectRunTests` green; extend them when adding inputs.
- The app is for localhost only: no external endpoints in the AppHost, no auth bypasses.

## Rules for changes
- New endpoint -> HTTP tests for every result it can return.
- Entity change -> new migration in the same change; read its SQL first; never edit an applied migration.
- Keep `dotnet build -c Release -warnaserror` (what CI runs) at 0 warnings and `dotnet test` green. Check the test count, not just "passed".

## Working with agents and skills
Few agents, more skills: procedures and checklists are skills in `.claude/skills/`; a subagent is
used only where fresh context or restricted tools help. Both are checked in.
`.claude/settings.json` makes `project-lead` the main agent of every new session in this repo.

| Agent | Role | Edits files? |
|---|---|---|
| `project-lead` | Plans with the user, implements, delegates, owns the result | Yes |
| `reviewer` | Read-only review of a change; preloads the three `review-*` skills, one verdict | No |
| `dotnet-test:test-engineer` | Larger test-writing jobs (from the `dotnet-test` plugin) | Yes |

| Skill | Use |
|---|---|
| `review-code` | Correctness and the conventions in this file |
| `review-security` | Command execution, input validation, paths, localhost-only |
| `review-localization` | ASCII code, localized UI text, complete `.tr.resx` files |
| `update-docs` | Keep README.md / CLAUDE.md true to the code (Markdown edits only) |

- `main` is protected: work on a branch and open a PR. The lead approves locally (the "Lead review"
  section of `.github/pull_request_template.md`); the owner reviews and merges. Agents never merge.
- Call an agent with `@agent-<name>`; run a skill with `/<name>`.
- The reviewer reports; the lead verifies findings and makes the fixes in the main thread.
- Never two agents editing the same files at once.
- Change behaviour by editing the agent or skill file, not by repeating instructions in prompts.
- Helper agents run on `sonnet`; switch one to `inherit` only if its reports are too shallow.

## Known traps in this repo
- `dotnet new` (SDK 11) writes `net11.0` and other shared settings into new .csproj files.
  Delete them so `Directory.Build.props` applies.
- `dotnet sln add` can report success without saving. Check `ProjectBuilder.slnx` afterwards.
- Don't pin `global.json` to SDK 10: Aspire's coordinated build then mixes SDKs and fails (MSB4216).
- Aspire's EF Core component stays on 13.6.x (EF Core 10); 17.x requires .NET 11.
- `dotnet ef migrations script --no-build` right after `migrations add` shows a stale script.
- Stopping Aspire abruptly can leave its Postgres container running; `docker rm -f` it
  (data lives in the `...postgres-data` volume).
- Agent file-writing tools can decode a typed `\uXXXX` escape into the real character. After writing
  escapes, run `eng/check-ascii.sh`; it catches this.
- Run `eng/check-ascii.sh` with Git Bash. In PowerShell, `bash` may resolve to WSL instead.
- `eng/check-ascii.sh` checks only files git tracks; grep new untracked files yourself.
- A new agent or skill file is not visible in the session that wrote it. Test an agent with
  `claude -p --agent <name>`, a skill with `/<name>` in a new session.
- An agent's `skills:` list is preloaded only when it runs as a subagent. With
  `claude --agent <name>` (main agent) it is not, so `reviewer` reads the SKILL.md files itself.
- `dotnet new` templates and some editors write a UTF-8 BOM; `.editorconfig` sets `charset = utf-8`
  (no BOM) and the ASCII check flags any BOM that slips in.
- Built-in template texts are synced from `BuiltInTemplates.cs` on every startup (texts only,
  never commands or step count). Adding a step needs its Turkish keys in `TemplateTexts.tr.resx`;
  `TemplateTranslationTests` fails otherwise.
