# S8-21a — „Merken“ on the server: a directory product becomes a candidate

> **Sprint:** 08 · **Task:** S8-21, part a (of 3 points) · **Issues:** none
> **Requirements / invariants:** R-CAN-01 on the server; the server parts of R-CAN-02 (the link the name hint offers) and R-ENT-11; no invariant changes status — **TEN-05** gains the rows of adding a candidate from the directory and of linking one, **PUB-07** a merged product named by „Merken“; WSP-01 – WSP-04 stay green
> **Status:** done — pull request #557 merged (2026-12-14; opened 2026-12-10, `main` merged in and the documents renumbered on 2026-12-11)
> **Scope:** `POST /api/v1/projects/{id}/candidates { softwareProductId }` with name, vendor and website prefilled; `PATCH /api/v1/candidates/{id} { softwareProductId }` linking an unlinked candidate; the same product once per project (409 `candidate-duplicate`); `directoryProduct` on every candidate answer; the contract `IDirectoryProducts` of the Directory module. **Not in part a:** S32's dialog, S41's „Zu einem Projekt hinzufügen“, the hint on S33, UX copy v61, S35 skipping step 1 for a linked candidate, the E2E cases — S8-21b. **No EF migration**, no new package, project or project reference; one client line (`PROBLEM_TYPE_KEYS`), no UI string.
> **Owner decisions (2026-12-10, on the plan):** **1 (a)** split S8-21 into S8-21a (server) and S8-21b (S32, S41, S33, E2E); the S34 row „Verknüpft: … ansehen“ (`candidate.overview.directory.linked`) is a follow-up · **2 (a)** S32's „Aus dem Produktverzeichnis übernehmen“ is a dialog with the S13 rules: search field (`directory.search`), result list with name and vendor, one „„{{product}}“ übernehmen“ per result; success opens S34 of the new candidate with the focus on its H1 · **3 (a)** „once per project“ is checked in the service under the project's row lock, no unique index, no migration; Flow B's link stays as it is · **4 (a)** the nine UX keys accepted as proposed, for S8-21b: `candidate.form.name.match.link` „Mit „{{product}}“ verknüpfen“, `candidate.form.linked` „Verknüpft mit „{{product}}“ im Produktverzeichnis.“, `candidate.form.unlink` „Verknüpfung aufheben“ (only before saving), `projects.detail.fromDirectory.title` „Produkt aus dem Verzeichnis übernehmen“, `projects.detail.fromDirectory.add` „„{{product}}“ übernehmen“, `projects.detail.fromDirectory.error.title` „Das Produkt wurde nicht übernommen.“, `directory.product.addToProject.submit` „Hinzufügen“, `directory.product.addToProject.empty` „Ihre Organisation hat kein laufendes Projekt. Legen Sie unter „Projekte“ ein Projekt an.“, `directory.product.addToProject.error.title` „Das Produkt wurde nicht hinzugefügt.“, and the fallback `common.error.retry` „Bitte versuchen Sie es noch einmal.“ for other errors in both dialogs (if no such key exists)

## 0. Plan (written before the code)

- **Starting point:** `main` at 11ef875c (S8-16b merged). The UX copy already has `candidate.duplicate` „Dieses Produkt ist schon in diesem Projekt.“ (U76), so the 409 needs no new wording; `directory.product.addToProject` / `.title` / `.done`, `projects.detail.addProduct.fromDirectory` and `candidate.form.name.match` exist. The identity matches (S8-14a) and `CandidateProduct.LinkSoftwareProduct` (S8-10a) are built. The Handoff gives S41's chooser the S13 dialog rules; for S32 it says neither dialog nor page — asked (decision 2). No Figma frame for any of the three (Handoff §5.3).
- **Server:** a contract in `Directory.Contracts` for the product's facts; `softwareProductId` on adding and changing a candidate; 409 `candidate-duplicate`; `directoryProduct` on the answer; TEN-05 rows and integration tests.
- **Client and E2E:** S8-21b (decision 1).
- **Invariants:** none flips; TEN-05 rows, PUB-07 case; TESTING v158.
- **Migration:** none (decision 3).
- **Sessions:** two; this is the first.

