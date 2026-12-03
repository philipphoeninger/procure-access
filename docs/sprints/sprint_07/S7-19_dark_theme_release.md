# S7-19 — Dark theme release

> **Sprint:** 07 · **Task:** S7-19 (3 points, gated on O-S5) · **Issues:** #240 (TECH_DEBT_v7 TD-34)
> **Requirements / invariants:** R-SET-03 released (SPEC §7.5, v2.75-1); **A11Y-08** complete for the release (stays `active`), A11Y-01 gains the axe runs of the reflow list; no invariant changes status
> **Status:** done — pull request #501 open (2026-12-03); main merged in twice on 2026-12-03 (§6: renumbered to ARCHITECTURE v121 / C209, TESTING v127 / V459 – V461, CODEBASE §2.135)
> **Scope:** exactly the row of S7-19: the dark values of the Figma variable modes pinned as tokens, what marked dark as „development“ removed, axe and the contrast checks in dark on every page of `reflow.spec.ts`. No EF migration, no new dependency or project, no endpoint, no problem type, no UI string, no Figma write.
> **Owner decisions:** **O-S7-13** (2026-12-03, asked at the start of this task): **(b)** the Dark mode of the M3 library's variables in the design file is the Figma dark mode — no screen frame is drawn in dark; the review is the contrast table below, axe in both appearances on every reflow page and the owner's look at the app, and the tester confirms it in the manual pass (A11Y-07). The owner confirmed the review. **(1) (b)** one axe run per test of `reflow.spec.ts`, on the state that adds most to what the other tests check. **(2)** a finding of axe at 320 px that is not about contrast is reported here and as a proposed issue; a central suppression with its reason only if it would otherwise block CI.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The design file `rPeSyK8NNe3d8AnUEXW9mt` has only one local variable collection (spacing). The colours `Schemes/…` are bound to the remote collection „M3“ of the Material 3 library, which has 32 modes, among them **Light** and **Dark**; the library is not listed under the file's available libraries, but every variable bound in the file can be read with its value in each mode | The dark values of all 21 Figma roles of Handoff §1.2 are readable through the Figma MCP connection (read on the pages „Komponenten“ and „Screens“); `background` takes the Surface value, as O-S4-23 did for light |
| F2 | No node on „Komponenten“ (15 frames) or „Screens“ (44 frames) has an explicit variable mode: no screen is drawn in dark | Owner decision O-S7-13 (b): the library's Dark mode counts as the Figma dark mode; nothing to compare frame by frame |
| F3 | `theme.scss` pinned only the light half (S4-29); the dark half of each pinned role came from a dark `mat.define-theme` of the generated palettes (`$_generated-dark`, `_light-only`) | 18 of the 22 dark values differ from Figma (table in §2) |
| F4 | „Development“ was not a switch in the code: dark was selectable on S60 and followed the system since S3-09 / S5-26. The marks were text only: the comment in `theme.scss`, SPEC §7.5 („Development may start with the generated dark palette“) and §13 O-S5, ARCHITECTURE O-21, Handoff §1.1 („Before release (H20)“) and §9 H1 / H20, TD-34 and #240 | Removed or marked done in each place (§2) |
| F5 | `reflow.spec.ts` had 35 tests with 76 reflow checkpoints and no axe run | O-S7-13 (1) (b): one axe run per test |

## 2. Changes

