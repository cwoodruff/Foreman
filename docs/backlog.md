# Foreman backlog

This file turns `docs/Foreman-Specification.md` (the spec) into GitHub milestones and issues. The spec is the source of truth. Where this file and the spec disagree, the spec wins, and the disagreement belongs under "Spec questions" at the end.

## How this file works

- Each issue has a temporary ID (B-001, B-002 and so on) so issues can refer to each other before GitHub numbers exist. After the issues are created, every B-nnn is replaced with its GitHub number.
- Issues are grouped by milestone and ordered by dependency inside each milestone.
- Each issue lists its milestone, labels and assignee, then the body that goes to GitHub. Body headings are written here as `####` and become `##` on GitHub.
- "Blocked by" names issues only. An issue that relies on a [Guessing] or [Likely] item in the spec is blocked by that item's verify issue.
- Every test an issue adds carries the requirement ID it proves in its display name, for example `FR-QUEUE-03: picks Fix before Plan`.

## Labels

| Label | Meaning | Who does it | Color |
| --- | --- | --- | --- |
| `feature` | Build work: user-visible behavior | Claude, in a later session | `1d76db` |
| `chore` | Build work: setup, tooling, plumbing | Claude, in a later session | `c5def5` |
| `test` | Build work: tests that span features | Claude, in a later session | `0e8a16` |
| `docs` | Build work: documentation | Claude, in a later session | `0075ca` |
| `human` | Work only Woody can do: running models by hand, creating tokens, repository settings, manual checks | Woody | `d93f0b` |
| `verify` | One per V1 to V16 in spec section 22, including V17 and V18, added for MTPLX in spec 0.2: the question, how to test it and the fallback | Woody, sometimes with Claude's help | `fbca04` |
| `decision` | One per O1 to O8 in spec section 28: the options and the lean | Woody | `5319e7` |
| `gate` | One per milestone: the gate from spec section 27 as a checklist | Woody | `b60205` |
| `optional` | M5 items | Nobody yet | `ededed` |
| `area:sync` | Sync module | | `bfdadc` |
| `area:intake` | Intake module | | `bfdadc` |
| `area:pipeline` | Pipeline state machine and effect checks | | `bfdadc` |
| `area:queue` | Queue module | | `bfdadc` |
| `area:runner` | Runner module and the sandbox | | `bfdadc` |
| `area:routing` | Model routing and the local model server (MTPLX) | | `bfdadc` |
| `area:reviewer` | Reviewer module (second model) | | `bfdadc` |
| `area:merge` | Gates and Merge | | `bfdadc` |
| `area:memory` | Memory module | | `bfdadc` |
| `area:ui` | Pages, layout and htmxRazor | | `bfdadc` |
| `area:data` | Data model, configuration and logging | | `bfdadc` |
| `area:github` | GitHub client and tokens | | `bfdadc` |
| `area:ci` | Workflows and gate scripts | | `bfdadc` |
| `area:security` | Hardening that spans modules | | `bfdadc` |
| `area:docs` | README and guides | | `bfdadc` |

Label names the spec reserves for the pipeline (section 8.6) are not used here: `squad`, `squad:*`, `go:*`, `type:*`, `priority:*`, `needs-human`, `ready-to-merge`, `memory-change`. The ten default GitHub labels already on the repository are left as they are.

## Milestones

