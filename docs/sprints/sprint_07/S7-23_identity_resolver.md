# S7-23 — Product-identity resolver and cross-release matching

> **Sprint:** 07 · **Task:** S7-23 (4 points; ROADMAP M6.1) · **Issues:** none
> **Requirements / invariants:** ARCHITECTURE §5.1, §5.5, §12 step 6, ADR-002, ADR-005; SPEC R-PUB-03, R-CAN-02 (name hint, data side), R-ADM-02 (merge rule of the entity only); **CAT-03** and **PUB-07** (resolver part) flipped to `active`, **CAT-04** `active` with its projection part; **OPS-03** gains cases. New versions `TESTING_v126.md` (V453 – V458; v124 deleted), `ARCHITECTURE_v120.md` (C208; v118 deleted)
> **Status:** done — pull request open (2026-12-03)
> **Scope:** exactly the row of S7-23: the shared resolver with trigram matching (`pg_trgm`), the Directory migration for the extension and the index, cross-release matching on the successors of S7-20. No endpoint, no write path, no screen, no UX key, no new package or project, no admin merge action (S81), no counts or DTOs (S7-27).
> **Owner decisions (2026-12-03, on the plan: „1a 2 ok 3a 4a 5a“):** **1 (a)** the name decides whether a product is offered, the vendor only orders the list (ARCHITECTURE §5.5 said „on `NormalizedKey`“, the task „on name and vendor“) · **2** 🔧 `Directory:Identity:NameSimilarity` 0.3 and `MaxMatches` 10 · **3 (a)** the resolver follows `MergedIntoId` to the target and never offers a merged product; the factory stays unchanged (open point 2 of S7-22) · **4 (a)** PUB-07 is `active` with its resolver part, although the sprint row names only CAT-03 and CAT-04 (the TESTING plan listed it for this task) · **5 (a)** a chain over several releases is compared only while every step is 1:1 (open point 1 of S7-20).

## 0. Plan (written before the code)

- **Starting point:** `main` at e906588f (S7-21, S7-22 and S7-20 merged). `SoftwareProduct` has `NormalizedKey` and `MergedIntoId` without an index, a merge method or a resolver; the successors are stored but reach other modules only for the carry-over of lists; no `NotCoveredByThisRelease` in code.
- **Build:** `ProductIdentityResolver` (find, resolve, create without saving); `SoftwareProduct.MergeInto` as the entity rule; 🔧 settings validated at the start; `ICatalogReleaseMatching` in `Catalog.Contracts`; the Directory's projection with its own result type.
- **Invariants:** CAT-03, CAT-04 (projection part), PUB-07 (resolver part, decision 4 (a)).
- **Tests:** unit (matching per row of the §5.1 table, split, merge, chains; projection; merge rule; settings), integration on PostgreSQL (the three fixture cases, merged products, the limit, the migration).
- **Migration:** one, Directory (`pg_trgm` and the trigram index). **One session:** yes; the split line would have been resolver and migration (a) / matching (b).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | ARCHITECTURE §5.5 compares `NormalizedKey` (name and vendor joined); the task says „on name and vendor“. On the joined key a missing vendor on one side pulls the same product below any useful threshold | Decision 1 (a): names decide, the vendor orders. §5.5 reworded (C208). `NormalizedKey` stays and is not read by the resolver (open point 4) |
| F2 | The trigram functions (`EF.Functions.TrigramsAreSimilar`, `TrigramsSimilarity`) are part of `Npgsql.EntityFrameworkCore.PostgreSQL`, which the module already references | No new package, no raw SQL (the Directory module forbids it for changes; a read would have needed an allow-list entry) |
| F3 | PostgreSQL's index comparison `%` uses the server setting `pg_trgm.similarity_threshold` (0.3), not a parameter | The query asks the index with `%` and then applies the 🔧 setting; the start refuses a setting below 0.3; TECHNICAL §4.3 says to leave the server value |
| F4 | `pg_trgm` is a *trusted* extension (PostgreSQL 13+) | The application's user with `CREATE` on the database can create it; the compose stack needs nothing; a managed server may need an allow-list or an administrator (TECHNICAL §4.3) |
| F5 | `MergedIntoId` had no method, and the resolver's merged-product rule cannot be tested without a merged product | `SoftwareProduct.MergeInto` with the entity's rules only; no caller (R-ADM-02, S81 later) |
| F6 | `Catalog.Contracts` exposed successors only through `ICatalogReleaseCarryOver`, which resolves selections (V446 (4)) | New member `ICatalogReleaseMatching` |
| F7 | The §5.1 table is written for an older statement and a newer list. A saved list can be older than a statement | The rule is built for both directions: a key the statement's release lacks is „not covered“ unless a rename links it (said in the plan) |
| F8 | The `T.3` helper for chains was private in `CatalogCarryOverSuccessorTests` | Moved to `Integration/Catalog/ThirdRelease` and used by both classes; no behaviour change |
| F9 | The integration base class resets the database once per class, not per test | `ProductIdentityResolverTests` resets before every test: its matches must not depend on another test's products |