| File | Change | Why |
|---|---|---|
| `CLIENT/CLIENT.ProcureAccess/src/styles/theme.scss` | `$figma-light` → `$figma-colours` (role → light, dark); `_both-appearances` writes `light-dark(<light>, <dark>)` through `mat.theme-overrides`; `$_generated-dark`, `_light-only` and the „until O-S5“ comment removed | Row: pin the reviewed dark values (O-S7-13) |
| `docs/design_handoff_procureaccess_v1.md` | v1.50: §1.2 columns „Light“ and „Dark“ (22 rows), the note where both are pinned and tested, `outline-variant` light 1.6 : 1 / dark 2.0 : 1; §1.1 dark bullet „Released in v1.50“; §9 H1 done, H20 done | The test reads the Dark column; the release is recorded where the values live |
| `e2e/shell/appearance.spec.ts` | `handoffColours()` reads both columns; „uses the Figma values of Handoff §1.2 in both appearances“ replaces the light-only test; new „INV:A11Y-08 the colour pairs of Handoff §1.2 meet the contrast rules of SPEC §7.5 in both appearances“ (33 pairs, `CONTRAST_PAIRS`, WCAG formula on the resolved colours, every failing pair named with its ratio); the more-contrast test reads `.light` | Row: the contrast checks; report a failing pair instead of adjusting a value |
| `e2e/shell/reflow.spec.ts` | Describe tagged `INV:A11Y-01 INV:A11Y-08`; each of the 35 tests runs `expectNoAxeViolations` (both appearances) once, on the state in the table below | Row: axe in dark on every page of the reflow list; O-S7-13 (1) (b) |
| `docs/SPEC_v2.md` | v2.75: change row v2.75-1; §7.5 „Done“ note; §13 O-S5 decided; header versions | O-S7-13 |
| `docs/ARCHITECTURE_v121.md` (v119 deleted) | C209; §16.5 O-21 decided | Mirror of O-S5 |
| `docs/TESTING_v127.md` (v125 deleted) | V459 – V461; the A11Y-08 row names what v127 adds | CLAUDE §6.4 |
| `docs/TECH_DEBT_v7.md` | TD-34 / #240 marked done in §3, §6, §7, §9 and the status line (as S7-13 did for TD-89) | TD-34 resolved |
| `docs/sprints/sprint_07/SPRINT_07.md` | Row O-S7-13 | The owner's answers |
| `docs/CODEBASE_v1.md` | §2.0 entry, §2.12 pointers, new §2.135, §1 history entry; §3 unchanged (no new file) | CODEBASE rule |
| `CLAUDE.md` | §3 E2E: a rebuilt screen joins `reflow.spec.ts` **with one axe run** (S7-19) | A convention for every later screen |

**Values: compiled before → after, measured from `sass` output of `theme.scss` (the dark half of each `light-dark()` pair).** Light values are unchanged; roles §1.2 does not list keep their generated values in both appearances (the compiled CSS differs only in the 18 rows marked „changed“).

| Role | Dark before (generated) | Dark now (Figma) |  |
|---|---|---|---|
| `background`, `surface` | `#141317` | `#141218` | changed |
| `surface-container-lowest` | `#0F0E11` | `#0F0D13` | changed |
| `surface-container-low` | `#1C1B1F` | `#1D1B20` | changed |
| `surface-container` | `#211F23` | `#211F26` | changed |
| `surface-container-high` | `#2B292E` | `#2B2930` | changed |
| `surface-container-highest` | `#363438` | `#36343B` | changed |
| `on-surface` | `#E6E1E7` | `#E6E0E9` | changed |
| `on-surface-variant` | `#E6E0EB` | `#CAC4D0` | changed (TD-34: before almost `on-surface`) |
| `primary` | `#CFBCFF` | `#D0BCFF` | changed |
| `on-primary` | `#381E72` | `#381E72` | = |
| `primary-container` | `#4F378A` | `#4F378B` | changed |
| `on-primary-container` | `#E9DDFF` | `#EADDFF` | changed |
| `secondary` | `#CCC2DC` | `#CCC2DC` | = |
| `secondary-container` | `#4A4358` | `#4A4458` | changed |
| `on-secondary-container` | `#E8DEF9` | `#E8DEF8` | changed |
| `outline` | `#938F99` | `#938F99` | = |
| `outline-variant` | `#48454E` | `#49454F` | changed |
| `error` | `#FFB4AA` | `#F2B8B5` | changed |
| `error-container` | `#910809` | `#8C1D18` | changed |
| `on-error-container` | `#FFDAD5` | `#F9DEDC` | changed |
| `scrim` | `#000000` | `#000000` | = |

