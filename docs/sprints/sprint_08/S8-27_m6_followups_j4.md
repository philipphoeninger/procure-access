# S8-27 — M6 follow-ups: comparison journey J4, test gaps, same-named lists

> **Sprint:** 08 · **Task:** S8-27 (1.5 points) · **Issues:** #515 (TD-109), #482
> **Requirements / invariants:** R-ENT-04, R-PRJ-02, R-PRJ-04, R-PRJ-05; TEN-03, TEN-04, A11Y-02 (J4); **WSP-05 new and `active`**. New versions `TESTING_v167.md` (V667 – V671; v165 deleted), `ux_copy_procureaccess_v65.md` (U255; v63 deleted), SPEC v2.109, codebase §2.177
> **Status:** done — pull request #578 open (2026-12-15)
> **Scope:** journey J4 on S41 and S42 with an account, organisation and list of its own; a `CookieSessionTests` case for the signed-in `no-store` of the product page; the invariant „an archived project is read-only“ (R-PRJ-05) on the existing tests; same-named saved lists told apart in S31's select, S32's list dialog and S41's compare select. No endpoint, no EF migration, no package, no project.
> **Owner decisions (2026-12-15, on the plan):** **O-S8-6 (a)** only when names collide, the day of the last change after the name — `criteria.saved.option` „{{name}} (geändert am {{date}})“ — and, for lists of one name changed on the same day, the time too — `criteria.saved.option.time` „{{name}} (geändert am {{date}}, {{time}} Uhr)“ (UX copy U255) · **2 (a)** two running projects of one name in S41's compare select are not part of this PR: open point · **3 (a)** „an archived project is read-only“ becomes the invariant **WSP-05**, `active`, on the existing tests

## 0. Plan (written before the code)

- **Starting point:** `main` at 95345b78 (S8-23 merged; S8-25 merged long before). O-S8-6 carried only the sprint's proposal, and the UX copy had no key for it.
- **Files:** a new J4 spec under `e2e/journeys/`; one case in `CookieSessionTests`; `INV:WSP-05` on the archived-project tests; a label helper in `features/configurator/models/` used by S31, S32's dialog and S41; UX copy v65, `de.json`; TESTING v167, SPEC v2.109, codebase.
- **Tests:** E2E J4 (five projects; locally Chromium, Firefox, mobile Chrome); Vitest for the helper and the three selects; integration for TEN-04 and the tagged WSP-05 tests. **Invariants:** WSP-05 new and active; A11Y-02 gains J4. **Migration:** none. **Sessions:** one.

