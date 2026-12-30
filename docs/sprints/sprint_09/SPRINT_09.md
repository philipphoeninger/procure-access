# Sprint 09 — Pilot debt, the release without outsiders, and moderation with P1 (M7)

> **Status:** plan (2026-12-16); the M7 rows S9-12 – S9-22 re-estimated against `SPEC_v3.md` on 2026-12-21 (owner decision on `S9-11_spec_v3_step7.md` §14: 51.5 → 59 points, S9-13 and S9-15 split) — output of Phase 3, step 11 ("Sprint planning") of `ai_development_process.md`, created with the skill *Product Management/sprint-planning*.
> **Based on:** `ROADMAP_v11.md` (G-P with GP.g, M6.11d, G-R, M7), `TECH_DEBT_v8.md` (2026-12-16: §3, §5 with the step-7 row, §6, §7, §8, §9.1 – §9.4), `TECHNICAL.md`, the highest versions of TESTING (§4.5, §4.7, §4.8, §7.2, §7.3, §9 step 7, §10, journey J6, §12.4), ARCHITECTURE (§5.5, §5.6, §8.3, §9.7, §10.4, §12 step 7, D14, C55, C63), SPEC (FA-18, R-P1-01 – R-P1-06, R-SET-04, R-VEN-08, R-DIR-02, §12, §13), the Design handoff (§5.3), `docs/codebase/` (index `README.md`), the sprint-08 close-out and its 35 protocols in `docs/sprints/sprint_08/`, the GitHub issues and pull requests as `TECH_DEBT_v8.md` lists them on 2026-12-16.
> **Language:** English. **Dates:** none by design — the sprint is described in working days (D1 … D8) and halves, not calendar dates.
> **Task prompts:** `TASK_PROMPTS.md` in this folder (one ready-to-paste prompt per task, the running order in waves and the extra prompts for parallel work).
> **IDs:** owner decisions of this sprint are `O-S9-n` (none used before). `O-S6-8` and `O-S7-14` keep their names, and so do the architecture questions `O-25` – `O-39`. **S7-18** keeps its ID, row and prompt in `docs/sprints/sprint_07/` (O-S7-14). The carried tasks continue under new IDs: S8-06 → **S9-25**, S8-28 → **S9-10**, S8-29 → **S9-24**, S8-30 → **S9-26**, S8-31 → **S9-27**; the decisions that were not taken continue as O-S9-11 (was O-S8-3), O-S9-6 (was O-S8-7) and O-S9-7 (was O-S8-8).

---

## Sprint 08 in one paragraph (carried in)

65 of 66 committed points were done in about **7 development days** (close-out in `SPRINT_08.md`). **M6 is finished:** an organisation publishes a product from its project, updates and withdraws the entry (S35, S36); a person writes an experience report or asks for a missing product (S50 – S53); a vendor or auditor publishes a test result (S55); „Merken“ and the product-identity administration S81 exist; the legacy directory is gone; J2, J3, J4 and J7 are green and all three write paths go through the one factory. Not done: S8-06 (no bucket), the stretch tasks and the tasks on arrival. **What went wrong:** the ruleset of `main` requires no status check, two pull requests were merged red and `main` stayed red for two days (TD-118); staging still runs `main` of 2026-12-02, so nobody has seen sprint 08 there (TD-119); two moderate vulnerability alerts and eight Dependabot pull requests are open (TD-120). Velocity fell to ≈ 9 points per development day.

---

## Sprint goal

**The pilot candidate is clean again — protected `main`, current staging, no known vulnerability, the defects sprint 08 found on the new public paths fixed, the tester's guide covering M6 — the release is prepared as far as no outsider is needed, and the directory gets what a public directory needs on its first day: entries can be reported and moderated, vendors can answer with a counter-statement, test results can carry their conformance report.**

The sprint has **two parts**. Part 1 (waves 1 – 3, ≈ 13 points) is debt and release preparation and needs only the owner's decisions. Part 2 is **M7** (45 points since the re-estimate of S9-11) and starts with its documents: `SPEC_v3.md`, the UX copy keys and the Handoff descriptions (S9-11, attended) and Figma frames for the four screens that need a new design decision (S9-30, in a separate chat of the owner), then one **server line in the Moderation module** with the screens following in parallel windows. Building M7 before the G-R gate changes the roadmap's order and is the owner's decision (**O-S9-1**); without it the sprint is part 1 plus whatever arrives. Six tasks wait for outside input and start on arrival.

### Success criteria

