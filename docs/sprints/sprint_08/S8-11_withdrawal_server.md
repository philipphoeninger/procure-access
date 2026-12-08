# S8-11 — Withdrawal for entries of every kind and for reports, with the content purge

> **Sprint:** 08 · **Task:** S8-11 (3.5 points) · **Issues:** #516 (closed by this task)
> **Requirements / invariants:** R-PUB-08 (server), R-CTR-06; **TEN-10, PRV-10** `active`, **MOD-04** `active` for the directory-level withdrawal, **MOD-06** `active` for its republication part; PUB-15 gains the withdrawal by an Editor or Owner, WSP-04 its last clause, TEN-04 the cache age of the entry reads; TEN-05, PRV-04, PUB-13, OPS-03, SEC-06 gain cases; SIG-*, PUB-01, PUB-02 stay green
> **Status:** done — pull request PR_PLACEHOLDER open (2026-12-08)
> **Scope:** the withdrawal on the server: one endpoint in Directory for entries of every kind, who may withdraw, the state transition with its date, the content purge of an experience report, the row lock shared with the republication, the cache age of the public entry reads (TD-106), a withdrawn entry and a purged report in the seeder. **Not in scope:** S36 and the withdraw actions of S34 and S53 (S8-15, S8-18), the list „Meine Beiträge“ (S8-18), Flow E's republication (S8-17), the account deletion (S8-24). **One EF migration** (Directory: `AddEntryWithdrawnAt`), no new package, project or project reference, no UI string, no client change.
> **Owner decisions (2026-12-08, on the plan):** **O-S8-4** 🔧 `max-age=300` for the product page, its entries and the entry detail; the search keeps one hour · **2 (a)** who may withdraw a project's entry is what ARCHITECTURE §7.2 says — the profile's user, and an Editor or Owner of the candidate's organisation also without the profile; a Reader of that organisation gets 403, everyone else 404 · **3 (a)** the purge runs in the transaction of the withdrawal; no setting for another timing until the legal review asks for one

## 0. Plan (written before the code)

- **Starting point:** `main` at 24560872 (S8-10a, S8-10b and S8-03 merged). `EntryState.Withdrawn`, `EntryVisibility`, `EntryRowLock`, the purge scope with `ExperienceReport.Purge()` / `PublishedAssessment.PurgeNote()` and the factory rule `EntryWithdrawn` exist; no transition, no endpoint, no `IEntrySourceAuthorizer`, no date of a withdrawal. Tests set `Withdrawn` by SQL.
- **Endpoint:** `DELETE /api/v1/directory/entries/{id}` → 204; antiforgery; no e-mail gate, no rate limit.
- **Rights:** the profile's user through `ICallerContributorProfiles`; Editor and Owner through `IEntrySourceAuthorizer`, declared in `Directory.Contracts` and implemented by the Workspace.
- **Invariants:** TEN-10, MOD-04 (directory part), MOD-06 (republication part), PRV-10 `active`.
- **Migration:** yes, Directory — `WithdrawnAt`.
- **One session:** yes; the cache age and the seeder were the part to split off had it run long. It did not.

