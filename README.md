# Foreman

Software Factory Control Room.

Foreman is a local web app that shows what a team of [Squad](https://github.com/bradygaster/squad) agents is doing across your GitHub repositories, and, when you turn it on for a repository, runs those agents for you: one sandboxed session at a time, on a local model, with every merge waiting for your click.

- **Watch mode** (read-only): a dashboard over issues, pull requests, checks and agent memory. Runs on Windows, macOS and Linux.
- **Run mode**: plans, builds, reviews and fixes through Squad and Copilot CLI in a sandbox container, using a local model served by [MTPLX](https://pypi.org/project/mtplx/). MTPLX needs an Apple Silicon Mac, either the machine Foreman runs on or another one you own.

**Status: pre-alpha.** Nothing here works yet beyond an empty Inbox. The plan is in [`docs/Foreman-Specification.md`](docs/Foreman-Specification.md) and the work is tracked in [GitHub milestones](https://github.com/cwoodruff/Foreman/milestones).

## Privacy

In local-only mode, Foreman sends nothing to any model provider. It talks to GitHub (which already hosts the code) and to MTPLX on a Mac I own, either the same machine or another one reached over Tailscale, which encrypts the traffic. In hybrid mode, the plan, Squad review and rescue sessions send the issue text and the code they read to the frontier provider I configured, under that provider's data terms. Foreman itself collects no telemetry.

## Build and run

You need the .NET 10 SDK (the exact version is pinned in `global.json`).

```bash
dotnet build Foreman.sln
dotnet test Foreman.sln
dotnet run --project src/Foreman
```

Then open <http://127.0.0.1:5080>. Foreman listens on the loopback address only.

## License

MIT. See [LICENSE](LICENSE).