**Deviations from the plan.** (1) S32 (`project-detail.routing.ts`) and the publish page (`candidate-detail.routing.ts`) open the list dialog but did not wait for `serverTimeZoneGuard`; the date needs the server's zone, so both routes now do (S8-07's rule). (2) S37 over S32's list dialog names the chosen list by the same label, so a conflict says which of two same-named lists was meant. (3) The unit test `ProcurementProjectTests.Rename_ArchivedProject_Throws` is tagged WSP-05 as well.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | O-S8-6 is only a proposal in SPRINT_08; no UX key exists for the suffix (TD-79: the task proposes, the owner confirms) | Asked; decided with a time variant for the same day, so every option has its own accessible name (#482's „done when“) |
| F2 | `SavedListSummary` already carries `modifiedAt` (#482): no server change | Client only |
| F3 | `injectServerDay` needs `serverTimeZoneGuard` on the route; S30 and S41 have it, S32 and the publish page (which open the list dialog) do not | Guard added to both (deviation 1) |
| F4 | S41's compare select also lists project copies; two running projects of one name look alike there | Asked; **2 (a)**: open point P1 |
| F5 | R-PRJ-05 has nine tests (eight integration, one unit) but no invariant (S7-08 F6) | Asked; **3 (a)**: WSP-05 |
| F6 | The dev stack's Mailpit (in `docker-compose.dev.yml`) held port 8025; `docker compose stop` without the override missed it, and the first `stack:up` created the E2E Mailpit without its port | Stopped with both files, the E2E Mailpit recreated; the dev Mailpit started again after the run |

## 2. Changes

- **J4** `e2e/journeys/j4-directory-read.spec.ts` (V667): keyboard only; S40 → S41 „Beispiel Office“ signed out (the hint, no compare select, „Eingeschätzte Kriterien“, axe) → „Anmelden“ backwards from the H1 (Shift+Tab: Firefox does not wrap Tab back into the header; in „Menü“ on the compact header) → S01 over the page → S41 signed in → the compare select with the test's own list (focus kept, announcement) → every row with „Abgleich mit „…““ and eight counts, report cards without counts → the Kanal-1 card: K1 „Abgleich mit Ihrer Kriterienliste „…““ with the eight terms in order, K2 „Welche Nachweise gibt es?“ as its own region, neither inside the other (axe) → „Eintrag ansehen“ → S42 with the same comparison (axe). Account, organisation and list through `support/accounts.ts`; nothing published.
- **TEN-04** `CookieSessionTests.ProductPage_SignedIn_IsNotStoredAndAnonymousKeepsItsCacheControl` (V668): one stored published entry; anonymous `public` with `max-age`, signed in `no-store`, not `public`, no `max-age`, the session renewed.
- **WSP-05** (V669): TESTING §4.5a row; `INV:WSP-05` and the trait on the eight integration tests and the unit test named in V669.
- **#482** (V670): `features/configurator/models/saved-list-labels.ts` (`savedListLabels`), `shared/date/server-day.ts` (`serverTimeFormat`, `injectServerTime`); S31 `create-project-dialog`, S32 `assign-criteria-list-dialog` (and its S37 text), S41 `product-detail` (a label map next to the options); the two routes of deviation 1. UX copy v65 U255, `de.json` through `check-i18n.mjs --write`.
- **Documents:** TESTING v167 (header, V667 – V671, WSP-05, A11Y-02, TEN-03, TEN-04, J4 in §5.4, steps 5 and 6 in §9), UX copy v65, SPEC v2.109 (v2.109-1, -2), codebase §2.177 in `directory-client.md`, its rows and summary in `README.md`, `layout.md`. TECH_DEBT is not changed in the sprint: TD-109 and #482 close with TECH_DEBT_v8 at the sprint's end. No ARCHITECTURE, Handoff or Figma change: the selects keep their components, and no Figma frame shows saved-list options.

## 3. Self-review (CLAUDE §6.7, §6.8)

Checklist: security (no new endpoint, no data leaves the organisation: the labels use the organisation's own lists), correctness (the day in the server's zone; one label per option; the chosen id is the one sent, tested on S31, S32 and S41), N+1 (none: the labels come from the list already read), edge cases (unique names unchanged; case aside; the server trims names), a11y (each option its own accessible name; J4 keyboard only with axe in both appearances).

| # | Finding | Sorting |
|---|---|---|
| R1 | A doc comment of `product-detail.ts` ran past the line width after the edit | **Fix** (rewrapped) |
| R2 | Two lists of one name changed in the same minute still read alike | **Won't fix**: needs two saves of one name within a minute; the decision covers day and time |
| R3 | S32 and the publish page now wait for the server's zone (one request per page load, cached) | **Won't fix**: the rule of S8-07 for every page that formats a server date; S30 and S34 already do |
| R4 | Two running projects of one name in S41's compare select | **Follow-up** (P1) |

## 4. Checks

- `dotnet build ProcureAccess.sln -warnaserror …`: 0 warnings, 0 errors; `dotnet format --verify-no-changes`: clean.
- Integration/unit: the WSP-05 trait (12 runs) and `CookieSessionTests` (25) green.
- Vitest: 157 files, 1 709 tests green; `npm run lint` (client) and the e2e typecheck and lint clean.
- E2E on the local stack: J4 green on Chromium, Firefox and mobile Chrome (WebKit only in CI); `directory/`, `workspace/`, J2 and J4 on Chromium (30 passed); the reflow cases of S30 – S32, S41, S42 on Chromium and Firefox (12 passed).
- `node scripts/check-invariants.mjs`, `check-figma-links.mjs`, `check-i18n.mjs`, `check-icons.mjs`: passed; `reuse lint`: compliant.

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | Two running projects of one name offer two equal options „Kriterienliste des Projekts „…““ in S41's compare select (owner decision 2 (a); TESTING V671) | A new issue: the same rule with the project's last change, a key like `directory.product.compare.projectCopy.changed` |
| P2 | TD-109 and #482 are closed by this PR; TECH_DEBT_v7 is not edited during the sprint | TECH_DEBT_v8 (process step 14) records them as done |
| P3 | WebKit (desktop and mobile Safari) runs J4 only in CI | Check the first CI run |
