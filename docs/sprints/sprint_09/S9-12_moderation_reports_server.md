# S9-12 — Moderation server 1: reports and the entry state machine

> **Sprint:** 09 · **Task:** S9-12 (4 points; M7.1) · **Issues:** none (TECH_DEBT_v8 §5 step-7 row: the policy of `moderation:review`, `EntryVisibility` with MOD-01, the interceptor and a later state change — S8-11 P3)
> **Requirements / invariants:** R-MOD-03 – R-MOD-07 (R-P1-01, report part); **MOD-01**, **ARC-04** and the new **MOD-07** flip to `active`; MOD-06 and MOD-04 (report parts), API-05 (the report policy), TEN-06 (the moderation route), OPS-03 (the new context); PUB-13, PRV-* and SIG-* stay green; TESTING v173 (V690 – V699), ARCHITECTURE v152 (C240), SPEC v3.3
> **Status:** done by Claude Code (2026-12-22), plan approved by the owner with the decisions below. Pull request #619 merged by the owner on 2026-12-22 (5ccb3de8).
> **Scope:** exactly the row of S9-12: the Moderation module's context with `ContentReport`, the report of an **entry**, the state machine of `PublishedEntry` behind one interface in `Directory.Contracts`, the e-mail for a new case, the policy of `moderation:review` and the moderator's queue read. **One EF migration (Moderation: `InitialModeration`; none in Directory).** No new package or project, no client change, no UI string outside the e-mail texts.
> **Owner decisions (2026-12-22, on the plan):** **D1 (a)** — the report and the entry's state change are one transaction: the Moderation module opens it and the methods of the Directory's interface take it (new rule 7 of ADR-014). **D2** — as proposed: a state transition of the moderation waits for the entry's row lock instead of answering 409. **D3** — one session. Written from S9-11, accepted on 2026-12-21: §10 T1, T4, T9, T11 and MOD-07 of T13; §11 A3, A4, and A8 and A10 as far as built.

## 1. Starting point

`main` at e349121e (S9-04 merged). Two other sessions (worktrees `s9-05`, `s9-06`) ran their test suites on the same machine during this task; **no local E2E run** — the task changes no screen and adds no E2E test, the suite runs in CI.

| # | Finding | Consequence |
|---|---|---|
| F1 | The Moderation module was an empty registration and an empty Contracts project; its references to `Directory.Contracts`, `IdentityAccess.Contracts` and `Platform.Contracts` existed (`ModuleMap`) | A context, a domain and endpoints of its own; no new project reference |
| F2 | `EntryState` had all five values, `PublishedEntry` only `Withdraw()` (from every state, S8-11); nothing but the entity kept a withdrawn entry withdrawn (S8-11 P3) | One table of transitions on the entity, one method per target state, and the interceptor refuses any other change of the state at the save |
| F3 | **SPEC R-MOD-03 and §8.34 say „in the same transaction“; ADR-014 gives each module its own context, and no code spanned a transaction across two contexts (TD-103 lists the crash gaps this left elsewhere)** | Stop condition of the plan; decided D1 (a). ADR-014 gets rule 7 |
| F4 | `EntryRowLock` is `NOWAIT`: a write path that meets the lock answers 409. SPEC §8.33 names no 409 for a busy entry | Asked as D2; a waiting variant of the lock for the moderation's transitions |
| F5 | `EntryVisibility` already shows `Published`, `Flagged`, `UnderReview` and hides `Restricted`, `Withdrawn` (S7-25, decision 3 (a)) — what SPEC FA-18 defines | No change; §2.5 lists what each state shows and what S9-13b changes |
| F6 | The policy `ModerationReview` of the host went with the legacy proposals (S6-23); `moderation:review` is a role claim of `Moderator` only; `PlatformRoleEndpointsTests` asserted that no route requires `Moderator` | `IdentityAccessPolicies.ModerationReview` = the role alone; the route list and its assertions extended |
| F7 | `email.moderation.newCase.*` was in the UX copy and the e-mail texts; its `{{kind}}` reads `contribute.mine.kind.*`, a client area | `contribute.mine.kind` joins `EMAIL_AREAS`; no wording invented |
| F8 | Three integration test classes set `Restricted` on a published entry directly through the change tracker | They now walk the transitions (review, then restriction): the interceptor refuses the shortcut, as intended |
| F9 | An experience report has no entry detail (`GET …/entries/{id}` is for test results, SPEC §8.16) | The MOD-07 comparison reads a report through its product's answers |

