# S9-04 — Merged products on the write side

> **Sprint:** 09 · **Task:** S9-04 (1 point) · **Issues:** #562, #590 (TECH_DEBT_v8 §3.3 TD-125, §6 O-35; protocols S8-21a R1 and P1, S8-22b R6 and P2)
> **Requirements / invariants:** R-CAN-01, R-CAN-02, R-PUB-03, R-PUB-07, R-VEN-06, R-VEN-07, R-ADM-02; **PUB-07** stays `active` and gains the write side of a merge; PUB-15 gains two cases; DIR-03 and the merge folding of S8-22b (TESTING V634 – V637) untouched and green; TESTING v172 (V686 – V689), ARCHITECTURE v150 (C238), SPEC v3.2
> **Status:** done by Claude Code (2026-12-21), plan approved by the owner with the decisions below. Pull request open, not merged.
> **Scope:** exactly the row of S9-04: one contract method of the Directory, the two checks of „Merken“, the answers of Flows B and E and of S55's preview, their integration tests. **No EF migration (neither Directory nor Workspace)**, no new dependency or project, no client change, no UI string.
> **Owner decisions (2026-12-21, in the plan):** **O-S9-3** — (b) resolve on use: a candidate's stored link is resolved wherever it is used and never rewritten (closes O-35). **S9-04 2** — (a) „goes to the target“ means: the stored entry of a merged duplicate keeps its product (an identity field, guarded by the immutability interceptor since S7-22); the answers of a republication and the preview name the target, under which every read already shows the entry. **S9-04 3** — (a) a publication links only a candidate that has no link; it no longer rewrites an existing link to the target.

## 1. Starting point

