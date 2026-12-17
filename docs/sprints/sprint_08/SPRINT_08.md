# Sprint 08 — The three write paths into the directory (M6 complete)

> **Status:** done (2026-12-16; plan of 2026-12-04) except S8-06 (waits for the bucket), the stretch tasks S8-28 and S8-29, the tasks on arrival S8-30 and S8-31, and the floating S7-18 — output of Phase 3, step 11 ("Sprint planning") of `ai_development_process.md`, created with the skill *Product Management/sprint-planning*.
> **Based on:** `ROADMAP_v10.md` (M6, G-P, G-R), `TECH_DEBT_v7.md` (final version of 2026-12-04: §3, §5 with the duties of the step-6 write paths, §6, §7, §8, §9.1 – §9.3), `TECHNICAL.md`, the highest versions of TESTING (§4.1 – §4.3, §4.5, §6, §7 journeys J2, J3, J4, J7, §9 step 6, §12.4), ARCHITECTURE (§4.3 – §4.6, §5.5, §7.1, §7.2, §8.1, §9.3, §12 step 6, §16.5 O-25 – O-33), SPEC (R-PUB-*, R-CTR-*, R-VEN-01 – R-VEN-07, R-CAN-01, R-ENT-11, R-ADM-02, §7.3, §8.4, §14), the Design handoff (§4.10, §5.1, §5.2, §5.3), the Figma mapping (§2: S35, S51, S53, S55), `docs/codebase/` (index `README.md`), the sprint-07 close-out and protocols in `docs/sprints/sprint_07/`, the open GitHub issues and pull requests as of 2026-12-04.
> **Language:** English. **Dates:** none by design — the sprint is described in working days (D1 … D8) and halves, not calendar dates.
> **Task prompts:** `TASK_PROMPTS.md` in this folder (one ready-to-paste prompt per task, the running order in waves and the extra prompts for parallel work).
> **IDs:** owner decisions of this sprint are `O-S8-n` (none used before). `O-S6-8` and `O-S7-14` keep their names. They are not the architecture questions `O-25` – `O-33`, which keep their names. **S7-18** keeps its ID, row and prompt in `docs/sprints/sprint_07/` (O-S7-14); S7-30 and S7-31 continue here as S8-30 and S8-31.

---

## Sprint 07 in one paragraph (carried in)

Every P0 task except the floating S7-18 and both stretch tasks were done in about **5 development days** (62 points; close-out in `SPRINT_07.md`). M5 is closed. The pilot candidate is ready on the development side: staging runs `main` from CI on a reset database with closed ports, correct public addresses and a health route; the backup checks its dumps, alerts and copies off-host; lock and copy are atomic; the dark theme is released; a release check stops placeholders. The directory has its core and its read side: products, immutable entry versions through one factory with redaction, the identity resolver, seeded entries, the search S40, the product page S41 and the entry detail S42 with the comparison against a criteria list. `CODEBASE_v1.md` is split into `docs/codebase/` (S7-04). Carried in: **S7-18** floats until the tester's pass; the backup's staging rehearsal waits for the owner's bucket (#455 part b); one unit test is flaky (#498); the axe suppression list has one entry (#502); a tab in use does not notice another user (#484); the legacy directory still runs beside S40 – S42, unlinked; no write path exists yet, so nothing real can enter the directory; the 2026.1 priorities (O-1/K-1) are still open, so the legacy filter stays (O-S4-3).

---

## Sprint goal

**Everything can enter the directory through the one factory: an organisation publishes a product from its project and can update or withdraw the entry, a person writes an experience report or asks for a missing product, a vendor or auditor publishes a test result — with profiles, consent, withdrawal with content purge, „Merken“ and the product-identity administration; the legacy directory is gone and M6 is finished. Beside it, the last pilot items that need no outsider are closed.**

The sprint is one **server line in the Directory module** (publication, withdrawal, reports and requests, vendor publication, administration — one migration branch at a time, each task carrying two-signal and privacy invariants) with the **screens following in parallel windows**. Contributor profiles (IdentityAccess) and the debt tasks run beside the line. Three tasks wait for outside input and start on arrival: S7-18 (tester), S8-30 and S8-31 (priorities of 2026.1); S8-06 needs the owner's bucket.

### Success criteria

