<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S9-01 — Vulnerability pull requests and the Dependabot batch

> **Sprint:** 09 · **Task:** S9-01 (0.5 points) · **Pull requests:** #573 (successor of #563), #574, #568, #569, #570, #571, #599 (successor of #572); Dependabot alerts 20 and 22; TECH_DEBT_v8 TD-120, §9.4 (Dependabot, the SDK image, `Microsoft.Extensions.Identity.Core`, material-symbols, Playwright), §9.5 (Weekly)
> **Requirements / invariants:** none; every test level stays green; no invariant flipped, no new TESTING version
> **Status:** done by Claude Code (2026-12-17). #573, #574, #568, #569, #570, #571 and #599 merged by the owner one at a time (11:41 – 19:09 UTC), each on the previous merge and green in CI (18/18); afterwards no open Dependabot alert (alerts 20 and 22 `fixed`) and no open Dependabot pull request. This pull request (protocol, CODEBASE) open, not merged. **E2E left to CI:** another session used the local E2E stack, so it was not started; CI ran the five browser jobs on every pull request of the batch.
> **Scope:** exactly the row of S9-01. No EF migration, no .NET or client code, no screen, no UI string, no new package (only new versions of existing ones).
> **Owner decisions (2026-12-17, in the session, "as proposed"):** (1) #573 is taken, #563 is superseded by it; (2) Claude rebases each pull request with `gh pr update-branch <n> --rebase` after the owner's previous merge and pushes its fixes onto the Dependabot branch without force; (3) `CLAUDE.md` §5 keeps naming SDK 10.0.404 until S9-23 (only S9-23 changes `CLAUDE.md`).

## 0. Plan (given before the change, approved)

