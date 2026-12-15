# S8-26 — Contracts across the three write paths and the deferred invariant parts

> **Sprint:** 08 · **Task:** S8-26 (4 points; M6.9, M6.9d) · **Issues:** none
> **Requirements / invariants:** **DIR-03** flipped to `active`; cases for ARC-07, PUB-07, CAT-15, PUB-12, SIG-02, SIG-03, SIG-04, SIG-06, SIG-07, SIG-10, SIG-12, SIG-14, TEN-06, PRV-02 (client), TEN-01 (R-SHL-03). API-05, PRV-04 and SIG-10 with Flow B were complete before the task and are recorded as such. Every step-6 invariant of TESTING §9 is `active`, and what is still deferred of one is named with its step (TESTING V657). New versions `TESTING_v164.md` (V650 – V657; v162 deleted), SPEC v2.106 (header only)
> **Status:** done — pull request #566 open, not merged
> **Scope:** tests only. Three contract test classes over entries published through the real endpoints of Flows B, D and E, with their shared base; two cases in the ARC-07 architecture test; one integration test that lists the routes a platform role guards; tags and four new cases in five client specs. **No production code, no EF migration**, no new package, project or project reference, no UI string.
> **Owner decisions (2026-12-14, on the plan: „1a 2a 3a, one session ok“):** **D1 (a)** "no test bypasses the factory" means: the contract tests of this task use the real paths only; `PublishedEntryBuilder` stays, and ARC-07 gains a test-side allow-list · **D2 (a)** TEN-06 for `CatalogEditor`: a guard test over the endpoint metadata, and TESTING says that no step plans a `CatalogEditor` endpoint · **D3 (a)** DIR-03 becomes `active` in this task.

## 0. Plan (written before the code)

- **Starting point:** `main` at 10d1101f (S8-21b merged). The path tasks had built much of the row already (§1).
- **Tests:** one world built only through the three endpoints for the two-signal contracts; the same identity matches for the publisher of each path and a merged product in all three; per path, the accepted criteria and levels against `ScopeRatings` over the catalog's resolution; the test side of ARC-07; the role-guarded routes; the client tags and the DIR-03 cases.
- **Invariants:** DIR-03 `active`; the others gain cases. **EF migration:** none. **Production code:** none; a contract test that fails on real behaviour stops the task.
- **Session fit:** one session.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | **API-05** for publication, contribution and vendor publication is tested (`RateLimitTests`, V523, V566, V596) | Nothing to add |
| F2 | **PRV-04:** the endpoint scan that skips `GET /api/v1/account/export` exists since S8-12 (V509); the log part exists for Flows B, D and E (V521, V562, V595) | Nothing to add |
| F3 | **SIG-10** through Flow B is tested (V517) | Kept; the new signal contract repeats it beside real entries of the same product |
| F4 | **TEN-06:** `PlatformAdmin` is tested (V626, V634); `TestUsers.CatalogEditor` and `TestUsers.PlatformAdmin` exist and are stored as accounts beside the Tenants fixture. No route requires `CatalogEditor`: the catalog is imported by the command line (SPEC SD20), the legacy catalog controllers only read | D2 (a) |
| F5 | **ARC-07** already counts the callers of the factory (B, D, E, seeder) and of `resolver.Create` (B, E, seeder, and since S8-22a the acceptance of a product request). The prompt's "three callers of the resolver" predates S8-22a | The counts stay; added: each write path calls `resolver.ResolveAsync` |
| F6 | The sprint row's "no test bypasses the factory" contradicts `PublishedEntryBuilder`, which about 14 test classes use (accepted in S7-22 open point 7) | D1 (a) |
| F7 | **PUB-07:** no flow computes candidates; all ask `GET /directory/products/identity-matches` (V547) | "The same candidates" is tested as one endpoint asked by the publisher of each path, and by what each path links |
| F8 | **Scope:** only Flow E and the seeder call `ScopeRatings.ScopeCriterionOf`. Flow D reads `ICatalogReportCriteria`, whose criterion is another type, and converts with `ScopeRatings.Of`; Flow B converts in the Workspace, which cannot reach the Directory's internal class (a unit test holds the two conversions equal, V520) | The contract is written against `ScopeRatings` (`ScopeCriterionOf` for B and E, `Of` for D); no production change — see open point 2 |
| F9 | **DIR-03** was the only step-6 invariant still `planned`; the note is built and was tested untagged | D3 (a) |
| F10 | **R-SHL-03:** the projects' switch test exists and is tagged (V327); the compare select's cases existed untagged and did not check the options after the switch | Tagged; one assertion added |

