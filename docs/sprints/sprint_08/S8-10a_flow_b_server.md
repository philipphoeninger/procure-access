# S8-10a — Flow B, server: publish and republish a candidate

> **Sprint:** 08 · **Task:** S8-10, part a (of 4 points) · **Issues:** none
> **Requirements / invariants:** R-PUB-01 – R-PUB-07 (server); **SIG-10, PUB-09** `active`, **PUB-15** `active` for Flow B; PUB-06, PUB-07, PUB-11, PUB-12, PUB-14, CAT-15, ARC-07 gain their Flow B parts; PRV-01, PRV-02, PRV-03, SEC-10, TEN-02, TEN-05, API-05 gain cases
> **Status:** done — pull request #533 open (2026-12-07)
> **Scope:** the write path of Flow B on the server: `IPublicationGateway`, the publication endpoint of the Workspace, the Directory's `PublicationService`, the row lock of an entry, the mapping of `PublicationError`, the rate limit. **Not in part a (owner decision 4, the split):** the published state and the changed-since facts on the candidate views (R-PUB-09) with their Workspace migration, and the clearing of `SourceCandidateProductId` when a candidate is removed — S8-10b. **No EF migration**, no new package, project or project reference, no UI string.
> **Owner decisions (2026-12-07, on the plan — „go on with your recommendations“):** **1 (a)** the Workspace resolves the scope and hands the gateway a complete `PublicationRequest`; `ScopeRatings` stays for Flows D and E · **2 (a)** a reused `clientRequestId` answers 409 with the new problem type `request-conflict`, without a text of its own · **3 (a)** no restriction of the profile kind in Flow B · **4** split into S8-10a (this) and S8-10b

## 0. Plan (written before the code)

- **Starting point:** `main` at 78af293c (S8-12 merged). Factory, resolver, `ScopeRatings` and the index on `SourceCandidateProductId` exist; no gateway, no write path, no ownership check of a profile id; `CandidateProduct.SoftwareProductId` exists and is always null.
- **Endpoint:** `POST /api/v1/candidates/{id}/publication`, Editor and Owner, `ConfirmedEmail`, antiforgery, the rate limit of SPEC §7.3.
- **Two halves:** the Workspace reads the candidate under its row locks and fills the request; the Directory finds the entry, locks it, decides the product and calls the factory.
- **Invariants:** SIG-10, PUB-09, PUB-15 (Flow B) `active`; Flow B parts of PUB-06, PUB-07, PUB-11, PUB-12, PUB-14, CAT-15, ARC-07; cases for PRV-01, PRV-02, SIG-03, TEN-02, TEN-05, SEC-10, API-05. PUB-05 stays `planned` (it needs the withdrawal).
- **Migration:** none in part a.
- **One session:** part a yes; the whole row no — hence the split.

**Deviations from the plan.** (1) A second request for an entry that is being changed is answered at once (`FOR UPDATE NOWAIT`, 409 `conflict`) instead of waiting for the lock: the sprint row asks for „one 409“, and a waiting lock would publish a second version nobody saw; it also makes the test deterministic. (2) The gateway's own refusals travel as `PublicationRule`s of a rejected `PublicationResult` — one new rule, `EntryBusy` — instead of a second result type. (3) SIG-03 needed no new case: its published side is the factory's and the read side's; the `NotTested` → `false` mapping is tagged SIG-10.

**Merge of main (2026-12-07, after S8-25).** S8-25 was merged first and had taken TESTING v139 (V514 – V516), ARCHITECTURE v132 (C220) and section 2.148. This task's documents were renumbered onto main's: `TESTING_v140.md` (V517 – V524), `ARCHITECTURE_v133.md` (C221), §2.149; SPEC v2.85 was free and stays. The first commit of the branch still names the old numbers. No code conflicted (`WorkspaceModule.cs` merged by itself); the conflicts were in these documents and in `docs/codebase/README.md`.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | **Contradiction.** ARCHITECTURE §4.3/§4.4 and S7-22 P3: the Workspace fills a complete `PublicationRequest`. The task and TECH_DEBT §5: the scope goes through `ScopeRatings.ScopeCriterionOf` — `internal` to Directory and typed with `ResolvedCatalogCriterion`, which `Directory.Contracts` may not carry (it references no project, because Moderation must not reach Catalog) | Stopped with options; **decision 1 (a)**. The Workspace lists the levels through its own CAT-15 rule; a unit test holds it equal to `ScopeRatings.Of` for all 64 rating sets |
| F2 | SPEC §8 had no contract for the publication; ARCHITECTURE §7.2 only the indicative line | SPEC §8.19, ARCHITECTURE C221 |
| F3 | SPEC §8.6 names no problem type for a reused `clientRequestId`; `conflict` opens S37 on the client | **Decision 2 (a):** `request-conflict` |
| F4 | The documents restrict profile kinds only for Flow E (PUB-08) | **Decision 3 (a):** none in Flow B; P3 |
| F5 | `IContributorProfiles` may never take or return a user (PRV-04 contract test); S8-12 P8 left the ownership question to the write paths | A second interface, `ICallerContributorProfiles.IsOfCallerAsync(caller, profileId)`: a yes or a no |
| F6 | The Directory module had no raw SQL, and `PublishedEntryConstructionTests` says so in a comment; the lock needs one statement | `EntryRowLock`, with its TEN-02 allow-list entry and reason |
| F7 | Npgsql calls 55P03 (lock not available) transient: the execution strategy would retry a busy entry for about half a minute | Caught inside `EntryRowLock`, which answers `false` |
| F8 | SPEC §7.3 has a limit for the workspace publication (20 per hour per user); the sprint row does not name it, TECH_DEBT lists API-05 for publication as deferred | Built with its `INV:API-05` test (named in the plan) |
| F9 | `ProjectCriteriaScope` had no context of the list | Two members added: `AppTypeKeys`, `UseCaseKey` (PUB-11) |
| F10 | ARC-07 says „exactly three services call the factory“; the seeder of the test directory (S7-24) is a fourth caller since sprint 07 | The new test lists the write paths as built plus the seeder, with the reason |

