# S7-24 — Directory entries in the development and E2E seeder

> **Sprint:** 07 · **Task:** S7-24 (2 points; ROADMAP M6.5d) · **Issues:** none
> **Requirements / invariants:** TESTING §6.2, §6.3; ARCHITECTURE §9.7, §10.2, §12 step 6; the factory's invariants (PUB-01, PUB-02, PUB-06, ARC-07) stay green and cover the seeded entries; **SEC-06** gains a case (the test directory is never seeded outside `Development` and `E2E`). No invariant changes status. New versions `TESTING_v129.md` (V468 – V470; v127 deleted), `ARCHITECTURE_v123.md` (C211; v121 deleted)
> **Status:** done — pull request #503 open (2026-12-03)
> **Scope:** exactly the row of S7-24: invented products and entries of both channels and all origin kinds, created through the factory only, for the development and E2E stacks, enough for S40 with paging (more than 20 products), filters and an empty search. No endpoint, no screen, no UX key, no EF migration, no new package, project or project reference.
> **Owner decisions (2026-12-03, on the plan: „Go on with your recommendations“):** **1 (a)** the E2E stack stays `Development`; its own environment (S5-14 P5) is a follow-up · **2 (a)** fixed past publication dates through a clock of the seeder · **3 (a)** four contributor profiles, one per kind, linked to no user · **4 (a)** the test directory runs with the test catalog release, no setting of its own · **5 (a)** Flow B entries name no candidate product; no workspace project is seeded

## 0. Plan (written before the code)

- **Starting point:** `main` at 8b21a14d (S7-23 merged). The stacks seed the test release `T.1`, the E2E users and „E2E-Organisation“; the directory has its factory (S7-22) and resolver (S7-23) and no data.
- **Shape:** the host decides (`TestDirectorySeedExtensions`), IdentityAccess creates four profiles, Directory publishes the data through the resolver and the factory, with the scope from `ICatalogSelectionResolver` on `T.1` (Directory may use `Catalog.Contracts` and `IdentityAccess.Contracts`, module map row 63).
- **Idempotent:** fixed request ids per version and a hash of the request, so a second start is a replay; a product is found again by name and vendor.
- **Tests:** a guard test (`INV:SEC-06`), integration tests of the content and of a second start, unit tests of the data against the factory's `Check`.
- **No EF migration.** One session, no split.
- **Gap named in the plan:** „Mit Konformitätsbericht“ (R-DIR-02) has nothing to seed — the domain has no conformance report yet (P1).

## 1. Starting point

- `PublishedEntryFactory` (S7-22) is the only constructor of entries and versions; `ProductIdentityResolver` (S7-23) the only way to a product identity. Neither had a caller outside the tests.
- The seeders of the host (`TestCatalogSeedExtensions`, S4-08; `TestUserSeedExtensions`, S5-14) run only in `Development` and `E2E`; the modules write their own rows through public static methods of their module class (`CatalogModule.SeedTestReleaseAsync`, `IdentityAccessModule.SeedTestUsersAsync`).
- The test release `T.1` (MiniCatalog) has requirement criteria for the app types `web`, `softwareOpen`, `mobileOpen` and the parts `base`, `audio`, `video`; procedure texts only for `softwareTest` and `appTest`, so most criteria allow all six levels.
- Contributor profiles (IdentityAccess) had no seeder and no public kind type; `ContributorKind` is `internal`.
- The E2E stack runs as `Development` with a tmpfs database (`docker-compose.e2e.yml`); the dev stack keeps its database volume, and its `RebuildDatabase` deletes users and organisations only.
- TECH_DEBT v7 §5: „E2E: no `E2E` environment … No products in the seeder“ (step 6).

## 2. Changes

**Host** — `API/Extensions/TestDirectorySeedExtensions.cs` (new): runs when `Catalog:TestRelease:Path` and `:Version` are set and the environment is `Development` or `E2E` (decision 4 (a)); otherwise logs and seeds nothing (SEC-06). It names the four profiles and calls the two modules. `Program.cs` calls it right after the test catalog release.

**IdentityAccess** — `Accounts/TestContributorProfileSeeder.cs` (new) and `IdentityAccessModule.SeedTestContributorProfilesAsync`: one profile each of Institution, Individual, Vendor and Auditor („Fiktive Stadtverwaltung Beispielstadt“, „Fiktive Testperson Muster“, „Fiktive Anbieterseite Beispiel“, „Fiktive Prüfstelle Muster“), **without** `UserContributorLink` (decision 3 (a)). An existing profile of the same name (compared without case, like the unique index) and kind without a user is used again; one with a user or another kind stops the start — the seeder must not publish under somebody's pseudonym. The method returns a named tuple, so no new public type is needed outside `Contracts`.