- [ ] **Reliable base:** the cause of the flaky unit test named and fixed (#498); the E2E stack runs in its own `E2E` environment (#506).
- [ ] **Flow B (M6.2):** publish from S34 through S35 with its blocked states, product assignment, content check, profile choice and confirmation; update only under the original profile; withdraw through S36; the changed-since hint; **SIG-10, PUB-09, PUB-15, TEN-10, MOD-04, MOD-06** (republication part) `active`; **J2 complete** (publication) green on all five browser projects.
- [ ] **Flow D (M6.3):** contributor profiles S50, experience report S51 with the optional assessment, product request S52, my contributions S53 with „Beitragen“ back in the navigation; withdrawing a report purges its content; **PUB-03, PUB-04, PUB-16, PRV-09, PRV-10** `active`; **J3** green.
- [ ] **Flow E (M6.4):** S55 with its five steps, consent, the preview with the real entry card, republish from S53; **PUB-05, PUB-08** `active`; **J7** green.
- [ ] **All three paths go through `PublishedEntryFactory`** and the shared resolver (ARC-07 counts three callers; PUB-07 "same candidates" test); republication and withdrawal hold a row lock on the entry; a withdrawal or purge reaches public readers within the decided cache age (TD-106).
- [ ] **„Merken“ (M6.7):** a directory product becomes a candidate from S32 and from S41, once per project; the name-match hint on S33.
- [ ] **Identity administration (M6.8):** S81 for `PlatformAdmin` — product requests accepted or rejected with a mail to the requester, duplicates merged, every action logged; directory reads fold a merged product into its target.
- [ ] **Account and data (M6.3d):** deleting an account detaches its profiles and handles its entries and reports by the rules; the export has `contributions`; **PRV-07** complete, **PRV-06** decided with the legal placeholder.
- [ ] **Legacy directory gone (M6.6d):** `/products`, `/product/:id`, `withProducts()` / `withFavorites()`, `ProductsController` (ARC-05 without exception), the last `LiveAnnouncer` call, #82 closed; the comparison journey **J4** exists (#515); **DIR-03** and the deferred invariant parts of step 6 `active` (M6.9d); **milestone M6 closed**.
- [ ] **Pilot items without outsiders (GP.f):** #467, #468 and #502 fixed, the axe suppression list empty; a tab in use notices another user (#484) and says why the page changed (#487); organisation switch announced (TD-66); dates on S40 – S42 in the server's time zone (TD-108).
- [ ] *On arrival:* the backup rehearsed on staging and #455, #517 closed (S8-06); S7-18; release 2026.1 active and the legacy filter removed (S8-30, S8-31).
- [ ] Every new page in `reflow.spec.ts` (A11Y-09) and covered by axe in both appearances.

---

## Capacity

| Person | Available | Assumed capacity | Notes |
|---|---|---|---|
| Philipp | 8 development days (2 weeks × ~4 days) | **~90 points** | Outside these days: the decisions below, UX copy keys and Figma frames (TD-79, TD-80), the bucket and alert address (TD-92), the tester, WERTE.IT (legal texts), the project team (2026.1), disk space (TD-74) |
| **Total** | **8 days** | **~90 points** | |

**Basis:** sprint 05 ≈ 16, sprint 06 ≈ 13, sprint 07 ≈ 12 points per development day; sprints 05 – 07 delivered 62 – 79 points in about five days each. The capacity stays at ≈ 11 per day: the write paths are the most rule-laden code of the product, they share one module's migrations, and seven new screens and two dialogs need UX keys and Figma comparison.

**Planned load:** **66 points committed (73 %** of the assumed capacity): M6 58.5 (packages 50: M6.2 13, M6.3 13, M6.4 13, M6.7 3, M6.8 5, M6.9 3; debt rows 8.5: M6.3d 2, M6.6d 3, M6.9d 1, M6.10d 2.5), G-P 4.5 (GP.f 4, GP.2d 0.5 — the latter gated on the owner's bucket), general debt 3 (5 %). + **3 points stretch** (production workflow, `SECURITY.md`, Prettier). Not counted: **S7-18** (4, floating), **S8-30** and **S8-31** (≈ 8, on arrival).

---

## Sprint backlog

Points use the roadmap scale; task estimates add up to the package estimates of `ROADMAP_v10.md`, debt items use the register's sizes. One task ≈ one Claude Code session and, as a rule, one pull request; a task may be split if its plan shows more than one session. Order = recommended working order (Sequence below). Invariants per task are a **proposal**; Claude Code confirms them against TESTING §4 and §9 in its plan.

### P0 — committed (66 points)

#### Debt first — 3 points general, 4.5 points G-P, 0.5 point M6

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S8-01 | **Name the cause of the flaky unit test** `UsageEventBackgroundWriterTests.Write_StoreThrowsUnexpectedly_DropsThatBatchAndKeepsRunning` (#498): failed in 3 of 5 local runs of the full unit suite, never in CI | 0.5 | The cause named (test or product); fixed without a sleep or a retry; 20 consecutive local runs of the unit suite green; #498 closed |
| S8-02 | Quick wins in one PR (TD-95, TD-104, #479, TD-96): the host's Identity package and global usings if unused; dead Sass in `_theme-colors.scss`; `WaitForLockWaitersAsync` once in the integration infrastructure; compose passes `Email__Smtp__Host`/`__Port` from `SMTP_HOST`/`SMTP_PORT`; an advisory lock in the catalog importer; the deploy hook step prints `curl`'s exit code; registration and its token in one transaction | 1 | #479 closed; a test for the importer lock; every stack still starts; no behaviour change besides these |
| S8-03 | Accessibility defects found without the tester (GP.f) per **O-S8-1**: S80 after a repeated 5xx gets title, focus and announcement (#467); the session warning at 400 % zoom is readable by keyboard and its entry leaves `e2e/support/axe-suppressions.ts` (#502); the appearance switch under reduced motion no longer ripples (#468) | 1.5 | #467, #468, #502 closed; the axe suppression list is empty (TESTING §12.4); a regression test per defect |
| S8-04 | The E2E stack gets its own `E2E` environment (#506, M6.10d): every `IsDevelopment()`-only site checked (Swagger, `RebuildDatabase`, `appsettings.Development.json`, the seeders, the test clock), a soft-deleted seeded user no longer breaks the next start, the start-up refusal of default public addresses is exercised | 0.5 | #506 closed; E2E green on all five browser projects in CI; SEC-06 cases follow |
| S8-05 | A tab in use notices another user (GP.f) per **O-S8-2**: a per-answer user marker that the client compares, so the tab ends the previous user's in-memory data like the probe case of S7-12 (#484); the notice why the page changed (#487) and the announcement of an organisation switch outside S21 (TD-66) with the owner's keys | 1.5 | #484, #487 closed; ARCHITECTURE records the marker; unit tests and one E2E with two contexts; SEC-07, SEC-08 stay green; TD-66 leaves S7-18 |
| S8-06 | **Gated — after the owner's bucket, data processing agreement and alert address:** backup part b and the staging leftovers (GP.2d, GP.f; #455, #517, TD-110) with the owner at the server: `OFFSITE_S3_*` and `ALERT_EMAIL_TO` set, the restore rehearsed on staging and recorded, the second larger dump confirmed, the settings not yet checked on the server, `pg_trgm`, the monitoring choice of #469 per **O-S8-3** | 1 | #455, #517 closed (#469 decided); the rehearsal protocol in this folder; `TECHNICAL.md` §6, §7 updated |
| S8-07 | Dates on S40 – S42 and in the signal components in the server's 🔧 `App:TimeZone` through one shared client formatter fed by the API's settings (TD-108, GP.f) | 0.5 | A test with the browser in another zone shows the same day as the server and the export |
| S8-08 | Dependabot weekly batch: #493 (Npgsql EF 10.0.4 in the Directory module) and whatever the weekly run opened, one at a time; check that the ignores of S7-03 held (Serilog.AspNetCore 11, Sinks.Postgresql.Alternative 4.4+) | 0.5 | Each PR merged by the owner or closed with the reason; notices regenerated |
| S8-09 | Documentation session, **last**: the drift of sprint 08 in TESTING, SPEC (§13, §14 new keys), ARCHITECTURE (§16.5 closed questions, ADR-013 rule of S7-03 P2), Handoff (screens as built), Figma mapping; `CLAUDE.md` gets room again (S7-04 P4); `TECHNICAL.md` §8.2 gains the queries for published against private entries and the growth of the two channels (S6-30 P8) | 1 | Headers name current versions; `check-figma-links` and `check-invariants` green; `CLAUDE.md` at most 38 000 characters; the metric queries tested like the others |

#### M6.2 Publication from a project (Flow B) — 13 points (2 of them in S8-11)

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S8-10 | **Flow B, server:** Workspace publishes a candidate through `IPublicationGateway` into `PublishedEntryFactory` — blocked while the test status is „Nicht bekannt“ or the project has no list (SIG-10, PUB-14 → 422), product assignment through the shared resolver or a new product (PUB-07; skipped when the candidate is linked), scope and levels from the project's copy, profile choice (PUB-09), `clientRequestId` (PUB-06), republication only under the original profile (PUB-15) with a **row lock on the entry**, `PublicationError` mapped to fields and problem types and `RequestConflict` to 409, the published state and the changed-since facts on the candidate views (R-PUB-09) | 4 | R-PUB-01 – R-PUB-07, R-PUB-09 met on the server; **SIG-10, PUB-09, PUB-15** `active`, PUB-06 and PUB-11 parts of Flow B; redaction sentinels through the real path (PRV-01, PRV-02); two republications at once → one 409, no 500; TEN-05 rows for the new endpoints |
| S8-14 | *(split 2026-12-08: **S8-14a** the endpoint of the identity matches, which step 1 needs and S8-21 had; **S8-14b** the screen)* **S35 „Im Produktverzeichnis veröffentlichen“** (Figma `2023:633` blocked, `2053:2438` step 2): entry point on S34 always enabled with `candidate.publish.cta.hint`, the two blocked states with their actions, `pa-stepper` with four steps (Produkt zuordnen, Inhalt prüfen, Unter welchem Namen?, Bestätigen), the return from editing assessments with the stepper state kept (`publish.backToPublish`), success page | 4 | R-PUB-01 – R-PUB-06 met in the UI; S35 in `reflow.spec.ts`; compared with the frames; step change focuses the step heading; axe in both appearances |
| S8-15 | The publication card of S34 (`candidate.published.*`, „Eintrag aktualisieren“, `candidate.published.otherProfile`, the changed-since hint), update mode of S35, **withdraw dialog S36** (also used by S53), the published entry of a removed candidate (second half of WSP-04, R-CAN-09); **journey J2 complete** | 3 | R-PUB-07 – R-PUB-09 met; **WSP-04** complete; J2 (blocked → status set → publish → visible on S41 → update → withdraw) green on all five browser projects, keyboard only (A11Y-02) |

#### Withdrawal for every kind — 3.5 points (M6.2 2, M6.3 1, M6.10d 0.5)

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S8-11 | **Withdrawal, server, for entries of every kind and for reports:** only the user linked to the publishing profile (and for project entries Owner/Editor under that profile) withdraws (TEN-10); a withdrawn entry is never republished, the next publication creates a new entry (MOD-06 republication part, MOD-04); withdrawing a report withdraws the consent → `ContentPurge` nulls narrative, AT context, version and assessment notes on all versions in the same transaction and leaves a tombstone (PRV-10; timing 🔧 ⚖️); the row lock shared with republication; public answers follow the cache age of **O-S8-4** (TD-106, #516); the read side hides withdrawn entries and shows tombstones only where SPEC says | 3.5 | R-PUB-08 (server), R-CTR-06 met; **TEN-10, MOD-04, MOD-06** (republication part), **PRV-10** `active`; a withdrawal during a republication leaves a consistent entry (deterministic test); #516 closed; a withdrawn entry and a purged report in the seeder |

#### M6.3 Contributions (Flow D) — 13 points (1 of them in S8-11) + M6.3d 2 points

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S8-12 | **Contributor profiles, server and S50:** create and list the user's profiles — display name ≤ 60, unique case-insensitively across all profiles after trim and NFC normalisation, kind (individual / institution / vendor / auditor), confirmed e-mail required, no organisation needed, several profiles per user never linked publicly; S50 per Handoff §5.3 with `contribute.profile.name.hint`; the profile chooser component S35, S51 and S55 share | 3 | R-CTR-01 met; **PUB-04**, the identity part of **PRV-04** `active`; S50 in `reflow.spec.ts`; two names differing only in case, spaces or composition collide |
| S8-13 | *(split 2026-12-08: **S8-13a** the experience report — no migration; **S8-13b** the product request with its Directory migration and rate limit, and the read of the criteria a report may assess, which S51 needs — both built; the requester of a product request is the account, owner decision S8-13 2 (a))* **Flow D, server:** experience report through the factory — only for existing products (PUB-03), narrative ≤ 5 000 required, AT context and version optional, app types optional, the consent with its text version stored ⚖️ (PRV-09), optional assessments of single criteria validated against the stated app types (CAT-15), only assessed criteria stored, `clientRequestId`, the rate limit of SPEC §7.3; product request (S52): name, vendor, optional website, stored for S81 | 3 | R-CTR-02 – R-CTR-04 met on the server; **PUB-03, PUB-16, PRV-09** `active`; API-05 for contribution; reports appear only under „Erfahrungsberichte“, without counts (SIG-06 stays green) |
| S8-16 | *(split 2026-12-09: **S8-16a** S51 with its criteria list, the entry point and the thanks on S41, S51 in `reflow.spec.ts`; **S8-16b** S52 with `directory.empty.suggest`, S52 in `reflow.spec.ts` and journey J3; owner decisions S8-16 1 (a) – 8 (a): S51 signed in only, four new UX keys — U228 – U231 of UX copy v59)* **S51 „Erfahrungsbericht“** (Figma 360 `2136:4005`, `2136:4187`, desktop `2026:1036`, error `2039:1803`) with the profile chooser, the optional assessment list (K6, grouped by product part, searchable), the consent checkbox, validation on submit with the error summary; **S52 product request** per Handoff §5.3 from S40's empty state and from S51, with `contribute.productRequest.sent` | 3 | R-CTR-02 – R-CTR-04 met in the UI; S51 and S52 in `reflow.spec.ts`; compared with the frames; **journey J3** green (keyboard variant, A11Y-02) |
| S8-18 | **S53 „Beitragen – Meine Beiträge“** (Figma `2056:2334`): the list endpoint of all contributions of the account across its profiles, with status, view, withdraw (S36) and, for test results of vendor or auditor profiles, republish → S55; entries published from projects under the user's profiles; „Beitragen“ back in the main navigation | 3 | R-CTR-05 met; `pa-contribution-item` per Handoff §4.10; S53 in `reflow.spec.ts`; withdrawn items stay with status and date |
| S8-24 | **Account deletion and data export for step 6 (M6.3d):** deleting an account removes its contributor links, detaches its profiles, and treats its entries and reports as SPEC and ARCHITECTURE say (reports purged — PRV-06, ⚖️ placeholder; project entries stay under the detached profile); the export section `contributions` | 2 | **PRV-07** complete; **PRV-06** `active` or its ⚖️ part recorded as the legal review's; TEN-11 deletion tests cover profiles, entries and reports |

#### M6.4 Vendor and auditor publication (Flow E) — 13 points

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S8-17 | *(split 2026-12-09: **S8-17a** the publication and the republication — built, no migration; **S8-17b** the preview projection of the real entry card — built, `S8-17b_flow_e_preview.md`. Owner decisions S8-17 1 (a) – 6 (a) in `S8-17_flow_e_server.md`)* **Flow E, server:** a vendor or auditor profile publishes a test result without organisation or project (PUB-04, PUB-08): product by resolver match or new (PUB-07), vendor, website, use cases and app types with the exclusions of S10 (context „vom Anbieter angegeben“, PUB-11), tested yes/no with at least one evidence per procedure and no date in the future (PUB-02), optional assessments — none, or all criteria in scope with `Unknown` where empty and product parts required (PUB-12, PUB-14), the consent record ⚖️ (given by, on behalf of, date, how; PUB-05, PRV-08), the preview projection of the real entry card, `clientRequestId`, republish under the same profile with the consent never carried over (PUB-15) | 4 | R-VEN-01 – R-VEN-07 met on the server; **PUB-05, PUB-08** `active`; API-05 for vendor publication; a skipped step 3 gives an entry without assessment rows (`signals.fulfillment.none`) |
| S8-19 | **S55 steps 1 – 3** (Figma step 1 `2145:3653`, step 2 `2145:4312`, error `2039:1644`, 320 px `2039:2739`): only for vendor or auditor profiles, otherwise profile creation first; product name with matches (radio), vendor, website, use cases, app types with exclusions; tested yes/no with evidence cards; the optional criteria step with product parts and K6 | 4.5 | R-VEN-01 – R-VEN-04 met in the UI; step change focuses the step heading and updates `pageTitle.vendor.step`; S55 in `reflow.spec.ts` (incl. 320 px); compared with the frames |
| S8-20 | **S55 steps 4 – 5 and republish** (Figma step 4 `2027:1125`): consent (never prefilled), the preview with the real entry card K1 – K4, profile choice, submit, `vendor.success`; update mode from S53, prefilled except the consent; **journey J7** | 4.5 | R-VEN-05 – R-VEN-07 met; J7 green on all five browser projects; axe in both appearances on every step |

#### M6.7 „Merken“ — 3 points

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S8-21 | *(split 2026-12-10: **S8-21a** the server — adding and linking a directory product, once per project, `directoryProduct` on the candidate; **S8-21b** the three screens, UX copy v61 and the E2E cases; owner decisions S8-21 1 (a) – 4 (a) in `S8-21a_merken_server.md`)* „Merken“: `POST /projects/{id}/candidates { softwareProductId }` with name, vendor and website prefilled and once per project (409 with its message); „Aus dem Produktverzeichnis übernehmen“ in S32's add-product menu with a search like S40; „Zu einem Projekt hinzufügen“ on S41 for Editors and Owners with a chooser of the active projects of the active organisation; the hint `candidate.form.name.match` on S33 through the name-match endpoint `…/identity-matches` *(the endpoint moved to S8-14a, 2026-12-08)* | 3 | R-CAN-01, R-ENT-11 and the hint of R-CAN-02 met; TEN-05 rows; E2E: add from S41 and from S32, second add refused |

#### M6.8 Product-identity administration — 5 points

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S8-22 | *(split 2026-12-10: **S8-22a** the product requests — policy and TEN-06 rows, list, accept, reject, the e-mails, the administration log with its Directory migration, the identity read S51 needs — built, `S8-22a_s81_requests.md`; **S8-22b** the merge, the folding of every directory read, the redirect of a duplicate's address and the seeded merged product — built, no migration, `S8-22b_merge_folding.md`. Owner decisions O-S8-5 (a) and S8-22 2 (a) – 7 (a) in `S8-22a_s81_requests.md`)* **S81, server** for `PlatformAdmin`: list the open product requests; accept → creates the product through the resolver and mails the requester with the link to S51 for it; reject with reason → mail; merge a duplicate into its target (`MergedIntoId`, chains followed) — every directory read then folds the duplicate's entries into the target (S7-25 P4); every action stored with user and timestamp per **O-S8-5** | 3 | R-ADM-02 met on the server; PUB-07 stays green; **TEN-06** for `PlatformAdmin`; the mails in the Mailpit tests with the `email.*` texts; a merged product in the seeder |
| S8-23 | **S81, client** from Angular Material defaults (Handoff §5.3) with the `admin.*` keys: the request list with accept and reject (reason), the merge action with a product search and a confirmation; reachable only with the role | 2 | R-ADM-02 met in the UI; S81 in `reflow.spec.ts`; a user without the role gets the 403 page |

#### M6.6d, M6.9, M6.9d, M6.10d — 8.5 points

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S8-25 | **The legacy directory goes (M6.6d):** `/products`, `/product/:id`, `/favorites`, `withProducts()` / `withFavorites()` and the root store's `loadProducts()`, `ProductsController` and the commented-out `FavoritesController`, the legacy product DTOs, `[Produces]` / `[ApiVersion]` and `AssumeDefaultVersionWhenUnspecified` with its `#pragma`, the last `LiveAnnouncer` call, the snackbar as error channel of those screens, `e2e/smoke/stack.spec.ts` rewritten onto the new directory, the legacy TODOs, #82 R4 | 3 | **ARC-05** without exception; #82 closed; no legacy product route, store or controller left; the legacy tables dropped or their removal recorded with the reason; every E2E project green |
| S8-26 | **Contracts and deferred invariant parts (M6.9, M6.9d)** after the three paths: ARC-07 counts the three callers of the resolver and the factory; a test per path that scope and allowed levels come from the catalog (`ScopeRatings.ScopeCriterionOf`); the two-signal contracts over entries created by each path; PUB-07 "same candidates"; TEN-06 for `CatalogEditor` and `PlatformAdmin` with their users in the Tenants fixture; API-05 for publication and contribution; the PRV-04 endpoint scan; PRV-02 client cases tagged; DIR-03; R-SHL-03's switch test for projects and the compare select | 4 | Every step-6 invariant of TESTING §9 is `active` or its deferred part is named with its step; `check-invariants` green; no test bypasses the factory |
| S8-27 | **M6 follow-ups (M6.10d):** the comparison E2E on S41 and S42 with an organisation and list of its own — journey **J4** (#515); the `CookieSessionTests` case for the signed-in `no-store` of the product page; the R-PRJ-05 invariant of an archived project; same-named lists told apart in S31's select, S32's dialog and the compare select per **O-S8-6** (#482) | 1.5 | #515, #482 closed; J4 green on all five browser projects |

### P2 — stretch (3 points, only if P0 is done)

| ID | Task | Pts | From |
|---|---|---:|---|
| S8-28 | Production deploy workflow (G-R, GR.2 part) per **O-S8-7**: like the staging workflow, but only for a commit with green CI, the commit named in the images and proven by the smoke check (#480), the production sender as a placeholder default with its release check (#481), base images by digest with the tag in a comment (TD-105) | 2 | ROADMAP G-R; TECH_DEBT_v7 §9.2 |
| S8-29 | `SECURITY.md` for private vulnerability reports (S6-30 P6); Prettier enforced per **O-S8-8** (TD-77): one formatting PR on a quiet `main`, then a stage-1 check | 1 | TECH_DEBT_v7 §9.2, §6 |

Stretch items are pulled in order; if one is started but not finished, it goes back to its backlog as a whole. S8-29's formatting PR runs only when no other branch is open.

### On arrival — not counted

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S7-18 | *(floating, O-S7-14; row and prompt in `docs/sprints/sprint_07/`)* Fixes after the tester's pass | 4 | No open issue labelled `a11y` + `blocker`; #311 closed |
| S8-30 | *(was S7-30)* Release 2026.1 with the project team's priorities, rationales, titles and short descriptions, read from the filled Excel file (`ProcureAccess_Prioritaeten_Kriterienkatalog_2026_1.xlsx`: sheets Kriterien, Abweichungen, O-14, O-16): into the release folder, validated, imported and activated in development, E2E where intended and staging (M2.3) | ≈ 5 | Every criterion has a catalog-default priority with rationale; the release activates; #299 decided; O-1, K-1, K-6, O-14, O-16 closed in SPEC §13 |
| S8-31 | *(was S7-31)* Legacy removal (milestone "Legacy removal (2026.1)"): the legacy filter `/filters` and its guard, CAT-10 with its seed and tests, `marked` / `ngx-markdown` (O-32), the M2 group of `LEGACY_EXCEPTIONS` (#158), #52, the procedure keys served by the API (TD-70) | ≈ 3 | #52 and #158 closed; `LEGACY_EXCEPTIONS` empty; J1 runs on the active release only |

---

## Sequence

| Phase | Days (approx.) | Tasks | Checkpoint |
|---|---|---|---|
| Start | D1 | **S8-01** first; batch S8-02, S8-07, S8-08; **S8-10** (Flow B server) and S8-12 (profiles) start; S8-03 and S8-05 once decided | **Owner decisions O-S8-1 – O-S8-8 taken**; disk space freed (TD-74); the bucket for S8-06 ordered |
| First half | D1–D4 | Server line **S8-10 → S8-11 → S8-13**; S8-14 → S8-15 after S8-10 / S8-11; S8-16 after S8-13 and S8-12; S8-04; S8-25 (legacy directory) early, alone on the client's root store | **Mid-sprint check (end of D4):** an organisation publishes, updates and withdraws an entry in the browser (J2 complete); a report can be sent through the API; profiles exist (≈ 30 points) |
| Second half | D5–D8 | Server line **S8-17 → S8-22**; S8-18 after S8-11 and S8-13; S8-19 → S8-20 after S8-17; S8-21; S8-23 after S8-22; S8-24; **S8-26** and S8-27 after the three paths; **S8-09 last** | M6 exit: J2, J3, J4, J7 green; the step-6 invariants active; the legacy directory gone; milestone M6 closed |
| Buffer | remaining | stretch S8-28, S8-29; S8-06, S7-18, S8-30, S8-31 on arrival | – |

**Parallel work:** after S8-01, up to three sessions in separate worktrees (`claude --worktree s8-nn`); the waves are in `TASK_PROMPTS.md`. Limits: **EF migrations** — one open branch per context (Directory: S8-10 if it adds columns, S8-11, S8-13, S8-17, S8-22; IdentityAccess: S8-12, S8-24; Workspace: S8-10, S8-21); **one local E2E stack** at a time (TD-74); **files in common** — S34 and the candidate views (S8-14 → S8-15 → S8-21), the profile chooser (S8-12 before S8-14, S8-16, S8-19), S36 (S8-15 before S8-18), the main navigation and the root store (S8-25, S8-18), `reflow.spec.ts` (1 225 lines: every screen task adds its page — rebase, never rewrite), `package-lock.json` (S8-08 alone), the workflows (S8-02, S8-28).

---

## Dependencies

| Item | Depends on | Status |
|---|---|---|
| every task | S8-01 merged or its cause named | internal |
| S8-03 | **O-S8-1** | Philipp, D1 |
| S8-04 | disk space for a local E2E run (TD-74), or CI only | Philipp |
| S8-05 | **O-S8-2** (marker, two UX keys) | Philipp |
| S8-06 | the EU bucket, the data processing agreement, `ALERT_EMAIL_TO` (TD-92 part b); **O-S8-3**; the owner at the server | Philipp |
| S8-10 | nothing (first of the Directory line); S8-12's profile endpoints for the profile choice — S8-10 may use the profiles of S4-25 until S8-12 is merged | internal |
| S8-11 | S8-10 (shared row lock); **O-S8-4** | internal / Philipp |
| S8-12 | nothing (IdentityAccess) | internal |
| S8-13 | S8-11 (one Directory migration branch), S8-12 | internal |
| S8-14 | S8-10, S8-12 | internal |
| S8-15 | S8-14, S8-11 | internal |
| S8-16 | S8-13, S8-12 | internal |
| S8-17 | S8-13 (Directory branch), S8-12 | internal |
| S8-18 | S8-11, S8-13, S8-15 (S36) | internal |
| S8-19 | S8-17, S8-12 | internal |
| S8-20 | S8-19, S8-18 (republish entry point) | internal |
| S8-21 | S8-15 (candidate views settled); S8-21b after S8-21a | internal |
| S8-22 | S8-17 (Directory branch), S8-13 (requests); **O-S8-5** | internal / Philipp |
| S8-23 | S8-22 | internal |
| S8-24 | S8-11, S8-12, S8-13 | internal |
| S8-25 | nothing; before S8-18 if both touch the navigation, otherwise rebase | internal |
| S8-26 | S8-10, S8-13, S8-17, S8-22 | internal |
| S8-27 | S8-25 (no legacy route in the specs); **O-S8-6** | internal / Philipp |
| S8-28, S8-29 | **O-S8-7**, **O-S8-8**; every P0 task | Philipp |
| S7-18 | the tester's pass | tester |
| S8-30 | the filled Excel file (O-1/K-1) | project team |
| S8-31 | S8-30 active where intended | internal |
| S8-09 | every other P0 task | internal |
| **EF migrations** | Directory (S8-10 → S8-11 → S8-13 → S8-17 → S8-22), IdentityAccess (S8-12 → S8-24), Workspace (S8-10 → S8-21): one open migration branch per context | internal |
| **Invariant flips** | almost every M6 task: the later PR rebases and renumbers its TESTING version | internal |
| **UX copy and Figma** | new keys the tasks will ask for (SPEC §14: the 409 of „Merken“, S81, the notices of S8-05, #482) — the task proposes, the owner confirms (TD-79); frames for S36, S50, S52, S81 do not exist (TD-80, Handoff §5.3) | Philipp |
| Outside the sprint | The tester's pass; the bucket and the alert address; legal texts and the O-6 channel (TD-29); the BIT inklusiv permission (TD-53); the 2026.1 priorities with O-14 and O-16; the legal review O-4 for the ⚖️ texts of Flows D and E; disk space (TD-74) | Philipp, tester, WERTE.IT, project team |

### Owner decisions for this sprint

| # | Decision | Needed by | Claude's proposal |
|---|---|---|---|
| O-S8-1 | #502: how the session warning becomes readable at 400 % zoom; #468: the appearance switch under reduced motion | S8-03 | #502: one scroll for the whole panel with the actions inside it; #468: suspend transitions while `AppearanceService` switches |
| O-S8-2 | #484: a per-answer user marker so a tab in use notices another user (an ARCHITECTURE decision); the wording of #487 („why the page changed“) and of TD-66 („Organisation gewechselt: {{name}}“) | S8-05 | A response header with an opaque, per-session user marker on authenticated answers, compared by the interceptor; a mismatch is treated like S7-12's probe case. Keys: `shell.session.otherAccount` „Sie wurden in einem anderen Tab mit einem anderen Konto angemeldet. Die Seite wurde neu geladen.“ and `shell.org.switched` „Organisation gewechselt: {{name}}“ |
| O-S8-3 | TD-92 part b: the bucket (provider, EU region), the data processing agreement, `ALERT_EMAIL_TO`, a date for the rehearsal; #469: the limit on the public `/health/ready` | S8-06 | #469 (b): the outside monitor asks only `/health/live`; `/health/ready` stays for the host |
| O-S8-4 | TD-106 (#516): the cache age of public directory answers once withdrawals exist | S8-11 | 🔧 `max-age=300` for the product page and entries, the search stays at an hour; withdrawn or purged content is never served to signed-in readers (`no-store` there already) |
| O-S8-5 | R-ADM-02 "every action is logged with user and timestamp" and TD-43: a stored log for S81's actions, and whether role grants and revokes join it | S8-22 | A stored, append-only administration log in the Directory module for accept, reject and merge; role changes stay console-logged until step 7 (M7, TD-43) · **Decided 2026-12-10 (S8-22): (a), as proposed** |
| O-S8-6 | #482: how two saved lists with the same name are told apart in selects | S8-27 | The date of the last change after the name, „{{name}} (geändert am {{date}})“, only when names collide |
| O-S8-7 | Production (stretch): #481 the placeholder sender default; TD-105 base images by digest; `PRODUCTION_URL` as a repository variable (S7-14 P1) | S8-28 | `noreply@procureaccess.invalid` as default, the real sender only through the deployment; digests with the tag in a comment, checked by `check-base-images.mjs`; (a) as built |
| O-S8-8 | TD-77: enforce Prettier or drop the config (stretch) | S8-29 | Enforce: one formatting PR on a quiet `main`, then a stage-1 check |
| O-S8-9 | **O-33** „Mit Konformitätsbericht“ (R-DIR-02): the checkbox to P1 with the report upload (M7.3), or `ConformanceReport` before the release | S8-09 (SPEC), G-R | Move the checkbox to P1 with M7.3; S40 keeps no dead filter |
| O-S8-10 | Reports: can an experience report be updated, and are earlier report versions readable anywhere (S7-27b P2) | S8-13, S8-18 | No update in v1: a report is withdrawn and written anew; earlier versions are not shown · **Decided 2026-12-08 (S8-13): as proposed**; the same profile may publish a second report about the same product while the first is visible (S8-13 decision 1 (a)) |
| O-S6-8 | "Release 2026.1 active" as a G-P gate criterion (carried) | gate check at the sprint review | Yes |
| — | Kept until pilot feedback: TD-107 (no rate limit on the directory search), TD-98, `RateLimits:Invitation`, UX-O11; usage events keep the UTC day; the S42 compare select and the repeated region names (S7-28b P3, S7-29 P2) | pilot | keep |
| — | The other rows of TECH_DEBT_v7 §6: O-27/TD-62, O-29/TD-90, O-32, TD-93, TD-79, TD-80, TD-82, TD-81, #377, TD-69 | when their task or the legal review needs them | see TECH_DEBT_v7 §6 |
| — | Priorities, rationales, titles of 2026.1 (O-1, K-1, K-6); O-14, O-16; the criteria-suggestion channel (O-6); legal texts; the BIT inklusiv permission — project team, WERTE.IT | G-P; O-6 before G-R | — |

---

## Risks

| # | Risk | Impact | Mitigation |
|---|---|---|---|
| R1 | Three write paths, withdrawal and administration share one module and its migrations | The server line decides the sprint length; a slip leaves M6 open | One attended line in a fixed order; the screens in parallel windows; mid-sprint check at D4; if the line slips, Flow E's screens (S8-19, S8-20) and S81 move to sprint 09 before anything else |
| R2 | The first real path into public data | Private workspace data, an identity or a fulfilment score becomes public | The factory stays the only constructor; redaction sentinels through every real path; S8-26's contracts; the strongest model for the server tasks |
| R3 | Republication and withdrawal race (S7-22 P1) | A 500, or a withdrawn entry with a new current version | The row lock on the entry in S8-10 and S8-11, with deterministic tests; a TEN-02 allow-list entry for the raw SQL |
| R4 | ⚖️ texts and rules of Flows D and E are placeholders until O-4 (consent texts, purge timing, account deletion) | Rework after the legal review | Implement as written; consent-text version stored; timing 🔧; never change a ⚖️ text; no public directory before G-R |
| R5 | Seven screens and two dialogs; four without a Figma frame; new UX keys | Review rounds, tasks waiting for keys | Handoff §5.3; tasks stop with a proposed key; the owner confirms in batches |
| R6 | Removing the legacy directory while new screens land in the same store and navigation | Merge conflicts, broken smoke test | S8-25 early and alone on those files; the smoke spec rewritten in the same PR |
| R7 | Outside input does not arrive (tester, bucket, priorities) | The pilot gate stays closed although the sprint is done | S7-18, S8-06, S8-30, S8-31 are on arrival and uncounted; the gate criteria checked one by one at the review |
| R8 | Local E2E unreliable (TD-74) while four journeys are written | Journeys verified only in CI, slow feedback | Free disk space first; one local E2E stack; the journey tasks get the stack |
| R9 | `CLAUDE.md` has no room; `reflow.spec.ts` and TESTING grow with every task | A task cannot record a rule; rebase conflicts | Rules go to `docs/codebase/` unless they apply everywhere; S8-09 makes room; the later PR renumbers |

---

## Definition of done (per task)

- [ ] Code merged into `main` through a pull request; self-review with the code-review checklist (CLAUDE §6.7) done, findings sorted per CLAUDE §6.8.
- [ ] CI pipeline green (required checks on `main`, incl. CodeQL; the branch up to date, ruleset since 2026-12-02).
- [ ] Tests for invariants carry `INV:<ID>` and the `Invariant` trait (TESTING §8.1); invariants flipped to `active` in the next TESTING version, deferred parts recorded there.
- [ ] UI strings only by key (`node scripts/check-i18n.mjs --write` for areas in `AREAS`); new pages join `reflow.spec.ts` and the axe runs in both appearances; no new entry in `e2e/support/axe-suppressions.ts`; their icons are in the icon list; screens with a Figma frame compared with it.
- [ ] `node scripts/check-invariants.mjs`, `node scripts/check-figma-links.mjs`, `node scripts/check-i18n.mjs` and `reuse lint` green; OPS-03 green for every new migration.
- [ ] New files carry SPDX headers; no secrets committed; licences of new dependencies checked (CLAUDE §10) and approved by the owner.
- [ ] Documentation touched by the change updated: `docs/codebase/` (the section in the file of the area, its row and summary entry in `README.md`, `layout.md`), `TECHNICAL.md` for anything an operator must know, `CLAUDE.md` only for a rule, command or convention that applies across the codebase, ARCHITECTURE, SPEC §13 and §14, Figma mapping; register items closed by the PR named in it.
- [ ] The pull request body uses a closing keyword only for issues it finishes (lesson of #236, TECH_DEBT_v7 §7).
- [ ] Protocol `docs/sprints/sprint_08/S8-nn_<topic>.md` with starting point, changes, self-review, checks and open points, as in the earlier sprints.

---

## Rhythm (relative, no dates)

| When | What |
|---|---|
| D1 | Sprint start; S8-01; the decision round O-S8-1 – O-S8-8; disk space; the bucket ordered |
| End of D4 | Mid-sprint check against the checkpoint above |
| D8 | Sprint review on staging: publish a product from a project, update and withdraw it; write an experience report and withdraw it; ask for a product and accept the request as PlatformAdmin; publish a test result as a vendor; „Merken“ from S41; the G-P gate criteria checked one by one |
| D8 | Retro (short) and process step 14: `TECH_DEBT_v8.md`; close-out below |

## Close-out (fill in at the end of the sprint)

| Item | Value |
|---|---|
| Points done (P0 / stretch) | **65 / 0** — every P0 task except S8-06 (1 point: the backup's rehearsal on staging and the staging leftovers; the bucket, the data processing agreement and the alert address are not there, O-S8-3 not taken) has a merged PR; 35 protocols in this folder, nine tasks split into a/b (S8-10, S8-13, S8-14, S8-15, S8-16, S8-17, S8-18, S8-21, S8-22). By milestone: M6 58.5, G-P 3.5, general debt 3. The stretch tasks S8-28 and S8-29 did not start (O-S8-7, O-S8-8 not taken). Not counted: S7-18 (floating), S8-30 and S8-31 (on arrival; the priorities of 2026.1 did not arrive). **M6 is done** — all three write paths go through the factory, J2, J3, J4 and J7 are green, the legacy directory is gone; the GitHub milestone stays open for #579 (keys for same-named project copies). **Not as planned:** two pull requests (#564, #567) were merged with a red stage 6, `main` stayed red from 2026-12-14 to 2026-12-16, and the sprint review on staging did not happen because staging still runs `main` of 2026-12-02 (TECH_DEBT_v8 TD-118, TD-119) |
| Development days used | **about 7** — commits on 2026-12-07, 12-08, 12-09, 12-10, 12-14, 12-15 and 12-16, a few on 12-04 (planning day) and one on 12-11 (estimate from the git history; owner to confirm) |
| Velocity for forecasting | ≈ **9 points per development day** (sprint 07 ≈ 12, sprint 06 ≈ 13, sprint 05 ≈ 16); 65 points in about seven days. Sprint 09 is planned with ~68 points of capacity for 8 days (`ROADMAP_v11.md` §6) |
| Carried over to sprint 09 (with reason) | **S8-06** (1): no bucket, no alert address — continues as **S9-25**, on arrival. **S8-28** (2) and **S8-29** (1): stretch, not started, their decisions not taken — now committed as **S9-10** and **S9-24** (G-R). **S8-30** and **S8-31** (on arrival, not counted): the filled Excel file is not back — **S9-26** and **S9-27**. **S7-18** (4, floating, O-S7-14): the tester's findings are not there; it keeps its ID. **#579** (0.5): the keys are the owner's — in S9-05. New debt for sprint 09 (TECH_DEBT_v8 §9.1, ≈ 7 points, plus #526, #543 and the guide for M6): S9-01 – S9-09 |
| Issues created / closed | **14 closed** (`TECH_DEBT_v8.md` §1): #82, #170, #467, #468, #479, #482, #484, #487, #498, #502, #506, #515, #516, #580. **17 created:** #526, #527, #528, #543, #544, #562, #577, #579, #580 from the protocols and #584 – #591 at the register review. Eight Dependabot pull requests are open (#563, #568 – #574), two of them for moderate vulnerability alerts (TD-120) |
| Changes needed in roadmap or documents | `ROADMAP_v11.md` (M6 done, G-P 30.5 of 45 with the new row GP.g, G-R 9, M7 38.5 and proposed for sprint 09, velocity, forecast). Written during the sprint: ARCHITECTURE up to v149, TESTING up to v168, SPEC up to v2.110, UX copy up to v65, `docs/codebase/` with `summary.md` and `layout-client.md` (S8-09), `TECH_DEBT_v8.md`. In this file the rows of O-S8-1, O-S8-2, O-S8-4, O-S8-6 and O-S8-9 still show the proposals; the decisions as taken are in the protocols of S8-03, S8-05, S8-11, S8-27 and S8-09 (O-S8-5 and O-S8-10 carry their decision in the row). Still open: `docs/` holds three ROADMAP versions older than v11 (v8, v9, v10 — only v10 and v11 should stay; the owner deletes v8 and v9), `CLAUDE.md` has no room for a new rule (TD-135; S9-23), the UX copy header and the owner documents of S8-09 P1 (TD-79), Figma frames (TD-80) |

**Next sprint:** `docs/sprints/sprint_09/SPRINT_09.md` — the pilot debt of sprint 08, the G-R parts that need no outsider (production workflow, `SECURITY.md`) and, if the owner accepts O-S9-1, M7 (moderation and P1) with `SPEC_v3.md` first; the legal review, release 2026.1, the backup rehearsal and the tester's fixes on arrival.
