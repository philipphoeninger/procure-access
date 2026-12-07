# S8-10b — Flow B, server: the published state of a candidate

> **Sprint:** 08 · **Task:** S8-10, part b · **Issues:** none
> **Requirements / invariants:** R-PUB-07, R-PUB-09, R-CAN-09 (server); no invariant changes status — **WSP-04** gains the published entry of a removed candidate, PUB-15 the candidate view, PRV-03, PRV-04 and OPS-03 gain cases
> **Status:** done — pull request #534 open (2026-12-07)
> **Scope:** what S8-10a left (its protocol, §5 P1): the published state and the changed-since facts on the candidate and project answers, read from the directory through a contract; the stamp behind „changed since“ with **one EF migration (Workspace)**; the entry of a removed candidate forgets the candidate. No Directory migration, no new package, project or project reference, no UI string, no client change. No withdrawal (S8-11), no screen (S8-14, S8-15).
> **Owner decisions:** none new. The approach was part of the plan of S8-10a, accepted on 2026-12-07 („go on with your recommendations“): the state is read from the directory and not stored in the workspace; „changed“ is a stamp compared with `PublishedAt`; every member reads the profile's display name, the profile's id only its own user.

## 0. Plan (written before the code)

- **Starting point:** `main` at bdf32d4c (S8-10a, PR #533, and S8-25 merged).
- **Directory contract:** read the entries of given candidates; make entries forget removed candidates. Entities and `SaveChanges`, no raw SQL.
- **Workspace migration:** `CandidateProducts.StatementChangedAt`, existing rows from `ModifiedAt`.
- **Views:** `publication` on `GET /candidates/{id}` and the answers of its changes; a small `publication` on the candidate rows of `GET /projects/{id}`.
- **Removal:** of a candidate, and of an organisation's projects — the entry stays and forgets the candidate.
- **Invariants:** WSP-04, PUB-15, PRV-03, PRV-04, OPS-03 gain parts; none flips.
- **One session:** yes.

**Deviations from the plan:** none.

**Merge of main (2026-12-07, after S8-04).** S8-04 was merged first and had taken TESTING v141 (V525 – V527), ARCHITECTURE v134 (C222) and section 2.150. This task's documents were renumbered onto main's: `TESTING_v142.md` (V528 – V532), `ARCHITECTURE_v135.md` (C223), §2.151; SPEC v2.86 was free and stays. The first commit of the branch still names the old numbers.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | `CandidateProduct.ModifiedAt` moves with every change — also the private section, a private note, the website and the summary, none of which an entry holds; assessment rows that say nothing are deleted and take their stamp with them; an evidence has no stamp | A stamp of its own, `StatementChangedAt`, moved exactly where something an entry says changes |
| F2 | The architecture test lets only `PublicationRequest` and `PublishedEntry` have a member that names a candidate | `ICandidateEntries.FindAsync` answers a dictionary keyed by the id asked with; `CandidateEntry` has no such member |
| F3 | The candidate answers are built in `CandidateService`, which does not know the caller; „is this profile mine“ needs the caller | The endpoints add the published state (`CandidatePublicationReader`); the service hands over the stamp in a member that is never serialised |
| F4 | The interceptor of the directory already lets `SourceCandidateProductId` of a stored entry change (S7-22), and `PublishedEntry.ForgetSourceCandidate` exists without a caller | `ForgetAsync` is entities and one save; no change to the interceptor |
| F5 | `ProjectDeletionService` deletes an organisation's projects with `ExecuteDelete`; its candidates go by cascade, their entries would keep the ids | It reads the candidate ids first and tells the directory afterwards — the same rule as the removal of one candidate |
| F6 | UX copy: `projects.detail.row.publication` („Im Produktverzeichnis seit {{date}}“ with the link `projects.detail.lookup`), `candidate.published.status` („Veröffentlicht am {{date}}“), `candidate.published.otherProfile` and `candidate.remove.publishedNote` (both with `{{displayName}}`) | The answers carry what these texts need: both moments, the product id, the profile's display name, `ownProfile` |

## 2. Changes

**Directory**
- `Directory.Contracts/ICandidateEntries.cs`: `FindAsync`, `ForgetAsync`, `CandidateEntry`.
- `Publication/CandidateEntries`: the implementation; registered in `DirectoryModule`.

**Workspace**
- `CandidateProduct.StatementChangedAt`, moved by `ChangeFacts` (name or vendor), `ChangeTestStatus`, `AddEvidence`, `ChangeEvidence`, `RemoveEvidence` and the new `MarkAssessed` (`AssessmentService`).
- Migration `CandidateStatementStamp` (`internal`; existing rows = `ModifiedAt`).
- `Publication/CandidatePublicationReader`; `CandidatePublicationResponse`, `CandidatePublicationSummaryResponse`; `CandidateResponse.Publication`, `CandidateSummaryResponse.Publication`.
- `CandidateEndpoints`: `GET`, `PATCH` and `PUT …/test-status` add the published state. `ProjectService`: the candidate rows, one query for all.
- `CandidateService.RemoveAsync` and `ProjectDeletionService`: `ForgetAsync` after the removal.

**The answers**

| Answer | New member |
|---|---|
| `GET /candidates/{id}`, `PATCH /candidates/{id}`, `PUT /candidates/{id}/test-status` | `publication`: null, or `softwareProductId`, `entryId`, `firstPublishedAt`, `publishedAt`, `versionNumber`, `profileDisplayName`, `ownProfile`, `contributorProfileId` (only with `ownProfile`), `changedSince` |
| `GET /projects/{id}` → `candidates[]` | `publication`: null, or `softwareProductId`, `firstPublishedAt` |

**Tests:** `CandidatePublicationTests` (13 more cases), `WorkspaceMigrationTests` (1), `CandidateProductTests` (1); `CandidateEndpointsTests` builds `CandidateService` with the new parameter.

**Documents:** `TESTING_v142.md` (V528 – V532), `ARCHITECTURE_v135.md` (C223), `SPEC_v2.md` v2.86 (§8.20), `docs/codebase/` (§2.151 in `directory-domain.md`, `README.md`, `layout.md`), the Handoff's header. `CLAUDE.md` and `TECHNICAL.md` unchanged: no rule across the codebase, and the migration applies at the start like every other.

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security and tenancy | No new endpoint. The views read the candidate through the organisation filter first and ask the directory only for ids found that way; the directory answers nothing but what that candidate published |
| Privacy (PRV-03, PRV-04) | A member reads the profile's display name (public in the directory) and whether it is their own; the profile's id only its own user — tested for publisher, Editor and Reader with the exact member list. The project row holds nothing of the profile. After a removal the candidate's id is in no column of the `directory` schema. No log line added |
| No verdict (SIG) | The new members are ids, moments, a version number, a name and two booleans |
| Correctness: the stamp | Every method of the aggregate is in the unit test, with the repeats that must move nothing; nine kinds of change through the endpoints. Two limits by design: a change taken back still counts; a change of the project's list does not (P2) |
| Correctness: removal across two contexts | Workspace commits, then the directory forgets. A failure in between leaves an id that names no candidate; every use of the id starts from a candidate. The other order could leave a living candidate whose next publication creates a second entry (P3) |
| Correctness: removal against a publication in flight | The publication holds the candidate's row lock; the removal's `DELETE` waits for it, then the entry is told. After the removal no publication can start |
| N+1 queries | Candidate view: three more queries (the entry, the profile's name, the caller's link). Project view: one more for all candidates |
| Migration | `NOT NULL` with the backfill in the same migration; the test stores rows before it and finds none with the column's default. OPS-03's model test passes |
| Edge cases | Not published, published by the caller, by another member, read by a Reader, published again, withdrawn, removed, the organisation deleted, a profile that is gone (name null) |
| Accessibility | No client change |
| Review of the diff (CLAUDE §6.7 checklist) | No correctness or security bug found. Sorting below |

**Sorting of the review findings.**

| # | Finding | Sorting |
|---|---|---|
| R1 | A change that is taken back still reads as changed | **Won't fix:** the agreed stamp; the hint offers to publish again, which costs nothing. P2 |
| R2 | An entry restricted by a moderator reads as published; the link of S32 would lead to a 404 | **Follow-up:** no action sets that state before step 7. P4 |
| R3 | `IsOfCallerAsync` and the profile name are two queries where one could do | **Won't fix:** two contracts with two duties (PRV-04 keeps the user out of `IContributorProfiles`) |
| R4 | The failure between commit and forget has no test | **Won't fix:** it needs a fault injected between two contexts; the consequence is named. P3 |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| Unit tests | 1212 passed, 0 failed (after the merge of `main`) |
| Architecture tests | 84 passed |
| Integration tests (Testcontainers) | 1565 passed, 0 failed, 0 skipped (after the merge of `main`) |
| Client, `e2e/` | not touched |
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs`, `check-i18n.mjs` | green |
| `reuse lint-file` on the new files (container) | compliant |
| OPS-03 | the new migration applies; the model has no pending changes (`WorkspaceMigrationTests`) |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | **With this, the server part of S8-10 is complete.** For S8-14 and S8-15: `ownProfile: false` → `candidate.published.otherProfile` with `profileDisplayName`; `changedSince` → `candidate.published.changed`; `publishedAt` for `candidate.published.status`, `firstPublishedAt` for „Im Produktverzeichnis seit …“; read the candidate again after a publication | S8-14, S8-15 |
| P2 | `changedSince` does not see a change of the project's list (a criterion included or excluded after the publication changes what a republication would store); R-PUB-09 does not name it | Owner decision if the pilot shows it matters: move the stamp of every candidate of the project when its list changes |
| P3 | A failure between the Workspace's commit of a removal and the directory's forget leaves a candidate id on an entry that names nothing | Accept; if step 7 ever lists entries by their source, a clean-up query can null ids without a candidate |
| P4 | An entry in the state `Restricted` reads as published on the workspace views | Decide with the moderation states (step 7, MOD-01): a member of `publication` that says the entry is hidden |
| P5 | `profileDisplayName` is null when a profile was deleted; no text exists for that case | With the account deletion that detaches profiles (S8-24) |
| P6 | WSP-04's last clause — afterwards only the publishing profile can withdraw — waits for the withdrawal | S8-11 (TEN-10) |
| P7 | The open points P2 – P9 of S8-10a stand as written there | — |