- **Starting point:** `main` at 267375c1 (sprint-09 preparations merged); the ruleset of `main` has `required_status_checks` again (9 checks, TD-118 done).
- **Order:** #573 (NuGet, alert 20) → #574 (client lock file, alert 22) → #568 (SDK image with `global.json`) → #569 (actions) → #570 (`e2e/` lock file) → #571 → #572 (client lock file, one at a time); each rebased on the previous merge.
- **Per pull request:** licences of the changed packages (CLAUDE §10); the `net10.0` dependency groups of changed NuGet packages (ADR-013); `THIRD-PARTY-NOTICES.txt` for NuGet; the two overrides of `ClockedUserManager` for the Identity update; the Playwright image by digest with `@playwright/test`, `docs/BASE_IMAGES.md` with every image tag; the icon subset for `material-symbols`.
- **This branch:** the protocol and CODEBASE (`quality.md`). No TECH_DEBT version (sprint close-out).
- **Invariants:** none. **Migration:** none. **E2E** left to CI. One session, paced by the owner's merges.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | **Every Dependabot pull request was red.** Seven were based on 3e41f9cd (`main` of 2026-12-14, red in stage 6 until 2026-12-16, TD-118), #563 on 3e533f6d; stage 6 failed on all eight | Each rebased on the previous merge before anything else was judged |
| F2 | **#563 cannot build alone:** it raises only `Microsoft.AspNetCore.Identity.EntityFrameworkCore` to 10.0.16, which needs EF Core Relational 10.0.16 → EF Core ≥ 10.0.16, while every project pinned EF Core 10.0.15 — NU1605 (package downgrade) under `-warnaserror` in stage 2. #573 carries the same bump with the whole 10.0.16 servicing set (EF Core, EF Core Design, Relational and Tools, DataProtection.EF, Mvc.Testing), MailKit 5.0.0 → 5.1.0 and VS.Threading.Analyzers 18.12.1 → 18.13.4 | Owner: #573 (decision (1)); Dependabot closed #563 itself after the merge |
| F3 | **Alert 20** (GHSA-47j5-f64q-w7xc, CVE-2026-136581, moderate, CVSS 6.5): insufficient bounds checking in ASP.NET Core Identity's passkey attestation and assertion — an authenticated user can exhaust resources. The project uses no passkeys, no `MapIdentityApi`, no Identity UI; the update closes the alert regardless | Taken with #573 |
| F4 | **`ClockedUserManager`** overrides `IsLockedOutAsync` and `AccessFailedAsync` (the two that read the clock, S5-13a) and `CreateAsync` (S5-27). `src/Identity/Extensions.Core/src/UserManager.cs` and `src/Identity/Core/src/SignInManager.cs` are byte-identical between the tags v10.0.15 and v10.0.16 of dotnet/aspnetcore; the Identity files that changed are `IdentityApiEndpointRouteBuilderExtensions.cs` and the Identity UI pages, both unused here | The overrides still follow Identity's implementation; no change |
| F5 | **ADR-013 (transitive majors):** MailKit 5.1.0 (`net10.0`) needs System.Formats.Asn1 10.0.0 and MimeKit.Core 5.1.0, whose `net10.0` group is empty; the Microsoft packages need their own 10.0.16 set; Npgsql EF stays on 10.0.4 (EF Core `[10.0.15, 11.0.0)`). Nothing pulls a .NET 11 or Npgsql 11 package | Taken |
| F6 | **Alert 22** (GHSA-4x64-245j-54h4, moderate): css-what 8.0.0 in the client lock file. It is a build-time dependency only — `@angular/build` → beasties (critical CSS) → css-what; `npm ls css-what --omit=dev` is empty | #574 |
| F7 | #568 red in stage 1 (besides stage 6, F1): the CI step that pins the API image's build stage to `global.json`'s `sdk.version` found `sdk:10.0.405` against 10.0.404 | `global.json` on its branch (TECH_DEBT_v8 §9.4) |
| F8 | `sdk:10.0.404` is also named in `docs/BASE_IMAGES.md`, `docs/TECHNICAL.md` §2 (".NET SDK" with the install line), `docs/codebase/commands.md` and `CLAUDE.md` §5 | The first three on #568's branch; `CLAUDE.md` for S9-23 (decision (3); open point 1) |
| F9 | #570 raises `@playwright/test` to 1.66.0; `e2e/playwright-image/Dockerfile` pinned 1.65.2 | Image tag and digest on its branch |
| F10 | #572 red in stage 1 (besides stage 6, F1): the icon subset was cut from material-symbols 0.50.0, the pull request raises it to 0.51.0 (`check-icons` self-test) | Subset on the successor's branch (F11) |
| F11 | **#572 could not be rebased after #571** (GitHub: `RebaseConflictError`, the two pull requests change neighbouring hunks of the client lock file). `@dependabot recreate` made Dependabot close it („updatable in another way“) and open **#599** on a4eec5d1 with eight updates instead of seven: the same packages, jsdom in a newer version (31.3.0, #572 had 31.2.0) and prettier 3.10.2 → 3.10.3 added | #599 is the successor; versions and licences checked again |

## 2. Changes

Each pull request was rebased with `gh pr update-branch <n> --rebase` (decision (2)); the fixes are plain commits on the Dependabot branch, pushed without force.

### 2.1 #573 (dotnet) — alert 20, merged 2026-12-17 11:41 UTC

