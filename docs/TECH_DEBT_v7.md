# ProcureAccess — Tech-debt register

> **Status:** v7 (2026-12-04) — output of Phase 4, step 14 ("Manage tech debt continuously") of `ai_development_process.md`, at the end of sprint 07, made with the skill `Engineering/tech-debt` (inventory → categorise → score → plan). It replaces the interim v7 of 2026-12-02, which S7-07 created and S7-12, S7-13, S7-18, S7-19 and S7-24 marked in place (that text is in the git history); every mark of the interim version is carried into the rows below. Follows `TECH_DEBT_v6.md`.
> **Sources:**
> - open and closed GitHub issues, pull requests and milestones (2026-12-04);
> - the open points and won't-fix findings of the 31 protocols `docs/sprints/sprint_07/S7-*.md` (S7-01 – S7-29; S7-04 has none, it is not done), `SPRINT_07.md`, `ROADMAP_v9.md`, ARCHITECTURE §16.5 (O-25 – O-33);
> - a scan of the code on `main` at 39edb31f: TODOs, `DateTime.UtcNow`, suppressed warnings, `eslint-disable`, `LEGACY_EXCEPTIONS`, `LiveAnnouncer`, browser storage, document versions named in code, the axe suppression list, file sizes, the size of `CLAUDE.md` and `CODEBASE_v1.md`;
> - `dotnet list package --vulnerable --include-transitive` (none) and `--outdated` on SDK 10.0.404;
> - `npm audit` on both lock files (0 findings, also with dev dependencies);
> - Dependabot and CodeQL alerts (none open), the CI, CodeQL, deploy and release-check runs on `main` since 2026-11-24, the open pull requests and the ruleset of `main`;
> - free disk space of the development machine.
>
> **Next review:** end of sprint 08 → `TECH_DEBT_v8.md` (which deletes `TECH_DEBT_v6.md`).

---

## 1. Summary

- **Sprint 07 cleared the v6 sprint plan (§9.1 of v6) except the documentation session.** 18 issues were closed in the sprint, all of them register items or carried defects: #451, #452, #436 (E2E causes), #453, #456, #437 (quick wins), #414, #429, #420 (M5), #449, #447, #448, #236 (deployment), #450, #454, #240, #238, #170.
  - **Milestone M5 is closed.** R-PRJ-04 is met in the UI and PRV-07's workspace part is complete.
  - **Rows closed against v6: 30 of 60** (§4). Four more are partly done: TD-29, TD-49, TD-69, TD-92.
  - About **27 of the 58.5 committed points** went to items this register named (S7-01 – S7-03, S7-05 – S7-17, S7-19, S7-20, S7-24). **S7-04** (documentation session, 1.5) is not done and carries to sprint 08 with TD-100 and TD-101. S7-18 (4) floats until the tester's pass (O-S7-14).
- **The top risks of v6 are gone.**
  - Staging runs `main` from CI on a reset database, with every point of the #236 checklist verified (S7-10).
  - The ports are on loopback, compose passes the public addresses, and the health route works.
  - Lock and copy are atomic, and an archived copy is refused on the server (TD-86, TD-87).
  - The causes of every E2E failure on `main` in v6 are named and fixed (S7-01). The dark theme is released (GP.4), and criterion splits are storable.
- **`main` is green, and both failed CI runs since 2026-11-24 have a named cause.** 45 of 48 CI runs passed. Runs 47098820945 and 47107489543 failed while building the client image: `npm ci` hit `EIDLETIMEOUT` on `registry.npmjs.org`. That is an outside cause, so it is a watch item now (§9.4). One run was cancelled. No run on `main` failed in a test. The two runs stuck in `queued` since 2026-11-11 (TD-52) are gone.
- **What blocks the pilot now is outside the code.**
  - **The tester's pass** (TD-49): the guide is done; the pass and its fixes (S7-18) are not.
  - **The backup's staging rehearsal** (#455 part b): it needs a bucket, a data processing agreement and the alert address.
  - **The legal texts and the O-6 channel** (TD-29), and the BIT inklusiv permission (TD-53).
  - **The disk of the development machine** (TD-74, ↑). It fell to 443 MB free during the sprint. Today 2.5 GB are free (92 %). S7-28b had to run its E2E against a hand-made private preview.
- **The axe suppression list is no longer empty.** S7-19 suppressed one finding centrally: the session warning's text scrolls at 400 % zoom and cannot be reached by keyboard (#502). TESTING §12.4 requires the list to be empty before G-P.
- **The documentation has reached its limits (TD-101 ↑):**
  - `CLAUDE.md` has **39 999 of 40 000 characters**, so the next rule only fits after something is moved out;
  - `CODEBASE_v1.md` has **485 176 characters**, up 110 000 in one sprint.

  The split is decided (O-S7-12). It is the first debt task of sprint 08.
