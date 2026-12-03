# S7-20 — Criterion splits: several successors

> **Sprint:** 07 · **Task:** S7-20 (2 points; ROADMAP M6.0d) · **Issues:** #238 (TECH_DEBT TD-31)
> **Requirements / invariants:** ARCHITECTURE §5.1, ADR-002; SPEC R-LST-14, §8.10; **CAT-22**, **CAT-23** and **CAT-05** stay `active` and gain the split; **CAT-03**, **CAT-04** stay `planned` (S7-23) — CAT-03 is reworded and TESTING V446 records what both rely on. New versions `TESTING_v122.md` (V442 – V446), `ARCHITECTURE_v116.md` (C204), SPEC v2.73
> **Status:** done — pull request open (2026-12-03)
> **Scope:** exactly the row of S7-20: a criterion can name several successors (Catalog migration), the release folder validation and the importer follow, the MiniCatalog gets a split, the carry-over of saved lists handles it, TESTING records what CAT-03/04 need. Not in scope: cross-release matching itself (S7-23), any endpoint, screen or UX key, a new dependency.
> **Owner decisions (2026-12-03, on the plan: „1a, 2a, 3a, 4a — go ahead“):** **O-S7-10 (a)** a criterion can name several successors, and a carried-over decision goes to every successor · **2 (a)** the successors are rows of a child table, so no stored row is modified · **3 (a)** the whole decision goes to every part: included or excluded, level, weight and note · **4 (a)** in cross-release matching a split or a merge stays „not 1:1“ → `NotCoveredByThisRelease`; an assessment is never copied to the parts.

## 0. Plan (written before the code)

