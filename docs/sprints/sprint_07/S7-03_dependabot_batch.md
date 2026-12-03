<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S7-03 — Dependabot batch

> **Sprint:** 07, task S7-03 (0.5 points). **Pull requests:** #439, #477 (successor of #443), #441, #476 (successor of #442), #440, #475 (added), #444 (not taken); the security pull requests #490 and #491 (added); TD-102, TD-51.
> **Requirements / invariants:** none; every test level stays green; no invariant flipped, no new TESTING version.
> **Status:** done by Claude Code (2026-12-02 – 2026-12-03). The six Dependabot pull requests of the batch merged by the owner one at a time; #444 closed; #490 and #491 merged by the owner (2026-12-03); afterwards no open Dependabot alert and no open Dependabot pull request. This pull request (Dependabot ignores, protocol, CODEBASE) open, not merged. **E2E left to CI:** another session used the local E2E stack, so it was not started; CI ran E2E on every pull request of the batch (five browser jobs each, all green).
> **Scope:** exactly the row of S7-03. No EF migration, no .NET or client code, no screen, no UI string, no new package.
> **Owner decisions:** **O-S7-11 (2026-12-02, in the session):** (1) TD-51 — the owner turned on "Require branches to be up to date before merging" in ruleset 26114779 (checked through the API: `strict_required_status_checks_policy: true`); (2) Serilog.AspNetCore 11: not taken, the major is ignored; (3) Serilog.Sinks.Postgresql.Alternative 4.4.0 (found in #477): not taken, stays on 4.3.0, 4.4+ ignored; (4) the successors #476/#477 replace the closed #442/#443; (5) the new e2e group #475 is included, last; (6) the `SERVICES` reference Dependabot added in #477 is removed; (7) when Dependabot did not react to comments: fix #477 by hand and record the ignores in `.github/dependabot.yml`; (8) the cross-spawn alerts are closed through Dependabot's #490/#491, not through `npm audit fix` here.

## 0. Plan (given before the change)

- **Starting point:** `main` at 0a692176; the Dependabot branches on 8ac1be22.
- **Order:** #439 → #477 → #441 → #476 → #440 → #475, each rebased on the previous merge; fixes as commits on the Dependabot branch (as S6-08 option (a)); local checks, a report per pull request; the owner merges.
- **Per pull request:** licences of changed shipped packages (CLAUDE §10); `THIRD-PARTY-NOTICES.txt` for NuGet; the icon subset only if `material-symbols` moves (it did not).
- **This branch:** after the last merge, `npm audit` and the NuGet vulnerability list; the protocol and CODEBASE. No TECH_DEBT version (sprint close-out).
- **Invariants:** none. **Migration:** none. One session, paced by the owner's merges.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | #442 and #443 were closed by Dependabot on 2026-11-30: #476 replaces #442 (marked now 18.3.0, plus axe-core 4.14.1, eslint 10.16.0, typescript-eslint 8.74.0), #477 replaces #443 (plus Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4 and Serilog.Sinks.Postgresql.Alternative 4.4.0). A new e2e group #475 was not in the row | Owner: work on the successors, include #475 (O-S7-11 (4), (5)) |
| F2 | **#444 Serilog.AspNetCore 11.0.0** (Apache-2.0) targets `net10.0` and `net11.0` and builds, but on `net10.0` its dependencies Serilog.Extensions.Hosting, Serilog.Extensions.Logging and Serilog.Settings.Configuration 11.0.0 require **Microsoft.Extensions.\* 11.0.0** (Logging, DependencyInjection.Abstractions, Hosting.Abstractions, Configuration.Binder, DependencyModel). Its CI was red only on the notices check | Those packages would lift parts of the .NET 10 shared framework to the 11 line. Not taken (O-S7-11 (2)) |
| F3 | **Serilog.Sinks.Postgresql.Alternative 4.4.0** (MIT, Platform, shipped) depends on **Npgsql 11.0.0** and Microsoft.Extensions.Configuration 11.0.0 (4.3.0: Npgsql 10.0.3). NuGet takes the highest version asked for, so the API would run the Npgsql 11 driver under the EF Core 10 provider (`Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4 asks for Npgsql ≥ 10.0.4) | A driver major inside a minor of a logging sink; not taken (O-S7-11 (3)) |
| F4 | #477 also added a direct `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4 reference to the legacy `SERVICES` project, which gets the package through `DAL` | Removed (O-S7-11 (6)) |
| F5 | TD-51: ruleset 26114779 had `strict_required_status_checks_policy: false` | Turned on by the owner during the task; from then on each pull request showed "Update branch" until rebased |
| F6 | **Dependabot did not react to comments** in the session: `@dependabot rebase` (#439) and the two `@dependabot ignore …` comments (#444, #477) had no effect within 30+ minutes | The owner rebased each pull request with "Update branch → Update with rebase"; #477 fixed by hand; the ignores went into `.github/dependabot.yml` (O-S7-11 (7)) |
| F7 | Dependabot alerts 16 and 17 (2026-12-02): **cross-spawn 7.0.6**, GHSA-ghv9-86vm-4v8m, critical (command injection on Windows when spawning batch files), in the client and `e2e/` lock files, dev only | Not touched by the batch; Dependabot opened #490 and #491 (O-S7-11 (8)) |

## 2. Changes

### 2.1 #439 (actions) — merged 2026-12-02 22:07 UTC

github/codeql-action `init` and `analyze` 4.39.3 → 4.39.5 (new CodeQL bundle 2.27.5/2.27.6; development tool). Rebased by the owner (Update with rebase) to 103e6294 on 3b2939a1; CI 18/18 green at that head. Merged at 0199fb97.

### 2.2 #477 (dotnet) — merged 2026-12-02 22:24 UTC

Rebased by the owner to c4ebaf52 on 0199fb97; two commits on the Dependabot branch:

| Commit | Change |
|---|---|
| a30e6dd2 | `src/ProcureAccess.Modules.Platform`: Serilog.Sinks.Postgresql.Alternative back to **4.3.0** (F3); `SERVICES`: the added Npgsql.EntityFrameworkCore.PostgreSQL reference removed (F4) |
| 02540f74 | `THIRD-PARTY-NOTICES.txt` regenerated: Npgsql and Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3 → **10.0.4** (PostgreSQL licence, unchanged); 38 packages |

What the pull request carries: Microsoft.Extensions.TimeProvider.Testing 10.11.0 → 10.11.1 (test projects only, MIT) and Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3 → 10.0.4 (with Npgsql 10.0.4; the provider stays below EF Core 11: `[10.0.15, 11.0.0)`). A comment on the pull request explains why its title still says "3 updates". CI 18/18 green at 02540f74. Merged at c0f0ff16.

### 2.3 #441 (vitest) — merged 2026-12-02 22:37 UTC

vitest and @vitest/coverage-v8 5.1.0 → 5.1.2 (MIT, development tools). Rebased by the owner to ac0474b2 on c0f0ff16 (same files as the tree checked locally); CI 18/18 green. Merged at 71bb106d.

### 2.4 #476 (other) — merged 2026-12-02 22:57 UTC

marked 18.2.0 → **18.3.0** (shipped as the peer of ngx-markdown for the legal pages; MIT, in `3rdpartylicenses.txt`), axe-core 4.14.0 → 4.14.1 (tests only, MPL-2.0), eslint 10.15.0 → 10.16.0 and typescript-eslint 8.73.0 → 8.74.0 (development tools, MIT; no new lint finding). The commit applied to `main` after #441 without a conflict; rebased by the owner to 60ee48c1 on 71bb106d; CI 18/18 green. Merged at b9f33a67.

### 2.5 #440 (Angular 22.3.0) — merged 2026-12-03 11:07 UTC

Angular 22.2.6/22.2.7 → **22.3.0** (13 packages: core, common, compiler, compiler-cli, forms, router, platform-browser, cdk, material, cli, build, devkit core; MIT) and angular-eslint 22.7.0 → 22.8.0. **Conflict:** after #441 and #476 the branch conflicted with `main` in `package.json` and `package-lock.json`, so "Update with rebase" would have failed. Commit **ea2b8181** on the Dependabot branch merges `main` into it (a plain push, no force-push):

- `package.json`: `main`'s lines plus angular-eslint ^22.8.0;
- `package-lock.json`: the branch's own lock (Angular 22.3.0 and angular-eslint 22.8.0 as Dependabot resolved them), then `npm install` of `main`'s six versions on top (vitest, @vitest/coverage-v8 5.1.2, marked 18.3.0, axe-core 4.14.1, eslint 10.16.0, typescript-eslint 8.74.0). The other way round — `main`'s lock with the Angular ranges raised — fails with `ERESOLVE`: npm moves one Angular package at a time and each one pins its siblings to its exact version as a peer.

After the merge the branch differed from `main` only in the two client package files; `npm ls` showed no invalid, missing or peer entry. A comment on the pull request explains the merge. CI 18/18 green at ea2b8181. Merged at b029abef. `material-symbols` did not move: no font subset.

### 2.6 #475 (e2e) — merged 2026-12-03 11:19 UTC

@axe-core/playwright 4.14.0 → 4.14.1 (MPL-2.0), @types/node 24.19.2 → 24.19.4, eslint 10.16.0, typescript-eslint 8.74.0 (MIT); all development tools. `@playwright/test` stays at 1.65.1, so `e2e/playwright-image/Dockerfile` keeps its digest. Rebased by the owner to 6abbbb1b on b029abef; CI 18/18 green. Merged at c9222364.

### 2.7 #444 (Serilog.AspNetCore 11.0.0) — closed

Closed on 2026-12-02 with the reason of F2 in its closing comment; the `@dependabot ignore this major version` comment had no effect (F6). Serilog.AspNetCore stays on 10.0.0 (`net10.0`, Apache-2.0).

### 2.8 #490, #491 (cross-spawn) — merged 2026-12-03 11:33 and 11:44 UTC

Dependabot's security pull requests for alerts 16 and 17 (F7): cross-spawn 7.0.6 → **7.1.2** (MIT, same three dependencies), three lines of one lock file each — #490 the client, #491 `e2e/`; dev only. Rebased by the owner to 4f9b68e2 on c9222364 (#490) and to 36bc46a0 on 1b4d689e (#491); CI 18/18 green each. Merged at 1b4d689e and accf7ba5. Both alerts are closed.

### 2.9 This branch

| Commit | Change |
|---|---|
| `.github/dependabot.yml` | Two `ignore` entries in the NuGet block, under the ADR-013 rules: `Serilog.AspNetCore` `>= 11.0.0` and `Serilog.Sinks.Postgresql.Alternative` `>= 4.4.0`, with the reason (they pull Microsoft.Extensions.\* or Npgsql 11.0.0 into the .NET 10 LTS API; revisit with the next LTS). They make O-S7-11 (2) and (3) last: the `@dependabot ignore` comments did not take effect (F6) |
| Docs | This protocol; CODEBASE §2.128 |
| Merge of `main` (S7-22, PR #489) | S7-22 had taken CODEBASE §2.127 first: both sections kept, this task's renumbered to §2.128; a merge, not a rebase, because the branch was already pushed |

No lock file changes here: the only audit finding is closed through #490/#491 (O-S7-11 (8)).

## 3. Self-review

Checklist of CLAUDE §6.7 over the changes of the batch and this branch (security, correctness, N+1, edge cases, a11y).

| Finding | Sorting |
|---|---|
| Shipped changes of the batch: Npgsql/Npgsql EF 10.0.4 (patch), Angular 22.3.0 (minor), marked 18.3.0 (minor). Licences unchanged; no new package in either image (`THIRD-PARTY-NOTICES.txt` 38 packages; `3rdpartylicenses.txt` generated by the build) | — |
| Npgsql 10.0.4: no model change in any of the six contexts (`has-pending-model-changes`), full .NET suite green | — |
| A version range in `dependabot.yml` (`>= 4.4.0`) also blocks a later 4.x of the sink that might go back to Npgsql 10 | Won't fix: unlikely (the sink follows Npgsql's line); revisit with the next LTS, as the comment says |
| The merge commit ea2b8181 brings `main`'s history into the Dependabot branch | No change needed: the owner squashes or merges; the resulting tree was checked |
| ADR-013 ("stay on the LTS line") says nothing about majors that come in **transitively**; F2 and F3 are that case | Follow-up (§5 P2): owner decides whether ADR-013 gets the sentence |
| a11y: no screen changed; Angular Material 22.3.0 changes nothing the axe checks in CI found (five E2E jobs green on #440) | — |

No correctness or security finding that affects current behaviour.

## 4. Checks

| Check | Result |
|---|---|
| #439: CI at 103e6294 | 18/18 green |
| #477 locally (c4ebaf52 + the two commits): `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| #477: `dotnet format --verify-no-changes` | Clean |
| #477: `dotnet ef migrations has-pending-model-changes` for ApplicationDBContext, Platform, Catalog, IdentityAccess, Configurator, Workspace | 0 changes each |
| #477: `check-api-notices.mjs --write`, then the check | 38 packages, 0 errors |
| #477: `dotnet test --solution ProcureAccess.sln` (Testcontainers) | 2361/2361 |
| #477: CI at 02540f74 | 18/18 green |
| #441 (on `main` c0f0ff16): `npm ci`, lint, `ng test`, `build:release` | Green; 1188/1188 |
| #476 (on `main` 71bb106d): the same, `npm ls`, marked in `3rdpartylicenses.txt` | Green; 1188/1188; MIT |
| #440 after the merge: `npm ci`, `npm ls`, lint, `ng test`, `build:release`, `check-icons`, `check-figma-links`, `check-i18n`, `check-invariants` | Green; 1188/1188 |
| #475: `npm ci`, `typecheck`, `lint` (`e2e/` and `scripts/`) | Green |
| CI of #441, #476, #440, #475 at their merged heads | 18/18 green each |
| `main` c9222364 after the batch: `dotnet list package --vulnerable --include-transitive` | No vulnerable package in any project |
| `main` c9222364: `npm audit --omit=dev` (client, `e2e/`) | 0, 0 |
| `main` c9222364: `npm audit` (dev included) | 1 critical each, cross-spawn 7.0.6 (F7) → #490/#491; 0 after them |
| #490 (client): `npm ci`, `npm audit`, lint, `ng test`, `build:release` | Green; 0 vulnerabilities; 1188/1188 |
| #491 (`e2e/`): `npm ci`, `npm audit`, `typecheck`, `lint` | Green; 0 vulnerabilities |
| CI of #490 and #491 at their merged heads | 18/18 green each |
| GitHub after #491 (`main` accf7ba5): open Dependabot alerts, open Dependabot pull requests | 0, 0 |
| This branch: `check-invariants`, `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images` | Green |
| `reuse lint-file` on the two changed files (Docker; in a worktree the full `reuse lint` also scans build output) | No finding |
| E2E | Not run locally: another session used the local E2E stack; CI ran the five E2E jobs on every pull request of the batch |

## 5. Open points

1. **Dependabot ignored comments (F6).** `@dependabot rebase` and `@dependabot ignore …` had no effect on 2026-12-02. The ignores are now in `.github/dependabot.yml`; for rebases "Update with rebase" works. At the first weekly run (Monday) after this pull request is merged, check that Dependabot opens no pull request for Serilog.AspNetCore 11 or the sink 4.4+.
2. **ADR-013 and transitive majors (proposed for the owner).** The rule "a new major is a migration, not an update" is written for direct packages; F2 and F3 show a minor or major of a third-party package can bring Microsoft.Extensions.\* or Npgsql of the next major. Proposal: one sentence in ADR-013 (next ARCHITECTURE version) — "a package whose `net10.0` dependencies need Microsoft.\*, System.\* or Npgsql of the next major is treated like that major". Not decided here.
3. **TECH_DEBT (next version, sprint close-out):** TD-102 done (this task); TD-51 done (setting on, 2026-12-02).
4. **picomatch GHSA-fc5q-39xc-vjpf** (S6-08 P1): no longer reported by `npm audit` on `main` c9222364 — nothing to carry.
