# S9-03 — Accessibility defects found without the tester (second batch)

> **Sprint:** 09 · **Task:** S9-03 (2 points) · **Issues:** #585, #586, #587 (TECH_DEBT_v8 TD-111, TD-112, TD-113, TD-115)
> **Requirements / invariants:** A11Y-01, A11Y-03, A11Y-08, A11Y-09 stay `active` and green; CLAUDE §9 (no truncation); R-SHL-04, R-SHL-08, API-02; no invariant flipped, no new TESTING version
> **Status:** done by Claude Code (2026-12-21), plan approved by the owner with the two decisions below. Pull request open, not merged.
> **Scope:** exactly the row of S9-03: the four defects and nothing else. Client only — no EF migration, no new dependency, no server change. UX copy v67 (five new keys), Handoff 1.71 (§2.2 „Forms“).
> **Owner decisions:** **O-S9-2** (SPRINT_09): #586 yes, as a shared form-field rule; #587 (a) the client maps the server's field codes to keys; the keys as the task proposes them. **In the plan (2026-12-21):** **1** — the server sends no codes (§1, F3), so (a) is built as **„path and rule“**: the client maps a field path to its field and recognises the rule from the server's sentence, never showing the sentence; **2** — the five keys and their wording „as proposed“ (UX copy v67, U266 – U268).

## 1. Starting point

`main` at 94af7bdc (S9-02 merged).

| # | Finding | Consequence |
|---|---|---|
| F1 | **#585:** `handleChunkLoadError` returns a `RedirectCommand` to `/error` when a chunk fails again in the reloaded history entry. While S80 already shows, the router drops it as the same address (`onSameUrlNavigation: 'ignore'`), exactly as #467 for the error interceptor. Reproduced by a unit test with the real router and `PageTitleStrategy`: the focus stayed on the link, nothing was announced | Fixed with S8-03's pattern |
| F2 | **#586:** at 320 px Material cuts off „Geprüfte Version (optional)“ and „Link zum Prüfbericht (optional)“ on S55 step 2, „Link zum Prüfbericht (optional)“ on S34a; the new reflow check (2.4) also found **„Wie wurde zugestimmt? (optional)“ on S55 step 4**. S34a's private note already stood above its field (S6-17 D7 (a)) | All three on S34a and S55 fixed with the shared rule |
| F3 | **#587:** the API sends **no error codes**. Every `validation` answer is a map of field path → one English sentence (a later check replaces an earlier one). The three write paths can answer about 45 paths with about 60 sentences (table in §2.2). The shared helpers of the server word one rule the same way on every field (`Required.`, `At most {n} characters.`, `An address that starts with https:// is required.`, `… lies in the future.`) | Owner decision 1 above |
| F4 | **TD-115:** S50 announced `contribute.profile.created` right after its navigation; the page it opens replaced it with its title. S55 unticked an excluded app type silently. `criteria-select.ts`, `saved-list-page.ts`, `contributor-profile-page.ts` and `publish.ts` read `currentNavigation()` only; S34a (`candidate-evidence.ts`) and S01 (`login-page.ts`) already fell back to `lastSuccessfulNavigation()` | Fixed; one helper for all six |
| F5 | The local machine had 2 GB free: no image build. E2E ran on the no-build stack (throwaway PostgreSQL and Mailpit, the API from the worktree in `E2E`, `ng serve`) | §4 |

## 2. Changes

### 2.1 #585 — S80 after a lost chunk

`core/errors/chunk-reload.ts`: in the case `errorPage`, when `router.url` is `/error`, `handleChunkLoadError` calls `PageTitleStrategy.changePageInPlace(SERVER_ERROR_TITLE_KEY)` before it returns the redirect — title, focus on S80's H1 and the announcement, as `showServerError` of the error interceptor since S8-03. Test: `chunk-reload.spec.ts` „a failed chunk while S80 shows“ (`INV:A11Y-03`), fails without the line.

### 2.2 #587 — German texts for the server's field errors on S35, S51 and S55

`core/errors/server-field-messages.ts`, `serverFieldMessage(path, messages, texts?)`:

| Server | Text |
|---|---|
| path `clientRequestId` or `$` (only a defect of the client sends them wrong) | `errors.server.body` |
| `An address that starts with https:// is required.` | `errors.field.url` |
| `Required.`, `… is required.` | the form's own required text (`ServerFieldTexts.required`) |
| `At most {n} characters.` | `errors.field.maxLength` with `max` = n and `current` = the trimmed length the form passes |
| `… lies in the future.` | `errors.field.dateFuture` |
| `… cannot be stored.` | `errors.field.date` |
| `'{key}' is excluded by …` | `criteria.select.error.excluded` |
| anything else, or a rule the form has no text for | the field's own text (`ServerFieldTexts.other`), else **`errors.field.rejected`** at a field, **`errors.field.rejected.other`** on a line without one (U267) |