**Deviations from the plan.** (1) The migration also adds a CHECK constraint (a withdrawn entry, and only one, has its date), which made four existing test helpers withdraw through the entity instead of setting the bare state. (2) PUB-05 gained a case („withdrawing leaves the candidate untouched“) although it stays `planned`. (3) The log line of the withdrawal moved behind the commit after the review (R1). (4) The route of the `DELETE` has no `:guid` constraint, unlike the `GET` of the same path: a malformed id is a 400 `validation` as on every write endpoint (API-01; found by the sweep of `ProblemDetailsTests`). Nothing else.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | **O-S8-4 was not decided:** the prompt carried the placeholder, SPRINT_08 only the proposal | Asked; decided as proposed |
| F2 | **Contradiction in the rights.** The task text: „an Owner or Editor of the organisation only under that profile“. ARCHITECTURE §7.2, TEN-10, PUB-15 and SPEC R-PUB-07: an Editor or Owner of the source organisation withdraws also without the profile (U2 „without P“ sees „Veröffentlichung zurückziehen“). And TEN-10 said „everyone else gets 404“, the task „404 or 403 per the matrix“ | Asked; **decision 2 (a)**. TEN-10 is reworded for the Reader |
| F3 | **🔧 timing of the purge** (R-CTR-06, PRV-10): only „immediately“ exists without a background job; CLAUDE §6.6 wants 🔧 values in configuration | Asked; **decision 3 (a)**: no setting that can do nothing |
| F4 | `IEntrySourceAuthorizer` is named in ARCHITECTURE C44 („implemented by Workspace“), but Directory may not reference Workspace (§4.3) | Declared in `Directory.Contracts`, implemented by Workspace — the inversion of `IProjectStatusReader` (C197); no row of §4.3 and no `ModuleMap` entry changes |
| F5 | S53 shows „zurückgezogen am {{date}}“ (`contribute.mine.item.withdrawnAt`, R-CTR-05), and the tombstone of PRV-10 names dates; the entry had no such date | `WithdrawnAt`, one migration |
| F6 | SPEC §8.19 (v2.85) already says: while another request publishes or withdraws the entry, 409 `conflict` with `editorDisplayName: null` | The withdrawal uses `NOWAIT` like the republication (S8-10a P9 answered) |
| F7 | The read side already hides `Withdrawn` (`EntryVisibility`, S7-25) in the search, the product page and the entry detail, with tests that set the state by hand | No read code changed; one test goes through the real withdrawal |
| F8 | SPEC names a tombstone for the reader only on S53 („withdrawn items stay with status and date“) | No public tombstone; the list endpoint is S8-18 |
| F9 | SPEC §7.3 has no limit for a withdrawal; SEC-10 lists saving, organisations, invitations, profiles and publishing | No rate limit, no `ConfirmedEmail` gate — named in the plan |
| F10 | The seeded profiles are linked to no user (S7-24 decision 3 (a)), so the seeder cannot pass a role check | The service asks nothing about the caller; the endpoint authorises |
| F11 | `main` had moved: TESTING v143 (S8-03) existed, the SPEC status line still said v2.84 although rows up to v2.86 stand in its table | TESTING v144, ARCHITECTURE v136; the SPEC status line now names v2.85 – v2.87 |

## 2. Changes

**Contracts**
- `Directory.Contracts/IEntrySourceAuthorizer.cs`: `AccessOfAsync(caller, candidateProductId)` → `EntrySourceAccess` (`None`, `Member`, `MayWithdraw`).

**Directory**
- `Withdrawal/WithdrawalEndpoint`: `DELETE /directory/entries/{id}`.
- `Withdrawal/EntryWithdrawal`: execution strategy → transaction → `EntryRowLock` → the entry under the lock → `Withdraw` → for a report the purge of every version inside `BeginContentPurge()` → one save → commit.
- `Domain/PublishedEntry`: `WithdrawnAt`, `Withdraw(withdrawnAt)`.
- `Persistence`: `PublishedEntryConfiguration` (the CHECK `CK_PublishedEntries_State_WithdrawnAt`), migration `AddEntryWithdrawnAt`.
- `Search/DirectoryJsonAnswer`: the cache age is a parameter; `SearchCacheAge`, `CacheControlOf`. `Entries/DirectoryEntrySettings.CacheAge`; `ProductPageEndpoints` passes it.
- `Seeding`: `TestEntry.WithdrawnOn`, two entries of „Beispiel Office“, the seeder withdraws through `EntryWithdrawal`.
- `DirectoryModule`: registration and mapping.

**Workspace**
- `Publication/EntrySourceAuthorizer` (the candidate through the organisation filter, the role through `OrganizationRoleRequirement.Editor`); registration.

**Settings:** `Directory:Entries:CacheAge` = `00:05:00` in `appsettings.json`. Not in `.env.example` or the compose files: a deployment need not set it.

**Answers of the endpoint**

