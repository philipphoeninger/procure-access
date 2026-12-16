<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S8-09 — Documentation session at the end of sprint 08

> **Sprint:** 08, task S8-09 (P0, 1 point; last task of the sprint). **Issues:** none.
> **Requirements / invariants:** R-MET-02. No invariant changes status; **OPS-05** gains the two indicator queries of step 6 (V672), **ARC-07**'s lead sentence names the callers as built (V673). New versions `ARCHITECTURE_v149.md` (C237; v147 deleted), `TESTING_v168.md` (V672 – V674; v166 deleted), SPEC v2.110 in `SPEC_v2.md`, Handoff 1.69, Figma mapping 1.49.
> **Status:** done by Claude Code (2026-12-16); pull request open. One session. No EF migration, no new dependency or project, no screen (so no Figma comparison), no UI string.
> **Scope:** the sprint row: the drift of sprint 08 in TESTING, SPEC (§13; §14 with the keys the tasks added), ARCHITECTURE (§16.5, O-33 as decided, the ADR-013 rule of S7-03 P2), the Handoff (S35, S36, S50 – S53, S55, S81 as built), the Figma mapping, the index and summary of `docs/codebase/`; room in `CLAUDE.md` (at most 38 000 characters) without dropping a rule; `TECHNICAL.md` §8.2 with the queries for published against private entries and for the growth of the two channels (S6-30 P8), tested like the other metric queries. Not in scope (the owner's control chat): ROADMAP, the SPRINT_08 close-out, `TECH_DEBT_v8.md`. PRD, Kriterienkatalog and UX copy are owner documents: §5 P1 lists the proposed changes.
> **Owner decisions (2026-12-16):**
> - **O-S8-9** — O-33 „Mit Konformitätsbericht“: **as proposed**, the checkbox moves to P1 with the report upload (M7.3); S40 keeps no dead filter.
> - **1 (a)** — new O-rows in SPEC §13 and ARCHITECTURE §16.5 only for the open points that need an owner, architecture or legal decision (O-34 – O-39); the smaller points stay in the protocols and go to `TECH_DEBT_v8` through §5 P2.
> - **2 (a)** — SPEC §14.2 lists the keys of sprint 08 by screen with their UX copy version and rows; the requirement texts that said „(new key, §14)“ name their keys.
> - **3 (a)** — every file of `docs/codebase/` above 40 000 characters is split, sections verbatim with their numbers.

## 1. Starting point

`main` at `e310ed51` (#578, S8-27, merged). Section 5 (and the won't-fix rows of section 3 that name a document) of all 34 protocols of sprint 08 were swept and each point checked against the current documents.

| # | Finding | Consequence |
|---|---|---|
| F1 | Highest versions: ARCHITECTURE v148, TESTING v167, SPEC v2.109, UX copy v65, Handoff 1.68, mapping 1.48 | ARCHITECTURE v149, TESTING v168 (third-newest deleted); SPEC v2.110, Handoff 1.69, mapping 1.49 |
| F2 | TESTING v167 and the codebase sections §2.144 – §2.177 were current: every step-6 invariant `active` or its deferred part recorded (MOD-04, MOD-06 step 7, PRV-06 ⚖️, EXP-05, V666 / #577); every task of the sprint has its section, row and summary entry | No change besides F5, F6 |
| F3 | ARCHITECTURE v148's status line began with „v147“; inputs named UX copy v56, Handoff 1.56, mapping 1.42, SPEC v2.96, `TESTING_v154.md` (S8-14b P6, S8-15a P8, S8-15b P3); §12 step 6 listed sprint 08 only up to S8-11 and S8-25 | C237 (1), (2) |
| F4 | O-33 open in ARCHITECTURE §16.5 and SPEC §13; the ADR-013 rule of S7-03 P2 is in ADR-013 since S7-04 (C217) | O-S8-9; C237 (3), v2.110-1; ADR-013 unchanged |
| F5 | ARC-07's lead said „exactly two call `IProductIdentityResolver.Create`“; since S8-22a three production services do (V628), and the architecture test lists them (S8-10a P7) | V673 |
| F6 | `TECHNICAL.md` §8 said „not yet“ for „published vs. private workspace entries“ and „growth of Kanal-1 and Kanal-2 entries“ (S6-30 P8, S7-04 P5) | Two queries, OPS-05 (V672) |
| F7 | SPEC header „Current versions (v2.108)“ named TESTING v166, UX copy v64, Handoff 1.67; §14 had no list of the ~60 keys of UX copy v55 – v65; eight requirement texts still said „(new key, §14)“ though the keys exist | v2.110-3, v2.110-5 |
| F8 | Handoff sources named UX copy v63, TESTING v165, SPEC v2.107, mapping 1.47; the as-built rows of S35, S36, S50 – S53, S55 and S81 all exist (1.56 – 1.68), but none of S31, S32's list dialog and S41 had the same-name rule of S8-27 (O-S8-6); the planning rows „S35 steps 1, 3, 4“ and „S81 administration“ still read as current (S81 says „merge dialog as S13“) | Handoff 1.69 |
| F9 | Mapping: „Related“ named Handoff 1.66, UX copy v63, SPEC v2.107, TESTING v165 (S8-05 P7); `pa-contribution-item` said „republish behind `showRepublish` until S8-20“; S36, S50, S52 built without frames but not named; §2.2 headed „(proposal)“ with a column „Planned page component“ | Mapping 1.49 |
| F10 | `CLAUDE.md` at **39 979** characters (`wc -m`; protocols S8-05 – S8-15b cite 40 169 bytes); §3 „step 6 has started“; version line reflected tasks up to S7-04; rules missing: the server day on the client (S8-07 P3), `focusOnOpen` (S8-14b P5); §4's `e2e/` line lacked `admin/`, `directory/`, `workspace/` | Decision via the sprint row; §2 Changes |
| F11 | Five files of `docs/codebase/` above their own limit of 40 000 characters: `README.md` 49 702 (S8-16a P2), `directory-domain.md` 77 363, `workspace-candidates.md` 49 054, `directory-client.md` 48 589, `layout.md` 42 135 | Decision 3 (a) |
| F12 | Open points of sprint 08 that need an owner decision and were in neither SPEC §13 nor ARCHITECTURE §16.5: #543, #562, #526, #527, the profile kind in Flows B and D, a limit on assessments per report | Decision 1 (a): O-34 – O-39 |

## 2. Changes

| File | Change | Why |
|---|---|---|
| `docs/TECHNICAL.md` | §8: the indicator table names `published-workspace-entries` and `channel-growth`; §8.1 no longer says step 6 adds two queries; §8.2 the two queries with what they count (removed candidates, moderation states, updates and republications, the test directory only in `Development`/`E2E`); §9 names `summary.md` and `layout-client.md` | F6, F11 |
| `tests/…/Operations/MetricQueryTests.cs` | Seeds, through the builders of `DirectoryData`, a Flow B entry of the first candidate (Oct), a withdrawn one of the second (Oct, withdrawn in Nov), a vendor publication and an experience report (Nov); expects `3|1|2` and three rows of `channel-growth`; the document test knows seven queries | F6; OPS-05 |
| `docs/ARCHITECTURE_v149.md` (new, copy of v148) | Status v149 with its clause (and no longer „v147“); inputs; §12 step 6 complete with every task of the sprint and its change; §16.5 O-33 decided, **O-34 – O-39** new; „Changes from v148“ with **C237** | F3, F4, F12 |
| `docs/ARCHITECTURE_v147.md` | Deleted (third-newest) | CLAUDE §2 |
| `docs/TESTING_v168.md` (new, copy of v167) | Status v168; inputs; ARC-07 lead and OPS-05 note; „Changes from v167“ with **V672 – V674** | F5, F6 |
| `docs/TESTING_v166.md` | Deleted (third-newest) | CLAUDE §2 |
| `docs/SPEC_v2.md` | v2.110: status, current versions; R-DIR-02, R-ENT-02 and the `documentation` note of §8 — the report filter and the report part of K2 are P1 with M7.3; R-AUTH-10, R-SAV-06, R-ORG-02, R-PRJ-05, R-CAN-09, R-ENT-04, R-ENT-10, R-ENT-11 name their keys; §13 O-33 decided, O-34 – O-39 new; **§14.2** the keys of sprint 08 by screen (UX copy v55 – v65, U208 – U255); „Changes in v2.110“ (v2.110-1 – v2.110-5) | O-S8-9; decisions 1 (a), 2 (a); F7 |
| `docs/design_handoff_procureaccess_v1.md` | 1.69: status, sources; the same-name rule (O-S8-6) in the rows „S31 as built“, „S32 list dialog as built“ (with S37), „S41 as built“ (project copies not affected, #579); „S35 steps 1, 3, 4“ and „S81 administration“ marked superseded by their as-built rows | F8 |
| `docs/figma_code_mapping_procureaccess_v1.md` | 1.49: related line; `pa-contribution-item` republish on since S8-20; S36, S50 (with the profile form, dialog and chooser) and S52 named below §2.2 as screens without a frame; §2.2 heading and column. No node ID, path, tag or status changed | F9 |
| `CLAUDE.md` | 39 979 → **37 950** characters; limit in the version line 38 000; „step 6 built“; two rules added (server day through `injectServerDay` with `serverTimeZoneGuard`; `focusOnOpen`); `e2e/` line; pointers to `summary.md`, `layout-client.md`. Cut: the target layout of §4 (pointer to `ARCHITECTURE §4.3`, §12; `TESTING §3.4`), history in the version line, the long FigJam row, the store-slice history, the CI paragraph's repetition of §6.4, the duplicate `COPY` paragraph of §5 (folded into §3 with NETSDK1004), the TD-64 note (in `session.md` §2.81), explanations in the E2E and routing rules, long command comments. No rule dropped (word diff checked) | F10; sprint row |
| `docs/codebase/README.md` | §2 moved to `summary.md` (pointer stays under the heading, so „README §2“ still resolves); §1 rows of the new files and of `summary.md`; §3 every moved number points to its new file; row 2.178; status and „How to use it“ say where the summary and the client layout are. 49 702 → 29 823 characters | F11 |
| `docs/codebase/summary.md` (new) | The former §2, verbatim, plus the entry of S8-09 | F11 |
| `docs/codebase/directory-domain.md` → + `directory-publication.md`, `directory-contributions.md`, `directory-administration.md` (new) | Core (2.126, 2.127, 2.134, 2.137, 2.155, 2.174) · Flow B, withdrawal, „Meine Beiträge“ server (2.149, 2.151, 2.153, 2.164) · Flows D and E (2.158, 2.159, 2.162, 2.163) · S81 server and client (2.169, 2.170, 2.176) | F11 |
| `docs/codebase/directory-client.md` → + `contribute-client.md` (new) | S40 – S42, K1 – K4, legacy, J4 (2.139, 2.141 – 2.143, 2.148, 2.177) · S51, S52, S53, S55 (2.165 – 2.168, 2.175) | F11 |
| `docs/codebase/workspace-candidates.md` → + `workspace-directory.md` (new) | Candidates, evidences, assessments, J2 part 1 (2.98 – 2.113) · S35, S36, J2 complete, „Merken“ (2.156, 2.160, 2.161, 2.171, 2.172) | F11 |
| `docs/codebase/layout.md` → + `layout-client.md` (new) | The `CLIENT/CLIENT.ProcureAccess/` lines, verbatim; a pointer line in their place | F11 |
| `docs/codebase/directory-read.md` | Two cross-references follow their sections into the new files | F11 |
| `docs/codebase/operations.md`, `claude-md-history.md` | Section **2.178** of this task; the history line of `CLAUDE.md` | Definition of done |

## 3. Self-review (CLAUDE §6.7)

For a documentation pull request with one test change: does every new statement match the code, the protocols and the owner decisions, does the split lose nothing, and does the test prove the queries? N+1 and a11y: not applicable; security: no secret, address or token in any change; the queries return aggregates only (no id column, asserted by the test).

| # | Finding | Sorting |
|---|---|---|
| R1 | The split was checked by a scratchpad script against copies of the four files taken before it: every line of the old files is in the new ones except the six intended header lines; every file of `docs/codebase/` is below 40 000 characters (largest `client-shell.md` 37 298); each section number is in exactly one file and its §3 row names that file | Kept |
| R2 | `published-workspace-entries` counts an entry in any state but `Withdrawn` as published — also `Flagged`, `UnderReview`, `Restricted` (step 7). Moderation does not take an entry out of the directory's records, and the indicator is about what the organisations chose to publish; the document says so | Kept, stated in §8.2 |
| R3 | An entry whose candidate was removed is no longer counted against a candidate (its `SourceCandidateProductId` is null since S8-10b); it still counts in `channel-growth`. The document says so | Kept, stated |
| R4 | `channel-growth` reads the month of `FirstPublishedAt AT TIME ZONE 'UTC'`, while the application's days are days of 🔧 `App:TimeZone`. The usage events are UTC days too (§8.2 says so for them); one rule for all indicators | Kept |
| R5 | The test stores entries through the builders, not through the factory or the endpoints, as the read tests of the directory do; the queries read only `Channel`, `OriginKind`, `State`, `FirstPublishedAt` and `SourceCandidateProductId`, which the builders set as the factory does | Kept |
| R6 | Protocols and older versions cite „`directory-domain.md` §2.149“ and the like; they are history (CLAUDE §2) and the numbers resolve through the index §3. Only the live cross-references in `docs/codebase/` were changed | Won't fix: history |
| R7 | `CLAUDE.md` lost the explanations behind two E2E rules (why `MatDialog` needs the wait, why Firefox crashes) — the rules stay, with their TESTING and protocol references | Kept |
| R8 | ARCHITECTURE C237 and SPEC v2.110 name the version numbers of this pull request; if another pull request merges first with the same numbers, this one renumbers (P6) | P6 |
| R9 | Review with `/engineering:code-review` over the hand-written diff (the queries and the test, C237, §16.5, V672 – V674, SPEC v2.110, the CLAUDE word diff): C237 and §12 step 6 called the list of sprint 08 complete but left out S8-16a's C232 (the signed-in read of the product page past the browser cache) | **Fixed** (correctness of the record) |
| R10 | Same review: the change numbers named in §12 step 6 were checked against the „Changes from …“ headings (v131 C219 – v148 C236); the SQL against the column types (`FirstPublishedAt` is `timestamptz`, so `AT TIME ZONE 'UTC'` gives the UTC month); the rule sentences added to `CLAUDE.md` against `server-day.ts`, `server-time-zone.guard.ts` and `PageTitleStrategy.focusOnOpen` | No finding |

No correctness or security finding that affects behaviour; no further review round needed.

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `node scripts/check-invariants.mjs` | ✅ passed, reads `docs/TESTING_v168.md` |
| 2 | `node scripts/check-figma-links.mjs` | ✅ 26 checked, 0 not built yet, 0 pending |
| 3 | `node scripts/check-i18n.mjs` | ✅ 0 errors (UX copy v65) |
| 4 | `node scripts/check-icons.mjs`, `check-base-images.mjs` | ✅ |
| 5 | `node --test scripts/*.test.mjs` | ✅ 220 passed |
| 6 | `dotnet test --project tests/ProcureAccess.Tests.Integration --filter-class …MetricQueryTests` (SDK 10.0.404, Testcontainers) | ✅ 8 of 8 passed (7 queries + the document test) |
| 7 | `dotnet build tests/ProcureAccess.Tests.Integration -warnaserror …`; `dotnet format whitespace --verify-no-changes` on the test file | ✅ 0 warnings, 0 errors; ✅ |
| 8 | Split check (scratchpad script, R1); keys of SPEC §14.2 and the eight requirement texts against `de.json` (56 keys, none missing); `wc -m CLAUDE.md` 37 950 | ✅ |
| 9 | `/engineering:code-review` over the diff | ✅ one documentation finding fixed (R9), none open |
| 10 | `reuse lint-file` on the eleven new or renamed files (Docker image `fsfe/reuse`; the full `reuse lint` scans build output locally) | ✅ compliant (`docs/**` by `REUSE.toml`, the protocol by its header); CI runs the full `reuse lint` |
| 11 | Unit, architecture, the other integration tests, Vitest, E2E | – not run: documents and one integration test only; CI runs them |

## 5. Open points

| # | Point | Owner / when |
|---|---|---|
| P1 | **Owner documents, not edited here.** **UX copy v65:** header „Aktuelle Fassungen (v34)“ names SPEC v2.38, ARCHITECTURE v70, TESTING v78, Handoff 1.25, mapping 1.25; U196 and `directory.empty.suggest` still say „bis S52 nicht gezeigt“ (S8-16b P5); `shell.session.otherAccount` „Die Seite wurde neu geladen“ is inexact (S8-05 P3); a counter text from 50 / 4 500 characters, e.g. `common.counter` (S8-12 P2, S8-16a P3); a field-specific required text in the accusative for S20 and S50 (S8-12 P7); „Im Produktverzeichnis seit {{date}}“ on S32 (S8-15a P3); `contribute.productRequest.website.short` (S8-16b P1); `vendor.step1.appTypes.reset` (S8-19 P2); a page title for S55's profile gate and the short label of the use-case field (S8-19 P6, P7); `contribute.mine.item.version` for project entries (S8-18 P5); texts for a profile that is gone and for a colleague's entry withdrawn by an account deletion (S8-15a P4, S8-24 P5); a retry of step 1 after a failed read (S8-14b P7); accepting a request by linking an existing product (S8-22a P5); a group heading for criteria without a product part (S8-13b P3); `directory.product.compare.projectCopy.changed` (#579); floating labels cut off at 320 px on S34a and S55 (S8-19 P3, design). **PRD, Kriterienkatalog:** no protocol of sprint 08 asks for a change; the profile kind (O-38) is a question for the legal review first | Owner, next version of each document |
| P2 | **For the owner's control chat (not edited here).** **TECH_DEBT_v8:** resolved — #498 (S8-01); TD-95, TD-104, TD-96, #479 (S8-02, S8-08); #467, #468, #502 and the empty axe list (S8-03); #506 (S8-04); #484, #487, TD-66 (S8-05); TD-108 (S8-07); TD-106 / #516 (S8-11); TD-109, #482 (S8-27); the step-6 list of §5 (S8-26). Rows to correct: §5 „duties of the step-6 write paths“ (Flow B does not use `ScopeCriterionOf`, S8-10a P2, S8-26 P2; the row lock and withdrawn seed done, S8-11 P1); §5 „step-6 parts of the workspace“ (identity matches went to S8-14a, „Merken“ done; S8-14a P3, S8-21a P5, S8-21b P4); the S8-24 P1 legal items beside TD-62. The smaller open points left out of SPEC §13 by decision 1 (a): withdrawal without the e-mail gate (S8-11 P9), an inactive use case in a new statement (S8-17 P7), replay across a catalog activation (S8-13 P5), storing Flow E's product parts (S8-17 P2), dropped assessments in update mode after a release change (S8-20 P2, with S8-30), `changedSince` ignoring list changes (S8-10b P2), a note without a value published (S8-10a P4). Proposed issues not yet created: chunk-load S80 (S8-03 P1), a `ValidateScopes` test (S8-04 P3), U+0000 in Flow D (S8-17 P5, with #528), S34a date hint (S8-19 P4), English server messages in error summaries (S8-20 P4), the `saved-list-page` flake (S8-20 P5), a `LiveAnnouncer` lint rule (S8-25 P4), S34's linked count (S8-21a P3), a `fresh` read for S40/S42 signed in (S8-16a P1), `currentNavigation()` pages (S8-15b P2), the S50 announcement order (S8-16b P3), small tidy-ups (S8-13b P6, S8-14b P4, S8-16b P2, S8-26 P4). Step-7 bundle: the `Restricted` state on workspace views and S53, products whose entries are all restricted, the interceptor's „stay withdrawn“, republication of a restricted entry, the moderator's withdrawal (S8-10b P4, S8-11 P3, S8-14a P2, S8-17 P6, S8-18b P4, S8-24 P2, P3). Issues opened in the sprint: #526, #527, #528, #543, #544, #562, #577, #579. **SPRINT_08.md:** O-S8-1, O-S8-2, O-S8-4, O-S8-6 and O-S8-9 show only the proposal (decided in S8-03, S8-05, S8-11, S8-27 and with this task); O-S8-3, O-S8-7, O-S8-8 not taken; S8-06, S8-28 – S8-31 carried to sprint 09 (owner, 2026-12-16); the close-out table and the success criteria; #580 changed Handoff 1.68 after S8-27. **`docs/`:** three ROADMAP versions (v8, v9, v10), against the „two newest“ rule of CLAUDE §2 | Owner, sprint close-out |
| P3 | **Task prompts of sprint 09:** step 5 of the generic template says „its row and summary entry in `README.md`“; the summary is now `summary.md`, and the client's layout is `layout-client.md` | Owner, with `TASK_PROMPTS.md` of sprint 09 |
| P4 | `CLAUDE.md` has 37 950 of 38 000 characters: the next rule needs room again. Candidates: the E2E rule of §3 (its helpers to `docs/codebase/quality.md`, keeping one sentence), the session rule's details (to `session.md`), the §5 command block of E2E | The next task that changes `CLAUDE.md` |
| P5 | ARC-05 has no subject once S8-31 removes the legacy filter: retire it or keep it as „no generic CRUD base“ (S8-25 P1) | TESTING decision with S8-31 |
| P6 | Version numbers may collide with a pull request merged first that writes ARCHITECTURE v149, TESTING v168, SPEC v2.110, Handoff 1.69, mapping 1.49 or section 2.178, or that adds a section to one of the split files: whichever merges second renumbers, and a section written for a split file goes into the file of its area | The second pull request to merge |
| P7 | The task fitted one session | – |