**Directory**
- `Seeding/TestDirectoryData.cs` (new): the data — 25 products, 29 entries, 30 versions; invented vendors only („Beispiel GmbH“, „Muster Software AG“, „Musterfirma Software KG“, „Fiktiva IT GmbH“, „Fiktiva Kommunikation AG“, „Fiktiva Lernsysteme GmbH“, „Beispielhaus Software GmbH“), every address under `.example` (RFC 2606). Kanal 1 from the vendor and the auditor profile (Flow E), Kanal 2 from the institution (Flow B) and the individual (Flow D); „geprüft: Ja“ and „Nein“ in Flows B and E; evidences of catalog procedures (`softwareTest`, `appTest`, `bikWeb`), of another procedure („Andere Prüfung“) and of an own test; six use cases, three app types, the parts `video` and `audio` once each; „Beispiel Office“ with four entries and a republished vendor entry (version 2), the same name of a second vendor, „Beispiel Office Pro“ without vendor, „Zeiterfassung Kontor“ — the cases of the `ProductIdentities` fixture; `EmptySearchTerm` („Quarkwerk“) matches nothing.
- `Seeding/TestDirectorySeeder.cs` (new): per version it resolves the scope from the release (`ICatalogSelectionResolver`, requirement criteria only — CAT-17), finds the product by name and vendor and takes it through `ResolveAsync`, or creates it through `ProductIdentityResolver.Create`, builds the `PublicationRequest` (the first `Assessed` criteria with a value the criterion allows, rotating over the scale) and calls `PublishedEntryFactory.PublishAsync`. Factory and resolver get a clock of their own standing at the version's day (decision 2 (a)); the API's `TimeProvider` is untouched. Request id = first 16 bytes of SHA-256 of entry key and version number; hash = SHA-256 of the request as JSON. `Replayed` counts as stored; `RequestConflict` (changed data on a kept database) is logged and the entry skipped; `Rejected` throws (a mistake in the data). After any outcome but `Published` the change tracker is cleared, so an unsaved new product is never saved with the next entry. A Flow B entry names no candidate (decision 5 (a)); an evidence without test day gets the day 14 days before publication.
- `Publication/ScopeRatings.cs` (new): the catalog's `Rating` flags as `Fulfillment` values for `PublicationScopeCriterion` — the conversion every write path that resolves a scope needs (`Directory.Contracts` references no project, S7-22).
- `DirectoryModule.SeedTestEntriesAsync` (new public static method, like the other modules' seeders).

**Tests**
- `tests/ProcureAccess.Tests.Integration/Operations/TestDirectorySeedTests.cs` (new, 11 cases): `INV:SEC-06` — Testing, Staging and Production store no product, version or profile; Development and E2E store all of the data; without the test release nothing; both channels and all origins on `T.1`, the days of the data, the republished entry, every evidence kind, one report per Flow D entry; four profiles without a user and each entry under the kind of its origin; a second start stores nothing again, and a further run of the seeder answers every version `Replayed` (review R1); a seeded profile name taken by a user stops the start and nothing is published.
- `tests/ProcureAccess.Tests.Unit/PublishedDirectory/TestDirectoryDataTests.cs` (new, 17 cases): the coverage the row asks for, fictional names and addresses, every version accepted by `PublishedEntryFactory.Check` against a scope with all, two, one and no allowed level, the same id and hash twice and another hash for changed content, `ScopeRatings`.

**Documents** — `TESTING_v129.md` (V468 – V470, §6.3 „Directory“; v127 deleted), `ARCHITECTURE_v123.md` (C211; v121 deleted), `CODEBASE_v1.md` (§2.0 entry, §2.137, §3 layout), `TECHNICAL.md` §2.2 and §2.4 (what the stacks show, the log line, `down -v` after a change), `TECH_DEBT_v7.md` (§5 row: products done, the environment stays). `CLAUDE.md` unchanged: no rule, command or convention across the codebase changes.

## 3. Self-review (CLAUDE §6.7, §6.8)

Checklist of CLAUDE §6.7 on the diff, plus an independent review by a reviewer agent that got the code and the rules, not my conclusions. Sorting (CLAUDE §6.8):

| # | Finding | Sorting |
|---|---|---|
| R1 | The second-start test compared only ids: a conflict for every version (an unstable hash) also stores nothing, so it would have passed | **Fixed** — `SeedTestEntriesAsync` returns the outcome counts; `Seed_SecondRun_ReplaysEveryVersionWithoutConflict` asserts that every version is `Replayed` and none is a conflict (passes: the JSON hash of the request is stable) |
| R2 | SEC-06: the guard is on `IHostEnvironment` in the host; the module methods have none of their own | No finding — the convention of the other seeders (S4-08, S5-14); only the host references the module projects. Tested for Testing, Staging, Production with a Development/E2E control |
| R3 | Bypass of the factory or the resolver; `ExecuteUpdate`/raw SQL in the Directory module | No finding — the seeder constructs no entry or version, finds products through `ResolveAsync`, creates them through `Create`; no bulk or raw SQL |
| R4 | Change tracker after an outcome other than `Published` | No finding — cleared before the conflict is logged or the rejection thrown; a `Replayed` outcome with an unsaved new product would need a changed product id with an unchanged hash, which cannot happen |
| R5 | A merged or renamed product in a kept development database makes its stored versions a conflict | **Won't fix** — development only, logged with the instruction to reset (`down -v`, TECHNICAL §2.2); nothing merges or renames yet |
| R6 | Privacy: logs name the entry key and version number, never a user, profile or entry id (PRV-04); profiles have no user; all data invented, addresses under `.example`, the consent person „Erika Mustermann (fiktiv)“ | No finding |
| R7 | N+1: one catalog resolution per distinct context (cached), one product lookup and one factory save per version — 30 versions at startup | No finding — startup of a test stack |
| R8 | Time: only through `TimeProvider` (the seeder's own clock for factory and resolver; the profiles from the API's clock) | No finding |
| R9 | Accessibility, UI strings | Not applicable — no client change |

No correctness or security finding is open; one review round.

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `dotnet format ProcureAccess.sln --verify-no-changes` | ✅ |
| 2 | `dotnet build ProcureAccess.sln -warnaserror …` | ✅ 0 warnings |
| 3 | Unit, architecture and integration tests (one run of the solution before R1) | ✅ 2562 passed, 0 failed (integration 7 min 34 s) |
| 4 | After R1: `TestDirectorySeedTests` alone | ✅ 11 passed; the seeder classes of S4-08, S5-14 and the rebuild guard (which now also seed the directory in Development/E2E) passed with them before (32 passed) |
| 5 | `node scripts/check-invariants.mjs` (reads `TESTING_v129.md`), `check-figma-links`, `check-i18n` | ✅ |
| 6 | `reuse lint-file` on the new files (in a worktree the full `reuse lint` scans build output) | ✅ compliant; CI runs the full `reuse lint` |
| 6a | Merge of `main` (S7-19, #501), which had taken `TESTING_v127.md` (V459 – V461), `ARCHITECTURE_v121.md` (C209) and CODEBASE §2.135: this task's versions were renumbered to `TESTING_v128.md` (V462 – V464), `ARCHITECTURE_v122.md` (C210) and §2.136; no code conflict | ✅ build, invariant gate and the touched test classes run again |
| 6b | Merge of `main` (S7-25, #504), which had taken `TESTING_v128.md` (V462 – V467), `ARCHITECTURE_v122.md` (C210) and CODEBASE §2.136: renumbered to `TESTING_v129.md` (V468 – V470), `ARCHITECTURE_v123.md` (C211) and §2.137; `DirectoryModule.cs` conflicted only in its usings, summary and the two new methods (both kept), `Program.cs` and `TECHNICAL.md` merged by themselves | ✅ build, format, invariant gate, Figma and i18n checks; all backend tests again: 2624 passed, 0 failed |
| 7 | `check-api-notices` | not needed — no package changed |
| 8 | Client (lint, Vitest) | not run — no client file changed; left to CI |
| 9 | **E2E** | **not run locally**: another session used the local E2E stack at the same time (owner instruction). Left to CI. The E2E stack now seeds the test directory at startup; the same startup path runs in `TestDirectorySeedTests` in `Development` and `E2E`, and no spec reads the directory yet (the legacy smoke `stack.spec.ts` reads the legacy product table) |

## 5. Open points

1. **The E2E stack's own environment** (decision 1 (a); TECH_DEBT v7 §5, S5-14 P5). **Issue #506** (opened 2026-12-03): run `docker-compose.e2e.yml` as `ASPNETCORE_ENVIRONMENT: E2E`. It must check every `IsDevelopment()`-only site (Swagger, `RebuildDatabase`, `appsettings.Development.json`), whether any spec needs the sample user, and make `SeedUsers.EnsureAsync` handle a soft-deleted seeded user (P5). The seeders of S4-08, S5-14 and S7-24 already allow `E2E`. Needs a local E2E run, so best done by a session that has the E2E stack.
2. **„Mit Konformitätsbericht“** (R-DIR-02) finds nothing on seeded data: the domain has no conformance report (VPAT/ACR, P1 upload). Seed one when the entity exists.
3. **Merged products and withdrawn entries** are not seeded: `MergeInto` has no caller and `PublishedEntry` no state transition yet. Add a merged duplicate and a withdrawn entry when S81 and the withdrawal endpoint exist, so S40 and S42 show both.
4. **Seeded profiles and later E2E tests.** The four profiles belong to no user, so no E2E user can republish or withdraw a seeded entry. A spec of Flows B, D or E (S35, S50 – S55) creates its own profile and entry (TESTING §6.3); if one needs a user who owns a seeded entry, link a profile to an E2E user then.
5. **Write paths and `ScopeRatings`.** The write paths of step 6 should resolve their scope with `ScopeRatings.ScopeCriterionOf`, so all of them, and the seeder, convert the levels the same way.
6. **E2E specs on the seeded directory** come with S7-26 (S40); they should keep the empty search term („Quarkwerk“, `TestDirectoryData.EmptySearchTerm`) and the product count in one file of `e2e/support/`, with a comment naming the C# data, as `e2e/support/users.ts` does for the E2E users.