| Case | Answer |
|---|---|
| The profile's user (every kind); Editor or Owner of the candidate's organisation (project entry) | 204 |
| The same again | 204, the date stays |
| Reader of the candidate's organisation | 403 |
| Anyone else; unknown entry; entry of a removed candidate for an Editor | 404 `not-found`, identical body |
| Anonymous | 401 |
| An id that is no GUID | 400 `validation` |
| Another request publishes or withdraws the entry right now | 409 `conflict`, `editorDisplayName: null` |

**Tests:** `Integration/PublishedDirectory/EntryWithdrawalTests` (new, 32 cases), `Workspace/CandidatePublicationTests` (2 cases through the real withdrawal), `Tenancy/AuthorizationMatrixTests` (6 rows), `Api/CacheHeaderTests` (1), `Persistence/DirectoryMigrationTests` (5), `Operations/TestDirectorySeedTests` (1 new, 2 adapted), `PublishedDirectory/ProductPageTests`, `DirectorySearchTests`, `DirectoryComparisonTests` (helper, cache age); `Unit/PublishedDirectory/PublishedEntryTests` (5), `DirectoryEntrySettingsTests` (11), `TestDirectoryDataTests` (1), `DirectoryImmutabilityInterceptorTests` (tags, one helper line). Builder: `PublishedEntryBuilder.Saying`.

**Documents:** `TESTING_v144.md` (V536 – V543; v142 deleted), `ARCHITECTURE_v136.md` (C224; v134 deleted), `SPEC_v2.md` v2.87 (§8.21, §8.15, §8.16), `docs/codebase/` (§2.153 in `directory-domain.md`, `README.md`, `layout.md`), `TECHNICAL.md` §3.2 (the setting and what it means for a cache in front of the API), the Handoff's header. `CLAUDE.md` unchanged: the rules it holds (immutability, the three write paths, `PublicDirectoryPaths`) still say what is true; the lock rule and the cache ages are the Directory's and stand in §2.149 and §2.153. `TECH_DEBT`: no new version before the end of the sprint — TD-106 is resolved by this task (P1).

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security: who may | Authenticated only. Profile first, then — only for an entry that still names a candidate — the Workspace's role check on the stored candidate, read through the organisation filter. Antiforgery by the middleware (the scan of `AntiforgeryValidationTests` finds the endpoint). The matrix rows and 24 rights cases |
| Security: the check runs before the lock | Profile and candidate of an entry are fixed or only ever cleared (the interceptor guards the profile; `ForgetSourceCandidate` is the only change of the candidate). A check that was true stays a right the caller had when asking; a candidate removed in between leaves a withdrawal its Editor asked for. A role taken away in the same instant is the window every endpoint has |
| Privacy (PRV-03, PRV-04, PRV-10) | 404 with the same body for a foreign and an unknown entry. The log line names the entry alone; the test checks that no event naming the entry names the user or the profile. The purge covers every version; the sentinel test reads every column of the schema, the public answer, the captured log and the stored log rows |
| No verdict (SIG) | No answer body. No new field in a read answer (`DirectoryReadContractTests` unchanged and green) |
| Correctness: lock and transaction | One transaction inside the execution strategy; the tracker is cleared per attempt; the commit only after `Withdrawn`. A busy lock is caught in `EntryRowLock` (not retried). The purge and the state are one save |
| Correctness: nothing leads back | `Withdraw` throws for a withdrawn entry; the factory refuses a republication; the CHECK constraint keeps state and date together |
| Edge cases | Unknown id, repeat, repeat by a stranger, removed candidate (forgotten and dangling), profile without user, the profile's user outside the organisation, a report with two versions, an assessment without a note, a test result beside a purged report, the last entry of a product, the held lock in both orders |
| N+1 queries | Per request: the entry (two columns), the profile link, at most the candidate, the lock, the entry, and for a report one query for its versions with report and assessments |
| Accessibility | No client change |
| `/engineering:code-review` on the diff | One correctness finding (R1), fixed. Sorting below |

