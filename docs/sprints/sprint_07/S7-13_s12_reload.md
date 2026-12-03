<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S7-13 — S12 reloads the criteria after a release change

- **Sprint:** 07 · **Task:** S7-13 · **Issues:** #454 (TD-89)
- **Requirements / invariants:** R-SAV-01 (behaviour on `release-mismatch`); CAT-09 and A11Y-01 stay green (no invariant flipped, no new TESTING version)
- **Status:** done, in review (pull request open; E2E left to CI — another session used the local E2E stack, so it was not started here)
- **Scope:** exactly the sprint row: S12 („Liste speichern“) offers „Kriterien neu laden“ after `release-mismatch`, like S13, with the key of O-S7-8, and runs S13's reload flow; unit tests and an E2E case; documents. Client only, no EF migration. Must be merged before a second release is activated anywhere (S7-30).
- **Owner decisions:** O-S7-8 (owner, 2026-12-03): new key `criteria.save.outdated.reload` with the wording of S13's button, „Kriterien neu laden“.

## Plan (written before the code; the run could not ask the owner)

- **Starting point:** `main` at efc7d957. S12 (`SaveListDialog`) shows `criteria.save.outdated` with a filled „Schließen“ only; S13 has offered „Kriterien neu laden“ since S6-27 (`ExportDialogResult { reload: true }` → `CriteriaListPage.reloadForActiveRelease()` → `withConfigurator().reloadCriteriaListForActiveRelease()`).
- **Files:** `save-list-dialog.{ts,html,spec.ts}`; `criteria-list.ts` (S11 handles the result of S12); a comment in `with-configurator.ts`; `de.json` through `check-i18n.mjs --write`; `e2e/configurator/s11-list.spec.ts`.
- **Behaviour:** as S13 for the draft: „Schließen“ (text) and „Kriterien neu laden“ (filled, takes the focus), which closes S12 with `{ reload: true }`; S11 runs the same reload — selection kept, per-criterion decisions dropped (as `criteria.save.outdated` says), H1 focused, legacy filter for `noRelease`. The success path keeps closing with the list's id. S12 only exists for the draft, so no „Schließen“-only branch as S13 has for a saved list.
- **Texts:** the key is not in UX copy v49; O-S7-8 decides key and wording, so UX copy v50 gets U194 (pattern of U161) and the key row in §5.6; v48 deleted (two newest kept).
- **Figma:** S12 has no frame (Handoff §5.3: S13's dialog rules); the outdated state uses S13's action layout as built in S6-27, which was compared with S13-E `2039:1944` then. No Figma call needed.
- **Invariants / migration / dependencies:** none flipped (CAT-09 is server-side and untouched; A11Y-01 gains an axe case in the unit test and in E2E); no EF migration; no new dependency or project. One session; no stop condition applies.
- **Tests:** unit — `save-list-dialog.spec.ts`: both buttons, focus and axe on the outdated state, „Schließen“ without a reload, the reload to the active release with the decisions dropped and the H1 focused, the legacy filter without a release. E2E (CI only) — an S12 case in `s11-list.spec.ts` as S13's.
- **Documents:** CODEBASE §2.129 (+ pointers in §2.0, the S5-20b paragraph and §2.88), ARCHITECTURE v116 C204 (after the merge of main: §2.130, v117 C205, see open point P4), UX copy v50 U194, Handoff 1.49 (S12 row), TECH_DEBT v7 (TD-89 marked done), version references in the SPEC and TESTING headers.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | S12 is opened from one place only, `CriteriaListPage.save()` for the draft of S11; a saved list is changed by `PUT` and never through S12 | No branch for a saved list; `{ reload: true }` always means the draft |
| F2 | S12 closes with the new list's id on success and S11 navigates to the saved list at once; `mat-dialog-close` closes with `''`, Esc with `undefined` | S11 reacts only to a result object (`typeof result === 'object'`, as for S13); `SaveListDialogResult = string \| { reload: true }` |
| F3 | `reloadForActiveRelease()` of S11 and `reloadCriteriaListForActiveRelease()` of the store are general (S6-27): nothing in them is specific to S13 | Reused unchanged; only their comments now name S12 too |
| F4 | UX copy v49 has `criteria.save.outdated` (U143) — „Bitte laden Sie die Kriterien neu. Ihre Auswahl … bleibt erhalten; Ihre Änderungen an einzelnen Kriterien müssen Sie erneut vornehmen.“ — but no action key | U194 in v50 with the decided key; the behaviour follows the text, as S13 follows `criteria.export.outdated` |
| F5 | `check-i18n.mjs --write` appends a new key at the end of its group (as it did for `criteria.export.outdated.reload`) | `de.json` as written by the script |

## 2. Changes

| File | Change |
|---|---|
| `CLIENT/…/features/configurator/dialogs/save-list-dialog/save-list-dialog.ts` | `SaveListDialogResult`; `open()` typed with it; outdated state focuses `#outdatedAction`; `reload()` closes with `{ reload: true }`; doc comment |
| `…/save-list-dialog/save-list-dialog.html` | Outdated actions: „Schließen“ (text, `mat-dialog-close`) and „Kriterien neu laden“ (filled) |
| `…/save-list-dialog/save-list-dialog.spec.ts` | The outdated case now expects both buttons, the focus on the reload and no axe violation; „Schließen“ reloads nothing; two new cases: the reload to the active release (T.1 → T.2, decisions dropped, selection kept, nothing saved, H1 focused) and the legacy filter when no release is active |
| `…/pages/criteria-list/criteria-list.ts` | `save()` subscribes to `afterClosed()` of S12 and runs `reloadForActiveRelease()` for a result object; class and method comments |
| `…/state/with-configurator.ts` | Comment of `reloadCriteriaListForActiveRelease()` names S12 |
| `CLIENT/…/public/i18n/de.json` | `criteria.save.outdated.reload` (by `check-i18n.mjs --write`) |
| `e2e/configurator/s11-list.spec.ts` | „S12 save dialog after a release change“: own confirmed account with an organisation, `POST /configurations` answered 400 `release-mismatch`, keyboard only, axe in both appearances, the options request without `release`, the H1 focused, „Liste speichern“ again |
| `docs/ux_copy_procureaccess_v50.md` (new; v48 deleted) | U194; key row in §5.6 |
| `docs/ARCHITECTURE_v117.md` (new) | C205 (written as v116 C204, renumbered with the merge of main, P4) |
| `docs/design_handoff_procureaccess_v1.md` | 1.49: S12 row; source line names UX copy v50 |
| `docs/CODEBASE_v1.md` | §2.130 (written as §2.129, renumbered, P4); pointers in §2.0, the S5-20b paragraph and §2.88 |
| `docs/TECH_DEBT_v7.md` | TD-89 / #454 marked resolved (§3, §5, §8, §9, the watch row) and the key struck from TD-79's owner list |
| `docs/SPEC_v2.md`, `docs/TESTING_v122.md` | Header references: ARCHITECTURE v117, UX copy v50 (SPEC also Handoff 1.49); no content change |

Not changed: the server, TESTING content (no invariant), Figma mapping (no S12 frame), `LEGACY_EXCEPTIONS`, `CLAUDE.md` (no rule changes), `TECHNICAL.md` (nothing for an operator).

## 3. Self-review (CLAUDE §6.7)

| # | Finding | Sorting | Reason |
|---|---|---|---|
| R1 | Would the reload tests notice a missing hand-over from S12 to S11? | Checked | With the subscription replaced by a no-op both new reload cases fail (2 of 13), so the tests guard the wiring |
| R2 | In the outdated state the name field is still in the form; Enter in it submits the form implicitly (a form with one text field), which sends the save again and gets `release-mismatch` again | **Won't fix** | Existing behaviour since S5-20b, harmless (same state, the focus stays in the field); the first focus after the failure is on „Kriterien neu laden“, not in the field |
| R3 | While the list reloads, MatDialog returns the focus to „Liste speichern“, which goes with the list for a moment | **Won't fix** | As S13 (S6-27 R3): short, the loading bar announces `common.loading`, and the focus ends on the H1 |
| R4 | `typeof result === 'object'` is true for `null` | **Won't fix** | No path closes S12 with `null` (as S6-27 R4) |
| R5 | `draftKept` („Sie sind angemeldet. Ihre Auswahl ist noch da …“) stays after the reload | Checked, correct | The selection is still there and can be saved; the notice goes when S11 is left or the list saved, as before |

Security and privacy: no new request, no storage, nothing in the address; the reload uses the existing catalog requests. No N+1 (client only). Accessibility: the new button is a real button in DOM order after „Schließen“, takes the focus where „Liste speichern“ was, axe in the unit test and in E2E (both appearances); below 600 px the actions stack in DOM order (existing `.pa-save-list__actions`).

## 4. Checks

| # | Check | Result |
|---|---|---|
| C1 | `npx ng test` (all client unit tests, Node 24) | 109 files, 1190 tests pass |
| C2 | `npm run lint` (client) | Green |
| C3 | `npm run build:release` | Green; initial total 751.4 kB |
| C4 | `npm run typecheck`, `npm run lint` in `e2e/` | Green |
| C5 | `node scripts/check-invariants.mjs`, `check-figma-links.mjs`, `check-i18n.mjs`, `check-icons.mjs` | Green |
| C6 | REUSE | `reuse lint-file` on the new files (this protocol, `ARCHITECTURE_v116.md` — now `ARCHITECTURE_v117.md` —, `ux_copy_procureaccess_v50.md`) instead of `reuse lint`, which scans build output in a worktree |
| C7 | E2E | Not run locally (another session used the E2E stack); the new case in `s11-list.spec.ts` runs in CI |
| C8 | .NET | Not run: no server file changed |

## 5. Open points

| # | Point | When |
|---|---|---|
| P1 | `figma_code_mapping_procureaccess_v1.md` still names UX copy v48 (deleted now) and older versions in its header; its next version | With the next mapping change |
| P2 | Enter in S12's name field in the outdated state sends the save again (R2) | Watch item; no change without a reason |
| P3 | A selection the new release excludes ends on S11's failure state, as after S13's reload (S6-27 P2) | When 2026.x is activated (S7-30) |
| P4 | **Merge of main (2026-12-03, after S7-20, PR #497).** S7-20 had taken ARCHITECTURE v116 / C204 (v115 deleted), CODEBASE §2.129 and TESTING v122 (v121 deleted). Conflicts: `ARCHITECTURE_v116.md` (both added), `CODEBASE_v1.md` (§2.0 sentence, §2.129), `SPEC_v2.md` (header line). Resolved with main's content kept: this task's change is now ARCHITECTURE **v117 / C205** (v116 and v117 in `docs/`), its CODEBASE section **§2.130** with every pointer; UX copy v50 / U194 and Handoff 1.49 were still free and stay. Header lines of SPEC (v2.73: ARCHITECTURE v117, TESTING v122, UX copy v50, Handoff 1.49) and TESTING v122 (ARCHITECTURE v117) name the current versions. After the merge `check-i18n`, `check-invariants`, `check-figma-links`, the client unit tests and lint and the `e2e/` typecheck pass. PR #496 (S7-16) also holds ARCHITECTURE v116 / C204 and CODEBASE §2.129; whichever of #495 and #496 merges second renumbers again | Done |
