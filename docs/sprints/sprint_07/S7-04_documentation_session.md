<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S7-04 — Documentation session and the CODEBASE split

> **Sprint:** 07, task S7-04 (P0, debt, 1.5 points). **Issues:** none (`TECH_DEBT_v7.md` TD-100, TD-101).
> **Requirements / invariants:** no requirement changes. **OPS-05** new and `active` (the metric queries of R-MET-02, carried by `MetricQueryTests` since S6-30; owner decision 4 (a)). New versions `ARCHITECTURE_v129.md` (C217; v127 deleted), `TESTING_v136.md` (V506; v134 deleted), SPEC v2.82 in `SPEC_v2.md`, Handoff 1.55, Figma mapping 1.42; `docs/CODEBASE_v1.md` split into `docs/codebase/` and deleted.
> **Status:** done by Claude Code (2026-12-04); pull request #514 open. One session. No EF migration, no new dependency or project, no screen (so no Figma comparison), no UI string.
> **Scope:** the sprint row: the documentation drift of sprints 06 and 07 (TD-100 and the open points of the protocols that name ARCHITECTURE, SPEC, TESTING, the Handoff, the Figma mapping or code comments); the CODEBASE split per O-S7-12 (TD-101), with `CLAUDE.md` and the generic template of `TASK_PROMPTS.md` pointing to the new place. Also, on the owner's request with the task: the result of the first full staging dump (S7-10 checklist C6). Not in scope (the owner's control chat): ROADMAP, the SPRINT_07 close-out, `TECH_DEBT_v8.md`. PRD, Kriterienkatalog and UX copy are owner documents: §5 P1 lists the proposed changes.
> **Owner decisions (2026-12-04, with the plan):**
> - **O-S7-12 (a)** — split `CODEBASE_v1.md` into `docs/codebase/<area>.md` without a version number (like `TECHNICAL.md`), with a short index `README.md` that finds every task ID and section number; the sections move verbatim and keep their numbers; `CODEBASE_v1.md` is deleted (git history).
> - **2 (a)** — `CLAUDE.md` §3 „State of the code“ shortened to the step status and the pointer to the index, which names every built task.
> - **3 (a)** — ADR-013 gets the sentence on transitive majors (S7-03 open point 2).
> - **4 (a)** — a new invariant OPS-05 for the metric queries; `MetricQueryTests` gets its tag.

## 1. Starting point

