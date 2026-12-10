# S8-22b — S81 on the server: merging a duplicate and folding every directory read

> **Sprint:** 08 · **Task:** S8-22, part b (of 3 points) · **Issues:** none
> **Requirements / invariants:** R-ADM-02 (server, the merge); no invariant changes status — **PUB-07** is complete (reads of a merged product resolve to the target), **TEN-06** gains the merge endpoint; cases for DIR-01, PUB-13, PRV-04, API-01, SIG-02. New versions `TESTING_v160.md` (V634 – V637; v158 deleted), `ARCHITECTURE_v146.md` (C234; v144 deleted), SPEC v2.102 (§8.31)
> **Status:** done — pull request #560 merged (2026-12-10)
> **Scope:** `POST /api/v1/admin/products/{id}/merge`; `SoftwareProduct.FollowMergeOf`; `MergedProducts` and its use in the search, the product page, the entry detail, the comparison, „Meine Beiträge“, the identity read and the Workspace's view of a candidate's entry; a duplicate's id answers its target, and S41 and S51 replace their address; one merged product in the test directory. Part a (the product requests): `S8-22a_s81_requests.md`, PR #558, merged. **Not in this task (S8-23):** the screen S81. **No EF migration**, no new package, project or project reference, no UI string.
> **Owner decisions:** from the plan of S8-22 (2026-12-10): **4 (a)** the API answers a duplicate's id with the target's content and the target's id, and S41 and S51 replace their address · **5 (a)** chains are flattened at merge time, so every read folds with one join · O-S8-5 (a) the merge is written to the administration log. No new decision was needed.

## 0. Plan (written before the code)

- **Starting point:** `main` at 1105b020 (S8-22a merged). `SoftwareProduct.MergeInto` has no caller; the search, the product page and the entry detail drop a merged product; the log has `ProductMerged` and its target column.
- **Merge:** the endpoint for PlatformAdmin; a merged target means its target; earlier duplicates are re-pointed in the same transaction; once, never into itself; two concurrent merges settled by a serializable transaction; one log row.
- **Folding:** one helper, used by every read that shows a product's entries.
- **Redirect:** the resolvers of S41 and S51.
- **Seeder:** one merged product under a target no E2E spec counts.
- **Invariants:** none flips. **Migration:** none. **Sessions:** one.

**Deviations from the plan.** (1) Three existing tests said „a merged product answers 404“ (search, product page, entry detail); they now say what decision 4 (a) asks for. (2) The seeder publishes the entries of the duplicate under the duplicate on every start — otherwise a second start would publish them under the target and report a conflict. (3) `CLAUDE.md` §7 names `MergedProducts` (a rule for every later read); the sentence around it was shortened to stay under 40 000 characters (39 979). (4) The redirect has no E2E case in the browser: that needs a merge made by an administrator there, which S8-23 brings; the seeded product is checked in E2E by its entries.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | A chain A → B → C cannot be followed in SQL without a recursive query (raw SQL, TEN-02) | Decision 5 (a): `FollowMergeOf` re-points the earlier duplicates at the merge |
| F2 | A into B while B goes into C would still store a chain | The merge runs in a serializable transaction; no raw SQL, no row lock |
| F3 | `ProductPage` found a product with „`MergedIntoId == null`“ and its entries by `SoftwareProductId == id` | The resolver for the product, `MergedProducts.CountingAs` for its entries |
| F4 | „Merken“ (R-CAN-01) has no server code | Nothing to fold; `ICandidateEntries`, which the Workspace links by, names the target |
| F5 | The seeder resolved a stored product to its target before publishing (S7-23) | A product of the data that is a duplicate keeps its own id (deviation 2) |
| F6 | The E2E support file said „none is merged“ and counts 25 listed products | The duplicate is a 26th product that is not listed; the count stays |
| F7 | Public answers are cached (search an hour, product page five minutes) | Stated in SPEC §8.31 and `TECHNICAL.md` §5.3; no change |

## 2. Changes

**Server (Directory).**

| File | Change |
|---|---|
| `Domain/SoftwareProduct.cs` | `FollowMergeOf` |
| `Domain/AdministrationLogEntry.cs` | `ProductMerged` |
| `Identity/MergedProducts.cs` | New. `CountingAs`, `Fold`, `FoldedEntry` |
| `Administration/ProductMergeAdministration.cs`, `ProductMergeEndpoint.cs` | New. The merge and its endpoint |
| `Search/DirectorySearch.cs` | Every count, filter and order by the folded product |
| `Entries/ProductPage.cs`, `ProductPageEndpoints.cs` | A duplicate's id answers its target; entries of the product and its duplicates; an entry of a duplicate has a detail |
| `MyContributions/MyContributionList.cs`, `Identity/ProductIdentityEndpoint.cs`, `Publication/CandidateEntries.cs` | The target's id and name; `hasPage` through the duplicates |
| `Seeding/TestDirectoryData.cs`, `TestDirectorySeeder.cs` | `MergedInto`, one merged product, `MergeDuplicatesAsync` |
| `DirectoryModule.cs` | The service and the endpoint in the group `/admin` |

