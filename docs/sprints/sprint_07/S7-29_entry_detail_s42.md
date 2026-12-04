# S7-29 — Entry detail S42

> **Sprint:** 07 · **Task:** S7-29 (P2 stretch, 4 points; ROADMAP M6.6) · **Issues:** none
> **Requirements / invariants:** SPEC R-ENT-09 (and R-ENT-02 for the links of S41); no invariant changes status — **A11Y-01, A11Y-08, A11Y-09** gain the entry detail S42, **SIG-02, CAT-04, PUB-14, TEN-03** their part on S42. New versions `TESTING_v135.md` (V500 – V505; v133 deleted), `ARCHITECTURE_v128.md` (C216; v126 deleted), `ux_copy_procureaccess_v54.md` (U204 – U207, no new text; v52 deleted), SPEC v2.81, Handoff 1.54, Figma mapping 1.41, CODEBASE §2.143.
> **Status:** done — pull request #513 open (2026-12-04)
> **Scope:** the row of S7-29: the page `/eintraege/:id` with the full card, the table „Einschätzung je Kriterium“ in catalog order with its filter (a list of items below 600 px), the rating legend and the earlier versions; the public view against the entry's own scope, with a comparison list the comparison is added and labelled; the links of S41's cards to it (SPEC v2.79-3). Client only: no endpoint, no EF migration, no new package or project, no new UI text.
> **Owner decisions (2026-12-04, on the plan: „1a 2a 3a 4a“):** **D1 (a)** S42 compares with the list chosen in S41's compare select, remembered in memory while the tab is open — never in the address or browser storage; a direct link, a reload or another organisation shows the public view · **D2 (a)** with a list, the line `signals.fulfillment.title.config` names it above the table · **D3 (a)** the filter „Anzeigen“ offers every level as the frame, with a list also „Damals nicht im Katalog“; no row left → `criteria.list.emptyFilter` and the count announced (as S34b, U187) · **D4 (a)** „Eintrag ansehen“ (and K1's link) described by the card's publisher and date lines (`aria-describedby`), no new key.

## 0. Plan (written before the code)

