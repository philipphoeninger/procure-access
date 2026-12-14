# S8-24 — Account deletion and data export for step 6

> **Sprint:** 08 · **Task:** S8-24 (2 points) · **Issues:** none
> **Requirements / invariants:** R-AUTH-09, R-AUTH-10; **PRV-07** complete; **PRV-06** `conditional` → `active` for the rule as built, its ⚖️ part recorded as the legal review's; PRV-10 and TEN-11 gain the account deletion and stay green
> **Status:** built — pull request PR_LINK open, not merged (2026-12-14)
> **Scope:** `DELETE /api/v1/account` withdraws what was published under the user's contributor profiles (reports with the content purge), deletes the user's product requests and detaches the profiles; `GET /api/v1/account/export` fills `contributions`. Two contracts in `IdentityAccess.Contracts`, implemented by the Directory module. **Not in scope:** TD-62 (`ModifiedByUserId`, lists of left organisations), any client change, the moderation record of step 7. **No EF migration**, no new package, project or project reference.
> **Owner decisions (2026-12-14, on the plan):** **D1 (a)** every visible entry under the user's profiles is withdrawn, as SPEC R-AUTH-10, §8.13, ARCHITECTURE §9.3, PRV-06 and the ⚖️ text `account.delete.text` say — not „project entries stay“, as the sprint row and the task prompt had it · **D2 (a)** „detached“ only: the link row goes, the profile keeps its display name; whether the name must be replaced is the legal review's · **D3 (a)** the account's product requests are deleted in every state; the administration log keeps the administrator's id; product requests are not exported · the shape of `content` in the export as proposed in the plan.

## 0. Plan (written before the code)

- **Starting point:** `main` at 10d1101f (S8-21b merged); S8-11, S8-12 and S8-13 merged. The deletion touched no profile, link, entry or report; `contributions` was a fixed empty array. `EntryWithdrawal.WithdrawAsync` withdraws any entry and purges a report without asking who calls (S8-11 P6).
- **Contradiction found:** the row of S8-24 and the task prompt say „project entries stay under the detached profile“; SPEC R-AUTH-10, §8.13, ARCHITECTURE §9.3 (3), PRV-06, ROADMAP M6.3d, TECH_DEBT §5 and the ⚖️ text on S61 say „withdrawn“. Stopped and asked: D1 (a). Likewise „anonymised“ (SPEC) against „they stay as names“ (prompt): D2 (a). The account ids the Directory keeps (S8-13b P1, S8-22a P2): D3 (a).
- **Deletion:** a contract `IContributorDataDeletion`, implemented in Directory; the links removed by IdentityAccess.
- **Export:** a contract `IContributionDataExport`, implemented in Directory; the endpoint passes the caller's own profiles.
- **Invariants:** PRV-07 complete, PRV-06 `active` for the default, PRV-10 and TEN-11 with deletion cases.
- **Migration:** none. **Sessions:** one.

**Deviations from the plan.**

1. **Order.** The plan put the Directory step right after `BeginAsync`, before anything of an organisation is deleted. Built: after `CompleteAsync`, the last step that can refuse (`sole-owner`, checked again under the lock). Otherwise a deletion refused at that second check would have withdrawn and purged the user's entries although the account stays — not reversible. The price: a 409 `conflict` (an entry held by another request) can come after the organisations that end were deleted; the account still signs in and the next request finishes, which is the failure model the deletion already has (ARCHITECTURE C163).
2. **Where the links go.** Not in `AccountDeletionService.CompleteAsync` but in the save of the account row (`UpdateSecurityStampAsync`), so a profile is detached exactly when its account is deleted, and a repeated attempt still finds the profiles.
3. **`release` in the content of a report** too, not only of a test result: its assessments name criteria of that release.
4. No `MapCases` case: the export maps contract records to answer records, no entity to a DTO.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | IdentityAccess owns both endpoints and depends on no module; Directory references `IdentityAccess.Contracts` already | Both contracts are declared in `IdentityAccess.Contracts/Accounts` and implemented by Directory, as `IOrganizationDataDeletion` is by Configurator and Workspace. No change of ARCHITECTURE §4.3 or `ModuleMap.cs` |
| F2 | Only IdentityAccess may read `UserContributorLink` (PRV-04) | Both contracts take profile ids; the Directory learns no user of a profile. The deletion also passes the user id — for the product requests, which name the account, not a profile |
| F3 | `EntryWithdrawal` does state, date, row lock and purge in one transaction per entry and answers `EntryBusy` instead of waiting | Reused as it is; `EntryBusy` becomes 409 `conflict` with `editorDisplayName: null`, the answer of the withdrawal endpoint. The client shows its general error text for it; no new problem type, no UX key |
| F4 | The Directory changes data only through entities and `SaveChanges` (CLAUDE §7) | The product requests are loaded and removed, not `ExecuteDelete`d |
| F5 | `ProductIdentityRequest.RequestedByUserId` is required; no foreign key leads from the administration log to a request | Deleting the requests needs no migration and breaks no log row (D3 (a)) |
| F6 | `ContributorProfile` has no method that changes it; its name is unique for ever | D2 (a) needs no code in the profile; the name of a detached profile stays taken |
| F7 | `ProjectDeletionService` makes the entries of an ending organisation forget their candidates before the Directory step runs | The entry of a last member's project ends withdrawn and without its candidate; nothing to add |
| F8 | SPEC §8.4 gave `content: { … }` no fields | Defined in SPEC v2.105 as agreed on the plan |
| F9 | No answer of the directory carries a consent record (PRV-08, PRV-09); SPEC §8.4 lists them in the export as the user's own statements | `ContributionDataExport` is the one read of `PublicationConsent` and of the consent fields of `ExperienceReport` that leaves the module; said in its remarks and in C236 |