**Merge of `main` (2026-12-22, after S9-05 / #620 was merged first).** S9-05 had taken `ARCHITECTURE_v151.md` with C239 and codebase §2.187. This task's architecture changes are therefore **`ARCHITECTURE_v152.md`, C240** (v151 is main's, v150 deleted as third-newest) and its codebase section is **§2.188**; `TESTING_v173.md` and SPEC v3.3 name v152. S9-05 wrote no TESTING version, so V690 – V699 stand. No code conflict: `DirectorySearchTests.cs` merged by itself. The merged state was not built or tested locally (memory); the CI run on 752d4402 was its check and was green.

## 2. Changes

### 2.1 Directory

| File | Change |
|---|---|
| `Directory.Contracts/IEntryModeration.cs` (new) | The designated API (ARC-04): `FindAsync`, `GetAsync`, `ListOpenCasesAsync`, `FindVersionIdAsync`; `FlagAsync`, `BeginReviewAsync`, `RestoreAsync`, `RestrictAsync`, `WithdrawAsync`, each `(entryId, DbTransaction, ct)` → `EntryTransition { Outcome, State }`; `ModeratedEntry`, `ModeratedEntryState`, `EntryTransitionOutcome`. No member takes or returns content |
| `Directory/Domain/PublishedEntry.cs`, `EntryState.cs` | `AllowedTransitions` and `Allows(from, to)` — the ten transitions of SPEC FA-18 „States“; `Flag()`, `BeginReview()`, `Restore()`, `Restrict()`; `Withdraw()` goes through the same table (unchanged behaviour) |
| `Directory/Persistence/DirectoryImmutabilityInterceptor.cs` | A save whose stored and new state are no allowed transition is refused (closes S8-11 P3) |
| `Directory/Moderation/EntryModeration.cs` (new) | Implements the interface. A transition opens a `DirectoryDbContext` of its own on the connection of the caller's transaction, takes the row lock, reads the entry under it, moves it and saves. The moderator's withdrawal only from `UnderReview` or `Restricted`, without a purge |
| `Directory/Publication/EntryRowLock.cs` | `LockAsync`: the same lock, waiting (D2) |
| `Directory/DirectoryModule.cs` | Registers `IEntryModeration` |

### 2.2 Moderation

| File | Change |
|---|---|
| `Moderation/Domain/ContentReport.cs` (new) | The entity of S9-11 §11 A4 with `ReportReason`, `ReportState`, `ReportOutcome`; `OfEntry(…)` |
| `Moderation/Persistence/` (new) | `ModerationDbContext` (schema `moderation`, own history), `ContentReportConfiguration` (two CHECK constraints, the unique partial index „one open report per reporter and entry“, the index of the queue), migrator, design-time factory, migration `InitialModeration` (`internal`) |
| `Moderation/Reports/ReportEndpoint.cs`, `ContentReports.cs`, `NewCaseNotifier.cs` (new) | `POST /api/v1/directory/entries/{id}/reports` and its service: the checks, then one transaction — flag through the interface, „report exists“, insert —, then the e-mail for the first open report |
| `Moderation/Cases/CasesEndpoint.cs`, `ModerationCases.cs` (new) | `GET /api/v1/moderation/cases` |
| `Moderation/ModerationSettings.cs` (new), `ModerationModule.cs`, the project file | 🔧 `Moderation:NotificationAddress`; `AddModerationModule(configuration)`, `MapModerationEndpoints()`; EF Core and Npgsql in the versions of the other modules, `InternalsVisibleTo` for the tests |

### 2.3 Platform, IdentityAccess, host, configuration

| File | Change |
|---|---|
| `Platform.Contracts/Errors/ProblemTypes.cs` | `OwnContent`, `ReportExists` |
| `Platform.Contracts/RateLimiting/RateLimitPolicies.cs`, `Platform/RateLimiting/RateLimitingRegistration.cs` | The per-user policy `ContentReport` |
| `Platform.Contracts/Email/EmailMessage.cs`, `Platform/Email/EmailComposer.cs`, `EmailTexts.cs`, `Texts/de.json`, `scripts/check-i18n.mjs` | `ModerationNewCaseEmail` with `ReportedItemKind`; the kind labels `contribute.mine.kind.*` in the e-mail texts (`--write`) |
| `IdentityAccess.Contracts/Accounts/IdentityAccessPolicies.cs`, `IdentityAccess/Auth/IdentityRegistration.cs` | The policy `ModerationReview`: signed in with the role `Moderator` |
| `API/Program.cs`, `Extensions/ApiServiceRegistration.cs`, `appsettings.json` | Maps the moderation endpoints; passes the configuration; `RateLimits:ContentReport` 10 per day, `Moderation:NotificationAddress` empty |
| `docker-compose.yml`, `docker-compose.e2e.yml`, `.env.example` | `Moderation__NotificationAddress` from `MODERATION_NOTIFICATION_ADDRESS`; the relaxed limit of the E2E stack |

### 2.4 Tests

| File | What |
|---|---|
| `Tests.Unit/PublishedDirectory/PublishedEntryTests.cs`, `DirectoryImmutabilityInterceptorTests.cs` | MOD-01: every listed transition; all 25 pairs against the table; every method from every wrong state; the save |
| `Tests.Unit/Email/EmailComposerTests.cs`, `Tests.Unit/Moderation/ModerationSettingsTests.cs` (new) | The new-case text for the three kinds; the setting |
| `Tests.Architecture/Moderation/EntryModerationApiTests.cs` (new), `Tenancy/IgnoreQueryFiltersAllowListTests.cs` | ARC-04 (five tests); the second raw statement of `EntryRowLock.cs` |
| `Tests.Integration/ContentModeration/ModerationTest.cs`, `ContentReportEndpointTests.cs`, `ModerationCasesEndpointTests.cs` (new) | The report (MOD-06, MOD-01, SEC-10, API-02), MOD-07, PUB-13/MOD-04, the transaction and the waiting lock, the e-mail, the sentinel; TEN-06 and the queue |
| `Tests.Integration/Persistence/ModerationMigrationTests.cs` (new), `Api/RateLimitTests.cs`, `Tenancy/PlatformRoleEndpointsTests.cs`, `Infrastructure/ApiFixture.cs`, `ProcureAccessApiFactory.cs` | OPS-03 and the schema's own rules; API-05; the route list; the fixture knows the Moderation context |
| `Tests.Integration/PublishedDirectory/ProductPageTests.cs`, `DirectoryComparisonTests.cs`, `DirectorySearchTests.cs` | `SetStateAsync` walks the transitions (F8); no assertion changed |

### 2.5 `EntryVisibility` revisited (instruction 5)

What each state shows, as SPEC FA-18 defines it. `EntryVisibility` needs no change.

| State | The public | The author (S53) | A moderator (S82) |
|---|---|---|---|
| `Published` | the entry | „Sichtbar“ | not listed |
| `Flagged` | the entry, no marker (MOD-07) | „Sichtbar“ — not told | open case „Gemeldet“ |
| `UnderReview` | the entry, no marker | „Sichtbar“ | open case „In Prüfung“ |
| `Restricted` | nothing: 404, not counted, not found | „Eingeschränkt“ with reason and day; reads the entry on S54 | list „Eingeschränkte Einträge“; an open case again after a new version |
| `Withdrawn` | nothing | „Zurückgezogen“ (with the reason when a moderator did it) | not listed; the log stays |

**Reads and writes S9-13b must change** (each checked against the code on this branch):

| ☐ | Where | Today | Needed |
|---|---|---|---|
| ☐ | `Directory/Publication/CandidateEntries.cs` (`State != Withdrawn`), the Workspace's `publication.state` (§8.20), S32 and S34 | A restricted entry reads as `published`; the S32 link leads to a 404 (S8-10b P4) | `restricted` in §8.20; no link into the directory (R-MOD-12) |
| ☐ | `Directory/VendorPublications/VendorPublicationService.cs` (the republication's rules) | Another profile's republication of a restricted entry answers 409 `profile-mismatch`, which reveals the entry (S8-17a P6) | 404 for another profile; the own profile's republication keeps the state `Restricted` (MOD-06) |
| ☐ | `Directory/MyContributions/MyContributionList.cs`, `MyContributionsEndpoint.cs` | `restricted` and `withdrawn` without reason and day; no read of a restricted entry | The reason and the day from the log (S9-13a); `GET …/my-contributions/{entryId}` (§8.36) |
| ☐ | `Directory/Withdrawal/WithdrawalEndpoint.cs`, `EntryWithdrawal.cs` | The author's withdrawal leaves the open reports of the entry `Open` | Closed as `withdrawnByAuthor`, with the reporters' e-mail (R-MOD-13); S53 offers the withdrawal for a restricted item (S8-18b P4, client) |
| ☐ | `Directory/Accounts/ContributorDataDeletion.cs`, `ContributionDataExport.cs`; Moderation's own parts | A deleted account's reports keep `ReporterUserId`; the export has no `reports` | The reporter emptied, the entries' reports closed, `reports` in the export (R-MOD-16) |
| ☐ | The cache age of the public answers (§8.14, §8.15) | – | A restricted entry leaves the public answers within the cache age (MOD-08) |

**Already right, no change:** `DirectorySearch`, `ProductPage` (page, entries, entry detail and its versions, the comparison) and `ProductIdentityEndpoint` read through `EntryVisibility.IsVisible` — a restricted entry is hidden exactly like a withdrawn one. `ProductIdentityResolver` (the identity matches), `DirectoryProducts` („Merken“) and S81 know a product whose entries are all hidden; R-MOD-11 says they must (hiding it would create duplicates). `PublicationService` (Flow B) adds a version to a restricted entry and keeps its state (C55).

## 3. Self-review

Checklist of CLAUDE §6.7 and the skill `engineering:code-review`; sorted per CLAUDE §6.8.

| # | Finding | Sorting |
|---|---|---|
| R1 | **Security — who may report, and what leaks.** `ConfirmedEmail`, antiforgery (the middleware; the endpoint is not on the exemption list), the per-user limit. A hidden and an unknown entry answer the same 404 (tested by comparing type, title and detail). The 201 has no body. The queue requires the role `Moderator` on its group; a route below `/moderation` without a role fails `PlatformRoleEndpointsTests` | no finding |
| R2 | **Privacy.** The reporter and the description are in no answer of this task, not in the e-mail and in no log line (sentinel test with a captured log and the stored log rows). `ModeratedEntry.ContributorProfileId` crosses the module boundary inside the server only; the queue serialises the display name and kind, never an id of a profile or an account | no finding |
| R3 | **Correctness — the transaction.** The Directory's part runs on the caller's connection inside the caller's execution strategy, so a retry repeats both parts; a rollback takes the flag back (tested). The row lock is taken before „has the caller an open report“ and „is this the first“, so both are decided one request at a time per entry; the unique index is the database's second word | no finding |
| R4 | **Correctness — two steps in one save.** The interceptor compares the stored state with the new one: `BeginReview()` and `Restrict()` in one save would be judged as `Published → Restricted` and refused. Every transition of `EntryModeration` is its own save, and a decision of S9-13a is one transition | **won't fix** — the stricter reading is the safe one; recorded in the codebase section |
| R5 | **N+1.** The queue: one query for the open cases, one grouped query for their reports, one for the profiles of the listed 50. The report: at most six statements | no finding |
| R6 | **Edge — a value the e-mail composer refuses.** `NewCaseNotifier` catches `EmailDeliveryException`, as the product-request e-mails do. A product name with a control character would make the composer throw after the commit (the report is stored, the answer would be 500). Every path that stores a product name refuses control characters | **follow-up** P4 (#621), together with the same pattern in `ProductRequestAdministration` |
| R7 | **Edge — the open cases are read unbounded** (`ListOpenCasesAsync`), then cut to 50 in memory, because the order needs the reports of another context | **won't fix** now: open cases are few by nature; S9-13a touches the queue again for the restricted list |
| R8 | **Edge — an account deleted while its report is open** keeps its id in `ReporterUserId` until S9-13b builds the Moderation part of the deletion | **follow-up**: S9-13b (its row names it); P2 |
| R9 | **A11y, UI strings.** No client file changed. The only texts are the e-mail's, by key from the UX copy | no finding |
| R10 | **Architecture.** ARC-01 – ARC-03 green; `Directory.Contracts` still references no project (`DbTransaction` is `System.Data.Common`); the Moderation model maps only its schema; raw SQL allow-listed | no finding |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors (before the last edit of three test helpers, see the next row but one) |
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet test --solution ProcureAccess.sln` (unit, architecture, integration on PostgreSQL 17) | **Not complete locally.** Unit 1385 passed; architecture 91 passed; the new integration tests (`ContentModeration`, 38) passed. The run of the whole solution was **stopped by the machine for lack of memory** during the integration tests (two other sessions were testing). Up to then it had four failures, all F8 — tests that set `Restricted` past the transitions; their three helpers were changed afterwards and **not rerun and not compiled locally**. The full suite is CI's (stages 2 – 5) |
| `dotnet ef migrations has-pending-model-changes` for `ModerationDbContext` and `DirectoryDbContext` | through the tests: „INV:OPS-03“ for `ModerationDbContext` passed (no pending model changes); the Directory's mapping is unchanged |
| `node scripts/check-invariants.mjs` (reads `TESTING_v173.md`), `check-figma-links.mjs`, `check-i18n.mjs`, `check-icons.mjs`, `check-base-images.mjs`, `check-api-notices.mjs`; `node --test scripts/*.test.mjs` | passed (220 self-tests) — except `check-api-notices.mjs`, **not run** (it publishes the API; memory). The shipped packages are unchanged: the Moderation project references the EF Core and Npgsql versions the API already ships; CI stage 2 checks it |
| `reuse lint` | `reuse lint-file` (Docker) on the 26 new files: compliant; the full `reuse lint` runs in CI |
| Client (`ng test`, lint) | not run: no client file changed |
| E2E (Playwright, axe) | **not run locally** — no screen changed, other sessions on the machine; left to CI |
| CI on the pull request (#619) | Two complete runs, both green on stages 1 – 8 and CodeQL with E2E + a11y on all five browser projects: on **7d75d385** (all code and tests: the full integration suite with the three changed helpers, `check-api-notices`, the full `reuse lint`) and on **752d4402**, the merge of `main` after S9-05 — the head that was merged. The run on a92ee643 (documents only) was superseded by the next push before it ended |

## 5. Open points

| # | Point | Where it goes |
|---|---|---|
| P1 | **`CLAUDE.md` does not know rule 7 of ADR-014 or the Moderation context** (§5 lists the module contexts; §7 „One `DbContext` per module“). The file is changed only by S9-23 in this sprint | S9-23: one clause in §7 („a transaction across two contexts only through a contract that takes the caller's transaction — `IEntryModeration`“), `Moderation` in the context list of §5 |
| P2 | **Reports of a withdrawn entry and of a deleted account stay as they are** until the tasks that close and detach them: the author's withdrawal leaves them `Open` (the queue lists no withdrawn entry), the account deletion keeps `ReporterUserId` | S9-13a (closing with the outcome `withdrawnByAuthor`), S9-13b (account deletion, data export) — both rows name it; §2.5 has the list |
| P3 | **The queue's second list is empty by construction**: `restricted` and `restrictedTotal` need the day of the restriction from the log; `firstReportAt` is `null` for a case nobody reported and such cases sort last — SPEC §8.34 says „by its day“ for a new version of a restricted entry | S9-13a, with the log; recorded in SPEC v3.3-2 |
| P4 | **An exception other than a failed delivery in a notification after a commit** answers 500 although the action is stored (R6); the same in `ProductRequestAdministration.NotifyAsync` | **#621** (filed 2026-12-22 on the owner's word) — small, both modules; S9-13a's decision e-mails follow the same rule |
| P5 | **The client does not know the two new problem types.** S90 shows `own-content` and `report-exists` in its own error notice (SPEC R-MOD-02), so `PROBLEM_TYPE_KEYS` gets no entry; until S9-14 the general error text would show | S9-14 (the dialog marks the request with `CALLER_HANDLES_PROBLEMS`) |
| P6 | **`TECH_DEBT`**: the step-7 row loses „a policy of its own for `moderation:review`“, „`EntryVisibility` revisited with MOD-01“ and „only the entity and the factory keep a withdrawn entry withdrawn (S8-11 P3)“; TD-103 gains nothing — the report has no crash gap | The next TECH_DEBT version (after the sprint, S9-23) |
| P7 | **O-45** (the mailbox of `Moderation:NotificationAddress`, who reads it) is the owner's and WERTE.IT's; the setting is empty until then, and `check-release-config.mjs` does not ask for it | Owner, before the production release with step 7; whether the release check should require it is a decision for S9-22 |