**Contrast review (WCAG 2.1 formula; the pairs of `CONTRAST_PAIRS`, which the E2E test checks on the resolved colours).** No pair fails, so no pair had to be reported.

| Foreground on background | Rule | Light | Dark before | Dark now |
|---|---|---|---|---|
| `on-surface` on `background` / `surface` | text 4.5 | 16.23 | 14.35 | 14.35 |
| `on-surface` on `surface-container-lowest` | text 4.5 | 17.07 | 14.93 | 14.90 |
| `on-surface` on `surface-container-low` | text 4.5 | 15.48 | 13.29 | 13.17 |
| `on-surface` on `surface-container` (header) | text 4.5 | 14.85 | 12.68 | 12.57 |
| `on-surface` on `surface-container-high` (dialog, action bar, info notice) | text 4.5 | 13.94 | 11.16 | 11.08 |
| `on-surface` on `surface-container-highest` (stepper marker, priority „Hinweis“) | text 4.5 | 13.17 | 9.55 | 9.47 |
| `on-surface` on `secondary-container` | text 4.5 | 13.20 | – | 7.17 |
| `on-surface-variant` on `surface` | text 4.5 | 8.88 | 14.29 | 10.91 |
| `on-surface-variant` on `surface-container-lowest` (cards) | text 4.5 | 9.34 | 14.87 | 11.33 |
| `on-surface-variant` on `surface-container-low` | text 4.5 | 8.47 | 13.24 | 10.02 |
| `on-surface-variant` on `surface-container` | text 4.5 | 8.13 | 12.63 | 9.56 |
| `on-surface-variant` on `surface-container-high` | text 4.5 | 7.63 | 11.12 | 8.42 |
| `on-surface-variant` on `surface-container-highest` | text 4.5 | 7.21 | – | 7.20 |
| `primary` on `surface` (links, text buttons) | text 4.5 | 6.12 | 10.83 | 10.91 |
| `primary` on `surface-container-lowest` | text 4.5 | 6.44 | 11.26 | 11.33 |
| `primary` on `surface-container` (header) | text 4.5 | 5.60 | 9.57 | 9.56 |
| `primary` on `surface-container-high` | text 4.5 | 5.26 | 8.42 | 8.42 |
| `on-primary` on `primary` (filled buttons) | text 4.5 | 6.44 | 7.70 | 7.71 |
| `on-primary-container` on `primary-container` (K5) | text 4.5 | 7.25 | 7.24 | 7.23 |
| `on-secondary-container` on `secondary-container` (attention notice) | text 4.5 | 7.18 | 7.27 | 7.19 |
| `error` on `surface` / `surface-container-lowest` (`mat-error`) | text 4.5 | 6.21 / 6.54 | 10.89 / 11.33 | 10.89 / 11.31 |
| `on-error-container` on `error-container` (error notice) | text 4.5 | 7.34 | 7.24 | 7.17 |
| `secondary` on `surface` / `-lowest` / `-container` / `-high` (focus ring) | non-text 3 | 6.13 / 6.45 / 5.61 / 5.27 | 10.85 / 11.29 / 9.59 / 8.44 | 10.91 / 11.33 / 9.56 / 8.42 |
| `outline` on `surface` / `-lowest` / `-high` (field borders, info accent) | non-text 3 | 4.33 / 4.55 / 3.72 | 5.84 / 6.08 / 4.54 | 5.87 / 6.10 / 4.53 |
| `primary` on `secondary-container` (attention icon and accent) | non-text 3 | 4.98 | – | 5.45 |
| `error` on `error-container` (error icon and accent) | non-text 3 | 5.14 | – | 5.34 |
| `outline-variant` on `surface` | decorative only | 1.62 | – | 1.99 |

**The axe state of each reflow test** (O-S7-13 (1) (b); where a test passes several states, the one that adds most to the others):

