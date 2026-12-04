# S7-28b — Product page S41

> **Sprint:** 07 · **Task:** S7-28, part b (P2 stretch, 4 points with part a; ROADMAP M6.6) · **Issues:** #170 (L3) closed by this PR; #82 (Z3, R5) done here, R4 stays for sprint 08
> **Requirements / invariants:** SPEC R-ENT-01 – R-ENT-08, R-ENT-10; no invariant changes status — **SIG-09** gets its E part, SIG-12 and SIG-14 their place on the page, **A11Y-01, A11Y-08, A11Y-09** the product page S41, TEN-01 the list copies of the project list. New versions `TESTING_v134.md` (V494 – V499; v132 deleted), `ARCHITECTURE_v127.md` (C215; v125 deleted), `ux_copy_procureaccess_v53.md` (U201 – U203, no new text; v51 deleted), SPEC v2.80, Handoff 1.53, Figma mapping 1.40, CODEBASE §2.142.
> **Status:** done — pull request #512 open (2026-12-04)
> **Scope:** the rest of the row of S7-28 after part a (`S7-28a_signal_components.md`, open point 1): the page `/produkte/:id` with header facts, `directory.product.noVerdict`, the two channel sections, rows and cards, the experience reports, sort, the compare select, copy link; the results of S40 link to it; the project list names each project's list copy. No EF migration, no new package or project, no new UI text.
> **Owner decisions (2026-12-04, on the plan of S7-28: „1a 2a(i) 3a 4a 5a 6a“):** **2 (a)(i)** the project list answers each project's list-copy id; „active“ projects are those „Laufend“ · **3 (a)** S41 sorts by „Zuletzt veröffentlicht“ and „Name“ only, inside each section, reports included · **6 (a)** „Erfahrungsbericht schreiben“, „Eintrag ansehen“ only with S51 and S42. Decisions 1, 4, 5 and S7-28a (a) were applied in part a.

## 0. Plan (written before the code, in S7-28a)

- **Starting point:** `main` at deadfa0b (S7-28a merged, #511). K1 – K4, entry row, entry card and report card exist without a page.
- **Build:** the server field `criteriaListId` of the project list; the page, its route, loader and API calls; the S40 link; E2E and reflow; the comparison with the frames in a browser.
- **Invariants:** no flip; SIG-09 E part. **Tests:** integration (the project list), Vitest (page, rules, loader, API, S40 result), E2E (S41, reflow).
- **Migration:** none. **One session:** yes.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The link from a project to its copy is stored on the copy, in Configurator (S6-12 D1 (a)); the project list did not name it, and `IProjectCriteriaLists` read one project at a time | New `FindOfProjectsAsync(projectIds)` on the existing contract: one read for the whole list, no new dependency (C215) |
| F2 | `Project` (the detail answer) extended `ProjectSummary`; the detail answer has `criteriaList`, not the new id | `Project` extends `Omit<ProjectSummary, 'criteriaListId'>` |
| F3 | Only `directory.product.vendor` and `.reports` were i18n areas, so the page's other keys were not in `de.json` (found by the page's first test run) | `AREAS` take `directory.product` whole |
| F4 | `mat-select` shows nothing for the value `null` unless `canSelectNullableOptions` is set; „Keine“ is `null` | The input is set; a test checks „Keine“ is shown at the start and after a failed comparison |
| F5 | The UX copy had no text for a refused clipboard on S41 | `criteria.share.copyFailed` (same case as S15) with the address below it; recorded as U202, no new text |
| F6 | At 320 px K1's rows wrapped their count onto a line of its own: S7-28a put `flex-wrap` on every row for the eighth one | Only the eighth row wraps (a grid); found in the browser comparison |
| F7 | The local root partition has 443 MB free: no E2E image build (TD-74) | A private preview without images (PostgreSQL in tmpfs on 5434, the API with `dotnet run` on 5010, `ng serve` on 4310) for the E2E run and the screenshots |

## 2. Changes

**Server** (Workspace, Configurator contract)

- `ProjectSummaryResponse.CriteriaListId`; `ProjectService.ListAsync` reads the copies through `IProjectCriteriaLists.FindOfProjectsAsync` once; endpoint description updated.
- `Configurator.Contracts/Configurations/IProjectCriteriaLists.FindOfProjectsAsync`, implemented in `Configurator/Configurations/ProjectCriteriaLists.cs`.

**Client**

- Route `/produkte/:id` → `features/directory/pages/product-detail/` (`product-detail.routing.ts`, `product-page-load.ts`, `product-page-rules.ts`, `product-detail.ts|html|scss`); `productPath()`; `DirectoryApiService.product()` and `.entries()`.
- `pa-product-result`: the name links to S41.
- `ProjectSummary.criteriaListId`; `withWorkspace` keeps it when it patches a summary.
- K1: only the eighth row wraps; K2 and K1 side by side keep their own height.
- `check-i18n.mjs` `AREAS`: `directory.product`.

