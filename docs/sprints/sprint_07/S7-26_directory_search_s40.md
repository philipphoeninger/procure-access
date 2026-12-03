# S7-26 — Directory search S40

> **Sprint:** 07 · **Task:** S7-26 (4 points; ROADMAP M6.5) · **Issues:** #170 (L2, product list), #82 (Z1)
> **Requirements / invariants:** SPEC R-DIR-01 – R-DIR-07 (client part; the server part is S7-25); **A11Y-01** and **A11Y-09** gain S40 (both already `active`); DIR-01 and DIR-02 stay server invariants (the client sends only values the catalog offers). No invariant changes status. New versions `TESTING_v131.md` (V479 – V481; v129 deleted), `ARCHITECTURE_v125.md` (C213; v123 deleted) — renumbered after the merge of S7-27a (#509), which took v130 / V471 – V478 and v124 / C212, `ux_copy_procureaccess_v51.md` (U195, U196; v49 deleted), Handoff 1.51, Figma mapping 1.38
> **Status:** done — pull request #508 open (2026-12-03); what is left is recorded on #170 and #82
> **Scope:** exactly the row of S7-26: the slice `withDirectory()`, S40 at `/produkte` with search field (300 ms, previous request cancelled), filters in layer order with the exclusions of S10, filters, sort and page in the URL query, the count shown and announced, the notice, `pa-product-result`, `mat-paginator` above 20, the empty state; „Produkte“ in the header (and on the start page) leads to S40, the legacy list is no longer linked but its code stays (sprint 08, M6.6d). No backend change, no EF migration, no new package or project.
> **Owner decisions (2026-12-03, on the plan; all as recommended):** **1 (a)** the product name of a result is text without a link until S41 exists — the legacy detail `/product/:id` cannot show a directory product (numeric legacy ids, directory GUIDs) · **2 (a)** „Produkt vorschlagen“ is hidden until S52 · **3 (a)** new keys `common.paginator.first|previous|next|last|range` with the proposed wording, the page size fixed and hidden (UX copy v51 U195) · **4 (a)** „Filter und Sortierung ({{count}} aktiv)“ counts the filters only — use case, app types, procedures, one channel — never the sort.

## 0. Plan (written before the code)

- **Starting point:** `main` at b32502c8 (S7-24 #507, S7-25 #504, S7-18 #505 merged). Server search and seeded directory (25 products) exist; the client had no `features/directory`, no `withDirectory()`, no `directory` area in `check-i18n.mjs`; „Produkte“ in the header and the start-page card linked the legacy `/products`.
- **Build:** models, API service, slice, S40 page, `pa-product-result`, navigation; tests on every level the change touches. **Invariants:** none flips; S40 joins A11Y-09 and A11Y-01. **Migration:** none. **One session:** yes, with the split „a: search, URL, results / b: filters and disclosure“ in reserve — not needed.
- **Figma:** the three frames looked at before building (`2053:2051`, `2134:2905`, `2142:3850`).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The sprint row asks to link a result to the legacy detail „or to nothing“. Legacy products have numeric ids from the legacy tables; directory products are `SoftwareProduct` GUIDs — different data | Decision 1 (a): the name is an H2 without a link; S7-28 makes it the link to `/produkte/:id` |
| F2 | `mat-paginator` brings English labels; the UX copy had no keys for them (CLAUDE §6.5) | Decision 3 (a): UX copy v51 U195, `TranslatedPaginatorIntl` |
| F3 | R-DIR-07 links the empty state to S52, which comes in sprint 08 | Decision 2 (a): hidden; U196 records it |
| F4 | „Mit Konformitätsbericht“ is not offered until `ConformanceReport` exists (SPEC v2.76-2, O-33) | Left out, as S7-25 decided |
| F5 | The UX copy note of `directory.result.vendorLine` covers „no app types“ (`directory.product.vendor`) but not „no vendor“; the server answers `vendor: null` for „Beispiel Office Pro“ | Without a vendor the line shows only the app type names (catalog text, no new key); without both it is left out. Recorded in Handoff 1.51 |
| F6 | The Handoff's breakpoint for the filter row is 840 px of **container** width; a CSS container query that overrides the `hidden` attribute is invisible to jsdom and fragile | The page measures its own width (`ResizeObserver`, the 600 px viewport signal as fallback) and drives the toggle, the panel's `hidden` and the place of the sort from one signal |
| F7 | `CLAUDE.md` on `main` is 40 087 characters, above its own limit of 40 000 (S7-25 left it at 39 852; the merge of S7-24 crossed it) | Not changed by this task (no rule changes); open point 2 |

## 2. Changes

| File | Change |
|---|---|
| `CLIENT/…/features/directory/models/directory.ts` | New, import-free: `DIRECTORY_PATH = 'produkte'`, sorts, test kinds, page size 20, debounce 300 ms, throttle 1 s, search limit 200, `DirectoryQuery`, `DirectoryProductSummary`, `DirectorySearchResponse` (SPEC §8.14) |
| `…/directory/state/directory-query.ts` (+ spec) | New: `queryFromParams` / `paramsFromQuery` (URL only what differs from the default; unusable values left out), `sameQuery`, `activeFilterCount` (decision 4 (a)), `channelOf` |
| `…/directory/services/api/directory-api.service.ts` (+ spec) | New: `search(query)` as an Observable with the parameter names of §8.14; unsubscribing cancels the request |
| `…/directory/state/with-directory.ts` (+ spec) | New slice `withDirectory()`: `searchDirectory` (cancels the running search, keeps the previous result while loading), `loadDirectoryOptions` (catalog filter options once per selection; 404 = no active release) |
| `…/core/state/app.store.ts` | `withDirectory()` after `withWorkspace()` |
| `…/directory/pages/product-search/` (+ spec) | New S40 `ProductSearch` (`@figma` 2134-2905, 2053-2051, 2142-3850): the URL query is the state (`apply` writes it, `follow` searches it), the catalog check with resets and their announcement, the use-case combobox, the multi-selects with excluded options, the origin checkboxes, the disclosure below 840 px page width, the sort in one template, the count, the notice, the list, the paginator, the empty state, S80 on failure |
| `…/directory/components/product-result/` (+ spec) | New `pa-product-result` (`@figma` 2053-593): facts only, name without a link (decision 1 (a)) |
| `…/shared/paginator/translated-paginator-intl.ts` (+ spec) | New: German `mat-paginator` labels from `common.paginator.*` |
| `…/app.routes.ts` | Route `/produkte` (lazy, `pageTitle.directory`); comment on the legacy `/products`, `/product/:id` |
| `…/layout/main-nav/*`, `…/pages/home/*`, `…/testing/shell-test-doubles.ts` | „Produkte“ and the start-page card link `/produkte`; specs follow |
| `…/styles/main.scss` | The chosen values of the S40 filter selects wrap (no truncation at 320 px) |
| `CLIENT/…/public/i18n/de.json`, `scripts/check-i18n.mjs` | `AREAS` gains the S40 keys of `directory.*` and `directory.product.vendor`; `--write` from UX copy v51 |
| `e2e/directory/s40-search.spec.ts`, `e2e/support/directory.ts` | New: keyboard spec with axe in both appearances; the seeded facts (25 products, „Quarkwerk“, „Beispiel Office“, „HR-Anwendung“) named after `TestDirectoryData.cs` (S7-24 open point 6) |
| `e2e/shell/reflow.spec.ts` | S40 at 320 px: open disclosure with two app types, results, paginator; one axe run |
| `docs/ux_copy_procureaccess_v51.md` | U195 (paginator keys), U196 (suggest hidden until S52); v49 deleted |
| `docs/TESTING_v131.md` | V479 – V481; v129 deleted |
| `docs/ARCHITECTURE_v125.md` | C213, §8.1 `withDirectory()` as built; v123 deleted |
| `docs/design_handoff_procureaccess_v1.md` | 1.51: §5.3 „S40 as built“ |
| `docs/figma_code_mapping_procureaccess_v1.md` | 1.38: S40 and `pa-product-result` built, the differences kept |
| `docs/CODEBASE_v1.md` | §2.0 entry, new §2.139, §3 layout |

`TECHNICAL.md`: nothing for an operator (no setting, no endpoint). `CLAUDE.md`: unchanged (no rule, command or convention across the codebase; see F7). SPEC: unchanged — the decisions are recorded in the UX copy, the Handoff and here.

**Compared with Figma** (before building and before pushing; a private preview on other ports — throwaway PostgreSQL on tmpfs, the API of this branch in `Development` with T.1 and the seeded directory, `ng serve` — never the E2E stack): 1440 px with „HR-Anwendung“ against `2142:3850` and 360 px with the disclosure open against `2134:2905` match in structure, order and wording (search; use case, app type, procedure in one row; origin; count left, sort right; one notice with two paragraphs; the cards with vendor line, entries, use-case line, date). Kept on purpose: no link on the name, no „Mit Konformitätsbericht“, no „Produkt vorschlagen“, no „Beitragen“ in the header. Also looked at: the empty state, the dark appearance, 320 × 256 — no sideways scrolling in any of them; at 320 px the chosen app types were cut off („Website oder Webanwendu…“), fixed in `main.scss` (R4).

## 3. Self-review (CLAUDE §6.7, §6.8)

`/engineering:code-review` on the diff plus the checklist. Sorting:

| # | Finding | Sorting |
|---|---|---|
| R1 | Correctness: after an option of „Verwendungszweck“ was chosen, Material closes the panel before the URL has changed, so `onUseCasePanelClosed` put the **previous** use case back into the field until the search followed (a visible flicker and a value change a screen reader may read) | **Fixed** — a chosen option stays; two tests (the new one fails against the old code, checked by mutating the fix away) |
| R2 | Correctness: `.pa-product-search__filters { display: flex }` beats the browser's `[hidden] { display: none }`, so the closed disclosure would have stayed open in every browser (jsdom does not apply the stylesheet) | **Fixed** before the first commit — `&[hidden] { display: none }` |
| R3 | Correctness / a11y: with the row opened only by a container query over `hidden`, jsdom showed the wide layout closed; CSS and template could disagree | **Fixed** — one measured signal `containerWide` drives toggle, `hidden`, sort place and layout class (F6) |
| R4 | A11y: the chosen values of a filter select were cut off with an ellipsis at 320 px (CLAUDE §9: no truncation) | **Fixed** — they wrap (`styles/main.scss`, scoped to the S40 fields) |
| R5 | Security: URL values reach the API only through `HttpParams` (encoded), the text at most 200 characters; everything is rendered by interpolation; directory data is public and the slice holds nothing of a user | No finding |
| R6 | Requests: a filter change reads the catalog's filter options up to twice (the new selection, then after a dropped app type) and searches once; options are kept per selection, the answers are public and cacheable | **Won't fix** — a handful of cached GETs per deliberate change |
| R7 | Each toggle in an open multi-select applies at once and adds a history entry, so back steps through each chosen app type | **Won't fix** — „filters apply immediately“ and „back button works“ (R-DIR-02, R-DIR-03) as specified; the typed text replaces its entry, so typing does not fill the history |
| R8 | A failed read of the filter options keeps a link's filters; an excluded combination then answers 400 and the page shows S80 | **Won't fix** — needs a failing catalog read and a crafted link; the server stays authoritative |
| R9 | A page beyond the last with no result at all (`?q=Quarkwerk&page=3`) keeps its `page` in the URL and shows the empty state | **Won't fix** — correct result, nothing to page to |
| R11 | Two E2E tests of the shell still expected „Produkte“ to lead to `/products`; the unit specs had been updated, `e2e/` was not searched for the old target. Found by CI (check 9) | **Fixed** — both point to `/produkte`; `e2e/smoke/stack.spec.ts` opens the legacy list by address on purpose and stays until sprint 08 |
| R10 | The count line is not a live region itself; the count is announced through `A11yAnnouncerService` (CLAUDE §9) with a throttle, the paginator's range through its own region | By design |

No correctness or security finding is open; one review round.

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `npm run lint` (client) | ✅ |
| 2 | `ng build` (development) and `npm run build:release` | ✅ no warning; S40 a lazy chunk of 112 kB (development build) |
| 3 | Vitest (`ng test`), whole client | ✅ 115 files, 1244 tests (52 of them in `features/directory`, 2 in `shared/paginator`) |
| 4 | `e2e`: `npm run typecheck`, `npm run lint` | ✅ |
| 5 | E2E (Playwright) | **not run locally** — another session used the local E2E stack (owner instruction); a run of the new specs against the private preview was also refused by the session's permission rules. **CI is the first run** of `e2e/directory/s40-search.spec.ts` and the S40 case of `reflow.spec.ts` |
| 6 | `node scripts/check-invariants.mjs` (reads `TESTING_v131.md`), `check-figma-links` (14 checked, `pa-product-result` and S40 among them), `check-i18n`, `check-icons` | ✅ all four |
| 7 | REUSE: `reuse lint-file` (Docker) on the 23 new files — in a worktree the full `reuse lint` cannot read `.gitignore`; CI runs it on a normal checkout | ✅ compliant |
| 8 | Backend (`dotnet`) | not run: no backend file changed |
| 9 | CI, first run (3f852eaa) | ❌ E2E only, in all five browsers: the new S40 spec and the S40 reflow case passed, but two older tests still expected the legacy target of „Produkte“ — `shell/shell.spec.ts` (current page in the main navigation, opened `/products`) and `shell/start-and-error-pages.spec.ts` (the start-page card, URL `/products`). Both now use `/produkte` (R11); every other stage green |
| 10 | Merge of `main` (S7-27a, #509), which had taken `ARCHITECTURE_v124.md` / C212, `TESTING_v130.md` / V471 – V478 and CODEBASE §2.138: this task's versions are renumbered to `ARCHITECTURE_v125.md` / C213, `TESTING_v131.md` / V479 – V481 and §2.139; no code conflict (S7-27a changed the server only). The pull request had no CI run while it conflicted | ✅ invariant gate, Figma links, i18n, client build and the directory specs run again |

## 5. Open points

1. **E2E only in CI** (check 5). If CI finds a timing issue in the new spec, the helpers of `e2e/support/keyboard.ts` and `combobox.ts` are already used; the spec only reads the seeded directory.
2. **`CLAUDE.md` is 40 234 characters** on `main` after S7-27a (40 087 at the start of this task, F7), above its own limit. The next task that touches it should move a paragraph to CODEBASE (e.g. the long „Rules of the built code“ items of §3 that describe one area).
3. **No text for „no use case matches“ in S40.** The combobox shows an empty list and announces „0 Treffer“ (`criteria.select.step1.matches`, reused from S10); S10's `criteria.select.step1.noMatch` names „Keiner davon passt“, which S40 does not have. Proposed key `directory.filter.useCase.noMatch` „Kein Verwendungszweck passt zu „{{query}}“.“ — an owner decision (UX copy).
4. **The name becomes a link with S41** (S7-28), and „Produkt vorschlagen“ appears with S52 (sprint 08).
5. **Legacy product screens** (`/products`, `/product/:id`, `withProducts()`, `withFavorites()`) stay until sprint 08 (M6.6d, risk R8). The root store still reads the legacy products at every app start (`init()` → `loadProducts()`); that read goes with them.
6. **#170:** L2 (the product list) is replaced by S40, which is in `reflow.spec.ts` at 320 px; **L3** (the legacy detail's English alternative text) stays for S41 (S7-28). Recorded on the issue.
7. **#82:** **Z1** is replaced: the legacy `ProductsList` is no longer linked, and S40's „an answer that arrives after the page was created“ covers the zoneless case for the new list; the new slice has its own race tests. **Z3/R5** (`ProductDetails`) stay for S41; **R4** (the `withProducts` race) goes with the legacy store in sprint 08. Recorded on the issue.
8. **Rate limit of the public search** (S7-25 open point 3) unchanged.
9. **The root partition** of the development machine is at 99 % (443 MB free); the worktree is on `/home`. A local E2E stack build may not fit (memory note, TD-74).
