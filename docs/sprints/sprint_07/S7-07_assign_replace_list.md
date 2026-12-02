<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S7-07 — Assign or replace a project's list on S32

- **Sprint:** 07 · **Task:** S7-07 · **Issues:** #420
- **Requirements / invariants:** R-PRJ-04 (UI part, now met); WSP-02, API-03, SEC-10, A11Y-01, A11Y-09 stay active and gain cases; O-28 (ARCHITECTURE §16.5, SPEC §13) closed
- **Status:** done, in review (pull request open; E2E left to CI — another session used the local E2E stack)
- **Scope:** the dialog „Kriterienliste zuordnen / ersetzen“ and its two actions on S32; O-28 on the server with a test; specs, two journeys, the reflow case; documents. No EF migration, no new dependency, no new problem type.
- **Owner decisions:** **O-S7-3, 2026-11-30, all as recommended:** D1 (a) „Kriterienliste zuordnen“ as a button below the `noCriteria` notice, „Kriterienliste ersetzen“ as a text button below `copyNote`, in the place of the lock notice · D2 (a) the warning inside the same dialog, above the actions, the submit button reads „Ersetzen“ (one step) · D3 (a) keep „zuordnen“ (`projects.detail.noCriteria.cta`), add „Kriterienliste ersetzen“ · D4 (a) the new UX keys with the proposed wording (UX copy v49 U192, U193) · D5 (a) O-28: yes, assigning moves the project's last change.

## Plan (given before the code)

Starting point: the server part existed (S6-12a, the lock S6-18, `If-Match` S6-20a); the store had `assignCriteriaList(projectId, sourceId, etag)`; S31 had the select; the edit dialog showed the S37 pattern. Files: a new dialog under `features/workspace/dialogs/`, `project-detail.{html,ts,scss,spec.ts}`, `ProjectCriteriaListService` and `ProjectCriteriaListTests` for O-28, `e2e/workspace/projects.spec.ts`, `e2e/shell/reflow.spec.ts`, documents. No invariant flips. No EF migration. One session. The plan stopped for the owner because O-S7-3 was a placeholder in the task prompt and the UX copy had only `projects.detail.noCriteria.cta`; the Figma frame S32 (`2148:3877`) was looked at before building: it shows the locked state, with the lock notice below the facts — the place the replace action takes while the list is not locked.

## 1 Starting point