**Deviations from the plan.** None in substance. Two details fixed while building: (1) what the body of `POST` names wins over the product's facts and `""` clears an optional field, so S33 can create a linked candidate with the user's own wording; (2) a link that names the product a candidate already has changes nothing (no new version), another product is 400 — a linked candidate keeps its product, also one linked by its first publication.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | SPEC R-CAN-01 asks for a new key for the 409; UX copy U76 already has `candidate.duplicate` | Used; the new problem type maps to it |
| F2 | Flow B links a candidate after the directory has committed (`CandidatePublicationService`, C221). A unique index on (project, product) could fail that save after the entry exists (500, a published entry without its link) | Asked: **decision 3 (a)**, the check in the service under the project's row lock |
| F3 | `CandidateBody` refused `softwareProductId` as an unknown member („comes with Merken“) | The member added to the body |
| F4 | The Workspace had no way to read a product's name, vendor and website; `ICandidateEntries` and `IPublicationGateway` answer other questions | New `IDirectoryProducts` in `Directory.Contracts`; Workspace → Directory.Contracts is listed in ARCHITECTURE §4.3, so `ModuleMap` is unchanged |
| F5 | `ProductIdentityResolver.ResolveAsync` follows merges to the target (S7-23) | The contract answers through it, so a merged product means its target (PUB-07) |
| F6 | S35 skips step 1 only for a published candidate (`publish-load.ts`); the server publishes a linked candidate to its product whatever the body says (R-PUB-03) | A candidate linked by „Merken“ would see a step 1 whose choice the server ignores: S8-21b (P2) |
| F7 | The S34 overview row `candidate.overview.directory.linked` („Verknüpft: … ansehen“, U173: „bis M6 immer“ „Nicht verknüpft“) needs the number of visible entries | Out of the row; follow-up (decision 1, P3) |
| F8 | The UX copy has no texts for the S32 dialog, the S41 chooser's action, empty and error states, and the S33 link action | Proposed nine keys; **decision 4 (a)**; written into the UX copy with S8-21b, where they are used |

## 2. Changes

**Directory**
- `Directory.Contracts/IDirectoryProducts.cs` (new): `IDirectoryProducts.FindAsync(softwareProductId)` → `DirectoryProduct(Id, Name, VendorName, WebsiteUrl)` or `null`. Facts only.
- `Identity/DirectoryProducts.cs` (new): the implementation through `ProductIdentityResolver.ResolveAsync`; registered scoped in `DirectoryModule`.

**Platform:** `ProblemTypes.CandidateDuplicate` = `candidate-duplicate` (409), in `All`.