`main` at ece43735 (S9-08 merged). **Another session held the local E2E stack during this task: no E2E run here; the E2E suite runs in CI** (owner's instruction). The task changes no screen and adds no E2E test.

| # | Finding | Consequence |
|---|---|---|
| F1 | `CandidateService.IsInProjectAsync` compared the raw `SoftwareProductId` of the project's candidates with the resolved product; `ChangeOnceAsync` compared the candidate's raw link the same way (#562) | Both resolve the stored ids before comparing |
| F2 | Reads were right already: `directoryProduct` through `IDirectoryProducts.FindAsync` (the resolver), the published state through `ICandidateEntries` (folded) | Tests assert them after a merge; no change |
| F3 | `IDirectoryProducts` could resolve one id per call, with a tracked read | New `TargetsOfAsync(ids)`: one query, nothing tracked |
| F4 | A republication (Flow B `PublicationService`, Flow E `VendorPublicationService`) passes the entry's own product to the factory, whose `CheckRepublication` compares it with the entry; `PublishedEntry.SoftwareProductId` is one of `EntryIdentityFields`. Every read folds the entry into the target (S8-22b). Only the **answers** named the duplicate, and S55's preview built its `product` from it (#590) | Asked: decision S9-04 2. The answers and the preview resolve; the entry stays |
| F5 | Flow B's answer is what `CandidatePublicationService` handed to `LinkSoftwareProduct`, which overwrites a link — with F4 fixed, a republication would have rewritten the candidate's link to the target and counted a version | Asked: decision S9-04 3. Only an unlinked candidate is linked |
| F6 | The merge action stores no chain (`FollowMergeOf`, S8-22b 5 (a)); the reads fold in one step | `TargetsOfAsync` resolves in one step, as `MergedProducts` does |
| F7 | The prompt's line for O-S9-3 was a placeholder and SPRINT_09 said „decision open“ | Asked in the plan; taken as (b) on 2026-12-21 |

## 2. Changes

| File | Change |
|---|---|
| `src/ProcureAccess.Modules.Directory.Contracts/IDirectoryProducts.cs` | `TargetsOfAsync(softwareProductIds)`: the id each product id means now, by the id asked for; an unknown id is missing |
| `src/ProcureAccess.Modules.Directory/Identity/ProductIdentityResolver.cs`, `DirectoryProducts.cs` | `TargetsOfAsync`: one query without tracking (`MergedIntoId ?? Id`) |
| `src/ProcureAccess.Modules.Workspace/Candidates/CandidateService.cs` | `IsInProjectAsync` resolves the distinct linked ids of the project's other candidates together with the product to link, under the project's row lock. `ChangeOnceAsync`: a stored link that means the named product is „linked already“ (no change, no version, the stored id stays), one that means another product is still 400; the once-per-project check runs only when a link is set (`MeanTheSameProductAsync`) |
| `src/ProcureAccess.Modules.Workspace/Publication/CandidatePublicationService.cs` | Links the candidate after a publication only when it has no link |
| `src/ProcureAccess.Modules.Directory/Publication/PublicationService.cs` | `WorkspacePublicationResult.SoftwareProductId` is the product the directory shows the entry under (`MergedProducts.Fold`), also for a replay; the republication itself is unchanged |
| `src/ProcureAccess.Modules.Directory/VendorPublications/VendorPublicationService.cs` | The same for the answer of `SubmitAsync`; `PreviewAsync` names the resolved product in `ProductReference` for a republication |
| `src/ProcureAccess.Modules.Directory.Contracts/IPublicationGateway.cs` | Comment of `WorkspacePublicationResult.SoftwareProductId` |
| `tests/…/Integration/Infrastructure/ProductMerges.cs` (new) | Marks a stored product as merged into another, for tests about links and entries older than the merge |
| `tests/…/Integration/Workspace/CandidateFromDirectoryTests.cs` | Four tests (five cases), `INV:PUB-07`: adding the target or the duplicate → 409; linking the linked candidate to the target → 200, same ETag, stored id kept; linking another candidate to the target → 409; the merge while the request waits for the project's row → 409 |
| `tests/…/Integration/Workspace/CandidatePublicationTests.cs` | Three tests, `INV:PUB-07` (one also `INV:PUB-15`): republication after a merge (same entry, version 2, answer and views name the target, stored entry and stored link unchanged, same ETag); the merge while the entry's row is held → 409, then version 2 at the target; first publication of a candidate linked before the merge |
| `tests/…/Integration/PublishedDirectory/VendorPublicationTests.cs`, `VendorPublicationPreviewTests.cs` | Flow E: the same two republication cases (with the replay), and the preview of a republication names the target and is the card the target's page shows afterwards |
| `docs/TESTING_v172.md` (new; `TESTING_v170.md` deleted) | V686 – V689; §4 PUB-07 |
| `docs/ARCHITECTURE_v150.md` (new; `ARCHITECTURE_v148.md` deleted) | C238; §5.5 „As built (v150)“; §16.5 O-35 closed |
| `docs/SPEC_v3.md` | v3.2: §8.19, §8.26, §8.32; §13 O-35 closed |
| `docs/codebase/workspace-directory.md` §2.186, `README.md` §3, `summary.md`, `layout.md` | The state as built |
| `docs/sprints/sprint_09/SPRINT_09.md` | O-S9-3 taken; the dependency row of S9-04 |

## 3. Self-review

Checklist of CLAUDE §6.7 with the `engineering:code-review` skill on the diff of `src/` and `tests/`. No correctness or security finding.

| # | Finding | Sorting |
|---|---|---|
| R1 | A `PATCH` that names the product a candidate is linked to already no longer runs the once-per-project check (before: 409 when another candidate of the project had the same product). That state exists only when a merge made two candidates one product (P1); with the check, neither of them could then be saved with the link in the body | **Intended**, part of the fix; recorded in C238 (5) |
| R2 | `TargetsOfAsync` resolves one step, the single-id `ResolveAsync` follows a chain. The merge action stores no chain, and every read folds in one step | **Won't fix**: the same rule as `MergedProducts`; a second way to follow chains would be a mechanism the fix does not need |
| R3 | The check reads the directory in its own connection, outside the Workspace's transaction: a merge that commits after the check and before the commit is not seen | **Won't fix**: the result is the state of P1, which a merge can produce at any time anyway; no row lock spans the two contexts (ADR-014) |
| R4 | `PreviewAsync` resolves through `ResolveAsync`, which tracks the products it reads | **Won't fix**: the new-entry branch does the same since S8-17b; a preview never saves |
| R5 | Tenancy and privacy: `TargetsOfAsync` answers ids of products, which are global and public; no raw SQL, no `IgnoreQueryFilters`, no new answer field (`DirectoryReadContractTests` green), nothing logged | – |

Every new case fails without the change (checked by taking the change of the four services out: eleven failures, all the new ones).

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet test --solution ProcureAccess.sln` (unit, architecture, integration on PostgreSQL 17) | 3399 passed, 0 failed |
| `node scripts/check-invariants.mjs`, `check-figma-links.mjs`, `check-i18n.mjs`, `check-icons.mjs` | passed |
| `reuse lint-file` on the four new files (Docker; a worktree cannot run the full `reuse lint`, CI does) | compliant |
| Client (`ng test`, lint) | not run: no client file changed |
| E2E (Playwright, axe) | **not run locally** — another session held the E2E stack; left to CI |
| CI on the pull request (#612) | run on 1d02b518: stages 1 – 8 and CodeQL green, E2E + a11y on all five browser projects; the commit after it changes only this protocol (the issue number of P1 and this row) |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | A merge can leave a project with two candidates that mean one product: A linked to the duplicate and B linked to the target, both before the merge. Both stay usable, each publishes its own entry, both name the target; nothing tells the user | **#618** (tech-debt, no milestone; decide after the pilot shows whether merges meet such projects): a note on S32, or nothing. Not a defect of this task |
| P2 | The headers of `design_handoff_procureaccess_v1.md` and `figma_code_mapping_procureaccess_v1.md` still name `ARCHITECTURE_v149.md`; TESTING's inputs still name `SPEC_v2.md` | The next task that writes a version of those documents, or S9-23 |
| P3 | TECH_DEBT_v8 lists #562 and TD-125 as open; a new TECH_DEBT version comes after the sprint | S9-23 closes both rows |
| P4 | A merge cannot be undone (S8-22b P4). With resolve on use, an undo by hand (`TECHNICAL.md` §5.3) needs no repair of candidate links or entries: nothing was rewritten | Note only |