## 2. Changes

**Contracts**
- `Directory.Contracts/IPublicationGateway.cs`: `IPublicationGateway.PublishAsync(PublicationRequest, ProductIdentityChoice)`, `ProductIdentityChoice`, `NewProductIdentity`, `WorkspacePublicationResult`; `PublicationRule.EntryBusy`.
- `IdentityAccess.Contracts/Contributors/ICallerContributorProfiles.cs`, implemented by `ContributorProfiles` (one query on the link table, nothing of it returned).
- `Platform.Contracts`: `ProblemTypes.RequestConflict`, `RateLimitPolicies.WorkspacePublication`.

**Directory**
- `Publication/PublicationService` (the gateway): the entry of the candidate (not withdrawn) → `EntryRowLock` → the profile of the entry → the product (the entry's, `ResolveAsync` of the choice, or `Create`) → `PublishedEntryFactory`. One transaction inside the execution strategy; commits only after `Published`.
- `Publication/EntryRowLock`: `SELECT 1 … FOR UPDATE NOWAIT`.
- `DirectoryModule`: registration.

**Workspace**
- `Publication/PublicationEndpoint`, `PublicationContracts`, `CandidatePublicationService`, `PublicationMapping` (the redaction, the request hash, the mapping of the gateway's refusals).
- `CandidateProduct.LinkSoftwareProduct`; `ProjectCriteriaScope.AppTypeKeys`, `.UseCaseKey` filled by `AssessmentReader`.
- `WorkspaceModule`: registration and mapping.

**Platform and settings:** the policy joins `UserPolicies`; `RateLimits:WorkspacePublication` (20, `01:00:00`) in `appsettings.json`; relaxed in the integration host and `docker-compose.e2e.yml`.

**Answers of the endpoint**

| Case | Answer |
|---|---|
| Published, or the same request again | 200 `{ softwareProductId, entryId, versionNumber, publishedAt }` |
| Unknown member of the body (also `channel`) | 400 |
| Profile missing, unknown or of another user | 400 at `contributorProfileId` |
| No product where one is needed, an unknown one, or both members | 400 at `productIdentity` |
| No `clientRequestId` | 400 at `clientRequestId` |
| Test status „Nicht bekannt“ | 422 `test-status-unknown`, `errors.testStatus` |
| Project without a list | 422 `no-criteria-list` |
| Entry published under another profile | 409 `profile-mismatch` |
| `clientRequestId` used for another request | 409 `request-conflict` |
| Another request changes the entry right now | 409 `conflict`, `editorDisplayName: null` |
| Archived project | 409 `project-archived` |
| Reader / other organisation / anonymous / unconfirmed | 403 / 404 / 401 / 403 `email-unconfirmed` |

**Tests:** `Integration/Workspace/CandidatePublicationTests` (22), `Unit/Workspace/PublicationMappingTests`, `CandidateProductTests` (2 cases), `AuthorizationMatrixTests` (6 rows), `RateLimitTests` (1 and the defaults), `PublishedEntryConstructionTests` (callers), `IgnoreQueryFiltersAllowListTests` (entry).

**Documents:** `TESTING_v140.md` (V517 – V524), `ARCHITECTURE_v133.md` (C221), `SPEC_v2.md` v2.85 (§8.19, §8.6), `docs/codebase/` (§2.149 in `directory-domain.md`, `README.md`, `layout.md`, `accounts.md`), the Handoff's header. `CLAUDE.md` unchanged: its rules on the gateway and the factory already hold; the lock rule is the Directory's and stands in §2.149. `TECHNICAL.md` unchanged: the rate limits are named there by section with their values in SPEC §7.3.

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security: role, gate, antiforgery, limit | Role check on the stored candidate first (`WorkspaceAccess`, 404 / 403); `ConfirmedEmail` (INV:SEC-10); antiforgery by the middleware (the scan of `AntiforgeryValidationTests`); 20 per hour per user (INV:API-05); six TEN-05 rows |
| Privacy (PRV-01 – PRV-04) | `PublicationMapping` names every copied field; the private rows are no members of the types it reads. The sentinel test goes through the endpoint and finds each private text nowhere in `directory` and no marker in the log. The profile check answers the same for a missing, an unknown and a foreign profile. No log line was added, so no user id meets a profile or entry id |
| No verdict (SIG) | The answer has four fields: two ids, a version number, a moment |
| Correctness: the two transactions | Workspace: candidate row, then project row (the order of `WorkspaceRowLock`), held around the gateway call — no assessment between read and copy, no second first publication. Directory: its own connection and transaction; it touches no workspace row, so no circle. Directory commits first; a failure before the Workspace commit is healed by a replay or the next publication (the entry is found by its candidate) |
| Correctness: retries | Both execution strategies start an attempt from the database. A retried Workspace attempt after a committed publication is answered `Replayed`. A busy lock is caught before the strategy sees it (F7) |
| Correctness: the factory's race handler inside the gateway's transaction | The factory answers a unique violation of the request id by reading again. Inside a transaction that read works because EF Core sets a savepoint for `SaveChanges` and rolls back to it. **Reasoned, not tested:** two requests with one id reach that point only for two different candidates at once — the same candidate is serialised by its row lock |
| Edge cases | Tested and not tested, a list without a use case, an excluded criterion with an assessment, a note without a value, a merged product, an unknown product, both and no product members, the entry withdrawn, the entry held, the request repeated after the candidate changed, the id reused for another candidate, the archived project |
| N+1 queries | A constant number per request: the candidate with its evidences, the project, the list (the reads of the assessment tab), the assessment rows, and in the directory the entry, the product, the factory's lookups and one read back |
| Accessibility | No client change |
| `/engineering:code-review` on the diff | No correctness or security bug. Sorting below |

**Sorting of the review findings.**

| # | Finding | Sorting |
|---|---|---|
| R1 | A note on a criterion without a value is published as „Nicht eingeschätzt“ with the note | **Won't fix here:** it is the row as the candidate holds it, and S35 step 2 shows what is published. P4 for S8-14 |
| R2 | The first link of the product gives the candidate a new version, so an S34 tab opened before must read again before its next save | **Won't fix:** the rule of S6-20 (a change of the candidate's own field counts); named for S8-14 in P5 |
| R3 | `productIdentity` is part of the request hash although it is not read for a linked candidate: the same id with another ignored choice answers 409 | **Won't fix:** the hash is of the body (C64); a form sends one body per id |
| R4 | `ContributorProfiles` is registered under two interfaces, so a request may hold two instances | **Won't fix:** style; it has no state |
| R5 | The savepoint path of the row above has no test | **Follow-up:** P6 |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| Unit tests | 1210 passed, 0 failed (after the merge of `main`) |
| Architecture tests | 84 passed |
| Integration tests (Testcontainers) | 1546 passed, 0 failed, 0 skipped (after the merge of `main`) |
| Client, `e2e/` | not touched; no E2E for a server-only task |
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs` | 21 checked, 5 not built yet, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors |
| `reuse lint-file` on the new files (container) | compliant |
| OPS-03 | no migration; the model is unchanged |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | **S8-10b:** the published state and the changed-since facts on the candidate views (R-PUB-09), read from the Directory through a contract; one Workspace migration (a stamp that moves when name, vendor, test status, an evidence or an assessment changes); the clearing of `SourceCandidateProductId` when a candidate is removed (WSP-04, second half) | Next session; S8-14 needs it, S8-11 does not |
| P2 | **TECH_DEBT §5 „Duties of the step-6 write paths“** says Flow B's scope goes through `ScopeRatings.ScopeCriterionOf`; after decision 1 (a) that holds for Flows D and E only | Correct the row with the next TECH_DEBT version (end of sprint) |
| P3 | **Profile kind in Flow B** (decision 3 (a)): a profile of the kind „Hersteller“ can publish „Unabhängige Angaben“ from a workspace | Owner decision with the legal review of vendor authenticity (as S8-12 P3) |
| P4 | A note without a value is published (R1) | S8-14: step 2 „Inhalt prüfen“ shows it; decide there whether such a note should stay private |
| P5 | For S8-14: after a publication read the candidate again (new ETag, R2); 409 `conflict` with `editorDisplayName: null` means „try again“, not S37; `productIdentity` may be left out for a linked candidate | S8-14 |
| P6 | The factory's race handler inside a transaction is reasoned, not tested (R5) | A test with S8-17, when a second path uses the gateway pattern |
| P7 | **ARC-07** still reads „exactly three services“; the seeder is a fourth caller since S7-24, and the test now says so | Reword the row when the third write path is built (S8-17) |
| P8 | The endpoint of the identity matches (`…/identity-matches`, R-CAN-02) does not exist: S35 step 1 has nothing to offer yet but „new product“ and a known id | Before or with S8-14; TECH_DEBT §5 „Step 6 parts of the workspace“ |
| P9 | The withdrawal (S8-11) takes `EntryRowLock` too and decides whether it waits or answers 409 | S8-11 |
