# S7-28a — Product page S41: the domain components K1 – K4, entry row, entry card and report card

> **Sprint:** 07 · **Task:** S7-28, part a (P2 stretch, 4 points; ROADMAP M6.6) · **Issues:** #170 (L3), #82 (Z3, R5) — both stay open for part b
> **Requirements / invariants:** SPEC R-ENT-01 – R-ENT-03, R-ENT-06 – R-ENT-08 (component parts); **SIG-08, SIG-09** (component part) and **SIG-11** flipped to `active`; SIG-03, SIG-12, SIG-14, PUB-11, PUB-14 gain their component part. New versions `TESTING_v133.md` (V488 – V493; v131 deleted), `ux_copy_procureaccess_v52.md` (U197 – U200; v50 deleted), SPEC v2.79, Handoff 1.52, Figma mapping 1.39, CODEBASE §2.141.
> **Status:** done — pull request #511 open (2026-12-04)
> **Scope:** the client components the product page S41 is built from — K1 in the directory scopes, K2, K3, K4, `pa-entry-row`, `pa-entry-card`, the report card — with their component tests. No page, no route, no API call, no store, no server change, no EF migration, no new package or project.
> **Owner decisions (2026-12-04, on the plan: „1a 2a(i) 3a 4a 5a 6a“, and S7-28a (a)):** **1 (a)** the task is split: a = the components, b = the page S41 · **2 (a)(i)** the project list answers each project's list-copy id; „active“ = „Laufend“ (part b) · **3 (a)** S41 sorts by „Zuletzt veröffentlicht“ and „Name“ only, inside each section, reports included (part b) · **4 (a)** new keys `directory.product.reports.at` and `.version` with the frame's wording · **5 (a)** K2 and the row say „Kein Konformitätsbericht angegeben“ until O-33 · **6 (a)** „Eintrag ansehen“, „Einschätzung je Kriterium anzeigen“ and „Erfahrungsbericht schreiben“ only with their screens · **S7-28a (a)** new term key `signals.fulfillment.notCovered.term` „Damals nicht im Katalog“ for K1's eighth row.

## 0. Plan (written before the code)