## 2. Changes

**Contracts** (`src/ProcureAccess.Modules.IdentityAccess.Contracts/Accounts/`)

- `IContributorDataDeletion.WithdrawAndDeleteAsync(userId, contributorProfileIds)` → `false` while an entry is held by another request.
- `IContributionDataExport.GetOfProfilesAsync(contributorProfileIds)` with `ExportedContribution`, `ExportedContributionVersion`, `ExportedTestResultContent`, `ExportedPublishedEvidence`, `ExportedPublicationConsent`, `ExportedReportContent`, `ExportedReportConsent`; assessments reuse `ExportedAssessment`.

**Directory** (`src/ProcureAccess.Modules.Directory/Accounts/`, registered in `DirectoryModule`)

- `ContributorDataDeletion`: every entry of the profiles that is not withdrawn, in the order of its id, through `EntryWithdrawal`; then the account's product requests. Repeatable; no log line of its own.
- `ContributionDataExport`: entries with the shown product's name (merged → target), all versions with their children in one split query, the catalog names once, the criterion titles once per release that has assessments.
- `ProductPage.InCatalogOrder` is `internal` (was `private`), so both name app types the same way.

**IdentityAccess**

- `AccountDeletionEndpoints`: the Directory step after `CompleteAsync`, 409 `conflict`, the links removed in the save of the account.
- `AccountExportEndpoints`: `contributions` typed (`AccountExportContribution`, `AccountExportContributionVersion` with `object Content`, the two content records, evidence and consent records).
- Remarks of `UserContributorLink`, `ContributorProfileEndpoints`, `ProductIdentityRequestConfiguration` name what is built now.

**Tests** — `tests/ProcureAccess.Tests.Integration/IdentityAccess/AccountContributionsTests.cs`, six tests against PostgreSQL (TESTING V646 – V649):

