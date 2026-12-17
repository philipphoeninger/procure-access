<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S9-01 — Vulnerability pull requests and the Dependabot batch

> **Sprint:** 09 · **Task:** S9-01 (0.5 points) · **Pull requests:** #573 (successor of #563), #574, #568, #569, #570, #571, #572; Dependabot alerts 20 and 22; TECH_DEBT_v8 TD-120, §9.4 (Dependabot, SDK image, `Microsoft.Extensions.Identity.Core`, material-symbols, Playwright), §9.5 (Weekly)
> **Requirements / invariants:** none; every test level stays green; no invariant flipped, no new TESTING version
> **Status:** IN PROGRESS
> **Scope:** exactly the row of S9-01. No EF migration, no .NET or client code, no screen, no UI string, no new package (only new versions of existing ones).
> **Owner decisions (2026-12-17, in the session, "as proposed"):** (1) #573 is taken, #563 is superseded by it; (2) Claude rebases each pull request with `gh pr update-branch <n> --rebase` after the owner's previous merge and pushes its fixes onto the Dependabot branch without force; (3) `CLAUDE.md` §5 keeps naming SDK 10.0.404 until S9-23 (only S9-23 changes `CLAUDE.md`).

## 0. Plan (given before the change, approved)

- **Starting point:** `main` at 267375c1 (sprint-09 preparations merged); the ruleset of `main` has `required_status_checks` again (9 checks, TD-118 done).
- **Order:** #573 (NuGet, alert 20) → #574 (client lock file, alert 22) → #568 (SDK image with `global.json`) → #569 (actions) → #570 (`e2e/` lock file) → #571 → #572 (client lock file, one at a time); each rebased on the previous merge.
- **Per pull request:** licences of the changed packages (CLAUDE §10); the `net10.0` dependency groups of changed NuGet packages (ADR-013); `THIRD-PARTY-NOTICES.txt` for NuGet; the two overrides of `ClockedUserManager` for the Identity update; the Playwright image by digest with `@playwright/test`, `docs/BASE_IMAGES.md` with every image tag; the icon subset for `material-symbols`.
- **This branch:** the protocol and CODEBASE (`quality.md`). No TECH_DEBT version (sprint close-out).
- **Invariants:** none. **Migration:** none. **E2E** left to CI: another session uses the local E2E stack. One session, paced by the owner's merges.

## Working notes (fold into §1 – §5 and delete this section before the pull request)

**#573 — merged** by the owner at 211cf091 (2026-12-17 11:41 UTC), CI 18/18 green at head 42108d68; **alert 20 `fixed`** (11:42 UTC). #563 still open: Dependabot should close it as superseded, else the owner closes it.

- Rebased with `gh pr update-branch 573 --rebase` → 8352e2af on 267375c1.
- Commit 42108d68: `THIRD-PARTY-NOTICES.txt` regenerated (`check-api-notices.mjs --write`, SDK 10.0.404): MailKit and MimeKit.Core 5.0.0 → 5.1.0; DataProtection.EF, Identity.EF, EF Core, EF Core Abstractions and Relational, Extensions.DependencyModel 10.0.15 → 10.0.16; the Microsoft notice text gains an ICU section (ICU/Unicode licence, Time Zone Database public domain, Google double-conversion BSD-3-Clause) and an AMD copyright year 2020 → 2022. 38 packages, 0 errors.
- Licences (nuspec): MailKit 5.1.0, MimeKit.Core 5.1.0, every Microsoft 10.0.16 package, VS.Threading.Analyzers 18.13.4 (analyzer, not shipped): all MIT.
- ADR-013, `net10.0` groups: MailKit needs System.Formats.Asn1 10.0.0 and MimeKit.Core 5.1.0; MimeKit.Core none; Identity.EF needs Identity.Stores and EF Relational 10.0.16; EF Core its own 10.0.16 set. Nothing of .NET 11 or Npgsql 11.
- Why not #563: alone it fails stage 2 with NU1605 (Identity.EF 10.0.16 → EF Relational 10.0.16 → EF Core ≥ 10.0.16, the projects pin 10.0.15).
- Alert 20: GHSA-47j5-f64q-w7xc / CVE-2026-136581, passkey attestation and assertion in ASP.NET Core Identity, DoS, CVSS 6.5. The project uses no passkeys, no `MapIdentityApi`, no Identity UI.
- `ClockedUserManager`: `UserManager.cs` (Extensions.Core) and `SignInManager.cs` (Core) are byte-identical between the tags v10.0.15 and v10.0.16 of dotnet/aspnetcore; the changed Identity files are `IdentityApiEndpointRouteBuilderExtensions.cs` and the Identity UI pages, both unused. `IsLockedOutAsync`, `AccessFailedAsync` (and `CreateAsync`) still follow Identity's implementation.
- Local at 42108d68: `dotnet build -warnaserror …` 0/0; `dotnet format --verify-no-changes` clean; `has-pending-model-changes` 0 for all seven contexts; `dotnet test --solution` 3378/3378.

**#574 — checked locally, not yet rebased on GitHub** (local rebase on 267375c1 → ef9a320c): css-what 8.1.0 BSD-2-Clause; build time only (`@angular/build` → beasties; `npm ls css-what --omit=dev` empty); `npm audit --package-lock-only` 0; lint clean; `ng test` 1709/1709; `build:release` ok. **Next: `gh pr update-branch 574 --rebase` on 211cf091, wait for CI, report.**

**Prepared:**

- #569: SHA 819595899d1c is the commit of the annotated tag v4.39.6 (codeql-action, MIT).
- #570: `mcr.microsoft.com/playwright:v1.66.0-noble@sha256:34fd38488e4367bb217f88795119f8f07eb2822ee8684d7f24d3430945319bbe` (`curl -sI` with the OCI index `Accept` header; the same request returns the pinned 1.65.2 digest d25b33f3…).
- npm licences: @playwright/test 1.66.0 Apache-2.0; @types/node 24.19.5, eslint 10.17.0, typescript-eslint 8.75.0, Angular 22.3.3, CLI and build 22.3.1, marked 18.4.1, @testing-library/angular 19.7.0, jsdom 31.2.0 MIT; @fontsource/roboto 5.3.1 OFL-1.1; material-symbols 0.51.0 Apache-2.0.
- #568: `global.json`, `docs/BASE_IMAGES.md` (sdk row) and `docs/TECHNICAL.md` (row ".NET SDK", install line) in one commit; SDK 10.0.405 into `~/.dotnet`; `CLAUDE.md` §5 stays for S9-23 (owner decision 3).
- CODEBASE: the next free section after §2.178 in `quality.md` (renumber if another sprint-09 branch takes it first).
