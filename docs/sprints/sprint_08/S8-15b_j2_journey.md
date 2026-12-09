# S8-15b — Journey J2 complete; the directory counts; the focus of „Zum Prüfnachweis“

> **Sprint:** 08 · **Task:** S8-15, part b (of 3 points) · **Issues:** none
> **Requirements / invariants:** R-PUB-02 – R-PUB-09, R-CAN-04, R-ENT-01 (journey); no invariant changes status — **A11Y-02** gains J2 complete (the publication part), A11Y-01 and A11Y-08 its states, PRV-02 the end-to-end check on S41 and S42, A11Y-03 a page of a nested outlet with its own focus target
> **Status:** done — pull request #550 open (2026-12-09)
> **Scope:** journey J2 complete, keyboard only, on all five browser projects: publish blocked by „Nicht bekannt“ → status set → publish → the entry on S42 and S41 → update → withdraw; the E2E counts of S40 that J2's entry changes (S8-15 D6 (a)); the fix of the focus J2 found. **No server change, no EF migration, no new package, no new UX key.**
> **Owner decisions:** S8-15 D6 (a) and the split into a/b (2026-12-08, on the plan of S8-15) · on the plan of S8-15b (2026-12-09): „Go on with your recommendations“ — **Q1 (a)** J2's publication as a second test in the same file, set up through the API · **Q2 (a)** E2E locally on Chromium, Firefox and mobile Chrome, WebKit and mobile Safari in CI · on the bug J2 found (2026-12-09): **fix it here** (§0 deviation 1)

## 0. Plan (agreed)