**Client.** `features/directory/pages/merged-product-redirect.ts`; `productPageResolver` and `experienceReportResolver` return its redirect.

**Tests.** TESTING V634 – V637. Integration: `ProductMergeTests` (new), `DirectorySearchTests`, `ProductPageTests`, `DirectoryComparisonTests`, `Operations/TestDirectorySeedTests`. Unit: `SoftwareProductTests`, `ProductRequestTests`, `TestDirectoryDataTests`. Architecture: `DirectoryReadContractTests`. FE: `merged-product-redirect.spec.ts`. E2E: `directory/s41-product.spec.ts`, `support/directory.ts`.

**Documents.** TESTING v160, ARCHITECTURE v146 (C234), SPEC v2.102 (§8.31 and the notes in §8.14 – §8.16), `TECHNICAL.md` §5.3, `docs/codebase/` (directory-domain §2.170, directory-read, README, layout, claude-md-history), `CLAUDE.md` §7, SPRINT_08, TASK_PROMPTS. No UX copy, Handoff or Figma mapping change. `TECH_DEBT` gets its new version at the end of the sprint: the step-7 row „R-ADM-02 folds a merged duplicate's entries … `MergeInto` has no caller“ is done with this task.

## 3. Self-review (CLAUDE §6.7, §6.8)

| # | Finding | Sorting |
|---|---|---|
| R1 | Security: the endpoint is in the group that requires the role; antiforgery by the middleware; the API-01 scan covers the route | No finding |
| R2 | PUB-13: the merge changes two columns of `SoftwareProducts` through entities and `SaveChanges`; no entry, no version, no bulk statement, no raw SQL | No finding |
| R3 | Correctness: no circle can be written — the target is resolved first, and a target that resolves to the product itself is refused; `FollowMergeOf` refuses to point at itself | No finding |
| R4 | The catch of the merge also took a retry limit reached for another reason (a lost connection) for „another merge ran“ (409) | **Fixed** — only PostgreSQL's 40001, also inside a retry-limit exception |
| R5 | Queries: the search joins the products once more per entry subquery; the product page asks one `IN (subquery)`; no query per row | No finding |
| R6 | A republication of a duplicate's entry stays with the duplicate, and the preview of a vendor republication shows the duplicate's own name | **Open point P2** — the entry is folded on every read; the preview is S55's (S8-19/20) |
| R7 | For the age of a public cache an answer may show the state before a merge | **Won't fix** — as every public answer after a publication or a withdrawal (O-S8-4); stated for the operator |
| R8 | The name and vendor of a duplicate are not searched | **Open point P1** |

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `dotnet format ProcureAccess.sln --verify-no-changes` | ✅ |
| 2 | `dotnet build ProcureAccess.sln -warnaserror …` | ✅ 0 warnings |
| 3 | Unit, Architecture, Integration | full run: 3 321 tests, 1 failed — the new seeder test asked the search for a page size it refuses; fixed, and its class and `ProductMergeTests` run again ✅ (27) after R4 |
| 4 | Client: `ng test` (1 588), `npm run lint` | ✅ |
| 5 | `check-invariants`, `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images`, `reuse lint` | ✅ |
| 6 | E2E | **left to CI** — another stack ran locally; `e2e` typecheck and lint ✅ |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | A search for the name of a merged duplicate finds nothing; the target is found by its own name only | **decided: (a)** leave it, as built and as SPEC §8.14 says (owner, 2026-12-10, after the merge of #560); (b) the search also matches the names of a product's duplicates — not built |
| P2 | A republication of a duplicate's entry (Flow B, Flow E) stays with the duplicate; S55's preview of such a republication names the duplicate | S8-20 or S8-26: resolve the shown product; the stored entry stays |
| P3 | The redirect of a duplicate's address has no E2E case in the browser | S8-23, with the merge dialog of S81 |
| P4 | A merge cannot be undone through the API | as `admin.merge.note` says; by hand with the log (`TECHNICAL.md` §5.3) |
| P5 | Carried from S8-22a: P2 (account deletion and the log's user id, S8-24), P3 (no resend of an e-mail), P4 (no paging), P5 (accept with an existing product), P7 (two H1 for a moment in WebKit) | as named there |