- **Starting point:** `main` at 5ab8f8d7 (S7-28b merged, #512). The server answers the entry detail with versions, the table and the comparison (S7-27b); K1 – K4, `pa-entry-card`, `pa-rating-legend`, `pa-breadcrumb` exist; `check-figma-links.mjs` expects `features/directory/pages/entry-detail/entry-detail.ts` (`2132-3382`). Both frames looked at before building.
- **Build:** route, resolver and page S42; the table component; the remembered comparison; the links of S41's cards; Vitest, E2E, reflow.
- **Invariants:** no flip; the S42 parts of A11Y-01/08/09, SIG-02, CAT-04, PUB-14, TEN-03. **Migration:** none. **One session:** yes (split a = public page, b = comparison and links, only if needed — it was not).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The frames show no compare select on S42; SPEC R-ENT-09 and the Handoff say „with a comparison list (signed in)“ | Decision D1 (a) |
| F2 | The UX copy names a visually hidden context „von {{displayName}}, {{date}}“ for `directory.entry.view` without a key | Decision D4 (a); U207 |
| F3 | `signals.fulfillment.notCovered` holds a count („Damals nicht im Katalog: {{count}} Kriterien“), unusable as a filter option | `signals.fulfillment.notCovered.term` (U197) for the option and the table cell; U205 |
| F4 | The router does not count a query change as a new page (`PageTitleStrategy`: same primary path), and a resolver does not run again on it by default | `runGuardsAndResolvers: 'paramsOrQueryParamsChange'`; the page shows the new version and calls `focusPageHeading()` |
| F5 | The Handoff makes the intro the table's `<caption>`, but the frame places legend and select between intro and table | The intro stays a paragraph; the table is named by the H2 and described by the intro (Handoff 1.54 „S42 as built“) |
| F6 | First browser comparison: the page took the width of its content (no `inline-size: 100%` on the host, as S32 has), so the card stayed narrow — K2 above K1 at 1440 px, where the frame shows them side by side | Fixed: the host fills the column; compared again |
| F7 | The task prompt names `TECH_DEBT_v6.md`; the highest version is v7 | No issue of this task is listed in either |

## 2. Changes

**Route and loader** (`features/directory/pages/entry-detail/`)

- `/eintraege/:id` in `app.routes.ts` (lazy, public). `entry-detail.routing.ts`: `entryDetailResolver` with `runGuardsAndResolvers: 'paramsOrQueryParamsChange'`; `entry-detail-load.ts`: `versionParam` (a whole number from 1, else „Seite nicht gefunden“ without a request), `loadEntryDetail` (404/400 not found, else S80; with the remembered list the comparison first, then the public view, forgetting the list only when that succeeds).
- `models/directory.ts`: `ENTRY_PATH`, `entryPath()`, `ENTRY_VERSION_PARAM` (`fassung`), `ENTRY_ASSESSMENTS_FRAGMENT`. `models/product-page.ts`: `EntryDetail`, `EntryAssessment`, `EntryAssessmentValue`, `EntryVersionReference`. `DirectoryApiService.entry()`.

**Page** `entry-detail.ts|html|scss`: path, H1, title state, the notice of an earlier version with „Aktuelle Fassung ansehen“, the card (`placement="page"`), `pa-entry-assessments` when there are assessments, one link per other non-current version; another version focuses the H1; `#einschaetzung-je-kriterium` focuses the table's H2; another organisation reads the public view.

**Table** `components/entry-assessments/`: H2 (id = fragment), intro, the list line (D2 (a)), legend, filter (D3 (a)), `mat-table` from 600 px or a `<ul>` of H3 + `<dl>` below; the server's order kept; `notCovered` rows with `directory.entry.notCovered.rationale`.

**Comparison memory (D1 (a)):** `withDirectory()` `comparison` with `rememberComparison`, `comparedListIn`, `forgetComparison` (root store `clearUserData`); `state/compared-list.ts`. S41 remembers a comparison when it arrives, its resolver compares with the remembered list (`loadProductPage(…, configurationId, forget)`), the page keeps it until another organisation.

**Shared components:** `pa-entry-card` `placement` and `linked` (D4 (a)); K1 `details` link; K3 `headingLevel` 2 and the publisher line id `<labelId>-by`. S41's cards are `linked`.

**Tests**

- Vitest: `entry-detail.spec.ts` (12, through router and resolver), `entry-detail-load.spec.ts` (5), `entry-assessments.spec.ts` (8), `entry-card.spec.ts` (+3), `fulfillment-breakdown.spec.ts` (+5), `product-detail.spec.ts` (+3), `product-page-load.spec.ts` (+2), `with-directory.spec.ts` (+3), `directory-api.service.spec.ts` (+1) — INV-tagged as TESTING V500 – V504.
- E2E: `e2e/directory/s42-entry.spec.ts` (3 cases), S42 in `e2e/shell/reflow.spec.ts` (one axe run, legend open), `OFFICE_VENDOR_ENTRY` in `e2e/support/directory.ts`.

**Compared with the frames** `2054:2542` (1440 px) and `2132:3382` (360 px) side by side in a browser on the seeded directory (F6 fixed). Kept on purpose (Handoff 1.54 „S42 as built“): „Frühere Fassung vom … ansehen“ is a link, not a text button (U206); K2 without report line, link and age until O-33 (as S41); the intro is not the `<caption>` (F5); seeded versions have no rationales, so the column is empty there.

**Documents:** TESTING v135, ARCHITECTURE v128 (C216; §8.1 row), SPEC v2.81 (R-ENT-09), UX copy v54 (U204 – U207; the hint of `directory.entry.view`), Handoff 1.54 (§4.1, §4.8, §5.3), Figma mapping 1.41, CODEBASE §2.0, §2.143, §3. `CLAUDE.md` unchanged (no new rule; 39,999 characters).

## 3. Self-review (CLAUDE §6.7, §6.8)

Own pass over the staged diff with the code-review checklist (security, privacy, correctness, performance, a11y, product rules).

| # | Finding | Sorting |
|---|---|---|
| R1 | Privacy: can the private list id reach an address, the history or browser storage? | No: it lives in the store only; S41 and S42 put no list in their address; only the API request carries `configurationId`, which the server never caches (S7-27b). Sign-out and another account clear it (tested) |
| R2 | Tenancy: can S42 compare with a list of an organisation the user is no longer in? | No: `comparedList` answers only signed in and for the list's organisation; another organisation reads the public view (tested); the server refuses anyway (TEN-03) |
| R3 | Correctness: the compared read fails — is the entry then „not found“? | No: the public read follows; the list is forgotten only when that succeeds, so a deleted entry keeps the list (tested) |
| R4 | Correctness: a navigation inside S42 to a `?fassung=` the entry does not have keeps the tab title of the entry (the title strategy ignores a query change) | **Won't fix:** reachable only by typing the address, which loads the app anew; the page's own links name existing versions |
| R5 | A version with a higher number than the current one would be labelled „Frühere Fassung“ | **Open point 3:** cannot happen as the write paths stand |
| R6 | The H2 focus for `#einschaetzung-je-kriterium` waits for a `setTimeout` after the first render, so it follows the route change's H1 focus | **Won't fix:** documented in the code; tested in E2E (Chromium, Firefox, mobile Chrome) |
| R7 | Product rules: the table keeps the server's catalog order, no column sorts, no total or share anywhere; „Damals nicht im Katalog“ is its own value with its text, never „Nicht eingeschätzt“ | No finding (V501, V502) |
| R8 | A11y: heading levels (H1 → K3 H2 → K2/K1 H3; table H2 → items H3), the table named and described, the links described, 48 px link lines | No finding; axe in both appearances (component, E2E, reflow at 320 px) |
| R9 | Performance | No finding: one request per page load (two only after a failed comparison), computed signals |

## 4. Checks

| Check | Result |
|---|---|
| `npx ng test` (client) | green: 128 files, 1,359 tests |
| `npm run lint`, `npx ng build` | green |
| `e2e`: `npm run typecheck`, `npm run lint` | green |
| E2E against a private preview (PostgreSQL in tmpfs on 5434, API from the branch on 5010, `ng serve` on 4310): `directory/` and the reflow cases of S40 – S42 in Chromium, Firefox, mobile Chrome | green: 45 passed (WebKit only in CI) |
| `node scripts/check-invariants.mjs` | passed with TESTING v135 |
| `check-figma-links` (21 checked, 0 pending), `check-i18n` (UX copy v54), `check-icons` | green |
| `reuse lint-file` on the new files | compliant |
| .NET build and tests | not run: no server file changed; CI runs them |

## 5. Open points

1. **Comparison in E2E** (S7-28b open point 1): the seeded E2E organisation has no saved list and must not be changed; the comparison on S41 and S42 is covered by component tests through the router. A spec with an organisation of its own and a saved list remains a follow-up.
2. **S42 has no compare select** (D1 (a)): who opens S42 directly sees the public view. If testers miss it, the select of S41 could be reused there (a Handoff change).
3. **„Frühere Fassung“ for a version newer than the current one** (R5): only if a write path ever leaves a newer version not current.
4. **Earlier versions of an experience report** stay unreadable (S7-27b open point 2).
5. **`signals.fulfillment.unknown.explain`** and the time zone of displayed days stay as in S7-28a open points 2 and 4.
6. **`CLAUDE.md` is at 39,999 of 40,000 characters**; its state line does not name S7-28/S7-29 (no new rule).
