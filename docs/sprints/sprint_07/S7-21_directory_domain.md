# S7-21 — Directory domain: products, published entries, immutable versions

> **Sprint:** 07 · **Task:** S7-21 (5 points; ROADMAP M6.1, first of the Directory line) · **Issues:** none
> **Requirements / invariants:** ARCHITECTURE §5.5, §12 step 6, ADR-014; **PUB-13** (versions part) and **ARC-07** (construction part) flipped to `active`; OPS-03, TEN-01 gain cases, TEN-02 gains a recorded rule. New versions `TESTING_v120.md` (V428 – V434; v118 deleted), `ARCHITECTURE_v114.md` (C202; v110 deleted)
> **Status:** done — pull request open (2026-12-02)
> **Scope:** exactly the row of S7-21: entities, context, migration, immutability interceptor and builders. No factory (S7-22), no resolver (S7-23), no endpoint, no client change, no UX key, no new dependency.
> **Owner decisions (2026-12-02, with the plan, „all (a)“):** **1 (a)** ARC-07 is `active` with its construction part (no production source constructs an entry or a version outside an allow-list, empty until the factory); the count of the factory's and the resolver's callers is deferred · **2 (a)** `SourceCandidateProductId` is an id without a foreign key; the Workspace clears it through a Directory contract; PRV-03 and §5.5 are reworded · **3 (a)** catalog data as built elsewhere: release version and keys, not ids · **4 (a)** `NormalizedKey` is set by one function with a minimal rule; S7-23 may refine it.

## 0. Plan (written before the code)

- **Starting point:** `main` at f27df37a (fast-forwarded, it was 14 commits behind). The Directory module is an empty skeleton; `CandidateProduct.SoftwareProductId` and `ContributorProfile` exist in their modules.
- **Build:** the nine entities of §5.5 that step 6 needs (`SoftwareProduct`, `PublishedEntry`, `PublishedEntryVersion`, app types, use cases, assessments, test evidences, `ExperienceReport`, `PublicationConsent`); `DirectoryDbContext` in schema `directory` without an organisation filter; `DirectoryImmutabilityInterceptor` with a content-purge scope; builders; one migration `InitialDirectorySchema`.
- **Not built:** `ProductIdentityRequest`, `ConformanceReport` (step 7 / P1); no stored procedure answers (§7.3 derives them from `PublishedTestEvidence`).
- **Invariants:** PUB-13 (versions part) and ARC-07 (construction part) `active`; the split of the other step-6 invariants over S7-22, S7-23, S7-25, S7-27 and the write paths is the table in `TESTING_v120.md` under „Changes from v118“.
- **Tests:** unit (interceptor, purge scope, entity rules), integration (OPS-03, one attempt per type to change and to delete, the purge, the public-data list), architecture (ARC-07 scan, no bulk statement).
- **One session:** yes, tight; the split line would have been entities/context/migration (a) and interceptor/invariants (b).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The row asks for ARC-07 `active`, but ARC-07 counts the callers of a factory that S7-22 builds | Decision 1 (a): the construction part now, the rest deferred and recorded in TESTING |
| F2 | §5.5 and PRV-03 ask for `ON DELETE SET NULL` on `SourceCandidateProductId`; ADR-014 rule 5 forbids a key between two contexts | Decision 2 (a); PRV-03 reworded in TESTING, C202 (4) corrects Y8 |
| F3 | §5.5 names catalog data by id; Configurator and Workspace store the release version and keys | Decision 3 (a) |
| F4 | No document gives the rule for `NormalizedKey` | Decision 4 (a): `SoftwareProduct.NormalizeKey` |
| F5 | The task prompt names „procedure answers as §5.5 has them“; §5.5 stores none, §7.3 derives them from the published test evidences | `PublishedTestEvidence` is built as their source; nothing else is stored |
| F6 | **Not in the plan:** entry and version name each other (`PublishedEntryId`, `CurrentVersionId`). With both keys in the model EF Core refuses to insert the pair in one save („circular dependency“) | `CurrentVersionId` has no relationship in the model; the migration adds the foreign key by SQL, `DEFERRABLE INITIALLY DEFERRED` (checked at the commit), and a test checks that it exists and refuses an unknown version. See deviation 1 |
| F7 | A test namespace `…Tests.Integration.Directory` hides `System.IO.Directory` for the whole test project (18 compile errors in the catalog tests) | The test folders and namespaces are `PublishedDirectory` |
| F8 | Deleting a version whose children are tracked is refused by EF itself (no relationship cascades) before the interceptor runs | Two unit cases: the version tracked alone (the interceptor's message) and with its children (EF's) |
| F9 | A candidate product may have no vendor (only its name is required) | `SoftwareProduct.VendorName` is nullable; open point 3 |

## 2. Changes