- **Starting point:** `main` at efc7d957 (S7-03 merged, #492). `Criterion.SupersededByKey` holds one key; the folder format can already write a split (two files name the same old key in `supersedes`), but the validator and `MarkSupersededBy` refuse it; `CatalogCarryOverResult.Successors` maps one old revision to one new one.
- **Build:** the table `CriterionSuccessors` with a migration that carries the stored keys; validator and importer accept a split; the carry-over names several successors and the copy gives the decision to each; the MiniCatalog and its folders get a split.
- **Invariants:** none activated; CAT-22 and CAT-23 with split cases; CAT-03 reworded.
- **Tests:** unit (criterion, validator, MiniCatalog), integration (import, migration, carry-over, copy).
- **Migration:** one, Catalog module. **One session:** yes.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The release folder JSON already expresses a split; only the checks refused it | No format change. The validator keeps „a key twice in one criterion“ and „a key of this release“; the cross-file check goes |
| F2 | `MarkSupersededBy(key)` ran once per naming criterion, so the second part of a split met a criterion that already had a successor | `MarkSupersededBy(keys)` takes all successors of one import; the importer collects them over the whole folder first. A later import with another set is still refused: a rename cannot become a split afterwards |
| F3 | `CatalogImmutabilityInterceptor` allowed one change of a stored `Criterion`: a first `SupersededByKey` | With rows of their own the exception is gone; the only allowed change of a stored catalog row is `CatalogRelease.IsActive` |
| F4 | EF scaffolded the migration as „drop the column, create the table“ | Written by hand: create, copy, drop. `Down` restores one key per criterion (of a split the first in key order) |
| F5 | The folder `T.1` is the release the dev and E2E stacks run, and E2E could not be run locally | The split criterion `99.12` and its parts apply only to Mobile (offen) with Video. No E2E test selects that pair, J1's key list (Web and Software (offen) with Audio) does not contain it, and neither the client nor E2E reads the release's criterion count |
| F6 | A weight applies only while the level is B (draft check) | The copy test sets exclusion, weight and note on `99.12`; the part recommended A keeps the weight as „B chosen“ (owner decision S5-21 a), the part recommended B keeps it without a chosen level |
| F7 | A third release built from the `T.2` folder still named the `T.1` keys in `supersedes`, which the importer rightly refuses | The chain tests strip `supersedes` from the copied files and add only their own |
| F8 | The S3-16 review relied on `xmin` of `Criterion` to stop two imports that set a successor at the same moment | No longer true for successors (R3, open point 3) |

## 2. Changes

| File | Change |
|---|---|
| `src/…Catalog/Domain/CriterionSuccessor.cs` (new), `Persistence/Configurations/CriterionSuccessorConfiguration.cs` (new) | The row `CriterionId`, `SuccessorKey`; table `catalog."CriterionSuccessors"`, primary key both, foreign key to the criterion (restrict) |
| `src/…Catalog/Domain/Criterion.cs` | `Successors`, `SuccessorKeys` instead of `SupersededByKey`; `Create(…, supersededByKeys)`; `MarkSupersededBy(keys)`: once and all together, the same set again nothing, another set `PublishedCatalogChangeException`, its own key or no key `ArgumentException` |
| `src/…Catalog/Persistence/Migrations/20261203130042_AddCriterionSuccessors.cs` (+ designer, snapshot) | Create the table, `INSERT … SELECT` of every stored `SupersededByKey`, drop the column; `Down` the other way round |
| `src/…Catalog/Persistence/CatalogDbContext.cs`, `CriterionConfiguration.cs`, `CatalogImmutabilityInterceptor.cs` | The set and the configuration; the interceptor's exception for `Criterion` removed |
| `src/…Catalog/Releases/ReleaseFolderValidator.cs`, `ReleaseDefinition.cs` | Several criteria may name the same old key; a key twice within one criterion is refused |
| `src/…Catalog/Releases/CatalogReleaseImporter.cs` | The previous release is loaded with the successors of its criteria; `MarkPredecessors` runs once after all criteria and stores the successors of each old key together |
| `src/…Catalog.Contracts/ICatalogReleaseCarryOver.cs` | `CatalogCarryOverResult.Successors`: revision → revisions (list order, never empty) |
| `src/…Catalog/Criteria/CatalogReleaseCarryOver.cs` | One query for all successor rows; each branch followed until it meets a key of the active selection |
| `src/…Configurator/Configurations/ConfigurationService.cs` | The copy gives a split criterion's decision to every part; precedence and report unchanged |
| `tests/…Shared/Fixtures/MiniCatalog.cs`, `Fixtures/Releases/T.1/criteria/99.12.json`, `T.2/criteria/99.12a.json`, `99.12b.json` (new), `ReleaseDefinitions.cs`, `Builders/Catalog/CatalogCriterionBuilder.cs` | The split case; `SupersededBy(params string[])` |
| `tests/…Unit/Catalog/CriterionSuccessorTests.cs`, `MiniCatalogTests.cs`, `Releases/ReleaseFolderValidationTests.cs` | The rules of `MarkSupersededBy` (INV:CAT-05); rename 1:1, merge and split not; a split is read, a key twice is refused |
| `tests/…Integration/Catalog/CatalogImportTests.cs`, `MiniCatalogPersistenceTests.cs`, `CatalogSelectionResolverTests.cs` | Five successor rows; INV:CAT-23 INV:CAT-05 `Import_OtherSuccessorsForACriterionThatHasSome_WritesNothing`; a successor row cannot be deleted; the counts of the larger MiniCatalog |
| `tests/…Integration/Catalog/CatalogCarryOverSuccessorTests.cs` (new) | INV:CAT-22: every part in list order; a part renamed in a third release; parts merged again |
| `tests/…Integration/Configurator/SavedListChangeTests.cs` | INV:CAT-22 `Copy_ListWithASplitCriterion_GivesItsWholeDecisionToEveryPart` |
| `tests/…Integration/Persistence/CriterionSuccessorsMigrationTests.cs` (new) | INV:CAT-05: stored successors become rows, nothing else changes; `Down` |
| `docs/TESTING_v122.md` (renamed from v121) | V442 – V446; CAT-03, CAT-05, CAT-22 wording; §6.1; §6.2 MiniCatalog |
| `docs/ARCHITECTURE_v116.md` (renamed from v115) | C204; §5.1 entity rows, import paragraph, matching table; the note at §16.3.1 |
| `docs/SPEC_v2.md` | v2.73: §8.10 copies; header |
| `docs/CODEBASE_v1.md` | §2.129, the sentence in §2.0, pointers in §2.16 – §2.18, two layout lines |
| `docs/TECHNICAL.md` | §5.1: how a release names a rename, a merge and a split, and that successors are set once |
| `docs/sprints/sprint_07/SPRINT_07.md` | O-S7-10 marked as decided |

**How existing rows are carried.** A criterion is the identity that releases share; its successor was one column on that row. The migration copies each value into one row of the new table before it drops the column. Releases, revisions, the rows that join them, and key, kind and creation time of every criterion stay as they are — the migration test compares them before and after.

**What CAT-03/04 rely on** is TESTING V446: the successor rows, „1:1“ as one successor with this one predecessor, no assessment copied to a part, and that matching needs its own member in `Catalog.Contracts`.

## 3. Self-review (CLAUDE §6.7, §6.8)

`/engineering:code-review` on the diff; verdict: approve.

| # | Finding | Sorting |
|---|---|---|
| R1 | Migration: the scaffolded order would have lost every stored successor | **Fixed** before the first run (F4); covered by the migration test |
| R2 | `MarkSupersededBy` on a stored criterion that was loaded without its successors cannot see them and would add others | **Fixed** as far as today's code goes: the only caller, the importer, includes them; the method's remark and CODEBASE §2.129 say so. A guard in the database would be a new mechanism — won't add |
| R3 | Two imports at the same moment that name successors for the same criterion are no longer stopped by `xmin` of the criterion (S3-16 R1) | **Won't fix**: one maintainer runs the command by hand, one release at a time; open point 3 |
| R4 | N+1: the carry-over reads all successor rows with one query (bounded by the catalog, as before); the importer adds one include to its split query | No finding |
| R5 | Security: no endpoint, no input path, no log statement; the migration's SQL has no parameters; no `IgnoreQueryFilters()` or raw SQL in production code | No finding |
| R6 | A cycle in successors across releases (a key that comes back and is replaced by its own predecessor) | No finding: the walk keeps a `seen` set per criterion, as before |
| R7 | `Down` loses all but one successor of a split | **Won't fix**: stated in the migration; a rollback after a release with a split restores the backup (TECHNICAL §4.2) |

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `dotnet format ProcureAccess.sln --verify-no-changes` | ✅ |
| 2 | `dotnet build ProcureAccess.sln -warnaserror …` | ✅ 0 warnings |
| 3 | Unit tests | ✅ 1072 passed |
| 4 | Architecture tests | ✅ 75 passed |
| 5 | Integration tests (Testcontainers, PostgreSQL 17) | ✅ 1313 passed (full run; afterwards only a display name and comments changed, and the import, migration and carry-over classes ran again: 18 passed) |
| 6 | `node scripts/check-invariants.mjs` (reads `TESTING_v122.md`), `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images` | ✅ all five |
| 7 | `check-api-notices` | ✅ 38 packages, 0 errors |
| 8 | `reuse lint-file` on the ten new files (the full `reuse lint` cannot run in a worktree; CI runs it) | ✅ |
| 9 | Client (lint, Vitest) | not run: no client file changes; CI |
| 10 | **E2E** | **not run locally**: another session used the one local E2E stack (TD-74). `T.1` gets one criterion more; F5 says why no spec should see it. CI decides |

## 5. Open points

| # | Point | For |
|---|---|---|
| 1 | **Chains in cross-release matching.** Decision 4 (a) covers one step. Proposal for a chain over several releases: compare only while every step is 1:1; any split or merge on the way → `NotCoveredByThisRelease` (TESTING V446 (3)) | owner, with S7-23 |
| 2 | Matching needs the successors through `Catalog.Contracts`; `ICatalogReleaseCarryOver` serves the copy of lists only | S7-23 |
| 3 | Two `catalog import` runs at the same moment (R3). A unique rule cannot express „all successors at once“; an advisory lock in the importer would | TECH_DEBT at the sprint end, low |
| 4 | The notice after a copy (`criteria.list.copy.done`, `.notCarried`) does not say that a decision now stands on several criteria; a note is then there twice. No UX key exists for it and decision 3 (a) asks for none | owner, if the pilot shows a need |
| 5 | `TECH_DEBT` (TD-31 resolved) and `ROADMAP` (M6.0d done) get their new versions at the sprint end (process step 14) | sprint close-out |
| 6 | After the merge: `down -v` the dev stack once, its stored `T.1` is the old one. The E2E stack starts on an empty in-memory database each time | whoever runs the dev stack |
| 7 | The format description of S3-15 (a sprint 03 protocol) still says „no split“; it is history. Current: CODEBASE §2.129, ARCHITECTURE C204, TECHNICAL §5.1 | — |
