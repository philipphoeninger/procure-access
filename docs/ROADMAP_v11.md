# ProcureAccess — Roadmap

> **Status:** v11 (2026-12-16) — update after sprint 08, created with the skill *Product Management/roadmap-update*: **M6 done** (96.5 of 97; the last half point, #579, is in sprint 09); G-P 30.5 of 45 done — re-estimated by +9.5 points with the pilot debt `TECH_DEBT_v8.md` names (new row GP.g); G-R re-estimated 8 → 9, its parts that need no outsider planned for sprint 09; **M7 re-estimated 32 → 40.5 and proposed for sprint 09, before G-R** (owner decision O-S9-1), because G-R waits for outside input and M7 does not; S8-06 and S8-28 – S8-31 carried as S9-25, S9-10, S9-24, S9-26 and S9-27; measured velocity of sprint 08 and a new forecast per gate. v10 (2026-12-04) was the update after sprint 07, v9 (2026-12-03) and v8 (2026-12-02) were changes during sprint 07 (O-S7-14: S7-18 floats; M5 done), v7 (2026-11-24) the update after sprint 06, v6 (2026-11-17) after sprint 05, v5 (2026-11-13) after sprint 04, v4 (2026-11-10) after sprint 03, v3/v3.1 after sprint 02, v2 after sprint 01, v1 (2026-10-19) the output of Phase 3, step 10 ("Create the roadmap") of `ai_development_process.md`. What changed: §8.
> **Based on:** `SPEC_v2.md` (feature areas, requirements `R-…`, mapping §11, phasing §12, open questions §13; FA-18 is the P1 outline that `SPEC_v3.md` details in sprint 09), the highest ARCHITECTURE (v149; §5.6 `moderation`, §10.4, §12 steps 6 and 7), the highest TESTING (v168; §4.7, §4.8, journey J6, invariants per step §9), `TECH_DEBT_v8.md` (2026-12-16: §3 register, §5 debt per migration step with the step-7 row, §6 owner decisions, §9 fix plan), `TECHNICAL.md`, `docs/codebase/` (index `README.md`), the sprint-08 close-out and protocols in `docs/sprints/sprint_08/`, `docs/sprints/sprint_09/SPRINT_09.md`.
> **Language:** English (owner decision, 2026-10-19).
> **Input for:** sprint planning (step 11). Each sprint takes work packages from the current milestone; a work package is the unit that is sliced into tasks.

---

## How to read this roadmap

- **No dates.** There is no external deadline and no pilot date (SPEC SD18). The roadmap fixes *order* and *relative size*, not time. Forecasts in time can be derived later from the measured velocity (see §6).
- **Milestones follow the migration steps** (`ARCHITECTURE §12`, SPEC §11): M0–M7, plus two **gates** that are not migration steps but release conditions: **G-P** (pilot readiness) and **G-R** (public release). A working application exists at the end of every milestone.
- **Grouping:** *Now* (committed, no open decisions), *Next* (planned, scope clear, some external input needed), *Later* (directional; scope may change, P1 is only outlined in SPEC).
- **Every requirement of SPEC_v2 is assigned to a work package** (§7 checks this). Invariants are not repeated here: the invariants a milestone activates are listed in SPEC §11 and TESTING §9.
- **Debt that rides with a milestone** (`TECH_DEBT_v*.md` §9, column *When*) is counted in the milestone sum from v2 on, as separate rows marked *(debt)*. It is estimated when the milestone is re-estimated at its sprint planning; until then a milestone lists its debt items without points. General debt that belongs to no package (live defects, dependency updates) is not in the roadmap; it comes out of the 15–20 % debt budget of each sprint.

### Effort points

Relative effort on a Fibonacci scale, estimated for **one developer working with Claude Code**, and including everything needed to finish a package: backend, frontend, UI texts, automated tests with their `INV:` tags, accessibility in both appearances, and the documentation the package changes.

| Points | Meaning (reference) |
|---|---|
| 1 | Small, fully understood change; one focused session (e.g. the criteria-suggestion link R-SUG-01) |
| 2–3 | A small feature or a technical change in one layer (e.g. Problem Details middleware with client mapping) |
| 5 | A feature with backend, frontend and tests, no new concepts (e.g. share links S15/S16) |
| 8 | A feature with new concepts or several screens (e.g. export pipeline XLSX/CSV with dialog and rate limit) |
| 13 | A large, coherent package with new domain model and several screens; split into several sprint tasks |
| 21+ | Not used — anything that large is split into packages |

**Confidence** says how reliable a milestone's sum is: *high* (scope fixed, technology known), *medium* (scope fixed, some unknowns), *low* (scope only outlined or depends on open decisions).

---

## 1. Overview

| Milestone | Theme | Group | Points | Confidence | Status | Main dependency |
|---|---|---|---:|---|---|---|
| **M0** | Platform upgrade and test foundation | Done | 28 | – | **Done** (sprint 01) | – |
| **M1** | Foundations: modules, shell, theme, errors | Done | 44 | – | **Done** (sprints 01–03) | – |
| **M2** | Catalog versioning, configurator, anonymous export | Done* | 78 | – | **Done** except M2.3 priorities (73 done, 5 **blocked** on O-1/K-1) | M1 ✓ |
| **M3** | Accounts, organisations, session, saved lists | Done | 67 | – | **Done** (sprint 05; M3.4 in S4-25) | – |
| **M4** | Session warning and hardening | Done | 8 | – | **Done** (sprint 05, stretch S5-29, S5-30) | – |
| **M5** | Workspace: projects, candidates, assessment | Done | 50 | – | **Done** (sprint 06; the last 3 points in sprint 07: the assessments in the data export #414, S7-05; the path back from S11 of a copy #429, S7-06; assign or replace a project's list on S32 #420, S7-07) | – |
| **G-P** | Pilot readiness (gate) | Now | **45** (v10: 35.5) | medium | **30.5 done** (GP.1 – GP.4, GP.6, GP.d, GP.e, GP.f except the staging leftovers, the tester's guide for M2 – M5); **9.5 in sprint 09** (GP.g: the pilot debt of sprint 08, the guide for M6); 1 on arrival (S9-25, the backup on staging); **S7-18 (4) floats** until the tester's pass (O-S7-14) | the required checks on `main` and a current staging (TD-118, TD-119, owner); the tester's pass; the bucket, data processing agreement and alert address; legal page content and the O-6 channel; the BIT inklusiv permission; O-14, O-16; 2026.1 active (proposal O-S6-8) |
| **M6** | Directory, publication, contribution | Done* | **97** (v10: 96.5) | – | **Done** (sprints 07 – 08: 96.5) except the keys for same-named project copies (#579, 0.5, sprint 09); journeys J2, J3, J4, J7 green | the keys of #579 (owner) |
| **G-R** | Public release (gate) | Next | **9** (v10: 8) | low | Not Started; **3 in sprint 09** (production workflow, `SECURITY.md`, Prettier); 5 on arrival (the legal review, S9-28); 1 waits for outside input | the legal review O-4 (questions with the team's lawyer since sprint 08); O-6; the accessibility statement; the production environment |
| **M7** | Moderation and P1 | Now (proposal O-S9-1) | **40.5** (v10: 32) | low → medium once `SPEC_v3.md` exists | Not Started; **37.5 in sprint 09**; 3 on arrival („Hoher Kontrast“, H2 design) | `SPEC_v3.md`, UX copy and Handoff additions for the new screens (S9-11, first); the upload origin and file store (owner); H2 |
| | **Total P0 (M0–G-R)** | | **426** (v10: 415) | | 397 done, **29 open** (5 of them blocked: M2.3; 4 floating: S7-18; 6 on arrival or outside) | |
| | **Total incl. P1 (M7)** | | **466.5** (v10: 447) | | | |

**Relative weight:** M2, M3 and M6 together are about 60 % of the P0 effort. M6 is the largest single milestone because all three write paths into the directory must land together (`ARCHITECTURE §12`, step 6); it is split into packages, not into milestones.

```
Done:   M0 ✓ ──► M1 ✓ ──► M2 ✓ (except the 2026.1 priorities) ──► M3 ✓ ──► M4 ✓ ──► M5 ✓ ──► M6 ✓ (except #579)
Now:    G-P (pilot): the pilot debt of sprint 08 in sprint 09; the gate waits for outside input
        M7 (P1): proposed for sprint 09, before G-R (O-S9-1) — SPEC_v3 first
Next:   G-R (public release): workflow and SECURITY.md in sprint 09; the legal review and the release itself when their input is there
```

Until v10 the order G-R → M7 was fixed. **v11 proposes to build M7 before the G-R gate opens** (O-S9-1): everything G-R still needs comes from outside the sprint (legal review, legal texts, O-6, the production environment), M7 needs only documents the project writes itself, and reporting an entry (M7.1) is a feature a public directory with contributions from third parties should have on its first day. If the owner says no, sprint 09 is the pilot debt and the carried tasks only, and M7 follows G-R as before. Two things may be pulled forward: the **staging environment** (G-P) can be set up right after M2 for an early partner preview of the anonymous core flow (SPEC §12: "first pilot-ready milestone"), and **M4** is small enough to be done inside the last sprint of M3.

---

## 2. Now

### M0 — Platform upgrade and test foundation

**Status: done in sprint 01** — all six packages (S1-01 – S1-21), exit criteria met; invariants ARC-06, OPS-03, CAT-10, A11Y-01 active. Kept here for the record.

**Goal:** the existing application runs on .NET 10 and Angular 22, and every test level exists once, so all later code is built and tested on the target platform. No user-visible change.

| # | Work package | Requirements / sources | Points |
|---|---|---|---:|
| M0.1 | .NET 8 → 10, EF Core 10, Npgsql 10; build and run unchanged | ARCH C41, ADR-013 | 5 |
| M0.2 | Angular 20 → 22 (`ng update` per major), zoneless, standalone components | ARCH C37 | 8 |
| M0.3 | Backend test foundation: xUnit v3, Shouldly, NSubstitute, Testcontainers (PostgreSQL 17), Respawn, NetArchTest, `FakeTimeProvider`, shared fixtures and antiforgery-aware test client | TESTING §3, §9 step 0 | 5 |
| M0.4 | Frontend test foundation: Karma/Jasmine → Vitest + Angular Testing Library | TESTING §3 | 3 |
| M0.5 | CI pipeline (GitHub Actions): build, tests, axe gate stub, `check-invariants.mjs`, `check-figma-links.mjs`; Playwright stack in docker-compose | TESTING §8, ARCH §10 | 5 |
| M0.6 | Repository hygiene: secrets only from environment, REUSE/SPDX headers, licence, `CLAUDE_v3.md` in the repository root | CLAUDE §10 | 2 |
| | **Sum** | | **28** |

**Exit criteria:** application starts and behaves as before; CI green with the step-0 invariants of SPEC §11 active.
**Risk:** two Angular majors and the zoneless switch in one go may surface breaking changes in third-party packages → confidence *medium*.

### M1 — Foundations

**Status: done** — sprint 02 delivered M1.1, M1.3, M1.4, M1.6 and most of their debt; sprint 03 the AutoMapper replacement (ADR-015), a warning-free build (#118, 104 warning locations, not 55 as v2 said) and the theme foundation with A11Y-08 (development part). Exit criteria met: the shell passes axe in both appearances, ARC-01 – ARC-03 enforce the module boundaries, UX-O9 is decided (SD25).

**Goal:** module structure, application shell, theme (light and dark), error handling and texts are in place, so every feature from M2 on only adds content.

| # | Work package | Requirements / sources | Points | Status |
|---|---|---|---:|---|
| M1.1 | Module projects with `Contracts`, module registration, NetArchTest boundary rules | ARCH §4.3 | 8 | **Done** (S2-06 – S2-08; ADR-014) |
| M1.1d | *(debt)* Invariant gate tightening #109, #111; AutoMapper replacement #31 with #90 and the ARC-06 successor; build warnings and analyzer check on all projects #118 | TECH_DEBT_v2 §9.1 | 6 | **Done** (S2-09, S3-07, S3-08; ADR-015) |
| M1.2 | Operations basics: Serilog in its own schema with retention, `/health` endpoints, `RebuildDatabase` guard | R-ADM-04 (part), ARCH §9.5 | 3 | **Done** (S1-22) |
| M1.2d | *(debt)* API Dockerfile hardening #77; #74; #73 | TECH_DEBT_v1 §9.2 | 1 | **Done** (S2-21) |
| M1.3 | Problem Details middleware with field-keyed `errors`, problem types, client mapping to UX keys | SPEC §7.1, §8.6 | 3 | **Done** (S2-10, S2-11) |
| M1.4 | Application shell: landmarks, anonymous header, footer, start page, error pages, loading/empty/system states, page title and H1 focus with announcement, 320 px / 400 % zoom | R-SHL-01, R-SHL-04, R-SHL-05, R-SHL-06, R-SHL-08, R-SHL-09, R-SHL-10 | 8 | **Done** (S2-15 – S2-18) |
| M1.4d | *(debt)* #120 English accessible names, #101 key conflict, #110 Figma link check, #122 `/api/Health` → `/health/ready` | TECH_DEBT_v1 §9.2 | 2 | **Done** (S2-13, S2-15, S2-19, S2-22) |
| M1.5 | Theme foundation: tokens, `color-scheme: light dark`, appearance without account, reduced motion; dark theme in development with the generated palette; strong focus indicators (#184) | R-SET-02, R-SET-03 (development part), SPEC §7.5 | 5 | **Done** (S3-09, S3-10); light values of Handoff §1.2 pinned in sprint 04 (S4-29, owner 2026-11-11); dark values with O-S5 (#240) |
| M1.6 | ngx-translate with `de.json` from the UX copy; pluralisation approach | UX-O9 | 3 | **Done** (S2-12, S2-13; UX-O9 → SD25) |
| M1.6d | *(debt)* TypeScript lint rules #119; client coverage exclusions #97; CI one-liners #104 – #107 | TECH_DEBT_v1 §9.2 | 2 | **Done** (S2-14, S2-20, S2-23) |
| M1.7 | `UsageEvent` table and writer | R-MET-01 | 1 | **Done** (S1-23) |
| M1.8 | CI browser matrix: Chromium, Firefox, WebKit, mobile viewports | SPEC §7.4 (SD19), TESTING V56 | 2 | **Done** (S1-18, S1-20) |
| | **Sum** | | **44** (packages 33 + debt 11) | **all done** |

**Why the sum grew (+33 %):** v1 counted only the packages. The debt that TECH_DEBT_v1 §9.2 binds to step 1 — above all the AutoMapper replacement (#31, licence and CVE), the build warnings (#118) and the gate (#109, #111) — has to be done while the code moves and was not in any package. M1 therefore takes sprints 02 and 03 instead of one sprint.

**Exit criteria:** shell passes axe in both appearances; architecture tests enforce module boundaries; UX-O9 decided.

---

## 3. Next

### M2 — Catalog versioning, configurator and anonymous export

**Goal:** the primary persona's complete flow without an account: select → prioritised, explained criteria → adjust → export as XLSX/CSV. **First point at which a cooperation partner can try the tool** (SPEC §12).

| # | Work package | Requirements / sources | Points | Planned |
|---|---|---|---:|---|
| M2.1 | Catalog domain model and migrations: releases, revisions, applicability, priorities, standards, procedure texts, app types, product parts, use cases, test types, exclusions; seed rows 2 and 3 dropped. The existing criteria are not copied: they reach the catalog as part of release 2026.1 (M2.3), and the legacy filter stays on the legacy tables until S10 (O-S3-5) | ARCH §5.1, §12 step 2 | 11 | **Done** (S3-11 – S3-14, S3-18) |
| M2.2 | Release data format and CLI `catalog import` / `catalog activate`, atomic with full validation | R-ADM-01 | 8 | **Done** (S3-15 – S3-17) |
| M2.3 | Release 2026.1 as data folder from Kriterienkatalog Teil A/B, BIT inklusiv texts, one procedure criterion per test type; priorities and plain-language texts from the project team | R-ADM-01, O-1, K-1 | 8 | Texts **done** (S3-27; gap list v3). Open (5): priorities, rationales and titles — **blocked on O-1/K-1** ("unclear", 2026-11-13); until then the legacy filter stays where no release is active (O-S4-3) |
| M2.4 | Catalog endpoints: filter options with exclusions, criteria with resolved priority, rationale, allowed ratings, procedure texts | SPEC §8.1, §8.2 | 5 | **Done** (S3-19, S3-20a, S3-20b) |
| M2.4d | *(debt)* Versioned routes `/api/v1` and the duplicate Swagger parameters #153, #176; `Accept-Language` on the catalog list endpoints (API-06) | TECH_DEBT_v2 §9.2; TESTING §9 step 2 | 2 | **Done** (S3-19, S4-23) |
| M2.5 | Configurator S10: four steps, exclusions with reason, reset of lower layers, „Bisherige Auswahl“, in-memory draft | R-CON-01 – R-CON-10 | 13 | **Done** (S4-09 – S4-12, S4-30) |
| M2.5d | *(debt)* An active test release in the E2E stack (#241); #52 stepper names; J1 rewrite; CAT-10 rewrite incl. #91, #92; the configurator's legacy `LiveAnnouncer` calls; empty states and button spinner; `vitest-axe` | TECH_DEBT_v3 §9.1 | 4 | **Done** (S4-08, S4-10, S4-13, S4-14b); #52 now tied to the legacy filter (TECH_DEBT_v4) |
| M2.6 | Criteria list S11 (anonymous part): cards and detail panel, K5 with rationale, override, include/exclude, notes, search and filter, „Geprüft nach …“, empty state, notices, action bar | R-LST-01 – R-LST-10 | 13 | **Done** (S4-14 – S4-18b) |
| M2.6d | *(debt)* `pageTitle` as an `AREAS` root and `shell.pageTitle.error`; German messages or codes for field errors | TECH_DEBT_v3 §9.2 | 1 | **Done** (S4-18a) |
| M2.7 | Export: pipeline with `AdHocSelectionSource`, XLSX (ClosedXML) and CSV per SPEC §8.3, dialog S13, rate limit; `ExportCreated` and `CriteriaListShown` events | R-LST-11, R-LST-12, SPEC §9.1 | 8 | **Done** (S4-19 – S4-21b) |
| M2.7d | *(debt)* #115; #112 with the first rate limit; anonymous export out of the logs (EXP-05); E2E seeder and relaxed E2E rate limit; ARC-03 rule for `AdHocSelectionSource`; #42 bundle budget | TECH_DEBT_v3 §9.2 | 4 | **Done** (S3-23, S4-19, S4-21a, S4-22) |
| M2.8 | „Kriterium vorschlagen“ link with configurable channel | R-LST-13, R-SUG-01 | 1 | **Done** (S3-21, S4-18a); the channel stays a 🔧 placeholder until O-6 |
| | **Sum** | | **78** (packages 67 + debt 11) | **73 done**; 5 blocked on O-1/K-1 |

**Exit criteria:** journey J1 (anonymous part) passes keyboard-only and with axe; an exported file passes the screen-reader check (TESTING §7.2).
**Dependency:** M2.3 cannot be finished without the priorities and plain-language titles from the project team (O-1, K-1). Development can start with a reduced test catalog; the data folder is the review artefact for the team.
**Status after sprint 04:** done as a development milestone. Exit criteria: J1 (anonymous part) passes keyboard-only and with axe in both appearances (S4-22). Still open: the screen-reader check of an exported XLSX and the manual A11Y-07 pass of step 2 by the accessibility tester (#311), and the 2026.1 priorities (O-1/K-1). Follow-ups outside the sum: the rating legend on S11 (#279), the short description in the criteria answer and on S11 (#299), the reload flow after `release-mismatch` (#310), design fidelity of S10/S11 (#278, #281, #282).
**Pages built:** configurator S10, criteria list S11 and export dialog S13 (sprint 04).

### M3 — Accounts, organisations, session and saved lists

**Status: done in sprint 05** — every package and debt row (S5-07 – S5-28, several split into a/b); exit criteria met: J1 second part (save after sign-in) is green, the tenant-isolation invariants TEN-01, TEN-02, TEN-05 (organisation part), TEN-08, TEN-09, TEN-11, TEN-12 are active. The legacy auth is gone (JWT, `Identity.UI`, `UsersController`, legacy account and settings pages). Left over and moved: the users are still in the legacy context (TD-72, #387 → M5 debt row M5.0d); rate limits for sign-in and organisation creation (#318, TD-60 → GP.d); #368, #375, #380 close in sprint 06.

**Goal:** people can register, work in organisations and save, edit and share criteria lists, on the new cookie session model.

| # | Work package | Requirements / sources | Points | Planned |
|---|---|---|---:|---|
| M3.1 | Identity cookie authentication with antiforgery replaces the JWT; session probe, login outlet with draft kept, 401 → login overlay, sign-out | R-AUTH-03, R-AUTH-05, R-AUTH-07 (base), R-AUTH-08 | 8 | **Done** (S5-07 – S5-09) |
| M3.1d | *(debt)* Legacy auth goes with the JWT: `Identity.UI`, `{ code, message }` failures, `DateTime.UtcNow` in `UserService`/`UserRepo`, `ERROR_TRANSLATIONS`, antiforgery on `criteria-list-shown`, `signedIn` from the session, the auth entries of `LEGACY_EXCEPTIONS`; test hosts #87 – #89 | TECH_DEBT_v4 §5, §9.1 | 3 | **Done** (S5-07, S5-10) |
| M3.2 | Registration, e-mail confirmation gate, password reset, lockout; `IEmailSender` with Mailpit locally and Lettermint templates (`email.*`) | R-AUTH-01, R-AUTH-02, R-AUTH-04, SPEC §7.6 | 8 | **Done** (S5-11 – S5-13) |
| M3.2d | *(debt)* Mails to the real recipient (#302); registration without the missing `Member` row (#301); Mailpit and real secrets in the E2E stack incl. the `compose.log` check (TD-12); E2E users in the seeder | TECH_DEBT_v4 §3.1, §9.1, §9.2 | 2 | **Done** (S5-11, S5-12, S5-14) |
| M3.3 | Organisations: create, invitations by e-mail, members page, roles, leave, last-Owner rule, authorisation matrix, query filters; header states and organisation switch | R-ORG-01 – R-ORG-06, R-SHL-02, R-SHL-03 | 13 | **Done** (S5-15 – S5-18) |
| M3.4 | Contributor-profile and moderator groundwork: entities `ContributorProfile`, `UserContributorLink`; rename `Approver` → `Moderator`; platform-role CLI | ARCH §12 step 3, R-ADM-03 | 2 | **Done** (S4-25; TEN-06 active for its part) |
| M3.5 | Saved lists: configurator entities, save S12, list S14, edit and „Auswahl ändern“, delete, saved export, older-release notice and „Neue Liste mit derselben Auswahl“ | R-SAV-01, R-SAV-02, R-SAV-03, R-SAV-06, R-LST-14 | 13 | **Done** (S5-19 – S5-21) |
| M3.5d | *(debt)* The weight range served by the server (TD-45); a too-long note leads to the note (TD-40); `criteria.list.unsaved` and the draft-note wording; TEN-04 workspace part | TECH_DEBT_v4 §9.2 | 1.5 | **Done** (S5-22) |
| M3.6 | Share links S15 with required expiry and shared list S16 without account | R-SAV-04, R-SAV-05 | 5 | **Done** (S5-23, S5-24) |
| M3.7 | Settings S60 (language, appearance, motion, contrast „wie im System“), stored per user | R-SET-01 | 5 | **Done** (S5-25, S5-26) |
| M3.7d | *(debt)* The legacy settings store goes (storage for signed-out users, English snackbar, crash on blocked storage — #234 TD-25); A11Y-08 with the explicit, persisted setting | TECH_DEBT_v4 §3.1, §9.2 | 1.5 | **Done** (S5-25) |
| M3.8 | Personal data export (JSON) and account deletion | R-AUTH-09, R-AUTH-10 | 5 | **Done** (S5-27, S5-28) |
| | **Sum** | | **67** (packages 59 + debt 8) | **all done** |

**Re-estimate at the first M3 sprint planning (sprint 05):** the packages keep their sizes; the debt that `TECH_DEBT_v4.md` binds to step 3 is now counted as *(debt)* rows (+8 points, +14 %).
**Pages built:** M3 built S01 – S03 (sign-in, registration, password reset) with the login overlay, S12, S14, S15, S16, S20, S21, S60, S61 and the signed-in header states. None of them has a Figma frame; they follow the patterns of Handoff §5.3 (owner, 2026-11-13). Their frames are an owner item before G-P (TD-80).

**Exit criteria:** J1 second part (save after sign-in) passes; tenant-isolation invariants active.
**Dependency:** Lettermint sending domain with SPF/DKIM for staging (operations; not needed for local work with Mailpit).

### M4 — Session warning and hardening

**Status: done in sprint 05** as stretch (S5-29 session hardening, S5-30 warning dialog and completed login overlay); SEC-07 and SEC-08 active. Follow-up: on `main` the J5 journey sees two warning dialogs on WebKit and fails after „Schließen“ on Chromium (TD-55, #379) — first task of sprint 06.

**Goal:** sessions end safely and predictably; users are warned before expiry.

| # | Work package | Requirements / sources | Points |
|---|---|---|---:|
| M4.1 | Absolute limit, sliding renewal, expiry headers, extend endpoint, security stamp on password change and account deletion | R-AUTH-05 (completion), SEC-07, SEC-08 | 5 |
| M4.2 | Session warning dialog; login overlay completed | R-AUTH-06, R-AUTH-07 (completion) | 3 |
| | **Sum** | | **8** (done) |

### M5 — Workspace

**Status: done** — in sprint 06 except 3 points, which sprint 07 built: the assessments in the data export (#414, S7-05), the path back from S11 of a copy (#429, S7-06), assigning or replacing a project's list on S32 (#420, S7-07, with O-28: the assignment moves the project's last change); the evidence race (#453) answers 400 since S7-02, and the G-P debt TD-86/TD-87 (O-30, O-31) was closed by S7-08. Milestone M5 on GitHub is closed. In sprint 06: every package and debt row (S6-10 – S6-25, seven of them split into a/b); the exit criterion is met: J2 up to the assessment is green on all five browser projects (S6-22b; a keyboard race fixed in #431), and API-03, API-04, TEN-05, ARC-05, SIG-03 (workspace part), SIG-13, CAT-15/CAT-17 (workspace), WSP-01 – WSP-04 (workspace part) are active. The users live in IdentityAccess (#387), the proposals are retired (#384). **Open (sprint 07):** R-PRJ-04 in the UI — a list can be chosen only when the project is created (#420, part of M5.1, ≈ 1.5); PRV-07 workspace part — the export leaves out the assessments (#414, part of M5.8d, ≈ 1); the path back from S11 of a copy with its reflow case (#429, TD-91, ≈ 0.5); the evidence race answers 500 (#453, with the sprint's quick wins). Before the pilot, as G-P debt (GP.e): the copy of an archived project refused on the server (TD-86, O-30), lock and copy atomic (TD-87, O-31).

**Goal:** organisations run procurement projects: candidate products, test evidence and per-criterion assessment against the project's own copy of a criteria list.

| # | Work package | Requirements / sources | Points | Planned |
|---|---|---|---:|---|
| M5.0d | *(debt)* The users move into IdentityAccess (ADR-014 rule 4): Identity tables out of the legacy context, host endpoints `API/Account`, `API/Auth`, `API/Organizations` and `GET /api/me` into the module, foreign keys for the four user ids, seeder and `roles` command (TD-72, #387) — if the owner schedules it here (O-S6-1) | TECH_DEBT_v5 §5, §6 | 5 | **Done** (S6-10) |
| M5.1 | Projects S30, S31, S32: list, create, overview, status; project copy of the criteria list with lock; adjusting the copy via S11 | R-PRJ-01 – R-PRJ-06 | 13 | **Done** (S6-11 – S6-14; the path back S7-06, #429; assign/replace on S32 S7-07, #420) |
| M5.2 | Candidates S33, S34: create/edit with private section, tabs as routes, overview, tri-state test status, evidence list S34a | R-CAN-02 – R-CAN-05 | 8 | **Done** (S6-15 – S6-17) |
| M5.3 | Assessment S34b: K6 with allowed values, autosave, derived „Geprüft nach …“ rows, progress, filter, rating legend | R-CAN-06 – R-CAN-08 | 8 | **Done** (S6-18, S6-19) |
| M5.4 | Concurrency: optimistic locking, conflict dialog S37, last-write-wins for autosaved assessments | R-PRJ-07, R-CAN-11 | 5 | **Done** (S6-20, S6-21) |
| M5.4d | *(debt)* ETag / If-Match for saved lists with API-03 (the 500 of a racing `PATCH`, S5-21a R1) | TECH_DEBT_v5 §5 | 1 | **Done** (S6-20) |
| M5.5 | Remove a candidate; Readers see everything read-only | R-CAN-09, R-CAN-10 | 3 | **Done** (S6-22) |
| M5.6 | Retire the proposal workflow; repoint `withProducts()` / `withFavorites()` | ARCH §8.1, §12 step 5 | 3 | **Done** (S6-23) |
| M5.6d | *(debt)* With the proposals: their personal data (TD-61, #384), `DateTime.UtcNow` in `ProposalService`, the API-02 test moved to a rebuilt form first, the `proposal-list` `LiveAnnouncer`, ARC-05 | TECH_DEBT_v5 §5 | 1 | **Done** (S6-23) |
| M5.7d | *(debt)* Root store: `withLoading()` once instead of per feature (dev-mode warning), callers of the legacy store methods catch rejections, the M5 entries of `LEGACY_EXCEPTIONS` (#158) | TECH_DEBT_v5 §5 | 1.5 | **Done** (S6-24) |
| M5.8d | *(debt)* Account deletion and data export, step-5 parts: projects of an organisation that ends; `createdByMe.projects` (PRV-07 workspace part) | TECH_DEBT_v5 §5 | 1.5 | **Done** (S6-25; the assessments in the export S7-05, #414) |
| | **Sum** | | **50** (packages 40 + debt 10) | **Done** (47 in sprint 06, 3 in sprint 07) |

**Re-estimate at the first M5 sprint planning (sprint 06):** the packages keep their sizes; the debt that `TECH_DEBT_v5.md` binds to step 5 is now counted as *(debt)* rows (+10 points, +25 %), half of it the move of the users (TD-72), which no package covered. Without O-S6-1 the sum is 45.
**Pages built:** S30, S31 (dialog), S32, S33, S34 with its tabs, S34a, S34b, S37 (dialog), the confirmation to remove a candidate, S11 in project-copy mode and the read-only views for Readers. Figma frames exist for S32, S34, S34a, S34b and S37 (with 360 px frames for S32, S34 and S34b); S30, S31 and S33 follow Handoff §5.3. Built in sprint 06; S30, S31, S33, the remove dialog and the read-only tabs still have no Figma frame (TD-80).

**Exit criteria:** J2 up to the assessment passes; workspace invariants active (API-03, API-04, TEN-05 complete, ARC-05, SIG-03 workspace part, PRV-07 workspace part, CAT-15 workspace, CAT-17 workspace, SIG-13, WSP-01 – WSP-04 workspace part; TESTING §9 step 5).
**Note:** „Merken“ from the directory (R-CAN-01) needs the directory and is part of M6.

### G-P — Pilot readiness (gate)

**Goal:** a cooperation partner can use M0–M5 on a stable staging environment (PRD goal 4).

| # | Work package | Requirements / sources | Points | Planned |
|---|---|---|---:|---|
| GP.1 | Staging environment: separate database, deployment from CI, Lettermint project and API token | ARCH §10.2 | 5 | **Done** (S7-09: ports on loopback, public-address settings, health route — #449, #447, #448; S7-10a/b: deployment from CI by manual dispatch, staging on `main` on a reset database, the checklist of #236 verified on 2026-12-02) |
| GP.2 | Nightly backup and documented restore rehearsal | R-ADM-04 (completion) | 3 | **Done** (S6-29; local rehearsal, runbook in `TECHNICAL.md` §7) |
| GP.2d | *(debt)* Backup gaps: off-host copy, alert on an unhealthy service, check against empty dumps, the staging rehearsal (TD-92, #455) | TECH_DEBT_v6 §3.2 | 1.5 | 1 **done** (S7-11a); 0.5 **on arrival** (S9-25, was S8-06: the rehearsal on staging, after the owner's bucket, data processing agreement and alert address — O-S8-3 was not taken) |
| GP.3 | Legal pages from Markdown files; production build fails on placeholders | R-SHL-07 | 2 | **Done** (S6-28); the texts are placeholders until WERTE.IT delivers them (TD-29) |
| GP.4 | Dark theme release: pin the reviewed values after the Figma dark mode and the accessibility review | R-SET-03 (release), O-S5 | 3 | **Done** (S7-19, O-S7-13; #240, TD-34) |
| GP.5 | Manual accessibility pass (A11Y-07) and fixes | TESTING §7.2 | 5 | The tester's guide for M2 – M5 1: **done** (S7-17, `a11y_pruefanleitung_v1.md`); its extension to M6 is in GP.g. The fixes (S7-18) 4: **not bound to a sprint** (O-S7-14) — they start when the tester's findings arrive, in the next free window of whatever sprint is running, and are carried at each close-out until then; the last item before the gate, never after it (TD-49, #311) |
| GP.6 | `TECHNICAL.md` (operations, onboarding) with the documented metric queries; README (#4) | R-MET-02 | 3 | **Done** (S6-30) |
| GP.d | *(debt)* Rate limits for sign-in and organisation creation (#318, TD-60) 1; reload after a failed lazy chunk and after `release-mismatch` (#296, #310) 1; release pipeline running `check-release-config.mjs` with the O-6 channel and the legal pages (TD-29) 1; licence review of the base images' OS packages and the BIT inklusiv permission (TD-44, TD-53) 1 | TECH_DEBT_v5 §9.4 | 4 | **Done** (S6-26, S6-27, S7-14, S7-15); the permission itself is the owner's (TD-53, its place is `BASE_IMAGES.md`) |
| GP.e | *(debt, new in v7)* Workspace correctness: the copy of an archived project refused on the server, lock and copy atomic (TD-86, TD-87; O-30, O-31) 2; a revoked platform role ends in running sessions (#450) and another user signing in in another tab (TD-63) 1.5; S12 reload after `release-mismatch` (#454) 0.5; one 🔧 time zone for dates (TD-47) and what `.contrast-more` shows until H2 (TD-69) 1 | TECH_DEBT_v6 §9.2 | 5 | **Done** (S7-08, S7-12, S7-13, S7-16) |
| GP.f | *(debt, new in v10)* Accessibility defects found without the tester (#467, #502, #468) 1.5; a tab in use notices another user (#484, #487, TD-66) 1.5; dates on S40 – S42 in the server's time zone (TD-108) 0.5; the staging leftovers of S7-10 (TD-110, #517) 0.5 | TECH_DEBT_v7 §9.1, §9.2 | 4 | 3.5 **done** (S8-03, S8-05, S8-07; the axe suppression list is empty); 0.5 **on arrival** with the backup (S9-25) |
| GP.g | *(debt, new in v11)* The pilot debt of sprint 08: the two vulnerability PRs and the Dependabot batch (TD-120) 0.5; E2E runs that hang in `tabTo`, the `saved-list-page` flake, a `ValidateScopes` test (#584, TD-132, #589) 1; accessibility without the tester — S80 after a chunk-load failure (#585), English server messages in error summaries (#587), lost announcements (TD-115), labels cut off at 320 px (#586) 2; merged products on the write side (#562, #590) 1; small fixes (#528, TD-117, #588, #591, TD-116) 1.5; the public write paths protected — profile limit (#526), the request of a changed session refused (#543), a limit of assessments per body (TD-122) 1.5; `reflow.spec.ts` split by area (TD-83) 0.5; a seeded `PlatformAdmin` and the administrator journey in E2E (#577) 0.5; the tester's guide extended to M6 (TD-49) 1 | TECH_DEBT_v8 §9.1, §9.2 | 9.5 | Sprint 09 (S9-01 – S9-09) |
| | **Sum** | | **45** (packages 21 + debt 24) | **30.5 done**; 9.5 in sprint 09; 1 on arrival (S9-25); 4 floating (S7-18) |

**Gate criteria (SPEC §12):** O-S5 done ✓ (S7-19); legal page content supplied by WERTE.IT; provisional texts of O-14 and O-16 reviewed or knowingly kept; no open issue labelled `a11y` + `blocker`; the axe suppression list empty ✓ (S8-03; TESTING §12.4). **Added in v11 as conditions of working at all, not of the product:** the ruleset of `main` requires the CI checks again (TD-118), and staging runs the `main` under review (TD-119). H2 (high contrast) is a target, not a condition: since S7-16 a system that asks for more contrast sees the reviewed standard theme (TD-69).
**Re-estimates:** after sprint 06 +6.5 points; after sprint 07 +4 points (GP.f). After sprint 08 **+9.5 points** (GP.g): the first sprint in which strangers' data reaches public pages uncovered defects on those paths (#526, #543, #562, #590, #585 – #588), the E2E suite grew by four journeys and showed hangs (#584), two vulnerability alerts are open (TD-120), and the tester's guide must cover the M6 screens before the pass (TD-49).
**What no sprint can finish alone (state 2026-12-16):** the required status checks on `main` and the staging deployment (owner, before sprint 09 starts: TD-118, TD-119 — staging still runs `main` of 2026-12-02, so the sprint-08 review on staging has not happened); the tester's pass and with it **S7-18** (TD-49; S7-18 floats, O-S7-14); for the backup's staging rehearsal an EU bucket, the data processing agreement and the alert address (TD-92 part b, S9-25); the legal texts and the O-6 channel (TD-29, WERTE.IT); the BIT inklusiv permission (TD-53); the answers to O-14 and O-16 and the 2026.1 priorities (the Excel file is with the accessibility expert since 2026-12-02).
**Proposal (O-S6-8, still open):** add "release 2026.1 active" to the gate criteria. Without it a partner works with the legacy filter `/filters`, not with S10/S11, a project copy can only come from the test release, and staging answers 404 on the catalog (TD-110). The local previews for the project meetings of 2026-11-20 and 2026-12-04 (all criteria provisionally „B“) showed the flow works with the 2026.1 texts. The tasks for the day the priorities arrive are **S9-26** (release 2026.1) and **S9-27** (legacy removal), formerly S8-30 and S8-31; activating needs only one level with a rationale per criterion, titles, short descriptions and deviations can follow in a later release.

---

## 4. Later

### M6 — Directory, publication and contribution

**Goal:** shared product knowledge: the public directory with both channels, publication from projects (Flow B), experience reports (Flow D) and vendor/auditor test results (Flow E).

| # | Work package | Requirements / sources | Points | Planned |
|---|---|---|---:|---|
| M6.0d | *(debt)* Criterion splits: several successors instead of one `SupersededByKey`, the carry-over of saved lists follows (TD-31, #238) — before cross-release matching (CAT-03/04) | TECH_DEBT_v6 §3.3 | 2 | **Done** (S7-20; #238, TD-31) |
| M6.1 | Directory core: `SoftwareProduct`, `PublishedEntry` with immutable versions, `PublishedEntryFactory`, immutability interceptor, product-identity resolver (trigram), redaction, cross-release matching | ARCH §5.5, §12 step 6 | 13 | **Done** (S7-21 – S7-23) |
| M6.2 | Publication from a project (Flow B): S35 stepper, blocked states, republish under the same profile, withdraw S36, changed-since hint | R-PUB-01 – R-PUB-09 | 13 | **Done** (S8-10a/b, S8-11, S8-14a/b, S8-15a/b; J2 green) |
| M6.3 | Contributions (Flow D): contributor profiles S50, experience report S51 with optional assessment, product request S52, my contributions S53, withdrawal with content purge | R-CTR-01 – R-CTR-06 | 13 | **Done** (S8-11, S8-12, S8-13a/b, S8-16a/b, S8-18a/b; J3 green) |
| M6.3d | *(debt)* Account deletion and export for step 6: contributor profiles detached, entries withdrawn, the contributor link removed, the export section `contributions`; display names normalised (trim, NFC) | TECH_DEBT_v6 §5 | 2 | **Done** (S8-24; the normalisation in S8-12); the ⚖️ rules wait for the legal review (TD-121) |
| M6.4 | Vendor and auditor publication (Flow E): S55 five-step stepper, consent, preview, republish | R-VEN-01 – R-VEN-07 | 13 | **Done** (S8-17a/b, S8-19, S8-20; J7 green) |
| M6.5 | Directory search S40: search, filters in layer order, URL state, sort, paging, empty state | R-DIR-01 – R-DIR-07 | 8 | **Done** (S7-25, S7-26); „Mit Konformitätsbericht“ waits for O-33 (proposal: to P1 with M7.3) |
| M6.5d | *(debt)* Directory entries in the development and E2E seeder, through the factory; an `E2E` environment if the seeder needs it (S5-14 P5) | TECH_DEBT_v6 §5 | 2 | **Done** (S7-24); the `E2E` environment moved to M6.10d (#506) |
| M6.6 | Product page S41 and entry detail S42: two channels, K1–K4, compare with a list, sort, experience reports, staleness note, context line, copy link | R-ENT-01 – R-ENT-10 | 13 | **Done** (S7-27a/b, S7-28a/b, S7-29) |
| M6.6d | *(debt)* The legacy directory goes with its replacements: `withProducts()` / `withFavorites()`, `ProductsController` (the ARC-05 exception), the legacy product screens and their snackbar and `LiveAnnouncer` calls, #170, #82, the legacy TODOs | TECH_DEBT_v6 §5, §9.3 | 3 | **Done** (S8-25; #170, #82 closed) |
| M6.7 | „Merken“: add a directory product to a project; the name-match hint and „Aus dem Produktverzeichnis übernehmen“ of the workspace | R-CAN-01, R-ENT-11 | 3 | **Done** (S8-21a/b) |
| M6.8 | Product-identity administration S81 for `PlatformAdmin` | R-ADM-02 | 5 | **Done** (S8-22a/b, S8-23) |
| M6.9 | Contract tests for the two-signal projections and privacy rules | TESTING §4 (SIG-*, PRV-*) | 3 (v9: 5) | **Done** (read side in S7-27, write paths in S8-26) |
| M6.9d | *(debt)* Deferred invariant parts of step 6: CAT-15/CAT-17 directory parts, TEN-04 directory part, API-05 and API-06 for the directory, TEN-06 for `CatalogEditor` and `PlatformAdmin`, the untagged SIG-08 and PRV-02 client cases | TECH_DEBT_v6 §5 | 1 | **Done** (S8-26); TEN-06 for `CatalogEditor` stays a guard test until a route uses the role |
| M6.10d | *(debt, new in v10)* `E2E` environment for the E2E stack (#506) 0.5; the cache age of public directory answers before the first withdrawal (TD-106, #516) 0.5; the comparison E2E (journey J4) and the other test gaps of sprint 07 (TD-109, #515) 1; same-named lists in the list selects (#482) 0.5 | TECH_DEBT_v7 §3, §9.1 | 2.5 | **Done** (S8-04, S8-11, S8-27; J4 green) |
| M6.11d | *(debt, new in v11)* Same-named project copies told apart in the selects — the keys of #579, by the rule of #482 | TECH_DEBT_v8 §9.3 | 0.5 | Sprint 09 (S9-05), after the owner's keys |
| | **Sum** | | **97** (packages 84 + debt 13) | **96.5 done**; 0.5 in sprint 09 |

**Re-estimates:** at the first M6 sprint planning (sprint 07) the debt of `TECH_DEBT_v6.md` §5 became *(debt)* rows (+10 points). After sprint 07: M6.9 5 → 3 and M6.10d +2.5. After sprint 08: M6.11d +0.5 (#579). What sprint 08 found on the M6 paths beyond that is pilot debt and is counted in GP.g.
**As built (sprint 08):** one server line in the Directory module — publication (Flow B), withdrawal for every kind with content purge, reports and product requests (Flow D), vendor publication (Flow E), identity administration with merge folding — with the screens in parallel windows; 35 protocols, nine tasks split into a/b. All three write paths go through `PublishedEntryFactory` and the shared resolver.
**Pages:** sprint 07: S40, S41, S42 (K1 – K4). Sprint 08: S35, S36, the publication card of S34, S50, S51, S52, S53 with „Beitragen“ in the navigation, S55 (five steps), S81, „Zu einem Projekt hinzufügen“ on S41 and „Aus dem Produktverzeichnis übernehmen“ on S32; the legacy pages `/products` and `/product/:id` are gone.
**Exit criteria:** journeys J2 (publication), J3 (experience report), J4 (comparison) and J7 (vendor) pass ✓; directory invariants active ✓ (step-6 parts; the step-7 parts follow with M7). The GitHub milestone M6 closes with #579.

### G-R — Public release (gate)

**Goal:** the tool is publicly available.

| # | Work package | Requirements / sources | Points | Planned |
|---|---|---|---:|---|
| GR.1 | Incorporate the bundled legal review: ⚖️ texts, purge timing, account deletion rules, export legal note; the step-6 rules (TD-121), the data the export or deletion does not cover (TD-62), a restore after a deletion (TD-93), look-alike display names (#527), the profile kind in Flows B and D (O-38) | O-4 | 5 | **On arrival** (S9-28): when the answers of the team's lawyer are there (question list of sprint 08; the IT-law questions are not asked yet) |
| GR.2 | Production environment, accessibility statement, final A11Y-07 pass, real criteria-suggestion channel | O-6, SPEC §11 (release prerequisites) | 3 | 2 in sprint 09 (S9-10, was S8-28: the production deploy workflow with green CI required on the commit, the commit in the images, digests, the production sender — #480, #481, TD-105, TD-29's checks); 1 waits for outside input (the statement's text, the final pass, O-6, the first production deployment) |
| GR.d | *(debt, new in v11)* `SECURITY.md` for private vulnerability reports; Prettier enforced or dropped (TD-77) | TECH_DEBT_v8 §9.2 | 1 | Sprint 09 (S9-24, was S8-29), last and alone |
| | **Sum** | | **9** (packages 8 + debt 1) | 3 in sprint 09; 5 on arrival; 1 outside |

Confidence *low*: the size of GR.1 depends on what the legal review requires. A public directory before the review is not intended (D24).

### M7 — Moderation and P1

**Goal:** the P1 features of PRD §9. `SPEC_v3.md` details them at the start of the milestone (S9-11); the estimate below is the re-estimate of the sprint-09 planning and is checked again against SPEC_v3.

| # | Work package | Requirements / sources | Points | Planned |
|---|---|---|---:|---|
| M7.0 | *(new in v11)* `SPEC_v3.md` (FA-18 detailed: flows, states, screens, acceptance criteria), the UX copy keys and the Handoff §5.3 descriptions of the new screens and dialogs, the step-7 test plan checked 3; Figma frames for the counter-statement, the moderator's detail, the upload field and K2 (process steps 7c, 7e, 7f) 2 | SPEC §12 item 1, SD4 | 5 | Sprint 09 (S9-11, S9-30), first and attended |
| M7.1 | Report an entry and moderation (restrict, withdraw, reinstate, append-only log) | R-P1-01; MOD-01 – MOD-04, MOD-06, ARC-04 | 13 | Sprint 09 (S9-12 – S9-15) |
| M7.2 | Counter-statements by vendor/auditor profiles | R-P1-02; MOD-05, TEN-07 | 5 | Sprint 09 (S9-16, S9-17; journey J6) |
| M7.3 | Conformance-report upload (VPAT/ACR) in S55, served from a separate origin; „Mit Konformitätsbericht“ on S40 and the report in K2 (O-33, decided O-S8-9) | R-P1-03, R-VEN-08, R-DIR-02; SEC-04, SEC-05, EXP-05 (file store) | 8 | Sprint 09 (S9-18, S9-19) — the first package to move to sprint 10 if the line slips |
| M7.4 | WERTE.IT advice note | R-P1-04 | 1 | Sprint 09 (S9-20) |
| M7.5 | Links to external product directories | R-P1-05 | 2 | Sprint 09 (S9-20) |
| M7.6 | „Hoher Kontrast“ setting | R-P1-06, R-SET-04, H2 | 3 | **On arrival** (S9-29): after the H2 design and its accessibility review (TD-69) |
| M7.7d | *(debt, new in v11)* The step-7 row of `TECH_DEBT_v8.md` §5 that is no part of a package: the role-change audit trail (TD-43), stale permissions of an open tab (#488), an entry under a detached profile (TD-103) 2; contract tests and the deferred invariant parts of step 7 (API-05 for reports and counter-statements, TEN-06, EXP-05) 1.5 | TECH_DEBT_v8 §5, §9.3 | 3.5 | Sprint 09 (S9-21, S9-22) |
| | **Sum** | | **40.5** (packages 37 + debt 3.5) | 37.5 in sprint 09; 3 on arrival |

**Re-estimate (v11):** +5 for the documents and frames the milestone needs before its first task (M7.0 — no screen of M7 has a UX copy key, a Handoff description or a Figma frame), +3.5 for the step-7 debt. The duties of the step-7 row that belong to moderation itself (a policy of its own for `moderation:review`, `Restricted` on the workspace views and on S53, the identity matches, the 409 that reveals a restricted entry, reinstate, the moderation records of a deleted account, the file store in the backup) are part of M7.1 – M7.3, not extra points.
**Order inside M7:** SPEC_v3 first; then one server line — reports and the state machine, the moderator's actions with the log and the visibility rules, counter-statements, uploads — with the screens following in parallel windows; the small P1 items beside the line.
**Exit criteria:** journey J6 (report → restrict → counter-statement → both visible) passes; MOD-01 – MOD-06, TEN-07, SEC-04, SEC-05, ARC-04 active.

### Beyond M7 (P2, not estimated)

Rating models, tender-text generator, market overview, import, further use cases and standards (PRD §9 P2). The architecture keeps them possible (`ARCHITECTURE §15`); they get a roadmap entry only after the pilot.

---

## 5. Risks and dependencies

| # | Dependency or risk | Affects | Owner | Mitigation |
|---|---|---|---|---|
| D1 | **Priorities, rationales and plain-language titles** per criterion (O-1, K-1) — *still open (2026-12-16); blocks M2.3, the activation of 2026.1, the removal of the legacy filter (milestone "Legacy removal (2026.1)": #52, #158) and, with O-S6-8, the pilot gate. The accessibility expert has the Excel file since 2026-12-02 (one sheet per need: criteria, deviations, O-14, O-16). One catalog-default level with a rationale per criterion is enough to activate* | M2.3, G-P | Project team | Ask for level and rationale first; S9-26 and S9-27 (formerly S8-30, S8-31) are ready for the day they arrive (prompt 5 of the sprint's task prompts) |
| D2 | ~~**Dark mode in Figma and accessibility review** (O-S5)~~ | GP.4 | Philipp | **Resolved** in sprint 07 (S7-19, O-S7-13; #240); the tester confirms the dark scheme in the pass (TD-49) |
| D3 | **Legal review** (O-4): consent texts, purge timing, deletion rules, vendor authenticity | G-R; possibly M6.3/M6.4 if requirements change | Legal review | ⚖️ texts as placeholders; purge timing configurable; a change may require SPEC_v3 before M6 is finished |
| D4 | **Legal page content** (imprint, privacy, accessibility statement) | GP.3 | WERTE.IT | Placeholder check in the production build |
| D5 | **Criteria-suggestion channel** (O-6) | G-R | Project team | Configurable placeholder; build check |
| D6 | **Provisional texts** for priority terms (O-14) and rating levels (O-16) | G-P | Project team | Texts live only in the UX copy / catalog data and can change without code |
| D7 | ~~**Platform upgrade** (.NET 10, Angular 22, zoneless)~~ | M0 | Philipp | **Resolved** in sprint 01 |
| D8 | **Lettermint** sending domain (SPF/DKIM) and project per environment | M3 on staging, GP.1 | Philipp | Mailpit for development and E2E |
| D9 | **Single developer** (bus factor, handover after WERTE.IT) | all | Philipp | `CLAUDE.md`, `TECH_DEBT_v*.md`, `TECHNICAL.md` (GP.6), invariant-tagged tests, decisions in ARCHITECTURE §16; handover platform O-7 open |
| D10 | ~~**Size of M6**~~ | M6 | Philipp | **Resolved** in sprint 08: M6 landed in two sprints (96.5 points) |
| D11 | **Debt riding with migration steps** is larger than v1 assumed (M1: +11 points; M2: +10 points) | M1, M2, M3 | Philipp | Counted per milestone as *(debt)* rows, estimated at the milestone's first sprint planning; 15–20 % of each sprint for general debt; register reviewed at the end of every sprint (process step 14) |
| D12 | ~~**Scope of the module move** in M1.1~~ | M1.1 | Philipp | **Resolved:** O-S2-1 (skeleton plus Platform; legacy projects stay until their step), ADR-014 (one `DbContext` and migration history per module), ARCHITECTURE_v15 |
| D13 | ~~**UX copy gaps** (#181)~~ | M2.6 | Philipp | **Resolved:** UX copy v17 ff. with the owner's approval (S4-02) |
| D14 | ~~**AutoMapper replacement** (#31)~~ | M1.1d | Philipp | **Resolved:** ADR-015 (hand-written maps), S3-07 |
| D15 | **No active catalog release outside the tests** until 2026.1 has priorities (O-S3-5 Q2 (iii)); dev, E2E and staging answer 404 on `/api/v1/catalog/*` (#241) | M2.5 – M2.7, staging demos | Philipp | Test release `T.1` in E2E (and development); legacy filter stays reachable until 2026.1 is active (O-S4-3) |
| D16 | ~~**CI reliability** (#203)~~ | every sprint | Philipp | **Resolved:** Playwright container image (S4-01, S4-01b); runner failures outside the workflow remain a watch item (TD-52) |
| D17 | ~~**Staging lags far behind `main`**~~ | GP.1 | Philipp | **Resolved** in sprint 07: staging runs `main` from CI on a reset database, the 15 points of #236 verified (S7-09, S7-10). Leftovers: TD-110 (#517), and staging has no active catalog release until 2026.1 (D1) |
| D18 | ~~**M3 replaces the authentication** of the whole application in one step (JWT → cookie session)~~ | M3 | Philipp | **Resolved** in sprint 05: server first, then client; legacy auth removed (S5-10) |
| D19 | ~~**The users are still legacy** (TD-72)~~ | M5 | Philipp | **Resolved** in sprint 06 (S6-10a, S6-10b; #387) |
| D20 | **Local E2E unreliable** for lack of disk space on the development machine's root partition (TD-74), and since sprint 08 **E2E runs that hang** until the test timeout inside `tabTo` on mobile and WebKit projects (#584: three red runs on `main`, cause not named) | every sprint | Philipp | Free disk space; one local E2E stack at a time; S9-02 early in sprint 09 |
| D21 | **Owner decisions and owner documents pile up:** the open decisions of TECH_DEBT_v8 §6 (16 new in sprint 08), UX copy keys and wordings (TD-79), Figma frames (TD-80) — and M7 adds screens that have neither key nor frame | sprint 09: the tasks that wait for a choice or a key (#586, #588, #579, TD-115, #562, #526, #543, #577), all of M7 | Philipp | One decision round at the sprint start (O-S9-1 – O-S9-11, each with a proposal); S9-11 proposes the M7 keys in one batch for the owner's approval; tasks stop and ask for missing keys with a proposal |
| D22 | ~~**M6 must land all three write paths through one factory**~~ | M6, G-R | Philipp | **Resolved** in sprint 08: Flows B, D and E go through `PublishedEntryFactory`; ARC-07 counts the callers; J2, J3, J7 green |
| D23 | **The gates depend on people outside the sprint** (tester, WERTE.IT, BIT inklusiv, project team, the team's lawyer) | G-P, G-R | Philipp, project team | S7-18, S9-25 – S9-29 start on arrival; the gate criteria are checked one by one at each sprint review; sprint 09 builds what needs no outsider (M7) instead of waiting |
| D24 | **⚖️ texts of Flows D and E are placeholders** (consent texts and their versions, purge timing) until the legal review O-4; a public directory before the review is not intended | M6.3, M6.4, M7.1, M7.2, G-R | Legal review | Implement as written, consent-text version stored with every consent, purge timing 🔧; staging only until G-R |
| D25 | **`main` is unprotected and staging is stale** (new in v11): the ruleset of `main` requires no status check (TD-118) — two pull requests were merged red in sprint 08, `main` stayed red for two days and an axe `critical` violation reached it; staging runs `main` of 2026-12-02 (TD-119), so no sprint-08 feature has been seen there | every Definition of done; the sprint review; the pilot | Philipp | Before sprint 09 starts: restore the required checks (every stage check; strict up-to-date branches are the owner's choice — without them, a red `main` is fixed or reverted the same day), deploy `main` to staging and do the sprint-08 review there; both are checked at every close-out (TECH_DEBT_v8 §9.5) |
| D26 | **M7 starts without its documents** (new in v11): SPEC_v2 only outlines FA-18; no screen of M7 has a UX copy key, a Handoff description or a Figma frame; the moderation policy (who may report, what a restriction hides, who is told) is not decided | M7 | Philipp | S9-11 first and attended, with the strongest model: SPEC_v3, the keys and the Handoff descriptions in one approved batch before any M7 code; the estimate is checked against SPEC_v3 |
| D27 | **M7 before G-R changes the fixed order** (new in v11, O-S9-1), and uploads need a second origin and a file store on every environment | M7.3, G-R | Philipp | The order is the owner's decision; M7.3 is last in the server line and the first package to move to sprint 10; the upload origin and the store are decided before S9-18 (O-S9-9) |

---

## 6. Capacity and forecasting

- The points are **relative**. They become a time forecast only once a velocity is known: after the first two or three sprints of M0/M1, divide the completed points by the sprints used and project the remaining sums of the overview table. Record the velocity in the sprint notes (step 11), not in this roadmap.
- As a solo project with ongoing documentation and coordination work, plan sprints with a buffer for unplanned work (e.g. review findings, upgrade issues) rather than filling them completely.
- Re-estimate a milestone at the start of its sprint planning; update this roadmap only when a sum changes by more than about 20 % or the order changes.

### Measured so far

| Sprint | Planned (P0 + stretch) | Done (roadmap points) | Debt and other unplanned work | Notes |
|---|---:|---:|---|---|
| 01 | 28 + 4 | **34** (M0 28, M1.2 3, M1.7 1, M1.8 2) | ≈ 3 points (dependency, documentation and key PRs of the register review) | Development days used were not recorded |
| 02 | 28.5 + 3.5 | **32** (M1 28 incl. its debt rows, general debt 4.5) | small follow-ups #140 – #142 | All 23 tasks incl. stretch in **about 4 development days** (owner, 2026-11-05) → ≈ 8 points per day |
| 03 | 42.5 + 5.5 (after O-S3-5) | **48** (M1 10, M2 29.5, general debt 8.5) | — | All 28 protocols incl. stretch in **about 3 development days** (owner, 2026-11-10) → ≈ 16 points per day |
| 04 | 50 + 6.5 (incl. S4-29) | **≈ 57** (M2 43.5, M3.4 2, general debt ≈ 11) | splits S4-15, S4-18, S4-20, S4-21; S4-14b, S4-30 | All tasks incl. stretch in **about 3 development days** (owner, 2026-11-13) → ≈ 19 points per day |
| 05 | 68.5 + 10 | **78.5** (M3 65, M4 8, M2 follow-ups 2, general debt 3.5) | splits S5-12, S5-13, S5-16, S5-17, S5-20, S5-21, S5-25, S5-28; 40 protocols | All tasks incl. stretch in **about 5 development days** (commits on five calendar days, 2026-11-13 – 2026-11-17; owner to confirm) → ≈ 16 points per day |
| 06 | 60 + 6 | **≈ 64.5** (M5 47, G-P 10, general debt 6, extras ≈ 1.5: #434, the dev-stack mail fix #430, the J2 race #431) | splits S6-10, S6-12, S6-19, S6-20, S6-21, S6-22; 36 protocols; 3 M5 points not done (#414, #420, #429) | All tasks incl. stretch in **about 5 development days** (commits on 2026-11-18 – 20, 23, 24; estimate from the git history, owner to confirm) → ≈ 13 points per day |
| 07 | 58.5 + 8 | **62** (M5 3, G-P 17, M6 38, general debt 4) | splits S7-10, S7-11 (part b open, 0.5), S7-27, S7-28; 32 protocols; S7-18 (4) floats and is not counted; S7-30 and S7-31 (on arrival, not counted) moved to sprint 08 | All tasks incl. stretch in **about 5 development days** (commits on 2026-11-26, 11-30, 12-02, 12-03, 12-04; estimate from the git history, owner to confirm) → ≈ 12 points per day |
| 08 | 66 + 3 | **65** (M6 58.5, G-P 3.5, general debt 3) | 35 protocols, nine tasks split into a/b; S8-06 (1) waited for the bucket; the stretch S8-28, S8-29 and the tasks on arrival S8-30, S8-31 did not start; S7-18 floats | Every started task done in **about 7 development days** (commits on 2026-12-07 – 12-10 and 12-14 – 12-16, a few on 12-04 and 12-11; estimate from the git history, owner to confirm) → ≈ 9 points per day. Two pull requests merged with a red stage 6 (TD-118) |
| 09 | 51.5 | | | Plan: `docs/sprints/sprint_09/SPRINT_09.md` (capacity assumption ~68; S7-18 and S9-25 – S9-29 on arrival, not counted) |

**Forecast (eight sprints, not a commitment):** the points per development day fell from ≈ 19 (sprint 04) over ≈ 16, ≈ 13 and ≈ 12 to **≈ 9** (sprint 08): the tasks became rule-laden, most were split, and every pull request waits for a long pipeline. Sprints 05 – 08 each delivered 62 – 79 points. The forecast counts sprints of 55 – 70 delivered points:

| Target | Open points after sprint 08 | Done after sprint … |
|---|---:|---|
| **Pilot candidate** (gate G-P) | 14.5 (9.5 planned in sprint 09; 1 on arrival: S9-25; 4 floating: S7-18) | Development: **sprint 09**. The gate itself opens when `main` is protected and staging is current (owner), the tester has passed, the backup is rehearsed on staging, the legal texts and the BIT inklusiv permission are in and — if O-S6-8 is kept — 2026.1 is active |
| **Release candidate** (gate G-R) | 29 (G-P 14.5, M6 0.5, M2.3 5, G-R 9) | **Sprint 09** for everything that needs no outsider (13 points). The rest (16 points: S7-18, S9-25, S9-26 with M2.3, S9-27, S9-28, the statement and the first production deployment) runs when its input arrives — inside sprint 09 if early, otherwise in a short **sprint 10** |
| **Everything incl. P1** (M7) | 69.5 (29 + M7 40.5) | **Sprint 09** if the owner accepts O-S9-1 and the line holds (51.5 points committed, 76 % of the assumed capacity); „Hoher Kontrast“ (3) when H2 is designed. A **sprint 10** is likely all the same — not for new features, but for what arrives late (legal review, priorities, tester's findings, H2), for pilot feedback and for M7.3 if it moves |

The gates wait for inputs that no velocity can replace: for G-P the tester's pass (A11Y-07), the backup's bucket and alert address, the legal page content, the BIT inklusiv permission and — if O-S6-8 is accepted — O-1/K-1 for release 2026.1; for G-R in addition the bundled legal review O-4, the O-6 channel and the production environment. Revisit after sprint 09.

---

## 7. Coverage check

All P0 requirements of `SPEC_v2.md` are assigned to a work package above (checked by script against the requirement tables of SPEC_v2). Split across two packages: R-AUTH-05, R-AUTH-07, R-SET-03 and R-ADM-04 (base part and completion part, stated in the package) and R-ADM-01 (CLI in M2.2, release content in M2.3). The P1 requirements R-SET-04, R-VEN-08 and R-P1-01 – R-P1-06 are in M7. In v11 R-DIR-02's „Mit Konformitätsbericht“ is named in M7.3 (O-33, decided 2026-12-16).

---

## 8. Changes

| Version | Date | Change |
|---|---|---|
| v1 | 2026-10-19 | First version, from SPEC_v2 and ARCHITECTURE_v12 |
| v2 | 2026-10-29 | After sprint 01: M0 done; M1.2, M1.7, M1.8 done ahead; M1 re-estimated 33 → 44 with its debt rows (*(debt)*, TECH_DEBT_v1 §9.2) and a status column; debt riding with M2 listed; D7 resolved, D11, D12 added; measured velocity and tentative forecast in §6; references to ARCHITECTURE_v14, TESTING_v15, SPEC v2.1, CLAUDE.md |
| v3 | 2026-11-05 | After sprint 02: M1.1, M1.3, M1.4, M1.6 and their debt done (34 of 44 points); M1 rest and the start of M2 planned for sprint 03; M2 re-estimated 69 → 79 with *(debt)* rows (TECH_DEBT_v2 §9.2) and a "Planned" column; P0 total 363 → 373; D12 resolved, D13 (UX copy session), D14 (AutoMapper ADR) added; measured velocity of sprint 02 (≈ 8 points per development day) and a new forecast; references to ARCHITECTURE_v15, TESTING_v23, TECH_DEBT_v2 |
| v3.1 | 2026-11-06 | Owner decision O-S3-5 (sprint 03, S3-11): no copy of the existing criteria into the catalog (option C); M2.1 13 → 11, M2 79 → 77; the M2.3 texts (S3-27) are P0 in sprint 03 |
| v4 | 2026-11-10 | After sprint 03: M1 done; M2.1, M2.2, M2.4, M2.4d (#153, #176), M2.8 footer part, the texts of M2.3 and #115 done (29.5 of 78); M2.4d +1 point for API-06; M2.3 priorities marked blocked on O-1/K-1; the rest of M2 planned for sprint 04; overview totals corrected (v3.1 had not carried M2 77 into the P0 total); D1 and D13 updated, D14 resolved, D15 (no active release outside the tests) and D16 (CI reliability) added; sprint-03 velocity (≈ 16 per day) and a forecast per gate; references to SPEC v2.6, ARCHITECTURE_v27, TESTING_v39, TECH_DEBT_v3 |
| v5 | 2026-11-13 | After sprint 04: M2 done except the 2026.1 priorities (73 of 78; status, exit check and follow-ups #279, #299, #310, #278/#281/#282 noted); M3.4 done ahead (S4-25); M3 re-estimated 59 → 67 with *(debt)* rows (TECH_DEBT_v4) and planned in full for sprint 05; P0 total 372 → 380; D13 and D16 resolved, D17 (staging) and D18 (authentication replaced in one step) added; sprint-04 velocity (≈ 19 per day) and a new forecast per gate; references to the highest ARCHITECTURE, TESTING and TECH_DEBT_v4 |
| v6 | 2026-11-17 | After sprint 05: M3 done (67), M4 done as stretch (8); M5 re-estimated 40 → 50 with *(debt)* rows M5.0d (users into IdentityAccess, TD-72), M5.4d, M5.6d, M5.7d, M5.8d (TECH_DEBT_v5 §5) and a "Planned" column (all in sprint 06); G-P 21 → 25 with GP.d, its parts without outside input planned in sprint 06; P0 total 380 → 394, 220 done; D1, D2, D17 updated, D18 resolved, D19 (users still legacy) and D20 (local E2E, `main` red) added; proposal O-S6-8 (2026.1 active as a G-P criterion); sprint-05 velocity (≈ 16 per day) and a new forecast per gate (pilot after sprint 07); references to ARCHITECTURE_v80, TESTING_v88, TECH_DEBT_v5 |
| v7 | 2026-11-24 | After sprint 06: M5 done except 3 points (#414, #420, #429 → sprint 07); GP.2, GP.3, GP.6 and half of GP.d done; G-P re-estimated 25 → 31.5 with GP.2d (backup gaps, TD-92) and GP.e (workspace correctness O-30/O-31, #450, TD-63, #454, TD-47, TD-69) and a "Planned" column; M6 re-estimated 86 → 96 with *(debt)* rows M6.0d, M6.3d, M6.5d, M6.6d, M6.9d (TECH_DEBT_v6 §5) and planned across sprints 07 and 08; P0 total 394 → 410.5, 277 done; D1, D2, D17, D20 updated, D19 resolved, D21 (owner decisions) and D22 (M6 write paths) added; sprint-06 velocity (≈ 13 per day) and a new forecast per gate (pilot development part after sprint 07, release candidate after sprint 08 – 09); references to ARCHITECTURE_v107, TESTING_v114, TECH_DEBT_v6, TECHNICAL.md |
| v8 | 2026-12-02 | M5 done: #414 (S7-05), #429 (S7-06), #420 (S7-07) built in sprint 07; the M5 rows, the overview row, the dependency line and the M5 status updated; nothing else changed (totals and forecast follow with the sprint-07 close-out) |
| v9 | 2026-12-03 | Owner decision O-S7-14 (`docs/sprints/sprint_07/S7-18_deferral.md`): S7-18, the fixes after the tester's pass (GP.5, 4 points), is bound to no sprint — it runs when the findings arrive, is carried at each close-out until then and remains a condition of the G-P gate; GP.4 marked done (S7-19, O-S7-13), because the same paragraph named it; the GP.5 row, "What no sprint can finish alone", the G-P line of the overview and of the forecast updated; nothing else changed |
| v10 | 2026-12-04 | After sprint 07: G-P 27 of 35.5 done (GP.1, GP.4, GP.d, GP.e and the tester's guide done; GP.2d 1 of 1.5); new row GP.f (+4: #467, #468, #502, #484, #487, TD-66, TD-108, TD-110), S7-18 floating; M6 38 of 96.5 done (M6.0d, M6.1, M6.5, M6.5d, M6.6), M6.9 5 → 3, new row M6.10d (+2.5: #506, TD-106, TD-109, #482), the rest of M6 planned in full for sprint 08 with a new order paragraph; S7-30 and S7-31 moved to sprint 08 as S8-30 and S8-31 (on arrival); P0 total 410.5 → 415, 335 done; D1 updated, D2 and D17 resolved, D20 – D22 updated, D23 (the gate depends only on outside input) and D24 (⚖️ placeholders of Flows D and E) added; sprint-07 velocity (≈ 12 per day) and a new forecast per gate (pilot: no further sprint needed; release candidate after sprint 09; everything incl. P1 after sprint 10); references to ARCHITECTURE_v129, TESTING_v136, the final TECH_DEBT_v7 and `docs/codebase/` |
| v11 | 2026-12-16 | After sprint 08: M6 done (96.5; all rows done, new row M6.11d +0.5 for #579, in sprint 09); G-P 30.5 of 45 done (GP.f 3.5 of 4), new row GP.g (+9.5: TD-120, #584, TD-132, #589, #585 – #588, TD-115, #562, #590, #528, TD-117, #591, TD-116, #526, #543, TD-122, TD-83, #577, the guide for M6), two conditions added to the gate paragraph (TD-118, TD-119); G-R 8 → 9 with a "Planned" column and the row GR.d; M7 32 → 40.5 with a "Planned" column, the rows M7.0 (SPEC_v3, keys, Handoff, Figma frames) and M7.7d (step-7 debt), order and exit paragraphs; **proposal O-S9-1: M7 in sprint 09, before G-R**; S8-06, S8-28, S8-29, S8-30, S8-31 carried as S9-25, S9-10, S9-24, S9-26, S9-27; P0 total 415 → 426, 397 done; total incl. P1 447 → 466.5; D1, D20, D21, D23, D24 updated, D10 and D22 resolved, D25 (`main` unprotected, staging stale), D26 (M7 without its documents) and D27 (order change, upload origin) added; sprint-08 velocity (≈ 9 per day) and a new forecast per gate (everything that needs no outsider after sprint 09; a short sprint 10 likely for late input); references to ARCHITECTURE_v149, TESTING_v168, TECH_DEBT_v8 |