| File | Change |
|---|---|
| `src/ProcureAccess.Modules.Directory/Domain/*.cs` (new) | `SoftwareProduct`, `PublishedEntry`, `PublishedEntryVersion`, `PublishedEntryAppType` and `PublishedEntryUseCase` (`PublishedEntryContext.cs`), `PublishedAssessment`, `PublishedTestEvidence` with `PublishedTestEvidenceFacts`, `ExperienceReport`, `PublicationConsent`; enums `Channel`, `OriginKind`, `EntryState`, `ContextSource`, `Fulfillment`, `TestKind`; `Text` (shared length rules) |
| `src/…/Directory/Persistence/DirectoryDbContext.cs` (new) | Schema `directory`, own history table, the interceptor, `BeginContentPurge()`; no organisation context, no query filter |
| `src/…/Directory/Persistence/DirectoryImmutabilityInterceptor.cs` (new) | Refuses delete, change and a child added later for the version and its six child types; the purge exception; `PublishedVersionChangeException` |
| `src/…/Directory/Persistence/Configurations/*.cs` (new) | Fluent configurations; every foreign key restricts; unique indexes; the CHECK channel ⇔ origin; `CurrentVersionForeignKey` |
| `src/…/Directory/Persistence/Migrations/` (new) | `InitialDirectorySchema` (`internal`; the deferred foreign key by SQL), designer, snapshot |
| `src/…/Directory/Persistence/DirectoryDatabaseMigrator.cs`, `DirectoryDbContextFactory.cs` (new) | Startup migration and design-time factory, as the other modules |
| `src/…/Directory/DirectoryModule.cs`, `…Directory.csproj`, `API/…/Program.cs` | `AddDirectoryModule(configuration)` registers context and migrator; EF Core 10.0.15 and Npgsql 10.0.3 as the other modules; `InternalsVisibleTo` the test projects |
| `tests/…Shared/Builders/PublishedDirectory/` (new), `…Shared.csproj` | `DirectoryData`, `SoftwareProductBuilder`, `PublishedEntryBuilder`, `PublishedDirectoryEntry` |
| `tests/…Unit/PublishedDirectory/` (new) | `SoftwareProductTests`, `PublishedEntryTests`, `PublishedEntryVersionTests`, `DirectoryImmutabilityInterceptorTests` (INV:PUB-13) |
| `tests/…Integration/PublishedDirectory/PublishedVersionImmutabilityTests.cs` (new) | INV:PUB-13 against PostgreSQL |
| `tests/…Integration/Persistence/DirectoryMigrationTests.cs` (new) | INV:OPS-03, INV:PUB-13 (foreign keys), the CHECK, the unique indexes, the deferred key |
| `tests/…Integration/Tenancy/DirectoryPublicDataTests.cs` (new), `OrganizationIsolationTests.cs` | INV:TEN-01: the list of public entities with reasons; the Directory context joins the scanned contexts |
| `tests/…Architecture/PublishedDirectory/PublishedEntryConstructionTests.cs` (new) | INV:ARC-07 (construction scan with allow-list), INV:PUB-13 (no bulk statement) |
| `tests/…Integration/Infrastructure/ApiFixture.cs` | Migrates the Directory context, keeps its history out of Respawn, stores its entities |
| `docs/TESTING_v120.md` (v118 deleted) | V428 – V434; PUB-13 and ARC-07 `active` with their notes; PRV-03 reworded; notes at TEN-01, TEN-02, §6.1, §9 step 6; the table „Step 6, task by task“ |
| `docs/ARCHITECTURE_v114.md` (v112 deleted) | C202; §4.3 Directory row, §5.5 `PublishedEntry` row and the paragraph „As built“, §12 step 6 |
| `docs/CODEBASE_v1.md` | §2.126, the sentence in §2.0, the layout lines of the Directory module and of the test builders |
| `docs/TECHNICAL.md` | §1: the schema `directory` in the list of schemas |
| `CLAUDE.md` | §3 state sentence (step 5 built, step 6 started); §5 `DirectoryDbContext` in the list of module contexts; §7 the as-built rule for immutable versions (no bulk statement, `ImmutableTypes`) |

**What is where a rule is enforced.** The entity: what one type can check alone. The database: channel ⇔ origin, the unique request id and version number, no cascading delete. The interceptor: a stored version stays as it is. Deliberately nowhere yet: everything that needs entry and version together (a definite `WasTested` for test-result origins, the consent of Flow E, the full scope, an entry never stored without a current version) — the factory's rules (C66), S7-22.

## 3. Self-review (CLAUDE §6.7, §6.8)

`/engineering:code-review` on the diff; verdict: approve after R1.

