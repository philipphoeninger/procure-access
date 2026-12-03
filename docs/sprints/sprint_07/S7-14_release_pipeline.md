<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S7-14 — Release pipeline with check-release-config

> **Sprint:** 07, task S7-14 (P0, 1 point; ROADMAP GP.d). **Issues:** none (`TECH_DEBT_v7.md` §3.2, TD-29). **Requirements / invariants:** R-SHL-07, R-SUG-01 (their release-check criteria); no invariant activated (the release check is not an invariant, TESTING V116, V306).
> **Status:** in review (pull request #494 open). By Claude Code (subagent) on 2026-12-03; main merged in on 2026-12-03 (§6: renumbered to ARCHITECTURE v118 / C206, TESTING v123 / V447, CODEBASE §2.131).
> **Scope:** the sprint row: a workflow started by hand that builds the production images and runs `scripts/check-release-config.mjs`, so a placeholder legal text, the `example.invalid` suggestion channel or a missing or default public address stops a release and names each reason; a test of the script per reason; `TECHNICAL.md` §3.3, §4.2. Not in this pull request: a deployment to production, a production workflow, the texts themselves.
> **Owner decisions:** none for this task. One design choice is made in the plan and open for the owner's review (open point 1: where the workflow reads the public address from).

## 0. Plan (written before the code; the owner could not be asked)

- **Starting point:** `check-release-config.mjs` refuses the O-6 placeholder channel and the three placeholder legal pages, but nothing runs it except by hand (TD-29, S6-28 P2). Its self-test runs in CI stage 1. Nothing checks the public address before a release; the API refuses the default `App:BaseUrl` only at its start on the server (C196).
- **Files:**
  - `scripts/check-release-config.mjs`: a third part, the public address of the release, taken as the first argument (as `smoke-deployment.mjs` and `check-client-proxy.mjs` take it): refused when missing, when it is the default `App:BaseUrl` of `appsettings.json` (read from the file, so the check stays in step), when its host is a reserved example name (`.example`, `.invalid`, `.test`, `localhost`, `example.com` …; `.env.example` shows `https://procureaccess.example`), or when it is not an absolute https address. Each reason one `::error` line; workflow-command characters in a message escaped.
  - `scripts/check-release-config.test.mjs`: a test per reason of the address, the whole release with an address, the script's exit code with and without it.
  - `.github/workflows/release-check.yml` (new): `workflow_dispatch` only; job *Release configuration* runs the script with the repository variable `PRODUCTION_URL` (not a secret: the site shows it); job *Production images* runs `docker compose --profile backup build` with `.env.example` (the four images a production host builds; nothing starts, nothing is pushed). No secret, `contents: read`.
  - Docs: `TECHNICAL.md` §3.3, §4.2; `ARCHITECTURE` v116 (C204, §9.7, §10.3; v118 / C206 after the merge of main, §6); `TESTING` v122 (V442; v123 / V447 after the merge; §3.4, §8.2 stage 1 text); `CODEBASE` §2.0, §2.129, §3, §4; `CLAUDE.md` §4, §5 (one line each, size neutral); this protocol.
- **Invariants:** none flipped. **EF migration:** none. **Dependencies:** none (Node built-ins, actions already pinned in `ci.yml`). **UI:** none (no screen, no Figma frame, no UX key).
- **Showing the failing run:** `workflow_dispatch` works only for a workflow on the default branch, so one commit adds a temporary `push` trigger for this branch, the run fails with every reason, and the next commit removes the trigger (§4).
- **One session.** No split.

The plan held; deviations are named in §2 (none in scope; two small additions: the `ci.yml` comment points to the new workflow, and the SPEC header names the new ARCHITECTURE and TESTING versions).

## 1. Starting point

- `scripts/check-release-config.mjs` (S3-21, S6-28) refused the O-6 placeholder channel `mailto:kriterium-vorschlagen@example.invalid` of `environment.prod.ts` and the three legal pages while they carry `<!-- PLATZHALTER -->`. Its self-test ran in CI stage 1; the check itself ran nowhere (`TECHNICAL.md` §3.3: „not part of CI; run it before every production release“). TD-29 and S6-28 P2 named the missing pipeline.
- The public address was checked only by the API at its start, outside `Development` and `E2E`: `ClientLinks.EnsureDeploymentAddress` refuses the default `App:BaseUrl` (`http://procureaccess.tech:4200`) and any address that is not absolute http(s) (S7-09, C196). Nothing before a release looked at it, and the API accepts `http://` and the `https://procureaccess.example` of `.env.example`.
- Workflows: `ci.yml`, `codeql.yml`, `deploy-staging.yml` (S7-10, by hand, GitHub environment `staging` with the variable `STAGING_URL`). There is no production environment, no production host and no repository variable (`gh variable list` empty).
- `workflow_dispatch` starts only a workflow that exists on the default branch, so a new workflow cannot be dispatched before its pull request is merged.
- The local disk had 443 MB free: the images were not built locally, only in GitHub Actions.

## 2. Changes

| File | Change |
|---|---|
| `.github/workflows/release-check.yml` | New. `workflow_dispatch` only, `contents: read`, no secret, deploys and pushes nothing. Job **Release configuration**: Node from `e2e/.nvmrc`, `node scripts/check-release-config.mjs "$PRODUCTION_URL"` with the repository variable `PRODUCTION_URL` passed through `env` (never inside the `run:` line). Job **Production images**: `docker compose --env-file .env.example --profile backup build` with a dummy `DB_PASSWORD` — compose interpolates the whole file, nothing starts, no `.env` is written — so `api`, `client`, `backup` and `watch` are built as on a production host. Independent jobs: one run reports both. Actions pinned by commit as in `ci.yml` |
| `scripts/check-release-config.mjs` | Fourth rule, the public address, given as the first argument (as `smoke-deployment.mjs` and `check-client-proxy.mjs` take it). `checkPublicAddress(value, defaultAddress)`: one reason, in this order — missing or blank; the default `App:BaseUrl` (`defaultBaseUrl(root)` reads `API/API.ProcureAccess/appsettings.json`, so the check follows a changed default; compared like the API's `ClientLinks.Root`: scheme, host, port, path without a closing slash, case ignored); a host reserved for examples (RFC 2606, RFC 6761: `.example`, `.invalid`, `.test`, `localhost`, `example.com/.net/.org`, a closing dot ignored); not an absolute https address. `checkRelease(root, publicAddress)` reports it under `PUBLIC_ADDRESS`; `main()` prints `::error title=Public address::…` and escapes every message as workflow-command data (`commandData`: `%`, CR, LF), because the address is a value somebody typed |
| `scripts/check-release-config.test.mjs` | 22 tests (9 new, 3 changed): a test per reason of the address (missing: absent, empty, blank; default: also with a closing slash and in other case, while `https://procureaccess.tech` is not the default; reserved hosts, also with a closing dot, while `examples.de` is none; not https: http, no scheme, a path, `mailto:`, `ftp:`); the default read from the repository and, on a temporary root, from that root's `appsettings.json`; the whole release with a ready address passes, with a missing or default one names only the address; the escaping; the script exits 1 without an address and with the default one, naming the reason. The existing tests of the channel and the legal pages are unchanged; the whole-release tests pass a ready address, and `withRoot` writes an `appsettings.json` |
| `.github/workflows/ci.yml` | Comment of the stage-1 self-test names the workflow (no behaviour change) |
| `docs/TECHNICAL.md` | §3.3: the address rule, the workflow, „fails by design until O-6 and the texts are in“, the first run; §4.2 step 1: how to start the workflow, the variable `PRODUCTION_URL` (and that it must equal `APP_BASE_URL` of the host), what the image job proves, the command without the workflow |
| `docs/ARCHITECTURE_v118.md` (new; v116 deleted, v117 kept) | C206; §9.7 and §10.3 as built |
| `docs/TESTING_v123.md` (new; v122 kept) | V447; §3.4 tree line and §8.2 stage 1 name the workflow and V447. No invariant changes status |
| `docs/CODEBASE_v1.md` | §1 (CLAUDE.md history), §2.0, §2.131 new, §3 (workflows, scripts), §4 (the command) |
| `CLAUDE.md` | §4 names `release-check.yml`; §5 the command with its argument (39 441 characters after the merge of main, under 40 000) |
| `docs/SPEC_v2.md` | Header line „current versions“: ARCHITECTURE v118, TESTING v123, kept at v2.73 (as S7-22 did; no requirement changes) |

Not changed: `.env.example` (`PRODUCTION_URL` is a GitHub variable, not a setting of the host), the API (its start-up check stays), the client, `TECH_DEBT` (a new version only at the sprint end; TD-29's pipeline part is done with this pull request, its content part — the texts and O-6 — stays open), SPEC (R-SHL-07 and R-SUG-01 are met as written by v2.5-2), the Figma mapping, `LEGACY_EXCEPTIONS`.

**Design choice made without the owner (open point 1):** the address comes from a **repository variable** `PRODUCTION_URL`, not from a workflow input and not from a GitHub environment `production`. A variable persists between runs, so „missing“ is a real state that the check reports (the row's „missing public address“), and a later production workflow can read the same value; an input would be typed at every run. An environment `production` was not used because no such environment exists and a job that names one creates it (and, without `deployment: false`, a deployment record) as a side effect of a check that deploys nothing; the variable can move into that environment when a production workflow is built.

## 3. Self-review (CLAUDE §6.7, §6.8)

Checked by reading the diff (small change, no .NET or client code): security (workflow injection, secrets, permissions), correctness of each rule against the API's own comparison, the order of the reasons, the tests per reason, the docs.

| # | Finding | Sorting | Reason / action |
|---|---|---|---|
| R1 | The address reaches the script from a variable that an administrator types; an address with a line break or `%` could have ended or extended the `::error` workflow command | **Fixed** | `commandData` escapes `%`, CR, LF in every message; a test pins it. The variable is passed through `env`, never into the `run:` line |
| R2 | `url.hostname === ''` in the https rule was unreachable (`new URL('https://')` throws, `https:///x` parses with host `x`) | **Fixed** | Removed |
| R3 | The workflow checks the address recorded for the release, not the `.env` of the production host, which it cannot read | **Won't fix** | By design (C206 (2)): the API refuses the default itself at its start (C196), so a host whose `.env` differs from the variable still cannot run with the default. `TECHNICAL.md` §4.2 says whoever releases keeps the two equal |
| R4 | The image job builds with `.env.example`; a later build argument taken from `.env` would be built with the template's value | **Won't fix** | No service has a build argument today; the images take their configuration at run time (`ARCHITECTURE §9.7`) |
| R5 | `https://127.0.0.1` or the staging address would pass as a production address | **Follow-up (open point 3)** | Not a default; refusing staging's address would need staging's variable in this workflow |
| R6 | The release check does not ask whether CI on the commit is green (as `deploy-staging.yml` does) | **Follow-up (open point 4)** | Outside the row; `TECHNICAL.md` §4.2 step 1 keeps it as the operator's step |
| R7 | `Email:From` keeps its default `noreply@procureaccess.tech`, which the API also refuses outside `Development` and `E2E` | **Follow-up (open point 2)** | The row names the public address only |

No correctness or security finding left that affects current behaviour.

## 4. Checks

| Check | Result |
|---|---|
| **The workflow's first run** — https://github.com/philipphoeninger/procure-access/actions/runs/47109870925 (2026-12-03, commit `1ef469b6`, through a temporary `push` trigger for this branch, removed in the next commit because `workflow_dispatch` needs the file on `main`) | **Failed, as expected.** Job *Release configuration* failed after 10 s with five annotations: `environment.prod.ts` — „criteriaSuggestion: "mailto:kriterium-vorschlagen@example.invalid" is the placeholder (domain .invalid); set the channel decided in O-6“; `impressum.de.md`, `datenschutz.de.md`, `barrierefreiheit.de.md` — „the legal page is still the placeholder (<!-- PLATZHALTER -->); insert the text from WERTE.IT (O-S6-6)“; *Public address* — „no public address given: … the release workflow reads the repository variable PRODUCTION_URL“. Job *Production images* **passed** in 60 s: `api`, `client`, `backup`, `watch` built |
| The default address, by hand: `node scripts/check-release-config.mjs http://procureaccess.tech:4200/` | Exit 1; `::error title=Public address::"http://procureaccess.tech:4200/" is the default App:BaseUrl of appsettings.json; set the address of the production host` beside the four placeholder reasons |
| The example address of `.env.example`: `… https://procureaccess.example` | Exit 1; „has a host reserved for examples (procureaccess.example)“ |
| `node --test scripts/check-release-config.test.mjs` | 22 / 22 pass |
| ESLint of `e2e/` on the two scripts (the CI stage-1 configuration) | 0 problems |
| `actionlint` 1.7.12 on `release-check.yml` and `ci.yml` | No finding |
| `docker compose --env-file .env.example --profile backup config --services` (with the dummy password, locally) | `db`, `api`, `backup`, `client`, `watch` |
| `node scripts/check-invariants.mjs` | Passed (no invariant changes status) |
| `node scripts/check-figma-links.mjs`, `node scripts/check-i18n.mjs`, `node scripts/check-base-images.mjs` | Passed |
| `reuse lint-file` on the four new or changed files (`reuse lint` in a worktree scans build output) | Passed |
| .NET build and tests, client unit tests | Not run: no .NET or client file changed; CI runs them on the pull request |
| **E2E** | **Left to CI:** another session used the local E2E stack, so it was not started. This change touches no client or API code |

## 5. Open points

1. **Owner, review the design choice (§2):** the public address comes from the repository variable `PRODUCTION_URL`. Options: (a) keep it (recommended until a production workflow exists); (b) a GitHub environment `production` with the variable, the job with `environment: { name: production, deployment: false }` — the place a later production workflow would use, but created now for a check; (c) a required input typed at every run. **Before the first real release run:** `gh variable set PRODUCTION_URL --body https://<public address>`.
2. **`Email:From` in the release check?** The API refuses its default at the start as it does `App:BaseUrl`; the release check could take the sender as a second argument (variable `PRODUCTION_EMAIL_FROM`) and refuse the default and example domains the same way. Ties to S7-09 open point 2 (whether the default should become a `.invalid` placeholder). Recommendation: decide with that point; small.
3. **Staging's or a loopback address as production** (R5) passes the check. Recommendation: leave it until a production environment exists.
4. **CI green on the commit** (R6): the release check could refuse a commit whose CI run on `main` is not `success`, with the step of `deploy-staging.yml`. Recommendation: with the production deployment workflow, not before.
5. **Other release prerequisites without an automatic check** (SPEC §11): the dark theme release check (R-SET-03, O-S5) and the footer targets O-23, O-24 are not part of `check-release-config.mjs`. Not in this row; a candidate for the TD-29 successor in `TECH_DEBT_v8`.
6. **TECH_DEBT at the sprint end:** TD-29's pipeline part is done; what stays is the content (texts from WERTE.IT, the O-6 channel) and `PRODUCTION_URL`. ROADMAP GP.d's part „release pipeline“ can be ticked.
7. **Merge order of shared documents:** after the merge of main (§6) this branch adds `ARCHITECTURE_v118.md` (C206), `TESTING_v123.md` (V447) and `CODEBASE` §2.131. PR #496 (S7-16) claims numbers too: whichever merges second renumbers.

## 6. Merge of main (2026-12-03, after S7-20 and S7-13)

While the pull request was open, main gained PR #497 (S7-20: ARCHITECTURE v116 / C204, v115 deleted; CODEBASE §2.129; TESTING v122 / V442 – V446, v121 deleted) and PR #495 (S7-13: ARCHITECTURE v117 / C205; CODEBASE §2.130; UX copy v50; Handoff 1.49; SPEC header v2.73). Merged with a merge commit, not a rebase.

- **Conflicts:** `docs/ARCHITECTURE_v116.md` (this branch had renamed v115 to v116), `docs/TESTING_v122.md` (renamed v121 to v122), `docs/CODEBASE_v1.md` (§2.0 sentence, §2.129), `docs/SPEC_v2.md` (header line). `docs/TECHNICAL.md` merged without a conflict.
- **Resolved with main's content kept, this task renumbered on top:** ARCHITECTURE **v118 / C206** (new from v117; v116 deleted, so v117 and v118 are in `docs/`); TESTING **v123 / V447** (new from v122, because a new V-row means a new version; v122 and v123 are in `docs/`); CODEBASE **§2.131** with its pointer in §2.0; the comment of `check-release-config.mjs` names C206. Every header line that names the versions: SPEC (kept at v2.73, as S7-22 did: ARCHITECTURE v118, TESTING v123), TESTING v123 (ARCHITECTURE v118), ARCHITECTURE v118 (TESTING v123).
- **Checks after the merge:** `check-invariants`, `check-figma-links`, `check-i18n`, `check-base-images` pass; `node --test scripts/*.test.mjs` 220 / 220; `reuse lint-file` on the new and changed files passes. `e2e/` is not touched by this task. E2E left to CI.
- PR #496 (S7-16) also claims numbers; whichever of #494 and #496 merges second renumbers.