`main` at `39edb31f` (#513 merged). The open points of all 36 protocols of sprint 06 and the 31 files of sprint 07 were swept (section 5 in full, section 3 for won't-fix items naming a document) and each was checked against the current documents.

| # | Finding | Consequence |
|---|---|---|
| F1 | Highest versions: ARCHITECTURE v128, TESTING v135, SPEC v2.81, UX copy v54, Handoff 1.54, mapping 1.41, CODEBASE v1, TECH_DEBT v7 | ARCHITECTURE v129, TESTING v136 (third-newest deleted); SPEC v2.82, Handoff 1.55, mapping 1.42 |
| F2 | `CODEBASE_v1.md` had **485 176 characters** in 145 sections of §2 (2.0 – 2.143, the number 2.120 used twice: S7-01 and S7-05, S7-08 open point 7), §3 layout 31 683, §4 commands 20 646, §1 history 14 283 | Split (O-S7-12) |
| F3 | `CLAUDE.md` at **39 999 of 40 000 characters** (`wc -m`; 40 234 bytes — protocols S7-25 to S7-29 mixed the two units); its §3 list of step-6 tasks lacked S7-24, S7-26, S7-28, S7-29 (S7-28a P5, S7-29 P6) | Decision 2 (a) |
| F4 | ARCHITECTURE §9.1 still said „`TECHNICAL.md` documents the key store (until then … S4-26 … §6)“ — it does, in §7.6 (TD-100, S6-30 P5); input list named UX copy v50, Handoff 1.46, mapping 1.36, SPEC v2.78, `CODEBASE_v1.md`; §7.1 „offset-based everywhere“ while the saved lists and the project list have no paging (S6-11 P5); no „Changes from v41“ heading: C128 (v42) stood under „Changes from v42“ with C129 (v43) (S6-09 P4, TD-100) | C217 |
| F5 | ADR-013 does not cover majors that come in transitively (S7-03 P2) | Decision 3 (a), C217 (4) |
| F6 | SPEC §9.2 said only „Queries live in `TECHNICAL.md`“; TESTING named neither R-MET-02 nor `MetricQueryTests` (TD-100, S6-30 P5) | v2.82-1; OPS-05, V506 |
| F7 | Handoff sources named ARCHITECTURE v107, TESTING v114, SPEC v2.69, mapping 1.36 and „keys checked against v48“ (S7-08 P4, S7-09 P5, S7-10 P7) | Handoff 1.55 |
| F8 | Already done by earlier tasks, no change: SPEC and TESTING headers current; the mapping's related line current except its own new versions; the S34 tabs „as built“ in Handoff §5.1 since 1.46 (S6-16 P3); SPEC R-SHL-07 and SD17 with the client folder (S6-28 P3); TESTING §8.2 names the two CI smokes (S6-07 P1); O-28, O-30, O-31 closed in ARCHITECTURE §16.5 and SPEC §13, O-33 recorded in both | – |
| F9 | `CODEBASE` §2.81 said the session warning can be checked only on the E2E stack; S6-02 made the dev-server health watcher send no cookie (TD-64, TD-100) | Corrected in `session.md` |
| F10 | `TECHNICAL.md` §1 said „Directory and Moderation are still empty“ (stale since S7-21) | Corrected with the pointer |
| F11 | No code comment names a deleted versioned document (grep of `src`, `CLIENT`, `e2e`, `scripts`, `.github`: only the fixtures of `check-invariants.test.mjs`) | No comment changed |
| F12 | TD-100 items in sprint-06 documents: the S6-13 row of `SPRINT_06.md` does not say the slice rework moved there (S6-23 P5); the S6-10 prompt names `S6-10_users_identityaccess.md` (S6-10b P5) | Bracketed notes, as S6-09 did for `SPRINT_05.md` |
| F13 | Staging checklist C6 open: the first dump was of the empty database (873 bytes). The owner reported with the task: more dumps now, larger, the newest 188 161 bytes | C6 ticked, S7-10 §6.3 |

## 2. Changes

| File | Change | Why |
|---|---|---|
| `docs/codebase/` (new, 22 files) | `README.md` — index: status and how to use it (one file per area, no version number; a new section gets the next free number, its row in §3 and its entry in §2; no file may reach 40 000 characters), §1 files by area with their section numbers, §2 the summary (former §2.0), §3 every section number with its task, title and file. 18 area files (`foundation`, `client-shell`, `catalog`, `configurator`, `export`, `session`, `accounts`, `organisations`, `saved-lists`, `account-settings`, `workspace-projects`, `workspace-candidates`, `concurrency`, `directory-domain`, `directory-read`, `directory-client`, `operations`, `quality`), each with a header naming its area; `layout.md` (former §3), `commands.md` (former §4), `claude-md-history.md` (former §1, plus the line of this task). Sections moved verbatim with their numbers (`## 2.n …`); 2.120 → **2.120a** (S7-01) and **2.120b** (S7-05); §2.81's stale sentence corrected (F9); the summary's „its paragraph below“ now says „its section to the file of its area“. Largest file `layout.md` with 31 945 characters | O-S7-12, TD-101 |
| `docs/CODEBASE_v1.md` | Deleted (in the git history) | O-S7-12 |
| `CLAUDE.md` | Version line (split, tasks reflected); §2 row „Codebase state“ → `codebase/` with the index; §3 „State of the code“ shortened (decision 2 (a)), its pointer and the pointer of the rules; §4 layout pointer → `layout.md`; §5 → `commands.md`. 39 999 → **39 917** characters | O-S7-12; decision 2 (a) |
| `README.md`, `docs/TECHNICAL.md` | Pointers to `docs/codebase/` (README table; TECHNICAL §1 twice, §2 twice, §5, §9); TECHNICAL §1: Directory built since S7-21, Moderation still empty | O-S7-12; F10 |
| `docs/sprints/sprint_07/TASK_PROMPTS.md` | The generic template only (appendix): „Read first“ names the files of `docs/codebase/` and its index; step 5 names the section in the area's file, its row and summary entry in `README.md`, and `layout.md`. The prompts of sprint 07 stay as they were given | O-S7-12 |
| `docs/ARCHITECTURE_v129.md` (new, copy of v128) | Status v129 with its clause; inputs (`docs/codebase/`, UX copy v54, Handoff 1.55, mapping 1.42, SPEC v2.82, `TESTING_v136.md`); §9.1 key store → `TECHNICAL.md` §7.6; §7.1 paging as built; ADR-013 sentence on transitive majors; heading „Changes from v41“; „Changes from v128“ with **C217** | F4, F5; decision 3 (a) |
| `docs/ARCHITECTURE_v127.md` | Deleted (third-newest) | CLAUDE §2 |
| `docs/TESTING_v136.md` (new, copy of v135) | Status v136; inputs; §4.10 **OPS-05** `active`; §9 step 5 lists it; „Changes from v135“ with **V506** | F6; decision 4 (a) |
| `docs/TESTING_v134.md` | Deleted (third-newest) | CLAUDE §2 |
| `tests/…/Operations/MetricQueryTests.cs` | Both tests carry „INV:OPS-05“ in their display name and `[Trait("Invariant", "OPS-05")]`; the class comment names OPS-05. No logic changed | Decision 4 (a) |
| `docs/SPEC_v2.md` | v2.82: status, current-versions line, §9.2 (`TECHNICAL.md` §8, OPS-05), „Changes in v2.82“ (v2.82-1, v2.82-2) | F6 |
| `docs/design_handoff_procureaccess_v1.md` | v1.55: sources name the current versions; the 340 keys and key prefixes named in the Handoff checked against UX copy v54 and `de.json` (scratchpad script, as S6-09 F6): all resolve, the one wildcard `contribute.report.*.short` to three keys of the UX copy | F7 |
| `docs/figma_code_mapping_procureaccess_v1.md` | v1.42: related line; no node ID, path, tag or status changed | Headers |
| `docs/sprints/sprint_07/S7-10_staging_checklist.md`, `S7-10_staging_from_ci.md` | C6 ticked with the owner's result (more and larger dumps, the newest 188 161 bytes; modes and health state not reported); status line and §6.3 say the first full dump is confirmed | F13 (owner request) |
| `docs/sprints/sprint_06/SPRINT_06.md`, `TASK_PROMPTS.md` | Bracketed notes „note of S7-04“: the S6-13 row (slice rework moved there by S6-23 D2 (a), then left to step 6 by S6-13 D3 (a)); the S6-10 prompt (split into S6-10a and S6-10b with their protocol names) | F12, TD-100 |

What C217 / V506 / v2.82 / 1.55 / 1.42 do not change: no requirement, acceptance criterion, limit or design. The one new rule sentence is ADR-013's (decision 3 (a)); OPS-05 makes an existing test a gate.

**Area grouping of the split.** The first cut had three files between 35 000 and 38 300 characters (workspace candidates, directory server, operations), which the next task of their area would have pushed over the limit. They were cut once more: the four concurrency sections (S6-20a, S6-20b, S6-21a, S6-21b) form `concurrency.md` (they span saved lists and workspace), the directory server is split into write side (`directory-domain.md`) and read side (`directory-read.md`), operations into `operations.md` (backup, deployment, staging, release) and `quality.md` (quick wins, CI smokes, Dependabot, E2E, accessibility guide).

## 3. Self-review (CLAUDE §6.7)

For a documentation pull request: does every new statement match the code, the protocols and the owner decisions, and does the split lose nothing? N+1 and a11y: not applicable; security: no secret, address or token in any change.

| # | Finding | Sorting |
|---|---|---|
| R1 | The split was checked by a scratchpad script against `git show HEAD:docs/CODEBASE_v1.md`: every non-heading line of the old file is in the new files except the six intended ones (old status and how-to-use lines, the §2 intro, the history line now extended, the summary's „below“, the §2.81 sentence); all 263 task IDs of the old file are found; each of the 145 section numbers (2.120 as 2.120a/b) is in exactly one area file and in the index; no file reaches 40 000 characters | Kept |
| R2 | Protocols, older document versions and TECH_DEBT cite „CODEBASE §2.n“, „CODEBASE §2.0“, „CODEBASE §3/§4“ and `CODEBASE_v1.md`. They are history (CLAUDE §2) and stay as they are; the numbers still resolve through the index §3, and §2.0, §3, §4 map to `README.md` §2, `layout.md`, `commands.md` (index §1). Only the two citations of the plain „§2.120“ are ambiguous; both protocols that use it name their task | Won't fix: history |
| R3 | `docs/codebase/*.md` carry no version number, unlike the rule „file names carry versions“ of CLAUDE §2. The document table says so in the row, as for `TECHNICAL.md` | As decided (O-S7-12) |
| R4 | `CLAUDE.md` gained only 82 characters (39 917): the new pointers are longer than the old ones, the shortened §3 list pays for them. The next rule still needs room; S7-27a P7's idea of trimming more of §3 stays a proposal (P4) | P4 |
| R5 | ARCHITECTURE §7.1's new sentence names only the two lists S6-11 named; the candidates of a project, the members of an organisation and the share links of a list are not paged either. They are bounded per project, organisation or list like the other two | Won't fix: §7.1 states the rule and the two named exceptions S6-11 decided; a full list of unpaged endpoints is not asked for |
| R6 | SPEC §13 has no row for ARCHITECTURE O-32 (renderer of the legal pages): it is an implementation and dependency question with no requirement behind it, like the other ARCHITECTURE-only rows | Kept as it is |
| R7 | The S7-10 checklist and protocol belong to another task; the owner gave the result with this task and asked for it to be recorded. Old text was struck through or extended with a dated, attributed note, not rewritten | Kept |
| R8 | OPS-05 is `active` with step 5, because S6-30 built `MetricQueryTests` during step 5; the step table lists it there | Kept |
| R9 | Review with `/engineering:code-review` over the hand-written diff: the Figma mapping's status line still began with „v1.41“ although its 1.42 clause was added | **Fixed** (correctness of the header) |

No correctness or security finding that affects behaviour; no further review round needed.

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `node scripts/check-invariants.mjs` | ✅ passed, reads `docs/TESTING_v136.md`; OPS-05 found in 2 tests |
| 2 | `node scripts/check-figma-links.mjs` | ✅ 21 checked, 5 not built yet, 0 pending |
| 3 | `node scripts/check-i18n.mjs` | ✅ 0 errors (UX copy v54) |
| 4 | `node scripts/check-icons.mjs`, `check-base-images.mjs` | ✅ |
| 5 | `node --test scripts/*.test.mjs` | ✅ 220 passed |
| 6 | `dotnet test --project tests/ProcureAccess.Tests.Integration --filter-class …MetricQueryTests` (SDK 10.0.404, Testcontainers) | ✅ 6 of 6 passed, with the new display names |
| 7 | `dotnet format whitespace --verify-no-changes` on `MetricQueryTests.cs` | ✅ |
| 8 | Split check (scratchpad script, R1) | ✅ 263 task IDs, 145 sections, 22 files, every file < 40 000 characters |
| 9 | Handoff keys against UX copy v54 and `de.json` (scratchpad script) | ✅ 340, none missing |
| 10 | References to `CODEBASE_v*`, `ARCHITECTURE_v127/128`, `TESTING_v134/135` outside protocols and the kept older versions (`grep`) | ✅ none |
| 11 | `reuse lint-file` on the 23 new files (in a worktree the full `reuse lint` scans build output) | ✅ compliant (`docs/**` by `REUSE.toml`, the protocol by its header); CI runs the full `reuse lint` |
| 12 | Build of the whole solution, unit, architecture, the other integration tests, Vitest, E2E | – not run: documents and two test attributes only; CI runs them |

## 5. Open points

| # | Point | Owner / when |
|---|---|---|
| P1 | **Owner documents, not edited here (TD-79).** **UX copy v54:** header „Aktuelle Fassungen“ (names SPEC v2.38, ARCHITECTURE v70, TESTING v78); rows still „Entwurf“ (v31 U133 – U137, v33 U140 – U144); U24 „S11 (Details)“; U130 names S20 for `org.left`; no `errors.generic` (legacy `ERROR.GENERIC`); `criteria.share.expiry.hint` writes the 🔧 values; S16's excluded card „Nicht in Ihrer Liste“; the organisation-switch announcement (TD-66, with S7-18); `criteria.priority.change` unused and the `changeLabel` hint, §5.4 „Ändern“; §6.3 has no row for `test-status-conflict` (S6-15 P1); „(optional)“ on S33's labels and `candidate.evidence.qualification` (S6-15 P2); S32's scope row reads „1 Mindestanforderungen (A)“ (S6-14 P2); German texts for `MatDatepickerIntl` (S6-17 P2); a text for a failed autosave, if the pilot needs it (S6-19a P2); `assessment.procedure.derived` unused (S6-19a P3); confirm `candidate.assessment.list`, U186 (S6-19b P1); an hours variant of `errors.rateLimit` (S6-26 P2); the text for an S14 delete after a conflict (O-29); telling saved lists with the same name apart (S7-07 P2); `directory.filter.useCase.noMatch` (S7-26 P3); a toggle text for `signals.fulfillment.unknown.explain`, or drop the text (S7-28a P2, S7-28b P6, S7-29 P5). **PRD v5:** header and the document list name ARCHITECTURE_v10, SPEC_v1, TESTING_v8, Handoff 1.12, UX copy v12. **Kriterienkatalog:** „Bezug“ header (ARCHITECTURE v10, TESTING v8, UX copy v12); §3.1, §7 and K-3 still name `SampleData.cs`. Each could also name `docs/codebase/` where it names `CODEBASE_v1.md` | Owner, next version of each document |
| P2 | **For the owner's control chat (not edited here):** `SPRINT_07.md` — O-S7-4, O-S7-5, O-S7-6 still show only the proposal (decided per S7-08, S7-09, S7-10), O-S7-12 likewise (decided 2026-12-04, see the header above); the a/b splits of S7-27 and S7-28 are single rows (S7-27a P8, S7-27b P7, S7-28a P6, S7-28b P7); the close-out table and the goal „dark theme released“ (S7-18 P3, S7-19 P2). **TECH_DEBT (next version):** TD-100 and TD-101 done by this pull request; the TD-only points the protocols of sprint 07 hand to the close-out (S7-02 P3, S7-03 P3, S7-05 P3, S7-07 P1, S7-08 P1/P2, S7-09 P5, S7-11 P6, S7-14 P5/P6, S7-15 P2, S7-20 P3/P5) | Owner, sprint close-out |
| P3 | **Proposed for CLAUDE §2 (S7-17 P5):** keep the tester's German pass protocols in `docs/a11y-reports/` (A11Y-07 waits for the first). Not added: no protocol exists yet, and `CLAUDE.md` has 83 characters left | With the first pass protocol (S7-18) |
| P4 | `CLAUDE.md` has 39 917 of 40 000 characters. The next task that adds a rule must move text first; candidates: the E2E paragraph of §3 (details to `docs/codebase/quality.md`) or the target layout of §4 (in ARCHITECTURE §4.3 already) | The next task that changes `CLAUDE.md` |
| P5 | Left as it is: TESTING §7.2 could take over the severity definitions of the tester's guide only if the owner wants them binding (S7-17 R-won't fix); `TECHNICAL.md` §8.2 gets queries for published entries and channel growth once a write path exists (S6-30 P8, step 6); a comment for #102 in `s10-step1.spec.ts` after the tester's pass (S7-17 P3) | When their trigger comes |
| P6 | The modes of the staging dumps and the backup container's health state were not reported with C6; the alert of S7-11 (`watch`) would mail on a failed or missing backup | Owner, at the next look at the server |
| P7 | Version numbers may collide with a pull request merged first that writes ARCHITECTURE v129, TESTING v136, SPEC v2.82, Handoff 1.55 or mapping 1.42, or that changes `CODEBASE_v1.md`: whichever merges second renumbers, and a CODEBASE paragraph written for v1 goes into the area file and the index | The second pull request to merge |
| P8 | The task fitted one session | – |
