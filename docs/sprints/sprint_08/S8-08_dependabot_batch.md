# S8-08 — Dependabot weekly batch

> **Sprint:** 08 · **Task:** S8-08 (0.5 points) · **Pull requests:** #539 (successor of #493), #535, #537, #538, #523, #536, #524; Dependabot alerts 18 and 19; TECH_DEBT_v7 TD-95 (the Npgsql pin of the Directory module), §7 „Open Dependabot PRs“, §9.4 (first weekly run after S7-03)
> **Requirements / invariants:** none; every test level stays green; no invariant flipped, no new TESTING version
> **Status:** done by Claude Code (2026-12-08). The seven Dependabot pull requests merged by the owner one at a time (17:21 – 18:36 UTC), each rebased on the previous merge and green in CI (18/18); afterwards no open Dependabot alert and no open Dependabot pull request. This pull request (#546: protocol, CODEBASE) open, not merged. **E2E left to CI:** another session used the local E2E stack, so it was not started; CI ran the five browser jobs on every pull request of the batch.
> **Scope:** exactly the row of S8-08. No EF migration, no .NET or client code, no screen, no UI string, no new package (only new versions of existing ones).
> **Owner decisions (2026-12-08, in the session):** (1) #539 counts as the successor of #493; (2) Claude rebases each pull request with `gh pr update-branch <n> --rebase` after the owner's previous merge.

## 0. Plan (given before the change, approved)

- **Starting point:** `main` at 30d57b92 (S8-14b merged).
- **Order:** #539 (NuGet) → #535 (actions) → #537 → #538 → #523 (client lock file, one at a time) → #536 → #524 (`e2e/` lock file, one at a time); each rebased on the previous merge.
- **Per pull request:** licences of the changed packages (CLAUDE §10); the `net10.0` dependency groups of changed NuGet packages (ADR-013: a package that needs Microsoft.\*, System.\* or Npgsql of the next major counts as that major); `THIRD-PARTY-NOTICES.txt` for NuGet; the icon subset for `material-symbols`; the Playwright image by digest for `@playwright/test`.
- **This branch:** the protocol and CODEBASE. No TECH_DEBT version (sprint close-out).
- **Invariants:** none. **Migration:** none. One session, paced by the owner's merges.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | **#493 is closed:** Dependabot closed it on 2026-12-07 22:32 UTC („Superseded by #539“). #539 („dotnet group with 3 updates“) carries the same change — Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3 → 10.0.4 in `ProcureAccess.Modules.Directory` — plus Serilog.Sinks.Console 6.1.1 → 6.1.2 (Platform) and xunit.v3 4.0.3 → 4.0.4 (three test projects) | Owner: #539 is the successor (decision (1)) |
| F2 | **The ignores of S7-03 held:** the first weekly run since S7-03 (2026-12-07) opened no pull request for Serilog.AspNetCore 11 or Serilog.Sinks.Postgresql.Alternative 4.4+; Platform stays on 10.0.0 and 4.3.0 | S7-03 P1 and TECH_DEBT_v7 §9.4's watch item are done |
| F3 | **ADR-013 (transitive majors):** Serilog.Sinks.Console 6.1.2 (`net10.0`) needs Serilog 4.4.2, whose `net10.0` group is empty; Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4 needs EF Core `[10.0.15, 11.0.0)` and Npgsql 10.0.4; xunit.v3 is a test package. Nothing pulls a .NET 11 or Npgsql 11 package | Taken |
| F4 | #539 red in stage 2 only: `THIRD-PARTY-NOTICES.txt` named Serilog 4.4.0 and Serilog.Sinks.Console 6.1.1 | Notices regenerated on its branch |
| F5 | #538 red in stage 1 only: the icon subset was cut from material-symbols 0.49.0, `package.json` pins 0.50.0 (`check-icons` self-test) | `scripts/subset-material-symbols.sh` on its branch |
| F6 | #536 red in stage 6 only: `e2e/playwright-image/Dockerfile` names 1.65.1, the lock file 1.65.2 | Image tag and digest on its branch |
| F7 | #524 red in stage 3 (.NET): `UsageEventBackgroundWriterTests.Write_InsertSentAndFailed_DoesNotStoreTheBatchAgain`. The run (2026-12-07 01:07 UTC) was on a `main` before S8-01 (merged 12:40 UTC), whose fix names this very test as the sibling with the same race (S8-01 F5). The pull request changes three lines of `e2e/package-lock.json` | No change; the rebase runs the test on a `main` with S8-01 |
| F8 | **Dependabot alerts 18 and 19** (2026-12-07): minimatch 11.0.6 – 11.0.9, GHSA-3924-r96c-gp9w, low („Proto Key Bypasses Cache-Key Weighting in minimatch's Shared Matcher Cache“), development scope, in `e2e/` and the client lock file | #524 and #523 are Dependabot's security pull requests for them |

## 2. Changes

Each pull request was rebased with `gh pr update-branch <n> --rebase` (owner decision (2)); the fixes are plain commits on the Dependabot branch, pushed without force.

### 2.1 #539 (dotnet) — successor of #493, merged 2026-12-08 17:21 UTC

| Commit | Change |
|---|---|
| ec3d3396 → 2f816c99 | Dependabot's commit, rebased on 30d57b92 |
| e96da0f6 | `THIRD-PARTY-NOTICES.txt` regenerated (`check-api-notices.mjs --write`): Serilog 4.4.0 → **4.4.2**, Serilog.Sinks.Console 6.1.1 → **6.1.2** (its project URL moved into the Serilog repository); licences unchanged (Apache-2.0); 38 packages |

Shipped: Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4 in the Directory module (PostgreSQL licence; every other project had it since S7-03, so the image already shipped it), Serilog.Sinks.Console 6.1.2 and Serilog 4.4.2 (Apache-2.0). Test only: xunit.v3 4.0.4 (Apache-2.0). TD-95's last part (the Directory pin) is closed by this pull request. CI 18/18 green at e96da0f6; merged by the owner at 04ffadee.

### 2.2 #535 (actions) — merged 2026-12-08 17:35 UTC

`actions/setup-node` 7.1.0 → 7.2.0 (MIT, development tool), eight `uses:` lines in `ci.yml`, `deploy-staging.yml`, `release-check.yml`, pinned by commit; the SHA 8fccf151 is the tag v7.2.0 (checked through the API). No change needed. Rebased to f8a08bef on 04ffadee; CI 18/18 green; merged by the owner at 8f8a31fb.

### 2.3 #537 (angular) — merged 2026-12-08 17:45 UTC

Angular 22.3.0 → **22.3.2** (cdk, common, compiler, compiler-cli, core, forms, material, platform-browser, router; MIT; patches). No change needed. Rebased to 655e7184 on 8f8a31fb; CI 18/18 green; merged by the owner at 4a1f384e.

### 2.4 #538 (other) — merged 2026-12-08 17:59 UTC

marked 18.3.0 → **18.4.0** (shipped as the peer of ngx-markdown, MIT, in `3rdpartylicenses.txt`), material-symbols 0.49.0 → **0.50.0** (Apache-2.0; the subset ships, REUSE.toml and the client Dockerfile name its licence), prettier 3.10.1 → 3.10.2 (development tool, MIT).

| Commit | Change |
|---|---|
| aa4628eb | `scripts/subset-material-symbols.sh`: `material-symbols-outlined.woff2` from 0.50.0, the same 8 icons, 5 828 → 5 812 bytes; the manifest names 0.50.0 and the new hash |

Rebased to 926ca82b on 4a1f384e without a conflict: git merged the lock-file hunks of #537 and #538 as text, so the merged lock was checked locally before the merge (`npm ci`, `npm ls` without an invalid, missing or unmet entry, Angular 22.3.2 next to marked 18.4.0, material-symbols 0.50.0 and prettier 3.10.2, `check-icons`, lint, `ng test` 1460/1460, `build:release`). CI 18/18 green; merged by the owner at b91ac951.

### 2.5 #523 (client) — alert 19, merged 2026-12-08 18:12 UTC

minimatch 11.0.9 → **11.0.11** in the client lock file (BlueOak-1.0.0, OSI-approved). After the merge of #538 Dependabot recreated the pull request itself (17:59:26 UTC) with 11.0.11 instead of 11.0.10; the dependencies are those of 11.0.9 and 11.0.11 is above the first patched version 11.0.10. Development only: eslint and typescript-eslint pull it, `npm ls minimatch --omit=dev` is empty. No change needed. Rebased to 89878d89 on b91ac951; CI 18/18 green; merged by the owner at d9026051.

### 2.6 #536 (e2e) — merged 2026-12-08 18:22 UTC

`@playwright/test` 1.65.1 → 1.65.2 (Apache-2.0, development tool).

| Commit | Change |
|---|---|
| 74bc4850 | `e2e/playwright-image/Dockerfile`: `mcr.microsoft.com/playwright:v1.65.2-noble@sha256:d25b33f3…71d2e5`; `docs/BASE_IMAGES.md` names the same tag. The digest is the `Docker-Content-Digest` of the image index (`curl -sI` with the OCI index `Accept` header, as in S6-08; this host has no `docker buildx`); the same request returns the 1.65.1 digest the file pinned before |

Rebased to 5b266d54 (Dependabot's commit e3be46c9 and the image commit) on d9026051; CI 18/18 green, the five E2E jobs in the 1.65.2 image; merged by the owner at c5fe4069.

### 2.7 #524 (e2e) — alert 18, merged 2026-12-08 18:36 UTC

minimatch 11.0.9 → 11.0.10 in `e2e/package-lock.json` (development tool). No change needed. Dependabot recreated it after the merge of #536 (18:23:13 UTC, still 11.0.10); rebased to 05165b0f on c5fe4069. CI 18/18 green, so also `Write_InsertSentAndFailed_DoesNotStoreTheBatchAgain` on a `main` with S8-01 (F7). Merged by the owner at 8e1a2f5d.

### 2.8 This branch

The protocol and CODEBASE §2.157 (`quality.md`, README row and summary entry). No lock file, no workflow, no `dependabot.yml` change. `main` 8e1a2f5d merged in after the last Dependabot merge (the branch was pushed, so a merge, not a rebase).

## 3. Self-review

Checklist of CLAUDE §6.7 over the commits on the Dependabot branches and this branch (security, correctness, N+1, edge cases, a11y).

| Finding | Sorting |
|---|---|
| Shipped changes: Npgsql EF 10.0.4 in one more project (the image already had it), Serilog 4.4.2 and Serilog.Sinks.Console 6.1.2 (patches), Angular 22.3.2 (patches), marked 18.4.0 (minor), the icon font from material-symbols 0.50.0. Licences unchanged; no new package in either image | — |
| Npgsql EF 10.0.4 in the Directory module: no model change in any of the seven contexts (`has-pending-model-changes`), full .NET suite green | — |
| The icon subset: same icon list, the font changed by 16 bytes; the icons render from the same code points | — |
| a11y: no screen changed; Angular Material 22.3.2 and the font are covered by the five E2E jobs with axe in both appearances | — |

No correctness or security finding that affects current behaviour.

## 4. Checks

| Check | Result |
|---|---|
| #539 locally (e96da0f6): `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| #539: `dotnet format --verify-no-changes` | Clean |
| #539: `dotnet ef migrations has-pending-model-changes` for ApplicationDBContext, Platform, Catalog, IdentityAccess, Configurator, Workspace, Directory | 0 changes each |
| #539: `check-api-notices.mjs --write`, then the check | 38 packages, 0 errors |
| #539: `dotnet test --solution ProcureAccess.sln` (Testcontainers) | 2945/2945 |
| #537 locally (c5a03b73): `npm ci`, `npm ls` (no invalid, missing or unmet entry), lint, `ng test`, `build:release` | Green; 1460/1460 |
| #538 locally (aa4628eb): `npm ci`, `npm ls`, `check-icons`, lint, `ng test`, `build:release`; marked in `3rdpartylicenses.txt` | Green; 1460/1460; MIT |
| #536 locally (74bc4850): `npm ci`, `typecheck`, `lint` (`e2e/`), `npx playwright --version`, `check-base-images` | Green; 1.65.2; 7 images match |
| #535: the pinned SHA against the tag v7.2.0 | Same commit |
| CI on 30d57b92 + the fixes: #539 (e96da0f6), #537 (c5a03b73), #538 (aa4628eb), #536 (74bc4850) | 18/18 green each |
| CI at the merged heads, each on the previous merge: #539 e96da0f6, #535 f8a08bef, #537 655e7184, #538 926ca82b, #523 89878d89, #536 5b266d54, #524 05165b0f | 18/18 green each |
| #538 after its rebase on #537 (926ca82b) locally: `npm ci`, `npm ls`, `check-icons`, lint, `ng test`, `build:release` | Green; 1460/1460 |
| `main` 8e1a2f5d after the batch: `npm audit --package-lock-only` (client, `e2e/`; all and `--omit=dev`) | 0 each |
| `main` 8e1a2f5d: `dotnet list ProcureAccess.sln package --vulnerable --include-transitive` | No vulnerable package in any project |
| GitHub after #524: open Dependabot alerts, open Dependabot pull requests | 0, 0 (alerts 18 and 19 `fixed`) |
| This branch: `check-invariants`, `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images` | Green |
| `reuse lint-file` on the changed files (Docker; in a worktree the full `reuse lint` also scans build output) | No finding |
| E2E | Not run locally: another session used the local E2E stack; CI ran the five E2E jobs on every pull request of the batch |

## 5. Open points

1. **TECH_DEBT (next version, sprint close-out):** TD-95 done with #539 (its last part); §7 „Open Dependabot PRs“ and the §9.4 watch item „the first weekly Dependabot run after S7-03“ done (F2); alerts 18 and 19 fixed through #523/#524.
2. **Dependabot recreates a pending pull request after a merge into the same lock file** (#523 after #538, #524 after #536), and may pick a newer patch while doing so (#523: 11.0.10 → 11.0.11). The commit on the pull request is then Dependabot's new one; check the version and the head at merge time (as TECH_DEBT_v7 §9.4 „Dependabot rebases a PR after the CI review“ says). Nothing to change.
