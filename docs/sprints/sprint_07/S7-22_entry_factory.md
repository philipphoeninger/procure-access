# S7-22 — `PublishedEntryFactory` with redaction

> **Sprint:** 07 · **Task:** S7-22 (4 points; ROADMAP M6.1) · **Issues:** none
> **Requirements / invariants:** ARCHITECTURE §4.3 – §4.6, §5.5, §7.1, §12 step 6; **PUB-01, PUB-02, PUB-06, PUB-10, PUB-12, PRV-01, PRV-02, PRV-03, PRV-08, SIG-12** flipped to `active` with their factory part; **SIG-03** (published side) and **CAT-15** (published) gain their factory part. New versions `TESTING_v121.md` (V435 – V441; v119 deleted), `ARCHITECTURE_v115.md` (C203; v113 deleted)
> **Status:** done — pull request open (2026-12-03)
> **Scope:** exactly the row of S7-22: the factory, its one input contract in `Directory.Contracts`, redaction, consent records, the test status rule, ratings per path, the architecture test. No write path, no `IPublicationGateway`, no resolver (S7-23), no endpoint, no screen, no UX key, no EF migration, no new dependency.
> **Owner decisions (2026-12-03, with the plan, „go on with your recommendations“):** **1 (a)** the request carries the scope — the criteria with their allowed ratings — resolved by the write path from the catalog; the factory checks against it and reads no catalog · **2 (a)** the factory also stores and answers a request id that was stored before (`Replayed` / `RequestConflict`); the status 409 comes with the endpoints · **3 (a)** open point 1 of S7-21 is built here: the interceptor guards the identity fields of a stored entry and its delete.

## 0. Plan (written before the code)