| Test | State with axe |
|---|---|
| the 11 pages of the loop (`/`, 404, `/unauthorized`, `/error`, legal pages, S02, confirmation without token, S03 and its new-password step without token) | the page |
| open compact menu (signed out / signed in with the organisation switch) | the open menu |
| offline notice | the notice on S10 |
| S10 step 1 / step 4 | the open use-case list / step 4 with „Bisherige Auswahl“ |
| S11 | open detail panel and open rating legend |
| S12, S31 (in the S30 test), S32's „Kriterienliste ersetzen“, S33/S34a (in their tests), S01, S02, S03 and its new-password step, S20, S21's invite form | the error summary |
| S14 | the page with two lists |
| S32 | the page with list and products |
| S34 Überblick (S33/S34 test) | K1 and the open legend |
| S34b | the progress row and the open legend |
| S34a / S34b read only (Reader) | S34a read only (S34b with the open legend is in the S34b test) |
| saved list / S16 | open detail panel and legend / the open legend |
| S11 of a project's copy | the path above the H1 |
| S15 | the created link |
| confirmation page, S60, session warning, invitation link (signed out), login overlay, S11 with two procedures, S13 | the state of the test |
| S61 | the refusal notice |
| S21 as a list | the last-Owner notice |

## 3. Self-review (CLAUDE §6.7, §6.8)

Checklist: security — no secret, no request, no new input; correctness — the compiled CSS carries the Figma values in both halves of each of the 22 roles and changes nothing else (script comparison of the `sass` output before and after); N+1 — none (no server change); edge cases — the parser reads the Scrim row („at 32 %“ after the hex value) and refuses a missing column, because both maps must hold the same 22 roles; a colour that resolves to something that is not opaque fails the contrast test instead of passing as NaN; a11y — values only from Figma, no value adjusted.

| # | Finding | Sorting |
|---|---|---|
| R1 | The doc comment of the pair list stood above the type `ContrastPair`, so editors attached it to the type | **Fix**, done |
| R2 | One state per test leaves the other states of a test without axe at 320 px: S14's delete dialog, S30's list (the S30/S31 test checks S31), S32's dialog „Projekt bearbeiten“ and S37 | **Won't fix**: decision (1) (b); each of them has axe in both appearances elsewhere — S14's dialog in `journeys/j1-configurator.spec.ts` („j1 s14 delete“), S30's list and S32's edit dialog in `workspace/projects.spec.ts` („s30-list“, „s32-edit-dialog“), S37 in `workspace/conflict.spec.ts` |
| R3 | 35 more axe runs (each in two appearances) per browser project lengthen the E2E stage | **Won't fix**: chosen with (1) (b) instead of 76 |
| R4 | The more-contrast test (V450) compares the dark roles with a context without more contrast, not with the Dark column | **Won't fix**: the new test compares that context with the Dark column, so the chain is closed |

## 4. Checks

| Check | Result |
|---|---|
| `sass` of `theme.scss` before and after (script in the session) | all 22 roles: light unchanged, dark = Figma; no other declaration differs |
| Client `npm run build:release` | built; the global stylesheet holds e.g. `--mat-sys-on-surface-variant: light-dark(#49454f, #cac4d0)` after the generated declaration |
| Client `npm run lint` | all files pass |
| Client `npx ng test` | 109 files, 1190 tests passed |
| `e2e`: `npm run typecheck`, `npm run lint` | clean |
| Parser and contrast function of `appearance.spec.ts` on the Handoff (node, no browser) | 22 roles per column, 33 pairs, no failure in either appearance; tightest: light `primary` on `surface-container-high` 5.26 : 1 (needs 4.5) |
| `node scripts/check-invariants.mjs` | gate passed (TESTING v127, after the second merge of main) |
| `node scripts/check-figma-links.mjs` | 12 checked, 14 not built yet, 0 pending |
| `node scripts/check-i18n.mjs`, `check-icons.mjs` | 0 errors |
| REUSE | `fsfe/reuse lint-file` on `theme.scss`, both specs, the two new document versions and this protocol: exit 0. The full `reuse lint` scans build output in a worktree, so CI runs it |
| .NET build and tests | not run: no server file changed |
| E2E | not run locally: another session used the local E2E stack at the same time (owner instruction). In CI (run 47159819047) the new tests of `appearance.spec.ts` passed in all five browser projects; of the 35 new reflow axe runs one failed everywhere (§7), and it is suppressed with #502 since; the rerun is in §7 |
| Figma | read only (variable modes of the bound `Schemes/…` variables; explicit modes on both pages); nothing written |