- [ ] **Working base (owner, before wave 1):** the ruleset of `main` requires the CI checks again (TD-118); `main` is deployed to staging and the sprint-08 review is done there (TD-119).
- [ ] **No known vulnerability:** alerts 20 and 22 closed, the Dependabot batch merged (TD-120).
- [ ] **Reliable E2E:** `tabTo` fails fast, the cause of the three hangs named (#584); DI scopes validated by a test (#589); `reflow.spec.ts` split by area (TD-83).
- [ ] **Pilot defects (GP.g):** #585, #586, #587 and the lost announcements fixed; merged products handled on the write side (#562, #590); the small fixes (#528, #588, #591, TD-116, TD-117); profile limit and `session-changed` (#526, #543); the administrator journey in E2E (#577).
- [ ] **M6 closed** on GitHub (#579).
- [ ] **The tester can start on M6:** `a11y_pruefanleitung_v2.md` covers S35, S36, S40 – S42, S50 – S53, S55, S81.
- [ ] **Release preparation (G-R):** the production deploy workflow exists and stops on today's placeholders (#480, #481, TD-105); `SECURITY.md`; Prettier decided and done.
- [x] **M7 documents** (#601, #602, #603): `SPEC_v3.md` approved; every new screen, dialog, state, error and e-mail of M7 has its UX copy key and its Handoff description; the counter-statement, the moderator's detail, the upload field and K2 have approved Figma frames (S9-30).
- [ ] **Moderation (M7.1):** a signed-in user reports an entry; a `Moderator` begins the review and leaves it visible, restricts, withdraws or reinstates it; every action is in an append-only log; a reported entry looks the same to the public until the decision; a restricted entry is gone from public pages within the cache age and its author sees why (S54); **MOD-01 – MOD-04, MOD-06, ARC-04** and the new **MOD-07 – MOD-09** `active`.
- [ ] **Counter-statements (M7.2):** a vendor or auditor profile posts a statement that is shown beside the entry, never instead of it; its author can withdraw it, anyone signed in can report it and a moderator can remove it; **MOD-05, TEN-07** `active`; **journey J6** green on all five browser projects.
- [ ] **Conformance report (M7.3):** upload in S55, download as attachment from the separate origin, the report in K2, „Mit Konformitätsbericht“ on S40; **SEC-04, SEC-05** `active`, **EXP-05** complete; the store is in the backup.
- [ ] **Small P1 (M7.4, M7.5):** the advice note and the external directories, configurable and hidden while empty.
- [ ] **Step-7 debt (M7.7d):** role changes on record (TD-43), stale permissions (#488); TESTING §9 step 7 gone through line by line.
- [ ] `CLAUDE.md` has room again; the moderator's runbook is in `TECHNICAL.md`.
- [ ] *On arrival:* S7-18 (tester), S9-25 (backup on staging), S9-26 and S9-27 (release 2026.1, legacy removal), S9-28 (legal review), S9-29 („Hoher Kontrast“).
- [ ] Every new page is in the reflow specs (A11Y-09) and covered by axe in both appearances.

---

## Capacity

| Person | Available | Assumed capacity | Notes |
|---|---|---|---|
| Philipp | 8 development days (2 weeks × ~4 days) | **~68 points** | Outside these days: the owner actions and decisions below, the approvals of S9-11 (keys, Handoff), the upload origin on the server, the tester, WERTE.IT, the lawyer, the project team (2026.1), H2, disk space (TD-74) |
| **Total** | **8 days** | **~68 points** | |

**Basis:** sprint 05 ≈ 16, sprint 06 ≈ 13, sprint 07 ≈ 12, sprint 08 ≈ 9 points per development day. The capacity is set at ≈ 8.5 per day: M7 starts without designs and keys, its server tasks carry moderation and privacy invariants, and with the required checks back every pull request waits for the full pipeline again.

**Planned load:** **59 points committed (87 %** of the assumed capacity; 51.5 points and 76 % before the re-estimate of S9-11 on 2026-12-21): G-P 9.5 (GP.g), M6 0.5 (M6.11d), G-R 3 (GR.2 part 2, GR.d 1), M7 45 (M7.0 5 — SPEC_v3 3, frames 2, M7.1 16, M7.2 8, M7.3 8.5, M7.4 1, M7.5 2, M7.7d 4.5), general 1 (documentation). No stretch. Not counted, **on arrival** (≈ 21): S7-18 (4, floating), S9-25 (1), S9-26 (≈ 5), S9-27 (≈ 3), S9-28 (≈ 5), S9-29 (3).

**Cut line:** if the server line is late at the mid-sprint check, **M7.3 moves to sprint 10 first** (S9-18, S9-19: 8.5 points), then S9-21. Confirmed by the owner on 2026-12-21 with the load at 59 points: M7.3 starts in this sprint. Nothing of part 1 is cut.

**If O-S9-1 is "no":** the sprint is S9-01 – S9-10, S9-23 and S9-24 (14 points) plus the tasks on arrival; M7 follows G-R as in `ROADMAP_v10.md`.

---

## Sprint backlog

Points use the roadmap scale; task estimates add up to the package estimates of `ROADMAP_v11.md` — except M7, which is 7.5 points above them since its re-estimate —, debt items use the register's sizes. One task ≈ one Claude Code session and, as a rule, one pull request; a task may be split if its plan shows more than one session. Order = recommended working order (Sequence below). Invariants per task are a **proposal**; Claude Code confirms them against TESTING §4 and §9 in its plan. The M7 rows S9-12 – S9-22 **were re-estimated against `SPEC_v3.md` by S9-11** and rewritten on 2026-12-21 (`S9-11_spec_v3_step7.md` §14, with the accepted proposals of its §10 and §11); where a row and SPEC_v3 differ, SPEC_v3 wins.

### P0 — committed (59 points)

#### Part 1 — pilot debt (GP.g 9.5 points, M6.11d 0.5 point)

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S9-01 | **The two vulnerability pull requests, then the Dependabot batch** (TD-120): alert 20 (#563 or #573, ASP.NET Core Identity 10.0.16) and alert 22 (#574, `css-what` 8.1.0) first, then #568 (SDK image, with `global.json`), #569 – #572, one at a time per lock file | 0.5 | Both alerts closed; no Dependabot pull request older than a week open; licences checked, `THIRD-PARTY-NOTICES.txt` regenerated |
| S9-02 | **E2E reliability** (#584, TD-132, #589): `tabTo` fails fast and names the control it waited for; the cause of the three runs that hung for 300 s (J2 on mobile-chrome and mobile-safari, J7 on mobile-safari) named; the `saved-list-page` flake named or its evidence recorded; a unit test builds the API's service provider with `ValidateScopes` and `ValidateOnBuild` | 1 | #584, #589 closed; the cause named and fixed, or what the next failure will show recorded; no retry and no longer timeout added |
| S9-03 | **Accessibility defects found without the tester** per **O-S9-2**: S80 after a chunk-load failure gets title, focus and announcement (#585); the error summaries of S35, S51 and S55 show German texts by key instead of the server's English field messages (#587); lost announcements — S50's `contribute.profile.created`, the app type unticked on S55, the four pages that read `currentNavigation()` too early (TD-115); labels no longer cut off at 320 px on S55 and S34a (#586) | 2 | #585, #586, #587 closed; a regression test per defect; reflow and axe green in both appearances |
| S9-04 | **Merged products on the write side** per **O-S9-3**: a candidate's stored link to a merged product resolves to the merge target wherever it is used (#562, O-35); a republication of a merged duplicate's entry (Flow B or E) goes to the target, and S55's preview names the target (#590) | 1 | #562, #590 closed; deterministic tests, including a merge between first publication and republication |
| S9-05 | **Small fixes in one pull request** (1.5, GP.g): one U+0000 check in Platform (#528); S40 and S42 read fresh while a user is signed in (TD-117); S34's „Im Produktverzeichnis“ and S32's „Veröffentlichung“ rows say the right thing (#588); a lint rule keeps `LiveAnnouncer` inside `core/a11y/` (#591); S34a and S55 check dates against the server's day (TD-116). **M6 closes** (0.5, M6.11d): same-named project copies told apart by the rule of #482 (#579) | 2 | #528, #588, #591, #579 closed; **GitHub milestone M6 closed**; no behaviour change besides these |
| S9-06 | **The public write paths protected** per **O-S9-4**: a limit on creating contributor profiles (#526, O-36); a write from a tab whose session changed is refused with 409 `session-changed` (#543, O-34); a limit on assessments and evidences per body in Flows D and E (TD-122, O-39) | 1.5 | #526, #543 closed; the limits in SPEC §7.2 and 🔧 by setting; two-tab E2E cases green |
| S9-07 | **`e2e/shell/reflow.spec.ts` split by area** (TD-83; 1 818 lines, a shared-file conflict of every screen task): move only | 0.5 | The list of test titles is identical before and after; A11Y-09 tags found; CI green on all five browser projects |
| S9-08 | **A seeded `PlatformAdmin` on the E2E stack and the administrator journey of S81** per **O-S9-5** (#577) — with a seeded `Moderator` for M7 if decided | 0.5 | #577 closed; the seeder refuses outside `E2E` (test); S81's journey green on all five browser projects |
| S9-09 | **The tester's guide extended to M6** (TD-49, GP.5): `docs/a11y_pruefanleitung_v2.md` (German) with S40 – S42, S35, S36, S50 – S53, S55 and S81 | 1 | The guide covers every M6 screen with path, checks and expected announcements; nothing in it unverified without a mark; the open points of TD-49 listed for the owner |

#### Part 1 — the release without outsiders (G-R, 3 points)

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S9-10 | *(was S8-28)* **Production deploy workflow** (GR.2 part) per **O-S9-6**: like the staging workflow, but only for a commit with green CI, the commit named in the images and proven by the smoke check (#480), the production sender as a placeholder default with its release check (#481), base images by digest with the tag in a comment (TD-105) | 2 | #480, #481 closed; the workflow stops on today's placeholders as expected; no deployment to production |
| S9-24 | *(was S8-29)* **`SECURITY.md`** for private vulnerability reports (S6-30 P6); **Prettier** per **O-S9-7** (TD-77): one formatting pull request on a quiet `main`, then a stage-1 check — or the config removed | 1 | `SECURITY.md` merged; Prettier enforced in stage 1 or gone; the formatting pull request changes nothing but format |

#### Part 2 — M7: moderation and P1 (45 points; only with O-S9-1)

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S9-11 | **`SPEC_v3.md`: moderation and P1 in detail** (M7.0; process step 8 for migration step 7) per **O-S9-8**: FA-18 becomes detailed feature areas with requirements, acceptance criteria, states, limits, problem types and screen IDs; with it the proposed UX copy keys and wordings for the owner's approval, the Handoff §5.3 descriptions of the new screens and dialogs, the step-7 test plan checked, the rule for the `@spec` references (87 client files) | 3 | `SPEC_v3.md` approved and merged; the keys approved and in the next UX copy version; Handoff and Figma mapping updated; S9-12 – S9-22 re-estimated against it — **done** (#601, #603, #606) |
| S9-30 | **Figma frames for the new M7 screens** (M7.0; process steps 7c, 7e, 7f): the counter-statement beside its entry on S41 and S42; the moderator's detail (the version shown and the current version, actions, log); the upload field in S55 step 2 with its states; K2 „Nachweise“ with the conformance report — each at 360 and 1280 px, with error and keyboard states where they exist; built from the library's components and variables, then design critique and accessibility review. The report dialog, the queue, the author's notices, the S40 filter, the advice note and the external directories stay without a frame (Handoff §5.3). Done in a separate chat of the owner with the Figma connection, not in Claude Code | 2 | The frames approved by the owner; critique and accessibility findings fixed or recorded; their node IDs handed to S9-11 round 3 for the Figma mapping and the Handoff |
| S9-12 | **Moderation server 1** (M7.1; R-MOD-03 – R-MOD-07): the Moderation module with its own context; `ContentReport` and the report endpoint for an **entry** (reasons, limits, rate limit; the problem types `own-content` and `report-exists`) — the report of a counter-statement comes with S9-16; `PublishedEntry.State` with only the transitions of MOD-01 as SPEC FA-18 „States“ lists them, `Published → UnderReview` among them, reached by Moderation only through the one interface in `Directory.Contracts` (ARC-04); the e-mail for a new case to 🔧 `Moderation:NotificationAddress`; a policy of its own for `moderation:review`, the role `Moderator` alone; the moderator's queue read | 4 | **MOD-01, ARC-04, MOD-07** `active`; MOD-06 for reports; API-05 for the report policy; a reported entry is the same in every public answer; report texts and reporter identities in no public answer and no log (sentinel tests); OPS-03 green for the new migration history — **done** (#619) |
| S9-13a | **Moderation server 2a: decisions and log** (M7.1; R-MOD-08, R-MOD-09, R-MOD-13 – R-MOD-15): begin review, leave visible, restrict, withdraw and reinstate, also for a case without a report — each changes only the entry's state, appends one `ModerationAction` and closes the open reports with their outcome in the same transaction; the log append-only; the case read for S83; the e-mails of a decision to the author and the reporters (⚖️ markers) with `authorNotified` and `reportersNotified` | 3 | **MOD-02, MOD-03, MOD-09** `active`; MOD-04 for the moderation endpoints; every action compared on the entry's version rows; no reason and no reporter in an e-mail or answer that must not hold it |
| S9-13b | **Moderation server 2b: visibility, the author's view, account** (M7.1; R-MOD-10 – R-MOD-12, R-MOD-16): the visibility duties of the step-7 row (`Restricted` in the public reads and their cache age, on the workspace views, in the identity matches, the 409 that reveals a restricted entry, a republication keeps the state); the author's read for S54 and the reason on S53; account deletion and data export for reports and actions; the consent withdrawal after a moderator's withdrawal (N7) | 2.5 | **MOD-08** `active`, **MOD-04** and MOD-06 complete; a restricted entry leaves public answers within the cache age; every bullet of the step-7 row ticked in the protocol |
| S9-14 | **„Eintrag melden“** (M7.1; R-MOD-01, R-MOD-02): the report action on S42 and on the experience-report cards of S41 with its dialog S90 — reason, description, the version shown, sign-in with the return path kept, limit and error states, the confirmation announced. „Stellungnahme melden“ uses the same dialog and comes with S9-17 | 2 | The report half of J6 green on all five browser projects; the dialog in the reflow specs with axe in both appearances |
| S9-15a | **The moderator's area** (M7.1; R-MOD-06 – R-MOD-09, R-MOD-15): S82 with the open cases and the restricted entries; S83 with the entry in the version shown and the current version, the decision dialog with its reason and the entry's log, compared with the frames of S9-30; „In der Moderation öffnen“ for the role; navigation entry and route only for the role | 3 | J6 up to „the moderator begins the review and restricts it“ green on all five browser projects; S82, S83 and the dialog in the reflow specs with axe in both appearances; the client guard for the Moderator role tested |
| S9-15b | **What the author sees** (M7.1; R-MOD-10, R-MOD-12): S54 „Mein eingeschränkter Eintrag“ as a page of its own; the restricted and moderator-withdrawn states with reason and day on S53; the notices on S34 and S32 | 1.5 | J6 up to „the public gets 404, the author sees the status with the reason (S54)“ green on all five browser projects; S54 and the new states in the reflow specs with axe in both appearances |
| S9-16 | **Counter-statements, server** (M7.2; R-CST-03, R-CST-06 – R-CST-09, R-MOD-16): `CounterStatement` in the Moderation module with the states published, withdrawn and removed; posted only under an entitled vendor or auditor profile, at most one published statement per profile and entry, never changed; withdrawn by its author; reported like an entry and decided by a moderator (leave, remove) with the log; returned alongside the entry in the product page and entry detail answers through an interface in `Directory.Contracts` that Moderation implements, never replacing the entry, hidden with a hidden entry; the two e-mails; statements in the account deletion, the data export and the author's list for S53 | 4 | **MOD-05, TEN-07** `active`; MOD-06 and MOD-02 for statements; API-05 for the statement policy; the entry's signals, counts and order unchanged by a statement (contract test) |
| S9-17 | **Counter-statements on the pages; journey J6** (M7.2; R-CST-01, R-CST-02, R-CST-04, R-CST-05, R-CST-08): `pa-counter-statement` under its entry on S42, in the open entry card of S41 and on S83, with the count in the entry row; the form S91 for an entitled profile with the shared profile chooser; „Meine Stellungnahmen“ on S53 with the withdrawal dialog; „Stellungnahme melden“ through S90 and the statement case on S83; **J6** complete — report → the moderator begins the review and restricts → the public gets 404, the author sees why → the moderator reinstates → a vendor posts a counter-statement → both visible | 4 | **J6** green on all five browser projects with axe in both appearances; the new states in the reflow specs |
| S9-18 | **Conformance-report upload, server** (M7.3) per **O-S9-9**: the file store behind an interface, `ConformanceReport` on a Flow E entry version, upload only for authenticated Flow E submitters with type, extension and size checks, download as attachment from the separate origin, `hasReport` in the search and the report in the read answers, the store in the backup and the runbook | 5 | **SEC-04, SEC-05** `active`; **EXP-05** complete (the anonymous export writes no file); the stacks work locally and in E2E; the server steps for the owner listed |
| S9-19 | **Conformance report on the pages** (M7.3; R-REP-01, R-REP-04, R-REP-05, R-REP-08, R-REP-09): the shared `pa-file-field` with its five states; in S55 step 2 the choice between no report, a file and a link, the report in the preview, and keep / replace / remove in update mode; K2 „Nachweise“ on S41 and S42 with format, date, age and the download or the link; the checkbox „Mit Konformitätsbericht“ on S40 with URL state | 3.5 | J7 extended by an upload and the download check, green on all five browser projects; the new states in the reflow specs |
| S9-20 | **WERTE.IT advice note and external product directories** (M7.4, M7.5) per **O-S9-10**: the note with a configurable link at the two places SPEC names; the configurable list of external directories in the add-product menu of the workspace; both hidden while empty | 3 | Both settings documented in `TECHNICAL.md`; the release check refuses a placeholder link; hidden states tested |
| S9-21 | **Step-7 debt** (M7.7d): grants and revokes of platform roles stored append-only (TD-43); an open tab learns of a changed role (#488); a publication during an account deletion cannot leave an entry under a detached profile (TD-103); the decision of #544 recorded | 2 | #488 closed; #544 closed or decided in SPEC §13; a deterministic test for the TD-103 race |
| S9-22 | **Contracts and deferred invariant parts of step 7** (M7.7d): every invariant of TESTING §9 step 7 active with a tagged test or its deferred part recorded, the three new ones MOD-07 – MOD-09 included; API-05 for the three new policies; TEN-06 for the Moderator role over every moderation route; the public-data scan and the redaction sentinels extended; the release check (`check-release-config.mjs`) refuses a build that still holds a ⚖️ marker text (R-MOD-17, N4) | 2.5 | TESTING §9 step 7 gone through line by line; **M7 exit** except M7.6: MOD-01 – MOD-09, TEN-07, SEC-04, SEC-05, ARC-04 `active`; the release check fails on today's markers, as expected |

#### Documentation (1 point, general)

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S9-23 | **Documentation session, last** (TD-135): room in `CLAUDE.md` (the E2E and session details moved to `docs/codebase/`); `docs/codebase/` after M7 with the Moderation area; `TECHNICAL.md` with the moderator's runbook, the upload store and the new settings; the list of documents with more than two versions | 1 | `CLAUDE.md` has at least 2 000 free characters; no file of `docs/codebase/` reaches 40 000; the runbook is in `TECHNICAL.md` |

### On arrival — not counted

| ID | Task | Pts | Done when |
|---|---|---:|---|
| S7-18 | *(floating, O-S7-14; row and prompt in `docs/sprints/sprint_07/`)* Fixes after the tester's pass — now for M2 – M6, with the guide of S9-09 | 4 | No open issue labelled `a11y` + `blocker`; #311 closed |
| S9-25 | *(was S8-06)* **Backup part b and the staging leftovers** per **O-S9-11** (GP.2d, GP.f; TD-92, TD-110, #469): the off-host copy and the alert configured, the restore rehearsed on staging, the settings S7-10 could not check, the limit of the public `/health/ready` | 1 | #455, #517, #469 closed; the rehearsal recorded in this folder |
| S9-26 | *(was S8-30, S7-30)* **Release 2026.1** with the project team's priorities, rationales, titles and short descriptions, read from the filled Excel file (`ProcureAccess_Prioritaeten_Kriterienkatalog_2026_1.xlsx`: sheets Kriterien, Abweichungen, O-14, O-16): into the release folder, validated, imported and activated in development, E2E where intended and staging (M2.3) | ≈ 5 | Every criterion has a catalog-default priority with rationale; the release activates; #299 decided; O-1, K-1, K-6, O-14, O-16 closed in SPEC §13 |
| S9-27 | *(was S8-31, S7-31)* **Legacy removal** (milestone "Legacy removal (2026.1)"): the legacy filter `/filters` and its guard, CAT-10 with its seed and tests, `marked` / `ngx-markdown` (O-32), the M2 group of `LEGACY_EXCEPTIONS` (#158), #52, the procedure keys served by the API (TD-70); ARC-05 decided | ≈ 3 | #52 and #158 closed; `LEGACY_EXCEPTIONS` empty; J1 runs on the active release only |
| S9-28 | **The legal review worked in** (GR.1, O-4): the ⚖️ texts exactly as given, with the consent-text version raised on server and client together; the rules the answers change — purge timing, detached display names, erasure, the administration log's actor id, product requests in the export (TD-121), lists of a left organisation and `ModifiedByUserId` (TD-62), a restore after a deletion (TD-93), look-alike names (#527), the profile kind in Flows B and D (O-38) | ≈ 5 | Per question: the rule built, or recorded as unchanged; the conditional invariants of TESTING §10 active or retired; the questions not asked (IT law) listed as placeholders |
| S9-29 | **„Hoher Kontrast“** (M7.6, R-P1-06, R-SET-04; TD-69): the reviewed H2 values as tokens, the option on S60 enabled, the API accepts `contrast: "high"`, axe and the reflow specs in the third appearance | 3 | R-SET-04 enabled; axe green in the high-contrast appearance on the agreed set of pages |

A task on arrival takes the next free window B or C. If its input does not arrive, it moves to sprint 10 uncounted. **Not a task of this sprint:** the first production deployment, the accessibility statement, the final A11Y-07 pass and the real O-6 channel (the last point of GR.2) — they need the legal texts, the tester and the production environment.

---

## Sequence

| Phase | Days (approx.) | Tasks | Checkpoint |
|---|---|---|---|
| Before D1 | owner | Required checks restored (TD-118); `main` deployed to staging, the sprint-08 review done there, staging's SMTP variables checked (TD-119); disk space (TD-74); ROADMAP_v8 and v9 deleted | **Owner decisions O-S9-1 – O-S9-7 taken** |
| Start | D1 – D2 | **S9-01** first; **S9-11** round 1 and 2 (attended), then **S9-30** (frames, separate chat); S9-02; batch S9-07, S9-09 | The questions of S9-11 answered (O-S9-8); the keys and Handoff descriptions approved; the frames approved |
| Part 1 | D2 – D4 | S9-03, S9-08, S9-04, then S9-06, S9-05; S9-11 round 3 merged; **S9-12** starts the server line | **Mid-sprint check (end of D4):** part 1 done except S9-10; milestone M6 closed; `SPEC_v3.md` merged; a report can be sent through the API (≈ 20 points). Decide here whether M7.3 stays |
| Part 2 | D4 – D7 | Server line **S9-12 → S9-13a → S9-13b → S9-16 → S9-18 → S9-22**; S9-14 after S9-12; S9-15a after S9-13a; S9-15b after S9-13b; S9-17 after S9-16 and S9-15b; S9-19 after S9-18; S9-20, S9-10, S9-21 beside the line | M7 exit: J6 green; the step-7 invariants active |
| End | D8 | **S9-23**, then **S9-24** alone | `CLAUDE.md` has room; Prettier decided |
| Any time | – | S7-18, S9-25 – S9-29 on arrival | – |

**Parallel work:** up to three sessions in separate worktrees (`claude --worktree s9-nn`); the waves are in `TASK_PROMPTS.md`. Limits: **EF migrations** — one open branch per context (Moderation: S9-12 → S9-13a → S9-13b → S9-16; Directory: S9-04 if it needs one, S9-12, S9-13b, S9-18 — the report and its file entity live there; IdentityAccess: S9-06 if it needs one, S9-21; Workspace: S9-04 if it needs one); **one local E2E stack** at a time; **files in common** — S34a and S55 (S9-03 before S9-05, later S9-19), the error interceptor and the session code (S9-06), S32 and the workspace views (S9-05, S9-20, S9-15b), S41 and S42 (S9-14 → S9-15a → S9-17 → S9-19), S53 (S9-15b → S9-17), the main navigation and the permissions (S9-15a before S9-21), the reflow specs (after S9-07 one file per area — rebase, never rewrite), the lock files (S9-01 alone), the workflows (S9-01 before S9-10), the seeders (S9-08 before S9-15a), `CLAUDE.md` (only S9-23).

---

## Dependencies

| Item | Depends on | Status |
|---|---|---|
| Every task | The required status checks on `main` (TD-118); a staging that runs `main` (TD-119) | **Owner, before wave 1.** Proposal: restore the rule with every stage check. "Branches must be up to date" is the owner's choice: with it, every open pull request must be updated after each merge (the cost named on 2026-12-10); without it, two green pull requests can break `main` together — then the rule of TECH_DEBT_v8 §9.4 applies: fix or revert the same day, never merge around a red `main` |
| S9-01 | TD-118 done; no other lock-file branch | ready after the owner's step |
| S9-03, S9-05 | O-S9-2 (design choice and keys); S9-05 after S9-03 | decision open |
| S9-04 | O-S9-3; before S9-12 | decision taken (2026-12-21); pull request open |
| S9-06 | O-S9-4 | decision taken (2026-12-22); pull request open |
| S9-07 | no open branch on `e2e/shell/reflow.spec.ts` | ready at the sprint start |
| S9-08 | O-S9-5 | done (#607) |
| S9-10 | O-S9-6; S9-01 merged | decision open |
| S9-11 | O-S9-1, O-S9-8; the owner's time for three rounds; round 3 after S9-30 | done (#601, #603) |
| S9-30 | S9-11 rounds 1 and 2; the owner in a separate chat | done (#602) |
| S9-12 | S9-11 merged; S9-04 merged | done (#619, merged 2026-12-22); decisions D1 (a), D2 on its plan in the protocol; follow-up #621 |
| S9-13a | S9-12 | – |
| S9-13b | S9-13a | – |
| S9-14 | S9-12; the keys of S9-11. The report of a counter-statement is not in it: it needs S9-16 and comes with S9-17 | pull request open; decisions D1 (a), D2 (a) on its plan in the protocol |
| S9-15a | S9-13a; S9-08 (seeded Moderator); S9-30 | – |
| S9-15b | S9-13b; S9-15a | – |
| S9-16 | S9-13b; how a directory read shows statements — decided on 2026-12-21: an interface in `Directory.Contracts` that Moderation implements (S9-11 §11 A7 (a)) | – |
| S9-17 | S9-16, S9-15b; S9-30 | – |
| S9-18 | S9-16 (the line); O-S9-9; where the file store lives — decided on 2026-12-21: the entity in Directory, the store behind an interface in `Platform.Contracts` (S9-11 §11 A2 (a)); for staging and production a host name for the download origin (owner) | decision open (O-S9-9) |
| S9-19 | S9-18; S9-30 | – |
| S9-20 | S9-11; O-S9-10 (may be "not yet") | decision taken (2026-12-30); pull request #630 open |
| S9-21 | S9-13a, S9-15a; the IdentityAccess migration branch free | – |
| S9-22 | S9-13b, S9-16, S9-18 | – |
| S9-23 | every P0 task except S9-24 | – |
| S9-24 | O-S9-7; no other branch open | decision open |
| S7-18 | the tester's findings (the guide of S9-09 and a current staging first) | outside |
| S9-25 | the bucket, the data processing agreement, the alert address; O-S9-11 | outside / owner |
| S9-26, S9-27 | the filled Excel file (O-1/K-1); S9-27 after S9-26 | outside (with the accessibility expert since 2026-12-02) |
| S9-28 | the lawyer's answers | outside |
| S9-29 | the H2 design and its accessibility review | owner |
| G-P gate | the tester's pass; legal page content and O-6 (WERTE.IT); the BIT inklusiv permission; O-14, O-16; O-S6-8 | outside |

### Owner decisions for this sprint

Each has a proposal; "as proposed" is a valid answer. Claude Code never takes them (CLAUDE §6.6).

| ID | Decision | Needed by | Proposal |
|---|---|---|---|
| O-S9-1 | **Taken: yes** — the owner started S9-11. **Build M7 in this sprint, before the G-R gate** (the roadmap's order was G-R → M7) | S9-11 and all of part 2 | Yes: G-R waits only for outside input; reporting and moderation belong to a public directory's first day; the P1 scope was always meant to follow at once |
| O-S9-2 | Accessibility choices and keys: #586 labels above the field below 600 px (TD-112); the key `vendor.step1.appTypes.reset` (TD-115); #587 how German field messages reach the summaries; the key for S32's published state (#588); the keys of #579 | S9-03, S9-05 | #586 yes, as a shared form-field rule; #587 (a) the client maps the server's field codes to keys; the keys as the tasks propose them, by the rule of #482 for #579 |
| O-S9-3 | **Taken (2026-12-21): (b) resolve on use** — a stored link is never rewritten; with it S9-04 2 (a): a republished entry of a merged duplicate keeps its product and the answers name the target, and S9-04 3 (a): a publication links only a candidate without a link (`S9-04_merged_products_writes.md`). **No migration.** **O-35 / #562:** merged products and stored candidate links | S9-04 | (b) resolve on use |
| O-S9-4 | **Taken (2026-12-22): as proposed, all three** — O-36 (a) 5 profiles per day per user 🔧; O-34 (a) the marker request header and 409 `session-changed`, for state-changing requests, and for the same account signed in again the new text `shell.session.changed` without a replay; O-39 at most the number of criteria of the release, and test evidences of a vendor publication at most 20 🔧, the button hidden at the limit (`S9-06_write_paths_protected.md`). **No migration.** **O-36 / #526** profile limit; **O-34 / #543** the request of a changed session; **O-39 / TD-122** limit of assessments per body | S9-06 | (a) 5 profiles per day 🔧; (a) marker request header and 409 `session-changed`; at most the number of criteria of the release |
| O-S9-5 | **Taken (2026-12-21): yes, both, in `E2E` only** — `e2e-platform-admin@example.invalid` (`PlatformAdmin`) and `e2e-moderator@example.invalid` (`Moderator`), seeded by S9-08 (#607; `S9-08_e2e_admin_journey.md`), so S9-15a and S9-17 need no seeder change. #577: a seeded `PlatformAdmin` on the E2E stack — and a seeded `Moderator` for M7 | S9-08 | Yes, both, in `E2E` only |
| O-S9-6 | *(was O-S8-7)* Production: #481 the placeholder sender default; TD-105 base images by digest; `PRODUCTION_URL` as a repository variable | S9-10 | `noreply@procureaccess.invalid` as default, the real sender only through the deployment; digests with the tag in a comment, checked by `check-base-images.mjs`; yes |
| O-S9-7 | *(was O-S8-8)* TD-77: enforce Prettier or drop the config | S9-24 | Enforce: one formatting pull request on a quiet `main`, then a stage-1 check |
| O-S9-8 | **Taken (2026-12-17): „as proposed for all“** — SPEC SD27 – SD38, with N1 – N7 confirmed as written; the proposals of round 3 accepted on 2026-12-21 (`S9-11_spec_v3_step7.md` §5, §9 – §14). **The moderation and P1 rules for `SPEC_v3.md`** — taken in round 1 of S9-11, where every question comes with options | S9-11 | Starting positions: only signed-in users report, with a fixed list of reasons and a rate limit; a reported entry stays visible until a moderator decides; „restricted“ hides the entry from the public and shows it to its author with a notice; the author and the reporter get an e-mail on a decision; the Moderator role is granted by the console like `PlatformAdmin`; one counter-statement per profile and entry, not editable, withdrawable; everything a lawyer must word is marked ⚖️ and stays a placeholder |
| O-S9-9 | Uploads: formats and size cap; where the files are stored; the download origin per environment; the residual risk of D14 (no content scan) | S9-18 | PDF, ODF and OOXML as SPEC outlines, 10 MB 🔧; a volume on the host that the nightly backup copies; a second host name per environment (for example `files.` in front of the application's host); accepted, as ARCHITECTURE D14 records it |
| O-S9-10 | **Taken (2026-12-30): „not yet“** — both built configurable in `appsettings.json` and hidden (`S9-20_advice_note_external_directories.md`; SPEC O-43, O-44 stay open). The advice link (WERTE.IT) and the list of external product directories | S9-20 | "Not yet" is fine: both are built configurable and stay hidden while empty |
| O-S9-11 | *(was O-S8-3)* TD-92 part b: the bucket (provider, EU region), the data processing agreement, `ALERT_EMAIL_TO`, a date for the rehearsal; #469 | S9-25 | #469 (b): the outside monitor asks only `/health/live`; `/health/ready` stays for the host |
| O-S6-8 | "Release 2026.1 active" as a G-P gate criterion (carried) | gate check at the sprint review | Yes |

Not decisions but **owner actions before wave 1:** TD-118, TD-119, TD-74 (disk space), deleting `ROADMAP_v8.md` and `ROADMAP_v9.md` (only the two newest versions stay). Open without a task in this sprint (TECH_DEBT_v8 §6): TD-126, O-37 and O-38 (with the legal review, S9-28), TD-29, TD-53, TD-79, TD-80.

---

## Risks

| # | Risk | Impact | Mitigation |
|---|---|---|---|
| R1 | M7 starts without SPEC, keys, Handoff descriptions or Figma frames | Tasks stop for missing keys; rework | S9-11 first, attended, with the strongest model; one approved batch of keys and descriptions before any M7 code; frames for the four screens with a new design decision (S9-30), Handoff §5.3 for the rest; every M7 prompt names SPEC_v3 as the source and stops where it is silent |
| R2 | The owner's time: three rounds of S9-11, eleven decisions, approvals, the server steps for the upload origin | Window A waits | Part 1 runs in windows B and C meanwhile and needs only O-S9-2 – O-S9-5; "as proposed" is possible for every decision |
| R3 | Moderation changes what the public sees of other people's content | An entry is hidden or shown wrongly; a report or a reporter becomes public | Only the designated API changes the state (ARC-04); MOD-02 compares version rows; sentinel tests for report texts and identities; the strongest model for S9-12, S9-13a, S9-13b, S9-16, S9-18, S9-22 |
| R4 | ⚖️ Moderation, counter-statements and uploads touch legal ground (notice and reaction duties, the right of reply, liability for uploaded files) that the first question list did not cover | Rules or texts change after a review | Marked ⚖️ in SPEC_v3; texts stay placeholders; no public directory before G-R; the owner decides in S9-11 which questions go to a lawyer |
| R5 | Uploads need a file store and a second origin on every environment | S9-18 slips; staging cannot show downloads | Last in the server line; the stacks work locally without the origin; the owner's server steps listed in the plan; first package to move to sprint 10 |
| R6 | The required checks are back and the pipeline is long | Slower merges than in sprint 08 | Waves of at most three; the later pull request rebases (prompt 5); the capacity already assumes it |
| R7 | E2E hangs (#584) and the local stack (TD-74) while J6 is written | Red runs without a cause | S9-02 in wave 1; one local E2E stack, held by the task named in each wave |
| R8 | Outside input does not arrive (tester, bucket, priorities, lawyer, legal texts, H2) | Both gates stay closed although the sprint is done | Six tasks on arrival, uncounted; the gate criteria checked one by one at the review; a short sprint 10 is expected for them |
| R9 | `CLAUDE.md` has no room; TESTING and ARCHITECTURE versions collide | A rule cannot be recorded; rebases | Only S9-23 changes `CLAUDE.md`; rules go to `docs/codebase/`; the later pull request renumbers |

---

## Definition of done (per task)

- [ ] Code merged into `main` through a pull request; self-review with the code-review checklist (CLAUDE §6.7) done, findings sorted per CLAUDE §6.8.
- [ ] **Every required check green on the pull request** (all stages, incl. CodeQL) — no merge with a red or missing check; a red `main` is fixed or reverted the same day (TECH_DEBT_v8 TD-118).
- [ ] Tests for invariants carry `INV:<ID>` and the `Invariant` trait (TESTING §8.1); invariants flipped to `active` in the next TESTING version, deferred parts recorded there.
- [ ] UI strings only by key (`node scripts/check-i18n.mjs --write` for areas in `AREAS`); new pages join the reflow specs and the axe runs in both appearances; no entry in `e2e/support/axe-suppressions.ts`; their icons are in the icon list; screens with a Figma frame compared with it, screens without one follow Handoff §5.3.
- [ ] `node scripts/check-invariants.mjs`, `node scripts/check-figma-links.mjs`, `node scripts/check-i18n.mjs` and `reuse lint` green; OPS-03 green for every new migration.
- [ ] New files carry SPDX headers; no secrets committed; licences of new dependencies checked (CLAUDE §10) and approved by the owner.
- [ ] Documentation touched by the change updated: `docs/codebase/` (the section in the file of the area, its row in `README.md` §3, its short entry in `summary.md`, its folders and files in `layout.md` or `layout-client.md`, commands in `commands.md`), `TECHNICAL.md` for anything an operator must know, ARCHITECTURE, SPEC §13 and §14, Figma mapping; `CLAUDE.md` only in S9-23; register items closed by the pull request named in it.
- [ ] The pull request body uses a closing keyword only for issues it finishes.
- [ ] Protocol `docs/sprints/sprint_09/S9-nn_<topic>.md` with starting point, changes, self-review, checks and open points, as in the earlier sprints.

---

## Rhythm (relative, no dates)

| When | What |
|---|---|
| Before D1 | The owner actions (TD-118, TD-119, TD-74) and the decision round O-S9-1 – O-S9-7; the sprint-08 review on staging |
| D1 | Sprint start; S9-01; S9-11 round 1 |
| End of D4 | Mid-sprint check against the checkpoint above; the cut-line decision for M7.3 |
| D8 | Sprint review on staging: report a seeded entry, restrict it as Moderator, see what the author and the public see, post a counter-statement as a vendor, reinstate; upload and download a conformance report and filter by it; the fixed pilot defects; the G-P and G-R gate criteria checked one by one |
| D8 | Retro (short) and process step 14: `TECH_DEBT_v9.md` (with the ruleset and staging checks of TECH_DEBT_v8 §9.5); close-out below |

---

## Close-out (fill in at the end of the sprint)

| Item | Value |
|---|---|
| Points done (P0 / stretch) | |
| Development days used | |
| Velocity for forecasting | |
| Carried over to sprint 10 (with reason) | |
| Issues created / closed | |
| Changes needed in roadmap or documents | |

**Next sprint (preview):** a short release sprint — whatever of the tasks on arrival came late (legal review, release 2026.1 and the legacy removal, the tester's fixes, the backup rehearsal, „Hoher Kontrast“), M7.3 if it moved, the accessibility statement and the final A11Y-07 pass, the first production deployment, pilot feedback.
