# S7-27b — Read projections: entry detail and comparison with a criteria list

> **Sprint:** 07 · **Task:** S7-27, part b (the row has 5 points; ROADMAP M6.6 server, M6.9) · **Issues:** none
> **Requirements / invariants:** SPEC R-ENT-04, R-ENT-09 (server part), §8.16 (new), §8.15 (two fields); ARCHITECTURE §4.4 Flow C, §5.1, §5.5, §7.2, §7.3, ADR-003; **TEN-03** and **CAT-17** (directory part) flipped to `active`; **SIG-02, SIG-03, SIG-04, SIG-07, SIG-14, PUB-14, CAT-04, PRV-01, PRV-03, PRV-08, TEN-04, TEN-05, API-06** gain the entry detail and the compared variant. New versions `TESTING_v132.md` (V482 – V487; v130 deleted), `ARCHITECTURE_v126.md` (C214; v124 deleted), SPEC v2.78, CODEBASE §2.140 — renumbered after S7-26 (#508) merged first with TESTING v131, ARCHITECTURE v125 and CODEBASE §2.139.
> **Status:** done — pull request #510 open (2026-12-03)
> **Scope:** the rest of the row of S7-27 after part a (`S7-27a_read_projections.md`, open point 1): the entry detail `GET /api/v1/directory/entries/{id}` with the table per criterion and earlier versions, and the comparison with a criteria list of the caller's organisation on it and on the entries of a product. No screen (S7-28, S7-29), no write path, no UX key, no EF migration, no new package or project.
> **Owner decisions (2026-12-03, on the plan: „1a 2a 3a“):** **1 (a)** the compared list is named in a top-level `comparison { configurationId, name, release }`; `fulfillment` stays the eight counts in both variants — ARCHITECTURE §7.3 had the list's id and release inside `fulfillment`, against its own contract test and SIG-07 · **2 (a)** the entry detail answers test-result entries only; a report's id is 404 · **3 (a)** an earlier version can be compared like the current one. Applied without objection, as stated in the plan: compared are the *included requirement* criteria of the list, and any list the caller can read may be compared (Reader role is enough).

## 0. Plan (written before the code)

- **Starting point:** `main` at 342cbc81 (S7-27a merged, #509). The product page reads exist; `CrossReleaseProjection`, `ICatalogReleaseMatching` and `IConfigurationReader` are ready and unused by the Directory; the entries endpoint refuses `configurationId` (anonymous 401, signed in 400).
- **Build:** the entry detail; the comparison in the reader and the endpoints; no new contract.
- **Invariants:** TEN-03, CAT-17 (directory) `active`; the compared variant of the two-signal contracts. **Tests:** integration (who gets the comparison, the IDOR case, cross-release, procedure answers, the detail, versions), unit (the comparison rules), architecture (the new answer types), the authorization matrix.
- **Migration:** none. **One session:** yes.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | ARCHITECTURE §7.3 puts `configurationId` and `configurationRelease` inside `fulfillment`; the same section and SIG-07 demand exactly the eight counts there | Decision 1 (a): a top-level `comparison`; §7.3 gets an „as built“ paragraph |
| F2 | S42 is designed for test-result entries; a report is shown in full on S41 | Decision 2 (a): 404 for a report on the entry detail; an earlier version of a report is readable nowhere (open point 2) |
| F3 | `IConfigurationReader.FindAsync` reads through the organisation filter and returns `null` for another organisation's list | The comparison needs no role check and no organisation from the request: „not found“ is the one refusal (TEN-03) |
| F4 | The Workspace has a `ProcedureAnswerResponse`; Swagger refuses two schemas of one name (R1 of part a) | The Directory's type is `EntryProcedureAnswerResponse` |
| F5 | The current version of an entry is `CurrentVersionId`, not necessarily the highest number | `versions[]` marks the current one with `isCurrent` |
| F6 | `_listOfA` of `AuthorizationMatrixTests` names revision 1, which no imported release has | The two new matrix actions use a list saved through the API (`SavedListOfAAsync`) |

## 2. Changes

**Endpoints** (`src/ProcureAccess.Modules.Directory/Entries/ProductPageEndpoints.cs`)

- New `GET /entries/{id:guid}` with the optional `version` (one whole number from 1, else 400).
- `ReadComparisonAsync` decides the variant of `…/products/{id}/entries` and `…/entries/{id}` from the **presence** of `configurationId`: absent → public and cached; present → the comparison, which has its list or is refused (anonymous 401; not exactly one GUID 400; list not found for the caller 404). `Answer` returns a plain 200 for a comparison, so it keeps the platform's `no-store` and gets no `ETag`. The temporary 400 of part a for a signed-in request is gone.

**Comparison** (`Entries/Comparison.cs`)

- `ComparisonLoader` (scoped): the list through `IConfigurationReader`, its included criteria named and ordered by `ICatalogCriterionTitles` of its release and split into requirement and procedure criteria; the catalog's release match cached per statement release.
- `Comparison.Rows`: per requirement criterion of the list the projected value (`CrossReleaseProjection.Project`) and the note of the matched assessment. `Comparison.ProcedureAnswers`: `yes` / `no` / `notStated` from the evidences and the test status.

**Reader** (`Entries/ProductPage.cs`)

- `FindEntriesAsync(productId, list?)`; new `FindEntryAsync(entryId, version?, list?)`: a visible test-result entry of a product that is not merged, the version asked for, all versions by number and date.
- `ToEntry` counts the own scope or the compared rows with the same `FulfillmentCounts.Of`; a version without assessment rows has no counts and no table in both variants.

**Answer types** (`Entries/ProductPageResponses.cs`): `EntryDetailResponse`, `EntryVersionReference`, `EntryAssessmentResponse`, `ComparisonResponse`, `EntryProcedureAnswerResponse`; `EntryResponse` gains `procedureAnswers`, `ProductEntriesResponse` gains `comparison` (both `null` in the public variant). `EntryWireNames` names the projected values (`notCovered`) and the three answers.

**Tests**

- `Integration/PublishedDirectory/DirectoryComparisonTests` (new, 13 tests): TEN-03 (six callers on both paths; the IDOR case with identical 404 bodies; the parameter empty, malformed, in another case, repeated), SIG-02 / SIG-04 / SIG-07 compared, CAT-04 (`T.1` entry against a `T.2` list), CAT-17, PUB-14, SIG-14, the public detail, earlier versions, the 404 cases, TEN-04 / API-06, PRV-03 / PRV-08.
- `Unit/PublishedDirectory/ComparisonTests` (new): CAT-04, CAT-17.
- `Architecture/PublishedDirectory/DirectoryReadContractTests`: `EntryDetailResponse` in `Answers`; `ComparisonResponse` is an id, a name and a release and is reachable from no entry or report.
- `Tenancy/AuthorizationMatrixTests`: the actions `compare-product-entries` and `compare-entry` (twelve rows, also in the `no-store` theory).
- `ProductPageTests`: the two new `null` fields; the case „signed in with `configurationId` → 400“ removed.

**Documents:** TESTING v132, ARCHITECTURE v126 (C214; §4.3, §5.5, §7.2, §7.3), SPEC v2.78 (§8.16, §8.15, R-ENT-04, R-ENT-09), CODEBASE §2.0, §2.140, §3, CLAUDE.md (the state line names the task; no new rule).

## 3. Self-review (CLAUDE §6.7, §6.8)

Own pass over the diff plus one independent review of the server code (cache path, tenant isolation, earlier versions, projection, N+1). It found no correctness, security or privacy bug.

| # | Finding | Sorting |
|---|---|---|
| R1 | Security: can a request with `configurationId` — any case, empty, repeated, with `version` — get the public answer or an `ETag`? | No: only the branch without the parameter reaches `DirectoryJsonAnswer` (reviewed and tested for every form) |
| R2 | Security: can a member of B learn anything about a list of A? | No: the status, the problem type and the body equal those of a list that does not exist (tested by comparing the bodies); 401 and 400 are decided before any lookup |
| R3 | Privacy: an earlier version of a hidden entry, of a report or of a merged product | 404 in all cases, also with `version` and with a comparison (tested); the consent record is never loaded |
| R4 | Correctness: can a valid list make `Comparison.Rows` throw? | No: the match is made for the list's own release, so it covers every criterion of the list |
| R5 | N+1: per request one query each for the entry or product, the versions, the list, the profiles; one successor query per distinct statement release, cached for the request | No finding |
| R6 | A list whose included criteria are all procedure criteria gives an entry with assessments eight zeros (reviewer) | **Follow-up, not a bug:** the counts are true for that list (it has no requirement criterion). Whether S41 should show a note instead is a question for S7-28 (open point 4) |
| R7 | The 401 of the comparison has no problem type name (reviewer) | **Won't fix:** as the other hand-written 401 (`InvitationEndpoints`); Platform names the type by status |
| R8 | The list is looked up before `version` is validated (reviewer) | **Won't fix:** one query, and the 400 does not depend on whose list it is |
| R9 | A11y, UI texts | Not touched: no screen, no key. `notCovered` rows carry no note; `directory.entry.notCovered.rationale` is the client's text |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | green |
| `dotnet format ProcureAccess.sln --verify-no-changes` | green |
| `dotnet test --solution ProcureAccess.sln` | green: 2,735 tests, 0 failed — before and after the merge of `main` (S7-26) |
| `node scripts/check-invariants.mjs` | passed with TESTING v132 |
| `check-figma-links`, `check-i18n`, `check-icons`, `check-api-notices`, `check-base-images` | green (none touched) |
| `reuse lint` | compliant |
| Client tests, E2E | not run: no client or E2E file changed; CI runs them |

## 5. Open points

1. **Which lists S41 offers** (R-ENT-04: the organisation's lists and the copies of its active projects, labelled with the project name) is the client's concern in S7-28. The server compares with any list the caller can read. If the existing configuration and project endpoints do not give the client that set in one request, S7-28 proposes an endpoint.
2. **Earlier versions of an experience report** are readable nowhere (decision 2 (a)). Flow D decides it when a report can be republished.
3. **O-33** (the report part of K2) is unchanged.
4. **A list without requirement criteria** compares to eight zeros (R6). Proposal for S7-28: the compare select or K1 says that the list has no criteria to compare.
5. **A cached public answer can be an hour old**, as on the product page; the comparison is never cached.
6. **`CLAUDE.md` is at 39,999 of 40,000 characters** (unchanged from part a; this task added no rule and shortened the state line).
7. **`SPRINT_07.md` and `TASK_PROMPTS.md`** still name S7-27 as one task; with this PR the row is complete. Proposal: the close-out records the split a / b.