**Tests**

- Integration: `ProjectCriteriaListTests` „INV:TEN-01 `List_ProjectsWithAndWithoutCopy_NameTheIdOfTheCurrentCopyOnly`“; `ProjectEndpointsTests` with `criteriaListId: null`.
- Vitest: `product-detail.spec.ts` (17), `product-page-rules.spec.ts` (5), `product-page-load.spec.ts` (3), `directory-api.service.spec.ts` (+2), `product-result.spec.ts` (link); workspace specs follow the new field.
- E2E: `e2e/directory/s41-product.spec.ts` (3 cases), S41 in `e2e/shell/reflow.spec.ts`, facts in `e2e/support/directory.ts`.

**Compared with the frames** `2025:676` (1440 px) and `2039:2139` (320 px) side by side in a browser with an open card. Kept on purpose (Handoff 1.53 „S41 as built“): the copy button below the counts; the login hint in place of the compare select; two sort options; every card starts closed; no „Erfahrungsbericht schreiben“ and no „Eintrag ansehen“; the counts label first; K2 says „Kein Konformitätsbericht angegeben“.

**Documents:** TESTING v134, ARCHITECTURE v127 (C215, §7.2 list), SPEC v2.80 (R-ENT-04, R-ENT-05, R-ENT-10), UX copy v53, Handoff 1.53, Figma mapping 1.40, CODEBASE §2.0, §2.142, §3. `CLAUDE.md` unchanged (no new rule).

## 3. Self-review (CLAUDE §6.7, §6.8)

Own pass over the diff with the code-review checklist.

| # | Finding | Sorting |
|---|---|---|
| R1 | Security / tenancy: the copy ids come through Configurator's organisation filter; a member of B gets no project or copy of A (tested); the comparison itself stays the server's check (TEN-03, S7-27b) | No finding |
| R2 | N+1: the project list reads all copies in one query; the page reads product and entries side by side, the compare options in two requests | No finding |
| R3 | Correctness: a comparison answer arriving after another choice — the previous read is unsubscribed (HTTP cancelled) and the loading counter is decremented once per read (tested) | No finding |
| R4 | Correctness: a failed comparison read leaves „Keine“ shown? `canSelectNullableOptions` (F4) | Fixed in this PR (test) |
| R5 | A11y: several open cards repeat the names of their regions („Welche Nachweise gibt es?“) — axe's `landmark-unique` is best practice, not WCAG (S7-28a R4) | **Follow-up:** describe each card's regions by its source, if a tester finds the landmark list unclear (open point 3) |
| R6 | A11y: the row's `aria-controls` must resolve (S7-28a R5) | Done: the card stays in the DOM in a `div[hidden]` |
| R7 | A failed read of the compare options shows the interceptor's general notice on page load for a signed-in user | **Won't fix:** the select then offers „Keine“ only, and the failure is real; as S32's list read |
| R8 | The website link opens in the same tab, as the UX copy says (7f R3) | No finding |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …`, `dotnet format --verify-no-changes` | green |
| `dotnet test --solution ProcureAccess.sln` | green: 2,736 tests, 0 failed |
| `npx ng test` (client) | green: 125 files, 1,317 tests (after the K1 fix) |
| `npm run lint`, `npm run build:release` | green |
| E2E against the private preview (F7): `directory/s40-search.spec.ts`, `directory/s41-product.spec.ts` in Chromium, Firefox, mobile Chrome; reflow S40 and S41 in Chromium and Firefox | green: 27 + 4 (WebKit only in CI) |
| `node scripts/check-invariants.mjs` | passed with TESTING v134 |
| `check-figma-links` (20 checked), `check-i18n`, `check-icons` | green |
| `reuse lint-file` on the new files | compliant |

## 5. Open points

1. **Comparison in E2E:** the seeded E2E organisation must not be changed, and it has no saved list; the compare select is covered by component tests. A spec with an organisation of its own (`e2e/support/accounts.ts`) and a saved list could follow with S7-29, which compares too.
2. **#82** keeps R4 (the `withProducts` race), which goes with the legacy store in sprint 08; Z3/R5 are covered by the S41 page test of a late comparison answer.
3. **Repeated region names** with several open cards (R5).
4. **Legacy `/product/:id`** and `withProducts()`/`withFavorites()` stay until sprint 08 (M6.6d); nothing links them.
5. **„Zu einem Projekt hinzufügen“** (R-ENT-11) is sprint 08.
6. **`signals.fulfillment.unknown.explain`**, the time zone of displayed days and the eight zeros of a list without requirement criteria stay as in S7-28a open points 2 – 4.
7. **`SPRINT_07.md` and `TASK_PROMPTS.md`** name S7-28 as one task; proposal: the close-out records the split a / b.