## 5. Open points

| # | Point | Who |
|---|---|---|
| P1 | The tester confirms the dark scheme in the manual pass (A11Y-07, GP.5), as O-S7-13 says; the guide of S7-17 (`docs/a11y_pruefanleitung_v1.md`, merged during this task) already asks for every part in the dark appearance | Tester, owner |
| P2 | The goal „dark theme released (GP.4)“ of SPRINT_07 and the rows of ROADMAP v8 that name O-S5 (G-P gate, GP.4, D2) are left for the sprint close-out, as ROADMAP is changed only then or on the owner's request | Owner, sprint review |
| P3 | One axe finding at 320 px that is not about contrast: the session warning (#502, §7), suppressed centrally until it is fixed. The suppression list must be empty before the pilot, so #502 is in G-P | Owner, later task |
| P4 | SPEC R-SET-03 keeps its unticked boxes: no requirement in SPEC has a ticked box, so v2.75-1 records the criterion as met instead of ticking it (deviation from the plan) | — |
| P5 | Roles §1.2 does not list (`tertiary`, `inverse-*`, `*-fixed`, `surface-variant` …) stay generated in both appearances; none is used by the app's own styles today. If a component starts to use one, it needs a row in §1.2 and in `$figma-colours` | Later task |
| P6 | Dark screen frames in Figma remain optional (TD-80 covers frames) | Owner |

## 6. Merge of main (2026-12-03)

S7-17 (#499) merged first and took TESTING v125 (V452) and CODEBASE §2.133. This task is renumbered to **TESTING v126 / V453 – V455** (v124 deleted) and **CODEBASE §2.134**; SPEC v2.75, ARCHITECTURE v120 / C208 and Handoff 1.50 are unchanged. The checks of §4 that read these documents were run again after the merge.

Second merge (2026-12-03): S7-23 (#500) merged next and took ARCHITECTURE v120 / C208, TESTING v126 / V453 – V458 and CODEBASE §2.134. This task is renumbered again to **ARCHITECTURE v121 / C209** (v119 deleted), **TESTING v127 / V459 – V461** (v125 deleted) and **CODEBASE §2.135**; SPEC stays v2.75 (main is at v2.74), Handoff 1.50. The first merge's numbers above are history.

## 7. CI findings (2026-12-03)

The first CI run of the PR (run 47159819047, after the second merge) failed in „6. E2E + a11y“ in all five browser projects with one test, „the session warning needs no horizontal scrolling“: axe reports `scrollable-region-focusable` (serious, WCAG 2.1.1) on the warning's `mat-dialog-content` in both appearances. At 320 × 256 px the text does not fit, the content scrolls, and it holds no focusable element (the actions lie outside it), so a keyboard user cannot scroll to the minutes left. Not a contrast problem and not caused by the dark values: the dialog had no axe run at this size before. Every other new axe run and both new colour tests passed.

Sorting (CLAUDE §6.8, owner decision O-S7-13 (2), confirmed by the owner for this finding on 2026-12-03): **follow-up issue** #502 (labels `a11y`, `bug`; milestone G-P), and one entry in `e2e/support/axe-suppressions.ts` — this rule on `pa-session-warning-dialog mat-dialog-content` only, with the issue link and the reason. The fix (a focusable content area or a panel that scrolls as a whole) is a design choice for the dialog and outside this task. The entry goes with the fix; the list must be empty before the pilot (TESTING §12.4, TECH_DEBT §9).