## 2. Changes

| File | Change |
|---|---|
| `tests/…Integration/PublishedDirectory/WritePathTest.cs` (new) | Base of the contract tests across the paths: fixture, profiles, and one method per path that sends the real request. Stores directly only what a path reads |
| `…/WritePathScopeContractTests.cs` (new) | CAT-15, PUB-12: per path, every criterion of `T.1` with each of the six levels against the catalog's resolution converted by `ScopeRatings` |
| `…/WritePathIdentityContractTests.cs` (new) | PUB-07: the same matches for the publisher of each path; each path links the offered product; a merged duplicate means its target in all three |
| `…/WritePathSignalContractTests.cs` (new) | SIG-02, SIG-03, SIG-04, SIG-06, SIG-07, SIG-10, SIG-12, SIG-14 over one product with a statement of every kind, in the search, the product page, the entries, the entry detail and the comparison |
| `…/ProductPageTests.cs` | `CountNames`, `EntryFields`, `ReportFields` are `internal`, so the new class reads the same lists |
| `tests/…Architecture/PublishedDirectory/PublishedEntryConstructionTests.cs` | Two cases: each write path calls the factory and `resolver.ResolveAsync`; test code constructs entries only in the builder and the entity unit tests, and the `WritePath…` files use no entry builder |
| `tests/…Integration/Tenancy/PlatformRoleEndpointsTests.cs` (new) | TEN-06: the routes whose authorisation names a role are exactly the four of `/api/v1/admin`; none below `/api/v1/admin` is without a role |
| `entry-card.spec.ts`, `report-card.spec.ts`, `product-detail.spec.ts` | DIR-03: the two existing cases tagged; new: no note unless the server says `isStale` (card and report), a stale entry keeps its place in both orders of S41 |
| `product-detail.spec.ts`, `entry-detail.spec.ts` | TEN-01 (R-SHL-03): the two switch cases tagged; S41's also checks that only the other organisation's lists are offered |
| `candidate-overview.spec.ts` | PRV-02: the case of the private card tagged |
| `docs/TESTING_v164.md` | V650 – V657; DIR-03 `active`; notes in the rows of ARC-07, PUB-07, TEN-06, CAT-15, PUB-12, the SIG rows, PRV-02, TEN-01; §9 step 6 |
| `docs/SPEC_v2.md` | v2.106: the header names `TESTING_v164.md` |
| `docs/codebase/directory-domain.md` §2.174, `README.md`, `layout.md` | The new tests and how to use `WritePathTest` |

## 3. Self-review (CLAUDE §6.7, §6.8)

| # | Finding | Sorting |
|---|---|---|
| R1 | My first version of the ARC-07 case also forbade `SoftwareProducts` in the write paths. Flow E reads the product of the entry it republishes, which is correct | **Fixed:** assertion removed — it went beyond the plan |
| R2 | The guard for `/api/v1/admin` compared against the raw route text, which holds `v{version:apiVersion}`, so it could never fail | **Fixed:** the route is normalised before both checks |
| R3 | The scope oracle uses `ScopeRatings` itself, so a defect in the conversion would not be seen by the contract | **Won't fix:** the conversion has its own unit tests (`TestDirectoryDataTests`, `PublicationMappingTests`); the contract is "the path uses the catalog's resolution" |
| R4 | A mutation that put procedure criteria into Flow E's scope did not fail the Flow E test: the catalog resolves no procedure criterion without a stated test procedure, so the mutation changed nothing. The Flow D mutation (all six levels allowed) fails its test | **Won't fix:** `VendorPublicationTests` already refuses a procedure criterion by case (V592) |
| R5 | `WritePathSignalContractTests` builds its product once per test (about 12 requests) | **Won't fix:** three tests, 27 s for all eight contract tests together |
| R6 | `Names` / `AllNames` and the verdict pattern exist once more in the new class, as in `ProductPageTests` and `DirectoryComparisonTests` | **Follow-up (open point 4)**, not in this PR |
| R7 | The test-side ARC-07 case expected exactly four `WritePath…` files, so a fifth contract class would have failed it for no reason | **Fixed:** at least four |