- `PUT /projects/{id}/criteria-configuration` needs `If-Match`, answers the project's new tag, 409 `locked-criteria-list` / `project-archived` / `conflict`, 400 at `sourceConfigurationId`. It counted a version of the project but did not move its last change (O-28).
- S32 (S6-14 D2 (a)) showed `noCriteria` without its button and `criteriaLocked`; no way to assign a list after creating the project.
- During the task S7-08 (#472) was merged into `main`; it wraps the assignment in the project's row lock. The branch was rebased onto it before the documents; the merge was clean, and S7-08's test that builds the service by hand gained the clock argument.

## 2 Changes

- **Server (O-28):** `ProjectCriteriaListService` takes `TimeProvider` and calls `project.MarkChanged(now)` next to `MarkEdited` once the copy is stored; the doc comments of the service and of `ProcurementProject.MarkChanged` say so. Test `AssignAndReplace_List_MoveTheProjectsLastChangeButARefusedOneDoesNot`.
- **Dialog** `features/workspace/dialogs/assign-criteria-list-dialog/` (`AssignCriteriaListDialog`): data `{ project, lists }`; assign or replace by `project.criteriaList`; required `mat-select` (first focus) with the hint; the attention notice `projects.criteria.replace.warning` above the actions and as `aria-describedby` of „Ersetzen“; `projects.criteria.noLists` with only „Abbrechen“; the error summary for a missing choice; spinner and `aria-disabled` while sending. Results: `{ kind: 'assigned', list }`; `{ kind: 'reload', announce? }` for 409 `locked-criteria-list` (`projects.detail.criteriaLocked`), 409 `project-archived` (`projects.archived.note`) and „Neue Fassung laden“ of S37 (no announcement). 409 `conflict` opens S37 with the chosen list as text, and the button stays blocked until the project is read again (`EditConflict`). 403 `email-unconfirmed` → confirmation notice with focus; `antiforgery` its text; anything else, also 400 at `sourceConfigurationId`, → `projects.criteria.error`.
- **S32:** the outlined „Kriterienliste zuordnen“ below `noCriteria`, the text button „Kriterienliste ersetzen“ in the `@else` of the lock notice, both for Editor and Owner of a project that is not archived (`canChange()`); `chooseList` reads the lists of the project's organisation with the loading bar before the dialog opens (so the first focus lands on the select; a failure shows `ERROR.GENERIC`), sorted by name as S31; afterwards S32 reads the project again (`reload`: `loadProjectView`, focus to the H1) and announces the result.
- **Texts:** UX copy v49 (U192, U193; v47 deleted), `de.json` through `check-i18n.mjs --write`.
- **Tests:** `assign-criteria-list-dialog.spec.ts` (11), `project-detail.spec.ts` (+8, two changed), the integration test above; E2E `projects.spec.ts` „… assigns a list to a project on S32 and replaces it“ and „… replacing is refused once a product was assessed …“ with the helper `assessFirstCriterionThroughApi` (`e2e/support/accounts.ts`), and the dialog in `reflow.spec.ts` with mocked answers.
- **Documents:** ARCHITECTURE v111 (C199, O-28 closed; v108 and v109 deleted — first written as v110 with C198, renumbered when S7-10 took them on `main`), SPEC v2.72 (v2.72-1, v2.72-2, §13 O-28; the status line said v2.70 since S7-08 and now names v2.72), TESTING v118 (V422 – V424; v116 deleted), Handoff 1.48 (row „S32 list dialog as built“), Figma mapping 1.37 (S32 row names the dialog, no frame), CODEBASE §2.0 and §2.123, §3 layout.

## 3 Self-review

Checklist of CLAUDE §6.7 (security, correctness, N+1, edge cases, a11y), sorted per §6.8:

| # | Finding | Sorting |
|---|---|---|
| R1 | The lock's 409 closes the dialog instead of showing the text in it: after the refusal the replace action is wrong on S32, so S32 reads the project again and shows `criteriaLocked` in its place and announces it. The issue's „shows the same text“ is met on S32 | Fix in the design, not a finding — recorded in C199 (3) |
| R2 | A double click on „Kriterienliste zuordnen“ while the lists are read would open two dialogs | Fixed: `choosingList` guard |
| R3 | After a successful assignment the button that opened the dialog is gone (no list → list), so MatDialog's focus return has no target; the focus goes to the H1 after the reload, as after S37 | Fix (built so) |
| R4 | Security: the select offers only what `GET /configurations?organizationId=` lists (no copies); the server checks the source again (400, one answer for unknown/foreign/copy, WSP-02); antiforgery and `If-Match` through the existing API service | No action |
| R5 | N+1: one list read per click; one project read after the dialog (four requests for the facts, as every S32 load — S6-14 open point 4) | No action |
| R6 | Two lists with the same name are indistinguishable in the select (S31 has the same) | Follow-up, open point 2 |
| R7 | O-28 moves `modifiedAt` also in the race S7-08 describes (the rename that waits answers 409); no new path | No action |
| R8 | Review (`/engineering:code-review`): leaving S32 while the lists are read would open the dialog over the next page | Fixed: a `DestroyRef` flag, with a spec case |

## 4 Checks

- Backend: `dotnet build -warnaserror` clean; `dotnet format --verify-no-changes` clean; integration tests of the Workspace namespace 173 passed, the full integration suite and the unit (946) and architecture (67) tests passed (Testcontainers).
- Client: `ng test` 109 files / 1180 tests passed after the rebase and the review fix; `npm run lint` clean; `npm run build:release` built.
- E2E: `npm run typecheck` and `npm run lint` clean; the journeys and the reflow case are **left to CI** — the local E2E stack belonged to another session (owner's instruction), so none of the new E2E cases has run yet.
- `node scripts/check-invariants.mjs` passed; `check-figma-links.mjs` 12 checked, 0 pending; `check-i18n.mjs` 0 errors (three more keys „computed at runtime“: the ternaries of title and submit button, and the announced key); `check-icons.mjs` 0 errors.
- REUSE: `lint-file` on the new files (the full lint reports false positives in a worktree; CI runs it on a normal checkout).
- Figma: the frame S32 was read before building; the built screen was **not** compared in a browser — no free local stack (the dev stack was not running, the E2E stack belonged to another session). The placement follows the frame's lock notice; the axe and reflow cases in CI check the rendering.

## 5 Open points

1. **Milestone M5 — done** (owner request after the review): #414, #429 and #453 were closed, and this PR closes #420, so M5 has no open item; the milestone on GitHub is closed after the merge. `ROADMAP_v8.md` (v6 deleted) marks M5 done and changes nothing else: its totals and forecast follow with the sprint-07 close-out (process step 14). `TECH_DEBT_v7.md` (v5 deleted, owner request) marks the rest of M5 resolved — #420 with O-28 (S7-07), #414 (S7-05), #429 with TD-91 (S7-06), #453 / TD-88 (S7-02) — and changes nothing else.
2. **Lists of the same name** (R6): S31 and this dialog show a saved list by name only; two lists with one name cannot be told apart. A UX copy question (e.g. the release or the date next to the name) for a later task.
3. **Visual comparison with a running app** was not possible in this session (see §4); worth a look at the dialog on staging or in the next local run.