- **Starting point:** `main` at 301571bf (S7-27b merged, #510). The server answers the product page, its entries and the comparison; the client has S40 and K1 in the workspace scope only.
- **Build (part a):** K1 directory scopes, K2, K3, K4, entry row, entry card, report card; UX copy v52 for the three new keys.
- **Invariants:** SIG-08, SIG-09 (component part), SIG-11 `active`. **Tests:** Vitest with Angular Testing Library and axe.
- **Migration:** none. **One session:** part a yes; the page is part b.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | K1's seven rows are term `assessment.value.*` + value `signals.fulfillment.count` (S6-16 D7 (a)); for the eighth row the UX copy had only the combined `signals.fulfillment.notCovered` | Decision S7-28a (a): new term key (U197) |
| F2 | The frames show „Genutzte Hilfsmittel: …“ and „genutzte Version …“ in the report card; the UX copy had only the form labels | Decision 4 (a): two new keys (U198) |
| F3 | K2's report fields cannot be filled until `ConformanceReport` (O-33); the frames show „Kein Konformitätsbericht“ | Decision 5 (a): `signals.documentation.report.no` in K2 and the row (U199) |
| F4 | K1's section had no accessible name because of the Firefox crash (TESTING V229); V412 retired the workarounds since the axe helper avoids the crash | K1 and K2 are named regions in every scope (V492), as SIG-09 asks |
| F5 | The UX copy says a missing tester, date or context part is left out with its separator; the texts hold the separators | `omitMissing()` removes an unfilled placeholder with its label and separator, so the wording stays in the UX copy |
| F6 | The task prompt names `TECH_DEBT_v6.md`; the highest version is v7 | Read v7 (#170, #82 unchanged there) |

## 2. Changes

**Shared signals** (`CLIENT/CLIENT.ProcureAccess/src/app/shared/components/signals/`)

- `signals.ts`: the wire values of SPEC §8.15 (`SourceChannel`, `ContributorKind`, `EvidenceKind`, `TestEvidenceSummary`), `channelLabelKey`, `OWN_TEST_KEY`. `omit-missing.ts`: `omitMissing`, `filledOnly`.
- K1 `fulfillment-breakdown/`: scopes `public` and `configuration` — eight rows, the eighth in its own block with its explanation above 0, the release line when entry and list differ, `signals.fulfillment.none` for `counts: null`; every scope a named `<section>`.
- K2 `documentation-signal/`, K3 `source-label/`, K4 `tested-status/` (new), each with `@figma`, `@spec`, `@invariants`.

**Directory** (`src/app/features/directory/`)

- `models/product-page.ts`: the types of the product page answers. `components/entry-context.ts`: the context line.
- `components/entry-row/` `pa-entry-row`, `components/entry-card/` `pa-entry-card`, `components/report-card/` `pa-report-card` (no Figma component; part of the S41 frames).
- `testing/product-page-fixtures.ts`: entries and a report after the S41 frame.
- `shared/date/published-day.ts`: the day of an API date-time; `pa-product-result` uses it instead of its own formatter.

**Texts:** UX copy v52 (U197 – U200); `check-i18n.mjs` `AREAS` take `signals`, `directory.entry`, `directory.product.reports`, `contribute.report.typeNote`; `de.json` written by `check-i18n.mjs --write` (57 keys).

**Tests:** `fulfillment-breakdown.spec.ts` (rewritten, 11 cases), `documentation-signal.spec.ts`, `source-label.spec.ts`, `tested-status.spec.ts`, `entry-row.spec.ts`, `entry-card.spec.ts`, `report-card.spec.ts`, `omit-missing.spec.ts` — 57 cases, INV-tagged as TESTING V488 – V491.

**Documents:** TESTING v133, UX copy v52, SPEC v2.79 (R-ENT-02, R-ENT-06), Handoff 1.52 (§4.1 – §4.4, §4.7, §4.8, §5.2 S41 „as built“), Figma mapping 1.39, CODEBASE §2.0, §2.141, §3. `CLAUDE.md` unchanged (no new rule; 39,999 characters).

**Compared with the frames** `2014:341`, `2013:233`, `2010:348`, `2009:103`, `2033:616`, `2015:378` and S41 `2025:676` / `2039:2139` by structure (the components have no route yet; the side-by-side comparison in a browser comes with the page in part b). Differences kept on purpose: K2's report line and no report link (5 (a)); „Art der Prüfung“ left out without evidence (UX copy) where the frame shows „keine Angabe“; no „Eintrag ansehen“ and „Einschätzung je Kriterium anzeigen“ (6 (a)); the row's counts label first („Erfüllt: 51“, U54) where the frames show „51 erfüllt“; the narrow row keeps „Geprüft“ above its value like the other facts (the frame's colon would be text added by CSS).

## 3. Self-review (CLAUDE §6.7, §6.8)

Own pass over the diff with the code-review checklist (security, correctness, performance, edge cases, a11y, product rules).

| # | Finding | Sorting |
|---|---|---|
| R1 | Security: display names, narrative and notes are shown only through Angular interpolation (escaped), never `innerHTML`; `omitMissing` works on the translated text | No finding |
| R2 | Correctness: a value with a comma or dash („Müller, Schmidt“) next to a dropped part | No finding: the pattern stops at a separator inside a value (tested with „Website, App“) |
| R3 | Product rules: no input of K1 or the row can produce a total, share, grouping or colour; K2 and K1 are sibling sections; K4 takes a boolean; the report card has no K1, K2 or K4 | No finding (tests V488 – V491) |
| R4 | A11y: with several expanded cards on S41 the regions repeat their names („Welche Nachweise gibt es?“ per card); axe's `landmark-unique` is best practice, not a WCAG rule of the gate | **Follow-up, part b:** if the page lets several cards open at once, describe each card's regions by its source |
| R5 | A11y: the row's `aria-controls` names the card the page renders after it | **Part b:** the page keeps the card in the DOM, hidden while collapsed |
| R6 | Dates are formatted in the browser's time zone, as on S40, not in 🔧 `App:TimeZone` | **Won't fix here:** the same rule as S40; open point 4 |
| R7 | Performance | No finding: pure components, no request, computed signals only |

## 4. Checks

| Check | Result |
|---|---|
| `npx ng test` (client) | green: 122 files, 1,290 tests |
| `npm run lint` | green |
| `npm run build:release` | green |
| `node scripts/check-invariants.mjs` | passed with TESTING v133 |
| `node scripts/check-figma-links.mjs` | green: 19 checked, 7 not built yet, 0 pending |
| `node scripts/check-i18n.mjs` | green (UX copy v52) |
| `node scripts/check-icons.mjs` | green (no new icon) |
| `reuse lint-file` on the new files (Docker image) | compliant |
| .NET build and tests, E2E | not run: no server or E2E file changed; CI runs them. The S34 E2E specs query K1 by `dt`/`dd`, which did not change |

## 5. Open points

1. **Part b (S7-28b, next session):** the page `/produkte/:id` (header facts, `directory.product.noVerdict`, two H2 sections with their empty texts, rows and cards, sort per decision 3 (a), compare select per decision 2 (a)(i) with the list-copy id in the project list, the legend, staleness, copy link, page title), the S40 name as a link, S41 in `reflow.spec.ts` with axe in both appearances (the E part of SIG-09, A11Y-01, A11Y-09), the browser comparison with the frames, #170 and #82 (Z3/R5); R4 and R5 above.
2. **`signals.fulfillment.unknown.explain`** („Erklärung (eingeklappt)“) is not shown: the UX copy has no text for the toggle that would reveal it, and the frames show none. Proposal: a key in a later UX copy round, or drop the text.
3. **A list without requirement criteria** compares to eight zeros (S7-27b open point 4); K1 shows them as they are. No new key.
4. **Time zone of displayed days:** S40 and these components format API date-times in the browser's time zone; the server's days are 🔧 `App:TimeZone` (S7-16). Proposal: one shared formatter with `Europe/Berlin` from the API's settings, in a later polish task.
5. **`CLAUDE.md` is at 39,999 of 40,000 characters**; its state line does not name S7-27/S7-28 (unchanged, no new rule).
6. **`SPRINT_07.md` and `TASK_PROMPTS.md`** name S7-28 as one task; proposal: the close-out records the split a / b (as for S7-27).
