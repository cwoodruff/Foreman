# Foreman

Foreman is a local ASP.NET Core control room for a software factory: it watches GitHub repositories worked by Squad agents (Watch mode) and, per repository, runs Squad sessions in a sandbox on a local model served by MTPLX (Run mode). One developer, one machine plus a model server.

`docs/Foreman-Specification.md` is the source of truth. `docs/backlog.md` maps it to GitHub issues. Never edit the spec without Woody's say. Where it is wrong, contradicts itself or says nothing, raise it on the issue and take the most cautious reading.

## Commands

```bash
dotnet build Foreman.sln                      # zero warnings; warnings are errors
dotnet test Foreman.sln                       # must pass with the network off
dotnet format Foreman.sln --verify-no-changes # must be clean
dotnet run --project src/Foreman              # http://127.0.0.1:5080
curl http://127.0.0.1:5080/health
```

The SDK is pinned in `global.json` (10.0.405). Package versions are pinned exactly in `Directory.Packages.props`.

## Conventions (spec section 24)

- One project, folders as modules: `src/Foreman/Modules/<Module>/`. A module calls another module's public service, never its internals.
- Razor Pages live under `src/Foreman/Features/` (`RootDirectory` is `/Features`); a screen's page, partials and page model sit together.
- `Features/*` call modules, never GitHub or the database directly, except simple reads through query services.
- Nullable on, warnings as errors, `dotnet format` clean.
- Interfaces only where a test needs a fake: GitHub client, session runner, model client, clock.
- No static state. Time comes from an injected `TimeProvider`.
- Dependencies: ASP.NET Core 10, EF Core 10 (SQLite), htmxRazor 2.1.2, Octokit, YamlDotNet. Anything else needs a reason in the PR.

## Workflow

- One issue per PR. The PR body says `Closes #n`.
- Branches: `feat/{issue}-{slug}`, `chore/{slug}` or `docs/{slug}`. Never `squad/*` (that prefix belongs to the agents Foreman runs).
- Tests first: commit the failing test, then the code.
- Every test's display name starts with the requirement ID it proves, for example `FR-QUEUE-03: picks Fix before Plan`.
- Never merge, never push to `main`, never force-push. Woody merges.

## UI rules

- FR-UI-06: text written by an agent or a model is HTML-encoded and shown in a preformatted block. No Markdown rendering, no `Html.Raw` on model or agent text.
- FR-UI-02: every state-changing request is a POST with antiforgery validation. The layout puts the token in a `<meta>` tag and the `htmx:configRequest` listener sends it.
- Use htmxRazor `rhx-` tag helpers; no other JavaScript framework, no npm, no bundler.

## Tests

- TEST-01: the suite runs offline, with no token, no MTPLX and no container runtime. Use fakes and recorded fixtures (`tests/Fixtures/`), never live services.
- Unit tests go in `tests/Foreman.Tests`; page and module tests over fakes go in `tests/Foreman.IntegrationTests` (WebApplicationFactory).

## Secrets

Tokens and keys live only in `dotnet user-secrets` or environment variables (`Foreman__GitHub__AppToken` and so on, spec 20.2). Never in `appsettings.json`, a commit, an issue, a PR or a log. The model server's private address is configuration, not code.

## Writing style

Plain words, short sentences. No em-dashes. No emojis.

<!-- squad:begin (managed by Squad; do not edit between markers) -->
## Squad

This project uses Squad. Run `claude --agent squad --mcp-config .mcp.json` (interactive Claude Code does not load project-scoped `.mcp.json` servers until approved, so pass the config explicitly; or delegate to the `squad` subagent) to work with the team defined in `.squad/team.md`. Shared state is served by the `squad_state` MCP server in `.mcp.json`.
<!-- squad:end -->