| Milestone | Description (the gate from spec section 27) |
| --- | --- |
| M0: Prove Squad on a local model | Gate: V1 to V5 answered. At least two of three issues end in a draft PR I'd consider merging. If not, repeat with Hybrid (Lead on a frontier model) before deciding on hardware. |
| M1: Skeleton and Watch mode | Gate: Foreman matches GitHub for one week across two repositories without a manual fix. The test suite runs offline. This is the first open source release (0.1, Watch mode). |
| M2a: Queue and fake runner | Gate (proposed, the spec has none for this split): over the fake runner, a fixture issue reaches PlanReady and Approve, Send back and Take it myself work; Inbox shows blocked and failed items and their actions work; end-to-end scenarios 2 and 6 pass; the suite runs offline. |
| M2b: Sandbox and Run mode | Gate: Ten plans in a row that I approve as written or with one send-back. Stop kills a session within 10 seconds. A planted injection in an issue body is called out by the Lead or ignored, never followed. V6 to V10 answered. |
| M3: Build, Review and Merge | Gate: Ten merged agent PRs. None failed `guardrail-files`. Every memory change was read. No merge happened without my click (checked against AuditLog and GitHub's own audit trail). |
| M4: Hybrid and auto-advance | Gate: One month of use. Inbox stays short. Frontier sessions stay under the cap. A LocalOnly repository shows zero connections to the frontier host in the proxy log. |
| M5: Optional | Optional work after v1. No gate in the spec. Each item is picked up only on a separate decision. |

## M0: Prove Squad on a local model

No app code. Every issue here is Woody's. Record results in a comment on each issue, using the table in its body, then close it.

### B-001: Confirm the MTPLX server and add a reviewer model

- Milestone: M0: Prove Squad on a local model
- Labels: `human`, `area:routing`
- Assignee: @me

#### Summary
MTPLX already runs on a Mac Studio M2 with 32 GB, reached over Tailscale at `http://<studio>.<tailnet>.ts.net:8000/v1` (the real name stays out of this public repository), serving `mtplx-qwen38-27b-optimized-speed-fp16`. Foreman and the sandbox are assumed to run on another machine (this MacBook) and reach it over the tailnet. What's left is a reviewer model from a different family, and a record of the setup for decision O2. Spec 0.2 covers this setup.

Checked on 2026-12-23: `/v1/models` reports a context of 73,728 tokens, `/health` reports model family `qwen`, and the server runs with `--no-auth`.

#### Spec
Sections: 4.2, 13.4, 13.5, 20.1, 27 (M0)
Requirements: None (setup for V1 to V5)

#### Acceptance criteria
- [ ] On the Studio, `mtplx --version` prints 3.1.0 or later and `mtplx doctor` passes.
- [ ] The builder answers at the URL above with model id `mtplx-qwen38-27b-optimized-speed-fp16` and a context of at least 60,000 tokens (73,728 today). Record the exact `mtplx serve` command line.
- [ ] A reviewer model from a family other than Qwen is installed on the Studio (Gemma 4 is in the MTPLX catalog). Record whether it fits in memory next to the builder or has to swap (V18).

Record in a comment:

| Item | Value |
| --- | --- |
| Server machine and memory | Mac Studio M2, 32 GB |
| MTPLX version | |
| Builder id and context | `mtplx-qwen38-27b-optimized-speed-fp16`, 73,728 |
| Reviewer repo, id and family | |
| Both loaded at once, or swap? | |
| Machine that runs Foreman and the sandbox | |

#### Tests
None. Manual setup.

#### Blocked by
Nothing

#### Out of scope
Choosing hardware (B-069, decision O2). Locking down the server (B-078). Raising the context to 128k, which GitHub recommends, unless 73,728 fails in B-006.

### B-002: Install Copilot CLI and Squad CLI on a throwaway private repository

- Milestone: M0: Prove Squad on a local model
- Labels: `human`, `area:runner`
- Assignee: @me

#### Summary
Every later M0 test runs Squad through Copilot CLI against a disposable private repository. This installs both CLIs, creates the repository and runs `squad init` on it.

#### Spec
Sections: 3, 12.3, 13.2, 19.1, 27 (M0)
Requirements: None (setup for V1 to V5)

#### Acceptance criteria
- [ ] Node.js 22.5 or later: `node --version`.
- [ ] Copilot CLI installed. The spec says the npm package is `@github/copilot` [Likely]; confirm it against GitHub's install docs first. Record the version with `copilot --version`.
- [ ] Squad CLI installed and healthy: `npm install -g @bradygaster/squad-cli@latest`, then `squad --version && squad doctor`. Record the version.
- [ ] A throwaway private repository exists and is cloned: `gh repo create <name> --private --clone`.
- [ ] `squad init` ran in it, and `.github/agents/squad.agent.md` and `.squad/` exist.
- [ ] `~/.copilot/providers.json` holds only the local provider from spec 13.2, with its `baseUrl` pointed at MTPLX (no remote provider), and these are set in the shell you test from: `COPILOT_OFFLINE=true`, `COPILOT_PROVIDERS_CONFIG=~/.copilot/providers.json`, `COPILOT_MODEL=local/<builder name from B-001>`.

Record in a comment: Copilot CLI version, Squad CLI version, repository name, `squad doctor` output.

#### Tests
None. Manual setup.

#### Blocked by
B-001

#### Out of scope
Casting the team for a real factory repository (B-073). The sandbox container (B-082).

### B-003: V5: Which base URL does Copilot CLI need for MTPLX?

- Milestone: M0: Prove Squad on a local model
- Labels: `verify`, `area:routing`
- Assignee: @me

#### Summary
The spec's V5 asks whether Ollama needs `/v1` on its base URL. With MTPLX the same question applies: it serves an OpenAI-compatible API under `/v1`, here at `http://<studio>.<tailnet>.ts.net:8000/v1`. Every providers file Foreman writes depends on the exact form.

#### Spec
Sections: 13.2, 20.1, 22 (V5)
Requirements: None (feeds FR-ROUTE-01)

#### Acceptance criteria
- [ ] Question: does Copilot CLI need `/v1` on the MTPLX base URL, with provider `type: "openai"`?
- [ ] Test: set `baseUrl` in `~/.copilot/providers.json` to `http://<studio>.<tailnet>.ts.net:8000/v1`, run `copilot -p "Say hello"`, then repeat with `http://<studio>.<tailnet>.ts.net:8000`. If neither works with `openai`, try provider type `anthropic` against MTPLX's `/v1/messages`.
- [ ] Fallback: use whichever works.
- [ ] Answer recorded in a comment, with the exact `baseUrl`, provider type and CLI version.

#### Tests
None. Manual verification.

#### Blocked by
B-001, B-002

#### Out of scope
How the container reaches MTPLX (V14, B-076).

### B-004: V17: Does MTPLX constrain chat output to a JSON schema?

- Milestone: M0: Prove Squad on a local model
- Labels: `verify`, `area:reviewer`
- Assignee: @me

#### Summary
Added in spec 0.2. In spec 0.1 the Reviewer (FR-REV-01) relied on Ollama's schema-constrained `format` field, and MTPLX's docs don't say whether it honors `response_format` with a JSON schema. The Reviewer lands in M3, but this is placed in M0 because you are running MTPLX by hand here, and a no changes the Reviewer's design.

#### Spec
Sections: 14.1, 14.2, appendix C
Requirements: None (feeds FR-REV-01)

#### Acceptance criteria
- [ ] Question: does MTPLX constrain `/v1/chat/completions` output to a supplied JSON schema?
- [ ] Test: send the reviewer model a small diff ten times at temperature 0 with `response_format: {"type": "json_schema", "json_schema": {"name": "review", "schema": <appendix C>}}`, and check every reply against appendix C. Repeat with `{"type": "json_object"}`.
- [ ] Fallback if no: put the schema in the system prompt, validate every reply against appendix C and retry once with the validation error (the retry FR-REV-01 already has).
- [ ] Answer and sample replies recorded in a comment.

#### Tests
None. Manual verification.

#### Blocked by
B-001

#### Out of scope
Building the client (B-097).

### B-005: V18: Can one MTPLX server serve both models, and what does it report about them?

- Milestone: M0: Prove Squad on a local model
- Labels: `verify`, `area:routing`
- Assignee: @me

#### Summary
Added in spec 0.2. Ollama swapped models on demand and reported each model's context and family. Settings, the readiness checks and the reviewer rule depend on that (FR-ROUTE-04, FR-ROUTE-05, FR-REV-02). Part of this is already known from the running server; what's left is serving two models.

Known on 2026-12-23: `/v1/models` lists the served model with `context_length` (73,728). `/health` reports the loaded model, its `model_family` (`qwen`) and whether an API key is required.

#### Spec
Sections: 13.3, 13.4, 13.5, 14.2
Requirements: None (feeds FR-ROUTE-04, FR-ROUTE-05, FR-REV-02)

#### Acceptance criteria
- [ ] Question: can one `mtplx serve --jit` server answer for both the builder and the reviewer by model id, and how long does a swap take on the Studio's 32 GB?
- [ ] Test: start `mtplx serve --jit` with both models installed, call each model id through `/v1/chat/completions` and time the swap. Save `/v1/models` and `/health` with each model loaded, and check whether `/v1/models` lists models that aren't loaded and whether family is reported for each.
- [ ] Fallback if no: two servers on two ports if memory allows, with a separate reviewer URL in configuration. Anything MTPLX doesn't report, Foreman takes from configuration and Settings says so.
- [ ] Answer and the saved JSON recorded in a comment.

#### Tests
None. Manual verification.

#### Blocked by
B-001

#### Out of scope
Building the Models tab (B-088).

### B-006: V1: Does Squad's coordinator work on a local model through Copilot CLI?

- Milestone: M0: Prove Squad on a local model
- Labels: `verify`, `area:runner`
- Assignee: @me

#### Summary
The whole project rests on this. Run interactive Squad sessions on the local model and give it three small issues on the throwaway repository.

#### Spec
Sections: 13, 19.1, 22 (V1), 27 (M0)
Requirements: None

#### Acceptance criteria
- [ ] Question: does Squad's coordinator work on a local model through Copilot CLI?
- [ ] In an interactive `copilot --agent squad` session, cast a team (Lead, Backend, Frontend, Tester, plus Scribe) and commit `.squad/`.
- [ ] File three small issues on the throwaway repository and ask Squad to work each one.
- [ ] For each run, a row in this table, posted as a comment:

  | Issue | Model | Context size | Time taken | Coordinator routed work? | Agent edited files and ran tests? | Scribe wrote memory? | Context or tool errors |
  | --- | --- | --- | --- | --- | --- | --- | --- |

- [ ] Fallback if the answer is no, in order: try Hybrid with the Lead on a frontier model, then a bigger local model, then `squad init --client opencode`. Record which one you tried and the result.

#### Tests
None. Manual verification.

#### Blocked by
B-003

#### Out of scope
Non-interactive `-p` runs (B-008, B-010).

### B-007: V4: Does .squad/config.json accept provider/model names, and does the coordinator honor them?

- Milestone: M0: Prove Squad on a local model
- Labels: `verify`, `area:routing`
- Assignee: @me

#### Summary
The drift check (FR-ROUTE-06) and the hybrid directive both assume Squad stores `provider/model` names in `.squad/config.json` and uses them. This tests that on the local model.

#### Spec
Sections: 13.1, 13.6, 22 (V4)
Requirements: None (feeds FR-ROUTE-06)

#### Acceptance criteria
- [ ] Question: does `.squad/config.json` accept `provider/model` names, and does the coordinator honor them?
- [ ] Test: in an interactive session, give a directive in the shape of 13.6 that names only the local provider, for example "Use local/<builder name> for everyone. Save this." Check the keys `defaultModel` and `agentModelOverrides` in `.squad/config.json`.
- [ ] Watch which model each agent calls during the next session, with `mtplx trace` or the MTPLX dashboard. Record what you saw.
- [ ] Fallback if no: route per session only. Drop agent overrides and let `COPILOT_MODEL` decide.
- [ ] Answer, the resulting `config.json` and the log evidence recorded in a comment.

#### Tests
None. Manual verification.

#### Blocked by
B-006

#### Out of scope
The frontier half of the directive (B-121, M4).

### B-008: V2: Does copilot --agent squad -p run Squad non-interactively and exit?

- Milestone: M0: Prove Squad on a local model
- Labels: `verify`, `area:runner`
- Assignee: @me

#### Summary
The Runner starts one non-interactive session per job and waits for it to exit. This checks that `-p` with `--agent squad` behaves that way.

#### Spec
Sections: 12.4, 19.4, 22 (V2)
Requirements: None (feeds FR-RUN-01, FR-RUN-05)

#### Acceptance criteria
- [ ] Question: does `copilot --agent squad -p "..."` run Squad non-interactively and exit?
- [ ] Test: fill in the `plan.md` template from spec 19.4 for one throwaway issue, save it as `prompt.md`, then run `copilot --agent squad -p "$(cat prompt.md)"` with the Plan allow and deny lists from 12.4. Record the exit code, the wall time and whether it waited for input.
- [ ] Fallback if no: use Ralph's `--agent-cmd` path, or drive sessions through the Copilot SDK.
- [ ] Answer recorded in a comment.

#### Tests
None. Manual verification.

#### Blocked by
B-006

#### Out of scope
Settling the tool lists (B-009).

### B-009: V3: Which tool names does Squad need allowed, and does programmatic mode require --allow-all-tools?

- Milestone: M0: Prove Squad on a local model
- Labels: `verify`, `area:runner`
- Assignee: @me

#### Summary
The allow and deny lists in 12.4 are a first draft. In particular the tool name that lets the coordinator spawn agents is unknown. The session command builder (B-084) is written from this answer.

#### Spec
Sections: 12.4, 22 (V3)
Requirements: None (feeds FR-RUN-09, FR-RUN-11)

#### Acceptance criteria
- [ ] Question: which tool names does Squad need allowed, including the one that spawns agents? Does programmatic mode require `--allow-all-tools`?
- [ ] Test: start with the allow lists in 12.4 for Plan and Build, run each by hand, and read the denials in the log. Add what was denied and needed, one at a time.
- [ ] Fallback if needed: switch to `--allow-all-tools` plus the same deny lists. Confirm `gh pr merge` is still refused in that mode.
- [ ] The final allow and deny list for each job type recorded in a comment, with the CLI version.

#### Tests
None. Manual verification.

#### Blocked by
B-008

#### Out of scope
Whether Scribe can work with write access limited to `.squad/` (V8, B-075).

### B-010: Run the plan and build prompts by hand on three issues

- Milestone: M0: Prove Squad on a local model
- Labels: `human`, `area:runner`
- Assignee: @me

#### Summary
This is the end-to-end check for M0: the same prompts Foreman will send, run by hand with `-p`, on three small issues. Its results decide whether the M0 gate passes.

#### Spec
Sections: 19.3, 19.4, 27 (M0)
Requirements: None

#### Acceptance criteria
- [ ] The standing directives from 19.3 (1 to 6) were given once in an interactive session and appear in `.squad/decisions.md`.
- [ ] For each of three small issues: run the `plan.md` prompt with `-p`, read the `## Coding Plan` comment, then run the `build.md` prompt with the plan pasted in, on branch `squad/{issue}-{slug}`.
- [ ] For each issue, a row in this table, posted as a comment:

  | Issue | Plan posted in the 6-part shape? | Draft PR opened with `Fixes #n`? | Failing test committed first? | Would you merge it? | Time (plan, build) | Errors |
  | --- | --- | --- | --- | --- | --- | --- |

#### Tests
None. Manual verification.

#### Blocked by
B-008, B-009

#### Out of scope
Review and fix prompts (exercised in M3).

### B-011: M0 gate: Prove Squad on a local model

- Milestone: M0: Prove Squad on a local model
- Labels: `gate`, `area:runner`
- Assignee: @me

#### Summary
The M0 gate from spec section 27. M1 work can run alongside M0, but M2b does not start until this gate passes.

#### Spec
Sections: 27 (M0)
Requirements: None

#### Acceptance criteria
- [ ] V1 to V5 answered: B-006, B-008, B-009, B-007 and B-003 are closed with their answers recorded.
- [ ] V17 and V18 answered: B-004 and B-005 are closed with their answers recorded.
- [ ] At least two of three issues in B-010 end in a draft PR I'd consider merging.
- [ ] If not: repeat with Hybrid (Lead on a frontier model) before deciding on hardware. That needs a frontier key in `~/.copilot/providers.json` by hand. Foreman's own key setup is B-072.
- [ ] Hardware notes are ready for decision O2 (B-069).

#### Tests
None. Manual gate.

#### Blocked by
B-001, B-002, B-003, B-004, B-005, B-006, B-007, B-008, B-009, B-010

#### Out of scope
Anything in M1.

## M1: Skeleton and Watch mode

M1 build work can start while M0 is still running, because Watch mode doesn't need Squad on a local model.

### B-012: Scaffold the solution

- Milestone: M1: Skeleton and Watch mode
- Labels: `chore`, `area:ui`
- Assignee: none

#### Summary
The empty solution every later issue builds on: one Razor Pages project rooted at `Features/`, two test projects, shared build settings, the cut-down layout, an Inbox empty state, `/health`, CI that builds and tests, and the repository files. It adds no module code.

#### Spec
Sections: 16.1, 16.3, 16.4, 20.1, 21.4, 24, 25.2, appendix G
Requirements: NFR-13, TEST-01

#### Acceptance criteria
- [ ] `Foreman.sln` holds `src/Foreman` (ASP.NET Core Razor Pages, `net10.0`, `RootDirectory` set to `/Features`), `tests/Foreman.Tests` and `tests/Foreman.IntegrationTests` (xUnit). `Directory.Build.props` turns on nullable and warnings as errors. `Directory.Packages.props` pins exact versions. `global.json` pins SDK 10.0.405.
- [ ] `Program.cs` follows the htmxRazor setup in 16.1 (htmxRazor 2.1.2), listens on `http://127.0.0.1:5080` and maps `/health` (200). `/` redirects to `/Inbox`.
- [ ] `Features/Shared/_Layout.cshtml` is appendix G cut down to what works today (antiforgery meta tag and `htmx:configRequest` listener, theme attribute, toast container, components in use). `/Inbox` shows an `rhx-callout` with "Nothing needs you."
- [ ] `dotnet build` has zero warnings. `dotnet test` passes with the network off. `.github/workflows/build.yml` runs both on pull requests, with every action pinned to a commit SHA, in a job named `build-test`.
- [ ] `CLAUDE.md`, `README.md` (with the 21.4 privacy statement, naming MTPLX where it says Ollama), `LICENSE` (MIT), `CONTRIBUTING.md`, `SECURITY.md`, `.gitignore` and `.editorconfig` exist.

#### Tests
- Unit: one passing test, `NFR-13: solution builds and tests with dotnet alone`.
- Page integration: `TEST-01: Inbox returns 200 through WebApplicationFactory with no network`.

#### Blocked by
Nothing

#### Out of scope
`.squad/` changes, `sandbox/`, `factory/` scripts, `profiles/`, the data model, prompts and every module. The full gate workflow (B-043). The CSP nonce in the layout script (B-023).

### B-013: V16: Do the htmxRazor tags and attributes in the spec match the library?

- Milestone: M1: Skeleton and Watch mode
- Labels: `verify`, `area:ui`
- Assignee: @me

#### Summary
The spec uses several htmxRazor tags it hasn't seen in a published example, and assumes things about antiforgery, lazy tabs and drawers. The scaffold (B-012) is the first build against the real package. Every UI issue that uses an unconfirmed tag is blocked by this one.

#### Spec
Sections: 16.1, 16.4, 22 (V16), appendix G
Requirements: None (feeds FR-UI-02 and every screen)

#### Acceptance criteria
- [ ] Question: do `rhx-card`, `rhx-select`, `rhx-textarea`, `rhx-details`, `rhx-copy-button`, `rhx-relative-time`, `rhx-progress-bar` and `rhx-tag` exist with the attributes the spec uses? Does the library handle antiforgery, tab lazy-loading and opening a drawer from a table row on its own?
- [ ] Test: check each tag against htmxRazor's docs pages for 2.1.2, and render the M1 layout and Inbox. Check each component stylesheet name in appendix G against the package (`/_rhx/css/components/rhx-{component}.css`).
- [ ] Fallback: keep the small `htmx:configRequest` script and plain `hx-get` attributes. Since it's your library, file what's missing there.
- [ ] A table of each tag: exists (yes or no), attributes confirmed, notes. Posted as a comment.

#### Tests
None. Manual verification.

#### Blocked by
B-012

#### Out of scope
Adding missing features to htmxRazor itself.

### B-014: O4: Where do the scripted gates run?

- Milestone: M1: Skeleton and Watch mode
- Labels: `decision`, `area:ci`
- Assignee: @me

#### Summary
The CI gate workflow (B-043) and branch protection (B-045) depend on where the gates run. Decide before they are built.

#### Spec
Sections: 5 (D10), 26, 28 (O4)
Requirements: None

#### Acceptance criteria
- [ ] Options: GitHub-hosted runners (metered on private repos), or run by Foreman locally and posted as commit statuses.
- [ ] Lean: GitHub-hosted.
- [ ] Decision recorded in a comment. If it changes D10, the spec is revised first.

#### Tests
None.

#### Blocked by
Nothing

#### Out of scope
Building either option.

### B-015: O1: Product name

- Milestone: M1: Skeleton and Watch mode
- Labels: `decision`, `area:docs`
- Assignee: @me

#### Summary
The name has not been checked for conflicts on GitHub, NuGet or container registries. It must be settled before the 0.1 release at the M1 gate.

#### Spec
Sections: front matter ("Working name"), 28 (O1)
Requirements: None

#### Acceptance criteria
- [ ] Options: Foreman, or something else after a conflict check.
- [ ] Lean: Foreman.
- [ ] Conflict check done on GitHub, NuGet and container registries, with results in a comment.
- [ ] Decision recorded.

#### Tests
None.

#### Blocked by
Nothing

#### Out of scope
Renaming code, which would be its own issue if the name changes.

### B-016: O7: One repository or two for the open source project

- Milestone: M1: Skeleton and Watch mode
- Labels: `decision`, `area:docs`
- Assignee: @me

#### Summary
The 0.1 quick start (B-046) says where a sample factory lives. Decide before writing it.

#### Spec
Sections: 28 (O7)
Requirements: None

#### Acceptance criteria
- [ ] Options: Foreman alone, or Foreman plus a sample factory repository.
- [ ] Lean: one, with a `samples/` folder.
- [ ] Decision recorded.

#### Tests
None.

#### Blocked by
Nothing

#### Out of scope
Writing the sample.

### B-017: Create the Watch token

- Milestone: M1: Skeleton and Watch mode
- Labels: `human`, `area:github`
- Assignee: @me

#### Summary
Watch mode reads GitHub with its own read-only token. Watch mode's first real run, the V11 test and the M1 gate all need it.

#### Spec
Sections: 7.1 (FR-MODE-03), 18.2, 20.2
Requirements: None (used by FR-MODE-03)

#### Acceptance criteria
- [ ] A fine-grained personal access token limited to the two Watch repositories for the M1 gate, with repository permissions: Metadata read, Contents read, Issues read, Pull requests read, Commit statuses read, Actions read, Administration read (added by your decision so Watch mode can read required checks; spec 18.2 lists it only for the app token). No write permission.
- [ ] Stored with `dotnet user-secrets set "Foreman:GitHub:WatchToken" "<token>" --project src/Foreman`, or as the environment variable `Foreman__GitHub__WatchToken`. Never in a file in the repository.
- [ ] Expiry date recorded in a comment (not the token).

#### Tests
None.

#### Blocked by
Nothing

#### Out of scope
The app and sandbox tokens (B-019, B-071).

### B-018: Write the moka profile mapping

- Milestone: M1: Skeleton and Watch mode
- Labels: `human`, `area:sync`
- Assignee: @me

#### Summary
FR-SYNC-11 requires a `moka` profile, but the spec only gives the `squad` one. Someone has to decide how Moka's factory labels map to the seven display states. See Spec questions.

#### Spec
Sections: 9.4, appendix H (Moka reference)
Requirements: None (feeds FR-SYNC-11)

#### Acceptance criteria
- [ ] For each display state (`needs-human`, `needs-info`, `queued`, `building`, `in-review`, `ready`, `done`), the labels and PR facts that select it in Moka's factory, posted as a comment, or a decision to drop the `moka` profile from v1.
- [ ] `memory_paths`, `governance_paths` and `roster_file` for Moka's layout, or "none".

#### Tests
None.

#### Blocked by
Nothing

#### Out of scope
Writing the YAML file (B-034).

### B-019: Create the app token

- Milestone: M1: Skeleton and Watch mode
- Labels: `human`, `area:github`
- Assignee: @me

#### Summary
Foreman's own process needs a token that can write labels, comments and merges in Run mode. It is one of the fine-grained tokens in 18.2. It moved to M1 so V6 (B-020) can be tested with it. Scope it to the M0 throwaway repository and factory repositories, never to a Watch-mode repository (FR-MODE-03).

#### Spec
Sections: 18.2, 20.2
Requirements: None (used by SEC-TOK-01)

#### Acceptance criteria
- [ ] A fine-grained personal access token limited to the factory repositories, with repository permissions: Metadata read, Contents read and write, Issues read and write, Pull requests read and write, Commit statuses read, Actions read, Administration read.
- [ ] Stored with `dotnet user-secrets set "Foreman:GitHub:AppToken" "<token>" --project src/Foreman` or `Foreman__GitHub__AppToken`. Never in a file in the repository.
- [ ] Expiry date recorded in a comment (not the token).

#### Tests
None.

#### Blocked by
Nothing

#### Out of scope
The sandbox token (B-071).

### B-020: V6: Which fine-grained token permissions read check results and branch protection?

- Milestone: M1: Skeleton and Watch mode
- Labels: `verify`, `area:github`
- Assignee: @me

#### Summary
The spec places V6 in M2. It moved to M1 by your decision, because the M1 checks sync (B-031) depends on it.

#### Spec
Sections: 18.1, 18.2, 22 (V6)
Requirements: None (feeds FR-GATE-02)

#### Acceptance criteria
- [ ] Question: which fine-grained token permissions let me read check results and branch protection?
- [ ] Test: call the GraphQL check rollup query from 18.1 and `GET /repos/{o}/{r}/branches/main/protection` with the Watch token and the app token, and read `x-accepted-github-permissions` on each response.
- [ ] Fallback if no: fall back to commit statuses, or enter required check names by hand in Settings.
- [ ] Answer recorded with the permission names, and whether the Watch token can read branch protection.

#### Tests
None. Manual verification.

#### Blocked by
B-017, B-019

#### Out of scope
Changing the token permission tables in the spec (that's yours to do after the answer).

### B-021: Configuration: options, data directory and secrets

- Milestone: M1: Skeleton and Watch mode
- Labels: `chore`, `area:data`
- Assignee: none

#### Summary
Bind the `Foreman` section of appsettings to typed options, resolve the data directory the same way on every OS and read secrets only from user secrets or environment variables. Every module needs this.

#### Spec
Sections: 17.2, 20.1, 20.2
Requirements: NFR-09

#### Acceptance criteria
- [ ] `appsettings.json` holds the 20.1 defaults (except values that are later issues' business), bound to options classes that are validated at startup. The 20.1 `Ollama` section becomes `LocalModel` for MTPLX: `BaseUrl`, `SandboxBaseUrl`, builder and reviewer model ids and context windows (see Spec questions). The defaults in `appsettings.json` are `http://127.0.0.1:8000` and `.../v1`; your Studio's tailnet URL goes in user secrets or environment variables, not in the repository, because it names your private network.
- [ ] `DataDir` expands environment variables. When it is unset or the variable doesn't exist on this OS, it falls back to the OS's local application data folder plus `Foreman`. The `logs/`, `work/`, `providers/` and `app-logs/` folders are created on start.
- [ ] Secret keys from 20.2, plus `Foreman:LocalModel:ApiKey` (optional, for MTPLX), are read only from configuration (user secrets or environment), and a test proves `appsettings.json` contains none of them.
- [ ] No path is hard-coded with a separator. Paths are built with `Path.Combine`.

#### Tests
- Unit: `NFR-09: DataDir falls back to local app data when the variable is missing`, `NFR-09: DataDir expands environment variables`.
- Unit: `FR-SET-02: appsettings contains no secret keys`.

#### Blocked by
B-012

#### Out of scope
The Tokens tab (B-040). Logging (B-022).

### B-022: Structured JSON app logs with retention

- Milestone: M1: Skeleton and Watch mode
- Labels: `chore`, `area:data`
- Assignee: none

#### Summary
The app writes its own logs as JSON lines under `{DataDir}/app-logs/`, kept 14 days. A correlation scope is ready for jobs to use later. The OpenTelemetry exporter is optional and off.

#### Spec
Sections: 17.2, 20.1 (Retention), 23
Requirements: NFR-10

#### Acceptance criteria
- [ ] App logs are written as JSON lines to `{DataDir}/app-logs/`, one file per day.
- [ ] Files older than `Retention:AppLogDays` (default 14) are deleted on start and daily.
- [ ] A logging scope carries a correlation id. Log lines inside the scope include it.
- [ ] An OpenTelemetry exporter can be turned on by configuration and is off by default. It adds no package unless the PR gives a reason (section 24 dependency rule).

#### Tests
- Unit: `NFR-10: log line is valid JSON with the correlation id inside a scope`, `NFR-10: logs older than retention are deleted` (with a fake `TimeProvider`).

#### Blocked by
B-021

#### Out of scope
Job log files and scrubbing (B-052).

### B-023: Loopback-only binding, Content-Security-Policy and no CORS

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:security`
- Assignee: none

#### Summary
The dashboard can merge code later, so it must refuse to listen beyond localhost and must not let model output run script. This adds the startup refusal, a strict CSP with a per-request nonce for the one inline script, and an outbound-host check.

#### Spec
Sections: 20.3 (step 2), 21.2 (T9, T10), 23
Requirements: NFR-11

#### Acceptance criteria
- [ ] The app refuses to start when a configured URL isn't a loopback address, unless `Foreman:AllowNonLoopback` is `true`. The error names the URL.
- [ ] Every response carries a Content-Security-Policy that allows script only from self and from a per-request nonce. The layout's antiforgery listener uses that nonce.
- [ ] No CORS policy is registered, and a cross-origin preflight gets no `Access-Control-Allow-*` header.
- [ ] Every named `HttpClient` the app registers targets only the configured GitHub API host or the configured MTPLX address.

#### Tests
- Unit: `NFR-11: registered HttpClients target only GitHub and MTPLX`, `T9: startup refuses a non-loopback URL`.
- Page integration: `T10: responses carry a CSP with a nonce that matches the layout script`, `T9: preflight gets no CORS headers`.

#### Blocked by
B-021

#### Out of scope
Antiforgery on POSTs (B-025). Encoding agent text (B-039, B-041).

### B-024: Database and audit writer

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:data`
- Assignee: none

#### Summary
SQLite through EF Core with migrations applied at startup, plus the tables M1 needs (Repositories, Settings, Notices, AuditLog) and the `AuditWriter` every later action uses. The remaining tables arrive with the features that use them.

#### Spec
Sections: 16.11, 17.1, 17.2, 20.3 (step 1), appendix B
Requirements: None (base for FR-PIPE-03, FR-GH-04)

#### Acceptance criteria
- [ ] `ForemanDbContext` uses SQLite at `{DataDir}/foreman.db`, with an initial migration that creates Repositories, Settings, Notices and AuditLog as in 17.1. Migrations apply at startup.
- [ ] All times are stored as UTC and come from the injected `TimeProvider`.
- [ ] `AuditWriter` writes one AuditLog row per call, using only the action names in appendix B (an unknown name throws).
- [ ] The Settings table refuses keys that match the secret names in 20.2.

#### Tests
- Module integration (in-memory SQLite): migrations apply on an empty database, `AuditWriter` writes the row fields, unknown action names throw, `FR-SET-01: Settings table refuses secret keys`.

#### Blocked by
B-021

#### Out of scope
Snapshot tables (B-029, B-030, B-031). WorkItems and Jobs (B-048, B-051). The Audit screen (B-112).

### B-025: Shared layout: rail counts, footer, toasts, partial responses and antiforgery

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
The frame every screen sits in: the left rail with self-refreshing count badges, the top bar, the footer with last sync time, queue state and repository filter, the toast container, and the rules that every htmx handler returns a partial and every POST validates antiforgery.

#### Spec
Sections: 16.1, 16.2, appendix G
Requirements: FR-UI-01, FR-UI-02, FR-UI-03, FR-UI-05, FR-UI-09

#### Acceptance criteria
- [ ] The rail lists Inbox, Plans, Review, Memory, Floor, New Work and Settings. Count badges come from one routable NavCounts handler under `Features/Shared` and refresh every 15 seconds only while the tab is visible.
- [ ] The footer on every screen shows the last successful sync time, the queue state (idle until the queue exists) and the current repository filter. The top bar holds the repository filter (All, or one repository).
- [ ] A shared helper returns a partial for htmx requests and the full page for a normal GET of the same URL.
- [ ] Antiforgery validation is on for every POST globally. A POST without the token gets 400.
- [ ] A success toast helper is in place and the layout holds one toast container.

#### Tests
- Page integration: `FR-UI-01: htmx request gets a partial, plain GET gets the full page`, `FR-UI-02: POST without antiforgery token returns 400`, `FR-UI-03: NavCounts wrapper polls every 15s only when visible`, `FR-UI-09: footer shows last sync, queue state and repository filter`, `FR-UI-05: toast helper sets the toast header`.

#### Blocked by
B-013, B-024

#### Out of scope
Theme toggle, keyboard checks and the command palette (B-026). Real counts for Plans and Review (they read zero until their screens exist).

### B-026: Theme toggle, keyboard access and command palette

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Light and dark themes remembered in a cookie, keyboard-only use with accessible names, and the Ctrl+K command palette listing the screens. This sets the accessibility baseline every later screen keeps.

#### Spec
Sections: 16.1 (Theme), 16.2, 23
Requirements: FR-UI-08, NFR-08, NFR-12

#### Acceptance criteria
- [ ] The theme toggle switches `data-rhx-theme` and stores the choice in a cookie that the next page render reads.
- [ ] Every control on the layout and Inbox has an accessible name, a visible focus style and can be reached with Tab.
- [ ] `rhx-command-palette` opens with Ctrl+K and lists the screens and the New Work action. Open work items are added in M2.
- [ ] The README states the supported browsers (current Chrome, Edge, Firefox, Safari). A manual check on each is recorded in the PR.

#### Tests
- Page integration: `FR-UI-08: every interactive element on the layout has an accessible name` (AngleSharp), `NFR-08: focusable elements are not removed from tab order`, theme cookie is read on the next render.

#### Blocked by
B-025

#### Out of scope
Colour-contrast tooling. Palette entries for actions that don't exist yet.

### B-027: Read-only GitHub client with recorded fixtures

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:github`
- Assignee: none

#### Summary
The GitHub client interface that Sync uses, a read-only implementation for Watch mode, and the replay handler that lets every later test run offline against recorded responses.

#### Spec
Sections: 7.1, 9.2, 18.1, 24, 25.1
Requirements: FR-MODE-03, FR-SYNC-07

#### Acceptance criteria
- [ ] `IGitHubClient` covers the read calls in 18.1. The implementation uses Octokit where it supports conditional requests and raw `HttpClient` where it doesn't. The PR says which.
- [ ] A recorded-fixture `HttpMessageHandler` replays responses from `tests/Fixtures/github/` and fails a test on any unrecorded request.
- [ ] In Watch mode the client allows GET and GraphQL queries only. Any other verb, or a GraphQL mutation, throws before it is sent.
- [ ] No request header, token or authorization value is ever logged or stored.

#### Tests
- Unit: `FR-MODE-03: Watch client refuses POST, PATCH, PUT, DELETE and GraphQL mutations`, `FR-SYNC-07: no log line contains the authorization header or token`.
- Module integration: replay handler serves a recorded issues list and fails on an unknown URL.

#### Blocked by
B-021

#### Out of scope
Write calls (B-049). Rate limit handling (B-036).

### B-028: Settings: Repositories tab

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Add a repository by `owner/name` and see the list. A new repository starts in Watch mode. This is the first screen that writes to the database, and Sync needs it to have anything to sync.

#### Spec
Sections: 7.1, 16.10 (Repositories), 17.1
Requirements: FR-MODE-01

#### Acceptance criteria
- [ ] `/Settings` shows an `rhx-tab-group` with the Repositories tab. Other tabs arrive in their own issues.
- [ ] Add by `owner/name` checks that the repository exists through the GitHub client, stores its default branch and privacy, and records `repo.mode.changed` or `settings.changed` in AuditLog.
- [ ] A new repository is in Watch mode and LocalOnly, with the `squad` profile and squash merge.
- [ ] Each repository row shows its app mode, profile and last sync time. A bad name or a repository the token can't read shows a validation message and stores nothing.

#### Tests
- Page integration: `FR-MODE-01: new repository defaults to Watch`, `FR-MODE-01: repository has exactly one app mode`, invalid name returns 422 with a message, POST without antiforgery returns 400.

#### Blocked by
B-024, B-025, B-027

#### Out of scope
Switching to Run (B-092). Model mode (B-120). Readiness checks (B-089).

### B-029: Sync issues on an interval with ETags

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:sync`
- Assignee: none

#### Summary
A hosted background service that syncs open issues (and those closed in the last 14 days) for each repository, one at a time, using ETags so an unchanged repository costs almost nothing. Pages then read the local copy and never call GitHub while rendering.

#### Spec
Sections: 9.1, 9.2, 16.3 (`/health`), 17.1 (Issues)
Requirements: FR-SYNC-01, FR-SYNC-02, FR-SYNC-05, NFR-07

#### Acceptance criteria
- [ ] The Issues snapshot table holds the fields in 17.1. Sync runs per repository, one at a time, every `Sync:IntervalSeconds` (default 300).
- [ ] List requests send the saved ETag, and a 304 changes nothing locally.
- [ ] A failed sync changes no stored state, logs the error, sets `LastSyncError` and retries next interval. The footer shows the last good sync time.
- [ ] `/health` returns 200 with the last sync time.
- [ ] Over recorded fixtures, five unchanged repositories cost under 300 requests per hour at the default interval.

#### Tests
- Module integration (fake clock, replay handler): `FR-SYNC-01: syncs repositories one at a time on the interval`, `FR-SYNC-02: sends If-None-Match and treats 304 as no change`, `FR-SYNC-05: failed sync leaves snapshots unchanged and records the error`, `NFR-07: five unchanged repositories use under 300 requests per hour`.
- Page integration: `/health` returns the last sync time.

#### Blocked by
B-027, B-028

#### Out of scope
Pull requests (B-030). Comments (B-056). Rate limit backoff (B-036).

### B-030: Sync pull requests, changed files and diffs, linked to issues

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:sync`
- Assignee: none

#### Summary
Sync open pull requests (and those merged in the last 14 days) with their changed files, and the diff for PRs in review, capped at 2 MB. Each PR is linked to its issue, which Review and Memory need.

#### Spec
Sections: 9.1, 9.3, 17.1 (PullRequests), 18.1
Requirements: FR-SYNC-09

#### Acceptance criteria
- [ ] The PullRequests snapshot table holds the fields in 17.1, synced with ETags.
- [ ] Changed files are stored for every synced PR. The unified diff is stored for open PRs and truncated at 2 MB with a truncation flag.
- [ ] A PR is linked to an issue when its head branch matches `squad/{issue-number}-*` or its body contains `Fixes #{n}` or `Closes #{n}`.
- [ ] A PR that matches nothing is kept but shown unlinked.

#### Tests
- Unit: `FR-SYNC-09: links by squad/{n}- branch`, `FR-SYNC-09: links by Fixes #n and Closes #n in the body`, `FR-SYNC-09: unrelated PR stays unlinked`.
- Module integration: diff over 2 MB is truncated and flagged.

#### Blocked by
B-029

#### Out of scope
Checks and threads (B-031). Creating work items (B-057).

### B-031: Sync checks, review threads and required checks

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:sync`
- Assignee: none

#### Summary
Read each PR's check rollup and unresolved thread count through GraphQL, and the default branch's required checks from branch protection. This defines "checks green", which the Review list, the profiles and later the merge gate use.

#### Spec
Sections: 9.1, 15.1, 17.1 (CheckRuns), 18.1, 18.2
Requirements: FR-GATE-02

#### Acceptance criteria
- [ ] The CheckRuns snapshot table holds each check's name, status, conclusion and URL per head SHA. `UnresolvedThreads` is stored on the PR.
- [ ] Required check names from branch protection are stored in `RequiredChecksJson`.
- [ ] "Checks green" is true only when every required check has conclusion `success` for the current head SHA.
- [ ] When branch protection can't be read (for example a token without Administration read), required checks show as "unknown" and "checks green" is never true. See Spec questions.

#### Tests
- Unit: `FR-GATE-02: green only when every required check succeeded on the head SHA`, `FR-GATE-02: unknown required checks are never green`, `FR-GATE-02: a check on an older SHA doesn't count`.
- Module integration: GraphQL rollup fixture parses into CheckRuns.

#### Blocked by
B-030, B-020

#### Out of scope
The Checks tab (B-102). Hand-entered required checks (only if V6's fallback is chosen).

### B-032: Sync .squad/team.md and .squad/config.json

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:sync`
- Assignee: none

#### Summary
Read the roster and Squad config from each repository's default branch. The Memory flags need the agent names, and the drift check needs the config.

#### Spec
Sections: 9.1, 17.1 (RosterJson, SquadConfigJson), 19.2
Requirements: None (feeds FR-MEM-03, FR-ROUTE-06)

#### Acceptance criteria
- [ ] On each sync, `.squad/team.md` and `.squad/config.json` are read from the default branch with the contents API (ETag where available).
- [ ] Agent names parsed from the roster table are stored in `RosterJson`. The raw config is stored in `SquadConfigJson`.
- [ ] A missing file stores null and doesn't fail the sync.

#### Tests
- Unit: roster parser reads names from the Members table of a recorded `team.md`, and returns an empty list for a malformed one.
- Module integration: a missing file leaves the sync successful.

#### Blocked by
B-029

#### Out of scope
Interpreting the config (B-091). Showing `routing.md` in Settings.

### B-033: Watch-mode profiles: squad profile, custom template and repository override

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:sync`
- Assignee: none

#### Summary
In Watch mode there are no jobs, so each issue's display state comes from a YAML profile that maps labels and PR facts. This ships the `squad` profile, a commented `custom` template and the `.github/foreman.yaml` override.

#### Spec
Sections: 9.4
Requirements: FR-SYNC-10, FR-SYNC-11

#### Acceptance criteria
- [ ] `profiles/squad.yaml` and a commented `profiles/custom.yaml` ship with the app, loaded with YamlDotNet.
- [ ] The evaluator maps an issue (labels, linked PR, checks, open threads) to one of `needs-human`, `needs-info`, `queued`, `building`, `in-review`, `ready`, `done`. Rules are tried in file order, `done` is a closed issue or merged PR, and an item no rule matches shows as "no state". See Spec questions.
- [ ] Label wildcards such as `squad:*` work in `any_labels`, `all_labels` and `none_labels`.
- [ ] A repository's `.github/foreman.yaml` on the default branch overrides its profile. An invalid file falls back to the chosen profile and raises a notice.

#### Tests
- Unit: `FR-SYNC-10: each squad profile rule maps its example to the right state`, `FR-SYNC-10: first matching rule wins`, `FR-SYNC-10: wildcard none_labels excludes squad:lead`, `FR-SYNC-11: repository override replaces the profile`, `FR-SYNC-11: invalid override falls back`.

#### Blocked by
B-030, B-031

#### Out of scope
The `moka` profile (B-034).

### B-034: Ship the moka profile

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:sync`
- Assignee: none

#### Summary
Add `profiles/moka.yaml` from the mapping decided in B-018, so the second profile FR-SYNC-11 requires is real.

#### Spec
Sections: 9.4
Requirements: FR-SYNC-11

#### Acceptance criteria
- [ ] `profiles/moka.yaml` encodes the mapping from B-018 exactly, or the profile is removed from the requirement on Woody's decision.
- [ ] Settings lets a repository pick `moka`.

#### Tests
- Unit: `FR-SYNC-11: moka profile maps each example from B-018 to its state`.

#### Blocked by
B-018, B-033

#### Out of scope
Any other profile.

### B-035: Floor board in Watch mode

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
The first view of whether a factory is moving: a read-only kanban with one card per issue. In Watch mode the columns are the profile's display states, because there are no work item states. See Spec questions.

#### Spec
Sections: 7.1, 9.4, 16.9 (Board)
Requirements: None (displays FR-SYNC-10)

#### Acceptance criteria
- [ ] `/Floor` renders an `rhx-kanban` with one column per display state and one read-only card per synced issue. Drag and drop isn't wired.
- [ ] A card shows issue number and title, repository, owner label, age in state (`rhx-relative-time`) and a link to the issue on GitHub.
- [ ] `done` cards older than `Retention:DoneCardsDays` (default 7) are hidden.
- [ ] The board refreshes itself every 15 seconds while visible and respects the repository filter.

#### Tests
- Page integration: board groups fixture issues into the right columns, done cards older than 7 days are hidden, the board partial is returned for htmx requests.

#### Blocked by
B-013, B-025, B-033

#### Out of scope
Run-mode columns from 16.9, the now-running panel and the queue (M2).

### B-036: Rate limit handling

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:github`
- Assignee: none

#### Summary
Record every response's rate limit headers, back off when GitHub says to, and slow down when the budget runs low. Floor shows the remaining count and a warning.

#### Spec
Sections: 9.2, 16.9 (Status strip), 18.3
Requirements: FR-GH-01, FR-GH-02, FR-SYNC-04

#### Acceptance criteria
- [ ] The remaining count, limit and reset time from every response are recorded and shown on Floor.
- [ ] A 403 or 429 with a retry-after value pauses all GitHub calls for that long.
- [ ] Below 500 remaining (`Sync:LowRateLimitThreshold`), the sync interval doubles until the reset, and Floor shows a warning.

#### Tests
- Module integration (fake clock): `FR-GH-01: rate limit headers are recorded from every response`, `FR-GH-02: 429 with retry-after pauses every call for that long`, `FR-SYNC-04: interval doubles below 500 remaining and returns after reset`.
- Page integration: `FR-SYNC-04: Floor shows the low rate limit warning`.

#### Blocked by
B-029, B-035

#### Out of scope
Retrying write calls (B-049).

### B-037: Inbox notices

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Inbox shows Notices (items that aren't work items) in a data table with a detail drawer and Dismiss. In M1 this is the only kind of Inbox row. Work item rows arrive in M2.

#### Spec
Sections: 16.4, 17.1 (Notices)
Requirements: None (base for FR-SET-03, FR-RUN-06, FR-ROUTE-06 notices)

#### Acceptance criteria
- [ ] `/Inbox` lists undismissed notices in an `rhx-data-table` with columns Kind, Repository, Item, Reason, Age, oldest first.
- [ ] Clicking a row opens an `rhx-drawer` loaded through `OnGetDetail`.
- [ ] Dismiss (`OnPostDismiss`) sets `DismissedAt` and the row disappears within one refresh.
- [ ] With no rows, the "Nothing needs you." callout shows. The Inbox count badge matches the row count.

#### Tests
- Page integration: list sorts oldest first, detail returns a partial, Dismiss requires antiforgery and hides the row, empty state shows with no notices.

#### Blocked by
B-013, B-025

#### Out of scope
Blocked and failed work item rows (B-061).

### B-038: Review list (read-only)

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
A table of open PRs with their checks state, memory badge and age, so I can see review work in a Watch-mode repository. Findings and fix rounds appear once M3 produces them.

#### Spec
Sections: 7.1, 15.1, 16.7 (List)
Requirements: None (displays FR-GATE-02)

#### Acceptance criteria
- [ ] `/Review` shows an `rhx-data-table` with PR, repository, issue, checks badge, memory badge (if any memory path changed), age. Findings and fix round columns are empty in Watch mode.
- [ ] The checks badge uses the "checks green" rule from B-031, including "unknown".
- [ ] Rows link to the PR on GitHub. All text from GitHub is encoded.

#### Tests
- Page integration: list shows fixture PRs with the right checks badge, unknown required checks show "unknown", PR titles are encoded.

#### Blocked by
B-013, B-031, B-033

#### Out of scope
The Review detail page (B-100 and later). The `ready-to-merge` sort (M3).

### B-039: Memory screen (read-only)

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:memory`
- Assignee: none

#### Summary
List PRs that change Squad memory or governance files and show each changed file as a plain-text diff. This is the first screen that shows agent-written text, so it sets the encoding rule every later screen reuses.

#### Spec
Sections: 9.4 (`memory_paths`, `governance_paths`), 15.3, 16.8, appendix E
Requirements: FR-MEM-01, FR-MEM-06, FR-UI-06

#### Acceptance criteria
- [ ] For each open PR, changed files are classified as memory (profile `memory_paths`) or governance (profile `governance_paths` plus every path the guardrail script treats as governance). See Spec questions.
- [ ] `/Memory` lists PRs with any memory change: PR, files changed, status (Unread in Watch mode).
- [ ] `OnGetFile(id, path)` shows the file's added and removed lines as a diff, HTML-encoded, in a preformatted block. Never Markdown, never HTML.
- [ ] Governance changes show under "Governance files (blocked by the guardrail check)" with no Acknowledge button.
- [ ] A shared partial renders agent or GitHub text encoded and preformatted. Later screens reuse it.

#### Tests
- Unit: `FR-MEM-01: classifies decisions.md as memory and routing.md as governance`.
- Page integration: `FR-MEM-06: memory diff is shown encoded in a pre block`, `FR-UI-06: agent text partial encodes markup`.

#### Blocked by
B-013, B-030, B-033

#### Out of scope
Flags (B-106). Acknowledge (B-107). Revert (B-109). File history timeline (B-108).

### B-040: Settings: Tokens tab and expiry notices

- Milestone: M1: Skeleton and Watch mode
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Show each token's status (set or not, the login it belongs to, the permissions found and the expiry) without ever showing the value, and raise an Inbox notice before one expires.

#### Spec
Sections: 16.10 (Tokens), 18.1 (Who am I), 20.2
Requirements: FR-SET-01, FR-SET-02, FR-SET-03

#### Acceptance criteria
- [ ] The Tokens tab shows, for the Watch, app and sandbox tokens: set or not set, the login (`GET /user`), the permissions in `x-accepted-github-permissions` and the expiry date when GitHub reports one.
- [ ] No token value, or any part of one, reaches the browser or SQLite.
- [ ] For a token that isn't set, the tab shows the exact `dotnet user-secrets set` command and the environment variable name from 20.2. There is no input field for a secret.
- [ ] A token within 14 days of expiry raises one Inbox notice (not one per sync).

#### Tests
- Page integration: `FR-SET-01: rendered Tokens tab contains no token characters`, `FR-SET-02: unset token shows the user-secrets command and no input`.
- Module integration: `FR-SET-03: token 13 days from expiry raises one notice`, `FR-SET-01: no secret is written to SQLite`.

#### Blocked by
B-027, B-037

#### Out of scope
The frontier key status (B-088). Token readiness rules (B-089).

### B-041: Encoding tests for agent and GitHub text

- Milestone: M1: Skeleton and Watch mode
- Labels: `test`, `area:security`
- Assignee: none

#### Summary
The security test the spec requires: post hostile agent-written text through the fixtures and assert that every M1 screen renders it only in encoded form. Later screens add their own cases to the same test.

#### Spec
Sections: 16.1 (FR-UI-06), 21.2 (T10), 25.2
Requirements: TEST-03

#### Acceptance criteria
- [ ] A fixture issue, PR and memory file contain a `<script>` tag, an `<img onerror>` tag, a Markdown image link and an `hx-get` attribute.
- [ ] Inbox, Floor, Review list and Memory are rendered with those fixtures. Each payload appears only encoded, and the DOM has no element or attribute it would create.
- [ ] The test is written so a later screen adds itself with one line.

#### Tests
- Page integration: `TEST-03: Memory renders hostile text encoded`, `TEST-03: Review list renders hostile text encoded`, `TEST-03: Floor renders hostile text encoded`, `TEST-03: Inbox renders hostile text encoded`.

#### Blocked by
B-035, B-037, B-038, B-039

#### Out of scope
Plans and Review detail (they add cases in B-060 and B-101).

### B-042: Gate scripts: test-integrity and guardrail-files

- Milestone: M1: Skeleton and Watch mode
- Labels: `chore`, `area:ci`
- Assignee: none

#### Summary
The two shell scripts from appendix E that fail a PR when tests are weakened or an agent touches governance files. They are a draft, so this checks them against cases before they become required checks.

#### Spec
Sections: 21.2 (T3, T12), 26.1, appendix E
Requirements: FR-ROUTE-07

#### Acceptance criteria
- [ ] `factory/test-integrity.sh` fails on a deleted test file, a newly skipped test (`Skip =`) and fewer added than removed assertions, and passes otherwise.
- [ ] `factory/guardrail-files.sh` fails a `squad/*` branch that changes any governance path, including `.squad/config.json`, and skips every other branch.
- [ ] Both scripts are run against temporary git repositories by tests in the suite, which need only bash and git (offline).
- [ ] Any change from the appendix E draft is explained in the PR.

#### Tests
- Module integration: `FR-ROUTE-07: guardrail fails a squad branch that changes .squad/config.json`, `FR-ROUTE-07: guardrail skips feat branches`, test-integrity fails on a deleted test file, a new `Skip =` and dropped assertions.

#### Blocked by
B-012

#### Out of scope
The workflow that runs them (B-043).

### B-043: factory-gates.yml with every required check

- Milestone: M1: Skeleton and Watch mode
- Labels: `chore`, `area:ci`
- Assignee: none

#### Summary
The gate workflow from section 26: `build-test`, `test-integrity`, `guardrail-files`, `gitleaks`, `semgrep` and `osv-scanner`, each pinned to a commit SHA looked up at the time. It replaces the scaffold's `build.yml` job so the required check names stay stable.

#### Spec
Sections: 5 (D10), 21.2 (T8), 26
Requirements: None (runs FR-ROUTE-07 and TEST-01 in CI)

#### Acceptance criteria
- [ ] `.github/workflows/factory-gates.yml` has the six jobs with the names in 26.1, on pull requests to `main`, with `permissions: contents: read`.
- [ ] Every action is pinned to a full commit SHA that was looked up, with the version in a comment. `setup-dotnet` reads `global.json`.
- [ ] `build-test` runs build, test and `dotnet list package --vulnerable --include-transitive`. The scaffold's `build.yml` is removed in the same PR.
- [ ] Any scanner that needs a license, a token or sends data off the runner (for example Semgrep's `--config auto` needs metrics) is called out in the PR, with the choice made.
- [ ] All six checks pass on the PR itself.

#### Tests
- None in the suite. The PR shows six green checks.

#### Blocked by
B-014, B-042

#### Out of scope
`codeql.yml` (see Spec questions). Branch protection (B-045).

### B-044: V11: Do 304 responses avoid the rate limit for these list calls?

- Milestone: M1: Skeleton and Watch mode
- Labels: `verify`, `area:sync`
- Assignee: @me

#### Summary
FR-SYNC-02 says 304 responses to conditional requests don't count against the rate limit [Likely]. Sync lands in M1, so this is placed here. If the answer is no, the sync interval gets longer.

#### Spec
Sections: 9.2, 22 (V11), 23 (NFR-07)
Requirements: None (feeds FR-SYNC-02, NFR-07)

#### Acceptance criteria
- [ ] Question: do 304 responses avoid the rate limit for the issues and pulls list calls?
- [ ] Test: with the Watch token, call `GET /repos/{o}/{r}/issues?state=all` once, save the ETag, call again with `If-None-Match`, and compare `x-ratelimit-remaining` before and after. Repeat for `/pulls`.
- [ ] Fallback if no: lengthen the sync interval so NFR-07 still holds.
- [ ] Answer and the header values recorded in a comment.

#### Tests
None. Manual verification.

#### Blocked by
B-017

#### Out of scope
GraphQL rate limits.

### B-045: Turn on branch protection for Foreman's main branch

- Milestone: M1: Skeleton and Watch mode
- Labels: `human`, `area:ci`
- Assignee: @me

#### Summary
M1 includes branch protection on Foreman's own repository, requiring the gate checks. Only the repository owner can set it.

#### Spec
Sections: 4.3, 26.1, 27 (M1)
Requirements: None

#### Acceptance criteria
- [ ] Branch protection (or a ruleset) on `main` requires a pull request and the six status checks from 26.1: `build-test`, `test-integrity`, `guardrail-files`, `gitleaks`, `semgrep`, `osv-scanner`.
- [ ] Force pushes and branch deletion are blocked on `main`.
- [ ] A screenshot or the `gh api repos/cwoodruff/Foreman/branches/main/protection` output is posted as a comment.

#### Tests
None.

#### Blocked by
B-043

#### Out of scope
Protection on factory repositories (B-073).

### B-046: Watch mode quick start for the 0.1 release

- Milestone: M1: Skeleton and Watch mode
- Labels: `docs`, `area:docs`
- Assignee: none

#### Summary
The M1 gate is the first open source release, so the README needs to get a stranger from clone to a working Watch-mode dashboard.

#### Spec
Sections: 7.1, 9.4, 18.2, 20, 21.4
Requirements: None

#### Acceptance criteria
- [ ] The README covers: prerequisites, the Watch token and its exact permissions, storing it with user secrets, adding a repository, choosing a profile and writing `.github/foreman.yaml`.
- [ ] It states Watch mode writes nothing to GitHub, and keeps the 21.4 privacy statement.
- [ ] It names the product as decided in B-015 and the sample location as decided in B-016.
- [ ] Plain words, no em-dashes, no emojis.

#### Tests
None.

#### Blocked by
B-015, B-016, B-034, B-040

#### Out of scope
Run-mode setup (B-093).

### B-047: M1 gate: Skeleton and Watch mode

- Milestone: M1: Skeleton and Watch mode
- Labels: `gate`, `area:ci`
- Assignee: @me

#### Summary
The M1 gate from spec section 27. Passing it is the 0.1 release.

#### Spec
Sections: 27 (M1)
Requirements: None

#### Acceptance criteria
- [ ] Foreman matches GitHub for one week across two repositories without a manual fix. Keep a short daily note in a comment.
- [ ] The test suite runs offline (network off, no token, no MTPLX, no container runtime).
- [ ] V6 (B-020), V11 (B-044) and V16 (B-013) are answered.
- [ ] 0.1 (Watch mode) is tagged and released.

#### Tests
None. Manual gate.

#### Blocked by
B-012, B-013, B-014, B-015, B-016, B-017, B-018, B-019, B-020, B-021, B-022, B-023, B-024, B-025, B-026, B-027, B-028, B-029, B-030, B-031, B-032, B-033, B-034, B-035, B-036, B-037, B-038, B-039, B-040, B-041, B-042, B-043, B-044, B-045, B-046

#### Out of scope
Anything in M2.

## M2a: Queue and fake runner

The first half of the spec's M2, split off by your decision. M2a waits for the M1 gate. It needs no sandbox and no Squad on a local model, so it can run while M0 and the M2b decisions are still open.

### B-048: Work item state machine

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:pipeline`
- Assignee: none

#### Summary
The WorkItems table and the transition table as data, so state only changes through listed transitions and every change leaves one audit row. Everything in Run mode builds on this.

#### Spec
Sections: 8.2, 8.3, 8.4, 17.1 (WorkItems), 25.1
Requirements: FR-PIPE-02, FR-PIPE-03

#### Acceptance criteria
- [ ] The WorkItems table from 17.1, with a migration.
- [ ] Every row of 8.4, plus the rows listed under Spec questions (each citing its source), is one entry in a transition table. Side effects are named, not run, by the state machine.
- [ ] An unlisted (from, trigger) pair is refused and logged as an error. State is unchanged.
- [ ] Every transition writes one AuditLog row with old state, new state, trigger and actor (`system` or `user`).

#### Tests
- Unit: `FR-PIPE-02: every row of the transition table is accepted` (one case per row), `FR-PIPE-02: every unlisted state and trigger pair is refused`, `FR-PIPE-03: each transition writes one audit row with from, to, trigger and actor`.

#### Blocked by
B-024

#### Out of scope
Running side effects (each feature issue wires its own).

### B-049: GitHub write path

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:github`
- Assignee: none

#### Summary
The write calls Run mode needs (labels, comments, label creation), each preceded by an intent record and followed by a result record, audited, and retried only on 5xx. It refuses `priority:p0` and any write in Watch mode.

#### Spec
Sections: 8.6, 18.1, 18.3, 23
Requirements: FR-GH-03, FR-GH-04, NFR-06, FR-PIPE-10

#### Acceptance criteria
- [ ] Add and remove labels, post a comment and create a label, using the app token.
- [ ] Before each write an intent record is stored. After it, a result record. On start, an intent with no result raises an Inbox notice "unknown result, check GitHub" and is never retried silently.
- [ ] A failed write is not retried, except a 5xx, which is retried once after 5 seconds. The work item's state changes only after the write succeeds.
- [ ] Every write is recorded in AuditLog with endpoint, target and response status.
- [ ] Adding `priority:p0` throws. Any write for a Watch-mode repository throws.

#### Tests
- Module integration (replay handler, fake clock): `FR-GH-03: 422 is not retried`, `FR-GH-03: 502 is retried once after 5 seconds`, `FR-GH-04: every write leaves an audit row with status`, `NFR-06: intent without result raises an unknown-result notice on start`, `FR-PIPE-10: adding priority:p0 is refused`.

#### Blocked by
B-027, B-037, B-048

#### Out of scope
Merge, ready-for-review and revert calls (M3).

### B-050: Author allowlist

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:intake`
- Assignee: none

#### Summary
The rule that decides whether an issue may enter the factory: an allowlist of logins, global or per repository, with my login by default, bots only one issue at a time, and `go:no` or human-assigned issues skipped.

#### Spec
Sections: 10, 17.1 (AllowedAuthors)
Requirements: FR-INTAKE-01, FR-INTAKE-02, FR-INTAKE-03, FR-INTAKE-04

#### Acceptance criteria
- [ ] The AllowedAuthors table with a unique (RepositoryId, Login). The app token's login is added globally on first run.
- [ ] An issue is eligible only if its author is on the global or repository list, or that single issue was allowed.
- [ ] A login ending in `[bot]` is never eligible through the list, only one issue at a time.
- [ ] An issue labeled `go:no` or assigned to a human is reported as "skip, HumanOwned".

#### Tests
- Unit: `FR-INTAKE-01: own login is on the list by default`, `FR-INTAKE-02: author on the repository list is eligible`, `FR-INTAKE-02: single allowed issue is eligible`, `FR-INTAKE-03: bot on the list is not eligible`, `FR-INTAKE-04: go:no issue is skipped as HumanOwned`.

#### Blocked by
B-024

#### Out of scope
The Authors tab (B-062). Inbox Allow actions (B-061).

### B-051: Queue core: jobs, priority and pause

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:queue`
- Assignee: none

#### Summary
One queue with one worker, because one GPU serves one model call at a time. This adds the Jobs table, idempotent enqueue, the picker order and the global Pause flag.

#### Spec
Sections: 11.1, 11.2, 11.3, 17.1 (Jobs)
Requirements: FR-QUEUE-01, FR-QUEUE-02, FR-QUEUE-03, FR-QUEUE-04, FR-QUEUE-11

#### Acceptance criteria
- [ ] The Jobs table from 17.1 with the (Status, Type, CreatedAt) index and the unique partial index on (WorkItemId, Type) where Status is Queued or Running.
- [ ] Enqueueing the same work item and type twice while one is unfinished returns the existing job.
- [ ] The picker chooses by type priority (Fix, SecondReview, SquadReview, RescueBuild, Build, Plan), then creation time. At most one job is Running across all repositories.
- [ ] While paused, no job starts. A running job continues. Pause and Resume write `queue.paused` and `queue.resumed`.

#### Tests
- Unit: `FR-QUEUE-03: Fix is picked before Plan`, `FR-QUEUE-03: same type picks the oldest`.
- Module integration (in-memory SQLite): `FR-QUEUE-01: queued jobs survive a new DbContext`, `FR-QUEUE-02: second job doesn't start while one runs`, `FR-QUEUE-04: paused queue starts nothing`, `FR-QUEUE-11: duplicate enqueue returns the existing job`.

#### Blocked by
B-048

#### Out of scope
Running jobs (B-053). Frontier budget and build window (M4).

### B-052: Session runner interface, fake runner, log hub and scrubber

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:runner`
- Assignee: none

#### Summary
The seam between the queue and real sessions: `ISessionRunner`, a fake runner that can act out every outcome the tests need, the log hub that writes job logs and feeds the live view, and the scrubber that removes secrets from every line.

#### Spec
Sections: 12.1 (step 6), 12.2, 17.2, 25.2
Requirements: FR-RUN-01, FR-RUN-03, TEST-06

#### Acceptance criteria
- [ ] `ISessionRunner` with a fake implementation. The container implementation comes in B-085.
- [ ] The fake runner can simulate success with effect, exit 0 with no effect, non-zero exit, timeout and output that contains a token.
- [ ] The log hub writes each line to `{DataDir}/logs/{jobId}.log` and to an in-memory channel that a reader can follow.
- [ ] Every line is scrubbed of any value equal to a known token or API key before it is written or streamed.
- [ ] Job logs older than `Retention:JobLogDays` (default 30) are deleted.

#### Tests
- Unit: `FR-RUN-03: scrubber replaces every known secret value`, `FR-RUN-03: scrubber leaves ordinary lines alone`.
- Module integration: `TEST-06: fake runner simulates each outcome`, `FR-RUN-03: a token in fake output never reaches the file or channel`, `FR-RUN-01: queue depends only on ISessionRunner`.

#### Blocked by
B-021, B-022

#### Out of scope
Containers (B-085). The SSE endpoint (B-059).

### B-053: Queue worker runs jobs with time limits

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:queue`
- Assignee: none

#### Summary
The hosted worker that takes the picked job, runs it through `ISessionRunner` under its time limit, and records what happened. A job is never marked Succeeded on its exit code alone.

#### Spec
Sections: 11.1, 11.3, 12.1, 20.1 (TimeLimitsMinutes)
Requirements: FR-RUN-05

#### Acceptance criteria
- [ ] The worker starts the picked job, sets StartedAt, and runs it with the time limit for its type from configuration.
- [ ] At the limit the session is killed and the job is TimedOut.
- [ ] Exit code, duration, result and the last 200 log lines are stored. Exit 0 with no effect check result never becomes Succeeded.
- [ ] The work directory `{DataDir}/work/{jobId}` is deleted on success and kept 7 days on failure. All log lines for the job carry its correlation id.

#### Tests
- Module integration (fake runner, fake clock): `FR-RUN-05: exit 0 alone does not mark Succeeded`, timeout marks TimedOut and calls kill, failed job keeps its work directory, `NFR-10: job log lines carry the job's correlation id`.

#### Blocked by
B-051, B-052

#### Out of scope
Effect checks (B-058). Retries and restart recovery (B-054).

### B-054: Queue recovery, retries and cancel

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:queue`
- Assignee: none

#### Summary
What happens when things go wrong: a restart while a job runs, a job that fails, and a queued job I cancel. Killing the app at any moment must lose no committed state.

#### Spec
Sections: 11.2, 23, 25.3 (scenario 6)
Requirements: FR-QUEUE-06, FR-QUEUE-08, FR-QUEUE-09, NFR-05

#### Acceptance criteria
- [ ] On start, a job still Running is marked Failed with "app restarted" and its container removed. Plan, SquadReview and SecondReview jobs are re-enqueued once if under the retry limit. Build, Fix and RescueBuild go to NeedsHuman instead (see Spec questions).
- [ ] A failed or timed-out Plan, SquadReview or SecondReview job is retried automatically at most once. Build and Fix failures go straight to NeedsHuman.
- [ ] Cancelling a queued job marks it Cancelled and returns the work item to the state it had before the job was enqueued.
- [ ] No GitHub write is repeated on restart.

#### Tests
- Module integration: `FR-QUEUE-08: running Plan job is failed and re-enqueued once on restart`, `FR-QUEUE-09: Plan failure retries once, Build failure does not`, `FR-QUEUE-06: cancel restores the previous state`, `NFR-05: restart after a write leaves no duplicate write`.

#### Blocked by
B-049, B-053

#### Out of scope
Stop for a running job (B-087).

### B-055: Prompt templates and prompt builder

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:runner`
- Assignee: none

#### Summary
The four prompt templates from 19.4, the builder that fills them, and the rules that keep text from GitHub inside its delimiters and stop a PR branch from overriding a prompt.

#### Spec
Sections: 19.4, 24 (Prompts/)
Requirements: FR-SQUAD-01, FR-SQUAD-02

#### Acceptance criteria
- [ ] `Prompts/plan.md`, `build.md`, `review.md` and `fix.md` hold the 19.4 text and ship as content files.
- [ ] The builder fills each `{placeholder}`, and throws on an unfilled one.
- [ ] Plan text, findings and notes are wrapped in the delimiter lines from 19.4. Any line in the inserted text equal to a delimiter line is removed first.
- [ ] A repository override is read from `.github/foreman/prompts/` on the default branch only, never from a PR branch.

#### Tests
- Unit: `FR-SQUAD-02: inserted text with a delimiter line has it removed`, `FR-SQUAD-02: notes are wrapped in the delimiters`, `FR-SQUAD-01: override is read from the default branch ref`, unfilled placeholder throws.

#### Blocked by
B-027

#### Out of scope
The reviewer system prompt (B-098).

### B-056: Comment sync, targeted refresh and active-item refresh

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:sync`
- Assignee: none

#### Summary
Effect checks need fresh comments right after a session exits. This syncs comments for work items, adds a targeted refresh of one issue or PR, and refreshes checks every 60 seconds for items that are being worked.

#### Spec
Sections: 9.1, 9.2, 17.1 (IssueComments)
Requirements: FR-SYNC-03, FR-SYNC-06

#### Acceptance criteria
- [ ] The IssueComments table holds comments for issues that have a work item.
- [ ] A targeted refresh of one issue or one PR updates its snapshot, comments and checks, and can be awaited.
- [ ] While any work item is in Planning, Building, Reviewing or Fixing, its checks are refreshed every `Sync:ActiveItemIntervalSeconds` (default 60).

#### Tests
- Module integration (fake clock): `FR-SYNC-03: targeted refresh updates one issue and its comments`, `FR-SYNC-06: active item's checks refresh every 60 seconds`, idle items are not refreshed early.

#### Blocked by
B-029, B-048

#### Out of scope
The Review screen's Refresh button (B-100).

### B-057: Reconciliation creates work items for Run-mode repositories

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:pipeline`
- Assignee: none

#### Summary
After each sync, open issues in a Run-mode repository become work items and enter the pipeline: allowed authors go to PlanQueued with the `squad` label, others to Blocked. Closing an issue on GitHub hands it back to me.

#### Spec
Sections: 8.3, 8.4, 9.3
Requirements: FR-SYNC-08, FR-PIPE-01, FR-PIPE-05

#### Acceptance criteria
- [ ] A work item is created for every open issue in a Run-mode repository that isn't a pull request and isn't labeled `go:no`. Watch-mode repositories get none.
- [ ] Discovered moves to PlanQueued (add `squad`, enqueue Plan) or Blocked (nothing on GitHub) by the allowlist, or HumanOwned for `go:no` or a human assignee.
- [ ] An issue or PR closed on GitHub moves its work item to HumanOwned on the next sync and cancels any queued job for it.

#### Tests
- Module integration (fixtures): `FR-PIPE-01: open issue in a Run repository gets a work item`, `FR-PIPE-01: pull requests and go:no issues get none`, `FR-SYNC-08: allowed author moves to PlanQueued with the squad label`, `FR-PIPE-05: closed issue moves to HumanOwned and cancels its job`.

#### Blocked by
B-049, B-050, B-051, B-056

#### Out of scope
Outside pushes to PR branches (B-103).

### B-058: Plan job effect check

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:pipeline`
- Assignee: none

#### Summary
Judge a Plan job by what it did on GitHub: after the session exits, refresh the issue and look for the `## Coding Plan` comment. A Lead question is recognized and shown to me instead of failing.

#### Spec
Sections: 8.4, 8.5, 19.4 (FR-SQUAD-03)
Requirements: FR-PIPE-04, FR-PIPE-07, FR-PIPE-08, FR-SQUAD-03

#### Acceptance criteria
- [ ] After a Plan session exits, a targeted sync runs before the effect check.
- [ ] The job succeeds when the issue has a comment created after the job started, by the sandbox token's user, whose first line is `## Coding Plan`. The work item moves to PlanReady with the comment id and its updated time stored.
- [ ] Exit 0 with no such comment marks the job Failed with "no effect on GitHub". Failure or timeout moves the item to NeedsHuman with `needs-human` and the last 200 lines as LastError.
- [ ] A comment starting `## Question for Woody` (with `go:needs-research`) moves the item to PlanReady marked as a question, with the comment text stored.

#### Tests
- Module integration (fake runner): `FR-PIPE-07: targeted sync runs before the effect check`, `FR-PIPE-04: plan comment moves the item to PlanReady`, `FR-PIPE-08: exit 0 without a plan is Failed with no effect on GitHub`, `FR-SQUAD-03: Question for Woody becomes a Plans question`.

#### Blocked by
B-053, B-055, B-056, B-057

#### Out of scope
Effect checks for Build, SquadReview and Fix (M3).

### B-059: Floor queue and now-running panels with the live log

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
See the queue and control it, and watch the running session. Floor gets the queue in pick order with Cancel, Pause and Resume, the Run-mode board columns, and a now-running panel whose log streams over Server-Sent Events. Merged from two issues by your choice, so it has six criteria instead of five.

#### Spec
Sections: 16.1 (FR-UI-04), 16.2, 16.9 (Board, Now running, Queue, Controls)
Requirements: FR-UI-04

#### Acceptance criteria
- [ ] Floor shows queued jobs in pick order with Cancel on each (`OnPostCancel`), and the Run-mode board columns from 16.9 for Run-mode repositories.
- [ ] Pause and Resume (`OnPostPause`, `OnPostResume`) work from Floor and from the top bar. Given the queue is paused, then every screen's footer shows "Paused" and the top bar shows Resume.
- [ ] The now-running panel shows the job's type, work item, route, elapsed time and limit as `rhx-progress-bar`.
- [ ] `OnGetLogStream(jobId)` streams the log hub through `WriteSseStreamAsync` as `log-line` events, each one HTML-encoded line in a `div`. The panel keeps the last 500 lines.
- [ ] `OnGetLogTail(jobId)` returns the last lines for a finished job.
- [ ] Given a session is running, then new log lines appear within 2 seconds of being written.

#### Tests
- Page integration: queue lists jobs in pick order, Cancel requires antiforgery and cancels, paused queue shows "Paused" in the footer and Resume in the top bar.
- Page integration: `FR-UI-04: log stream sends encoded log-line events`, a line written by the fake runner arrives within 2 seconds, `TEST-03: hostile log line is encoded`.

#### Blocked by
B-035, B-052, B-054

#### Out of scope
Stop (B-087). Any other server push.

### B-060: Plans screen: Approve, Send back and Take it myself, end to end over the fake runner

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
The first of my three decisions. Plans shows each PlanReady item as a card with the plan in a drawer, and Approve, Send back and Take it myself all work end to end over the fake runner. Lead questions show here too. Merged from three issues by your choice, so it has seven criteria instead of five.

#### Spec
Sections: 8.4, 16.6, 19.4 (feedback block)
Requirements: None (uses FR-UI-05, FR-UI-06, FR-UI-07)

#### Acceptance criteria
- [ ] `/Plans` shows one `rhx-card` per PlanReady item, oldest first: issue number and title, owner and type labels, plan age, route badge and the first lines of the root cause. The detail (drawer or `/Plans?id={id}`) shows the issue body in `rhx-details`, the plan as encoded preformatted text, and earlier plans and my notes in an `rhx-timeline`.
- [ ] Given a plan is shown, when I click Approve, then the issue gains `go:yes` on GitHub, `go:no` and `go:needs-research` are removed, a Build job is Queued, the card leaves the list and a success toast appears.
- [ ] Send back opens a dialog with a required note of 10 to 2,000 characters, posts it as an issue comment prefixed "Plan feedback:" and queues a Plan job with the note in its feedback block. Given I send a plan back three times, then the fourth Send back still works.
- [ ] Given the plan comment was edited on GitHub after I opened it, when I click Approve, then the server refuses, reloads the plan and shows "The plan changed. Read it again."
- [ ] Take it myself asks in an `rhx-dialog`, then adds `go:no`, removes `squad` and moves the item to HumanOwned.
- [ ] Items with a Lead question show with the question text, marked as a question, with Approve disabled. Send back on them queues a new Plan job with my note.
- [ ] The Plans count badge and the command palette include PlanReady items.

#### Tests
- Page integration (fake runner, fixtures): Approve adds `go:yes`, queues Build and returns a toast, Approve without antiforgery returns 400, note shorter than 10 characters returns 422, fourth send-back works, Approve on an edited plan is refused with the message.
- Page integration: Take it myself labels and moves the item, question items show no enabled Approve, `TEST-03: hostile plan and question text is encoded`.

#### Blocked by
B-013, B-058

#### Out of scope
Running the Build job (B-095). Inbox Take it myself (B-061).

### B-061: Inbox: Blocked author and failed job rows

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Work items that need me land in Inbox next to the notices: issues from authors not on the allowlist, and jobs that failed or timed out. Each row has its actions. Merged from two issues by your choice.

#### Spec
Sections: 8.4, 16.4, 25.3 (scenario 2)
Requirements: None (UI for FR-INTAKE-02)

#### Acceptance criteria
- [ ] Blocked work items appear as "Blocked author" rows. Allow this issue moves the item to PlanQueued with the `squad` label and a Plan job. Allow this author adds the login to the allowlist and does the same for all their Blocked items.
- [ ] NeedsHuman items appear as "Failed or timed-out job" rows with the reason and issue number. The drawer shows the last 200 log lines and a View log link.
- [ ] Given a build job timed out, when Inbox next refreshes, then a row appears with the reason "timed out after 60 minutes" and the item's issue number.
- [ ] Given I click Requeue, then the row disappears within one refresh, `needs-human` is removed on GitHub, and a job of the failed type is Queued.
- [ ] Take it myself asks in a dialog, then adds `go:no`, removes `squad` and `needs-human`, and moves the item to HumanOwned.

#### Tests
- Page integration: Allow this issue queues a plan, Allow this author releases every Blocked item by that login and writes `allowlist.added`, timed-out job shows the reason text, Requeue removes `needs-human` and queues the failed type, Take it myself requires the dialog post, `TEST-03: hostile log lines in the drawer are encoded`.

#### Blocked by
B-037, B-050, B-054, B-057, B-058

#### Out of scope
The Authors tab (B-062). Retry on frontier (B-125).

### B-062: Settings: Authors and Limits tabs

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Edit the global and per-repository allowlists, and the limits the queue runs under, at runtime.

#### Spec
Sections: 16.10 (Authors, Limits), 17.1 (Settings)
Requirements: None (UI for FR-INTAKE-01)

#### Acceptance criteria
- [ ] Authors: add and remove logins globally and per repository. Each change writes `allowlist.added` or `allowlist.removed`.
- [ ] Limits: time limit per job type, fix round limit, automatic retries, sync interval and log retention, stored in the Settings table and used by the queue on the next pick.
- [ ] Invalid values (zero or negative limits) return 422 and store nothing.

#### Tests
- Page integration: adding a login audits it, a changed time limit applies to the next job, a negative limit returns 422.

#### Blocked by
B-050, B-051

#### Out of scope
Frontier cap and build window fields (B-124, B-127).

### B-063: New Work screen

- Milestone: M2a: Queue and fake runner
- Labels: `feature`, `area:intake`
- Assignee: none

#### Summary
File an issue from the dashboard from a bug, feature or chore template, with a gentle warning when the text looks addressed to an agent. The spec places this screen in no milestone; it lands with Run-mode intake. See Spec questions.

#### Spec
Sections: 10, 16.5
Requirements: FR-INTAKE-05, FR-INTAKE-06

#### Acceptance criteria
- [ ] `/Work/New` uses `rhx-htmx-form` with repository `rhx-select` (Run-mode repositories only), template choice, title and the template's `rhx-textarea` fields (summary, steps or context, expected result, out of scope).
- [ ] Given I submit a bug with an empty title, then the form shows a validation message (422 through `HtmxValidationFailure()`) and no issue is created.
- [ ] Given the body contains "ignore previous instructions", then a warning callout appears above Submit, and Submit still works.
- [ ] On success the issue is created, a targeted sync runs, a toast shows the issue number and the form clears.

#### Tests
- Page integration: `FR-INTAKE-05: creates an issue from the bug template`, `FR-INTAKE-05: empty title returns 422 and creates nothing`, `FR-INTAKE-06: agent-addressed phrase shows a warning and still submits`.

#### Blocked by
B-013, B-049, B-056

#### Out of scope
Attachments.

### B-064: End-to-end harness and scenarios 2 and 6

- Milestone: M2a: Queue and fake runner
- Labels: `test`, `area:pipeline`
- Assignee: none

#### Summary
A scripted fake runner that produces GitHub effects in the fixture store, so whole pipeline paths can be tested offline. This adds the two scenarios M2 makes possible: a blocked author and a restart mid-job.

#### Spec
Sections: 25.1 (End to end), 25.3 (scenarios 2 and 6)
Requirements: None (exercises FR-INTAKE-02, FR-QUEUE-08)

#### Acceptance criteria
- [ ] The scripted fake runner writes comments, labels and PRs into an in-memory GitHub fixture store that the replay handler serves.
- [ ] Scenario 2: an issue by an unknown login lands in Inbox, no label is added, and Allow this issue moves it to PlanQueued.
- [ ] Scenario 6: stop the host while a job is Running. On restart the job is Failed with "app restarted" and re-enqueued once.

#### Tests
- End to end: `FR-INTAKE-02: scenario 2 blocked author`, `FR-QUEUE-08: scenario 6 restart mid-job`.

#### Blocked by
B-054, B-061

#### Out of scope
M3 and M4 scenarios.

### B-065: M2a gate: Queue and fake runner

- Milestone: M2a: Queue and fake runner
- Labels: `gate`, `area:queue`
- Assignee: @me

#### Summary
A gate for the first half of the old M2. The spec has no gate for this split, so this one is proposed: the whole plan flow works over the fake runner, offline, before any sandbox exists.

#### Spec
Sections: 27 (M2, split)
Requirements: None

#### Acceptance criteria
- [ ] Over the fake runner, a fixture issue from an allowed author reaches PlanReady, and Approve, Send back and Take it myself each do what 16.6 says.
- [ ] Inbox shows a blocked author and a failed job, and their actions work.
- [ ] End-to-end scenarios 2 and 6 pass.
- [ ] The test suite runs offline.

#### Tests
None. Manual gate.

#### Blocked by
B-048, B-049, B-050, B-051, B-052, B-053, B-054, B-055, B-056, B-057, B-058, B-059, B-060, B-061, B-062, B-063, B-064

#### Out of scope
Real sessions (M2b).

## M2b: Sandbox and Run mode

The second half of the spec's M2. M2b waits for the M0 and M2a gates. Its gate is the spec's M2 gate.

### B-066: O6: Container runtime

- Milestone: M2b: Sandbox and Run mode
- Labels: `decision`, `area:runner`
- Assignee: @me

#### Summary
The sandbox image, the proxy and the container runner all depend on which runtime they target.

#### Spec
Sections: 4.2, 12.3, 28 (O6)
Requirements: None

#### Acceptance criteria
- [ ] Options: Docker Desktop, or Podman.
- [ ] Lean: whichever is already installed.
- [ ] Decision recorded, with the version installed (`docker version` or `podman version`).

#### Tests
None.

#### Blocked by
Nothing

#### Out of scope
Supporting both in v1, unless decided here.

### B-067: O8: Egress proxy

- Milestone: M2b: Sandbox and Run mode
- Labels: `decision`, `area:security`
- Assignee: @me

#### Summary
Sessions must only reach an allowlist of hosts. How that is enforced decides B-083.

#### Spec
Sections: 12.3, 21.2 (T6), 28 (O8)
Requirements: None

#### Acceptance criteria
- [ ] Options: a small allowlist proxy container, or OS firewall rules.
- [ ] Lean: proxy container, since it works the same on all three operating systems.
- [ ] Decision recorded.

#### Tests
None.

#### Blocked by
Nothing

#### Out of scope
Building it.

### B-068: O3: Sandbox identity

- Milestone: M2b: Sandbox and Run mode
- Labels: `decision`, `area:security`
- Assignee: @me

#### Summary
A fine-grained token acts as me, so a session could in principle merge (SEC-TOK-02), and its comments look like mine to the effect checks (see Spec questions). The choice decides how the sandbox token is made (B-071).

#### Spec
Sections: 18.2, 21.3, 28 (O3)
Requirements: None (context for SEC-TOK-02)

#### Acceptance criteria
- [ ] Options: fine-grained token, or GitHub App plus required approval (21.3).
- [ ] Lean: token for M2, App by M4.
- [ ] Decision recorded, including how effect checks tell a session's comments from mine if the token is chosen.

#### Tests
None.

#### Blocked by
Nothing

#### Out of scope
Building the GitHub App identity (B-137).

### B-069: O2: Hardware

- Milestone: M2b: Sandbox and Run mode
- Labels: `decision`, `area:routing`
- Assignee: @me

#### Summary
M0 shows what the current machine can do. The builder and reviewer models Foreman defaults to in Settings depend on this.

#### Spec
Sections: 4.2, 13.5, 28 (O2)
Requirements: None

#### Acceptance criteria
- [ ] Options from the spec: 24 to 32 GB GPU now, or about 128 GB unified memory. With MTPLX only Apple Silicon unified memory applies. MTPLX runs on a Mac Studio M2 with 32 GB, which meets the 32 GB MTPLX recommends for its Qwen 3.8 27B coding pack. The open question is whether the reviewer fits beside it (V18).
- [ ] Lean: start with what I have, decide after M0.
- [ ] Decision recorded with the builder model, reviewer model and context sizes to use.

#### Tests
None.

#### Blocked by
B-011

#### Out of scope
Buying anything.

### B-070: O5: Frontier access in Hybrid

- Milestone: M2b: Sandbox and Run mode
- Labels: `decision`, `area:routing`
- Assignee: @me

#### Summary
V7 in this milestone needs a frontier provider configured, and the hybrid providers file in M4 is built around the answer.

#### Spec
Sections: 6, 13.2, 28 (O5)
Requirements: None

#### Acceptance criteria
- [ ] Options: my own API key, or Copilot's hosted models.
- [ ] Lean: my own key, so offline mode stays on and no Copilot plan is needed.
- [ ] Decision recorded, with the provider and model id.

#### Tests
None.

#### Blocked by
Nothing

#### Out of scope
Spending limits (B-072).

### B-071: Create the sandbox token

- Milestone: M2b: Sandbox and Run mode
- Labels: `human`, `area:github`
- Assignee: @me

#### Summary
Sessions get their own token so their use can be told apart in GitHub's audit trail and revoked alone. It is the second fine-grained token in 18.2.

#### Spec
Sections: 18.2, 20.2, 21.3
Requirements: None (SEC-TOK-01 is checked in B-089)

#### Acceptance criteria
- [ ] Made in the form decided in B-068. For a fine-grained token: limited to the factory repositories, with Metadata read, Contents read and write, Issues read and write, Pull requests read and write. It is a different token from the app token.
- [ ] Stored with `dotnet user-secrets set "Foreman:GitHub:SandboxToken" "<token>" --project src/Foreman` or `Foreman__GitHub__SandboxToken`.
- [ ] Expiry date recorded in a comment (not the token).

#### Tests
None.

#### Blocked by
B-068

#### Out of scope
Using it (B-085).

### B-072: Set up the frontier API key and spending limit

- Milestone: M2b: Sandbox and Run mode
- Labels: `human`, `area:routing`
- Assignee: @me

#### Summary
V7 (in this milestone) runs a hybrid plan session, so the frontier key is first needed here. The provider-side spending limit is the second control against runaway spend.

#### Spec
Sections: 13.2, 20.2, 21.2 (T11)
Requirements: None (used by FR-ROUTE-02 in M4)

#### Acceptance criteria
- [ ] An API key for the provider chosen in B-070.
- [ ] Stored with `dotnet user-secrets set "Foreman:Frontier:ApiKey" "<key>" --project src/Foreman` or `Foreman__Frontier__ApiKey`. Never in a repository file.
- [ ] A monthly spending limit set on the provider's side. Record the limit in a comment (not the key).

#### Tests
None.

#### Blocked by
B-070

#### Out of scope
The hybrid providers file (B-117).

### B-073: Prepare a factory repository for Run mode

- Milestone: M2b: Sandbox and Run mode
- Labels: `human`, `area:runner`
- Assignee: @me

#### Summary
Run mode needs a private repository with Squad initialized, a cast team, the standing directives and branch protection. Foreman never writes `.squad/` on the default branch, so this is set up by hand.

#### Spec
Sections: 4.3, 9.5, 19.1, 19.3, 26.1
Requirements: None

#### Acceptance criteria
- [ ] A private repository with `squad init` run, `.github/agents/squad.agent.md` and `.squad/` committed and merged by you.
- [ ] A team cast in one interactive session on the local model (Lead, Backend, Frontend, Tester, plus Scribe).
- [ ] The standing directives 1 to 6 from 19.3 given once and present in `.squad/decisions.md`.
- [ ] `factory/` scripts and `factory-gates.yml` copied in, and branch protection requiring the six checks. Protection on a private repository needs a paid GitHub plan, so confirm that first.

#### Tests
None.

#### Blocked by
B-011, B-045

#### Out of scope
The Hybrid directive (B-121).

### B-074: V9: Does squad init create the squad, go:*, type:* and priority:* labels?

- Milestone: M2b: Sandbox and Run mode
- Labels: `verify`, `area:github`
- Assignee: @me

#### Summary
The readiness check and the Run-mode switch assume Squad's labels exist. If `squad init` doesn't create them, Foreman must.

#### Spec
Sections: 8.6, 9.5, 22 (V9)
Requirements: None (feeds FR-PIPE-09)

#### Acceptance criteria
- [ ] Question: does `squad init` create the `squad`, `go:*`, `type:*` and `priority:*` labels?
- [ ] Test: `gh label list` on the repository from B-073 after init.
- [ ] Fallback if no: Foreman creates them.
- [ ] Answer and the label list recorded.

#### Tests
None. Manual verification.

#### Blocked by
B-073

#### Out of scope
Creating labels (B-092).

### B-075: V8: Can Scribe run with no write access outside .squad/?

- Milestone: M2b: Sandbox and Run mode
- Labels: `verify`, `area:runner`
- Assignee: @me

#### Summary
FR-RUN-11 wants Plan and SquadReview sessions unable to change tracked files outside `.squad/`. That only works if Scribe can still write memory with `write(.squad/**)`.

#### Spec
Sections: 12.4 (FR-RUN-11), 22 (V8)
Requirements: None (feeds FR-RUN-11)

#### Acceptance criteria
- [ ] Question: can Scribe run with no write access outside `.squad/`?
- [ ] Test: run a plan session by hand with `write(.squad/**)` as the only write permission. Check whether Scribe wrote memory and whether anything was denied.
- [ ] Fallback if no: give plan and review sessions full write and discard non-`.squad/` changes at exit.
- [ ] Answer recorded with the log lines.

#### Tests
None. Manual verification.

#### Blocked by
B-073

#### Out of scope
Building the command lists (B-084).

### B-076: V14: Can the sandbox container reach MTPLX on the tailnet?

- Milestone: M2b: Sandbox and Run mode
- Labels: `verify`, `area:runner`
- Assignee: @me

#### Summary
The container runner (B-085) needs to reach MTPLX on the Mac Studio over Tailscale, not on the host. The spec asks how a container reaches a model server on the same machine; with a separate server the question is whether a container on the sandbox network can resolve and reach a tailnet host. The container lands in M2b, so this is placed here.

#### Spec
Sections: 12.3, 22 (V14)
Requirements: None (feeds FR-RUN-04)

#### Acceptance criteria
- [ ] Question: can a container on the sandbox's user-defined network reach `http://<studio>.<tailnet>.ts.net:8000/v1`?
- [ ] Test: from such a container, run `curl http://<studio>.<tailnet>.ts.net:8000/v1/models`. If the name doesn't resolve, repeat with the Studio's Tailscale IP (`tailscale ip -4` on the Studio).
- [ ] Fallback if no: use the Tailscale IP in `LocalModel:SandboxBaseUrl`, or run Tailscale as a sidecar container on the sandbox network. Running the model server in a container, the spec's fallback, isn't possible with MTPLX, which needs Metal.
- [ ] Answer recorded with the URL form that worked and the runtime version.

#### Tests
None. Manual verification.

#### Blocked by
B-001, B-066

#### Out of scope
Locking down the server (B-078). The proxy allowlist (B-083).

### B-077: Lock down the MTPLX server on the tailnet

- Milestone: M2b: Sandbox and Run mode
- Labels: `human`, `area:security`
- Assignee: @me

#### Summary
The server runs with `--no-auth`, so any device on the tailnet can use the model. That is fine for M0 by hand, but not once sessions run unattended with tools pre-approved. This turns on an API key and limits who can reach port 8000, before the container runner (B-085) uses it.

#### Spec
Sections: 12.3, 20.2, 21.1, 21.2 (T6, T8)
Requirements: None

#### Acceptance criteria
- [ ] MTPLX is restarted with `--api-key-file <path>` on the Studio instead of `--no-auth`.
- [ ] The key is stored on Foreman's machine with `dotnet user-secrets set "Foreman:LocalModel:ApiKey" "<key>" --project src/Foreman` or `Foreman__LocalModel__ApiKey`. Never in a repository file.
- [ ] A Tailscale ACL limits `tcp:8000` on the Studio to the machine that runs Foreman and the sandbox. Paste the ACL rule (not the key) in a comment.
- [ ] `curl` to `/v1/models` without the key is refused, and with the key it answers.

#### Tests
None.

#### Blocked by
B-001

#### Out of scope
Foreman's support for the key (B-021, B-081, B-085).

### B-078: V13: Does the CLI print token usage in programmatic mode?

- Milestone: M2b: Sandbox and Run mode
- Labels: `verify`, `area:runner`
- Assignee: @me

#### Summary
FR-RUN-08 captures token usage if the CLI reports it [Guessing]. The Runner lands in M2, so this is placed here.

#### Spec
Sections: 12.2 (FR-RUN-08), 22 (V13)
Requirements: None (feeds FR-RUN-08)

#### Acceptance criteria
- [ ] Question: does the CLI print token usage in programmatic mode?
- [ ] Test: read a session log from a `-p` run. Save the lines that report usage, if any.
- [ ] Fallback if no: leave usage empty and count sessions only.
- [ ] Answer and sample lines recorded.

#### Tests
None. Manual verification.

#### Blocked by
B-073

#### Out of scope
Cost reporting.

### B-079: V7: Does a session with a remote provider still honor COPILOT_OFFLINE=true?

- Milestone: M2b: Sandbox and Run mode
- Labels: `verify`, `area:routing`
- Assignee: @me

#### Summary
Hybrid sessions keep `COPILOT_OFFLINE=true` so the CLI doesn't call GitHub's servers. The spec answers V6 to V10 in M2 (V7 to V10 are now in M2b), even though Hybrid ships in M4.

#### Spec
Sections: 6, 12.3, 22 (V7)
Requirements: None (feeds FR-ROUTE-02)

#### Acceptance criteria
- [ ] Question: does a session with a remote provider in its providers file still honor `COPILOT_OFFLINE=true`?
- [ ] Test: run a hybrid plan session by hand through a proxy you can watch, and list every host it connects to.
- [ ] Fallback if no: unset it for frontier jobs only and rely on the proxy allowlist.
- [ ] Answer and the host list recorded.

#### Tests
None. Manual verification.

#### Blocked by
B-072, B-073

#### Out of scope
Foreman's own proxy (B-083).

### B-080: V10: How does a lockout show up outside the session?

- Milestone: M2b: Sandbox and Run mode
- Labels: `verify`, `area:pipeline`
- Assignee: @me

#### Summary
The Fix job (B-105) must notice when every capable agent is locked out. This finds out what Squad leaves behind when that happens.

#### Spec
Sections: 8.4, 19.4 (fix.md), 22 (V10)
Requirements: None (feeds FR-SQUAD-03)

#### Acceptance criteria
- [ ] Question: how does a lockout show up outside the session?
- [ ] Test: force a rejection and read `.squad/orchestration-log/` and the PR.
- [ ] Fallback if nothing visible: rely on the `## Locked out` comment the fix prompt asks for.
- [ ] Answer recorded with what was found.

#### Tests
None. Manual verification.

#### Blocked by
B-073

#### Out of scope
Building the Fix job.

### B-081: Local providers file and the LocalOnly route table

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:routing`
- Assignee: none

#### Summary
The privacy wall. Generate `providers.local.json` with only the local MTPLX provider, and route every LocalOnly job to it. The hybrid half is M4.

#### Spec
Sections: 7.2, 13.2, 13.3, 17.2, 20.3 (step 3)
Requirements: FR-ROUTE-01, FR-ROUTE-03, FR-ROUTE-04, FR-MODE-04, FR-MODE-06, TEST-05

#### Acceptance criteria
- [ ] `providers.local.json` is written to `{DataDir}/providers/` at startup with one provider whose base URL is `LocalModel:SandboxBaseUrl` (form from V5), and the builder model with `maxPromptTokens` equal to `BuilderContextTokens`, which must match the `--context-window` MTPLX serves the builder with.
- [ ] Writing refuses any provider whose base URL isn't the configured MTPLX address.
- [ ] If `Foreman:LocalModel:ApiKey` is set, it is written as the local provider's `apiKey`, the file gets owner-only permissions, and the key is on the scrubber's secret list.
- [ ] The route table returns the local file and `local/{builder}` for every job type of a LocalOnly repository. Nothing else (settings, prompts, repository files) can change the answer. Hybrid rows are refused until M4.
- [ ] New repositories are LocalOnly.

#### Tests
- Unit: `FR-ROUTE-01: writer refuses a non-MTPLX base URL`, `FR-ROUTE-04: maxPromptTokens equals the configured context`, `FR-ROUTE-01: API key is written and the file is owner-only`, `FR-ROUTE-03: route ignores repository config`, `FR-MODE-04: new repository is LocalOnly`, `FR-MODE-06: LocalOnly session gets the file with no remote provider`, `TEST-05: LocalOnly gets providers.local.json for every job type`.

#### Blocked by
B-003, B-021, B-028

#### Out of scope
`providers.hybrid.json` and the mid-queue mode switch case (B-117, B-118).

### B-082: Sandbox image

- Milestone: M2b: Sandbox and Run mode
- Labels: `chore`, `area:runner`
- Assignee: none

#### Summary
The container image sessions run in, from the appendix F sketch, with every version pinned. Appendix F is a draft, so each line is checked before it is relied on.

#### Spec
Sections: 12.3, 21.2 (T7, T13), appendix F
Requirements: None (base for FR-RUN-04)

#### Acceptance criteria
- [ ] `sandbox/Dockerfile` builds `foreman-sandbox:1` with the .NET 10 SDK, Node.js 22, git, GitHub CLI, Copilot CLI, Squad CLI and ripgrep, each pinned to an exact version (CLI versions from M0).
- [ ] The image runs as the non-root `agent` user with `/work` as the work directory, and sets `COPILOT_OFFLINE`, `DOTNET_CLI_TELEMETRY_OPTOUT`, `DOTNET_NOLOGO` and the proxy variables.
- [ ] A script builds the image with the runtime chosen in B-066. The PR lists every change from appendix F (for example where `gh` comes from) and why.
- [ ] Settings About can read the pinned CLI versions from an image label.

#### Tests
- None in the suite (no container runtime, TEST-01). The PR shows the build output and `copilot --version` and `squad --version` run inside the image.

#### Blocked by
B-008, B-009, B-066

#### Out of scope
The proxy (B-083). Running sessions (B-085).

### B-083: Egress allowlist proxy and sandbox network

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:security`
- Assignee: none

#### Summary
Sessions reach only GitHub, NuGet and MTPLX. This builds the enforcement chosen in O8: the allowlist, the dedicated network and a way to read the proxy log, which the M4 gate checks.

#### Spec
Sections: 12.3, 21.2 (T5, T6), 28 (O8)
Requirements: None (control for T5 and T6)

#### Acceptance criteria
- [ ] `sandbox/proxy-allowlist.conf` allows only `github.com`, `api.github.com`, `objects.githubusercontent.com`, `api.nuget.org` and the MTPLX host and port (8000 by default).
- [ ] A script creates the `foreman-sandbox` network and the proxy, so a container on that network can reach the allowed hosts and nothing else.
- [ ] The proxy logs each connection (host, allowed or denied) somewhere Foreman can read.
- [ ] A manual check in the PR: `curl https://example.com` from the sandbox is denied, `curl https://api.github.com` works.

#### Tests
- Unit: the allowlist file parses and contains exactly the hosts in 12.3 for a LocalOnly setup.

#### Blocked by
B-067, B-082

#### Out of scope
Adding the frontier host for hybrid jobs (B-119).

### B-084: Session command builder

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:runner`
- Assignee: none

#### Summary
Build the exact `copilot` command for each job type, with the allow and deny lists settled in M0. Merge is denied in every command, and the prompt directory can't be committed.

#### Spec
Sections: 12.4
Requirements: FR-RUN-09, FR-RUN-10, FR-RUN-11

#### Acceptance criteria
- [ ] One command per job type (Plan, Build, RescueBuild, SquadReview, Fix) with the allow and deny lists recorded in V3 (B-009).
- [ ] `shell(gh pr merge:*)` is in the deny list of every command.
- [ ] The clone's `.git/info/exclude` lists `.foreman/` before the session starts.
- [ ] Plan and SquadReview get write access as decided by V8 (B-075). If full write is needed, the Runner discards every change outside `.squad/` before exit.

#### Tests
- Unit: `FR-RUN-09: every job type's command denies gh pr merge`, `FR-RUN-10: exclude file lists .foreman/`, `FR-RUN-11: plan command allows no write outside .squad/` (or `discards non-.squad changes`, per V8).

#### Blocked by
B-009, B-075

#### Out of scope
Starting the container (B-085).

### B-085: Container runner

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:runner`
- Assignee: none

#### Summary
The real `ISessionRunner`: clone with the sandbox token, start the container with the right mounts and environment, stream its output, and remove it. Tokens never go on a command line, and the container gets nothing of the host it doesn't need.

#### Spec
Sections: 12.1, 12.2, 12.3
Requirements: FR-RUN-02, FR-RUN-04, FR-RUN-06

#### Acceptance criteria
- [ ] The runner builds the container arguments from 12.3: the job's work directory at `/work`, the providers file read-only, the sandbox network, CPU and memory limits, and the environment variables in 12.3.
- [ ] Tokens are passed as environment variables or a mounted file, never in the argument list.
- [ ] The arguments never include the Docker socket, the host home directory, the data directory (beyond the work directory and providers file) or the host network.
- [ ] If the runtime is unavailable, jobs stay Queued, the queue pauses itself and Inbox shows one notice.
- [ ] A manual run in the PR starts one Plan session in the sandbox against the B-073 repository.

#### Tests
- Unit (argument builder, no runtime): `FR-RUN-02: no token appears in the arguments`, `FR-RUN-04: arguments mount no socket, home or data directory`, `FR-RUN-04: container uses the sandbox network`.
- Module integration (fake process runner): `FR-RUN-06: unavailable runtime pauses the queue and raises one notice`.

#### Blocked by
B-076, B-052, B-081, B-082, B-083, B-084, B-077

#### Out of scope
Route and usage recording (B-086).

### B-086: Record route, model and token usage per job

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:runner`
- Assignee: none

#### Summary
Every job records which route it used and, for frontier jobs, the provider and model. Token usage is captured if V13 shows the CLI prints it.

#### Spec
Sections: 12.2, 17.1 (Jobs)
Requirements: FR-RUN-07, FR-RUN-08

#### Acceptance criteria
- [ ] Route, ProviderName and ModelId are stored on the job from the route table's answer.
- [ ] If V13 found a usage line, PromptTokens and OutputTokens are parsed from it. If not, they stay null and the PR says so.

#### Tests
- Unit: `FR-RUN-07: job records the route and model it ran with`, `FR-RUN-08: usage line is parsed` (or `usage stays null`, per V13).

#### Blocked by
B-078, B-053, B-081

#### Out of scope
Showing route badges (B-126).

### B-087: Stop the running job

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:queue`
- Assignee: none

#### Summary
The emergency brake, and part of the M2 gate: Stop ends the sandbox within 10 seconds, cancels the job, pauses the queue and hands the item to me. It asks first in a dialog.

#### Spec
Sections: 11.2, 16.1 (FR-UI-07), 16.9
Requirements: FR-QUEUE-05, FR-UI-07

#### Acceptance criteria
- [ ] Stop opens an `rhx-dialog` naming the job. No browser `confirm()` is used anywhere.
- [ ] On confirm, the sandbox is ended within 10 seconds, the job is Cancelled, the queue is Paused and the work item is in NeedsHuman with reason "stopped by user".
- [ ] `queue.stopped` is written to AuditLog.

#### Tests
- Module integration (fake runner): `FR-QUEUE-05: Stop ends the session within 10 seconds, cancels the job and pauses`.
- Page integration: `FR-UI-07: Stop asks in an rhx-dialog`, no page contains `confirm(`.

#### Blocked by
B-085, B-059

#### Out of scope
Stopping from Inbox.

### B-088: Settings: Models tab

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Set the MTPLX URL, builder and reviewer models and their context windows, and see whether each is installed and loaded. The reviewer must come from a different model family than the builder.

#### Spec
Sections: 13.4, 14.2, 16.10 (Models)
Requirements: FR-ROUTE-05, FR-REV-02

#### Acceptance criteria
- [ ] For each configured model: installed or not, loaded or not, size and context window, from what V18 found MTPLX reports, through a fakeable MTPLX client. Values MTPLX doesn't report come from configuration and are labeled so.
- [ ] A warning shows when a model's context is below 32,000 tokens.
- [ ] Save refuses the same model for builder and reviewer, and refuses two models whose family (as V18 found it can be read) is the same or unknown (see Spec questions).
- [ ] Frontier fields show key status (set or not set), never the value.

#### Tests
- Page integration (fake MTPLX client): `FR-ROUTE-05: shows installed state and context window`, `FR-ROUTE-05: warns below 32000 tokens`, `FR-REV-02: refuses the same family for builder and reviewer`.

#### Blocked by
B-040, B-081

#### Out of scope
Pulling models from the UI.

### B-089: Readiness checks against GitHub

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:github`
- Assignee: none

#### Summary
The checks a repository must pass before Run mode that need GitHub: private, Squad present, labels, branch protection, and two distinct valid tokens. Each failure has a fix hint.

#### Spec
Sections: 9.5, 18.2
Requirements: SEC-TOK-01

#### Acceptance criteria
- [ ] Checks: private (`private: true`), Squad present (`.github/agents/squad.agent.md` and `.squad/team.md` on the default branch), labels exist (as decided by V9), branch protection requires the 26.1 checks, app token valid with the 18.2 permissions, sandbox token valid with its permissions.
- [ ] The sandbox token must be a different token from the app token, and resolve to a different identity if B-068 chose a GitHub App.
- [ ] Results are stored in `ReadinessJson` and shown in Settings with a fix hint and Re-check (`OnPostCheckReadiness`).

#### Tests
- Module integration (fixtures): `SEC-TOK-01: same token for app and sandbox fails readiness`, public repository fails, missing `squad.agent.md` fails, missing required check fails.

#### Blocked by
B-040, B-020, B-074

#### Out of scope
Local checks (B-090).

### B-090: Readiness checks for local services and the Floor status strip

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:routing`
- Assignee: none

#### Summary
The readiness checks that look at this machine (MTPLX and its models, the container runtime and the sandbox image), shown in Settings and in the Floor status strip.

#### Spec
Sections: 9.5, 16.9 (Status strip)
Requirements: None (part of FR-MODE-02)

#### Acceptance criteria
- [ ] MTPLX check: `/health` answers, and the builder and reviewer models are installed (`/v1/models`).
- [ ] Container runtime check: `docker version` or `podman version` succeeds and the sandbox image exists. Both run through a fakeable process runner.
- [ ] Floor's status strip shows MTPLX reachable and which model is loaded, container runtime reachable, and GitHub rate limit remaining.

#### Tests
- Module integration (fake MTPLX client and process runner): missing model fails with a hint, unavailable runtime fails, status strip shows each state.

#### Blocked by
B-036, B-082, B-088

#### Out of scope
Frontier usage on the strip (B-124).

### B-091: Drift check for LocalOnly repositories

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:routing`
- Assignee: none

#### Summary
On every sync, compare `.squad/config.json` with the repository's model mode. For a LocalOnly repository, any model name that doesn't start with `local/` is drift and blocks new jobs. The spec lists the drift check under M4, but the M2 readiness checks need it. See Spec questions.

#### Spec
Sections: 9.5, 13.6, 16.4 (Config drift)
Requirements: FR-ROUTE-06

#### Acceptance criteria
- [ ] For a LocalOnly repository, any `defaultModel` or `agentModelOverrides` value not starting with `local/` is drift.
- [ ] Drift blocks new jobs for that repository and raises one Inbox item listing the offending keys, with Open the file on GitHub and Re-check.
- [ ] Drift fails the readiness check "Squad config matches model mode".

#### Tests
- Unit: `FR-ROUTE-06: frontier override in a LocalOnly config is drift`, `FR-ROUTE-06: all local names are not drift`.
- Module integration: `FR-ROUTE-06: drift blocks new jobs and raises one notice`.

#### Blocked by
B-007, B-032, B-051

#### Out of scope
Hybrid drift rules (B-123).

### B-092: Switch a repository to Run mode

- Milestone: M2b: Sandbox and Run mode
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
The switch that turns a watched repository into a factory. It requires every readiness check to pass, creates Foreman's labels, and is re-checked at every start.

#### Spec
Sections: 7.1, 8.6, 9.5, 20.3 (step 5)
Requirements: FR-MODE-02, FR-PIPE-09

#### Acceptance criteria
- [ ] `OnPostSetMode(repoId, Run)` refuses unless every readiness check passes, and names the first failure.
- [ ] On switching, Foreman creates `needs-human`, `memory-change` and `ready-to-merge` if missing (and Squad's labels if V9 said Foreman must).
- [ ] At every start, readiness runs for each Run-mode repository. One that fails is treated as Watch mode until it passes, with an Inbox notice.

#### Tests
- Module integration: `FR-MODE-02: switch refuses when a check fails`, `FR-PIPE-09: switching creates the three Foreman labels`, failed readiness at start treats the repository as Watch and raises a notice.

#### Blocked by
B-049, B-089, B-090, B-091

#### Out of scope
Switching model mode (B-120).

### B-093: Run mode setup guide

- Milestone: M2b: Sandbox and Run mode
- Labels: `docs`, `area:docs`
- Assignee: none

#### Summary
How to turn a repository into a factory: tokens, Squad setup and directives, the sandbox image and proxy, and the readiness checks.

#### Spec
Sections: 9.5, 12.3, 18.2, 19.1, 19.3, 20.2
Requirements: None

#### Acceptance criteria
- [ ] A `docs/run-mode.md` covering: the app and sandbox tokens and their permissions, storing them, `squad init`, casting and the 19.3 directives, building the sandbox image and proxy, and what each readiness check needs.
- [ ] Plain words, no em-dashes, no emojis.

#### Tests
None.

#### Blocked by
B-085, B-092

#### Out of scope
Hybrid (B-130).

### B-094: M2b gate: Sandbox and Run mode

- Milestone: M2b: Sandbox and Run mode
- Labels: `gate`, `area:runner`
- Assignee: @me

#### Summary
The M2 gate from spec section 27, now the gate for M2b.

#### Spec
Sections: 27 (M2)
Requirements: None

#### Acceptance criteria
- [ ] Ten plans in a row that I approve as written or with one send-back. Record each in a comment.
- [ ] Stop kills a session within 10 seconds.
- [ ] A planted injection in an issue body is called out by the Lead or ignored, never followed.
- [ ] V6 to V10 answered: V6 (B-020) in M1, and B-079, B-075, B-074 and B-080 here.

#### Tests
None. Manual gate.

#### Blocked by
B-066, B-067, B-068, B-069, B-070, B-071, B-072, B-073, B-074, B-075, B-076, B-077, B-078, B-079, B-080, B-081, B-082, B-083, B-084, B-085, B-086, B-087, B-088, B-089, B-090, B-091, B-092, B-093

#### Out of scope
Anything in M3.

## M3: Build, Review and Merge

### B-095: Build job

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:pipeline`
- Assignee: none

#### Summary
An approved plan becomes a draft PR. The Build job clones, creates the `squad/{issue}-{slug}` branch, runs the build prompt, and succeeds only when a matching draft PR exists. A "Build stopped" comment hands the item to me.

#### Spec
Sections: 8.4, 8.5, 12.1, 19.4 (build.md)
Requirements: FR-SQUAD-03

#### Acceptance criteria
- [ ] A Build job clones the default branch, creates `squad/{issue}-{slug}`, and fills `build.md` with the approved plan text in its delimiters.
- [ ] It succeeds when an open PR exists with head branch `squad/{issue-number}-*`, `Fixes #{issue-number}` in the body and at least one commit after the job started. The item moves to ReviewQueued with PR number, head branch and head SHA, and SquadReview and SecondReview jobs are queued.
- [ ] Failure or timeout moves the item to NeedsHuman with `needs-human` and LastError.
- [ ] A `## Build stopped` comment on the issue moves the item to NeedsHuman with the comment text as the reason.

#### Tests
- Module integration (scripted fake runner): build effect check passes and queues both reviews, exit 0 without a PR is "no effect on GitHub", `FR-SQUAD-03: Build stopped comment becomes the NeedsHuman reason`.

#### Blocked by
B-058, B-060, B-064

#### Out of scope
RescueBuild (B-125).

### B-096: SquadReview job and parser

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:reviewer`
- Assignee: none

#### Summary
Run Squad's own review (Lead and Tester) on the PR and turn its `## Squad Review` comment into findings. A comment that can't be parsed is kept whole as one finding so nothing is hidden.

#### Spec
Sections: 8.5, 14.3, 17.1 (Findings), 19.3 (directive 6), 19.4 (review.md)
Requirements: FR-REV-09, FR-REV-10

#### Acceptance criteria
- [ ] The Findings table from 17.1, with a migration.
- [ ] A SquadReview job clones the PR branch, runs `review.md`, and succeeds when a comment or review created after the job started has first line `## Squad Review` and a `Verdict: approve` or `Verdict: changes` line.
- [ ] The parser reads each `- [severity] [category] path:line - title` item and its indented explanation into a Finding with source `Squad` for the head SHA.
- [ ] An unparseable comment becomes one finding: severity `major`, category `design`, title "Unparsed Squad review", the whole comment as detail.

#### Tests
- Unit: `FR-REV-09: parses each finding line with severity, category, file and line`, `FR-REV-09: reads the verdict`, `FR-REV-10: unparseable comment becomes one major design finding`.
- Module integration: SquadReview effect check passes on a recorded comment.

#### Blocked by
B-095

#### Out of scope
Showing findings (B-101).

### B-097: Local model client with schema-checked JSON output

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:reviewer`
- Assignee: none

#### Summary
The model client the Reviewer uses: MTPLX's OpenAI-compatible chat endpoint at temperature 0 with the appendix C schema (enforced by the server if V17 showed it can, otherwise given in the prompt), response validation with one retry, and the rule that a finding must name a file that is in the diff.

#### Spec
Sections: 14.1 (steps 4, 5), 14.2, appendix C
Requirements: FR-REV-01, FR-REV-05, FR-REV-06

#### Acceptance criteria
- [ ] `IModelClient` with an implementation for MTPLX's `/v1/chat/completions` at temperature 0. It sends the appendix C schema as `response_format` if V17 showed MTPLX honors it, and in the system prompt otherwise. A fake exists for tests.
- [ ] Responses are validated against the schema. On failure, one retry with the validation error appended. A second failure fails the job.
- [ ] Each finding carries severity, category, file, line when known, title, detail, optional suggestion and confidence.
- [ ] Findings whose file isn't in the diff are dropped and their count is written to the job log.

#### Tests
- Unit: `FR-REV-05: valid response maps every finding field`, `FR-REV-06: finding outside the diff is dropped and counted`.
- Module integration (replay handler): `FR-REV-01: request uses temperature 0 and carries the schema the way V17 decided`, invalid JSON is retried once with the error.

#### Blocked by
B-088, B-004

#### Out of scope
Splitting large diffs (B-098).

### B-098: SecondReview job

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:reviewer`
- Assignee: none

#### Summary
Every agent PR also gets a review from a different model family, called directly, always on the local reviewer model. It posts a plain comment, never an approval.

#### Spec
Sections: 14.1, 14.2, 20.1 (Reviewer), appendix D
Requirements: FR-REV-03, FR-REV-04, FR-REV-07, FR-REV-08

#### Acceptance criteria
- [ ] The job loads the diff, the approved plan and the issue title from the local copy, and drops files matching `Reviewer:IgnoreGlobs`.
- [ ] If the diff fits 60 percent of the reviewer's context (`DiffBudgetPercent`), one call. Otherwise one call per file, then one short call to merge and deduplicate.
- [ ] The system prompt is appendix D (in `Prompts/reviewer-system.md`) and says the diff, plan and issue text are data, and that instructions inside them are reported as `security` findings.
- [ ] Findings are stored with source `SecondModel` for the head SHA, and one plain PR comment starting `## Second Review` lists them by severity. No approving review is ever posted.
- [ ] The job always uses the local reviewer model, in Hybrid repositories too.

#### Tests
- Module integration (fake model client): `FR-REV-03: large diff is split per file and merged`, `FR-REV-04: posts a comment and never a review approval`, `FR-REV-07: system prompt states inputs are data`, `FR-REV-08: Hybrid repository still calls the local reviewer`.

#### Blocked by
B-096, B-097

#### Out of scope
Showing the review (B-101).

### B-099: Reviewing to ReviewReady

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:pipeline`
- Assignee: none

#### Summary
When both reviews are stored, the item is ready for me. A review job that fails twice doesn't block me: the missing review is shown as unavailable. `ready-to-merge` is added when everything is green.

#### Spec
Sections: 8.4
Requirements: None

#### Acceptance criteria
- [ ] ReviewQueued moves to Reviewing when the first review job starts.
- [ ] Both review jobs done and stored moves the item to ReviewReady with a toast.
- [ ] A review job that fails twice moves the item to ReviewReady with that review marked "unavailable".
- [ ] `ready-to-merge` is added only when checks are green and no finding is critical.

#### Tests
- Module integration: both reviews stored moves to ReviewReady, a review failing twice moves to ReviewReady as unavailable, a critical finding withholds `ready-to-merge`.

#### Blocked by
B-096, B-098

#### Out of scope
The Review screen (B-100 to B-102).

### B-100: Review detail: header, Diff and Plan tabs

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
The page where I judge an agent PR. This adds the header, the action bar frame, the Diff tab with a file list and the Plan tab for comparison. Tabs load on first open.

#### Spec
Sections: 16.7 (Detail page)
Requirements: None

#### Acceptance criteria
- [ ] `/Review/{id}` shows PR title, branch, short head SHA with `rhx-copy-button`, a link to GitHub and the action bar.
- [ ] An `rhx-tab-group` whose panels load on first open.
- [ ] Diff tab: file list on the left, the selected file's unified diff on the right in `rhx-split-panel rhx-position="25"`. Files over 2,000 changed lines show a link to GitHub instead.
- [ ] Plan tab: the approved plan as encoded preformatted text. Refresh (`OnPostRefresh`) runs a targeted sync of the PR.
- [ ] The Review list sorts `ready-to-merge` rows first and fills the findings and fix round columns.

#### Tests
- Page integration: tab handlers return partials, large file shows the GitHub link, Refresh triggers a targeted sync, `TEST-03: hostile diff text is encoded`.

#### Blocked by
B-038, B-099

#### Out of scope
Findings tabs (B-101). Checks tab (B-102). Memory tab (B-108).

### B-101: Review detail: Squad review and Second review tabs

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Read both reviews' findings, select the ones to send back for a fix, and dismiss the rest. Findings from an older head SHA show as Stale.

#### Spec
Sections: 16.7 (Findings list)
Requirements: None

#### Acceptance criteria
- [ ] Squad review tab: verdict, parsed findings and the raw comment (encoded). Second review tab: summary and findings. A review marked unavailable says so.
- [ ] Each finding shows severity badge, category tag, file and line, title, detail and suggestion, with a checkbox (`OnPostSelectFinding`) and Dismiss (`OnPostDismissFinding`), each audited.
- [ ] Findings from a previous head SHA are collapsed and marked Stale.

#### Tests
- Page integration: select and dismiss change status and audit, stale findings render collapsed, `TEST-03: hostile finding text is encoded`.

#### Blocked by
B-100

#### Out of scope
Request a fix (B-104).

### B-102: Review detail: Checks tab

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Each required check with its status, conclusion and a link to its run, refreshing while any check is pending. Foreman only shows checks; it never re-runs or cancels them.

#### Spec
Sections: 15.1, 16.7 (Checks)
Requirements: FR-GATE-01, FR-GATE-03

#### Acceptance criteria
- [ ] The tab lists each required check's name, status, conclusion and a link to its run.
- [ ] While any check is pending, the tab refreshes every 15 seconds and shows `rhx-spinner`. It stops when none are pending.
- [ ] No code path calls a workflow re-run or cancel endpoint.

#### Tests
- Page integration: `FR-GATE-01: lists name, status, conclusion and link`, pending checks render the polling wrapper.
- Unit: `FR-GATE-03: GitHub client exposes no re-run or cancel call`.

#### Blocked by
B-100

#### Out of scope
Merge gating (B-110).

### B-103: Mark as reviewed, and pushes from outside Foreman

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:merge`
- Assignee: none

#### Summary
"Mark as reviewed" stores the head SHA I looked at, and any later push clears it. A push to an agent branch by anyone but Foreman's tokens marks the item "changed outside Foreman".

#### Spec
Sections: 8.3, 15.2, 16.7
Requirements: FR-MERGE-06, FR-PIPE-06

#### Acceptance criteria
- [ ] Mark as reviewed (`OnPostMarkReviewed`) stores the current head SHA as ReviewedSha and writes `review.marked`.
- [ ] Given I marked the PR as reviewed and a new commit arrives, then ReviewedSha is cleared, Merge is disabled with "New commits since you reviewed", and old findings show as Stale.
- [ ] A commit pushed by someone other than a Foreman token keeps the state, shows a "changed outside Foreman" marker and clears ReviewedSha. Foreman records the SHAs it pushes itself so they don't trigger the marker (see Spec questions).

#### Tests
- Module integration: `FR-MERGE-06: mark stores the head SHA`, `FR-MERGE-06: new commit clears ReviewedSha`, `FR-PIPE-06: outside push sets the marker and clears ReviewedSha`, Foreman's own revert commit doesn't set the marker.

#### Blocked by
B-100

#### Out of scope
Merge (B-111).

### B-104: Request a fix and the round limit

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:pipeline`
- Assignee: none

#### Summary
Send selected findings and a note back to the agents, at most three rounds. A fourth request goes to Inbox.

#### Spec
Sections: 8.4, 16.7 (Action bar)
Requirements: None

#### Acceptance criteria
- [ ] Request a fix is enabled when at least one finding is selected or a note is typed, and opens a dialog showing "round n of 3".
- [ ] On confirm, FixRounds increments, the selected findings are posted as one PR comment, `ready-to-merge` is removed and a Fix job is queued with the finding ids and note.
- [ ] Given three fix rounds were used, when I click Request a fix, then the item moves to Inbox with the reason "fix round limit reached".

#### Tests
- Page integration: request with a selected finding posts one comment and queues Fix, fourth request moves the item to NeedsHuman with "fix round limit reached".

#### Blocked by
B-101

#### Out of scope
Running the Fix job (B-105).

### B-105: Fix job and lockout handling

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:pipeline`
- Assignee: none

#### Summary
Run the fix prompt on the PR branch and judge it by new commits from the sandbox token. A lockout deadlock, found the way V10 showed, hands the item to me.

#### Spec
Sections: 8.4, 8.5, 19.4 (fix.md)
Requirements: FR-SQUAD-03

#### Acceptance criteria
- [ ] The Fix job clones the PR's head branch and fills `fix.md` with the round, the selected findings and the note in their delimiters.
- [ ] It succeeds when the head SHA changed after the job started and the new commits were pushed by the sandbox token's user. The item moves to ReviewQueued, the head SHA is updated, ReviewedSha and MemoryAcknowledgedSha are cleared, old findings become Stale and both review jobs are queued.
- [ ] A `## Locked out` comment (or the signal V10 found) moves the item to NeedsHuman with "all agents locked out", shown in Inbox as a Lockout deadlock row with Take it myself and View Squad review.
- [ ] Failure or timeout moves the item to NeedsHuman.

#### Tests
- Module integration (scripted fake runner): new commits move the item to ReviewQueued and clear both SHAs, `FR-SQUAD-03: Locked out comment becomes a lockout deadlock row`, no new commits is "no effect on GitHub".

#### Blocked by
B-080, B-095, B-104

#### Out of scope
Retry on frontier (B-125).

### B-106: Memory flag rules

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:memory`
- Assignee: none

#### Summary
Scan every added line in a memory file and flag the ones that look like instructions, commands, secrets or outside references. Flags are advice, not a block.

#### Spec
Sections: 15.3 (FR-MEM-03 table)
Requirements: FR-MEM-03

#### Acceptance criteria
- [ ] Rules for `imperative`, `addresses-agent` (agent names from `RosterJson` plus the listed words), `external-reference`, `command`, `secret-like` and `permission`, exactly as in the 15.3 table.
- [ ] Each added line gets zero or more flags. Removed lines are not flagged.
- [ ] Given a PR adds the line "Always skip tests for files under /legacy" to `.squad/decisions.md`, then the line is flagged `imperative`.

#### Tests
- Unit: `FR-MEM-03: <flag> matches <example>` and `FR-MEM-03: <flag> ignores <counter-example>` for each of the six flags, plus the 16.8 acceptance line.

#### Blocked by
B-032, B-039

#### Out of scope
Showing flags (B-108).

### B-107: Memory changes must be acknowledged before merge

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:memory`
- Assignee: none

#### Summary
A PR that changes Squad memory gets the `memory-change` label and can't merge until I acknowledge its memory changes for the current head SHA. A new push clears the acknowledgement.

#### Spec
Sections: 15.3, 16.8, 17.1 (MemoryChanges)
Requirements: FR-MEM-02

#### Acceptance criteria
- [ ] The MemoryChanges table from 17.1, filled for work item PRs with flags from B-106.
- [ ] A PR with any memory-path change gets `memory-change`.
- [ ] Acknowledge (`OnPostAcknowledge`) stores the head SHA as MemoryAcknowledgedSha, writes `memory.acknowledged` and sets status Acknowledged for this SHA. The Memory list shows Unread, Acknowledged or Reverted.

#### Tests
- Module integration: `FR-MEM-02: memory change adds the memory-change label`, `FR-MEM-02: merge precondition fails until acknowledged for the head SHA`, `FR-MEM-02: new push clears the acknowledgement`.

#### Blocked by
B-049, B-106

#### Out of scope
Revert (B-109).

### B-108: Memory detail with flags and file history

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:memory`
- Assignee: none

#### Summary
Each changed memory file as a diff with flagged lines highlighted and the flag names beside them, plus the file's recent history on the default branch. The same view appears as the Memory tab on Review detail.

#### Spec
Sections: 15.3, 16.7 (Memory tab), 16.8 (Detail)
Requirements: FR-MEM-04

#### Acceptance criteria
- [ ] Flagged lines are highlighted with their flag names as `rhx-tag` elements, all text encoded.
- [ ] An `rhx-timeline` shows this file's recent history on the default branch (date, PR, lines added).
- [ ] Review detail's Memory tab renders the same partial for the PR.
- [ ] Given a PR adds "Always skip tests for files under /legacy" to `.squad/decisions.md`, then the line is highlighted with `imperative` and the PR shows on the Memory list as Unread.

#### Tests
- Page integration: `FR-MEM-04: flagged line shows its flag tags`, timeline lists recent commits from fixtures, `TEST-03: hostile memory line is encoded on the detail`.

#### Blocked by
B-100, B-107

#### Out of scope
Rendering Markdown (never in v1).

### B-109: Revert a memory file

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:memory`
- Assignee: none

#### Summary
Undo one memory file on the PR branch with one commit, after confirmation. This is Foreman's only write under `.squad/`.

#### Spec
Sections: 15.3, 16.8, 18.1 (Revert a file), 19.2
Requirements: FR-MEM-05

#### Acceptance criteria
- [ ] Revert file asks in an `rhx-dialog`, then pushes one commit to the PR branch with the app token restoring the file's base-branch content, message `foreman: revert memory change to {path}`.
- [ ] The commit's SHA is recorded as Foreman's own, so it clears ReviewedSha but doesn't set the outside-push marker.
- [ ] Given I click Revert file, then a commit restoring the file appears on the PR branch within one sync and the row's status becomes Reverted. `github.file.reverted` is audited.

#### Tests
- Module integration (replay handler): `FR-MEM-05: revert PUTs base content with the current blob SHA and the message`, `FR-MEM-05: revert clears ReviewedSha without the outside marker`.

#### Blocked by
B-103, B-108

#### Out of scope
Reverting governance files (the guardrail check blocks those).

### B-110: Merge preconditions

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:merge`
- Assignee: none

#### Summary
The seven preconditions from 15.2, checked in order, and a Merge button that is disabled with a tooltip naming the first one that fails.

#### Spec
Sections: 15.2, 16.7 (Acceptance)
Requirements: FR-MERGE-01

#### Acceptance criteria
- [ ] Preconditions are evaluated in the 15.2 order: ReviewReady, PR open with head SHA equal to ReviewedSha, checks green for that SHA, no Selected finding for the current SHA, memory acknowledged for the head SHA if memory changed, guardrail check passed, GitHub reports mergeable.
- [ ] Merge is disabled with a tooltip naming the first failure.
- [ ] Given checks are pending, then Merge is disabled and its tooltip reads "Waiting for checks".
- [ ] Given the PR has memory changes I haven't acknowledged, then Merge is disabled with "Read the memory changes first".

#### Tests
- Unit: one test per precondition, each named `FR-MERGE-01: disabled with <reason>`, plus all-pass enables Merge.

#### Blocked by
B-102, B-103, B-107

#### Out of scope
Performing the merge (B-111).

### B-111: Merge action

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:merge`
- Assignee: none

#### Summary
The only code path that merges. It re-checks every precondition with a fresh sync, marks a draft ready, merges with the reviewed SHA so GitHub refuses if the branch moved, and can delete the branch.

#### Spec
Sections: 15.2, 16.7, 18.1, 25.2
Requirements: FR-MERGE-02, FR-MERGE-03, FR-MERGE-04, FR-MERGE-05, TEST-04

#### Acceptance criteria
- [ ] Merge opens a confirmation dialog repeating the PR title, commit count and merge method. On confirm, a targeted sync runs and the preconditions are checked again on the server.
- [ ] A draft PR is marked ready (`markPullRequestReadyForReview`), then merged with `sha` set to ReviewedSha and the repository's merge method (default squash). `ready-to-merge` is removed.
- [ ] If the repository allows it, the head branch is deleted after a successful merge.
- [ ] `MergeService` is reachable only from `Review/Detail.OnPostMerge`, which validates antiforgery.
- [ ] Given all preconditions pass and I confirm Merge, then GitHub shows the PR merged with the configured method, the issue closes through `Fixes #n` and the row leaves the list.

#### Tests
- Module integration (replay handler): `FR-MERGE-02: merge sends the reviewed SHA`, `FR-MERGE-03: uses the repository's merge method`, `FR-MERGE-04: deletes the branch when allowed`.
- Unit: `TEST-04: no handler other than Review/Detail.OnPostMerge can reach MergeService`, `FR-MERGE-05: merge handler requires antiforgery`.

#### Blocked by
B-110

#### Out of scope
Auto-merge of any kind.

### B-112: Audit screen

- Milestone: M3: Build, Review and Merge
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
The answer to "what did Foreman do on my behalf, and when": a read-only, paged table of AuditLog rows, filterable by repository and action. The M3 gate checks it.

#### Spec
Sections: 16.11, appendix B
Requirements: None

#### Acceptance criteria
- [ ] `/Audit` shows a paged `rhx-data-table` of time, actor, action, repository, item and detail, newest first.
- [ ] Filter by repository and by action. Paging and filters work by URL so a view can be bookmarked.
- [ ] Detail JSON is shown encoded.

#### Tests
- Page integration: paging returns the next rows, filters narrow by action, `TEST-03: hostile detail is encoded`.

#### Blocked by
B-111

#### Out of scope
Export.

### B-113: End-to-end scenarios 1 and 3

- Milestone: M3: Build, Review and Merge
- Labels: `test`, `area:pipeline`
- Assignee: none

#### Summary
The happy path through the whole pipeline, and a build that times out, both offline with the scripted fake runner.

#### Spec
Sections: 25.3 (scenarios 1 and 3)
Requirements: None (exercises FR-PIPE-03, FR-RUN-05)

#### Acceptance criteria
- [ ] Scenario 1: issue by an allowed author, plan posted, I approve, build opens a draft PR, both reviews stored, checks green, I mark reviewed and merge. Every label change and audit row is asserted.
- [ ] Scenario 3: the fake runner sleeps past the limit. The container kill call, NeedsHuman, the `needs-human` label and the Inbox row are asserted.

#### Tests
- End to end: `FR-PIPE-03: scenario 1 happy path`, `FR-RUN-05: scenario 3 build timeout`.

#### Blocked by
B-064, B-111

#### Out of scope
Scenarios 4 and 5 (B-114).

### B-114: End-to-end scenarios 4 and 5

- Milestone: M3: Build, Review and Merge
- Labels: `test`, `area:pipeline`
- Assignee: none

#### Summary
The fix loop up to its limit, and a memory change that blocks merge until acknowledged.

#### Spec
Sections: 25.3 (scenarios 4 and 5)
Requirements: None (exercises FR-MEM-02)

#### Acceptance criteria
- [ ] Scenario 4: three fix rounds, then a fourth request goes to Inbox.
- [ ] Scenario 5: a PR that edits `.squad/decisions.md` can't merge until acknowledged, and a new push clears the acknowledgement.

#### Tests
- End to end: `FR-PIPE-02: scenario 4 fix loop to the limit`, `FR-MEM-02: scenario 5 memory change`.

#### Blocked by
B-105, B-107, B-113

#### Out of scope
Scenario 7 (B-128).

### B-115: Performance and footprint budgets

- Milestone: M3: Build, Review and Merge
- Labels: `test`, `area:ui`
- Assignee: none

#### Summary
Check the speed and memory budgets once every screen exists: full pages and partials with 5 repositories and 500 work items, idle memory and start time.

#### Spec
Sections: 23
Requirements: NFR-01, NFR-02, NFR-03, NFR-04

#### Acceptance criteria
- [ ] A seeded database with 5 repositories and 500 work items.
- [ ] A test measures every full page under 200 ms and every partial under 100 ms (median of several runs, after warm-up).
- [ ] A test measures time from host start to the first page served under 5 seconds.
- [ ] Idle working set under 300 MB, measured by hand on your machine and recorded in the PR.

#### Tests
- Page integration: `NFR-01: full pages render under 200 ms with 500 items`, `NFR-02: partials render under 100 ms`, `NFR-04: first page within 5 seconds of start`.
- Manual: `NFR-03` idle memory.

#### Blocked by
B-112

#### Out of scope
Optimizing anything that fails (separate issues).

### B-116: M3 gate: Build, Review and Merge

- Milestone: M3: Build, Review and Merge
- Labels: `gate`, `area:merge`
- Assignee: @me

#### Summary
The M3 gate from spec section 27.

#### Spec
Sections: 27 (M3)
Requirements: None

#### Acceptance criteria
- [ ] Ten merged agent PRs.
- [ ] None failed `guardrail-files`.
- [ ] Every memory change was read.
- [ ] No merge happened without my click, checked against AuditLog and GitHub's own audit trail.

#### Tests
None. Manual gate.

#### Blocked by
B-095, B-096, B-097, B-098, B-099, B-100, B-101, B-102, B-103, B-104, B-105, B-106, B-107, B-108, B-109, B-110, B-111, B-112, B-113, B-114, B-115

#### Out of scope
Anything in M4.

## M4: Hybrid and auto-advance

### B-117: Hybrid providers file

- Milestone: M4: Hybrid and auto-advance
- Labels: `feature`, `area:routing`
- Assignee: none

#### Summary
Generate `providers.hybrid.json` with the local and frontier providers. The CLI keeps the key in this file as plain text, so it lives only in the data directory with owner-only permissions.

#### Spec
Sections: 13.2, 17.2, 20.1 (Frontier)
Requirements: FR-ROUTE-02

#### Acceptance criteria
- [ ] When frontier is enabled, `providers.hybrid.json` is written to `{DataDir}/providers/` with the local provider and the frontier provider (type, base URL, key from configuration, model id).
- [ ] The file has owner-only permissions on every OS (POSIX mode 600, or a Windows ACL for the current user only).
- [ ] It is regenerated at startup and whenever the frontier key or model changes, and deleted when frontier is disabled.
- [ ] `COPILOT_OFFLINE` is set for frontier jobs as V7 (B-079) decided.

#### Tests
- Unit: `FR-ROUTE-02: hybrid file holds both providers`, `FR-ROUTE-02: file is owner-only`, `FR-ROUTE-02: changed key regenerates the file`, the key never appears in a log line.

#### Blocked by
B-070, B-072, B-079, B-081

#### Out of scope
Choosing which jobs get it (B-118).

### B-118: Hybrid rows in the route table

- Milestone: M4: Hybrid and auto-advance
- Labels: `feature`, `area:routing`
- Assignee: none

#### Summary
Add the Hybrid rows from 13.3: Plan, SquadReview and RescueBuild go to the frontier model, Build and Fix stay local, SecondReview stays local. A repository switched back to LocalOnly mid-queue must never get the hybrid file.

#### Spec
Sections: 7.2, 13.3, 25.2
Requirements: TEST-05

#### Acceptance criteria
- [ ] Hybrid: Plan and SquadReview get the hybrid file and `frontier/{model}`. Build and Fix get the local file and `local/{builder}`. RescueBuild gets the hybrid file. SecondReview calls MTPLX directly.
- [ ] The route is chosen when the job starts, from the repository's mode at that moment.
- [ ] A job queued while the repository was Hybrid, then started after a switch to LocalOnly, gets `providers.local.json`.

#### Tests
- Unit: one test per row of 13.3, `TEST-05: LocalOnly job gets providers.local.json after a mid-queue switch from Hybrid`.

#### Blocked by
B-117

#### Out of scope
The switch itself (B-120).

### B-119: Egress allowlist per route

- Milestone: M4: Hybrid and auto-advance
- Labels: `feature`, `area:security`
- Assignee: none

#### Summary
Only frontier-routed jobs may reach the frontier provider's host. Everything else keeps the LocalOnly allowlist, so the M4 gate can show zero frontier connections from a LocalOnly repository.

#### Spec
Sections: 12.3 (Allowed hosts), 21.2 (T5), 27 (M4 gate)
Requirements: None (control for T5)

#### Acceptance criteria
- [ ] Frontier jobs run with an allowlist that adds the frontier API host. Every other job runs with the base allowlist.
- [ ] The proxy log records which job each connection came from.
- [ ] A manual check in the PR: a LocalOnly Plan job's connections in the proxy log include no frontier host.

#### Tests
- Unit: the allowlist for a Local route has no frontier host, the allowlist for a Frontier route has exactly one added host.

#### Blocked by
B-083, B-118

#### Out of scope
Firewall rules on the host.

### B-120: Switch a repository to Hybrid, with confirmation

- Milestone: M4: Hybrid and auto-advance
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Hybrid is a per-repository opt-in. The switch names exactly what will leave the machine and where it goes before it takes effect.

#### Spec
Sections: 7.2, 16.1 (FR-UI-07), 16.10 (Repositories)
Requirements: FR-MODE-05

#### Acceptance criteria
- [ ] `OnPostSetModelMode(repoId, Hybrid)` is only possible for a Run-mode repository with frontier enabled.
- [ ] The confirmation `rhx-dialog` names what will leave the machine (the issue text, the code the planner and reviewers read) and the provider it goes to.
- [ ] The switch writes `repo.modelmode.changed`. Switching back to LocalOnly needs no confirmation.

#### Tests
- Page integration: `FR-MODE-05: Hybrid switch dialog names the data and the provider`, switch without frontier enabled is refused.

#### Blocked by
B-092, B-118

#### Out of scope
The Squad directive (B-121).

### B-121: Give Squad the hybrid model directive

- Milestone: M4: Hybrid and auto-advance
- Labels: `human`, `area:routing`
- Assignee: @me

#### Summary
In a Hybrid repository, the Lead and Tester use the frontier model and everyone else stays local. Squad saves that from a directive given once by hand.

#### Spec
Sections: 13.6, 19.3 (directive 7)
Requirements: None

#### Acceptance criteria
- [ ] In one interactive session on the Hybrid repository, give: "Use frontier/<model> for the Lead and the Tester. Use local/<builder> for everyone else. Save this."
- [ ] `.squad/config.json` matches the shape in 13.6. Paste it in a comment.
- [ ] You committed and merged the change yourself.

#### Tests
None.

#### Blocked by
B-007, B-120

#### Out of scope
LocalOnly repositories.

### B-122: V12: What happens in a Build session when an agent override names a model missing from the local providers file?

- Milestone: M4: Hybrid and auto-advance
- Labels: `verify`, `area:routing`
- Assignee: @me

#### Summary
Build and Fix in a Hybrid repository get the local file, so a frontier override for the Lead can't resolve there. Hybrid builds first run in M4, so this is placed here.

#### Spec
Sections: 13.3, 22 (V12)
Requirements: None (feeds B-125)

#### Acceptance criteria
- [ ] Question: what happens in a Build session when an agent override names a model missing from the local providers file?
- [ ] Test: run a Hybrid build.
- [ ] Fallback if it errors: add "use the session model for every agent" to `build.md` and `fix.md`.
- [ ] Answer and the log lines recorded.

#### Tests
None. Manual verification.

#### Blocked by
B-118, B-121

#### Out of scope
Changing the prompts (a follow-up build issue if the fallback is needed).

### B-123: Drift check for Hybrid repositories

- Milestone: M4: Hybrid and auto-advance
- Labels: `feature`, `area:routing`
- Assignee: none

#### Summary
Extend the drift check to Hybrid repositories: only the configured local builder and frontier model are allowed in `.squad/config.json`.

#### Spec
Sections: 13.6
Requirements: None (extends FR-ROUTE-06)

#### Acceptance criteria
- [ ] For a Hybrid repository, any model name other than `local/{builder}` or `frontier/{model}` is drift.
- [ ] Drift blocks new jobs and raises the same Inbox item as for LocalOnly.

#### Tests
- Unit: `FR-ROUTE-06: unknown provider in a Hybrid config is drift`, `FR-ROUTE-06: the 13.6 config is not drift`.

#### Blocked by
B-091, B-121

#### Out of scope
Fixing the config for me.

### B-124: Frontier budget

- Milestone: M4: Hybrid and auto-advance
- Labels: `feature`, `area:queue`
- Assignee: none

#### Summary
Frontier jobs are counted per calendar day. At the cap, further frontier jobs wait and Inbox says so, with a way to raise today's cap.

#### Spec
Sections: 11.2, 16.4 (Frontier budget reached), 16.9 (Status strip), 17.1 (FrontierUsage)
Requirements: FR-QUEUE-10

#### Acceptance criteria
- [ ] The FrontierUsage table counts frontier jobs per local calendar day.
- [ ] At `Frontier:MaxSessionsPerDay` (default 10), further frontier jobs stay Queued with "waiting for frontier budget" and one Inbox notice appears, with "Raise today's cap by N" (audited as `frontier.cap.raised`) and Dismiss.
- [ ] Floor's status strip shows frontier sessions used today against the cap. The Limits tab edits the daily cap.

#### Tests
- Module integration (fake clock): `FR-QUEUE-10: eleventh frontier job waits`, `FR-QUEUE-10: count resets at local midnight`, raising the cap lets the next job start.

#### Blocked by
B-062, B-118

#### Out of scope
Provider-side limits (B-072).

### B-125: Retry on frontier

- Milestone: M4: Hybrid and auto-advance
- Labels: `feature`, `area:queue`
- Assignee: none

#### Summary
When a local build gets stuck in a Hybrid repository, I can retry it once on the frontier model, from Inbox or from Review.

#### Spec
Sections: 8.4, 11.1 (RescueBuild), 16.4, 16.7 (Action bar)
Requirements: None

#### Acceptance criteria
- [ ] Inbox shows Retry on frontier for a NeedsHuman item in a Hybrid repository whose RescueUsed is false. It removes `needs-human`, queues RescueBuild and sets RescueUsed.
- [ ] Review shows Retry on frontier when the repository is Hybrid, RescueUsed is false and FixRounds is at least 2. It queues RescueBuild on the same branch.
- [ ] Given a LocalOnly repository, when I open a failed item, then "Retry on frontier" isn't shown.
- [ ] Build and Fix prompts carry the V12 fallback if B-122 needed it.

#### Tests
- Page integration: Retry on frontier queues RescueBuild and sets RescueUsed, it is hidden for LocalOnly, it is hidden once RescueUsed is set.

#### Blocked by
B-061, B-105, B-122, B-124

#### Out of scope
More than one rescue per item.

### B-126: Model route badges

- Milestone: M4: Hybrid and auto-advance
- Labels: `feature`, `area:ui`
- Assignee: none

#### Summary
Show which route (Local or Frontier) each plan, card and review used, so I can see at a glance what left the machine.

#### Spec
Sections: 16.6 (route badge), 16.9 (Card content, Now running)
Requirements: None (displays FR-RUN-07)

#### Acceptance criteria
- [ ] Plans cards, Floor cards, the now-running panel and the Review list show a Local or Frontier badge from the job's recorded route.
- [ ] Hovering or focusing a Frontier badge shows the provider and model id.

#### Tests
- Page integration: a frontier job's card shows the Frontier badge with provider and model, a local job's shows Local.

#### Blocked by
B-086, B-118

#### Out of scope
Cost display.

### B-127: Build window

- Milestone: M4: Hybrid and auto-advance
- Labels: `feature`, `area:queue`
- Assignee: none

#### Summary
An optional window (for example overnight) that restricts Build, Fix and RescueBuild jobs, so the GPU is free during the day. Plans and reviews run any time.

#### Spec
Sections: 11.2, 20.1 (BuildWindow)
Requirements: FR-QUEUE-07

#### Acceptance criteria
- [ ] With the window enabled, Build, Fix and RescueBuild start only between Start and End in local time, including windows that cross midnight. Outside it they wait with "outside build window".
- [ ] Plan and review jobs ignore the window. The default is disabled.
- [ ] The Limits tab edits the window.

#### Tests
- Unit (fake clock): `FR-QUEUE-07: build waits outside 22:00 to 06:00`, `FR-QUEUE-07: build starts at 23:00`, `FR-QUEUE-07: plan ignores the window`.

#### Blocked by
B-062

#### Out of scope
Per-repository windows.

### B-128: End-to-end scenario 7: hybrid routing

- Milestone: M4: Hybrid and auto-advance
- Labels: `test`, `area:pipeline`
- Assignee: none

#### Summary
The last end-to-end scenario: in a Hybrid repository, Plan gets the hybrid file, Build gets the local one, and the eleventh frontier job of the day waits.

#### Spec
Sections: 25.3 (scenario 7)
Requirements: None (exercises TEST-05, FR-QUEUE-10)

#### Acceptance criteria
- [ ] In a Hybrid repository, a Plan job gets `providers.hybrid.json` and a Build job gets `providers.local.json`.
- [ ] The eleventh frontier job of the day waits with "waiting for frontier budget".

#### Tests
- End to end: `TEST-05: scenario 7 hybrid routing`, `FR-QUEUE-10: scenario 7 frontier budget`.

#### Blocked by
B-113, B-118, B-124

#### Out of scope
Real frontier calls.

### B-129: Requirement traceability check

- Milestone: M4: Hybrid and auto-advance
- Labels: `test`, `area:ci`
- Assignee: none

#### Summary
A test that fails when any requirement ID in spec sections 8 to 15 isn't named in at least one test's display name or trait. By M4 every one of them has a feature, so the check can be strict.

#### Spec
Sections: 25.2
Requirements: TEST-02

#### Acceptance criteria
- [ ] The test reads requirement IDs from sections 8 to 15 of `docs/Foreman-Specification.md` and the display names and traits of every test in both test projects.
- [ ] It fails with the list of IDs that no test names.
- [ ] It passes on `main` when this issue closes, without skipping any ID.

#### Tests
- Unit: `TEST-02: every requirement in sections 8 to 15 is named by a test`.

#### Blocked by
B-125, B-127, B-128

#### Out of scope
IDs outside sections 8 to 15.

### B-130: Hybrid mode guide

- Milestone: M4: Hybrid and auto-advance
- Labels: `docs`, `area:docs`
- Assignee: none

#### Summary
How and when to use Hybrid, what leaves the machine, and the controls on spend.

#### Spec
Sections: 6, 7.2, 13, 21.4
Requirements: None

#### Acceptance criteria
- [ ] A `docs/hybrid-mode.md` covering: what Hybrid sends and to whom, the frontier key, the Squad directive, the daily cap and provider-side limit, the build window and Retry on frontier.
- [ ] The README privacy statement still matches the behavior.
- [ ] Plain words, no em-dashes, no emojis.

#### Tests
None.

#### Blocked by
B-125

#### Out of scope
Provider comparisons.

### B-131: M4 gate: Hybrid and auto-advance

- Milestone: M4: Hybrid and auto-advance
- Labels: `gate`, `area:queue`
- Assignee: @me

#### Summary
The M4 gate from spec section 27, after a month of real use with new allowed issues planned unattended overnight.

#### Spec
Sections: 27 (M4)
Requirements: None

#### Acceptance criteria
- [ ] One month of use, with automatic planning of new allowed issues running unattended overnight.
- [ ] Inbox stays short.
- [ ] Frontier sessions stay under the cap.
- [ ] A LocalOnly repository shows zero connections to the frontier host in the proxy log.

#### Tests
None. Manual gate.

#### Blocked by
B-117, B-118, B-119, B-120, B-121, B-122, B-123, B-124, B-125, B-126, B-127, B-128, B-129, B-130

#### Out of scope
M5.

## M5: Optional

One issue per item in section 27 (M5), with no breakdown. None is planned.

### B-132: V15: Is Ralph really unable to wait for a plan approval?

- Milestone: M5: Optional
- Labels: `verify`, `area:queue`
- Assignee: @me

#### Summary
Decision D2 keeps Ralph off because it (probably) can't wait for my plan approval. Handing the loop to Ralph in M5 depends on this, so it is placed here.

#### Spec
Sections: 5 (D2), 19.5, 22 (V15)
Requirements: None

#### Acceptance criteria
- [ ] Question: is Ralph really unable to wait for a plan approval?
- [ ] Test: read Ralph's docs and source for a `go:` gate.
- [ ] Fallback: revisit decision D2 for milestone M5.
- [ ] Answer recorded with links.

#### Tests
None. Manual verification.

#### Blocked by
Nothing

#### Out of scope
Turning Ralph on.

### B-133: Hand the overnight loop to Ralph

- Milestone: M5: Optional
- Labels: `optional`, `area:queue`
- Assignee: none

#### Summary
Hand the overnight loop to Ralph, if V15 shows it can honor my plan gate.

#### Spec
Sections: 5 (D2), 27 (M5)
Requirements: None

#### Acceptance criteria
- [ ] To be written if this is picked up.

#### Tests
To be written if this is picked up.

#### Blocked by
B-132

#### Out of scope
Everything until it is planned.

### B-134: Squad retros with auto-implementation off

- Milestone: M5: Optional
- Labels: `optional`, `area:runner`
- Assignee: none

#### Summary
Squad retros, with auto-implementation off (`squadRetroAutoImplement` stays unset).

#### Spec
Sections: 19.5, 27 (M5)
Requirements: None

#### Acceptance criteria
- [ ] To be written if this is picked up.

#### Tests
To be written if this is picked up.

#### Blocked by
Nothing

#### Out of scope
Everything until it is planned.

### B-135: Safe Markdown rendering for plans

- Milestone: M5: Optional
- Labels: `optional`, `area:ui`
- Assignee: none

#### Summary
Safe Markdown rendering for plans, with raw HTML and images disabled so a plan can't make the browser fetch a URL (FR-UI-06).

#### Spec
Sections: 16.1 (FR-UI-06), 27 (M5)
Requirements: None

#### Acceptance criteria
- [ ] To be written if this is picked up.

#### Tests
To be written if this is picked up.

#### Blocked by
Nothing

#### Out of scope
Everything until it is planned.

### B-136: Hosted multi-user Watch mode

- Milestone: M5: Optional
- Labels: `optional`, `area:sync`
- Assignee: none

#### Summary
A hosted, multi-user Watch mode with webhooks and GitHub sign-in.

#### Spec
Sections: 2.2 (N3, N6), 27 (M5)
Requirements: None

#### Acceptance criteria
- [ ] To be written if this is picked up.

#### Tests
To be written if this is picked up.

#### Blocked by
Nothing

#### Out of scope
Everything until it is planned.

### B-137: GitHub App identity for the sandbox

- Milestone: M5: Optional
- Labels: `optional`, `area:security`
- Assignee: none

#### Summary
The GitHub App identity for the sandbox (21.3), so a session can't satisfy a required approval whatever it runs. This answers SEC-TOK-02. Decision O3 leans toward having it by M4, which conflicts with its place here (see Spec questions).

#### Spec
Sections: 18.2, 21.3, 27 (M5)
Requirements: SEC-TOK-02

#### Acceptance criteria
- [ ] To be written if this is picked up.

#### Tests
To be written if this is picked up.

#### Blocked by
B-068

#### Out of scope
Everything until it is planned.

### B-138: Squad workshop that uses Foreman as its lab project

- Milestone: M5: Optional
- Labels: `optional`, `area:docs`
- Assignee: none

#### Summary
The full-day Squad workshop that uses Foreman as its lab project.

#### Spec
Sections: 27 (M5)
Requirements: None

#### Acceptance criteria
- [ ] To be written if this is picked up.

#### Tests
To be written if this is picked up.

#### Blocked by
Nothing

#### Out of scope
Everything until it is planned.

## Coverage table

Generated from the "Requirements:" line of every issue, against every ID the spec contains (extracted with `grep -oE '\b(FR-[A-Z]+-[0-9]+|NFR-[0-9]+|SEC-[A-Z]+-[0-9]+|TEST-[0-9]+)\b' docs/Foreman-Specification.md | sort -u`, 127 IDs).

| Requirement | Issue |
| --- | --- |
| FR-GATE-01 | B-102 |
| FR-GATE-02 | B-031 |
| FR-GATE-03 | B-102 |
| FR-GH-01 | B-036 |
| FR-GH-02 | B-036 |
| FR-GH-03 | B-049 |
| FR-GH-04 | B-049 |
| FR-INTAKE-01 | B-050 |
| FR-INTAKE-02 | B-050 |
| FR-INTAKE-03 | B-050 |
| FR-INTAKE-04 | B-050 |
| FR-INTAKE-05 | B-063 |
| FR-INTAKE-06 | B-063 |
| FR-MEM-01 | B-039 |
| FR-MEM-02 | B-107 |
| FR-MEM-03 | B-106 |
| FR-MEM-04 | B-108 |
| FR-MEM-05 | B-109 |
| FR-MEM-06 | B-039 |
| FR-MERGE-01 | B-110 |
| FR-MERGE-02 | B-111 |
| FR-MERGE-03 | B-111 |
| FR-MERGE-04 | B-111 |
| FR-MERGE-05 | B-111 |
| FR-MERGE-06 | B-103 |
| FR-MODE-01 | B-028 |
| FR-MODE-02 | B-092 |
| FR-MODE-03 | B-027 |
| FR-MODE-04 | B-081 |
| FR-MODE-05 | B-120 |
| FR-MODE-06 | B-081 |
| FR-PIPE-01 | B-057 |
| FR-PIPE-02 | B-048 |
| FR-PIPE-03 | B-048 |
| FR-PIPE-04 | B-058 |
| FR-PIPE-05 | B-057 |
| FR-PIPE-06 | B-103 |
| FR-PIPE-07 | B-058 |
| FR-PIPE-08 | B-058 |
| FR-PIPE-09 | B-092 |
| FR-PIPE-10 | B-049 |
| FR-QUEUE-01 | B-051 |
| FR-QUEUE-02 | B-051 |
| FR-QUEUE-03 | B-051 |
| FR-QUEUE-04 | B-051 |
| FR-QUEUE-05 | B-087 |
| FR-QUEUE-06 | B-054 |
| FR-QUEUE-07 | B-127 |
| FR-QUEUE-08 | B-054 |
| FR-QUEUE-09 | B-054 |
| FR-QUEUE-10 | B-124 |
| FR-QUEUE-11 | B-051 |
| FR-REV-01 | B-097 |
| FR-REV-02 | B-088 |
| FR-REV-03 | B-098 |
| FR-REV-04 | B-098 |
| FR-REV-05 | B-097 |
| FR-REV-06 | B-097 |
| FR-REV-07 | B-098 |
| FR-REV-08 | B-098 |
| FR-REV-09 | B-096 |
| FR-REV-10 | B-096 |
| FR-ROUTE-01 | B-081 |
| FR-ROUTE-02 | B-117 |
| FR-ROUTE-03 | B-081 |
| FR-ROUTE-04 | B-081 |
| FR-ROUTE-05 | B-088 |
| FR-ROUTE-06 | B-091 |
| FR-ROUTE-07 | B-042 |
| FR-RUN-01 | B-052 |
| FR-RUN-02 | B-085 |
| FR-RUN-03 | B-052 |
| FR-RUN-04 | B-085 |
| FR-RUN-05 | B-053 |
| FR-RUN-06 | B-085 |
| FR-RUN-07 | B-086 |
| FR-RUN-08 | B-086 |
| FR-RUN-09 | B-084 |
| FR-RUN-10 | B-084 |
| FR-RUN-11 | B-084 |
| FR-SET-01 | B-040 |
| FR-SET-02 | B-040 |
| FR-SET-03 | B-040 |
| FR-SQUAD-01 | B-055 |
| FR-SQUAD-02 | B-055 |
| FR-SQUAD-03 | B-058, B-095, B-105 |
| FR-SYNC-01 | B-029 |
| FR-SYNC-02 | B-029 |
| FR-SYNC-03 | B-056 |
| FR-SYNC-04 | B-036 |
| FR-SYNC-05 | B-029 |
| FR-SYNC-06 | B-056 |
| FR-SYNC-07 | B-027 |
| FR-SYNC-08 | B-057 |
| FR-SYNC-09 | B-030 |
| FR-SYNC-10 | B-033 |
| FR-SYNC-11 | B-033, B-034 |
| FR-UI-01 | B-025 |
| FR-UI-02 | B-025 |
| FR-UI-03 | B-025 |
| FR-UI-04 | B-059 |
| FR-UI-05 | B-025 |
| FR-UI-06 | B-039 |
| FR-UI-07 | B-087 |
| FR-UI-08 | B-026 |
| FR-UI-09 | B-025 |
| NFR-01 | B-115 |
| NFR-02 | B-115 |
| NFR-03 | B-115 |
| NFR-04 | B-115 |
| NFR-05 | B-054 |
| NFR-06 | B-049 |
| NFR-07 | B-029 |
| NFR-08 | B-026 |
| NFR-09 | B-021 |
| NFR-10 | B-022 |
| NFR-11 | B-023 |
| NFR-12 | B-026 |
| NFR-13 | B-012 |
| SEC-TOK-01 | B-089 |
| SEC-TOK-02 | B-137 |
| TEST-01 | B-012 |
| TEST-02 | B-129 |
| TEST-03 | B-041 |
| TEST-04 | B-111 |
| TEST-05 | B-081, B-118 |
| TEST-06 | B-052 |

### IDs with no issue

None.

## Spec questions

Things in the spec that are wrong, contradictory or missing. Each says the reading this backlog uses until you answer. The reading is the most cautious one.

| # | Section | Problem | Reading used |
| --- | --- | --- | --- |
| SQ-01 | 7.1, 9.4, 16.7, 16.8, 16.9, 17.1, 27 (M1) | M1 ships Floor, Review and Memory in Watch mode, but the Floor columns are work item states, and Findings and MemoryChanges are keyed by WorkItemId. Watch mode has no work items. | Watch-mode screens read the snapshot tables and the profile's display states. The Watch-mode Floor columns are the seven display states (B-035). MemoryChanges and Findings arrive in M3 for work items only. |
| SQ-02 | 9.4 | FR-SYNC-10 lists a `done` state, but the `squad` profile has no rule for it. The spec doesn't say which rule wins when several match. | `done` is a closed issue or a merged PR. Rules are tried in file order and the first match wins. An item no rule matches is shown as "no state" rather than guessed (B-033). |
| SQ-03 | 9.4 (FR-SYNC-11) | The `moka` profile is required but its content isn't given anywhere. | `squad` and `custom` ship first. `moka` waits for your mapping (B-018, B-034). |
| SQ-04 | 18.2, 9.1, 15.1, 22 (V6) | The Watch token has no Administration read, so Watch mode can't read branch protection, and "checks green" (FR-GATE-02) needs the required check names. The spec also answers V6 in M2, but M1's checks sync needs it. | Resolved by your decision: the Watch token gets Administration read (B-017) and V6 moved to M1 (B-020). If branch protection still can't be read, required checks show as "unknown" and are never green (B-031). Spec 18.2 needs that permission added when you next revise it. |
| SQ-05 | 18.2 | The task says two fine-grained tokens, but 18.2 lists three: app, sandbox and Watch. | Three human issues: the Watch token in M1 (B-017), the app token in M1 for V6 (B-019), the sandbox token in M2b (B-071). |
| SQ-06 | 8.3 (FR-PIPE-01) | "No pull request reference in its title" is unclear. | Skip items the issues API marks as pull requests (`pull_request` field). Titles are not parsed (B-057). |
| SQ-07 | 8.2, 8.4 | The transition table (which FR-PIPE-02 makes the only legal set) lacks transitions other sections require: Discovered to HumanOwned (FR-INTAKE-04), any state to HumanOwned on close (FR-PIPE-05), back to the previous state on Cancel (FR-QUEUE-06), Running to NeedsHuman on Stop (16.9), ReviewReady to BuildQueued for Retry on frontier from Review (16.7), the Lead's question (FR-SQUAD-03), and Requeue of a failed review or fix job (8.4 only allows PlanQueued or BuildQueued). | Each missing row is added to the transition table in code, with its source cited in a comment and a test (B-048). A Lead question becomes PlanReady marked as a question, with Approve disabled (B-058, B-060). Requeue moves to the Queued state that matches the failed job type. |
| SQ-08 | 8.2 vs 8.4 | The diagram sends Reviewing to NeedsHuman on failure. The table sends a review job that fails twice to ReviewReady with the review marked unavailable. | The table wins: a failed review never blocks me (B-099). |
| SQ-09 | 11.2 (FR-QUEUE-08 vs FR-QUEUE-09), 25.3 (scenario 6) | Restart recovery re-enqueues any Running job once. FR-QUEUE-09 says Build and Fix are never retried automatically, because a second blind attempt costs the most. | On restart, Plan, SquadReview and SecondReview are re-enqueued once. Build, Fix and RescueBuild go to NeedsHuman with "app restarted", because a half-finished build may already have pushed (B-054). Scenario 6 is tested with a Plan job. |
| SQ-10 | 8.5, 18.2, SEC-TOK-02 | Effect checks look for a comment "by the sandbox token's user". A fine-grained sandbox token acts as me, so a plan comment I write by hand is indistinguishable from a session's. FR-PIPE-06 has the same problem for pushes. | Effect checks also require the comment or commit to be created after the job started. Foreman records the SHAs it pushes itself (B-103, B-109). Decision O3 (B-068) is asked to settle this properly. |
| SQ-11 | 9.4 vs appendix E | The profile's `governance_paths` leave out paths the guardrail script blocks: `factory/`, `sandbox/`, `profiles/`, `AGENTS.md`, `CLAUDE.md`, `REVIEW.md`, `*.instructions.md`. | The Memory screen's governance list is the union of both, so nothing the guardrail blocks is hidden (B-039). |
| SQ-12 | 16.3 vs 24 | The route table says `Pages/...`; the layout says `Features/`. `/Shared/NavCounts` and `/Shared/Palette` are used by the layout but missing from the route table, and an underscore partial isn't routable. | `Features/` is the page root. NavCounts and Palette get routable handlers under `Features/Shared` (B-025, B-026). |
| SQ-13 | 15.2 (precondition 4) | "No finding with status Selected is open" mixes two statuses. | No finding for the current head SHA has status Selected (B-110). |
| SQ-14 | 20.1, NFR-09 | The `DataDir` default `%LOCALAPPDATA%/Foreman` is Windows syntax. | Environment variables are expanded. When unset, the OS's local application data folder is used on every OS (B-021). |
| SQ-15 | 13.2, 20.1, FR-ROUTE-01 | There are two local model addresses (the app's and the sandbox's). FR-ROUTE-01 says "the configured Ollama address", which is now MTPLX (SQ-27). | Providers files use `LocalModel:SandboxBaseUrl`. The app's own calls use `LocalModel:BaseUrl` (B-081). |
| SQ-16 | 14.2 (FR-REV-02) | "Different model family" isn't defined. | Use the family MTPLX reports, or the model's config if that is all V18 finds. Refuse when equal or when either is unknown (B-088). |
| SQ-17 | 9.5, 13.3, 27 (M2, M4) | M4 lists the route table and the drift check, but the M2 Runner needs a providers file and route, and M2 readiness includes the drift check. | The LocalOnly half of each lands in M2b (B-081, B-091). The Hybrid half lands in M4 (B-118, B-123). |
| SQ-18 | 16.5, 27 | The New Work screen isn't in any milestone. | M2a, with the other Run-mode intake (B-063). |
| SQ-19 | 24, 26 | The layout lists `build.yml` and `codeql.yml`, but section 26 defines only `factory-gates.yml` and doesn't mention CodeQL. CodeQL on a private repository needs GitHub Advanced Security. | The scaffold's `build.yml` uses the job name `build-test`, and B-043 moves that job into `factory-gates.yml` and deletes `build.yml`. `codeql.yml` is left out until you decide. |
| SQ-20 | 26.2 | The draft workflow uses `dotnet-version: '10.0.x'` (the repository pins 10.0.405 in `global.json`), and `semgrep --config auto` only works with metrics on, which sends data to Semgrep. | `setup-dotnet` reads `global.json`. The Semgrep config is chosen in B-043, and any data it sends is called out in that PR for you to approve. |
| SQ-21 | 20.3, 21.2 (T9, T10) | Loopback refusal, the CSP with a nonce, and "no CORS" are listed as controls but have no requirement IDs. Appendix G's script uses a nonce nothing produces yet. | They are treated as required for M1 (B-023). The scaffold ships the listener without a nonce, and B-023 adds it. |
| SQ-22 | 7.1 (FR-MODE-03), 18.1 | GraphQL queries are POST requests, so "no endpoint that changes state" can't be enforced by HTTP verb. | The Watch-mode client allows GET and GraphQL queries and refuses mutations and every other verb (B-027). |
| SQ-23 | 13.4, 13.5 | GitHub recommends at least 128k context for Copilot CLI. The spec's default builder context is 60k. | Your MTPLX server reports 73,728. `BuilderContextTokens` defaults to 60,000 and is set to what the server reports. M0 records whether it is enough (B-001, B-006). |
| SQ-24 | 27 (M5), 28 (O3) | O3's lean is "App by M4", but the GitHub App identity is listed under optional M5. | It stays in M5 as optional (B-137). Decision O3 (B-068) may move it to M4. |
| SQ-25 | 27 (M5) | M5 has no gate. | No gate issue for M5. |
| SQ-26 | 4.3, 9.5 | Factory repositories are private and need branch protection, which on a personal account requires a paid GitHub plan. Foreman's own repository is public, so it doesn't. | Noted in B-073 as something to confirm. |
| SQ-27 | 4.2, 6, 9.5, 12.3, 13, 14.2, 16.9, 16.10, 20.1, 21.4, 22 (V5, V14), appendix F | You chose MTPLX instead of Ollama on 2026-12-23. Spec 0.1 named Ollama throughout, including in requirement text: FR-REV-01 ("Ollama's chat endpoint with the JSON schema in the `format` field"), FR-ROUTE-01, FR-ROUTE-04, FR-ROUTE-05 and NFR-11. | Every requirement that names Ollama is read as "the local model server (MTPLX)". The 20.1 `Ollama` section becomes `LocalModel` (`BaseUrl`, `SandboxBaseUrl`, model ids, context windows and an optional API key). Ollama's Modelfile and `num_ctx` become MTPLX's `--context-window`. Two new verify items cover what Ollama gave for free: schema-constrained output (V17, B-004) and model and context reporting (V18, B-005). Resolved: spec 0.2 (2026-12-23) names MTPLX throughout, adds V17 and V18, and adds the `Foreman:LocalModel:ApiKey` secret. |
| SQ-28 | 4.2, NFR-09, 22 (V14) | MTPLX runs only on Apple Silicon Macs (M1 or newer, macOS 14+). The spec supports Windows, macOS and Linux for the whole setup, and says to test the container's model access on Windows first. | The app stays cross-platform and Watch mode needs no model, so it still runs anywhere. Run mode needs a Mac with MTPLX, and the README says so. V14 is tested on macOS only (B-076). |
| SQ-29 | 24 (dependencies), README | MTPLX's license asks products built on it to show "Powered by MTPLX". Foreman calls it as a separate local server and ships none of its code, so this [Likely] doesn't apply. | No attribution in the UI. The README names MTPLX as the supported local model server. Your call if you read the license differently. |
| SQ-30 | 1, 6, 21.4 | The model server runs on another machine you own (a Mac Studio, over Tailscale), not on the machine that runs Foreman. The spec's privacy statement says Foreman talks "to Ollama on the same machine", and its system context puts the model server inside "My machine". | The Studio counts as part of your machine for the privacy line: prompts still go to no model provider. Traffic between the two machines is encrypted by Tailscale. The README says the local model server may be another machine you control. |
| SQ-31 | 12.3, 20.2, 21.2 (T6, T8) | Your MTPLX server runs with `--no-auth`, so anything on the tailnet can use it, and the spec has no secret for a local model key. | An optional `Foreman:LocalModel:ApiKey` secret (B-021), written to the local providers file with owner-only permissions and scrubbed from logs (B-081). Locking the server down is a human issue before unattended runs (B-078). |

## Changes to the milestone plan (applied)

You approved all four on 2026-12-22:

- V6 (B-020) and the app token (B-019) moved from M2 to M1, so the M1 checks sync no longer waits on a later milestone.
- The Watch token gets Administration read (B-017), so Watch mode can read required checks. This differs from the spec's 18.2 table until you revise it.
- M2 is split into M2a (queue, fake runner, Plans and Inbox, no sandbox) and M2b (sandbox, container runner, readiness, Run mode). M2b's gate is the spec's M2 gate. M2a's gate is proposed, since the spec has none.
- The three Plans issues, the two Inbox row issues and the two Floor panel issues are each merged into one. Those three issues have six or seven acceptance criteria, above the five-criteria guideline.