**Sorting of the review findings.**

| # | Finding | Sorting |
|---|---|---|
| R1 | The log line „withdrawn“ was written before the commit: a failed commit would have left a line about a withdrawal that did not happen | **Fixed:** logged after the commit |
| R2 | The endpoint reads the entry through `DirectoryDbContext` itself, where the other directory endpoints call a service | **Won't fix:** two columns for the rights check; a reader type for it would be a mechanism the endpoint does not need |
| R3 | A user who is not confirmed can withdraw (as Editor) | **Won't fix:** named in the plan (F9); SEC-10 lists what is gated |
| R4 | The search can list a product for up to an hour whose page already answers 404 | **Won't fix here:** the decision O-S8-4 as taken; P2 |
| R5 | A kept development database that seeded a withdrawn entry whose data later changes logs a conflict and does not withdraw it | **Won't fix:** the seeder's rule since S7-24 (reset with `down -v`) |
| R6 | The interceptor does not refuse a change of a withdrawn entry's state by a future path | **Follow-up:** P3, with the moderation transitions of step 7 |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| Unit tests | 1229 passed, 0 failed |
| Architecture tests | 84 passed |
| Integration tests (Testcontainers) | 1615 passed, 0 failed, 0 skipped. The first full run had one failure — the sweep „INV:API-01 `WriteEndpoints_InvalidPayload_…`“ wants 400 `validation` for a malformed id on every write endpoint, and the route constraint `{id:guid}` answered 404; the route is `/entries/{id}` now |
| Client, `e2e/` | not touched; no E2E for a server-only task. The seeded product keeps its four visible statements, so the specs read what they read before — CI stage 6 confirms |
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs` | 21 checked, 5 not built yet, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors |
| `node scripts/check-base-images.mjs` | 7 images match |
| `reuse lint` (container) | compliant, 2052 / 2052 |
| OPS-03 | the model test and the empty-database test of `DirectoryMigrationTests` cover `AddEntryWithdrawnAt` |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | **TECH_DEBT:** TD-106 (#516) is resolved; §5 „Duties of the step-6 write paths“ loses the row lock for the withdrawal and „seed a withdrawn entry“ (a merged product still waits for S8-22) | With the next TECH_DEBT version (end of sprint) |
| P2 | **The search's hour** (O-S8-4): a product can be listed up to an hour after its last entry was withdrawn and then leads to S80 „nicht gefunden“ | Watch in the pilot; a shorter age for the search is one setting more if it disturbs |
| P3 | **Interceptor:** nothing but the entity and the factory keeps a withdrawn entry withdrawn (R6) | Decide with the state transitions of the moderation (step 7), which also adds „reinstate“ |
| P4 | **For S8-15 and S8-18:** 204 without a body — read the candidate again afterwards (`publication: null`, same ETag: the candidate does not change); 409 `conflict` with `editorDisplayName: null` means „try again“, not S37; 403 cannot reach S36 for a Reader if the button follows the role; a repeat is 204 | S8-15, S8-18 |
| P5 | **For S8-18:** the list „Meine Beiträge“ reads `WithdrawnAt` and the state; for a purged report it has no text left to show — only product, dates and status | S8-18 |
| P6 | **For S8-24:** the account deletion calls `EntryWithdrawal.WithdrawAsync` per entry of the user's profiles (it asks nothing about the caller) — through a Directory contract, since IdentityAccess depends on no module | S8-24 |
| P7 | **For S8-17:** Flow E's `PUT` on a withdrawn entry maps the factory's `EntryWithdrawn` to 409 `entry-withdrawn` and adds its test tagged MOD-06 | S8-17 |
| P8 | **⚖️ timing of the purge:** if the legal review wants a delay, it needs a job, a setting and a state „withdrawn, not yet purged“ that the reads still hide | Owner, with the legal review |
| P9 | **No e-mail gate on the withdrawal** (F9): an unconfirmed Editor can withdraw an entry of the organisation | Owner, if SEC-10 should name the withdrawal; my recommendation is to leave it |