`applyServerErrors` takes an optional `messageOf`; with it the control's `server` error is the `TextKey`. The forms that do not pass it are unchanged (P1).

**The paths and the key each gets** (inventory of the server code at 94af7bdc; „—“ = a line without a field):

| Screen | Path (server sentence) | Key |
|---|---|---|
| S35 | `productIdentity` („Name a product … not both.“, „… ask for a new one.“) | `errors.field.requiredChoice` at step 1 |
| S35 | `contributorProfileId` („One of your contributor profiles is required.“) | `errors.field.requiredChoice` at step 3 |
| S35 | `clientRequestId`, binding errors | `errors.server.body` in the notice of step 4 |
| S35 | `testStatus` (422 `test-status-unknown`) | unchanged: the problem type shows the blocked page |
| S51 | `contributorProfileId` | `errors.field.requiredChoice` |
| S51 | `narrative` („The report is required.“ / „At most 5000 characters.“) | `contribute.report.narrative.error` / `errors.field.maxLength` |
| S51 | `assistiveTechnologyContext`, `productVersionUsed` („At most 200 characters.“) | `errors.field.maxLength` |
| S51 | `consent` („… only with consent.“; alone as 422 `consent-required`) | `contribute.report.consent.error` |
| S51 | `consent.textVersion` („The consent must name the version …“) | **`contribute.report.consent.outdated`** (new, U268) |
| S51 | `context.appTypeIds[i]` (excluded / unknown) | `criteria.select.error.excluded` / `errors.field.rejected` |
| S51 | `assessments[i]…` (required, level, not offered, assessed once) | — `errors.field.rejected.other` |
| S51 | `clientRequestId` | — `errors.server.body` |
| S55 step 4 | `consent.givenBy`, `consent.onBehalfOf` (Required / length / control characters) | `errors.field.required` with the label / `errors.field.maxLength` / `errors.field.rejected` |
| S55 step 4 | `consent.evidenceNote` (length / control characters) | `errors.field.maxLength` / `errors.field.rejected` |
| S55 step 4 | `consent.consentedAt` (required / future / cannot be stored) | `errors.field.required` / `errors.field.dateFuture` / `errors.field.date` |
| S55 step 4 | `consent.confirmed` | `vendor.step4.confirm.error` |
| S55 step 5 | every path of steps 1 – 3, which the client checks before (`productIdentity…`, `context.…`, `wasTested`, `testEvidences…`, `assessments…`, `scope…`), lines without a field | URL, future date and exclusion rules by their text; all others `errors.field.rejected.other`; `clientRequestId` `errors.server.body` |

No path stopped for a missing key: every one has a key above (the two generic keys and `consent.outdated` were approved in the plan).

### 2.3 TD-115 — lost announcements

- **S50** (`contributor-profile-page.ts`): `await pageTitle.afterTitleAnnouncement()` between the navigation and `contribute.profile.created`, as S51 (S8-16b).
- **S55 step 1** (`vendor-product-step.ts` `readExclusions`): the number of app types the new exclusions untick is announced with `vendor.step1.appTypes.reset` (`.one`, plural with `count`; U266).
- **Navigation state:** `core/routing/navigation-state.ts` `openingNavigationState<T>(router)` = `currentNavigation() ?? lastSuccessfulNavigation()`, the fix of S34a; used by the four pages of TD-115 and by `candidate-evidence.ts` and `login-page.ts`, which had it inline.

### 2.4 #586 — labels above the field below 600 px