| Test | Tags |
|---|---|
| `Delete_UserWithProfilesAReportAndATestResult_WithdrawsBothPurgesTheReportAndDetachesTheProfiles` (captured log, sentinels, the other user's content, product requests, administration log) | PRV-06, PRV-10 |
| `Delete_LastMemberWhoPublishedFromAProject_DeletesTheOrganisationAndWithdrawsTheEntry` | TEN-11, PRV-06 |
| `Delete_MemberWhoPublishedFromAProjectOfALivingOrganisation_WithdrawsTheEntryAndKeepsTheCandidate` | PRV-06 |
| `Delete_WhileAnotherRequestHoldsAnEntry_Returns409AndTheNextAttemptFinishes` | PRV-10 |
| `Export_UserWithContributions_ListsThemWithEveryVersionPurgedContentAsNullAndNothingOfOthers` | PRV-07, PRV-10 |
| `Export_ProjectEntryIsListedWithoutConsent_AndAUserWithoutProfileHasNoContributions` | PRV-07 |

**Documents:** `SPEC_v2.md` v2.105 (rows v2.105-1 – 5; R-AUTH-09, R-AUTH-10, §8.4, §8.13, §8.18, §13 O-4); `ARCHITECTURE_v148.md` (C236; §9.3 (3), §16.5 O-4; v146 deleted); `TESTING_v163.md` (V646 – V649; PRV-06, PRV-07, PRV-10, TEN-11, §10; v161 deleted); `docs/codebase/account-settings.md` §2.173 with `README.md` and `layout.md`; `TECHNICAL.md` (the administration log keeps the id of a deleted administrator); the headers of the Handoff and the Figma mapping name the new versions. `CLAUDE.md` unchanged: no rule across the codebase changes. `TECH_DEBT` gets its new version at the end of the sprint; for it: §5 „Account deletion and export, later steps“ is done except the ⚖️ part and step 7 (P1, P2).

## 3. Self-review (CLAUDE §6.7, §6.8)

The checklist (security, correctness, N+1 queries, edge cases, a11y) with `/engineering:code-review` on the diff. No accessibility part: the client is unchanged.

| # | Finding | Sorting |
|---|---|---|
| R1 | A deletion refused at the second `sole-owner` check would have withdrawn entries of an account that stays | **Fixed** before the first commit: the Directory step runs after `CompleteAsync` (deviation 1) |
| R2 | The export must never show a profile or an entry of another user | **Checked:** the endpoint passes only `OfCallerAsync(principal)`; the test holds another user's report, profile name and address as sentinels and every id of the user's own rows |
| R3 | A log line could name the user together with a profile or an entry (PRV-04) | **Checked:** the new classes log nothing; the test reads the captured log for both entries |
| R4 | Queries: one for the entries, one split query for all versions, one catalog read per release | No N+1; nothing to fix |
| R5 | A 409 `conflict` in the middle leaves the entries withdrawn that came before the held one, and the account stays | **Won't fix:** the user asked for the deletion and the next request finishes it; it is the failure model of every step of the deletion (C163). Said in SPEC §8.13 |
| R6 | Another session of the same user could publish between the Directory step and the save of the account; that entry would stay published under a detached profile | **Follow-up** (P3): a window of milliseconds that needs two sessions of the user; closing it needs a lock across two contexts, which ADR-014 has not. Step 7 gives the moderator the withdrawal |
| R7 | The export of a merged product's entry (name of the target) had no test | **Fixed:** the project-entry test publishes about a duplicate and expects the target's name |
| R8 | `object Content` loses the type in the OpenAPI description | **Won't fix:** the file is described in SPEC §8.4; two typed nullable properties would put a `null` branch into every version of the file |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | no changes |
| `dotnet test --solution ProcureAccess.sln` (unit, architecture, integration with Testcontainers) | 3 364 passed, 0 failed (before the merged-product case was added to one export test; the six tests of `AccountContributionsTests` run again afterwards: passed). `node scripts/check-api-notices.mjs`: 0 errors |
| `node scripts/check-invariants.mjs` | passed (PRV-06 `active` with its tests) |
| `node scripts/check-figma-links.mjs` | 26 checked, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors (no text changed) |
| `reuse lint-file` on the new files (the full `reuse lint` cannot run in a worktree; CI runs it) | compliant |
| Client (`ng test`, lint) | not run: no client file changed |
| **E2E** | **not run locally:** another session used the local E2E stack; left to CI. No E2E test was added or changed — `e2e/identity/account.spec.ts` deletes an account without contributions and is expected to stay green |

## 5. Open points

| # | Point | Where |
|---|---|---|
| P1 | ⚖️ **Legal review (O-4, ARCHITECTURE §16.2.1):** (a) whether a detached profile may keep its display name — it can be a person's name and stays taken for ever; (b) whether `Withdrawn` is enough for a project entry or a test result where the user asks for erasure; (c) the account id of an administrator in `directory."AdministrationLog"` after that account is deleted. Nothing built closes any of them: no row is hard-deleted | Legal review, before the public release; next to TD-62 in the next TECH_DEBT |
| P2 | **Step 7:** a detached profile's withdrawn entries can be read or changed by nobody but a later moderator; the moderation record, reports about an entry and counter-statements of a deleted account are that step's part of R-AUTH-10 | Step 7 |
| P3 | A publication of the same user from a second session during the deletion can leave one published entry under a detached profile (R6) | Step 7 (the moderator's withdrawal), or a check when the write paths are next touched |
| P4 | Product requests are not part of the export (D3 (a)); SPEC §8.4 has no section for them. If the legal review wants them, `IContributionDataExport` is the place | With P1 |
| P5 | An organisation loses the directory entry a colleague published when that colleague deletes the account; S34 then shows the candidate as not published, without saying why. No text exists for it | Owner, if users ask |
| P6 | S8-10b P5 („`profileDisplayName` is null when a profile was deleted“) does not arise: no profile is deleted | closed here |
| P7 | The sprint row of S8-24 and `TASK_PROMPTS.md` still say „project entries stay under the detached profile“; they are history of the plan and were left as written. D1 (a) is recorded here and in SPEC v2.105-1 | — |