- **Starting point:** `main` at 3b2939a1 (S7-21 merged, #486). Entities, context, interceptor and an ARC-07 scan with an empty allow-list exist; `Directory.Contracts` is empty; the rules that span entry and version are enforced nowhere.
- **Build:** `PublicationRequest` (one input for Flows B, D and E; no channel, no context source, no field for private or organisation data); `PublishedEntryFactory` with the rules per origin kind, the republication and — decision 2 (a) — storing with the replay of a request id; the factory in the ARC-07 allow-list; the entry guard of decision 3 (a).
- **Invariants:** the S7-22 row of the table „Step 6, task by task“ in TESTING, each with the part the factory can prove; response and write-path parts recorded as deferred.
- **Tests:** unit (rules, parameterised over the origins; CAT-15 table), architecture (construction, reflection for PRV-01 / PRV-03 / PRV-08), integration (sentinels through every input and the log, SIG-03 on stored rows, PUB-06, republication).
- **Migration:** none. **One session:** yes, tight; the split line would have been contract + factory + unit and architecture tests (a) / storing, PUB-06 and the sentinel tests (b).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | SIG-03, PRV-01, PRV-02, PRV-03 and PRV-08 also speak of directory responses and DTOs, which exist only with S7-25 / S7-27 | Flipped with their factory and entity part; the response part is named as deferred in each invariant's row (as S7-21 did for ARC-07) |
| F2 | PRV-02 says „a candidate … is published“; that needs Flow B, and Directory must not know the Workspace | Here: a sentinel in every field of the request, for all three origins. The candidate filled with sentinels comes with Flow B |
| F3 | PUB-10 says the factory „rejects“ a wrong channel | The request has no channel: the factory derives it. The entity and the CHECK refuse the pair; their test gets the tag, and the interceptor keeps it true for a stored entry (decision 3 (a)) |
| F4 | `RequestHash` is the hash of the normalised request body (ARCHITECTURE §7.1), which only an endpoint has | The request carries it; the factory compares, it does not compute |
| F5 | **Not in the plan:** the plan let `Directory.Contracts` reference `Catalog.Contracts` for the `Rating` flags of the scope („its row allows it“). ARC-03 failed for **Moderation**, which references `Directory.Contracts` and may not depend on Catalog: a project reference is handed on | The contracts reference no project. A scope criterion lists its allowed levels as `Fulfillment` values; the write path converts the catalog's flags. No dependency changed (deviation 1) |
| F6 | The entities throw for an empty or too long text (S7-21: „what a request may contain is checked by the write paths“) | Kept: the factory answers rule violations as `Rejected`; a limit violation is a programming error of the write path and throws |
| F7 | EF refuses the delete of an entry whose versions are tracked before the interceptor runs (as F8 of S7-21) | The delete case of the new guard tracks the entry alone |
| F8 | `check-invariants.mjs` requires every `Invariant` trait to be named in the display name of the same test | Tests with several invariants carry all of them in the name (`INV:SIG-03 INV:PUB-02 …`) |

## 2. Changes

| File | Change |
|---|---|
| `src/ProcureAccess.Modules.Directory.Contracts/PublicationRequest.cs` (new) | `PublicationRequest`, `PublicationScopeCriterion`, `PublicationAssessment`, `PublicationTestEvidence`, `PublicationExperienceReport`, `PublicationConsentRecord` |
| `src/…Directory.Contracts/PublicationResult.cs` (new) | `PublicationResult`, `PublicationOutcome` (Published / Replayed / RequestConflict / Rejected), `PublicationError`, `PublicationRule` |
| `src/…Directory.Contracts/OriginKind.cs`, `Fulfillment.cs`, `TestKind.cs` | Moved from `Directory/Domain`, now public; stored by name as before. The project file says why it references no project |
| `src/…Directory/Publication/PublishedEntryFactory.cs` (new) | `PublishAsync` (check, replay lookup, product, republication, build, one save, the race on the request id); `Check`, `CheckRepublication`, `Build`, `IsAllowed`, `ChannelOf`, `ContextSourceOf` |
| `src/…Directory/Persistence/DirectoryImmutabilityInterceptor.cs` | `EntryIdentityFields`: a stored entry keeps product, channel, origin, profile and first publication and is never deleted |
| `src/…Directory/DirectoryModule.cs` | Registers the factory (scoped) |
| `src/…Directory/Domain/*.cs`, `Persistence/Configurations/*.cs` | `using` of the contracts for the moved enums; nothing else |
| `tests/…Shared/Builders/PublishedDirectory/PublicationRequests.cs` (new) | A valid request per write path, `AsNewRequest`, `Allowing(Rating)` |
| `tests/…Unit/PublishedDirectory/PublishedEntryFactoryTests.cs` (new) | INV:PUB-02, SIG-03, SIG-12, PUB-12, CAT-15 and the untagged context and republication rules |
| `tests/…Unit/PublishedDirectory/DirectoryImmutabilityInterceptorTests.cs`, `PublishedEntryTests.cs` | INV:PUB-10: the entry guard; the tag on the entity's channel ⇔ origin test |
| `tests/…Architecture/PublishedDirectory/PublishedEntryConstructionTests.cs` | The allow-list holds the factory (two constructions); INV:PUB-01 |
| `tests/…Architecture/PublishedDirectory/PublicationRedactionTests.cs` (new) | INV:PRV-01, PRV-03, PRV-08 by reflection over entities and contracts |
| `tests/…Integration/PublishedDirectory/PublishedEntryFactoryTests.cs` (new) | INV:PUB-02, SIG-03, PUB-06, PUB-10 against PostgreSQL; republication; the caller's product |
| `tests/…Integration/PublishedDirectory/PublicationRedactionTests.cs` (new) | INV:PRV-02 (PRV-08, PRV-03): sentinels through every input, every column, the captured log and the stored log rows |
| `docs/TESTING_v121.md` (v119 deleted) | V435 – V441; ten invariants `active`, notes at SIG-03, CAT-15, ARC-07, §6.1, §6.2, §9 step 6 |
| `docs/ARCHITECTURE_v115.md` (v113 deleted) | C203; §4.3 Directory row, §5.5 „As built“, §12 step 6 |
| `docs/CODEBASE_v1.md` | §2.127, the sentence in §2.0, the layout lines of the module, its contracts and the test builders |
| `docs/SPEC_v2.md` | Header line only: the current versions of ARCHITECTURE and TESTING |
| `CLAUDE.md` | §3 state sentence; §7 one sentence at „Published versions are immutable“: a field of the request is a published field, the contracts reference no project, nothing is saved after another result than `Published` |

**Where a rule is enforced now.** The request: what cannot be said (channel, context source, private data). `Check`: what a request breaks alone, per origin kind. `PublishAsync`: what needs the database (the request id, the product, the entry to republish). The entities and the database: as S7-21 left them. The interceptor: a stored version and the identity of a stored entry.

**What the factory trusts** (decision 1 (a)): the scope with its allowed levels, the request hash, and that the caller may use the profile and the product. Each write-path task tests that its scope is the catalog's.

## 3. Self-review (CLAUDE §6.7, §6.8)

`/engineering:code-review` on the diff; verdict: approve after R1.

| # | Finding | Sorting |
|---|---|---|
| R1 | `Build` threw with an empty list of rules when only the product did not match the request | **Fixed**: its own message |
| R2 | Security and privacy: no endpoint, no log statement in the factory, no raw SQL in production code; the sentinel test reads the log from `Trace` and the stored log rows | No finding |
| R3 | Two republications of one entry at once with different request ids: the second meets the unique index on entry and version number and the save throws (a 500 once an endpoint exists) | **Follow-up** (open point 1): the write paths decide between a row lock on the entry and a retry; nothing can call it yet |
| R4 | A withdrawal between the factory's read of the entry and its save would leave a withdrawn entry with a new current version; the entry has no concurrency token | **Follow-up** (open point 1), with the withdrawal (write paths) |
| R5 | A product merged into another (`MergedIntoId`) can still get an entry | **Follow-up** (open point 2), S7-23: the resolver decides what a merged product resolves to |
| R6 | The race test (four at once, five rounds) does not prove that the unique-violation branch ran in a given run; it proves the outcome | **Won't fix**: forcing the interleaving needs a hook in production code |
| R7 | The entry guard refuses an identity field that is marked modified with its old value (`db.Update(entry)`) | **Won't fix**: the same strictness as for versions; the module changes entries through their methods |
| R8 | N+1, indexes: one publication is three queries and one save (five for a republication); the lookups use the unique index on `ClientRequestId`, the primary keys and the index on entry and version number | No finding |
| R9 | A replay answers with the ids of the stored version to whoever sends the same id and hash | No finding: the hash covers the body with the profile, the id is a random UUID, and the write path authorises the profile before it calls |

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `dotnet format ProcureAccess.sln --verify-no-changes` | ✅ |
| 2 | `dotnet build ProcureAccess.sln -warnaserror …` | ✅ 0 warnings |
| 3 | Unit tests | ✅ 1053 passed (run again after R1) |
| 4 | Architecture tests | ✅ 75 passed (run again after R1) |
| 5 | Integration tests (Testcontainers, PostgreSQL 17) | ✅ 1307 passed (run before R1, which changed one error message of `Build`; the unit tests cover it) |
| 6 | `node scripts/check-invariants.mjs` (reads `TESTING_v121.md`), `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images` | ✅ all five |
| 7 | `check-api-notices` | ✅ 38 packages, 0 errors |
| 8 | `reuse lint` | ✅ compliant (1845 / 1845 files before the protocol) |
| 9 | Client (lint, Vitest) and E2E | not run: no client or E2E file changes; left to CI |

## 5. Open points

1. **Concurrency of a republication (R3, R4).** For the write paths: two republications of one entry at once, and a withdrawal during a republication. Proposal: the write path takes a row lock on the entry (as `WorkspaceRowLock` does for a project), which needs a TEN-02 allow-list entry for the raw SQL.
2. **Merged products (R5).** For S7-23: whether the factory refuses a product with `MergedIntoId` or the resolver hands it the target.
3. **The scope is trusted (decision 1 (a)).** Each write path needs its test that the scope and the allowed levels come from the catalog (Flow B: the included requirement criteria of the project's list; Flow E: app types + product parts; Flow D: the criteria offered), and that no procedure criterion is in it (CAT-17, directory part). The conversion of the catalog's `Rating` flags to `Fulfillment` values exists only in the test builder (`PublicationRequests.Allowing`); Flow B needs it in the Workspace, Flows D and E in the Directory.
4. **Mapping of `PublicationError`.** The paths name properties of the request (`wasTested`, `assessments[2].fulfillment`); each write path maps them to the fields of its own body and to its problem types (`test-status-unknown` …, SPEC §8.6), and `RequestConflict` to 409.
5. **Deferred parts of the flipped invariants** (each named in its row of TESTING §4): the directory responses and read DTOs for SIG-03, PRV-01, PRV-02, PRV-03, PRV-08 (S7-25, S7-27); the candidate with sentinels (Flow B); the 409 and the replayed response for PUB-06, the catalog side of the scope for PUB-12 and CAT-15 (write paths); ARC-07's count of callers.
6. **Deviations from the plan.** (1) No reference from `Directory.Contracts` to `Catalog.Contracts` (F5); allowed levels as `Fulfillment` values. (2) `PublicationResult` and its enums are in the contracts too, so that `IPublicationGateway` can return them. (3) The context rules of PUB-11 / PUB-16 and the republication rules of PUB-15 are built in the factory and tested untagged; their invariants stay `planned` with their tasks.
7. **Builders.** The entry builders of S7-21 still build rows directly (tests that need a stored entry without a rule). The seeders of S7-24 go through the factory.
8. **`IPublicationGateway` and the clearing of `SourceCandidateProductId`** are not built: both are Flow B's contracts (sprint 08).
9. **No TECH_DEBT change:** its new version comes at the end of the sprint; open points 1 and 2 are named for their tasks rather than as debt.
10. **Merge of main (2026-12-03, after the dependency updates of S7-03).** Main had gained only dependency updates (Angular, Vitest, the E2E tools, GitHub actions, Npgsql 10.0.4); no document number was taken, so nothing was renumbered and no conflict arose. Build, the 2435 backend tests, the invariant gate and `check-api-notices` pass on the merged branch. **Found, not changed here:** the Directory module still references `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 while the other modules have 10.0.4 on `main` (the update was prepared before S7-21 created the project). The host resolves 10.0.4, so nothing breaks; proposed: one line in `ProcureAccess.Modules.Directory.csproj` with the next dependency batch.
