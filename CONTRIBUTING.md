# Contributing

Foreman is pre-alpha and built by one person, so the process is small.

- Read `docs/Foreman-Specification.md` first. It is the source of truth. If you think it is wrong, open an issue rather than a PR that works around it.
- Pick an open issue, or open one before starting anything larger than a typo.
- One issue per pull request. Say `Closes #n` in the description.
- Branch names: `feat/{issue}-{slug}`, `chore/{slug}` or `docs/{slug}`.
- Write the failing test first. Start each test's display name with the requirement ID it proves, for example `FR-QUEUE-03: picks Fix before Plan`.
- Before you push: `dotnet build` with zero warnings, `dotnet test` passing with the network off, and `dotnet format --verify-no-changes` clean.
- Never commit a token, key or password. Secrets go in `dotnet user-secrets` or environment variables.
- Write in plain words. No em-dashes, no emojis.

By contributing you agree that your work is licensed under the MIT License.