## 2. Changes

| File | Change |
|---|---|
| `src/ProcureAccess.Modules.Directory/Identity/ProductIdentityResolver.cs` | New. `FindMatchesAsync`, `ResolveAsync`, `Create`; `ProductIdentityMatch` |
| `src/ProcureAccess.Modules.Directory/Identity/ProductIdentitySettings.cs` | New. 🔧 `Directory:Identity:NameSimilarity` (0.3 – 1), `MaxMatches` (1 – 50), read and checked at the start |
| `src/ProcureAccess.Modules.Directory/Domain/SoftwareProduct.cs` | `MergeInto`; comments of `NormalizedKey` and `MergedIntoId` |
| `src/ProcureAccess.Modules.Directory/Persistence/…` | `HasPostgresExtension("pg_trgm")` in the context; the GIN index in `SoftwareProductConfiguration`; migration `20261203164755_AddProductNameTrigramIndex` (`internal`), snapshot |
| `src/ProcureAccess.Modules.Directory/Projection/` | New. `CrossReleaseProjection`, `ProjectedFulfillment` |
| `src/ProcureAccess.Modules.Directory/DirectoryModule.cs` | Registers the settings and the resolver |
| `src/ProcureAccess.Modules.Catalog.Contracts/ICatalogReleaseMatching.cs` | New. The interface, `CatalogReleaseMatch`, `CatalogCriterionMatch` |
| `src/ProcureAccess.Modules.Catalog/Criteria/CatalogReleaseMatching.cs`, `CatalogModule.cs` | New service with `MatchKeys`; registered |
| `API/API.ProcureAccess/appsettings.json` | Section `Directory:Identity` |
| `tests/…` | Unit: `Catalog/Criteria/CatalogReleaseMatchingTests`, `PublishedDirectory/CrossReleaseProjectionTests`, `ProductIdentitySettingsTests`, merge cases in `SoftwareProductTests`. Integration: `Catalog/CatalogReleaseMatchingTests`, `Catalog/ThirdRelease` (moved helper), `PublishedDirectory/ProductIdentityResolverTests`, trigram cases in `Persistence/DirectoryMigrationTests`. Shared: `Fixtures/ProductIdentities` |
| `docs/ARCHITECTURE_v120.md` | C208; §5.1 and §5.5 as built; the identity paragraph reworded |
| `docs/TESTING_v126.md` | V453 – V458; CAT-03, CAT-04, PUB-07 `active` with their deferred parts; §5.1 list, §6.2 fixture, §9 step 6 |
| `docs/TECHNICAL.md` | §4.3 the extension and what the database user needs; §3.2 the settings |
| `docs/CODEBASE_v1.md` | §2.0, new §2.134, §3 layout |
| `CLAUDE.md` | §3 state, §7: identities only through the resolver, a linked id through `ResolveAsync`; „not covered“ never `Unknown` (39 838 characters) |

**How the resolver decides.** Offered: every product that is not merged and whose name has a trigram similarity of at least `NameSimilarity` with the searched name. Order: vendor similarity (0 when either side has no vendor), then name similarity, then name and id; at most `MaxMatches`. Nothing else: no automatic link, no refusal of a second product with the same name, no merge.

**How matching decides.** For a criterion of the list's release: the same key in the statement's release; else the key at the end of a chain of renames, backwards or forwards. A rename is a successor row whose old key has one successor and whose new key has one predecessor. Everything else has no match, which the projection shows as `NotCoveredByThisRelease`.

**Licence of `pg_trgm` (CLAUDE §10, D12).** A contrib module of PostgreSQL, under the PostgreSQL Licence (OSI-approved, permissive, no commercial restriction, no copyleft). It is part of the `postgres:17-alpine` image the project already runs and lists in `BASE_IMAGES.md`; it is not bundled into the API or client image, so no notice file changes. The trigram functions on the .NET side are part of the Npgsql provider already in `THIRD-PARTY-NOTICES.txt` (38 packages, unchanged).

## 3. Self-review (CLAUDE §6.7, §6.8)

`/engineering:code-review` on the diff plus the checklist. Sorting:

