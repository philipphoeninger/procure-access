# S8-21b — „Merken“ on the client: S32's dialog, S41's chooser, the name hint on S33

> **Sprint:** 08 · **Task:** S8-21, part b · **Issues:** none (issue #562, links made before a merge, is named, not closed)
> **Requirements / invariants:** R-CAN-01, R-ENT-11 and the hint of R-CAN-02 on the client; R-PUB-03 (S35 skips step 1 for a linked candidate); no invariant changes status — WSP-01 – WSP-04, SIG-01, SEC-10, TEN-01, A11Y-01, A11Y-08 stay green
> **Status:** done — pull request #564 open (2026-12-14)
> **Scope:** S32's menu item „Aus dem Produktverzeichnis übernehmen“ with its dialog; „Zu einem Projekt hinzufügen“ on S41 with the chooser of the running projects; the name hint on S33 that links a candidate on saving; S35 without step 1 for a linked candidate; UX copy v62 with the ten keys of decision 4 (a); the E2E journey, the reflow of both dialogs and the component tests. **No server change**, no EF migration, no package, no project.
> **Owner decisions:** of S8-21 (2026-12-10, protocol S8-21a): **2 (a)** S32's search is a dialog with the S13 rules · **4 (a)** the nine keys and `common.error.retry`. Of S8-21b (2026-12-14, on the plan): **1 (a)** the hint offers every match of the resolver, each with its name, vendor and „Mit „…“ verknüpfen“ · **2 (a)** S33 asks when the name or the vendor field is left with a changed name of at least 3 characters, and once when the edit form of an unlinked candidate opens; the hint is announced · **3 (a)** S32's dialog pages with the paginator of S40 · **4 (a)** one session, S33 last (a split-off S8-21c only if the session ran out — it did not)

## 0. Plan (written before the code)

- **Starting point:** `main` at 52aaf55a (S8-21a merged). The server answers `directoryProduct` on every candidate and `PATCH` saves the fields and a link together (§8.32); the client model had no `directoryProduct`, S35 skipped step 1 only for a published candidate (S8-21a F6). UX copy v61 was taken by S8-19, so this task writes v62.
- **Files:** model and S35; S32 with a new dialog `FromDirectoryDialog`; S41 with a new dialog `AddToProjectDialog`; S33's hint; UX copy v62 and `de.json`; Handoff, Figma mapping, SPEC, TESTING, `docs/codebase/`.
- **Invariants:** none flips. **Migration:** none. **E2E:** left to CI (another session uses the local E2E stack — owner's instruction).
- **Sessions:** one (decision 4 (a)).

**Deviations from the plan.** None in substance. Two details: (1) a project archived while S32's dialog is open closes the dialog, reads S32 again and announces `projects.archived.note` (as S32's list dialog does), while S41's chooser shows that note in its error notice — S41 has no project to read again; (2) the hint stands below „Anbieter“, not below the name, so the next Tab after leaving the name or the vendor reaches it.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | UX copy v61 is S8-19's; the plan of S8-21a named v61 | v62; v60 deleted |
| F2 | `projects.detail.addProduct.fromDirectory`, `candidate.form.name.match` and `directory.product.addToProject` / `.title` / `.done` were in the UX copy and `de.json` already; U181 hid the menu item | Shown now (U241); no wording changed |
| F3 | The dialogs need an empty result and a result count; the UX copy has `directory.results` with `.one` / `.zero` („Kein Produkt gefunden.“) — `directory.empty` names filters and „Produkt vorschlagen“, which the dialog has not | `directory.results` in the dialog (U245); no new key |
| F4 | `CandidatesApiService.create` / `change` let the error interceptor show `candidate-duplicate` as a snackbar | S33 handles it (`SAVE_CANDIDATE_FORM_PROBLEMS`) and shows it in its error summary; the dialogs post with `CALLER_SHOWS_FAILURES` |
| F5 | S41 already reads the organisation's projects for its compare select, but only while the select shows | The chooser reads them again on the click, so it never offers a project from another organisation or an old state |
| F6 | `workspace/candidates.spec.ts`, J2 and `reflow.spec.ts` find „Neu erfassen“ as the only or first item of S32's menu | The first two changed; reflow finds it by name and is unchanged |
| F7 | No Figma frame for S32's dialog, S41's chooser or the hint (Handoff §5.3) | Built from the S13 rules and the Handoff; layout at 320 px checked by `reflow.spec.ts` (CI) |

## 2. Changes

**Model, API, S35**
- `models/candidates.ts`: `Candidate.directoryProduct` (`CandidateDirectoryProduct`), `CandidateRequest.softwareProductId?`, `CandidateFromDirectoryRequest`; the fixture gets `directoryProduct: null`.
- `candidates-api.service.ts`: `addFromDirectory(projectId, softwareProductId)` (`CALLER_SHOWS_FAILURES`); `create` / `change` with `SAVE_CANDIDATE_FORM_PROBLEMS`.
- `services/add-from-directory.ts` (new): the kinds of a refused „Merken“ and the text of the error notice, shared by both dialogs.
- `publish-load.ts`: `choosesProduct` is false for a candidate with `directoryProduct` — S35 opens at step 2, the request names no `productIdentity`.

**S32** — the menu item `.fromDirectory` first, then `.new`; `dialogs/from-directory-dialog/` (new): the search field as S40's (300 ms, Enter at once, a newer search cancels an older one, a failed one keeps the results), `directory.results` shown and announced, the results with name, vendor and „„…“ übernehmen“, the paginator from 21 results, spinner and `aria-disabled` while sending, the error notice (`candidate.duplicate`, `errors.antiforgery`, `common.error.retry`), `pa-confirm-required-notice` for an unconfirmed address. Success opens S34 of the new candidate.

**S41** — „Zu einem Projekt hinzufügen“ after the copy button for an Editor or Owner of the active organisation; `directory/dialogs/add-to-project-dialog/` (new): a radio group of the running projects named by the title, no preselection, the first option focused; the missing choice above the group; the empty state; the error notice (also `projects.archived.note`) with the choice kept; after adding the focus returns to the button and `directory.product.addToProject.done` is announced.

**S33** — the hint below „Anbieter“ with every match (decision 1 (a)), asked on leaving name or vendor and once for an unlinked candidate (decision 2 (a)), announced; „Mit „…“ verknüpfen“ → `candidate.form.linked` and „Verknüpfung aufheben“ (focused; only before saving); `softwareProductId` with „Speichern“; a linked candidate shows only `candidate.form.linked`; `candidate.duplicate` in the error summary.

**Texts:** UX copy v62 (U241 – U246): `projects.detail.fromDirectory.title`, `.add`, `.error.title`; `directory.product.addToProject.submit`, `.empty`, `.error.title`; `candidate.form.name.match.link`, `candidate.form.linked`, `candidate.form.unlink`; `common.error.retry`. `de.json` through `check-i18n.mjs --write`.

**Tests:** `from-directory-dialog.spec.ts` (13), `add-to-project-dialog.spec.ts` (9), `project-detail.spec.ts` (menu test changed, 3 new), `product-detail.spec.ts` (6 new), `candidate-form.spec.ts` (10 new), `publish.spec.ts` (1 new), `candidates-api.service.spec.ts` (1 new, 2 changed), `directory-api.service.spec.ts` (1 new: the background flag). E2E: `e2e/workspace/merken.spec.ts` (new), `reflow.spec.ts` (both dialogs at 320 px; every „Merken“ answered 409 by the test, the search answered by the test, so the seeded organisation stays unchanged), `workspace/candidates.spec.ts` and J2 (the new first menu item).

**Documents:** UX copy v62 (v60 deleted), `TESTING_v162.md` (V642 – V645; v160 deleted), `SPEC_v2.md` v2.104 (rows v2.104-1 – 4; §8.32's sentence on S35), Handoff 1.65 (row „Merken as built“; the rows of S32, S41, S33, S35), Figma mapping 1.46 (both dialogs named, no frame), `docs/codebase/` (§2.172 in `workspace-candidates.md`, `README.md` rows and summary, `layout.md`). The S8-21a protocol: status merged, and its renumbering note corrected — the renumbering script of 2026-12-11 had replaced the old numbers inside the note too, so it read „SPEC v2.103 – v2.102 (§8.32 – §8.31)“; and P1's two options named (a) and (b). Unchanged: ARCHITECTURE (no module, contract or client structure changes: the dialogs follow `features/<name>/dialogs`, and S41 already used workspace services), `CLAUDE.md`, `TECHNICAL.md`, `LEGACY_EXCEPTIONS`, `SPRINT_08.md` (the row was split by S8-21a).

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security | No new endpoint; the server checks role, tenancy, antiforgery and the confirmed address (S8-21a, TEN-05). The chooser offers only projects the server listed for the active organisation; a forged id would meet 404 |
| Tenancy | S41 reads the projects of the active organisation at the click and drops the answer if the organisation changed meanwhile |
| Privacy | Nothing of the workspace reaches the directory; the dialogs send only ids |
| No verdict (SIG) | The search results show name and vendor only — no entry count (SIG-01; a test asserts it) |
| A11y | Both dialogs: named by their H2, first focus on the field or the first option, live error notices, spinner and `aria-disabled` while sending, labels that name the product and wrap. S33: the hint where the next Tab reaches it and announced, the focus moved on link and unlink. Axe in component tests and in E2E in both appearances |
| N+1 / requests | One search per pause or Enter (cancelled when superseded); one projects read per chooser; at most one matches read per changed name and vendor (30 per minute per user on the server) |
| Edge cases | Empty search, no result, more than 20, failed search, duplicate, archived meanwhile, unconfirmed address, antiforgery, no running project, missing choice, linked candidate, unlink before saving, a failed matches read |

**Sorting of the review findings** (independent review of the client diff, 2026-12-14).

| # | Finding | Sorting |
|---|---|---|
| R1 | S33's matches request carried no context flag: a 5xx answer made the error interceptor open S80 over the form when a field was left — everything typed lost | **Fixed:** `identityMatches(name, vendor, background)` sets `BACKGROUND_REQUEST`; S33 asks with it, so a failure shows nothing. S35 keeps the interceptor's states (it asks while the page loads) |
| R2 | After a change of the name while linked, „Verknüpfung aufheben“ showed the matches of the old name | **Fixed:** unlinking asks again for the name as it is, then focuses the first match (or the name field without one) |
| R3 | A „Verknüpfen“ of the old hint may be replaced by the answer for a new name between press and release | **Won't fix:** rare; the user sees the new list and clicks again |
| R4 | `merken.spec.ts` finds „Beispiel Office“ by its vendor line; another product of „Beispiel GmbH“ could rank first | **Won't fix:** the search „Beispiel Office“ finds three products (`OFFICE_SEARCH`), only one of „Beispiel GmbH“; the button is found by the product's name inside that item |
| R5 | `AddToProjectDialog` keeps `confirmationRequired` after a later success | **Won't fix:** the dialog closes on success |

## 4. Checks

| Check | Result |
|---|---|
| Client unit and component tests (`npx ng test`) | 149 files, 1634 tests passed (after the review fixes) |
| `npm run lint` (client) | all files pass |
| `npx tsc -p tsconfig.app.json --noEmit`, `npm run build:release` | no errors; the release bundle builds |
| E2E `npm run typecheck` and `npm run lint` | pass |
| E2E run | **not run locally:** another session uses the local E2E stack (owner's instruction); CI decides |
| `dotnet` build and tests | not run: no server file changed |
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs` | 26 checked, 0 not built yet, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors (1050 client keys) |
| `node scripts/check-icons.mjs` | 0 errors (no new icon) |
| `reuse lint-file` on the new files (container; full `reuse lint` in CI) | compliant |
| Figma | no frame for any of the three (Handoff §5.3); no browser comparison |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | S34's row „Im Produktverzeichnis“ still says „Nicht verknüpft“ for a linked candidate (`candidate.overview.directory.linked` needs the count of visible entries; S8-21a P3) | Follow-up task (decision S8-21 1 (a)) |
| P2 | Links made before a merge keep the duplicate's id (issue #562) | Issue #562 |
| P3 | Flow B may link a second candidate of a project to a product the project has (S8-21a P4) | Keep; S35 step 1 could warn later |
| P4 | TECH_DEBT §5 „Step 6 parts of the workspace“ names „Merken“ and „Aus dem Produktverzeichnis übernehmen“ | Mark both done with the next TECH_DEBT version (end of sprint) |