- **50 rows are open and scored** (§3):
  - 30 carried from v6;
  - 12 for the 13 issues created during the sprint (#467 – #469, #479 – #482, #484, #487, #488, #498, #502, #506);
  - 8 for other new items from the protocols (**TD-103 – TD-110**); three of them got an issue with this review (#515 – #517, §8).
- **Nothing breaks a product rule (CLAUDE §8).** The directory core enforces its own rules: factory-only construction, immutable versions, redaction with sentinel tests, and the two-signal contract tests. More than 30 invariant parts were made `active` (§4).
- **No known vulnerability:**
  - NuGet has none.
  - `npm audit` finds 0 in both packages.
  - CodeQL and Dependabot have no open alert. Alerts 16 and 17 (`cross-spawn`) were fixed on 2026-12-03 by #490 and #491.
  - The only open Dependabot PR is #493. It moves the Directory module's Npgsql from 10.0.3 to 10.0.4, the version of every other module (S7-22 P10).
- **Owner decisions:** the 15 sprint decisions (O-S7-1 – O-S7-15) and the task decisions of the protocols were taken. ARCHITECTURE §16.5 gained one open question, O-33 („Mit Konformitätsbericht“). It has to be decided before S40's filter is complete. §6 lists 35 open decisions. 13 of them are new; most are small wording, design or monitoring choices.

## 2. Method

The method is unchanged from v1 §2.

**Categories:**
- Code
- Architecture
- Test
- Dependency
- Security/Privacy
- Accessibility
- CI/Ops
- Documentation

**Scores** (1 = low, 5 = high):

| Score | Means |
|---|---|
| *Impact* | How much it hurts users, product rules or development speed today |
| *Risk* | Security, legal, data or handover risk if it stays |
| *Effort* | 1 ≈ under an hour, 3 ≈ one session, 5 ≈ several sessions or a migration step |

**Priority = (Impact + Risk) × (6 − Effort)**, from 2 to 50.

| Priority | Then |
|---|---|
| above 25 | Fix in the next sprint |
| 15–25 | Schedule with the named step |
| below 15 | Fix when the code is touched anyway |

The formula ranks large work low. An item that blocks a gate (G-P, G-R) is marked so in its row, whatever its number.

**When:**
- *now*: sprint 08.
- *a milestone* (`ROADMAP`: G-P pilot, G-R public release, M6, M7) or *a migration step* (`ARCHITECTURE §12`).
- *legacy removal*: when 2026.1 is activated and the legacy filter goes (needs O-1).
- *touch*: when the code changes anyway.
- *watch*: act only on a trigger (§9.4).

Items re-scored against v6 are marked ↑ or ↓. Rows new in v7 are marked *(new)*.

## 3. Register (open items)

### 3.1 Defects and gaps users can see

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| *(new)* #502 | The session warning's `mat-dialog-content` scrolls at 400 % zoom (320 px) but holds no focusable element, so keyboard users cannot read the rest of it (axe `scrollable-region-focusable`, serious, WCAG 2.1.1). The finding is **suppressed centrally** in `e2e/support/axe-suppressions.ts`; it failed in all five browser projects in run 47159819047. The fix is a design choice: focusable content, or one scroll for the whole panel (S7-19 P3). | Accessibility | 2 | 2 | 2 | 16 | **G-P gate:** the suppression list must be empty (TESTING §12.4); owner chooses the fix |
| *(new)* #467 | While S80 already shows in place, a second 5xx after a click changes nothing: the router drops `navigate(['error'])` as the same address, so there is no title, focus or announcement (R-SHL-04, R-SHL-08, A11Y-03). Candidate fix: the error interceptor calls `PageTitleStrategy.changePageInPlace('pageTitle.server')` (S7-01 P1). | Accessibility | 2 | 2 | 2 | 16 | now (small) |
| *(new)* #468 | Under reduced motion, `html.motion-reduced * { transition-duration: 0.01ms }` makes a switch of the appearance ripple down the DOM for several frames: inherited colours change element by element (Handoff §1.7). This was the product half of #452 (a). The E2E wait is fixed; the behaviour needs a design decision. Options: suspend transitions while `AppearanceService` switches, or narrow the rule (S7-01 P2). | Accessibility | 1 | 2 | 2 | 12 | owner design; before G-P |
| #52 | The legacy `/filters` stepper has unnamed tabs. No test checks it any more (O-S4-21). | Accessibility | 2 | 2 | 2 | 16 | legacy removal |
| TD-66 | Switching the organisation outside S21 is not announced. The button's name changes and keeps the focus. Needs a UX key such as „Organisation gewechselt: {{name}}“ (S5-18 P3). S7-18 OP1: it needs only the key, so it could leave S7-18 and be built on its own. | Accessibility | 2 | 1 | 2 | 12 | once the owner gives the key (TD-79) |
| TD-41 | The loading bar announces `common.loading` each time loading starts: on S10 for each option change, and after a sign-in through the overlay right after `shell.session.restored`. Same class: an announcement right after a route change (`candidate.removed`, `projects.created`) is followed at once by the page title (S6-22a P4), and S6-01's limit switch shows two `alertdialog`s for about 75 ms (S6-01 P3). | Accessibility | 2 | 1 | 2 | 12 | in the tester's pass (TD-49); the fixes in S7-18, bound to no sprint, before G-P (O-S7-14) |
| *(new)* #487 | When another account takes over the tab (TD-63, done in S7-12), nothing tells the user why the page changed. Needs a UX key and the owner's wording (S7-12 open point 3, R7). | Accessibility | 1 | 1 | 1 | 10 | once the owner gives the key (TD-79); G-P |
| TD-69 ↓ | „Hoher Kontrast“ on S60 and its colours still wait for H2 (R-SET-04); the API refuses `contrast: "high"`. **Done in S7-16 (O-S7-9):** `.contrast-more` and the legacy high-contrast mixins are gone, so a system that asks for more contrast now sees the reviewed standard theme. `.contrast-more` stays only as the hook for H2 (S7-16 P5). | Accessibility | 1 | 1 | 3 | 6 | design H2 (owner); not a G-P blocker any more |
| TD-81 | Leaving or deleting an organisation as its sole member is not possible (409 `last-owner`), and users cannot change their address. ARCHITECTURE O-25 and O-26 (S5-16a P4, S5-28a P5). | Code | 2 | 1 | 3 | 9 | when users need it (owner) |
| *(new)* #482 | Two saved lists of one organisation can have the same name, and S31's select and S32's list dialog cannot tell them apart. Proposal: show the release or the date next to the name (S7-07 R6, open point 2). | Accessibility | 1 | 1 | 2 | 8 | M6; owner (UX copy) |
| TD-90 | Deleting a saved list on S14 after someone changed it meanwhile shows the general error. The UX copy has no text for "deleted although changed" (ARCHITECTURE O-29; S6-21a P2, S6-21b P1). | Code | 1 | 1 | 2 | 8 | owner design (O-29) |
| #377 | A saved list shows its H1 above „Auswahl ändern“ and „Freigabelink erstellen“ on every width. Owner question: should it take S11's title row? (S5-32 P1). | Code | 1 | 1 | 2 | 8 | after the owner decides |

### 3.2 Security, privacy and operations readiness

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| TD-92 (#455) | **Backup, part b.** Done in S7-11a (PR #485): a check against empty or shrunken dumps, a catch-up retry, the `watch` alert service, and the off-host copy by S3 PUT.<br>**Open, all with the owner (S7-11 OP1):**<br>- create the EU bucket (14-day lifecycle, write-only key) and sign the data processing agreement;<br>- set `OFFSITE_S3_*` and `ALERT_EMAIL_TO` **before** deploying. Until then `watch` restart-loops and every nightly run exits 3 (R2);<br>- deploy, send a test mail, run one `offsite.sh` by hand, check that the dump in `BACKUP_DIR` survives the deployment;<br>- the restore on staging with `CONCURRENCY_ETAG_EPOCH`=2 and the 409 (API-04).<br>Accepted gap: a host that is down alerts nobody (O-S7-7, OP3). | CI/Ops | 2 | 4 | 2 | 24 | **G-P gate (GP.2d):** S7-11b, now |
| *(new)* #481 | Since S7-09 the API refuses to start outside Development/E2E while `Email:From` holds its built-in default `noreply@procureaccess.tech`. If production really sends from that address, the default must become a placeholder (e.g. `noreply@procureaccess.invalid`). With it, the release check should refuse the default and example sender domains (`PRODUCTION_EMAIL_FROM`; S7-09 OP2, S7-10 OP5, S7-14 P2). | CI/Ops | 1 | 3 | 1 | 20 | before the first production deployment (G-R); owner names the sender |
| TD-29 ↓ | **Placeholders before a release.** The release pipeline is built (S7-14, `release-check.yml`); its first run failed as intended, with five reasons.<br>**Open:**<br>- the legal texts from WERTE.IT (S6-28 P1);<br>- the O-6 channel (`mailto:kriterium-vorschlagen@example.invalid`);<br>- the repository variable `PRODUCTION_URL` (S7-14 P1: (a) built, owner to confirm);<br>- the check does not require green CI on the commit (P4);<br>- staging's or a loopback address passes as production (P3);<br>- the dark-theme release and the footer targets O-23 and O-24 have no automatic check (P5);<br>- there is no production deploy workflow (S7-10 OP6). | CI/Ops | 1 | 3 | 2 | 16 | content before G-P; the checks with the production workflow (G-R) |
| *(new)* TD-106 (#516) | **Cache age of the public directory.** The public search, product page and entry answers carry `max-age=3600`. A withdrawal, or a content purge after a withdrawn consent (PRV-10), can therefore reach an anonymous reader or a shared cache up to an hour late, and so can the day an entry turns stale (S7-25 P2, S7-27a P4). The comparison itself is never cached. | Privacy | 1 | 3 | 2 | 16 | with the first withdrawal path (Flow B S36 / Flow D, sprint 08); owner: the age, or a purge on withdrawal |
| *(new)* #469 | Since S7-09 the public `/health/ready` has no limit per caller. The API runs at most 🔧 2 readiness checks at a time for everyone, so a frequent caller makes a monitor see 429. Options: (a) nginx `limit_req` per address (a new 🔧 value); (b) the outside monitor asks only `/health/live`; (c) leave it (S7-09 OP1, R6; S7-11 OP5). | Security | 1 | 2 | 1 | 15 | owner, with the monitoring decision; G-P |
| *(new)* TD-107 | The public directory search has no rate limit; SPEC §7.3 lists none (S7-25 P3, R3). Each request runs trigram matching. | Security | 1 | 2 | 1 | 15 | owner; if the pilot shows load |
| *(new)* TD-110 (#517) | **Staging leftovers of S7-10:**<br>- checklist point (14): the owner was to confirm a second, much larger dump after 2026-12-03 02:00 UTC (C6), which is not recorded;<br>- point (15): the automatic proof that no proxy compresses `/api/` waits for the first active release;<br>- staging has no active catalog release, so the catalog answers 404 there (S7-17);<br>- not checked on the server: Dokploy's *Requests* setting, Lettermint open tracking, the backup container's `healthy` state, the platform role (OP10);<br>- *(S7-23 P7)* on a server whose application user may not create extensions, an administrator runs `CREATE EXTENSION pg_trgm;` once (`TECHNICAL.md` §4.3). | CI/Ops | 1 | 2 | 1 | 15 | with S7-11b at the server |
| TD-62 | Personal data the export does not cover:<br>- lists of an organisation the user has left (`ICriteriaListDataExport` reads through the organisation filter; S5-19 P4);<br>- `ModifiedByUserId` on projects, candidates, evidences and saved lists stays after an account deletion and is not exported beyond the user's own resources (ARCHITECTURE O-27).<br>*(new)* For the legal review: an assessment note is free text, may name a person, and is exported like the other private notes (S7-05 OP4). | Privacy | 1 | 2 | 2 | 12 | legal review O-4, before G-R |
| TD-93 | ⚖️ An account deleted after a dump comes back when that dump is restored, and nothing records the deletion so it could be repeated. The runbook warns (`TECHNICAL.md` §7; SPEC SD26; S6-29 P4). | Privacy | 1 | 3 | 3 | 12 | legal review O-4, before G-R |
| *(new)* #484 | A tab **in use** never asks the probe, so after another user signs in in another tab it keeps showing the previous user's in-memory data, while its requests already run as the new user. S7-12 handles the tab that asks the probe. A fix needs a per-answer signal, such as a user marker in a response header, and an ARCHITECTURE decision (S7-12 open point 1). | Security | 1 | 3 | 3 | 12 | owner / architecture decision; milestone G-P |
| TD-98 | Whoever knows an address can block its sign-in for up to an hour with 10 requests (`SignInAddress`). Options: keep O-S6-2, or count only failed attempts per address (S6-26 P3, C177). | Security | 1 | 2 | 2 | 12 | owner; pilot feedback |
| TD-43 | Platform-role grants and revokes are logged at `Information`, which reaches only the console. No audit trail is stored (S4-25 R8, P4). | Security | 1 | 2 | 2 | 12 | decide with R-ADM-02 (S81, sprint 08) |
| *(new)* #479, #480 | **The deployment run proves less than it could:**<br>- #479: the hook step prints only "HTTP no answer". It should print `curl`'s exit code (28, 6, 7, 35); the first run of 2026-12-02 got no answer within 60 s, and the cause is unknown (S7-10 OP9);<br>- #480: the images do not name their commit, so the smoke check cannot prove what runs. Proposal: a build argument with the commit, served by the client and compared by the smoke check; check first that Dokploy passes it (OP3, R3).<br>With them: Dokploy pulls the head of `main` at hook time, not the run's commit (R6). | CI/Ops | 1 | 2 | 2 | 12 | #479 now (small); #480 before the production workflow |
| *(new)* #488 | After a role change, an open tab keeps its copy of `permissions` until the next probe or reload, so a link may answer 403 (S7-12 open point 2). The server is right; only the client's view is stale. | Security | 1 | 1 | 2 | 8 | step 7 (with the moderation screens) |

### 3.3 Code, architecture and design

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| TD-70 | Client copies of server values, kept in step by hand:<br>- `passwordMinLength` ↔ `Account:Password:MinLength`;<br>- `lockout` ↔ `Account:Lockout:*`;<br>- `NOTE_MAX_LENGTH`, `LIST_NAME_MAX_LENGTH` ↔ SPEC §7.2;<br>- `TEST_PROCEDURES`, the five procedure keys of „Art der Prüfung“ on S34a (S6-17 P1).<br>S5-22 showed the fix: the API serves the value. | Architecture | 1 | 2 | 2 | 12 | with the next settings change; the procedures with 2026.1 |
| #299 | The short description is in the model and the export, but not in the criteria answer, the S11 card or the S11 search. | Code | 2 | 1 | 2 | 12 | with the 2026.x folder that brings short descriptions (K-1) |
| TD-95 ↑ | **Leftovers and quick wins.**<br>- `API.ProcureAccess.csproj` still references `Microsoft.AspNetCore.Identity.EntityFrameworkCore` and has Identity global usings; check whether the host still needs them. SERVICES and MODELS are done (S7-02 P1).<br>- *(new)* The Directory module pins Npgsql EF **10.0.3**, every other project 10.0.4. Dependabot #493 fixes it (S7-22 P10).<br>- *(new)* Dead Sass in `_theme-colors.scss`: `$secondary-palette`, `$error-palette` and an unused `@use '@angular/material'` (S7-16 P3).<br>- *(new)* `WaitForLockWaitersAsync` exists twice, in `ProjectCriteriaListTests` and `OrganizationEndpointsTests`; it belongs in the integration infrastructure (S7-08 OP3).<br>- *(new)* The SMTP relay's host and port are written twice: `Email:Smtp:Host`/`:Port` and compose `SMTP_HOST`/`SMTP_PORT` for `watch`. Compose could pass `Email__Smtp__Host`/`__Port` from the same variables (S7-11 OP4, R7). | Code | 1 | 1 | 1 | 10 | now (quick wins; #493 in the weekly review) |
| *(new)* TD-104 | Two `catalog import` runs at the same moment are no longer stopped by `xmin` since the successors are rows of their own (S7-20 R3, P3). Fix: an advisory lock in the importer. Imports are rare and run by hand. | Code | 1 | 1 | 1 | 10 | touch (next importer change) |
| *(new)* TD-108 | S40 and the signal components format dates in the **browser's** time zone, while the server uses 🔧 `App:TimeZone` (S7-16). A reader abroad, or a test machine in UTC, sees a different day than the export and the server checks. Proposal: one shared formatter with the zone from the API's settings (S7-28a P4, R6). | Code | 1 | 1 | 2 | 8 | pre-pilot polish |
| TD-96 | Registration and its confirmation token are stored in two saves, although both are in one context. One transaction would be simpler; behaviour is unchanged (S6-10a P3/R5, S6-10b P4). | Code | 1 | 1 | 1 | 10 | touch |
| TD-82 | The `initial` bundle budget in `angular.json` is still 850 kB warning / 1 MB error (S5-02 P1). | Code | 1 | 1 | 1 | 10 | owner picks the values; any PR |
| TD-46 | Platform maps 400 to `validation`, but 413 and other non-400 bad requests answer with the RFC default `type` (S4-19 R4). | Code | 1 | 1 | 2 | 8 | touch (Platform error handling) |
| TD-97 | S32 and S34 need four requests for the facts of a project's copy: the whole copy, its criteria and filter values, only to show a name, a release, counts and app-type names. S34 makes six requests in all (S6-14 P4, S6-16 P1). | Code | 1 | 1 | 2 | 8 | touch, with the next change of the workspace answers |
| TD-83 | **Large files:**<br>- `criteria-select.ts`, 683 lines;<br>- its spec, 1 085 lines;<br>- `ReleaseFolderValidator.cs`, 911 lines;<br>- `candidate-evidence.ts`, 598 lines;<br>- `CandidateEndpoints.cs`, 591 lines;<br>- *(new)* `e2e/shell/reflow.spec.ts`, **1 225 lines**, growing with every screen;<br>- *(new)* `TestDirectoryData.cs`, 594 lines.<br>Not wrong, but hard for a successor to read. | Code | 1 | 1 | 3 | 6 | touch: split by step, area or rule group when next changed (`reflow.spec.ts` by area) |
| *(new)* TD-103 | A crash between Configurator's commit of the copy and Workspace's commit leaves the copy replaced and the project's version uncounted. A new assignment repairs it. Closing the gap needs one transaction over two contexts, which goes against ADR-014 (S7-08 OP1, R2). | Architecture | 1 | 1 | 4 | 4 | watch; only if it is ever seen |

### 3.4 Tests

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| TD-49 (#311) | **Manual accessibility checks by the accessibility tester** (A11Y-07): M2 (the exported XLSX, step 2 with #102), steps 3 – 5, and the confirmation of the dark scheme (S7-19 P1). **Done in S7-17:** the guide `docs/a11y_pruefanleitung_v1.md`, and the labels `blocker`, `major`, `minor`.<br>**Open (S7-17 OP1 – OP7):**<br>- the owner schedules the tester and sends the guide;<br>- the double `alertdialog` check needs a local API with short `Session__*` limits, because compose does not pass `Session:*`;<br>- since S7-09 the local stack listens on loopback only, so the phone checks (part B, #102) need a LAN binding or a tunnel;<br>- retitle #102 to S10's combobox after the pass;<br>- the tester's accounts on staging are deleted afterwards.<br>Until the pass, M2 – M6 are development milestones, not pilot-ready ones. | Accessibility | 3 | 3 | 3 | 18 | **G-P gate (GP.5);** the pass and S7-18 whenever the tester is ready (O-S7-14) |
| *(new)* #498 | `UsageEventBackgroundWriterTests.Write_StoreThrowsUnexpectedly_DropsThatBatchAndKeepsRunning` failed in 3 of 5 local runs of the full unit suite: `harness.Store.Stored` was empty where `["next"]` was expected (S7-16 P2). It has not failed in CI yet. | Test | 2 | 1 | 2 | 12 | now (a flaky test is a finding until its cause is named) |
| *(new)* TD-109 (#515) | **Test gaps of sprint 07:**<br>- no E2E of the comparison on S41 and S42. The seeded E2E organisation has no saved list and must not be changed; a spec with its own organisation (`e2e/support/accounts.ts`) and list is needed (S7-28b P1, S7-29 P1);<br>- no `CookieSessionTests` case for the signed-in `no-store` of the product page; it relies on the shared handler (S7-27a P6);<br>- "an archived project is read-only" (R-PRJ-05) has tests but no invariant and no `INV:` tag (S7-08 F6). | Test | 1 | 2 | 2 | 12 | sprint 08, with the write paths (M6.9) |
| *(new)* #506 | The E2E stack runs as `Development` with `RebuildDatabase` (S5-14 P5, S7-24 decision 1 (a)). It therefore never exercises the start-up refusal of default public addresses (S7-09 OP6). Once it gets an `E2E` environment, a soft-deleted seeded user breaks the next start unless `SeedUsers.EnsureAsync` handles it. Needs a local E2E run (TD-74). | Test | 1 | 2 | 3 | 9 | step 6 (sprint 08), after TD-74 |
| #82 ↓ | Regression tests for the S1-10 zoneless fixes. **Only R4 is left** (the `withProducts` race): Z1 went with S40 (S7-26), Z3/R5 with S41 (S7-28b). | Test | 1 | 1 | 2 | 8 | M6.6d (the legacy store goes in sprint 08) |

### 3.5 CI, tooling and dependencies

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| TD-74 ↑ | **The development machine is short of disk space.** It fell to **443 MB free (99 %)** during the sprint (S7-14, S7-26). Today 2.5 GB are free on the 30 GB root partition (92 %).<br>- Every sprint-07 task except S7-28b left E2E to CI.<br>- S7-14 and S7-15 built no image locally.<br>- S7-11's local restore rehearsal (needs ≈ 2 GB) did not run.<br>- S7-28b built a private preview with PostgreSQL in tmpfs to see its page.<br>- #506 and the local rehearsal of #455 need a working local E2E stack. | CI/Ops | 3 | 2 | 1 | **25** | now (owner: grow the partition or move Docker's data root) |
| TD-77 | Prettier is configured, but CI does not run it, so `.prettierrc` is not enforced. S7-06 saw style findings in untouched neighbouring files (S5-32 R4). | CI/Ops | 1 | 1 | 2 | 8 | owner: one formatting PR plus a CI check, or drop the config |
| *(new)* TD-105 | `aspnet`, `nginx` and `postgres` are pinned by tag, not by digest, so a rebuild is not reproducible. Trade-off: with digests, `check-base-images.mjs` would no longer see a tag change (S7-15 P3). | Dependency | 1 | 1 | 2 | 8 | owner decision; with the production workflow |

### 3.6 Documentation, design and licences

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| TD-53 | The export's source line quotes BIT inklusiv (U109). The permission is not recorded. **Since S7-15** its place exists, in the last section of `docs/BASE_IMAGES.md`; the content is the owner's (S7-15 P1). | Dependency (licence) | 1 | 3 | 1 | 20 | owner, before G-P |
| TD-101 ↑ | **The two AI documents are at their limits:**<br>- `docs/CODEBASE_v1.md` has **485 176 characters**, up from 375 193 at v6 and twelve times the size at which Claude Code warns;<br>- `CLAUDE.md` has **39 999 of 40 000** characters (S7-25 P8, S7-27a P7), so the next rule has to move text to CODEBASE first.<br>The split is decided: O-S7-12, `docs/codebase/<area>.md` with a short index. S7-04 did not run. | Documentation | 2 | 2 | 2 | 16 | **now, first debt task of sprint 08** (carried S7-04) |
| TD-79 ↑ (#259) | **Owner documents.**<br>- **UX copy, carried from v6:**<br>  - drafts v31 U133 – U137 and v33 U140 – U144 still „Entwurf“;<br>  - U24 names „S11 (Details)“; U130 names S20 for `org.left`;<br>  - no `errors.generic` (the legacy `ERROR.GENERIC` is also used on S32);<br>  - `criteria.share.expiry.hint` writes the 🔧 values;<br>  - S16's excluded card „Nicht in Ihrer Liste“;<br>  - the organisation-switch announcement (TD-66);<br>  - `criteria.priority.change` unused, the `changeLabel` hint, §5.4 „Ändern“;<br>  - §6.3 has no row for `test-status-conflict`;<br>  - S32's „1 Mindestanforderungen (A)“;<br>  - `MatDatepickerIntl`;<br>  - a failed autosave;<br>  - `assessment.procedure.derived` unused;<br>  - confirm U186;<br>  - an hours variant of `errors.rateLimit`;<br>  - O-29 (TD-90).<br>- **UX copy, new in sprint 07:**<br>  - why the page changed for another user (#487);<br>  - S40 „no use case matches“, proposal `directory.filter.useCase.noMatch` (S7-26 P3);<br>  - `signals.fulfillment.unknown.explain` is not shown, because there is no toggle text (S7-28a P2);<br>  - a note for a list without requirement criteria, which compares to eight zeros (S7-27b P4, S7-28a P3);<br>  - the copy notice when a decision now stands on several criteria after a split (S7-20 P4);<br>  - names of same-named lists (#482).<br>- **PRD v5 and Kriterienkatalog:** headers name old versions; Kriterienkatalog §3.1, §7 and K-3 still name `SampleData.cs`. | Documentation | 2 | 2 | 2 | 16 | owner, next version of each document |
| TD-100 ↑ | **Documentation drift** (Claude's part, for S7-04 in sprint 08).<br>- **Carried from v6:**<br>  - ARCHITECTURE §9.1 „until then S4-26 §6“;<br>  - SPEC §9.2 → `TECHNICAL.md` §8;<br>  - CODEBASE §2.81 on the session warning;<br>  - Handoff §5.1 tabs of S34 (S6-16 P3);<br>  - SPEC R-SHL-07 and SD17 paths;<br>  - the S6-13 row of `SPRINT_06.md`;<br>  - `TASK_PROMPTS.md` of sprint 06;<br>  - S6-09 P4.<br>- **New in sprint 07:**<br>  - the headers of SPEC, TESTING, the Handoff and the Figma mapping name old ARCHITECTURE, TESTING and UX copy versions (v107 – v114, UX copy v48; S7-08 OP4, S7-09 OP5, S7-10 OP7, S7-11 OP6, S7-12 P4, S7-13 P1, S7-21 P7);<br>  - CODEBASE has two sections §2.120 (S7-08 OP7);<br>  - `SPRINT_07.md` has no column for the decisions O-S7-4 – O-S7-6, and it and `TASK_PROMPTS.md` name S7-27 and S7-28 as one task each, not a/b (S7-27a P8, S7-28a P6);<br>  - the task prompts still name `TECH_DEBT_v6.md` (S7-28a F6);<br>  - the state line of `CLAUDE.md` does not name S7-28 and S7-29;<br>  - the ADR-013 sentence on packages that pull the next major (S7-03 P2), if the owner agrees. | Documentation | 1 | 1 | 1 | 10 | S7-04 (sprint 08) |
| TD-80 ↑ | **Figma.**<br>- **No frame for:** S02, S03, S12, S14, S15, S16, S20, S21, S60, S61, the session warning, the organisation switch, S30, S31, S33, the remove dialog, the read-only tabs of S34a/S34b; *(new)* S11 as a project's copy (S7-06), the list dialog of S32 (S7-07).<br>- **Differences to update in Figma:**<br>  - the sticky bar's edge inset and the finished step;<br>  - the S11 layer `2034:1196`;<br>  - S32's path and example order;<br>  - S37 over „Projekt bearbeiten“;<br>  - „Beitragen“ out of the header.<br>- **Not compared side by side in a browser:**<br>  - S33, S34, S34a;<br>  - *(new)* S32 with the assign dialog (S7-07 OP3) and S40 (only by structure in S7-26).<br>- Dark frames are optional since O-S7-13 (S7-19 P6). | Documentation (design) | 1 | 2 | 3 | 9 | design owner, before G-P |

## 4. Done in sprint 07

| Item (v6 ID) | What was done | Task |
|---|---|---|
| TD-84 (#451), TD-85 (#452), #436, TD-99 | Every E2E failure of v6 has a named cause:<br>- S80 test: only the catalog route answers 500;<br>- „Menü“ focus after Esc: `mat-sidenav` re-recorded its restore target (fixed in the shell);<br>- axe in dark appearance: `settled` waits until no finite animation runs;<br>- WebKit dialog: the test waits for its first focus.<br>One `e2e/support/keyboard.ts` replaces 18 copies of `settled`, and both download waits have `DOWNLOAD_TIMEOUT`. The product halves went to #467 and #468 | S7-01 |
| TD-88 (#453), TD-94 (#456), TD-95 (SERVICES/MODELS part), #437, TD-68 | Racing evidences answer 400; `DurationSetting.Read` (`hh:mm:ss`) for all 15 durations; the Identity package left SERVICES and the claims types left MODELS; `DatabaseLogGate` holds log events until the migrations ran (nothing had been lost); the page title on a second confirmation link | S7-02 |
| TD-102, TD-51 | Dependabot batch: Angular 22.3, Npgsql 10.0.4, marked 18.3, cross-spawn 7.1.2 (alerts 16, 17). Serilog.AspNetCore 11 and Sinks.Postgresql.Alternative 4.4+ ignored (they pull .NET 11 / Npgsql 11, O-S7-11). Up-to-date branches required on `main` | S7-03 |
| #414 | The assessments in `createdByMe.projects`: PRV-07's workspace part is complete | S7-05 |
| #429, TD-91 | `pa-breadcrumb` on S11 of a copy; the page in `reflow.spec.ts` | S7-06 |
| #420, O-28 | Assign or replace a project's list on S32; assigning moves „last change“. **R-PRJ-04 met; milestone M5 closed** | S7-07 |
| TD-86 (O-30), TD-87 (O-31) | `IProjectStatusReader`: the copy of an archived project answers 409 `project-archived`; `WorkspaceRowLock` (candidate row, then project row) makes lock and copy atomic | S7-08 |
| #449, #447, #448, TD-28 points (11) – (13), (15) | Ports on loopback; compose passes the five public-address settings, with a start-up refusal of defaults; `/health/live` and `/health/ready` through nginx; `check-client-proxy.mjs` checks `gzip off` | S7-09 |
| TD-28 (#236) | `deploy-staging.yml` and `smoke-deployment.mjs`; staging runs `main` on a reset database (O-S5-4), never `Development`; checklist points (1) – (15) verified on 2026-12-02, with the leftovers in TD-110 | S7-10 |
| TD-92 (repository part) | Empty-dump check, catch-up retry, the `watch` alert service, the off-host copy (S3). Part b stays open (§3.2) | S7-11a |
| #450, TD-63 | #450: the premise was wrong — since S5-29 a role change applies with the next request; texts corrected. TD-63: the probe's `otherUser` ends the previous user's page. Follow-ups #484, #487, #488 | S7-12 |
| TD-89 (#454) | S12 offers „Kriterien neu laden“ after `release-mismatch` | S7-13 |
| TD-29 (pipeline part) | `release-check.yml` runs `check-release-config.mjs` with the new public-address rule and builds the production images | S7-14 |
| TD-44 | `docs/BASE_IMAGES.md` and `check-base-images.mjs` (CI stage 1) document the OS packages of every image (O-S7-15) | S7-15 |
| TD-47, TD-67, TD-69 (`.contrast-more` part) | One 🔧 `App:TimeZone` through `AppTimeZone`, with the German day in the export names; one content-link style; more contrast shows the reviewed standard theme | S7-16 |
| TD-49 (guide part) | The German guide for the tester covers every screen of M2 – M5 | S7-17 |
| TD-34 (#240) | Dark values pinned from the Figma variables; contrast test of 33 pairs; axe in both appearances on every reflow page; R-SET-03 released, GP.4 done | S7-19 |
| TD-31 (#238) | `catalog."CriterionSuccessors"`: a criterion names several successors, and the carry-over gives a decision to each; a split is "not 1:1" in matching. M6.0d done | S7-20 |
| TD-52 | The two runs `queued` since 2026-11-11 are gone; no run is stuck | — |
| v6 §5 "Directory rebuild" and "Step 6 parts", the directory side | **The directory core and read side are built:**<br>- `SoftwareProduct`, `PublishedEntry` with immutable versions and its interceptor (S7-21);<br>- `PublishedEntryFactory` with redaction (S7-22);<br>- the identity resolver with trigram matching and cross-release matching (S7-23);<br>- seeded entries through the factory (S7-24);<br>- the search endpoint and S40, after which „Produkte“ leads to S40 (S7-25, S7-26);<br>- the product page and entry projections with the comparison (S7-27a/b);<br>- K1 – K4 with named regions (S7-28a);<br>- S41 and S42 (S7-28b, S7-29).<br>**#170 closed;** #82 Z1, Z3 and R5 done; the `directory` areas are in `AREAS`; the name-match data side; the published assessments, read side | S7-21 – S7-29 |
| Invariants made `active` (built parts) | PUB-01, PUB-02, PUB-06, PUB-07, PUB-10 – PUB-14, PRV-01 – PRV-04, PRV-07 (workspace part complete), PRV-08, SIG-01 – SIG-09, SIG-11, SIG-12, SIG-14, ARC-07 (construction part), CAT-03, CAT-04, CAT-15 (factory part), CAT-17 (directory part), TEN-03, TEN-04 and API-06 (directory parts), DIR-01 (without `hasReport`), DIR-02 | S7-05, S7-21 – S7-28 |

## 5. Planned debt — retires with a migration step (no extra work)

This code is legacy by design, or waits for a later step. Do not fix it on its own; replace it with the step. Rows new or changed in v7 are marked *(new)* or *(changed)*.

| Debt | Retires with |
|---|---|
| **Legacy filter.** These go with the activation of 2026.1 (after O-1):<br>- the switch `configuratorReleaseGuard` → `/filters` on 404, `LEGACY_FILTER_PATH`, the main-nav path constants and nav "current" on `/filters`;<br>- #52;<br>- CAT-10 with `ExistingCatalogSeed`, `LegacyCatalogReadTests` and `ProductsByCriteriaFilterTests`;<br>- `marked`, `ngx-markdown` and their provider. Decide O-32 first: the legal pages use the project's own parser;<br>- the **3** M2 entries of `LEGACY_EXCEPTIONS` (`criteria-list.ts`, `criteria-api.service.ts`, `filters-api.service.ts`), then #158 closes;<br>- the stepper icons `create`, `done`, `warning`;<br>- `/filters` as the default path of `scripts/smoke-dev-server.mjs`;<br>- the 404 of `/api/v1/catalog/*` on staging (TD-110) | legacy removal |
| *(changed)* **Legacy directory, M6.6d (sprint 08).** It still runs beside S40 – S42, unlinked:<br>- `/products`, `/product/:id`, `withProducts()` / `withFavorites()`; *(new)* the root store still calls `loadProducts()` at every app start (S7-26 P5, S7-01 P4);<br>- `ProductsController`, the ARC-05 exception until then;<br>- the commented-out `FavoritesController.cs`;<br>- legacy product reads ignore `Product.IsDeleted`;<br>- the last `LiveAnnouncer` call (`products-list.ts`);<br>- the dead `UpdateProductDto`, `UpdateCriterionDto`, `update-product.dto.ts`;<br>- `[Produces]` / `[ApiVersion]` on legacy controllers and `AssumeDefaultVersionWhenUnspecified` with `#pragma warning disable AV0016`, the only suppression left;<br>- #82 R4;<br>- *(new)* `e2e/smoke/stack.spec.ts`, which reads the legacy product table and opens the legacy list by address;<br>- the snackbar as the error channel of the legacy screens;<br>- 15 of the 16 TODOs (legacy client features, controllers, repositories, entities; the 16th is a deliberate fixture value in `e2e/support/axe-helper.spec.ts`) | M6.6d |
| *(new)* **Duties of the step-6 write paths** (Flows B, D, E; sprint 08):<br>- call `ResolveAsync` and `Create`, so ARC-07 can count the callers and PUB-07 gets its "same candidates" test (S7-23 P2);<br>- a test per path that its scope and allowed levels come from the catalog, through `ScopeRatings.ScopeCriterionOf` (S7-22 P3, S7-24 P5);<br>- map `PublicationError` to the path's fields and problem types, and `RequestConflict` to 409 (S7-22 P4);<br>- **a row lock on the entry** for republication and withdrawal: two republications at once give a 500 on the unique index, and a withdrawal during a republication leaves a withdrawn entry with a new current version (S7-22 P1, R3/R4; needs a TEN-02 allow-list entry);<br>- the remaining parts of PUB-06, PUB-11, PUB-15, PUB-16 and CAT-15 (S7-22 P5, P6);<br>- `IPublicationGateway` and the clearing of `SourceCandidateProductId` (S7-22 P8);<br>- seed a merged product and a withdrawn entry once S81 and the withdrawal exist, and link a profile to an E2E user if a spec needs one (S7-24 P3, P4);<br>- when a report can be republished; earlier report versions are readable nowhere (S7-27b P2) | M6.2 – M6.4 |
| *(changed)* **Step 6 parts of the workspace:**<br>- the name-match endpoint `…/identity-matches` with its rate limit and the length check, the hint `candidate.form.name.match` and „Merken“ (R-CAN-01/02; S7-23 P1, R8);<br>- „Aus dem Produktverzeichnis übernehmen“;<br>- the publish button and `candidate.publish.cta.hint` with S35;<br>- the published entry of a removed candidate, the second half of WSP-04 and R-CAN-09;<br>- the rest of J2: publication blocked by „Nicht bekannt“, derived rows, publishing;<br>- „Beitragen“ back in the main navigation with S53;<br>- the unnamed sections of V226, V355 and S6-16 D5 get their names when their screens change (V229 is retired by S7-28a);<br>- the metric queries for published against private entries and for the growth of the two channels (S6-30 P8);<br>- „Zu einem Projekt hinzufügen“ on S41 (R-ENT-11) | M6.2, M6.7 |
| *(new)* **O-33 „Mit Konformitätsbericht“** (`ConformanceReport`, P1): the search has no `hasReport` and ignores it silently (S7-25 R5); K2 and „Nachweise“ on S41/S42 show test evidences only; the seeder has no report (S7-24 P2) | after the owner decides O-33 (P0 filter → P1, or the report before the release) |
| **Account deletion and export, later steps:**<br>- contributor profiles detached, entries withdrawn, experience reports purged (PRV-06, PRV-10);<br>- deleting an account does not yet remove its contributor link (S6-10b P3);<br>- the export section `contributions` (PRV-07 now waits only for it, S7-05 OP2) | M6.3d, step 7 |
| *(changed)* **Deferred invariant parts:**<br>- TEN-06 for `CatalogEditor` and `PlatformAdmin`, with their users in the Tenants fixture;<br>- API-05 for publication and contribution;<br>- PRV-04 identity part, whose endpoint scan must skip `GET /api/v1/account/export` (check whether S7-27a's product-page part covers it);<br>- PRV-02 client cases, tested but untagged;<br>- SIG-10 with Flow B (S7-27a decision 1 (a));<br>- the A11Y-02 keyboard variant of J3;<br>- the EXP-05 file-store part;<br>- R-SHL-03's switch test for projects and the compare select;<br>- DIR-03 (the order note) where S7-25 left it | their steps (M6.9d) |
| **Step 7:**<br>- the file store in the backup and the runbook (ARCHITECTURE §10.4);<br>- a policy of its own for `moderation:review`;<br>- the role-change audit trail (TD-43);<br>- *(new)* the stale permissions of an open tab (#488);<br>- *(new)* `EntryVisibility` (`Published`, `Flagged`, `UnderReview`) revisited with MOD-01 (S7-25 P5);<br>- *(new)* R-ADM-02 folds a merged duplicate's entries into its target for every directory read, following chains (S7-25 P4); `SoftwareProduct.MergeInto` has no caller until S81 | step 7 (S81 in M6.8) |
| Legacy routes without a page-title key and without an H1: `/filters`, `/products`, `/product/:id`, `/favorites` | rebuild or removal of each screen |
| The API sends English validation messages without codes for legacy endpoints; the invitation endpoint answers a member's address with an English 400 that the client prevents (S5-17b) | each step's module validation |
| Uppercase legacy roots in `de.json`; `ERROR.GENERIC` waits for `errors.generic` (TD-79) | rebuild of each screen |
| No backend test of the legacy seeded exclusions, only J1 | legacy removal |
| The Development rebuild deletes organisations through IdentityAccess only. Criteria lists and share links of a deleted organisation stay in the Configurator and Platform contexts; this affects Development only (S6-10b P2) | touch (the rebuild) |
| Unused legacy `Member` role rows in existing databases. *(changed)* Staging was reset on 2026-12-02 (O-S5-4), so only development databases keep them | `down -v` of a development database |
| Legacy projects fail on a warning only in CI, not locally | each migration step |
| K5 „Warum diese Priorität?“ toggle outside a detail panel: no UX key for the hide state | first screen with K5 outside S11 |
| Display names are not normalised (trim, NFC) before the uniqueness check | M6.3d (S50) |

**Not tracked on purpose** (unchanged):
- CI has no NuGet or Docker cache.
- Serilog stamps with the system clock.
- Files without logic count for coverage.
- Old JWTs stay in the `localStorage` of browsers used before step 3 and are never read.
- The host ships the guarded `TestClock`.
- The 428/409 helpers exist twice.
- The export reads `FindOfProjectAsync` once per project.
- `MetricQueryTests` seeds once per query.
- *(new)* `DirectoryJsonAnswer` is a 30-line copy of `CatalogJsonAnswer` (S7-25 P7; a watch trigger in §9.4).
- *(new)* The usage events keep the UTC day (S7-16 P1, if the owner agrees, §6).

The won't-fix findings of the sprint-07 reviews that need no follow-up are listed only in their protocols. Examples: S7-01 R1 – R3, S7-02 (four), S7-05 (two), S7-06 (one), S7-07 R4/R5/R7, S7-08 R1/R7, S7-09 R7/R8/R9, S7-10 R9, S7-11 R4/R5, S7-12 R4/R6, S7-13 R3/R4, S7-14 R3/R4, S7-15 (one), S7-16 (four), S7-17 (two), S7-19 R2 – R4, S7-20 R7, S7-21 R5/R6, S7-22 R6/R7, S7-23 R6/R7, S7-24 R2 – R8, S7-25 R7/R8, S7-26 R6/R7/R9/R10, S7-27a R8, S7-27b R7/R8, S7-28b R7, S7-29 R4/R6.

## 6. Decisions waiting for the owner

CLAUDE §6.6: Claude Code must not decide these.

**Decided in sprint 07** (see `SPRINT_07.md` and the protocols):
- O-S7-1 – O-S7-15;
- #450 (a), the decisions of S7-01 (1) – (4), S7-12 Q1/Q2, S7-17 D1 – D4, S7-20 2 (a) – 5 (a), S7-21 – S7-29;
- from v6 §6: TD-28, #449, #447, #448, TD-92 (target and alert), #420, #414, #429, O-28, O-30, O-31, TD-101 (split: yes), TD-51, TD-47, TD-69 (`.contrast-more`), TD-31, TD-34 and the Serilog major.

| Decision | Source | Needed by | Claude's proposal |
|---|---|---|---|
| **TD-92** part b: the bucket, the data processing agreement, `ALERT_EMAIL_TO`, a date for the staging rehearsal | S7-11 OP1 | G-P (GP.2d) | — |
| **TD-49** schedule the tester; for the phone checks a LAN binding or a tunnel (S7-17 OP2); the language of the pass protocol (OP5) | S7-17 | G-P (GP.5) | the tester's German protocol in `docs/a11y-reports/`, issues in English |
| **#502** fix of the session warning at 400 %: focusable content, or one scroll for the whole panel | S7-19 P3 | G-P (suppression list empty) | one scroll for the whole panel, the actions inside it |
| *(new)* **O-33** „Mit Konformitätsbericht“: the checkbox to P1, or `ConformanceReport` before the release | S7-25 P1 | before S40 is called complete (G-R) | move the checkbox to P1 with the report |
| **#481** the production sender; with it, the release check for `Email:From` | S7-09 OP2, S7-14 P2 | first production deployment | placeholder default `noreply@procureaccess.invalid`; the real sender only through the deployment |
| **TD-29** legal page content from WERTE.IT; the O-6 channel; `PRODUCTION_URL` as a repository variable (S7-14 P1 (a)) | S6-28 P1, S7-14 | before G-P (content); first release run | (a) as built |
| **#469** limit on the public `/health/ready` | S7-09 OP1 | with the monitor (G-P) | (b) the outside monitor asks only `/health/live` |
| **TD-106** cache age of public directory answers before withdrawals exist | S7-25 P2 | sprint 08 (first withdrawal path) | a shorter 🔧 `max-age` for the product page and entries |
| **TD-107** a rate limit for the public directory search | S7-25 P3 | pilot | none until the pilot shows load |
| **#484** a per-answer user marker so a tab in use notices another user | S7-12 open point 1 | before G-P | — (ARCHITECTURE decision) |
| **#468** reduced motion and the appearance switch | S7-01 P2 | before G-P | suspend transitions while `AppearanceService` switches |
| **#487, TD-66** UX keys: why the page changed; „Organisation gewechselt“; TD-66 out of S7-18 (S7-18 OP1) | S7-12, S5-18 | any time | yes, build TD-66 with the key as soon as it exists |
| **TD-53** BIT inklusiv permission (place: `docs/BASE_IMAGES.md`) | S4-20a P2, S7-15 P1 | before G-P | — |
| **TD-74** disk space on the development machine | S6-01, S7-26 P9 | now | — |
| **TD-105** base images by digest | S7-15 P3 | production workflow | digests with a comment naming the tag, checked by `check-base-images.mjs` |
| *(new)* usage events: UTC day or the German day | S7-16 P1 | any time | keep UTC (the metric queries stay valid) |
| *(new)* ADR-013: treat a package whose `net10.0` build needs Microsoft.\*, System.\* or Npgsql of the next major like that major | S7-03 P2 | next ARCHITECTURE version | yes |
| *(new)* S42 compare select (S7-29 P2); repeated region names with several cards (S7-28b P3) | S7-28b, S7-29 | pilot feedback | keep until testers miss it |
| **O-27 / TD-62** `ModifiedByUserId` and the lists of left organisations in the export and on deletion | S6-20a P4, S5-19 P4 | legal review O-4 | — |
| **O-29 / TD-90** deleting a saved list after a conflict | S6-21a P2 | any time | — |
| **O-32** legal-page renderer | S6-28 Q1 | before the legacy filter goes | keep the project's parser |
| **TD-93** ⚖️ restore and deleted accounts | S6-29 P4 | legal review O-4 | a deletion log the restore replays |
| **TD-98** per-address sign-in limit or failures only | S6-26 P3 | pilot feedback | keep until the pilot |
| **O-S6-8** "release 2026.1 active" in the G-P gate | SPRINT_06 | G-P gate | yes |
| **TD-79** UX copy: the list of §3.6 | the protocols named there | next UX copy version | — |
| **TD-80** Figma frames and differences | S6-14 P3 … S7-07 OP3 | design, before G-P | — |
| **TD-77** Prettier: enforce or drop | S5-32 R4 | any time | enforce (one PR, then a stage-1 check) |
| **TD-82** initial budget values | S5-02 P1 | any PR | ≈ 800 kB warning / ≈ 950 kB error |
| **TD-69** H2 high contrast | S5-25b R4, S7-16 P5 | G-R | — |
| **TD-81** (O-25, O-26) leaving or deleting an organisation; changing the address | S5-16a P4, S5-28a P5 | when users need it | — |
| **#377** a saved list takes S11's title row | S5-32 P1 | any time | — |
| **TD-43** stored audit trail of role changes | S4-25 P4 | with R-ADM-02 (S81) | — |
| K5 menu on „Geprüft nach …“ cards: "priority B, deselectable" (Handoff) or a level change (code) | S4-14 P2 | any time | — |
| **#299** does the S11 search include the short description | S4-24 P2 | with #299 | — |
| 🔧 `RateLimits:Invitation`, UX-O11 registration limit behind one NAT address | S5-17a P3, S5-12a R7 | pilot | keep |
| Project team: priorities, rationales and plain-language titles of 2026.1 (O-1, K-1, K-6); short descriptions; the criteria-suggestion channel (O-6); O-14, O-16 | S3-27, S4-11, S4-15b, S4-24 | M2.3; O-6 before G-P | — |

## 7. Issue hygiene

- **Closed in the sprint:** 18 issues (§1). M5 is closed with 13 of 13 done.
- **#236** was closed by accident when #473 merged: "close #236" inside a sentence acted as a keyword (S7-10). The checklist was then verified on 2026-12-02, so the issue is rightly closed now. **Lesson:** write issue numbers in a pull request body without a closing keyword in front of them unless the pull request closes them.
- **#170** closed with S7-28b (L2 with S40, L3 with S41). **#82** stays open in M6 with only R4.
- **Milestones moved on 2026-12-04** (owner's go-ahead): #498 → G-P, #506 → M6 (both had none); #480 and #481 → G-R (they are needed for the first production deployment, not the pilot). No open issue is left without a milestone.
- **Open milestones:**
  - **G-P** has 14 open issues: #102, #259, #311, #377, #455, #467, #468, #469, #479, #484, #487, #498, #502, #517.
  - **M6** has #82, #482, #506, #515 and #516. **M7** has #488. **M2** has #299. **Legacy removal (2026.1)** has #52 and #158.
  - **G-R** has #480 and #481.
- **Follow-ups without an issue:** S7-15 P3 (digests), S7-20 P3 (advisory lock), S7-08 OP1 (cross-context crash) and S7-22 P1 (entry row lock). This register tracks them as TD-105, TD-104, TD-103 and §5 "Duties of the step-6 write paths". S7-25 P2 (cache age) and S7-28b P1 (comparison E2E) got #516 and #515 with this review. S7-16 P2 was proposed as an issue and is #498.
- **CI:** both failed CI runs on `main` have a named outside cause (§1). Two other runs:
  - **Deploy staging:** run 46868441018 failed at the hook ("no answer"), which is #479; the re-run passed.
  - **Release check:** run 47109870925 failed as intended, on the placeholders (S7-14).
  - #513 needed an empty commit because GitHub created no run for the pull request (known pattern).
- **Open Dependabot PRs:** #493 (Npgsql EF 10.0.4 in the Directory module, TD-95). After the first weekly run since S7-03, check that Dependabot opened no PR for Serilog.AspNetCore 11 or Sinks.Postgresql.Alternative 4.4+; the ignores are in `.github/dependabot.yml` (S7-03 P1). `Serilog.Sinks.Console` 6.1.2 is available (patch).
- **Alerts:** none open. Alerts 16 and 17 (`cross-spawn`) are `fixed` (2026-12-03, #490, #491).
- **Ruleset:** `strict_required_status_checks_policy: true` since 2026-12-02 (TD-51).
- **Labels:** `blocker`, `major`, `minor` exist since S7-17. #502 and #467 have `a11y`; no open issue has `a11y` + `blocker` today.

## 8. New issues

Created on 2026-12-04 for the **TD-** items that need one (owner's go-ahead). Each holds the problem, the fix and "done when".

| Item | Issue | Labels | Milestone |
|---|---|---|---|
| TD-109 | #515 E2E and test gaps: compare a product and an entry with a saved list; product page no-store; R-PRJ-05 invariant | tech-debt | M6 |
| TD-106 | #516 Public directory answers stay cached for an hour after a withdrawal or purge | tech-debt, question | M6 |
| TD-110 | #517 Staging leftovers of S7-10: second dump, automatic proxy proof, unchecked settings, pg_trgm | tech-debt | G-P |
| #498 | milestone set | — | G-P |
| #506 | milestone set | — | M6 |
| #480, #481 | milestone moved (needed for the first production deployment, not the pilot) | — | G-R |

TD-103, TD-104, TD-105, TD-107 and TD-108 need no issue: they are an owner decision (§6), a touch item or a watch item.

## 9. Fix plan — when to fix what

### 9.1 Sprint 08 — the rest of M6 and what G-P still waits for

ROADMAP's preview for sprint 08:
- the three write paths (M6.2 – M6.4) through the factory;
- „Merken“ (M6.7) and S81 (M6.8);
- the legacy directory removed (M6.6d);
- whatever of G-P waits for outside input.

New debt budget: **≈ 6 points**.

| # | Work | Items | Pts | Note |
|---|---|---|---:|---|
| 1 | **Documentation session, early:** split CODEBASE into `docs/codebase/<area>.md` (O-S7-12), move text out of `CLAUDE.md`, the drift of sprints 06 and 07 | TD-101, TD-100 (carried S7-04) | 1.5 | **first**: every task writes CODEBASE, and `CLAUDE.md` has no room left |
| 2 | Name the cause of the flaky unit test | #498 | 0.5 | first; a red unit stage puts every PR in doubt |
| 3 | Backup part b and the staging leftovers, with the owner at the server | #455 (S7-11b), TD-110 | 1 | after the bucket and the alert address exist |
| 4 | Quick wins in one PR: the host's Identity package, the dead Sass, the shared lock-wait helper, the SMTP variables; the advisory lock of the importer; `curl`'s exit code in the hook step; merge #493 | TD-95, TD-104, #479 | 1 | |
| 5 | Accessibility without the tester: S80 after a repeated 5xx; the session warning at 400 % (empties the suppression list); reduced-motion switch after the design | #467, #502, #468 | 1.5 | #502 and #468 after the owner's choice |
| 6 | `E2E` environment for the E2E stack | #506 | 0.5 | after TD-74 |
| — | **With the M6 write paths (M6 points, not debt):** the duties of §5; the entry row lock; the cache age before the first withdrawal (TD-106); the comparison E2E and the other test gaps (TD-109); the legacy directory with #82 R4 | §5, TD-106, TD-109, #82 | 0 | |
| — | **S7-18** (floats, 4, not counted) | TD-49, TD-41, TD-66 | — | when the tester's findings arrive (O-S7-14) |
| — | **Owner:** disk space (TD-74); the tester (TD-49); the bucket and the alert address (TD-92); O-33; the legal texts and O-6 (TD-29); BIT inklusiv (TD-53); the UX copy list (TD-79); #481, #469, #484, #468 | | 0 | |

### 9.2 Before the pilot (G-P) and the public release (G-R)

| Fix | Items |
|---|---|
| G-P: the backup rehearsed on staging with the off-host copy and the alert (GP.2d) | TD-92 (#455), TD-110 |
| G-P: the tester's pass (GP.5) and its fixes (S7-18); no open issue labelled `a11y` + `blocker` | TD-49, #102, TD-41, TD-66 |
| G-P: the axe suppression list empty again (TESTING §12.4) | #502 |
| G-P: the accessibility defects found in sprint 07 | #467, #468, #487 |
| G-P: a tab in use notices another user | #484 |
| G-P: legal texts and the O-6 channel; the BIT inklusiv permission; Figma frames for the M3 – M6 screens | TD-29, TD-53, TD-80 |
| G-P: monitoring of the health route decided | #469 |
| G-P: "release 2026.1 active", if the owner keeps O-S6-8 | O-1, K-1 |
| G-R: the production deploy workflow, with green CI required on the commit, the commit in the images, digests, the production sender and its check | TD-29, #480, #481, TD-105 |
| G-R: privacy items of the legal review | TD-62, TD-93 (O-4) |
| G-R: H2 high contrast | TD-69 |
| G-R: a `SECURITY.md` for private vulnerability reports (S6-30 P6) | — |

### 9.3 M6 – M7 and the legacy removal

| Milestone | Fix | Items |
|---|---|---|
| M6 (sprint 08) | The write paths with their duties (§5); the legacy directory (M6.6d) with #82 R4 and the root store's `loadProducts()`; display-name normalisation; contributions in the export; account deletion detaches contributor profiles; the deferred invariant parts (M6.9d); the cache age before withdrawals; the comparison E2E; same-named lists | §5, #82, TD-106, TD-109, #482 |
| M7 | File store in the backup and `/health/ready`; EXP-05 file-store part; role-change audit trail with R-ADM-02; `moderation:review` policy; experience reports purged on deletion; stale permissions in an open tab; `EntryVisibility` with MOD-01 | TD-43, #488, §5 |
| Legacy removal (2026.1 activated, needs O-1) | Everything in the first row of §5; #52 and #158 close; the procedure keys served by the API (TD-70); a selection the new release excludes (S7-13 P3, §9.4) | §5, #52, #158, TD-70 |

### 9.4 Watch items — act only when the trigger happens

Rows new in v7 are marked *(new)*.

**Removed from v6:**
- "A Dependabot PR … Serilog.AspNetCore 11": decided (O-S7-11). The rule is in the .NET 11 row below.
- "2026.x is activated: TD-89 must be done first": done (S7-13). The rest of the row stays.
- "A Material datepicker is needed": unchanged, merged into the UX copy list (TD-79).

| Trigger | Then | Source |
|---|---|---|
| *(new)* `npm ci` fails with `EIDLETIMEOUT` or another registry error in an image build again | Re-run. If it repeats within a month, give the client's `npm ci` a retry (`fetch-retries`) or an npm cache in CI | runs 47098820945, 47107489543 |
| *(new)* The first weekly Dependabot run after S7-03 | Check that no PR opens for Serilog.AspNetCore 11 or Sinks.Postgresql.Alternative 4.4+. Dependabot ignored the comment commands, so use "Update with rebase" | S7-03 P1 |
| *(changed)* A .NET 11 package (EF Core, ASP.NET Core, Npgsql 11, `TimeProvider.Testing` 11, Serilog.AspNetCore 11, Sinks.Postgresql.Alternative ≥ 4.4) or TypeScript 7 / `@types/node` 26 | Stay on .NET 10 LTS and TypeScript 6. A package whose new major still targets `net10.0` **without** pulling the next major of Microsoft.\*, System.\* or Npgsql may be taken after its licence check; revisit the two ignores with the next LTS | O-S7-11, S7-03 |
| A Playwright or Firefox update | Check whether Firefox still crashes when `ariaLabelledByElements` is read in two worlds; if not, `keepAxeOffLabelledByElements` can go. Never read that property in a test (TESTING V407) | TD-48, S6-06 P2 |
| A Dependabot PR updates `@playwright/test` | Bump the image in `e2e/playwright-image/Dockerfile` on the same PR, **by digest** | S4-01b F5, S6-08 |
| A Dependabot PR updates `material-symbols` | Run `scripts/subset-material-symbols.sh` on its branch | S3-25 P3 |
| A Dependabot docker PR bumps `sdk:10.0.x` | Push the matching `global.json` change onto it; run `check-api-notices.mjs --write` if stage 2 fails | S5-03 P1 |
| *(new)* A Dockerfile or compose file changes an image tag | Change `docs/BASE_IMAGES.md` in the same PR (CI stage 1) | S7-15 |
| *(new)* A service gains a build argument taken from `.env` | The images job of `release-check.yml` must stop using `.env.example` | S7-14 R4 |
| An update of `Microsoft.Extensions.Identity.Core` | Recheck the two overrides of `ClockedUserManager` | S5-13a |
| More than one API instance | These assume one instance: migrations, log retention, the usage-event queue, the first Data Protection key, the in-memory rate limiters, the `KeyedRateLimiter`, the `PasswordResetMailQueue`, `AccountTokenCleanupService`, `InvitationCleanupService`, *(new)* `DatabaseLogGate` | S3-23 … S6-26, S7-02 |
| A new reverse proxy, log sink or log pipeline | It must send `X-Forwarded-Proto` from a trusted address, mask `/geteilt/…` and `/api/v…/shared/…`, not compress `/api/` (`check-client-proxy.mjs` checks the client image, the deployment script the proxy), and route `/health/` if monitored | S5-07, S5-23, S6-20a R6, S7-09 |
| *(new)* The first deployments from CI | A restart shorter than 5 s is not seen and the run fails after 25 min (R5); one failed runner request counts as the outage (R4) | S7-10 R4/R5 |
| A new environment name | Check `SessionCookiePolicy`, `TestClockGuardTests` and the start-up refusals of S7-09 | S5-07, S5-30, S7-09 |
| A restore | Raise `Concurrency:ETagEpoch`, stop the `backup` service first; never start the API as `Development` on a restored database | S6-29 |
| *(new)* The `.rows` files of the backup shrink night after night | A loss just under 50 % per night passes every run: look at the trend (`TECHNICAL.md` §7.4 step 3) | S7-11 R3 |
| *(new)* An alert mail repeats after a deployment | Expected: the watch state is lost on deploy | S7-11 R6 |
| Load shows the per-request work | Raise 🔧 `Session:SecurityStampValidationInterval`; skip the membership query by endpoint metadata; revisit `no-store` on signed-in catalog reads; each autosave resolves the whole list. *(new)* A waiting request holds a database connection, and an assessment up to three (pool 100) | S5-29, S6-18, S7-08 R4 |
| *(new)* The error log shows `40P01` deadlocks or a 409 for a stored assignment | Expected: the remaining deadlock circle with candidate removal costs 1 s and a retry (R5); a repeat after a lost connection during commit answers 409 (R3) | S7-08 R3/R5 |
| The error log alerts on EF's `DbUpdateException` from a repeated assessment write | It is the expected race of S6-18 R5; lower its level | S6-18 R5 |
| An organisation's lists or projects grow large | Paging for `GET /configurations` and the project list together | S5-20a R3, S6-11 P5 |
| *(new)* A product gets hundreds of entries | Page the entries per channel on the product page | S7-27a P3, R6 |
| *(new)* Real product names in the pilot | Revisit the order among unrelated vendors and the 🔧 `Directory:Identity:NameSimilarity` / `MaxMatches`. A caller that projects many entries should match once per pair of releases | S7-23 P6, R4/R5 |
| *(new)* The database image or server changes | `sort=name` depends on the collation (`en_US.utf8`); a `C` collation puts lower-case names last | S7-25 R6 |
| *(new)* A release gains English texts | `DirectoryJsonAnswer` and `CatalogJsonAnswer` both need language negotiation: one shared helper in Platform | S7-25 P7 |
| *(new)* `PublishedEntries` or `CurrentVersionId` is renamed | The hand-written deferred foreign key is not carried; `DirectoryMigrationTests` fails | S7-21 R7 |
| *(new)* A new caller of `Criterion.MarkSupersededBy` | It must load `Successors` first; there is no database guard | S7-20 R2 |
| *(new)* A write path leaves a version newer than the current one | S42 would label it „Frühere Fassung“ | S7-29 P3, R5 |
| *(new)* Merges or renames of products exist | A kept development database needs `down -v` (its stored versions conflict); `e2e/support/directory.ts` must follow `TestDirectoryData.cs` | S7-24 R5, S7-26 |
| *(new)* A failed filter-options read plus a crafted link with an excluded combination | S40 shows S80 after the 400; acceptable unless users report it | S7-26 R8 |
| *(new)* A component uses a colour role that Handoff §1.2 does not list | Add the row in §1.2 and in `$figma-colours` | S7-19 P5 |
| *(new)* Enter in S12's name field in the outdated state | It sends the save again; change only if users report it | S7-13 P2, R2 |
| 2026.x is activated | Watch for a selection the new release excludes, which ends on S11's failure state with the generic notice (also after S12's reload) | S6-27 P1/P2, S7-13 P3 |
| *(new)* After a merge of S7-20-like catalog changes | `down -v` on the dev stack once, because its stored T.1 is the old one | S7-20 P6 |
| Users report the session warning at the wrong time | Send the server's time with the expiry headers and keep the offset on the client | S5-30 R6 |
| A stored release is changed in place, or CAT-05 is relaxed | `PersistedConfigurationSource` diverges from the stored `ResolvedLevel` | S5-19 R4/R5 |
| More callers of `ICriteriaListDeletion` or `IShareLinks.DeleteOfOrganizationsAsync` | They need a membership check of their own | S5-28a R4 |
| The server's sole-owner refusal regresses | The read-only E2E tests would delete the shared seeded Owner | S5-28b R7 |
| `ShareLinks:DefaultExpiryDays` or `MaxExpiryMonths` change | Update `criteria.share.expiry.hint` (TD-79) | S5-24 P2 |
| A SPEC §7.2 field limit changes | Change the client constants, or serve them (TD-70) | S5-22 P5 |
| Share links are abused | Add a rate limit | S5-23 |
| Owners complain about onboarding time | Revisit 🔧 `RateLimits:Invitation` | S5-17a P3 |
| A rate-limit window misbehaves | Write a limiter on `TimeProvider` (the passing of a window is not tested) | S6-26 P5 |
| Developers hit 429 on the dev stack | Relax `SignInAddress` in `docker-compose.dev.yml` | S6-26 P4 |
| A browser changes its chunk-load error message | Add it to `CHUNK_LOAD_MESSAGES` | S6-27 P3 |
| An offline regression of the chunk reload | Add an offline E2E | S6-27 P5 |
| Users end on the browser's own error page after a deployment | A `/health` probe before the reload (owner decision) | S6-27 P6/R2 |
| A third background job | A shared base for the timer loop | S6-05 |
| A sixth user setting | `UserPreferencesValues` is positional: optional-with-default handling | S6-19b F1 – F3 |
| Material renames `.mat-mdc-radio-checked` | The edit dialog's focus on an archived project breaks (tests catch it) | S6-14 R5 |
| *(new)* Material changes when `mat-sidenav` records its restore target | Recheck `App.menuClosing()`; an upstream report is optional | S7-01 P3 |
| `ubuntu-24.04` drops Google Chrome | Install a browser for the `ng serve` smoke | S6-07 R2 |
| Vitest's 5 s timeout bites in CI | Raise it for S12, S13, the saved list, `export-dialog.spec.ts`, `members-page.spec.ts` | S6-24 P4 |
| `SPEC_v3.md` is written | **63** client files carry `@spec docs/SPEC_v2.md`; rename them in the same PR, or change the rule to the pattern of CLAUDE §2 | scan 2026-12-04 |
| The legal texts contain `mailto:` links, tables or images | Extend the parser; give a page with real headings its own axe assertion | S6-28 P1/R2 |
| Users report it (pilot) | **Each has a proposal in its protocol:**<br>- a failed autosave that went unnoticed (S6-19a P2);<br>- lost input after a conflict (S6-17, S6-21b P2);<br>- the clipboard refused in S37 or S41 (S6-21a P3, S7-28b F5);<br>- Readers missing the S34b filter;<br>- a copy confused with its list in the export (S6-25 P2);<br>- the return target lost through the registration (S6-03 P1);<br>- the legend state on S60 (S6-19b P2);<br>- swapping two procedures (S6-17 P4);<br>- *(new)* no compare select on S42 (S7-29 P2);<br>- *(new)* repeated region names with several open cards (S7-28b P3) | the named protocols |
| The E2E stack gets a real secret | Check the `compose.log` artefact again | S5-11 |
| A pilot office behind one NAT address hits the registration limit | Revisit the 🔧 value (UX-O11) | S5-12a R7 |
| A release has a criterion with three or more procedures, or the font changes | Recheck the tab labels at 320 px | S5-06, S6-16 P4 |
| A release has a requirement without a procedure text for an app type that selects it | Fix the data or the rule | S5-31 R3 |
| A Content-Security-Policy is introduced | The `pixelsAt` E2E helper loads a `data:` URL | S5-32 R3 |
| The Angular/esbuild chunk-hash alphabet or length changes | Recheck the nginx `immutable` pattern | S5-01 |
| A consumer needs OpenAPI 3.1/3.2 | Set `OpenApiVersion` in Swashbuckle 11 | S5-04 P4 |
| A client is served from another origin than the API | Architecture decision first (CORS, `SameSite=Strict`) | S5-08 |
| Two open PRs write the same document version | The second to merge renumbers (most sprint-07 protocols record a renumbering) | S5-05 P5, S6-09 P5 |
| *(new)* A pull request names an issue it does not close | No closing keyword in front of the number (#236 closed by accident) | S7-10 |
| *(new)* A push gets no CI run | Verify, then push an empty commit (#513) | S7-29 |
| MCR is slow or down | Add a retry to the image pull | S4-01b P4 |
| A Dependabot NuGet group opens mid-servicing more than once | Add a `cooldown` of 1–2 days for `nuget` | S4-06 P2 |
| The project moves to Node 26 | `.nvmrc` files and the client Dockerfile together | S4-06 P3 |
| A new version of a package in `EMBEDDED` of `check-api-notices.mjs` | Review what it embeds | S4-27 |
| A ClosedXML release needs SixLabors.Fonts ≥ 2 | Do not take it (D12) | S4-20b F6 |
| Anyone calls `AdjustToContents` or measures text in the export | Refuse: the API image has no fonts | S4-20b F4 |
| A new or renamed fixture quotes BIT inklusiv texts | Add its path to the BIT block of `REUSE.toml` | S4-04 R4 |
| 2026.x texts are exported | Check that the CSV formula guard does not prefix catalog text starting with `-` | S4-20a R2 |
| English texts are planned (SPEC §3) | ADR for English catalog texts, a second `ExportTexts` resource, an `Accept-Language` test (and the JSON helper above) | S4-23 P2, P3 |
| The project team's first release PR needs the database checks of the import | `catalog validate` or a CI step with a throwaway database | S4-05 P1 |
| 2026.1 gets its priorities | Document starting a kept dev database without `T.1` | S4-08 P2 |
| A later screen gets a sticky bar | Reuse the S11 `focusin` fallback and `pa-criteria-action-bar` | S4-18a P5 |
| Usability tests object to collapsing example groups after a tab switch | Keep the tab content attached | S4-15b P4 |
| A deployment ships a client before its API | Deploy client and API together | S4-15b P6 |
| A test asserts a closed Material overlay | Wait with `vi.waitFor` | S4-20b F7 |
| Material changes when it clears the active option | Recheck `chooseFirstOption` | S4-14b |
| S35 or S55 reuses `pa-stepper` | Give it a test of its own | S4-10 P8 |
| The next change to `Release2026_1Tests` | Read the folder from the repository, not the build output | S4-05 P2 |
| An unhandled startup exception is hard to see | The API container exits with 139, not 134; open an issue | S4-26 R5 |
| `eslint` / `typescript-eslint` versions drift between `e2e/` and the client | One Dependabot group for both | S3-26 P3 |
| The first real C# CodeQL finding, or a missed one | Revisit `build-mode: none` for C# | S3-03 R2 |
| No push to `main` for 60 days | Re-enable the weekly CodeQL schedule | S3-03 R4 |
| A module needs a map that is tedious by hand | ADR-015 rule 4: revisit Mapperly | S3-07 P4 |
| The API is meant for third parties | Revisit O-S3-2 (Swagger only in `Development`) | S3-06 P3 |
| A hotfix version older than the newest release is imported | Check `supersedes` (now successors) by hand | S3-16 P2 |
| A size limit on `IMemoryCache` | Give the catalog entries a size | S3-17 P2 |
| A document defines a range for `PriorityRecommendation.Weight` or `Level`/`Source` | Add the CHECK constraints | S3-13 R6 |
| An icon is chosen by `fontIcon`, `svgIcon` or a CSS class | Extend the icon check | S3-25 R4 |
| A future SDK breaks NetArchTest | Fork `NetArchTest.eNhancedEdition`, with an ADR | S2-05 P3 |
| One of the gate's known limits bites | Read the result reports instead (option 1B) | S2-09 P1 |
| First deployment of a new module schema | The database role needs `CREATE` on the database and on `public`; *(new)* `pg_trgm` needs an administrator where the role may not create extensions (`TECHNICAL.md` §4.3) | S2-07 P5, S4-25 P3, S7-23 P7 |
| Dependabot rebases a PR after the CI review | Check the head commit at merge time | S2-04 P5 |
| CI run times hurt | NuGet and Docker layer caches | S1-20 P4 |
| A crash between the copy's and the project's commit is ever seen | TD-103: one transaction over two contexts needs an ADR | S7-08 OP1 |

### 9.5 Recurring

- **End of every sprint:** process step 14 → `TECH_DEBT_v<n+1>.md`, which deletes the third-newest version.
  - Move done items to "Done", add the new findings of the sprint protocols and reviews, and re-score.
  - Check the milestones of new issues and the CI runs on `main`: a failed run is a finding until its cause is named.
  - Check that every issue closed for a CodeQL or Dependabot alert really closed the alert.
  - Check that every protocol finding marked "follow-up issue" or "proposed issue" has an issue (§7).
  - Fill in the sprint's close-out table.
  - *(new)* An interim version made mid-sprint (as with S7-07) is replaced by the full version of the same number at the close-out. The next full version takes the next number.
- **Start of every migration step:** open its GitHub milestone, and plan its debt together with the step's invariants. Delete its `LEGACY_EXCEPTIONS` entries as files are replaced (#158).
- **Every screen task:** new icons go into the icon list. The screen joins `reflow.spec.ts` with one axe run on its richest state (O-S7-13). It is compared with its Figma frame in a browser, or the protocol says why not (TD-80).
- **Every task:** check the size of `CLAUDE.md` before adding a rule (40 000 characters) and write the task's state into CODEBASE, not into `CLAUDE.md`.
- **End of every migration step:** review the axe suppression list (TESTING §12.4); it must be empty before G-P. Plan the manual screen-reader pass of the step with the tester (A11Y-07), using the guide (S7-17) and updating it first for changed screens.
- **Weekly:**
  - Dependabot pull requests: check the licence of new versions before merging (CLAUDE §10); regenerate `THIRD-PARTY-NOTICES.txt` for NuGet updates; merge PRs that share a lock file one at a time (the ruleset requires up-to-date branches); bump the Playwright image by digest with `@playwright/test`; run the icon subset for `material-symbols`; change `docs/BASE_IMAGES.md` with an image tag.
  - nginx: merge even minors (stable branch), close odd ones.
  - CodeQL alerts.
  - The CI runs on `main`, and the deploy and release-check runs.