| # | Finding | Sorting |
|---|---|---|
| R1 | Two resolver tests failed at first: a product name sharing a word with stored names was (rightly) offered, and a product without a vendor ranked before one of an unrelated vendor with a less similar name | **Fixed** — the tests were wrong, not the resolver; the second behaviour is now asserted and recorded (TESTING V458) |
| R2 | Security: the search input reaches SQL only as an EF parameter; directory data is public; nothing is logged; no endpoint yet, so no rate limit to add | No finding. The endpoint (`identity-matches`) needs its rate-limit policy and length check when it is built (open point 1) |
| R3 | Correctness: a circle of merges or of successor rows cannot be written through `MergeInto` or the importer; both loops still end (the resolver throws, the matcher answers no match), each with a test or a guard | No finding |
| R4 | N+1: `FindMatchesAsync` is one query; `ResolveAsync` reads one row per merge step (normally one or two); `MatchAsync` reads the successor table once per call, like the carry-over. A caller that projects many entries should match once per pair of releases | No finding now; noted in CODEBASE for S7-27 |
| R5 | Two vendors whose names share a part („… GmbH“) rank before a product without a vendor | **Won't fix** — ordering only, every product is still offered and a person decides; a vendor threshold would be the mechanism decision 1 (b) declined. Recorded in V458 |
| R6 | The migration's `Down` drops the extension, also one an administrator created before | **Won't fix** — the generated shape; a rollback of this migration is a restore in this project (TECHNICAL §7) |
| R7 | The factory still accepts the id of a merged product | **By decision 3 (a)** — the rule „a write path resolves a linked id first“ is in CLAUDE §7 and CODEBASE; ARC-07 counts the callers with the write paths (open point 2) |
| R8 | A search name longer than a product name can be (200) is compared as it is | **Follow-up** with the endpoint, which checks SPEC §7.2 (open point 1) |
| R9 | Accessibility: no UI | Not applicable |

No correctness or security finding is open; one review round.

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `dotnet format ProcureAccess.sln --verify-no-changes` | ✅ |
| 2 | `dotnet build ProcureAccess.sln -warnaserror …` | ✅ 0 warnings |
| 3 | Unit tests | ✅ 1117 passed |
| 4 | Architecture tests | ✅ passed (one run of the solution: 2535 tests in all, 0 failed) |
| 5 | Integration tests (Testcontainers, PostgreSQL 17) | ✅ passed in the same run (5 min 17 s); the four classes this task touches also alone: 40 passed |
| 6 | `node scripts/check-invariants.mjs` (reads `TESTING_v126.md`), `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images` | ✅ all five |
| 7 | `check-api-notices` | ✅ 38 packages, 0 errors |
| 8 | `reuse lint` | ✅ compliant (1882 / 1882 files before the protocol) |
| 8a | Merge of `main` (S7-17, #499), which had taken `TESTING_v125.md`, V452 and CODEBASE §2.133: this task's version is renumbered to `TESTING_v126.md`, V453 – V458 and §2.134; no code conflict | ✅ invariant gate and unit tests run again |
| 9 | Client (lint, Vitest) and E2E | not run: no client or E2E file changes; left to CI |

## 5. Open points

1. **The endpoint and the contract for the name hint.** `GET /api/v1/directory/products/identity-matches` (ARCHITECTURE §7) and a `Directory.Contracts` member through which the Workspace shows `candidate.form.name.match` (R-CAN-02; open point 3 of S6-15) are not built: they need a rate-limit policy, the length check of SPEC §7.2 and, for the hint, „Merken“ (M6.7).
2. **Write paths must call the resolver.** Flows B and E take a linked product id through `ResolveAsync` and create only through `Create`; ARC-07 then counts the callers, and PUB-07's „both flows return the same candidates“ gets its test (TESTING v126, deferred parts).
3. **CAT-04, serialised counts.** `notCovered` as its own count in the read DTOs comes with S7-27, which also decides how a report (which stores only assessed criteria) shows a matched criterion without a row.
4. **`NormalizedKey`.** The resolver does not read it. S7-25 decides whether the directory search uses it (it would need its own index) or the column is removed while the table is empty.
5. **`VendorName` nullable** (open point 3 of S7-21) stays as it is: the resolver handles a missing vendor on either side.
6. **Ordering among unrelated vendors** (R5, V458): revisit with real product names in the pilot if the list order confuses; the 🔧 threshold and limit can be tuned without code.
7. **Operator step before the first deployment with this migration:** on a server where the application's user may not create extensions, an administrator runs `CREATE EXTENSION pg_trgm;` once (TECHNICAL §4.3). Staging and the compose stack need nothing.