- **Starting point:** `main` at 5db6e464 (S8-15a merged as #547). J2 (`e2e/journeys/j2-workspace.spec.ts`, S6-22b) ended after the assessment and the Reader view; its list had no test procedure. `e2e/support/directory.ts` said „Specs only read the directory: never publish into it“, and `directory/s40-search.spec.ts` and `smoke/stack.spec.ts` asserted the seeded 25 products and 4 for „HR-Anwendung“.
- **Build:** a second J2 test (Q1 (a)); `saveListThroughApi(…, testTypeIds)`; the counts from the search answer the page received (D6 (a)); TESTING v151, `docs/codebase/`, this protocol. **Invariants:** none flips. **Migration:** none. **Sessions:** one.
- **E2E:** locally on three projects (Q2 (a)), without an image build — the root disk had 2.5 GB free: the API of the branch (`dotnet run`, environment `E2E` with the variables of `docker-compose.e2e.yml`) on a throwaway PostgreSQL in tmpfs, the client with `ng serve --port 4300`, the running Mailpit; WebKit and mobile Safari in CI.

**Deviations from the plan.**
1. **A product fix (owner decision of 2026-12-09).** J2's first run found that „Zum Prüfnachweis“ of S35 put the focus on S34a's H1, not its test status as R-PUB-02 and S8-14b's unit test say. Cause: S34's `<router-outlet>` sits inside `@if (shown())`, so S34a is created when S34 renders, after the navigation from S35. By then `Router.currentNavigation()` is null and `PageTitleStrategy.updateTitle` has already taken its focus target. The unit tests mocked both. Fix: `PageTitleStrategy` takes the target in its `afterNextRender` (after the render that creates the nested page), and `CandidateEvidence` reads the state from `currentNavigation() ?? lastSuccessfulNavigation()` as S01 does; three unit tests, each failing without the fix (V584).
2. **„Für eine Organisation“ is „Organisation“ in the chooser.** S50 asks „Als wer schreiben Sie?“ with `contribute.profile.kind.*`; the chooser names the kind as readers of the directory see it (`signals.source.kind.*`, S8-12). The test asserts what the app shows.
3. **The TESTING row of J2 says „blocked with a field error“;** S35 as built (S8-14b, R-PUB-02) shows the notice `publish.blocked.*` instead of the stepper. J2 checks the notice; the row now says so (V585).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The publication part of J2 was open since S6-22b (TESTING §6.1 J2, A11Y-02) | Second test „an Owner is stopped by „Nicht bekannt“ …“ |
| F2 | `saveListThroughApi` sent `testTypeIds: []`, so no „Geprüft nach …“ row could appear | Optional `testTypeIds`; J2 uses `softwareTest` and `bikWeb` of T.1 |
| F3 | Locally the five projects share one E2E directory and run side by side; S35 step 1 lists products with a similar name | J2's product and profile carry the test's suffix; step 1 takes „Keines davon …“ with the arrows, whatever comes before it |
| F4 | J2's entry is found by the plain search and by „HR-Anwendung“ until J2 withdraws it | D6 (a): `nextSearchTotal`; `SEEDED_PRODUCT_COUNT` and `HR_USE_CASE.count` are the least |
| F5 | A withdrawn entry is in no public answer; a product without a visible entry has no page (SPEC §8.21) | J2 ends with „Seite nicht gefunden“ on S42 and S41 |
| F6 | The focus of „Zum Prüfnachweis“ did not reach the test status in the browser | Deviation 1 |
| F7 | Root disk 92 % (2.5 GB free); building the E2E images has filled it before | Local stack without an image build (§0) |

## 2. Changes

**E2E**
- `journeys/j2-workspace.spec.ts`: describe „J2 workspace and publication“; the second test (V581); helpers `assess`, `fillEvidence`, `confirmAndSend`, `evidenceCards`, shared with the first test, which keeps its steps.
- `support/accounts.ts`: `saveListThroughApi(…, testTypeIds = [])`, `createCandidateThroughApi(…, internalNotes = '')`.
- `support/directory.ts`: the note that J2 publishes; `nextSearchTotal(page, matches)`.
- `directory/s40-search.spec.ts`, `smoke/stack.spec.ts`: counts and ranges from the answer, the seeded numbers as the least.

**Client (deviation 1)**
- `core/a11y/page-title.strategy.ts`: `askedEarly` plus the target asked for during the first render after the navigation, taken in `afterNextRender`; `forgetLateFocusTarget()` when the route change moves no focus.
- `features/workspace/pages/candidate-detail/evidence/candidate-evidence.ts`: `currentNavigation() ?? lastSuccessfulNavigation()`.
- Specs: `page-title.strategy.spec.ts` (2 new, a page with a nested outlet), `candidate-evidence.spec.ts` (1 new, S34a in a nested outlet).

**J2's path (the second test)**

| Screen | What the test does and checks |
|---|---|
| S34 | publish button with `candidate.publish.cta.hint` as its description |
| S35 blocked | `publish.blocked.*`, no submit; axe |
| S34a | focus on the test status; „Ja“; two evidences (one with the private note on the tester); one „Speichern“, two `201`; axe |
| S34b | two „Geprüft nach …“ rows „Ja“, no input; one level with a rationale; axe |
| S35 | step 1 „Keines davon …“ (axe), each step's H2 focused, S50 as a dialog („Für eine Organisation“), the profile checked, `publish.step3.sourceNote` (axe), confirmed; success with the focus (axe) |
| S42 | „Eintrag von {profile} zu {product}“, H2 „Unabhängige Angaben“, the rationale, neither private note, no earlier version; axe |
| S41 | one entry in „Unabhängige Angaben“, the vendor's section empty, no private note; axe |
| S34 published | day and profile on the card, „Eintrag aktualisieren“ instead of the publish button; after a second assessment `candidate.published.changed` as its description; axe |
| S35 updating | opens on step 2, no radio, `publish.step3.fixed` without the chooser (axe); „Eintrag aktualisiert“; S42 at the same address with the earlier version |
| S36 | heading focused, axe; `DELETE` 204; `publish.withdraw.done`; focus on the card's H2; publishing offered again; both assessments kept; axe |
| After | S42 and S41 „Seite nicht gefunden“ |

**Documents:** `TESTING_v151.md` (V581 – V585; v149 deleted), `docs/codebase/` (§2.161 in `workspace-candidates.md`, the pointer in §2.113, README §1 row, §2 summary, §3 row; `layout.md` the e2e entry), this protocol. SPEC, Handoff and UX copy unchanged (the behaviour fixed is the one they describe); their headers keep naming TESTING v150 until their next version (P3).

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security | No change of a request, a header or a right; the E2E helpers send the antiforgery header as before |
| Privacy (PRV-01, PRV-02) | J2 now checks in the browser that the internal note and the note on the tester stay out of S41 and S42 |
| No verdict (SIG) | Nothing shown changes; J2 checks that the procedure rows are not counted (CAT-17) |
| Accessibility | The fix makes R-PUB-02's focus real; every new state of J2 runs axe in both appearances; all controls reached with Tab and the arrows only |
| Edge cases | Matches of other projects' products in S35 step 1; the compact layouts below 600 px (K6 select, the list on S42); a route change that moves no focus forgets a late target; S34 tab switches are navigations of their own, so `lastSuccessfulNavigation()` is only reached when S34 creates the tab late |
| Figma | No screen changed; nothing to compare |

**Sorting of the review findings** (my own pass and an independent reviewer on the changed files; no finding above confidence 25):

| # | Finding | Sorting |
|---|---|---|
| R1 | Two page-changing navigations inside one render: the second's callback would find the first's late target consumed and focus the H1 (~25) | **Won't fix:** no screen navigates twice within one render; the H1 is the default anyway |
| R2 | A target asked for outside any navigation (S34a created again without one) would wait for the next route change, where the element is gone and the H1 is focused (~20) | **Won't fix:** harmless; S34a is re-created without a navigation only after a failed reload, which removes the outlet |
| R3 | Browser Back to an S34a entry opened from S35 focuses the test status again (`history.state`) | **No change needed:** the same before this change; the state belongs to that entry |
| R4 | `nextSearchTotal` could read a cancelled search answer (~20) | **Won't fix:** no spec step cancels a matching search; Playwright would fail loudly, not silently |
| R5 | `arrowToOption` matches by prefix; another evidence type starting with the same text would be chosen first (~15) | **Won't fix:** `fillEvidence` checks the card heading „Prüfnachweis n: {type}“ exactly, so a wrong choice fails the test instead of passing silently |
| R6 | „Beispiel Office“ and the empty search keep exact counts while J2's product exists (~20, trigram threshold) | **No change needed:** J2's product name has neither search text and its vendor is empty; both local runs, with J2 publishing on the same stack as `s40-search.spec.ts`, were green (whether they overlapped in time is not controlled). If CI ever shows it, the two counts move to `nextSearchTotal` too |
| R7 | (own run) S42 shows the assessments as a list on a narrow screen, not a table; the first assertion failed on mobile Chrome | **Fixed** in the test: the region „Einschätzung je Kriterium“ |

## 4. Checks

| Check | Result |
|---|---|
| `npx ng test` | 1488 passed, 0 failed (137 files; 3 new) |
| `npm run lint` (client) | clean |
| `npm run build:release` | complete, no warning |
| `e2e`: `npm run typecheck`, `npm run lint` | clean |
| E2E, local (Chromium, Firefox, mobile Chrome; §0) | the whole suite: 598 passed, 1 skipped, 1 failed — J2's S42 assertion on mobile Chrome (R7), fixed; then J2 on the three projects: 6 passed. The first run of J2 found the focus bug (deviation 1). A run while I edited client files failed through `ng serve`'s live reload and was repeated (not a finding). WebKit and mobile Safari: CI |
| .NET | no change; not run |
| `node scripts/check-invariants.mjs` | passed (TESTING v151) |
| `node scripts/check-figma-links.mjs` | 22 checked, 4 not built yet, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors (UX copy v58) |
| `node scripts/check-icons.mjs` | 0 errors |
| `reuse lint` | no new file; CI runs the full lint |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | The row „Im Produktverzeichnis“ with the linked product and its count, and S35 step 1 after a withdrawal (S8-15a P2, S8-14b P2) | S8-21 (D5 (a)) |
| P2 | Other pages read `currentNavigation()` while they are created (`criteria-select.ts`, `saved-list-page.ts`, `contributor-profile-page.ts`, `publish.ts`); no journey here checks whether each is created before its navigation ends. A page created by a parent's render — an outlet inside `@if`, as S34's — loses its state as S34a did | Check them when their screens are next touched; `docs/codebase/` §2.161 names the cause and the pattern of S01 and S34a |
| P3 | The headers of SPEC v2.93 and Handoff 1.60 name TESTING v150 (both unchanged here); ARCHITECTURE v140's header names an older TESTING too (S8-14b P6) | Their next version |
| P4 | `CLAUDE.md` is above its 40 000 characters on `main` (S8-15a P6); not changed here | S8-09 |
| P5 | WebKit and mobile Safari run J2 only in CI (no local WebKit) | — |