| # | Finding | Sorting |
|---|---|---|
| R1 | `DirectoryImmutabilityInterceptorTests.StoredRow_OfEveryVersionType_CannotBeChanged` did not await its `Should.ThrowAsync`, so the async save path was asserted by nothing | **Fixed**: the test is `async` and awaits |
| R2 | Security and privacy: no endpoint, no log statement, no raw SQL in production code except the one `ALTER TABLE` of the migration (constant text); the test SQL interpolates only values the tests generate | No finding |
| R3 | The interceptor does not guard `PublishedEntry`: its channel, origin, product or profile could be changed around the entity (`Entry(…).Property(…)`); the CHECK only keeps channel and origin consistent with each other | **Follow-up** (open point 1): §5.5 and PUB-13 name the versions; the entities expose no setter. A guard for the entry's identity fields is a small addition for S7-22, next to PUB-01 |
| R4 | A stored entry may have `CurrentVersionId = NULL` (the column is nullable so that the pair can be inserted); nothing in this task stores one | **Follow-up** (open point 2): the factory always sets it; S7-22 decides whether a deferred CHECK or the factory test carries it |
| R5 | The purge scope is a flag on the context instance; with context pooling a scope that was never disposed would stay open for the next user of the instance | **Won't fix**: the module registers no pooled context, `BeginContentPurge()` is used with `using`, and a second `Begin` on an open scope throws |
| R6 | `ExecuteUpdate` / `ExecuteDelete` and raw SQL pass the interceptor by | **Covered**: architecture test for the module's sources, TEN-02 list for raw SQL, and the foreign keys refuse a delete in the database; an update by SQL is the remaining gap, as for the catalog (CAT-05) |
| R7 | The hand-written foreign key is invisible to the EF model, so a later rename of the table or column does not carry it | **Won't fix now**: named in the configuration, the migration, CODEBASE and C202, and `DirectoryMigrationTests` fails when it is gone |
| R8 | N+1, indexes: no query yet. Indexes exist for every foreign key, the profile, the source candidate and the current version; the trigram index and filter indexes come with their tasks (S7-23, S7-25) | No finding |
| R9 | `PublishedTestEvidences` has two indexes that start with the version id (the unique one is partial, so it cannot serve the foreign key for „Andere“ and „Eigene Prüfung“) | No finding |

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `dotnet format ProcureAccess.sln --verify-no-changes` | ✅ |
| 2 | `dotnet build ProcureAccess.sln -warnaserror …` | ✅ 0 warnings |
| 3 | Unit tests | ✅ 1001 passed |
| 4 | Architecture tests | ✅ 70 passed |
| 5 | Integration tests (Testcontainers, PostgreSQL 17) | ✅ 1289 passed (run before R1, which changed one unit test only; the unit tests were run again after it) |
| 6 | OPS-03 for the new context: migrates an empty database, no pending model changes (also with the hand-edited snapshot) | ✅ `DirectoryMigrationTests` |
| 7 | `node scripts/check-invariants.mjs` (reads `TESTING_v120.md`), `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images`, `check-api-notices` | ✅ all six |
| 8 | `reuse lint` | ✅ compliant (1833 / 1833 files) |
| 9 | Client (lint, Vitest) and E2E | not run: no client or E2E file changes; left to CI |

## 5. Open points

1. **Identity fields of an entry (R3).** Proposed for S7-22: the interceptor also refuses a change of `SoftwareProductId`, `Channel`, `OriginKind`, `ContributorProfileId` and `FirstPublishedAt` of a stored entry, and its delete.
2. **An entry without a current version (R4).** For S7-22 with the factory.
3. **`SoftwareProduct.VendorName` nullable (F9).** Flow B can publish a candidate without a vendor only if the publication dialog does not require one. If S33/S35 require the vendor at publication, the column can become `NOT NULL` with the resolver's migration (S7-23), while no row exists.
4. **Deviations from the plan.** (1) `CurrentVersionId` as a deferred foreign key written by hand (F6) — the plan said „foreign keys only inside the context, all `Restrict`“, which still holds, but one of them is not in the EF model. The alternatives were no foreign key at all, or two saves per publication. (2) The migration was first generated with the relationship in the model; removing and regenerating it was stopped by a safety check of the tool, so the three migration files were corrected by hand (the `AddForeignKey` replaced by the SQL, the relationship removed from designer and snapshot). `HasPendingModelChanges` and the migration tests confirm the result. (3) Test namespace `PublishedDirectory` (F7). (4) Additional guard not named in the plan: a child added to a stored version is refused.
5. **`PublishedEntryFactory` and the builders.** The builders construct entries directly. When the factory exists, S7-22 decides whether they go through it (S7-24 requires it for the seeders).
6. **Not built, by plan:** `ProductIdentityRequest`, `ConformanceReport`, state transitions and the withdrawal with the purge service, the Directory contracts (`IPublicationGateway`, the clearing of `SourceCandidateProductId`), the directory in the account deletion and in the personal data export (PRV-06, PRV-07).
7. **Headers.** `SPEC_v2.md` (header line of v2.72) names `ARCHITECTURE_v114.md` and `TESTING_v120.md` since the merge of main below; the SPEC itself did not change in this task.
8. **No TECH_DEBT change:** its new version comes at the end of the sprint (process step 14); R3 and R4 are proposed for S7-22 rather than as debt.
9. **Merge of main (2026-12-02, after S7-11 and S7-12).** Both tasks had taken the numbers this task used first, so its documents were renumbered onto main's: `ARCHITECTURE_v112.md` C200 became `ARCHITECTURE_v114.md` C202, `TESTING_v119.md` V425 – V431 became `TESTING_v120.md` V428 – V434, CODEBASE §2.124 became §2.126. No code changed in the merge; the conflicts were in these three documents only.