**Workspace**
- `CandidateContracts.cs`: `CandidateBody.SoftwareProductId`; `CandidateResponse.DirectoryProduct` (`CandidateDirectoryProductResponse(Id, Name)`).
- `CandidateEndpoints.cs`: the name is optional when a product is named; an empty id is 400 at `softwareProductId`; the outcomes `UnknownProduct` and `AlreadyLinked` (400 at `softwareProductId`) and `DuplicateProduct` (409 `candidate-duplicate`); OpenAPI descriptions.
- `CandidateService.cs`: adding and changing with a product ask the directory first, then run as `ConcurrentChange.RunAsync(WorkspaceRowLock.InTransactionAsync(…))` — project row lock (after the candidate's when linking), the project, the archived check, `IsInProjectAsync`, then create-and-link or link. Without a product both run as before.

**Client:** `PROBLEM_TYPE_KEYS` maps `candidate-duplicate` to `candidate.duplicate` (CLAUDE §3, Errors).

**Answers**

| Case | `POST /projects/{id}/candidates` | `PATCH /candidates/{id}` |
|---|---|---|
| A product of the directory, not in the project | 201, prefilled, linked | 200, linked, facts kept, new ETag |
| The same product the candidate has | — | 200, nothing changes (same ETag) |
| A product another candidate of the project has (also through a merged duplicate) | 409 `candidate-duplicate` | 409 `candidate-duplicate` |
| Another product than the candidate's link | — | 400 at `softwareProductId` |
| Unknown or empty product id | 400 at `softwareProductId` | 400 at `softwareProductId` |
| A merged product | 201, its target linked | 200, its target linked |
| Archived project | 409 `project-archived` | 409 `project-archived` |
| Reader / non-member / anonymous | 403 / 404 / 401 | 403 / 404 / 401 |
| Stale `If-Match` | — | 409 `conflict` |

**Tests:** `Integration/Workspace/CandidateFromDirectoryTests.cs` (new, 13 cases, one tagged PUB-07; the lock case was run once without the lock and failed, as it must); `Tenancy/AuthorizationMatrixTests` rows `add-candidate-from-directory` and `link-candidate` (INV:TEN-05, 12 rows); `CandidateEndpointsTests.WithServiceAsync` passes the new constructor argument.

**Documents:** `TESTING_v161.md` (V638 – V641; v159 deleted), `ARCHITECTURE_v147.md` (C235; §4.3 rows of Workspace and Directory, §5.5 „Merken“, §7.2; v145 deleted), `SPEC_v2.md` v2.103 (§8.6 `candidate-duplicate`, new §8.32). *Renumbered on 2026-12-11 at the merge of `main`: S8-19, S8-22a and S8-22b had taken TESTING v158 – v160, ARCHITECTURE v145 – v146, SPEC v2.100 – v2.102 (§8.29 – §8.31) and codebase §2.168 – §2.170 first; this task first wrote them as TESTING v158 (V620 – V623), ARCHITECTURE v145 (C233), SPEC v2.100 (§8.29) and §2.168* *(this note corrected by S8-21b on 2026-12-14: the renumbering had also replaced its own old numbers)*, `SPRINT_08.md` (row and dependency of S8-21), `TASK_PROMPTS.md` (the split noted at S8-21), `docs/codebase/` (§2.171 in `workspace-candidates.md`, `README.md` row and summary, `layout.md`). Unchanged: `CLAUDE.md` (no rule across the codebase), `TECHNICAL.md` (nothing an operator must know), the Handoff and the Figma mapping (no screen in part a — decision 2 goes into the Handoff's „as built“ row with S8-21b), the UX copy (decision 4 with S8-21b), `LEGACY_EXCEPTIONS` (no lint exception touched).

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security: roles, gate, antiforgery | The two endpoints keep their role check (Editor) before the validation, the confirmed-address policy and antiforgery; TEN-05 rows for both bodies. The product id is a GUID parameter; no raw SQL beyond the existing `WorkspaceRowLock` |
| Tenancy | The project and the candidate are read through the organisation filter before any lock; the duplicate check reads only candidates of the locked project. A product of the directory is public, so naming any product id reveals nothing |
| Privacy | `directoryProduct` holds id and name of a public identity; nothing of the workspace reaches the directory (no write there). No log line |
| No verdict (SIG) | The contract carries facts only — no entry, no count |
| Concurrency | Lock order candidate → project, as Flow B and the assessments (C197); two adds of one product serialise on the project row (V639). A link counts a version, so a stale S33 form meets 409 `conflict` |
| N+1 queries | One directory read per candidate answer (a single resource), none on the project's list |
| Edge cases | Merged product (target linked; duplicate through the merged id), empty and unknown ids, same product again, another product, archived project, other project, stale tag |
| Accessibility | No screen in part a |
| `/engineering:code-review` on the diff | No correctness or security bug that affects behaviour today. Sorting below |

**Sorting of the review findings.**

| # | Finding | Sorting |
|---|---|---|
| R1 | A candidate linked to a product **before** that product is merged keeps the old id; adding the target later is not seen as a duplicate, and linking that candidate to the target answers 400 | **Follow-up issue #562**: S8-22b (PR #560, merged) built the merge while „Merken“ had no server code (its F4), so the Workspace's links do not follow a merge yet (P1) |
| R2 | Flow B's link is not checked: a publication may link a second candidate of a project to a product the project has | **Won't fix here:** decision 3 (a); P4 |
| R3 | An unknown product is answered 400 before a stale `If-Match` is seen | **Won't fix:** the product is checked before the transaction on purpose (no directory read under the workspace lock); the client sends only products it has read |
| R4 | `ResponseOfAsync` asks the directory for every candidate answer | **Won't fix:** one keyed read per single-candidate answer; the project's list does not call it |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| Unit, architecture and integration tests (`dotnet test --solution`) | 3285 passed, 0 failed (unit, architecture and integration together; Testcontainers) |
| `CandidateFromDirectoryTests` alone | 13 passed; the lock case failed with the lock removed (then restored) |
| Client | one map entry in `problem-details.ts`; lint and unit tests left to CI (stage 1, 3): this worktree has no `node_modules` and the disk has 2.4 GB free |
| E2E | none in part a. E2E left to CI: another session uses the local E2E stack (owner's instruction) |
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs` | 25 checked, 1 not built yet, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors |
| `reuse lint-file` on the new files (container; full `reuse lint` in CI, the worktree's `.git` is a file) | compliant |
| Figma | no screen in part a |
| OPS-03 | no migration |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | Links made before a merge keep the merged product's id (R1) | Issue #562 (the merge of S8-22b exists since PR #560); options there: (a) let the merge re-point the Workspace's links through a contract, or (b) resolve stored links on read and in the duplicate check — recommended (b) |
| P2 | **S8-21b:** S32's dialog (decision 2), S41's „Zu einem Projekt hinzufügen“ with the chooser of the running projects of the active organisation, the hint on S33 through `…/identity-matches` with the link sent on save, UX copy v61 with the keys of decision 4, the Handoff's „as built“ rows, **S35 skipping step 1 for a candidate with `directoryProduct`** (F6), `reflow.spec.ts`, E2E: add from S41 and from S32, the second add refused | S8-21b |
| P3 | S34's row „Im Produktverzeichnis“ shows „Nicht verknüpft“ also for a linked candidate; `candidate.overview.directory.linked` needs the count of visible entries | Follow-up task after S8-21b (decision 1) |
| P4 | Flow B may link a second candidate of a project to a product the project has (R2, decision 3 (a)) | Keep; revisit if pilot users meet it. S35 could warn in step 1 later |
| P5 | TECH_DEBT §5 „Step 6 parts of the workspace“ names „Merken“ and „Aus dem Produktverzeichnis übernehmen“ | Mark the server part done with the next TECH_DEBT version (end of sprint); S8-14a P3 stands |
| P6 | **CI:** journey J3 (`e2e/journeys/j3-contribution.spec.ts:68`, S8-16b) failed with a strict-mode violation: right after „Erfahrungsbericht schreiben“, `main` held two H1 — S41's „Urlaubsplaner Beispiel“ and S01's still empty one. Seen on `main` itself (run 48423148354 of 11ef875c, webkit) and in both runs of this PR. Cause: the guard opens S01 in the `login` outlet, and the page below is hidden only on the next render; for that render both H1 are in `main`, and a strict-mode violation fails an `expect` at once, without a retry. This PR fixed it in the test (8d49d013, owner request „fix CI issue“, 2026-12-10); S8-22a fixed the same step on `main` in the meantime (77cc6694: the H1 found by its name), so the merge of `main` on 2026-12-11 takes `main`'s version, and this PR no longer changes `e2e/` | Done on `main`; CI decides |
