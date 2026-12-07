# S8-03 — Accessibility defects found without the tester

> **Sprint:** 08 · **Task:** S8-03 (P0, G-P, 1.5 points; GP.f) · **Issues:** #467, #502, #468 (TECH_DEBT_v7 §3.1)
> **Requirements / invariants:** SPEC R-SHL-04, R-SHL-08, R-AUTH-06, R-SET-02; A11Y-01, A11Y-03, A11Y-06, A11Y-09 (all `active`, none changes status); TESTING §12.4 (the suppression list empty). New versions `TESTING_v141.md` (V525 – V527; v139 deleted), Design handoff 1.57.
> **Status:** done — pull request open (2026-12-07)
> **Scope:** three client defects, one commit each: S80 shown again in place gets title, focus and announcement (#467); the session warning at 400 % zoom scrolls as one panel and its axe suppression goes (#502); an appearance or contrast switch suspends CSS transitions (#468). No EF migration, no new package or project, no UI string, no endpoint, no Figma frame (the session warning has none, Handoff §5.3 „Session warning as built“, H4).
> **Owner decisions:** **O-S8-1** (Philipp, 2026-12-07): #502 — one scroll for the whole session-warning panel with the actions inside it; #468 — suspend transitions while `AppearanceService` switches the appearance. The plan below was not approved before the code (the owner could not be asked in this session); it is written here as the step-2 plan.

## 0. Plan (written before the code)

- **Starting point:** `main` at 78af293c (#529 merged). The error interceptor shows S80 with `router.navigate(['error'], { skipLocationChange: true })`; `PageTitleStrategy.changePageInPlace` exists since S5-13b (S03's „Link nicht mehr gültig“). The session warning (`features/identity/dialogs/session-warning-dialog/`) uses the panel class `pa-dialog`, whose content grows and scrolls; `e2e/support/axe-suppressions.ts` has its one entry (#502). `AppearanceService` toggles `theme-light`/`theme-dark`, `motion-reduced`, `contrast-more` on `html`; `theme.scss` gives every element a 0.01 ms transition under `motion-reduced`.
- **#467 (commit 1):** in the interceptor, when the router already shows `/error`, call `changePageInPlace('pageTitle.server')` after the (dropped) navigation, which still cancels a running navigation. The key goes beside `SERVER_ERROR_PATH`. Tests: `error.interceptor.spec.ts` with the mocked router and with the real router and `PageTitleStrategy` (a failing resolver after a click, twice); the E2E test of S80 gets a second click.
- **#502 (commit 2):** the dialog's content neither shrinks nor scrolls; Material's dialog surface (`overflow-y: auto`) becomes the one scroll, with the actions inside it. Only this dialog; the other `pa-dialog` dialogs keep Handoff §2.2. Remove the suppression; keep the reflow case and let it check that the text does not scroll on its own.
- **#468 (commit 3):** `AppearanceService` adds a class while it changes the appearance and contrast classes, forces the style of the document and removes the class; `theme.scss` gives that class a transition duration of zero. Tests: a unit test that the colour class flips only while the class is on; an E2E test under reduced motion that a switch starts no `color` transition and the colour of a deep element stays the same over several frames. The documents (this protocol, TESTING v141, Handoff 1.57, `docs/codebase/`) go with this commit, because the task asked for three commits.
- **Invariants:** none flipped (all `active`); TESTING v141 records the new tests and §12.4.
- **EF migration:** none. **UX copy:** no new key (`pageTitle.server` exists). **Figma:** no frame for the session warning or S80's states; Handoff §5.3 applies. **Sessions:** one.

## 1. Starting point

- **#467:** while S80 already shows, a link whose page reads fail during navigation (S10's resolvers) asks for „error“ again; the router's URL is `/error` (skipLocationChange keeps the browser address), so the navigation is skipped as the same address (`onSameUrlNavigation: 'ignore'`). Nothing focuses, titles or announces; the focus stays on the link. Confirmed first by the new real-router unit test, which fails without the change (the focus stays on the link).
- **#502:** `.pa-dialog .mat-mdc-dialog-content { flex: 1 1 auto }` lets the text shrink and scroll at 320 × 256 px; it holds no focusable element (axe `scrollable-region-focusable`, serious).
- **#468:** `html.motion-reduced *` gives every element a transition of every property. After a switch the colour of nested elements is transitioned element by element; in a local check (Chromium and Firefox, S80's text, reduced motion, light → dark) 47 `color` transitions started per switch. In mobile Safari the cards' text kept its light colour for many frames (#452).

## 2. Changes

1. **#467 (commit 1).** `core/interceptors/error.interceptor.ts`: `showServerError(router, pageTitle)` — notes whether `router.url` is `/error`, navigates as before, and if S80 already showed calls `PageTitleStrategy.changePageInPlace(SERVER_ERROR_TITLE_KEY)`: the title, the focus on the H1 after the next render and the announcement of the title. `core/errors/system-errors.ts` exports `SERVER_ERROR_TITLE_KEY = 'pageTitle.server'`, which `app.routes.ts` now uses for S80's route. Tests: `error.interceptor.spec.ts` — the mocked router gets `url` and a `PageTitleStrategy` stand-in (a 5xx elsewhere does not change the page in place; a 5xx while `/error` shows does, once, and still navigates); a new describe with the real router, `PageTitleStrategy`, a shell with `main#main`, a route whose resolver reads `/api/options`: the first failure focuses S80's H1 and announces the title, the second moves the focus from the link to the H1 again and announces it a second time. Both new cases fail without the change. E2E `start-and-error-pages.spec.ts`: the S80 test clicks „Kriterien“ a second time and expects the focus on the H1, the title and a second announcement; its recorder (`recordAnnouncements`) now records a repeated text, because LiveAnnouncer empties the region before each message (its other user checks with `arrayContaining`).
2. **#502 (commit 2).** `session-warning-dialog.html`: the content gets the class `pa-session-warning__content`; `session-warning-dialog.scss`: `.mat-mdc-dialog-content.pa-session-warning__content { flex: 1 0 auto; max-height: none; overflow: visible }` — the text never scrolls on its own, the surface is the one scroll with title, text and actions, and the content still grows, so the actions stay at the bottom of the full-screen panel when everything fits. `e2e/support/axe-suppressions.ts`: the list is empty; its comment records the S7-19 – S8-03 entry. `e2e/shell/reflow.spec.ts`: the session-warning case keeps reflow and axe and checks that the text does not scroll, the panel scrolls and holds the focused action.
3. **#468 (commit 3).** `core/a11y/appearance.ts`: `switchColours(html, change)` adds `appearance-switching` (`APPEARANCE_SWITCHING_CLASS`), changes the classes, reads `html.offsetWidth` (the browser applies the new style to the whole document while transitions are suspended) and removes the class; the appearance effect and the contrast effect use it (`contrast-more` has no colours until H2, but will). `styles/theme.scss`: `html.appearance-switching` and every element and pseudo-element get `transition-duration: 0s !important; transition-delay: 0s !important`, after the `motion-reduced` rule so it wins. A zero duration, not `transition: none`: no transition starts, and one already running for another property (the sidenav waits for `transitionend`, `sidenav.mjs`) is not cancelled. The suspension applies with and without reduced motion (the decision names no condition; without reduced motion nothing transitions colours anyway). Tests: `appearance.spec.ts` „INV:A11Y-06 SwitchOf the appearance / the contrast …“ — from the class attribute's mutation records, the colour class flips exactly once, in a state that has the suspension class, and the class is gone afterwards; E2E `appearance.spec.ts` „INV:A11Y-06 under reduced motion an appearance switch starts no colour transition …“ — light and reduced motion, the start page; from then on it records every `transitionrun` for `color` and the card text's colour in each of the first ten frames that show `theme-dark`; after the switch: no colour transition, one colour in all ten frames, the final dark one. `e2e/support/axe.ts`: the comment of `settled` says the switch starts no transition since #468; its rounds stay.
4. **Documents (commit 3).** `TESTING_v141.md` (V525 – V527, §12.4: the list is empty again; v139 deleted); Design handoff 1.57 (§1.7 the switch, §5.3 „Session warning as built“ the one scroll); `docs/codebase/client-shell.md` §2.150, its rows and summary entry in `README.md`; this protocol. Unchanged: SPEC (the behaviour is within R-SHL-04, R-SHL-08, R-AUTH-06, R-SET-02; the issue for #468 accepted Handoff §1.7 or SPEC §13 for the record, and §1.7 has it), ARCHITECTURE, UX copy, Figma mapping, `layout.md` (no new file), `TECHNICAL.md` (nothing for operators), `CLAUDE.md` (no rule across the codebase). TECH_DEBT stays at v7 (a new version at the sprint end, process step 14).

## 3. Self-review (CLAUDE §6.7, §6.8)

| # | Finding | Sorting |
|---|---|---|
| F1 | #467: a second failing request of the same page that arrives after S80 already shows (not after a new click) now also moves the focus to the H1 and announces the title once more. Parallel reads of one navigation do not, because the first failure's navigation cancels the others (the resolvers are switched). Only a page that keeps requesting while S80 shows would repeat it | won't fix — the focus is on the H1 already, the repeated title says the same, and S80 shows only after a failure |
| F2 | #467: `router.url === '/error'` misses S80 under an open `login` outlet (`/error(login:anmelden)`); there the navigation is not the same address and runs as before | won't fix — the existing behaviour, not the defect |
| F3 | #468: a component state change that waits for `transitionend` and is applied in the same style flush as the switch would start no transition. The flush happens inside the root effect, before the views of the same change detection apply their bindings, so only a DOM change made before the effect in the same task is affected; none is known | won't fix — no case known; the zero duration keeps running transitions |
| F4 | #468: reading `offsetWidth` forces a layout once per switch (and once at start) | won't fix — one layout per user-visible switch |
| F5 | #502: the other `pa-dialog` dialogs still scroll their content; their content holds focusable fields or links (axe is green on them) | won't fix — outside the decision, which names the session warning |
| F6 | Security, N+1, data: no server change, no request added | — |

No correctness or security finding to fix.

## 4. Checks

| Check | Result |
|---|---|
| Client unit tests (`npx ng test`) | 1 405 tests; all pass. One run under load (a dev server ran beside it) timed out in `export-dialog.spec.ts` („focuses the preselected XLSX format first …“, 5 s); the file passes alone — unrelated to this change |
| New tests fail without the change | #467: both new interceptor cases fail with the call disabled (the focus stays on the link); #468: with the suspension rule disabled, 47 `color` transitions start per switch in a local Chromium and Firefox check of the E2E test's logic |
| Client lint (`npm run lint`), release build (`npm run build:release`) | green |
| `e2e`: `npm run typecheck`, `npm run lint` | green |
| E2E (Playwright) | **not run locally**: another session uses the local E2E stack (owner's rule for this run); CI is the first run of the three changed specs on all five browser projects |
| Local check of #502 | the dev server alone (`ng serve`, port 4310), the warning opened through the dev-mode injector at 320 × 256 px in Chromium and Firefox: the content 120/120 px without scrolling, the surface 309/256 px with `overflow-y: auto` and the focus inside it, axe (WCAG 2 A/AA, 2.1 A/AA) without violation, PageUp from the focused action scrolls the panel up; at 1280 × 800 and 360 × 780 the dialog looks as before |
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs` | 21 checked, 0 pending |
| `node scripts/check-i18n.mjs`, `check-icons.mjs` | 0 errors |
| `reuse lint` | no new file outside `docs/` (covered by `REUSE.toml`); in a worktree the full lint scans build output, so it runs in CI |
| .NET build and tests | not touched (no server change) |

## 5. Open points

| # | Point | Who / when |
|---|---|---|
| P1 | The chunk-load handler (`core/errors/chunk-reload.ts`, S6-27) also shows S80 with a `RedirectCommand` to `/error`; if a chunk cannot be loaded while S80 already shows, the same-address rule may drop it as it did #467. Not checked or changed here (scope); a follow-up issue is proposed | Owner: open an issue if wanted |
| P2 | E2E runs first in CI (all five browser projects, WebKit included, where #452 was seen) | CI of this PR |
| P3 | TECH_DEBT_v7 §3.1 rows #467, #502, #468 and the G-P list „the axe suppression list empty again“ are finished by this PR; the register records it in its next version (sprint end) | Sprint close-out |
