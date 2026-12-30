# S9-14 — Report an entry: the dialog S90

> **Sprint:** 09 · **Task:** S9-14 (2 points; M7.1) · **Issues:** none
> **Requirements / invariants:** R-MOD-01, R-MOD-02 (R-P1-01, report part); A11Y-01, A11Y-02, A11Y-08, A11Y-09, API-02, API-05 and SEC-10 gain cases, no invariant changes status; TESTING v175 (V705 – V708), SPEC v3.5, UX copy v70 (U274, U275), Handoff 1.72, Figma mapping 1.51; ARCHITECTURE unchanged (v153)
> **Status:** done by Claude Code (2026-12-30), plan approved by the owner with the decisions below. Pull request #631, merged by the owner on 2026-12-30 (b7585c79).
> **Scope:** exactly the row of S9-14: the action „Eintrag melden“ on S42 and on the experience-report cards of S41, the dialog S90 for an **entry**, and the report half of journey J6. „Stellungnahme melden“ comes with S9-17. **No endpoint, no EF migration, no new dependency**; one new UI string.
> **Owner decisions (2026-12-30, on the plan):** **D1 (a)** — the counter's text is a shared key, `common.counter` „{{current}} von {{max}} Zeichen“, built only in S90 for now. **D2 (a)** — the address is checked before the dialog opens: `auth.confirm.required` stands at the action and S90 stays closed; a 403 on sending shows the same notice in S90.

## 0. Deviations from the plan

| # | Deviation | Why |
|---|---|---|
| D1 | The way to S90 (sign-in, check of the address, opening) is the component `pa-report-action`, not a small service | The button, the notice below it and the focus belong together; S42 and the report card use the same element, S9-17 a third time |

## 1. Starting point

`main` at 76a14480 (S9-12 and S9-06 merged). The task had the local E2E stack in its wave.

| # | Finding | Consequence |
|---|---|---|
| F1 | SPEC R-MOD-02 and §7.2 ask for a counter from 1 800 characters; the UX copy had no text for one (S50 and S51 were built without it: S8-12 P2, S8-16a P3) | Asked: D1 |
| F2 | SPEC R-MOD-01 wants `auth.confirm.required` „instead of S90“, the Handoff row and the UX copy named it in S90's error notice | Asked: D2; SPEC v3.5-1, U275 |
| F3 | After S01 closes, the focus is on the page's H1, so Material's own restore would not lead back to the button | `restoreFocus` is the button's element |
| F4 | The server counts the description after trimming | The counter and the check count the trimmed text |

## 2. Changes

- **Client** `features/moderation/`: `models/report.ts`, `services/api/moderation-api.service.ts`, `components/report-action/`, `dialogs/report-dialog/`; S42 (`entry-detail`) and `pa-report-card` with S41 (`product-detail`) show the action. Details: `docs/codebase/moderation.md` §2.190.
- **Texts:** UX copy v70 with `common.counter`; the area `moderation` joined `AREAS` of `check-i18n.mjs`; `de.json` through `--write`.
- **E2E:** new `journeys/j6-moderation.spec.ts`; S90 in `reflow/directory.spec.ts`.
- **Documents:** those of the header; `TESTING_v173.md` and `ux_copy_procureaccess_v68.md` deleted (third-newest); `docs/codebase/` (`moderation.md` §2.190, `README.md`, `summary.md`, `layout.md`, `layout-client.md`). `CLAUDE.md` is left to S9-23. `TECHNICAL.md` unchanged: nothing to operate.
- **Figma:** S42 compared with its frames `2205:6` (1280 px) and `2206:237` (360 px): the text button without icon in a row of its own at the end of the entry, as drawn; the statements and „Stellungnahme schreiben“ of the frames come with S9-17. S90 has no frame; built after Handoff §5.3 and S36, looked at in 1280 px light, 360 px dark and 320 px light.

## 3. Self-review

Checklist of CLAUDE §6.7 on the diff of `CLIENT/`, `e2e/` and `scripts/`.

| # | Finding | Sorting |
|---|---|---|
| R1 | The reasons stood on lines of 40 px; Handoff §5.3 and CLAUDE §9 ask for 48 px | **Fixed**; the reflow spec measures them |
| R2 | Does S41, which reads again for a signed-in user, destroy the button that waits for the sign-in? | **Checked by hand, no defect:** signed out on S41 → S01 → S90 opens. J6 covers this way on S42 |
| R3 | A session that ends while S90 is open | **Checked by hand, no defect:** S01 opens above S90, which stays; the request is held for the sign-in as everywhere (SEC-07) |
| R4 | Radio groups of other screens may have 40 px lines too (Material's default) | **Not checked**, outside the row: P1 |
| R5 | Two clicks, the page left during the wait, the answer after the dialog is gone | Handled, with spec cases |
| R6 | Security and privacy: the texts are interpolated, never HTML; the description goes only into the request body, into no log and no storage; the page says nothing about earlier reports; the server decides every rule again | – |

Not checked: that each new test fails without the change.

## 4. Checks

| Check | Result |
|---|---|
| `npx ng test` | 1777 tests in 161 files passed |
| Client `npm run lint`, `npm run build:release` | clean; built |
| `e2e/`: `npm run typecheck`, `npm run lint` | clean |
| `check-invariants.mjs`, `check-figma-links.mjs`, `check-i18n.mjs`, `check-icons.mjs`, the scripts' self-tests | passed (220 self-tests) |
| `reuse lint-file` on the new files (the full `reuse lint` runs in CI) | compliant |
| `dotnet` build and tests | the API was built for the local stack; the .NET tests were not run locally, no .NET file changed. CI runs them |
| E2E, local (PostgreSQL 17 on tmpfs, Mailpit, the API of the branch in `E2E`, `ng serve`; no image build, the root disk had 1.4 GB free) | `journeys/j6-moderation.spec.ts` and `reflow/directory.spec.ts` on Chromium, Firefox and mobile Chrome: 15 passed. The whole suite on Chromium: 220 passed, 4 failed (`s10-step1`, `start-and-error-pages` twice, `projects`; screens this task does not touch): the page had not rendered in time, on the development server at a load of about 10. The three spec files again, each test twice: 44 passed. The cause was not looked into further. WebKit and mobile Safari run in CI only |
| CI on the pull request (#631) | run 52749386929 on 085241d7: stages 1 – 8 and CodeQL green, E2E + a11y on all five browser projects; the commit after it changes only this protocol |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | Radio groups of other screens (export dialog, settings, profile form …) keep Material's height; whether each line reaches the 48 px of CLAUDE §9 is not checked (R4) | One look at all of them, and one shared rule if they do not |
| P2 | S50 and S51 have no counter although their limits are long; the text exists now | Adopt `common.counter` when one of them is next changed (D1) |
| P3 | **An existing defect, found in the log of the E2E run:** „Abbrechen“ in „Zu welchem Projekt hinzufügen?“ (S41, S8-21b) closes with an empty string (`mat-dialog-close` without a value), and `product-detail.ts` only checks for `undefined`: a `TypeError` in the console, no visible effect. Checked afterwards: the same cause broke S32 after „Abbrechen“ in „Projekt bearbeiten“ (the shown project was lost until a reload) | **Done:** issue #634, fixed with #635 (merged 2026-12-30): „Abbrechen“ in the three dialogs closes without a result |
| P4 | The final wording of J6 in TESTING §7.3 | S9-17 (S9-11 §10 T12) |