Reviewed with `/engineering:code-review` over the whole diff, with the questions whether a test can pass without proving its name, and whether the tests depend on each other or on the order of the clock: no critical finding; R7 came from it. Security, N+1, accessibility: no production code changed. No secret, no real personal data; the new files carry SPDX headers.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet format ProcureAccess.sln --verify-no-changes` | no changes |
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet test --solution ProcureAccess.sln` | 3369 of 3369 (unit, architecture, integration in 9 min) |
| The eight contract tests and `PlatformRoleEndpointsTests` alone | green (8 + 1); `PublishedEntryConstructionTests` 7 of 7 |
| Mutation by hand: `ContributionService` allows all six levels | `FlowD_…` fails; sources restored |
| `npx ng test` | 1637 of 1637 in 149 files. A first run, started while the backend suite was running, had three failures whose names I did not record; the repeat on its own was green |
| `npm run lint` (client) | green |
| `node scripts/check-invariants.mjs` | passed against `TESTING_v164.md`; DIR-03 has 5 tests |
| `check-figma-links`, `check-i18n`, `check-icons` | green |
| `reuse lint` (Docker image) | compliant, 2200 of 2200 files |
| E2E | not run: no E2E file changed; CI runs it |
| After the merge of `main` (S8-24): format, strict build, `dotnet test --solution ProcureAccess.sln`, `check-invariants` against `TESTING_v164.md` | green; 3375 of 3375 |

## 5. Open points

1. **TECH_DEBT §5** ("Duties of the step-6 write paths", "Deferred invariant parts"): with this task the items ARC-07 / PUB-07 callers, the scope test per path, TEN-06, API-05, PRV-04, PRV-02 client, SIG-10, R-SHL-03 and DIR-03 are done. Left of that list: the A11Y-02 journeys J4 (S8-27) and J7 (S8-20), the EXP-05 file-store part (step 7). `TECH_DEBT_v8` records it at the end of the sprint (process step 14); not changed here.
2. **Flow D and Flow B do not call `ScopeRatings.ScopeCriterionOf`** (F8). Flow D could not without a second overload for `CatalogReportCriterion`; Flow B could only if the conversion moved to a contract both modules see. Both are held equal by tests now. Proposal: leave as built; no issue.
3. **TEN-06 for `CatalogEditor` has no step.** If a catalog editor is ever built, `PlatformRoleEndpointsTests` fails until its routes are listed.
4. **Shared JSON helpers of the directory contract tests** (R6): `Names`, `AllNames` and the verdict pattern exist in three classes. A small helper in `Tests.Integration/PublishedDirectory` would remove the copies; proposal: with the next task that touches one of them.
5. **The three client failures under load** (§4) were not identified. If a client test fails in CI on this PR, it is the first thing to look at.
6. **Merge of main (2026-12-14, after #565, S8-24).** S8-24 had taken `TESTING_v163`, SPEC v2.105 and codebase §2.173 while this task was open, so the pull request conflicted and got no CI run. Renumbered: `TESTING_v164` (V650 – V657; v162 deleted), SPEC v2.106, §2.174. S8-24 completed PRV-07 and the account-deletion part of PRV-10 and set PRV-06 `active` with its ⚖️ part left to the legal review; V657 says so. Checks repeated on the merged branch: see the last row of §4.