- **The shared rule** (Handoff 1.71 §2.2 „Forms“): a label that does not fit its outlined field at 320 px stands above the field below 600 px. The template renders either `<label class="pa-labelled-field__label" [for]>` (`!injectWideLayout()`) or the `mat-label`, never both, inside `div.pa-labelled-field`, so the input keeps one accessible name. The classes are global (`src/styles/main.scss`) and replace S34a's `pa-evidence__labelled` / `pa-evidence__label`.
- **Applied:** the `long` context of the `#text` templates of S34a (`candidate-evidence.html`) and S55 step 2 (`vendor-test-step.html`) for the version and the link; S55 step 4's evidence note (`vendor-consent-step.html`).
- **Check:** `e2e/support/reflow.ts` `expectNoCutLabels(page)` — no visible `.mdc-floating-label` in `main` whose `scrollWidth` exceeds its `clientWidth` (Material's „…“); called in the reflow tests of S34a and S55 (steps 1, 2 and 4). 320 px is the 400 % zoom of a 1280 px window, so one check covers both.
- **Figma:** S55 step 2 at 360 px (`2217:2587`) shows floating labels; the change at 320 px is the owner's decision. Compared after building in a browser at 320 px (light, dark) and 1024 px: below 600 px the two labels stand whole above their fields; from 600 px the card is as the frame.

### 2.5 Documents

UX copy **v67** (U266 – U268; v65 deleted as the third-newest), Handoff **1.71**, `docs/codebase/client-shell.md` §2.184 with its row in `README.md` §3, `summary.md`, `layout-client.md`. TESTING unchanged: no invariant changes status, and the regression tests carry the IDs of active invariants.

## 3. Self-review

Checklist of CLAUDE §6.7 over the diff (security, correctness, N+1, edge cases, a11y). No server code, no request, no new storage.

| # | Finding | Sorting |
|---|---|---|
| R1 | `openingNavigationState` falls back to the last successful navigation: a page created without any navigation could read an older state | **Won't fix:** every caller is created by its navigation or by a parent's render right after it (the case of S34a); S01 and S34a had the same expression |
| R2 | A field under the rule has no `mat-label`, so Material shows no required asterisk | **Won't fix:** all three fields are optional („(optional)“ is in their label). A required field under the rule needs the marker in its `<label>` — said in the class comment and Handoff §2.2 |
| R3 | The rules are recognised from the server's English wording; if a sentence changes, the client shows the field's text or `errors.field.rejected` | **Won't fix:** that is the decided fallback, never the English sentence. A code per field error in the contract is the lasting fix (P2) |
| R4 | In the update mode of S55 an app type excluded by the prefilled use cases is unticked at the first read and announced while the page opens | **Won't fix:** the announcer queues behind the page title; telling the user is right |
| R5 | S35 shows `errors.server.body` for any other path (before: the sentence) | **Fixed by design:** only `clientRequestId` and binding errors can arrive there (§2.2) |

## 4. Checks

Locally on 2026-12-21. The task held the local E2E stack of its wave; with 2 GB free on the disk it ran without an image build (F5).

| Check | Result |
|---|---|
| Client: `npm run lint`, `npm run build:release` | clean; built |
| Client: `npx ng test` (whole suite, machine quiet) | **158 files, 1719 tests passed**. A run while `ng serve` and the API built (load 28) had 39 timeouts at Vitest's 5 s; each failed spec passes alone (TD-132's known cause) |
| Regression tests fail without their fix | `chunk-reload.spec.ts` (#585: the focus stays on the link), the late parent of `contributor-profile-page.spec.ts` (TD-115: `returnUrl` lost with `currentNavigation()` only), the reflow tests of S34a and S55 (#586: exactly the three labels of F2) |
| E2E Chromium, whole suite | first run 214 passed, 5 failed (J2, J3, two of `reflow/directory.spec.ts`, S55's reflow) while the machine was loaded; the four specs alone 11/11 passed; **second whole run 219/219 passed** |
| E2E mobile-chrome, whole suite | **219/219 passed** |
| E2E Firefox (`--workers=2`; all journeys, `configurator/`, the reflow specs of contribution, workspace, configurator and saved lists) | **66 passed**, 1 skipped (skipped on `main` too) |
| E2E WebKit | not local (no WebKit libraries on this machine); CI runs it |
| `e2e`: `npm run typecheck`, `npm run lint` | clean |
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs` | 26 checked, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors (client, export and e-mail texts against UX copy v67) |
| `node scripts/check-icons.mjs` | 0 errors |
| `reuse lint-file` on the new files (the full `reuse lint` scans build output in a worktree) | compliant; CI runs the full lint |
| .NET build and tests | not run: no server file changed; CI runs them |
| Figma | S55 step 2 at 320 px (light, dark) and 1024 px compared with `2217:2587` (§2.4) |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | The other twelve forms that use `applyServerErrors` (registration, sign-in, password, organisation, invitation, profile, S12, S31/S32 dialogs, S33, S52, S81's reject dialog) and S34a's evidence errors still show the server's English sentence through `errors.field.server`; so do the legacy endpoints (TECH_DEBT_v8 §5) | Issue #609 (owner, 2026-12-21): pass `serverFieldMessage` with each form's texts (the mapper and the generic keys exist now) |
| P2 | The server sends no codes (F3). A code per field error in the contract (SPEC §8.6) would make the mapping independent of the wording | Owner: an issue for SPEC_v3/§8.6 if wanted; not needed for the pilot |
| P3 | The label survey (all reflow tests, Chromium, with the check switched on everywhere for one run) found cut labels outside this row: **S52** „Webseite des Produkts (optional)“; **S33** „Webseite des Anbieters (optional)“, „Was kann das Produkt? (Stichworte) (optional)“, „Ansprechpersonen und Kontaktdaten (optional)“. Only the states the reflow tests reach were measured | Issue #610 (owner, 2026-12-21): apply `pa-labelled-field` there and call `expectNoCutLabels` in their reflow tests |
| P4 | The headers of ARCHITECTURE, SPEC_v2 and TESTING_v169 name `ux_copy_procureaccess_v65.md`, deleted here as the third-newest (they named it already while v66 existed) | Each document's next version; git history has the file |
| P5 | TECH_DEBT: TD-111, TD-112, TD-113 (for S35, S51, S55) and TD-115 done | TECH_DEBT_v9 at the sprint close-out |