| Commit | Change |
|---|---|
| 8352e2af | Dependabot's commit, rebased on 267375c1 |
| 42108d68 | `THIRD-PARTY-NOTICES.txt` regenerated (`check-api-notices.mjs --write`, SDK 10.0.404): MailKit and MimeKit.Core 5.0.0 → **5.1.0**; DataProtection.EF, Identity.EF, EF Core, EF Core Abstractions and Relational, Extensions.DependencyModel 10.0.15 → **10.0.16**; the notice text that Microsoft.Extensions.DependencyModel 10.0.16 ships (the .NET runtime's third-party notices) gains an ICU section (the ICU licence, the Time Zone Database in the public domain, Google double-conversion under BSD-3-Clause) and an AMD copyright year 2020 → 2022. 38 packages |

Licences from the nuspecs: MailKit 5.1.0, MimeKit.Core 5.1.0 and every Microsoft 10.0.16 package MIT; VS.Threading.Analyzers 18.13.4 MIT (analyzer, not shipped). CI 18/18 green at 42108d68; merged by the owner at 211cf091. **Alert 20 `fixed`** at 11:42 UTC; #563 closed by Dependabot.

### 2.2 #574 (client) — alert 22, merged 2026-12-17 14:30 UTC

css-what 8.0.0 → **8.1.0** (BSD-2-Clause, build time only, F6). No change needed. Rebased to b6293d46 on 211cf091; CI 18/18 green; merged by the owner at be1da3fc. **Alert 22 `fixed`** at 14:30 UTC.

### 2.3 #568 (docker) — merged 2026-12-17 15:02 UTC

`mcr.microsoft.com/dotnet/sdk` 10.0.404 → **10.0.405** in the build stage of the API image (nothing of it ships; .NET, MIT).

| Commit | Change |
|---|---|
| 90b5eefe | Dependabot's commit, rebased on be1da3fc |
| ed8f8615 | `global.json` `sdk.version` 10.0.405; `docs/BASE_IMAGES.md` (row of the SDK image), `docs/TECHNICAL.md` §2 („.NET SDK“, the install line) and `docs/codebase/commands.md` name 10.0.405. `CLAUDE.md` §5 unchanged (decision (3)) |

The workflows read `global.json` (`actions/setup-dotnet` with `global-json-file`), so CI moved with it: stage 2 installed SDK 10.0.405, built with 0 warnings and found `THIRD-PARTY-NOTICES.txt` unchanged (38 packages, 0 errors) — no regeneration needed. CI 18/18 green at ed8f8615; merged by the owner at c46a4966.

### 2.4 #569 (actions) — merged 2026-12-17 15:44 UTC

`github/codeql-action/init` and `/analyze` 4.39.5 → **4.39.6** (MIT, development tool) in `codeql.yml`, pinned by commit; 819595899d1c is the commit of the annotated tag v4.39.6 (checked through the API). No other workflow uses the action. No change needed. Rebased to 4fa6ee57 on c46a4966; CI 18/18 green (the three CodeQL analyses with 4.39.6); merged by the owner at 3f4e6f6d.

### 2.5 #570 (e2e) — merged 2026-12-17 15:57 UTC

`@playwright/test` 1.65.2 → **1.66.0** (Apache-2.0), @types/node 24.19.5, eslint 10.17.0, typescript-eslint 8.75.0 (MIT); all development tools.

| Commit | Change |
|---|---|
| b8a0a739 | Dependabot's commit, rebased on 3f4e6f6d |
| 4a0e95a9 | `e2e/playwright-image/Dockerfile`: `mcr.microsoft.com/playwright:v1.66.0-noble@sha256:34fd38488e4367bb217f88795119f8f07eb2822ee8684d7f24d3430945319bbe`; `docs/BASE_IMAGES.md` names the same tag. The digest is the `Docker-Content-Digest` of the image index (`curl -sI` with the OCI index `Accept` header, as in S8-08); the same request returns the 1.65.2 digest the file pinned before |

CI 18/18 green at 4a0e95a9, the five E2E jobs in the 1.66.0 image; merged by the owner at 5a32af13.

### 2.6 #571 (angular) — merged 2026-12-17 16:16 UTC

Angular 22.3.2 → **22.3.3** (cdk, common, compiler, compiler-cli, core, forms, material, platform-browser, router), CLI, build and devkit 22.3.0 → 22.3.1 (MIT; patches). No change needed. Rebased to b1abed3c on 5a32af13; CI 18/18 green; merged by the owner at a4eec5d1.

### 2.7 #599 (other) — successor of #572, merged 2026-12-17 19:09 UTC

marked 18.4.0 → **18.4.1** (MIT, shipped as the peer of ngx-markdown, in `3rdpartylicenses.txt`), @fontsource/roboto 5.3.0 → **5.3.1** (OFL-1.1, shipped, in `3rdpartylicenses.txt`), material-symbols 0.50.0 → **0.51.0** (Apache-2.0; the subset ships, REUSE.toml and the client Dockerfile name its licence), and the development tools @testing-library/angular 19.7.0, jsdom 31.3.0, prettier 3.10.3, eslint 10.17.0, typescript-eslint 8.75.0 (MIT).

| Commit | Change |
|---|---|
| 51df9c1e | Dependabot's commit on a4eec5d1 (recreated, F11) |
| d483ae42 | `scripts/subset-material-symbols.sh`: `material-symbols-outlined.woff2` from 0.51.0, the same 8 icons, 5 812 → 5 836 bytes; the manifest names 0.51.0 and the new hash |

CI 18/18 green at d483ae42 on a4eec5d1; merged by the owner at c64aaf78 (19:09 UTC).

### 2.8 This branch

The protocol and CODEBASE §2.181 (`quality.md`, README row and summary entry). No lock file, no workflow, no `dependabot.yml` change.

## 3. Self-review

Checklist of CLAUDE §6.7 over the commits on the Dependabot branches and this branch (security, correctness, N+1, edge cases, a11y).

| Finding | Sorting |
|---|---|
| Shipped changes: the ASP.NET Core and EF Core 10.0.16 servicing set (security fix of alert 20), MailKit and MimeKit.Core 5.1.0 (minor), Angular 22.3.3 (patches), marked 18.4.1 and @fontsource/roboto 5.3.1 (patches), the icon font from material-symbols 0.51.0. Licences unchanged; no new package in either image; the API notices gain only the ICU text of the .NET runtime's third-party notices that Microsoft.Extensions.DependencyModel ships | — |
| EF Core 10.0.16: no model change in any of the seven contexts (`has-pending-model-changes`), full .NET suite green | — |
| `ClockedUserManager`: its base methods are unchanged between the two versions (F4); the lockout tests of SEC-11 ran green in the suite | — |
| SDK 10.0.405: same feature band (4xx), `rollForward: latestPatch` unchanged; CI built, tested and generated the notices with it. A developer machine with only 10.0.404 can no longer build the repository; `TECHNICAL.md` §2 names the install line | Open point 2 |
| The icon subset: same icon list, the font changed by 24 bytes; the icons render from the same code points (E2E with axe in both appearances green) | — |
| a11y: no screen changed; Angular Material 22.3.3 and the font are covered by the five E2E jobs with axe in both appearances | — |

Review with `engineering:code-review` over the four commits on the Dependabot branches (42108d68, ed8f8615, 4a0e95a9, d483ae42) and this branch, with the protocol's claims checked against the repository and GitHub (who closed #563 and #572, where the ICU text of the notices comes from, where the licence of the icon subset is named): one precision fixed in this protocol (the ICU text belongs to the notices that Microsoft.Extensions.DependencyModel ships). No correctness or security finding that affects current behaviour.

## 4. Checks

| Check | Result |
|---|---|
| #573 locally (42108d68, SDK 10.0.404): `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| #573: `dotnet format --verify-no-changes` | Clean |
| #573: `dotnet ef migrations has-pending-model-changes` for ApplicationDBContext, Platform, Catalog, IdentityAccess, Configurator, Workspace, Directory | 0 changes each |
| #573: `check-api-notices.mjs --write`, then the check | 38 packages, 0 errors |
| #573: `dotnet test --solution ProcureAccess.sln` (Testcontainers) | 3378/3378 |
| #573: `UserManager.cs` and `SignInManager.cs` of dotnet/aspnetcore v10.0.15 against v10.0.16 (contents API, `diff`) | Identical |
| #574 locally (on 267375c1): `npm ci`, `npm ls` (no invalid, missing or unmet entry), `npm audit --package-lock-only`, lint, `ng test`, `build:release` | Green; 0 vulnerabilities; 1709/1709 |
| #568 locally: the CI step „SDK pin“ reproduced (`global.json` against the build stage), `check-base-images`; `sdk:10.0.405` exists on MCR | Green; 7 images match |
| #568: stage 2 in CI (SDK 10.0.405 installed by `setup-dotnet`) | 0 warnings, 0 errors; notices 38 packages, 0 errors |
| #569: the pinned SHA against the tag v4.39.6 | Same commit |
| #570 locally (on cdd78105, then cherry-picked onto Dependabot's rebased commit): `npm ci`, `typecheck`, `lint` (`e2e/`, `scripts/`), `npm audit --package-lock-only`, `npx playwright --version`, `check-base-images` | Green; 0 vulnerabilities; 1.66.0; 7 images match |
| #571 locally (b1abed3c): `npm ci`, `npm ls`, `npm audit`, lint, `ng test`, `build:release` | Green; 0 vulnerabilities; 1709/1709 |
| #599 locally (d483ae42): `npm ci`, `npm ls`, `npm audit`, `check-icons` and its self-test, lint, `ng test`, `build:release`; marked and @fontsource/roboto in `3rdpartylicenses.txt` | Green; 0 vulnerabilities; 11/11; 1709/1709; MIT, OFL-1.1 |
| Licences of every new version (nuspec, `npm view … license`) | MIT, Apache-2.0, BSD-2-Clause, OFL-1.1 — all allowed (CLAUDE §10) |
| CI at the merged heads, each on the previous merge: #573 42108d68, #574 b6293d46, #568 ed8f8615, #569 4fa6ee57, #570 4a0e95a9, #571 b1abed3c | 18/18 green each |
| CI #599 at d483ae42 (on a4eec5d1) | 18/18 green |
| GitHub after #599: open Dependabot alerts, open Dependabot pull requests | 0, 0 (alert 20 `fixed` 11:42 UTC, alert 22 `fixed` 14:30 UTC; #563 and #572 closed by Dependabot) |
| `main` c64aaf78 after the batch: `npm audit --package-lock-only` (client, `e2e/`; all and `--omit=dev`) | 0 each |
| NuGet on `main`: NuGet audit in stage 2 of #599 (the code of c64aaf78; transitive packages included in .NET 10) — `dotnet list … --vulnerable` was not run locally, because since #568 it needs SDK 10.0.405 and the disk was kept free for the owner's demo (open point 2) | No NU1901 – NU1904, 0 warnings |
| This branch: `check-invariants`, `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images` | Green |
| `reuse lint-file` on the changed files (Docker; in a worktree the full `reuse lint` also scans build output) | No finding |
| E2E | Not run locally: another session used the local E2E stack; CI ran the five E2E jobs on every pull request of the batch |

## 5. Open points

1. **`CLAUDE.md` §5 names SDK 10.0.404** (the comment „global.json pins the SDK (10.0.404)“ and the install line). Since #568 the repository needs 10.0.405; `TECHNICAL.md` §2 and `docs/codebase/commands.md` are right. For **S9-23**, the only task of the sprint that changes `CLAUDE.md` (decision (3)). Better still, S9-23 can drop the number from `CLAUDE.md` and point to `global.json`, so the next SDK update does not touch it.
2. **Every developer machine needs SDK 10.0.405** (`dotnet-install.sh --version 10.0.405 --install-dir ~/.dotnet`, `TECHNICAL.md` §2); with only 10.0.404, `dotnet` refuses the repository. This machine had not installed it at the end of the task (disk space during the owner's demo, TD-74).
3. **TECH_DEBT (next version, sprint close-out):** TD-120 done (alerts 20 and 22 fixed, the batch merged); the watch items of §9.4 for the SDK image, `Microsoft.Extensions.Identity.Core`, material-symbols and Playwright handled as their rows say.
4. **Playwright watch items (TECH_DEBT_v8 §9.4):** (a) TD-131 — the 300-s hangs in `tabTo` did not occur in the six E2E runs of the batch, which says little about a rare hang; it stays open with S9-02. (b) Whether Firefox still crashes when `ariaLabelledByElements` is read in two worlds, so that `keepAxeOffLabelledByElements` (`e2e/support/axe.ts`) could go, needs a run without the workaround — not part of a dependency batch; it stays a watch item.
5. **A Dependabot pull request that GitHub cannot rebase** after a merge into the same lock file (#572 after #571): `@dependabot recreate` lets Dependabot build it anew; it may close it and open a successor with newer patches (#599: jsdom 31.3.0, prettier 3.10.3). The successor needs the version and licence check again. Proposed for TECH_DEBT §9.4 next to „Dependabot recreates a PR after a merge into the same lock file“.
