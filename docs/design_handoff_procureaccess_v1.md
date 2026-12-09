# ProcureAccess — Design Handoff (step 7g)

> **Status:** v1.63 (2026-12-09, S8-16b: §5.3 new row „S52 as built“ — the form card of S51 with three fields, the confirmation in place of the form — and „Produkt vorschlagen“ in the empty state of S40; owner decisions S8-16 3 (a), 6 (a), 7 (a); the sources name TESTING v157 and SPEC v2.99) — v1.62 (2026-12-09, S8-18b: §5.3 new row „S53 as built“ — the list „Meine Beiträge“ with `pa-contribution-item` as in Figma `2056:2334` and `2056:593`, the S36 text per kind, „Beitragen“ in every header state, the link to S50 below the list; §4.10 notes what is built; owner decisions S8-18 D1 (a) – D3 (a) and S8-18b 1 (a) – 4 (a)) · v1.61 (2026-12-09, S8-16a: §5.3 new row „S51 as built“ — signed in only, the profile choice, the questions above the fields, the criteria list grouped by product part with „Allgemeine Kriterien“ first, the error notice, the thanks on S41 — and „Erfahrungsbericht schreiben“ on S41; owner decisions S8-16 1 (a) – 8 (a); the sources name UX copy v59, ARCHITECTURE v144, TESTING v155 and SPEC v2.97) — v1.60 (2026-12-08, S8-15a: §5.3 new row „S34 with an entry, S35 updating and S36 as built“ — the card „Veröffentlichung“, „Eintrag aktualisieren“ in the title row as in Figma `2097:2627`, S35 with the profile fixed, the withdrawal dialog S36 and the note of a removal; owner decisions S8-15 D1 – D5; the sources name UX copy v58, ARCHITECTURE v140, TESTING v150 and SPEC v2.93) — v1.59 (2026-12-08, S8-14b: §5.3 new row „S35 as built“ — blocked states, the four steps, the way back from S34b, the success page —; the rows „S34 as built“ and „S34a as built“ gain the publish button and the focus from S35; owner decisions S8-14a 3, 4; the sources name UX copy v57 and TESTING v147) — v1.58 (2026-12-08, S8-05: §5.3 new row „Another account in another tab as built“ — the notice `shell.session.otherAccount` as a snackbar (#487) — and the announcement of the organisation switch (TD-66); owner decision O-S8-2; the sources name UX copy v56, ARCHITECTURE v137 and TESTING v145) — v1.57 (2026-12-07, S8-03: §1.7 records the appearance switch under reduced motion — transitions suspended while the colours switch (#468) —, §5.3 „Session warning as built“ gains the one scroll for the whole panel at 400 % zoom (#502); owner decision O-S8-1; the sources name ARCHITECTURE v135 and TESTING v143) — v1.56 (2026-12-07, S8-12: §5.3 new row „S50 and the profile choice as built“; owner decisions S8-12 2 (a) – 7 (a); the sources name UX copy v55, ARCHITECTURE v131 and TESTING v138) — v1.55 (2026-12-04, S7-04: the sources name the current versions; the keys of this document checked again, against UX copy v54 and `de.json`; no design change) — v1.54 (2026-12-04, S7-29: §5.3 new row „S42 as built“, §4.1 and §4.8 the links to S42; owner decisions S7-29 D1 (a) – D4 (a)) — v1.53 (2026-12-04, S7-28b: §5.3 new row „S41 as built“; owner decisions S7-28 2 (a)(i), 3 (a), 6 (a)) — v1.52 (2026-12-04, S7-28a: §4.1 – §4.4, §4.7, §4.8 gain „as built“ notes for the directory scopes of K1, K2, K3, K4, the entry row and card, and the S41 row of §5.2 the report card; owner decisions S7-28 4 (a), 5 (a), 6 (a), S7-28a (a)) — v1.51 (2026-12-03, S7-26: §5.3 new row „S40 as built“ — the name of a result is text until S41, no „Produkt vorschlagen“ until S52, no „Mit Konformitätsbericht“, the 840 px breakpoint measured on the page, chosen filter values wrap, the paginator's German labels; owner decisions S7-26 1 (a) – 4 (a)) — v1.50 (2026-12-03, S7-19: §1.2 gains the Dark column with the Figma values, pinned in the theme; §1.1, H1 and H20 done; owner decision O-S7-13) — v1.49 (2026-12-03, S7-13: S12 offers „Kriterien neu laden“ after `release-mismatch`, like S13, §5.3; owner decision O-S7-8) — v1.48 (2026-11-30, S7-07: S32 assigns or replaces the project's list through a dialog, §5.3; owner decision O-S7-3) — v1.47 (2026-11-26, S7-06: S11 of a project's copy shows the path above the H1, §5.3) — v1.46 — output of Phase 2, step 7g; amended 2026-10-02 with the screens designed after 7h (S35 step 2, S37, S40, S42, S53) and decision E13 (experience reports); amended 2026-10-06 with the design review points 1–6 (four-step S10 with filter layers and exclusions, Prüfverfahren, BIT inklusiv rating scale, criterion detail view) and later the same day with S34 "Überblick", the rating-scale explanation `pa-rating-legend`, the S40 filter order and the E13 follow-up; amended again with the second design critique (`design_critique_procureaccess_v2.md`, U28–U34); 2026-10-12: §2 rewritten **mobile-first** with 360 px base frames; accessibility review round 2 (`accessibility_review_procureaccess_v2.md`); all UI-string keys referenced here checked against `ux_copy_procureaccess_v7.md` ("Hand off to implementation") of `ai_development_process.md`; v1.8 (2026-10-12): consistency audit before `SPEC_v1.md` — procedure criteria in K6, allowed-ratings union, entry context (variant A) in S40/S41/S55, experience reports without K1, K1 workspace with seven rows, Angular 22, string keys checked against `ux_copy_procureaccess_v9.md`. v1.9 (2026-10-12): architecture review — several test evidences in S34a/S55, procedure criteria shown as derived values (no K6), consent for every experience report, locked criteria list, Angular 22 / .NET 10; keys checked against `ux_copy_procureaccess_v9.md`. v1.10 (2026-10-13): Figma frames S34a-L (several evidences), S55-1 and S55-2, derived procedure rows in S34b, S51 consent always visible; Identity cookie session (ARCHITECTURE_v8 C50); editing a locked list (C51); references updated to the latest documents. v1.11 (2026-10-13): S32 project overview designed (S32, S32-M); session timeouts (ARCHITECTURE_v9 C52). v1.12 (2026-10-13): review of the main documents (`pruefung_hauptdokumente_v1.md`) — K2/K4 take a list of test evidences, S32, S34a, S34b, S40-V, S51 and S55 per the shared content decisions, vendor entries without assessments (D2), project copy of the criteria list (D1), login overlay on 401, keys checked against `ux_copy_procureaccess_v12.md`, references to ARCHITECTURE_v10 / TESTING_v8. v1.13 (2026-10-15): follow-ups of `SPEC_v1.md` §14 — **dark theme in v1** (§1.1, SPEC SD11), field limits confirmed (§8.2, H6 closed), staleness threshold 18 months, screens without design for settings (appearance), legal pages, administration, e-mail confirmation, organisation members and removing candidates (§5.3); keys checked against `ux_copy_procureaccess_v13.md`; references to ARCHITECTURE_v11 / TESTING_v9. v1.14 (2026-10-19): the administration screen S81 and removing a candidate are confirmed (`SPEC_v2.md` SD21, SD22), *proposal* markers removed; references to ARCHITECTURE_v12, TESTING_v10 and UX copy v14. v1.15 (2026-11-05, sprint 03, task S3-05, issue #180): the sources in this header name the current versions of the other documents; no other change. v1.16 (2026-11-10, sprint 04, task S4-07, issue #243): the sources name the current versions, and the key references were checked against UX copy v16; §0, §5.3 and §7 refer to the UX copy without a version (they named v14), so the version lives only in the sources; §1.3 describes the Roboto files as built (per-weight files with every subset, S3-09); no other change. v1.17 (2026-11-11, sprint 04, task S4-29, owner decision O-S4-23): §1.2 lists Schemes/Background (`--mat-sys-background`, `#FEF7FF`), because Angular Material paints the page area (`mat-sidenav-content`) with it; the light values of §1.2 are pinned in `theme.scss` (H1 done for the light values); no other change. 1.18 (2026-11-11, sprint 04, task S4-15a, owner decision O-S4-33 (a)): §5.5 — the short detail panel of a „Geprüft nach …“ card starts with „Warum diese Priorität?“ like every other card (R-LST-02, CAT-02: a priority is never shown without rationale, rule and source), then `criteria.item.testedBy.note`; `criteria.item.testedBy.text` is the short description of the compact card (Figma S11); the anchor `#k-…` is the id of the card title. 1.19 (2026-11-11, sprint 04, task S4-15b, owner decisions O-S4-36 – O-S4-38 (a)): §5.5 — the tabs carry the short labels `criteria.item.detail.tabs.<testType>` (UX copy v19 U101), „So wird es geprüft“ and the source line are per procedure, „Gilt für“ comes after the tabs; three examples per group („So ist es gut“, „So ist es nicht gut“), notes after the examples always visible, focus to the first revealed example; the catalog texts render paragraphs, nested lists, bold and http(s) links (new tab). 1.20 (2026-11-11, sprint 04, task S4-16, owner decisions O-S4-40 – O-S4-43 (a)): §4.5 — K5 gets the weight field `criteria.priority.weightLabel` while B applies (where a weight range is given; elsewhere the weight stays in the level button), `criteria.priority.overridden.weight` when only the weight of a recommended B differs, the inputs `recommendedWeight` and `weightRange`, and the output `(restoreRecommendation)` instead of `(reset)` (a DOM event name, which Angular's lint rules refuse for outputs); §5.5 — the include checkbox has no visible text of its own (named `criteria.item.include` + the title), an excluded card keeps every control and its detail panel moves to `surface-container`, the note sits behind `criteria.item.note.add|edit` (disclosure, focus into the field) and its length error shows once the field was left (UX copy v20 U102–U104). 1.21 (2026-11-11, sprint 04, task S4-17, owner decisions O-S4-44 – O-S4-47 (a)): §5.1 S11 — the filter row holds the search field, the priority levels as a checkbox group „Priorität“ (none checked = every level; the Figma filter row has no priority filter yet) and „Nur aufgenommene Kriterien anzeigen“, inside a group `criteria.list.filter.label`; each change the user makes announces `common.results.shown` once; with no card left `criteria.list.emptyFilter` and the button `criteria.list.emptyFilter.reset` (UX copy v21 U105), which clears the filter and puts the focus into the search field; the `criteria.list.noCriteriaFor` link „Auswahl ändern“ opens S10 at step 2 (the step is passed in the router state, never in the URL), and with no criterion at all the notice is the empty state without filter row. 1.22 (2026-11-11, sprint 04, task S4-18a, owner decisions O-S4-49 – O-S4-51 and O-S4-53 (a)): §5.1 S11 — the summary (count and `<dl>`) under the title row, then the priority note and, while nobody is signed in, the draft note (both at the top, as Figma; UX copy v22 U107), then `criteria.list.counts` before the filter row (one plural key per level, U106; requirement criteria by the level that applies now, without „Geprüft nach …“); „Kriterium vorschlagen“ is a wrapping link after the list; the action bar holds the live counter and „Liste exportieren“ only — „Liste speichern“ and `criteria.list.unsaved` follow with saving in step 3 — and is left out when the list has no card; while it is sticky its height is the page's `scroll-padding-bottom`, and a focused element the bar overlaps is scrolled above it (Firefox ignores the padding when focus moves). v1.23 (2026-11-12, sprint 04, S4-30, #280): the S10 step-1 combobox (§5.4) gets the trailing icons of the Figma frames — the `error` icon while the field shows its error (S10-E) and, while the field holds text, the clear button `common.actions.clearInput` with the icon `cancel` (UX copy v23 U108), which empties the text but keeps the answer; §1.8 lists `cancel`. v1.24 (2026-11-12, sprint 04, task S4-24, ADR-016): §5.5 — the short description of a card is the catalog field `ShortDescriptionDe`, not `PlainLanguageDe`, which is the plain-language title; the criteria answer and the S11 card do not carry it yet (O-S4-78 (a), a follow-up task). v1.25 (2026-11-13, sprint 05, task S5-05, issue #313, owner decision D1 (a)): the sources name the current versions, and the key references were checked against UX copy v26; the body cites ARCHITECTURE, TESTING, SPEC and the UX copy by section, change or invariant number without a version (it named ARCHITECTURE_v11, TESTING_v9/v10, SPEC_v1 and UX copy v13/v16), so only the sources pin versions — rows of §9 that record when an item was done keep theirs; the steppers of S10, S35 and S55 are `pa-stepper` (shared, on CDK `CdkStepper`, ARCHITECTURE C117), not `mat-stepper`, whose headers are clickable (§2.2, §5.1); S10 as built in sprint 04 (S4-10 – S4-12): the step list from 600 px, the focus and announcement on a step change, „Bisherige Auswahl“ with one entry and one „Ändern“ per earlier step (SPEC R-CON-08), „Weiter“ waiting for the current filter options, the server check of „Kriterienliste anzeigen“ (§5.1), the app-type hints only from the UX copy, excluded options in every step from 2 to 4 with their reasons in place of hint and link, the product-part reason in its own line, and the reset notice only when a lower layer held a selection (§5.4); S13 shows `criteria.export.outdated` with „Schließen“ only for an outdated release (O-S4-72) (§5.1); `A11yAnnouncerService` as built (§3.4: shared throttle name, newest text wins, messages in call order); S41 names the entry counts of S40 instead of the dropped `directory.product.entryCount` (UX copy v17 U89); no other change. v1.26 (2026-11-16, sprint 05, task S5-20b; owner decisions S5-20 2a – 5a, S5-20b 1a – 4a): §5.3 — S12 and S14 as built (rows below), a saved list as S11 read only, the menu entry „Kriterienlisten“; no other change. v1.27 (2026-11-16, sprint 05, task S5-24; owner decisions S5-24 1a – 6a, B (a)): §5.3 — S15 and S16 as built (rows below); the S16 row's „header in the anonymous state“ means readable without an account, the header shows the session as it is (4a); no other change. Input for step 8 (`SPEC_v1.md`); step 7h is replaced by `figma_code_mapping_procureaccess_v1.md` (no Code Connect on the Figma plan in use). v1.28 (2026-11-17, sprint 05, task S5-26; owner decisions S5-26 D1 (a), D2 (a)): §5.3 S60 as built (row below) — „Deutsch“ as the one chosen option of „Sprache“ (`settings.language.de`), no save button, a failed save keeps the choice; no other change. v1.29 (2026-11-17, sprint 05, task S5-28b; owner decisions S5-28 1a, 5a, P2 (a), P3 (a) and S5-28b 1 – 3 of 2026-11-17): §5.3 S61 as built (row below) — two cards, the deletion dialog with its address field, the refusal as an error notice; no other change. v1.30 (2026-11-17, sprint 05, task S5-30; owner decisions S5-30 D1 (b), D2 (a), D3 (b), Q1 (a) of 2026-11-17): §5.3 the session warning and the login overlay as built (rows below) — the absolute warning with „Jetzt abmelden“ and „Schließen“ (focus), the overlay at the limit, another account in the overlay; no other change. v1.31 (2026-11-17, sprint 05, task S5-31, issue #279; owner decisions #279 (b) of 2026-11-12, O-S5-31-1 and O-S5-31-2 of 2026-11-17): §4.11 — on S11, a saved list and S16 the legend stands once above the list (below the filter row where there is one, Figma S11 `2099:3165`), collapsed, not in the detail section „Wie wird bewertet?“; its `values` are the levels the criteria of the whole list allow (the union of their `allowedRatings`, in scale order, independent of the filter), so „Nicht eingeschätzt“ never shows there, and with no such level it is left out; §5.5 says so for the card; no other change. v1.32 (2026-11-17, sprint 05, task S5-32, issues #278, #281, #282; owner decisions S5-32 1 (a), 2 (a) and 3 (a) of 2026-11-17): §2.2 the S11 action bar spans the viewport while sticky — background to both edges, no corners, status and buttons stay in the content column (Figma `2034:1193`; the frame places them 32 px from the viewport edges, the column keeps them next to the list for screen magnification), the same on a saved list, which shares the bar; §5.1 S11 the title row from 600 px (Figma `2020:102`; not yet on a saved list) and the summary terms in label/medium (Figma `2101:3160`); `pa-stepper` circles 32 px (Figma `2019:457`); no other change. v1.33 (2026-11-18, sprint 06, task S6-02, issue #378): §2.2 the sticky S11 action bar has a top edge in forced-colours mode; 1.34 (2026-11-18, sprint 06, task S6-27, issue #310, owner decision O-S6-5): §5.1 S13 — after `release-mismatch` „Schließen“ and „Kriterien neu laden“ (`criteria.export.outdated.reload`, UX copy v40 U161), which takes the focus and loads S11 for the active release; the focus then goes to the H1 of S11; no other change. 1.35 (2026-11-18, sprint 06, task S6-28): §5.3 „S71 as built“ — the legal pages from Markdown, their heading styles and the placeholder notice; no other change. 1.36 (2026-11-18, sprint 06, task S6-13, owner decisions S6-13 D1 (a), D2 (a)): §5.3 „S30 as built“, „S31 as built“ and the placeholder of S32; §3.1 „Projekte“ in the header is built; no other change. 1.37 (2026-11-18, sprint 06, task S6-12b, owner decisions S6-12 D3 (a), D5 (b), D6 (a), D7 (a), D8 (a) of 2026-11-18): §5.3 „S31 as built“ gains the list choice, the S32 placeholder its section „Kriterienliste“, new row „S11 of a project copy as built“; no other change. 1.38 (2026-11-18, sprint 06, task S6-16, owner decisions S6-16 D1 (a), D2 (a), D3 (b), D4 (a) – D7 (a) of 2026-11-18): §4.1 K1 in the workspace scope as built; §5.3 new rows „S33 as built“ and „S34 as built“ — the tabs of S34 are ARIA tabs with a tab panel (Angular Material 22 requires it), not links with `aria-current` as §5.1 says; no other change. 1.39 (2026-11-18, sprint 06, task S6-14, owner decisions S6-14 D1 (a) – D6 (a) of 2026-11-18): §5.3 „S32 as built“ replaces the placeholder row, new row „Dialog „Projekt bearbeiten“ as built“, the path `pa-breadcrumb` above S32 and S34; compared side by side with `2148:3877` and `2148:4697` in a browser; differences kept: the last item of the path is text, not a link (as S34's frame), and the order of the example products follows `projects.detail.orderNote`; no other change. 1.40 (2026-11-19, sprint 06, task S6-17, owner decisions S6-17 D1 (a) – D6 (a)): §5.3 new row „S34a as built“ — one „Speichern“ for the tab, the test date as a text field without the calendar, no divider element in the list of „Art der Prüfung“; no other change. 1.41 (2026-11-19, sprint 06, task S6-19a, owner decisions S6-19 Q1 (b), Q2 (a), Q3 (a)): §5.3 new row „S34b as built (part a)“ — K6 and the derived rows, the note's question above its field (§2.2 „Forms“), Readers see the empty tab; progress, filter and legend follow with S6-19b; no other change. 1.42 (2026-11-19, sprint 06, task S6-19b, owner decisions S6-19 Q1 (b), Q2 (a) and S6-19b (a) of 2026-11-19): §5.3 the S34b row gains part b — the progress row, the filter and the legend with its stored state; no other change. 1.43 (2026-11-19, sprint 06, task S6-21a, owner decisions S6-21 D1 (a) – D5 (a) of 2026-11-19): §5.3 new row „S37 as built (part a)“ — the workspace forms, the text for an unknown editor, what is copied, saving blocked until the resource is read again; compared side by side with `2056:2519` in a browser; no other change. 1.44 (2026-11-19, sprint 06, task S6-21b, owner decisions S6-21 D3 (a), D4 (a) of 2026-11-19): §5.3 new row „S37 as built (part b)“ — S11 (a saved list and a project's copy) and S10's selection change of a saved list; no other change. 1.45 (2026-11-19, sprint 06, task S6-22a, owner decisions S6-22 D2 (a), D4 (a) of 2026-11-19): §5.3 new row „S34 for Readers and archived projects, and removing a product, as built“ — the button below the cards of Überblick with its confirmation, S34a and S34b without inputs; the S34b row no longer says the tab is empty; no frame exists for either; no other change. 1.46 (2026-11-24, sprint 06, task S6-09, issue #389, `TECH_DEBT_v5.md` TD-78): sources name the current versions (UX copy v48 — the 486 keys and key prefixes named here were checked against its key tables and `de.json`, none missing —, ARCHITECTURE v107, TESTING v114, SPEC v2.69, mapping 1.36); §5.1 S34a says the tabs are ARIA tabs as built (S6-16 P3), and the §5.3 row „S34 as built“ no longer calls the path and the two tabs future work; the §5.3 rows „Saved list“, „S33 as built“ and „S34a as built“ describe what S5-21b, S6-14 and S6-22 built later (they said „until …“); the „Before“ of H13 in §9 points to SPEC §13 O-16 instead of `SPEC_v1`; no behaviour or design change.
> **Sources:**
> - Figma design file "ProcureAccess" (`rPeSyK8NNe3d8AnUEXW9mt`), state 2026-10-13. The frames S32, S32-M, S34a-L, S34b (derived rows), S40-V, S51, S55-1 and S55-2 follow the decisions of `pruefung_hauptdokumente_v1.md` (amended 2026-10-13: K4 shows an evidence list, K2 lists all procedures, S55-1 carries a Development annotation for the chip multi-select); where a frame still differs, this document describes the intended behaviour
> - `ux_copy_procureaccess_v58.md` — all UI strings and translation keys (the keys in this document were checked against v54 with v1.55: each of the 340 keys and key prefixes named here is a key of its key tables or of `de.json`)
> - `kriterienkatalog_bit_inklusiv_v1.md` — filter layers, exclusion rules, rating scale, criterion display (German)
> - `design_critique_procureaccess_v1.md` and `design_critique_procureaccess_v2.md` (7e, rounds 1 and 2)
> - `accessibility_review_procureaccess_v1.md` and `accessibility_review_procureaccess_v2.md` (7f, rounds 1 and 2)
> - `ARCHITECTURE_v142.md` (esp. §5.1 filter layers, procedure criteria and allowed ratings, §5.5 entry context, §8 frontend, §8.4 UI rule, §9.4 accessibility)
> - `TESTING_v153.md` (invariants SIG-*, CAT-*, CFG-*, DIR-*, PUB-*, SEC-*, WSP-*, A11Y-*)
> - `SPEC_v2.md` (v2.95; requirements `R-…` and acceptance criteria) and `figma_code_mapping_procureaccess_v1.md` (1.42; component paths and `@figma` tags)
> - `pruefung_hauptdokumente_v1.md` (review of the main documents, 2026-10-13, German; decisions D1–D7)
>
> **Language:** English, because this is a developer-facing technical document (project convention). UI strings stay German and live only in the UX copy (version in the sources above) / `de.json`; this document references them by key and never duplicates them.
> **Stack assumed:** Angular 22 (zoneless, standalone components, signal inputs), Angular Material 22 (M3), NgRx Signals, ngx-translate; backend .NET 10.

---

## 0. How to use this document

1. **Read §1 (foundations) and §2 (layout) once.** They apply everywhere and replace per-screen pixel values.
2. **Build the shared and domain components (§3, §4) before any screen.** Six of them (K1–K6) carry product rules (ARCHITECTURE §8.4). If a screen needs to show signals, it must use these components, never ad-hoc markup.
3. **Build screens from §5.** Each screen row points to its Figma node. The Figma annotations of the category **"Barrierefreiheit"** (visible in Dev Mode) hold the per-screen accessibility spec; §7 summarises them.
4. **Screens without a Figma design** (§5.3) are built from Angular Material defaults plus the patterns in §6. Do not invent new visual patterns for them.

**Principle:** if this document, the UX copy and Figma disagree, the order of precedence is **UX copy (wording; current version in the sources) → this document (behaviour, tokens) → Figma (visual reference)**. Report disagreements as an issue rather than guessing.

### 0.1 Figma map

| Page | What is there | Node |
|---|---|---|
| Cover | Status and reading guide | `2008:33` |
| Komponenten | Domain components K1–K6, entry card and row, notice, headers, focus spec | page `2008:10` |
| Screens | Desktop screens (1440), error states (`-E`), 320 px versions (`-M`) | page `2008:11` |

Flow diagrams (flows A–E) live in the FigJam board `4JmdtppBCOiAKzYPzzCLkv`.

---

## 1. Foundations

### 1.1 Theme

The Figma file uses the **Material 3 Design Kit** baseline scheme (source colour `#6750A4`), light mode, density 0.

**Implementation:**

```scss
// styles.scss — single global theme
@use '@angular/material' as mat;
@use './theme-colors' as pa; // generated, see below

html {
  color-scheme: light dark;        // v1.13: both appearances (SPEC SD11)
  @include mat.theme((
    color: (primary: pa.$primary-palette, tertiary: pa.$tertiary-palette, theme-type: color-scheme),
    typography: (plain-family: 'Roboto', brand-family: 'Roboto'),
    density: 0,
  ));
  @include mat.strong-focus-indicators((border-style: solid, border-width: 3px));
}
```

- Generate the palettes with `ng generate @angular/material:theme-color` (primary `#6750A4`, secondary `#625B71`, tertiary `#7D5260`, neutral `#605D62`, neutral-variant `#605D66`, error `#B3261E`).
- **Check the result:** after generating, compare the resolved `--mat-sys-*` values in the browser with the table in §1.2. If any colour that carries text or state differs, pin it with `mat.theme-overrides(...)`. The contrast results of 7f were measured with the Figma values and only hold for them.
- **Dark theme (changed in v1.13, SPEC SD11, ARCHITECTURE C73):** part of v1. `theme-type: color-scheme` makes Angular Material emit light and dark values through `light-dark()`; the active appearance is forced with a class on `html` (`theme-light` / `theme-dark` → `color-scheme: light` / `dark`) from the user setting `settings.appearance.*`, otherwise `prefers-color-scheme` applies. Components use only `--mat-sys-*` and `--pa-*` tokens (§1.2), so no component needs theme-specific code. **Released in v1.50** (H20 done, S7-19, owner decision O-S7-13): the dark values are the Dark mode of the Figma variables; their review is the contrast table of `docs/sprints/sprint_07/S7-19_dark_theme_release.md` (every role of §1.2, focus ring, `outline-variant` decorative only), axe in both appearances and the owner's look at the app, confirmed by the tester in the manual pass (A11Y-07). Both values of every role are in §1.2 and pinned with `mat.theme-overrides`. All rules of §1.2 (no product colour coding, both channels identical) apply unchanged.
- **High contrast setting** (`settings.contrast.high`, A11Y-06): the visual design is still open (§9). For now, honour `prefers-contrast: more` only by keeping Material's defaults; do not ship a half-designed theme.

### 1.2 Colour tokens

Only these roles are used. Use the CSS custom property, never the hex value. Light and Dark are the modes of the same Figma variables (the M3 library of the design file); both are pinned in `styles/theme.scss` (light S4-29, dark S7-19, owner decision O-S7-13), and `e2e/shell/appearance.spec.ts` compares the resolved values with both columns and checks the contrast pairs of SPEC §7.5 in both appearances.

| Figma variable | CSS (Angular M3) | Light | Dark | Used for |
|---|---|---|---|---|
| Schemes/Background | `--mat-sys-background` | `#FEF7FF` | `#141218` | Page background: the content area of the shell (`mat-sidenav-content`, Material default) |
| Schemes/Surface | `--mat-sys-surface` | `#FEF7FF` | `#141218` | Page background (`mat-sidenav-container`, Material default), surfaces without a container role |
| Schemes/Surface Container Lowest | `--mat-sys-surface-container-lowest` | `#FFFFFF` | `#0F0D13` | Cards (criterion card, entry card, entry row, K1/K2 cards, fieldset in S55), K5 rationale panel |
| Schemes/Surface Container Low | `--mat-sys-surface-container-low` | `#F7F2FA` | `#1D1B20` | Excluded criterion card (S11) |
| Schemes/Surface Container | `--mat-sys-surface-container` | `#F3EDF7` | `#211F26` | Header (`pa-app-header`), "damals nicht im Katalog" tag and block (K1, `pa-entry-row`) |
| Schemes/Surface Container High | `--mat-sys-surface-container-high` | `#ECE6F0` | `#2B2930` | Sticky action bar (S11), dialog, `pa-notice` Info |
| Schemes/Surface Container Highest | `--mat-sys-surface-container-highest` | `#E6E0E9` | `#36343B` | (Material internals only) |
| Schemes/On Surface | `--mat-sys-on-surface` | `#1D1B20` | `#E6E0E9` | Body text, headings |
| Schemes/On Surface Variant | `--mat-sys-on-surface-variant` | `#49454F` | `#CAC4D0` | Secondary text, hints, design-note text, `pa-notice` Info icon |
| Schemes/Primary | `--mat-sys-primary` | `#6750A4` | `#D0BCFF` | Links, text buttons, filled buttons, active-nav indicator, `pa-notice` Attention accent and icon |
| Schemes/On Primary | `--mat-sys-on-primary` | `#FFFFFF` | `#381E72` | Text on filled buttons, icon glyphs |
| Schemes/Primary Container | `--mat-sys-primary-container` | `#EADDFF` | `#4F378B` | K5 level button background |
| Schemes/On Primary Container | `--mat-sys-on-primary-container` | `#4F378A` | `#EADDFF` | K5 level button text |
| Schemes/Secondary | `--mat-sys-secondary` | `#625B71` | `#CCC2DC` | **Focus ring** (kit focus indicator) |
| Schemes/Secondary Container | `--mat-sys-secondary-container` | `#E8DEF8` | `#4A4458` | Active nav item, `pa-notice` Attention |
| Schemes/On Secondary Container | `--mat-sys-on-secondary-container` | `#4A4459` | `#E8DEF8` | `pa-notice` Attention title and text |
| Schemes/Outline | `--mat-sys-outline` | `#79747E` | `#938F99` | Text-field borders (Material default), `pa-notice` Info accent bar |
| Schemes/Outline Variant | `--mat-sys-outline-variant` | `#CAC4D0` | `#49454F` | Card borders, dividers — **decorative only, never for text or state** (light 1.6 : 1, dark 2.0 : 1) |
| Schemes/Error | `--mat-sys-error` | `#B3261E` | `#F2B8B5` | `mat-error` text, error icon, error accent |
| Schemes/Error Container | `--mat-sys-error-container` | `#F9DEDC` | `#8C1D18` | `pa-notice` Error background |
| Schemes/On Error Container | `--mat-sys-on-error-container` | `#852221` | `#F9DEDC` | `pa-notice` Error text |
| Schemes/Scrim | `--mat-sys-scrim` | `#000000` at 32 % | `#000000` at 32 % | Dialog backdrop (Material default) |

**Hard rules:**
- **No product-related colour coding.** No green/amber/red for counts, tested status or channels. Both channels use the same colours (PRD §7, UX copy G7/G9).
- Colour never carries meaning alone. Every state has text, and `pa-notice` additionally has an icon.

### 1.3 Typography

Roboto, **self-hosted** (`@fontsource/roboto`, weights 400 and 500 through its per-weight files `400.css` and `500.css`, which declare every subset with its `unicode-range`, so the browser downloads only the subsets a page uses — in practice latin). Do not load it from Google Fonts or any other external CDN (ARCHITECTURE §9.3: no third-party requests). Sizes are in px in Figma and become rem in code (16 px = 1 rem). Never set font sizes in px, so browser text zoom keeps working (WCAG 1.4.4).

| Figma text style | CSS (Angular M3) | Size / line height | Weight | Used for |
|---|---|---|---|---|
| headline/large | `--mat-sys-headline-large` | 32 / 40 | 400 | H1 on every screen (desktop) |
| headline/medium | `--mat-sys-headline-medium` | 28 / 36 | 400 | Doc pages only |
| headline/small | `--mat-sys-headline-small` | 24 / 32 | 400 | H2 section headings (S41), dialog titles, step titles (S55); **H1 below 600 px** |
| title/large | `--mat-sys-title-large` | 22 / 28 | 400 | App name in the header |
| title/medium | `--mat-sys-title-medium` | 16 / 24 | 500 | Card titles (criterion title, K1/K2 region titles) |
| title/small | `--mat-sys-title-small` | 14 / 20 | 500 | Channel label (K3), notice title, row labels |
| body/large | `--mat-sys-body-large` | 16 / 24 | 400 | Intro text, radio and checkbox labels, input text |
| body/medium | `--mat-sys-body-medium` | 14 / 20 | 400 | Default body text, **all rule-carrying text** (counts, "damals nicht im Katalog", tested status), breadcrumb |
| body/medium-emphasized | `--mat-sys-body-medium` + `font-weight: 500` | 14 / 20 | 500 | Progress text ("12 von 48 …"), step indicator below 600 px |
| body/small | `--mat-sys-body-small` | 12 / 16 | 400 | Field hints, `mat-error`, metadata (date · catalog release) |
| label/large | `--mat-sys-label-large` | 14 / 20 | 500 | Buttons (Material default) |
| label/medium | `--mat-sys-label-medium` | 12 / 16 | 500 | Column labels in `pa-entry-row` ("Geprüft", "Nachweise", "Abgleich …") |
| label/small | `--mat-sys-label-small` | 11 / 16 | 500 | Not used for content (Material internals only) |

**Rule from 7e:** text that carries a product rule (the eight counts, "damals nicht im Katalog", "Auf Barrierefreiheit geprüft: Ja/Nein", the source label) is never smaller than **body/medium (14 px)**.

### 1.4 Spacing

Spacing is the only custom token set. Figma collection: "ProcureAccess / Spacing" (scope GAP/padding; web code syntax already set).

```scss
:root {
  --pa-space-xxs: 0.25rem; //  4
  --pa-space-xs:  0.5rem;  //  8
  --pa-space-sm:  0.75rem; // 12
  --pa-space-md:  1rem;    // 16
  --pa-space-lg:  1.5rem;  // 24
  --pa-space-xl:  2rem;    // 32
  --pa-space-xxl: 3rem;    // 48
}
```

| Context | Token |
|---|---|
| Page top and bottom padding (`main`) | `--pa-space-xl` |
| Page side padding below 1072 px viewport | `--pa-space-md` |
| Gap between page sections | `--pa-space-lg` |
| Gap between cards in a list | `--pa-space-md` |
| Card padding (criterion card, fieldset, dialog) | `--pa-space-lg`; **`--pa-space-md` below 600 px** |
| Gap inside a card | `--pa-space-sm` |
| Entry row padding / column gap | `--pa-space-md` / `--pa-space-lg` |
| Label ↔ value, hint ↔ field | `--pa-space-xxs` |
| Gap between buttons in an action row | `--pa-space-sm` |
| Header side padding / item gap | `--pa-space-lg` / `--pa-space-lg` |

### 1.5 Shape and elevation

| Figma variable | CSS | Value | Used for |
|---|---|---|---|
| Corner/Extra-small | `--mat-sys-corner-extra-small` | 4 px | Text fields (Material default) |
| Corner/Small | `--mat-sys-corner-small` | 8 px | `pa-notice`, K5 level button, "damals nicht im Katalog" tag and block, top corners of active nav item |
| Corner/Medium | `--mat-sys-corner-medium` | 12 px | `pa-entry-row`, K1 and K2 cards inside the entry card |
| Corner/Large | `--mat-sys-corner-large` | 16 px | Criterion card, entry card, S55 fieldset |
| Corner/Extra-large | `--mat-sys-corner-extra-large` | 28 px | Dialogs (Material default) |
| Corner/Full | `--mat-sys-corner-full` | pill | Buttons, nav items (Material default) |

**Elevation:** the design is flat. Cards use a 1 px `--mat-sys-outline-variant` border and **no shadow**. Dialogs keep Material's default elevation. Do not add shadows to cards. It keeps both channels visually equal and avoids "highlighting" one entry.

### 1.6 Focus

Figma: Komponenten → "Doc / Fokus und Zustände (7f)" (`2039:515`).

- Material components: `mat.strong-focus-indicators` (see §1.1). This gives a 3 px ring in `--mat-sys-secondary`, 2 px offset, shown on `:focus-visible` only.
- Own components and plain elements (skip link, `pa-entry-row` toggle, K5 level button, links):
  ```scss
  :where(a, button, [tabindex]):focus-visible {
    outline: 3px solid var(--mat-sys-secondary);
    outline-offset: 2px;
  }
  ```
- Text fields show focus through Material's 2 px primary border. Do not add a ring around them.
- **Never** `outline: none` without a replacement.
- Sticky elements must not cover the focused element (WCAG 2.4.11): `html { scroll-padding-bottom: <sticky bar height> }` on S11, and `scroll-padding-top: <header height>` if the header is ever made sticky (it is not in v1).

### 1.7 Motion

No custom animation in v1. Use Material defaults only: expansion panel, dialog, menu, ripple, stepper.
- Respect `prefers-reduced-motion: reduce` **and** the user setting `settings.motion.reduced`. When either is active, provide `provideAnimationsAsync('noop')`-equivalent behaviour (e.g. a global class that sets `--mat-*-animation-duration: 0ms`, or `MATERIAL_ANIMATIONS` with `animationsDisabled: true`).
- Nothing moves by itself: no carousels, no auto-dismissing snackbars for important content, no animated counters.
- **Switching the appearance or the contrast (1.57, owner decision O-S8-1, #468):** every colour changes at once. While `AppearanceService` changes the classes on `html`, the class `appearance-switching` sets every transition's duration to zero; it is removed once the new style is applied to the whole document. Under reduced motion every element otherwise has a 0.01 ms transition of every property (`theme.scss`), and an inherited colour changed one DOM level per frame — text kept its light colour on the dark background for many frames. A zero duration rather than `transition: none`, so a transition already running for another property (the sidenav waits for `transitionend`) is not cancelled.

### 1.8 Icons

Material Symbols (Outlined, weight 400), **self-hosted** (`material-symbols` package), used via `mat-icon`. Icons are always `aria-hidden="true"`. The meaning is always also in text.

| Icon | Where |
|---|---|
| `info` | `pa-notice` Info |
| `warning` | `pa-notice` Attention |
| `error` | `pa-notice` Error, text field in error state (Material) |
| `cancel` | Clear button of a combobox while it holds text (S10 step 1; S40 Verwendungszweck), named `common.actions.clearInput` |
| `arrow_drop_down` | K5 level button, selects (Material) |
| `calendar_today` | Datepicker toggle (S55, S34) |
| `check` | Checkbox (Material) |

No images or illustrations are used. There are no assets to export.

---

## 2. Layout and responsive behaviour (mobile-first)

**Implementation principle (owner decision, 2026-10-12): mobile-first.** The narrow layout is the base style of every component and page; wider layouts are added with `min-width` media or container queries. Figma reference widths:

| Width | Role | Frames |
|---|---|---|
| **360 px** | **Base** (reference smartphone) | S42-M, S40-M, S10-M1, S34-M, S13-M, S34b-M, S51-M, S51-M2 (row at y ≈ 8000 on page "Screens") |
| 320 px | Zoom check: 1280 px at 400 % (WCAG 1.4.10) — must work without horizontal scrolling | S41-M, S11-M, S55-M, S10-M |
| 1440 px | Desktop | all other frames |

Screens without a 360 px frame are built from the base rules below plus the patterns of the frames above.

### 2.1 Page structure

```
<a class="pa-skip-link" href="#main">           shell.skipLink
<header> pa-app-header-compact (base) | pa-app-header (≥ 600 px)
<main id="main" tabindex="-1">
  <div class="pa-content">                      full width, padding-inline 16 px; max-width 1040 px from 1072 px
    breadcrumb → h1 → intro → sections …
  </div>
</main>
<footer>                                        (not designed, see §9)
[action bar — S11: in flow (base), sticky from 600 px width AND 600 px height]
```

| Element | Base (360 px) | From breakpoint |
|---|---|---|
| Content column | full width, `padding-inline: var(--pa-space-md)` (16 px) | `max-width: 65rem; margin-inline: auto` |
| `main` | `padding-block: var(--pa-space-lg)` (24 px) | `--pa-space-xl` from 600 px |
| Header | `pa-app-header-compact` (app name + "Menü") | `pa-app-header` from 600 px |
| H1 | `headline/small` | `headline/large` from 600 px |
| Cards (forms, overview) | padding 16 px, radius `corner-large` | padding 24 px from 600 px |
| Dialogs | **full screen** (`width/height: 100%`, `maxWidth: 100vw`): title bar (h2) at the top, content scrolls, actions fixed at the bottom, stacked in DOM order (S13-M) | 600 px wide centred dialog from 600 px |

### 2.2 Breakpoints

All rules are written **upwards** (`min-width`). Two kinds of breakpoints:

| Breakpoint | Type | Applies to | Base (below) | From the breakpoint |
|---|---|---|---|---|
| **600 px** | viewport (`min-width: 37.5em`) | header, H1, page paddings, title rows, forms, steppers, dialogs, tabs, tables, filters, K6 | see table rows below | desktop arrangement |
| **840 px** | **container** (`container-type: inline-size`) | `pa-entry-row`, `pa-entry-card`, K3, filter row in S40 | Narrow | Wide |

| Pattern | Base (mobile-first) | ≥ breakpoint | Frame |
|---|---|---|---|
| Header | compact; navigation, organisation and account in a `mat-sidenav` (`mode="over"`) opened by "Menü" | full navigation (600 px) | all -M |
| Title rows (S11, S34) | H1, then the button below, left-aligned; hint text left-aligned | side by side (600 px) | S34-M |
| Stepper (S10, S35, S55) | `pa-stepper` (§5.1 S10): text line `criteria.select.stepLabel` / `vendor.stepIndicator` instead of the step list | `pa-stepper` horizontal: ordered list of the step names, each after a 32 px circle with its number (label/medium) or the check of a finished step (600 px; 1.32, Figma `2019:457`) | S10-M, S10-M1 |
| Actions (forms, steps, dialogs) | stacked, full width, **in DOM order** (secondary first, primary last — the primary ends up next to the thumb) | in one row, right-aligned, same order (600 px) | S10-M, S13-M, S51-M |
| Forms | one column; long questions as a visible `<label>` above the field, short `mat-label` inside (otherwise the floating label is truncated); field supporting texts only on focus where marked | rows of two fields allowed (600 px); S51 keeps the visible labels above the fields on every width (v1.12) | S51-M |
| Combobox (S10 step 1, S40 Verwendungszweck) | on focus the field scrolls to the top of the visual viewport (`scroll-margin-top` = header height + 8 px); the listbox opens below with `max-height` = `visualViewport.height` − field bottom, scrolls internally; no full-screen search, no bottom sheet | unchanged | S10-M1 |
| Tabs (S34) | `mat-tab-nav-bar`, `stretchTabs=false`, short label `candidate.tabs.assessment.short` ("Einschätzung"); if still too wide, the bar scrolls horizontally (pagination), never the page | full labels (600 px) | S34-M, S34b-M |
| Filters (S40) | search field visible; filters, origin, report checkbox and sort inside a disclosure "Filter und Sortierung ({{n}} aktiv)" (`aria-expanded`, not a dialog); default collapsed; filters apply immediately; result count is a live region | filter row open (840 px container) | S40-M |
| Tables (S42 "Einschätzung je Kriterium", S14, S30) | `<ul>` of items: criterion as `h3`, then `<dl>` (Einschätzung, Begründung; empty rationale omitted) | `mat-table` (600 px) | S42-M |
| Description lists (S34 overview, legend) | term above value | term column 160–200 px left (600 px) | S34-M |
| K6 assessment | **compact:** legend = criterion title, `mat-select` "Einschätzung" with the allowed values, note behind "Begründung hinzufügen/bearbeiten" (disclosure) | radio group (600 px) | S34b-M |
| `pa-rating-legend` | collapsed by default everywhere (also S34b) | S34b expanded until the first assessment (600 px) | S34b-M |
| `pa-entry-card`, K3, `pa-entry-row` | Layout=Narrow: everything stacked; K2 above K1, both own regions; counts as a vertical list | Layout=Wide (840 px container) | S42-M, S41-M |
| S11 action bar | in the flow after the list | sticky at the bottom from 600 px width **and** 600 px height; while sticky its background spans the viewport, without corners, its status and buttons stay in the content column (1.32, Figma `2034:1193`); in forced-colours mode (`@media (forced-colors: active)`), where the background and the shadow are dropped, it has a 1 px top border in `CanvasText` as its edge (1.33) | S11-M |
| On-screen keyboard | nothing is fixed to the bottom while an input has focus; the focused field is scrolled into view (`scrollIntoView({block: 'center'})`); textarea grows to 8 lines, then scrolls | – | S51-M2 |

**General rules:**
- **Touch:** every interactive target ≥ 48 × 48 px (padding or pseudo-element; text links in running text excepted, WCAG 2.5.8 allows 24 px), at least 8 px apart. No hover-only information; disclosures instead of tooltips.
- No horizontal page scrolling at 320 px CSS width. Only tab bars may scroll horizontally inside themselves.
- Buttons never use `white-space: nowrap` if their label can exceed the width. Long actions are **links** that wrap (K2 links, `criteria.list.suggest`).
- **DOM order = visual order** at every breakpoint. No CSS `order`, no `row-reverse`. Stacked actions therefore show the primary action last.
- Respect `prefers-reduced-motion` (§1.7) and safe-area insets (`env(safe-area-inset-bottom)` for fixed dialog action bars).
- Test devices for the manual pass (TESTING §7.2): one Android phone (Chrome + TalkBack), one iPhone (Safari + VoiceOver), each at default and largest system font size.

## 3. Shared components

### 3.1 `pa-app-header` and `pa-app-header-compact`

Figma: `pa-app-header` set `2017:650` (variants Auth × Active), `pa-app-header-compact` `2039:2131`.

| Aspect | Spec |
|---|---|
| Implementation | **One** Angular component — the existing `Header` in `src/app/layout/header/` (selector `pa-header`) — that switches its template at 600 px (`BreakpointObserver`). The two Figma components are its two layouts. The Figma name `pa-app-header` is kept; the code keeps `pa-header` (see `figma_code_mapping_procureaccess_v1.md`) |
| Inputs | none; reads `withIdentity()` (signed in, organisations, active organisation) and the router |
| Figma Auth → state | `Anonymous`: nav Kriterien, Produkte, Beitragen + button "Anmelden". `SignedIn`: + "Projekte", organisation display, menu "Konto". `SignedInNoOrg`: like SignedIn, but no "Projekte" and no organisation display. *As built (1.36, S6-13):* „Projekte“ (`shell.nav.projects`) between „Kriterien“ and „Produkte“ (Figma `2017:565`), linking S30 and current on S30 and on every page of a project; in the compact menu in the same place |
| Active item | `routerLinkActive` → `aria-current="page"`, background `--mat-sys-secondary-container`, **3 px bottom border `--mat-sys-primary`**, top corners `--mat-sys-corner-small`. The border is required (7f P1); the background alone is 1.13 : 1 |
| Nav items | `mat-button` (text) links, 48 px high |
| Account | `mat-button` with `[matMenuTriggerFor]`, `aria-haspopup="menu"`, name `shell.userMenu.label` |
| Compact | "Menü" `mat-button` with `aria-expanded` and `aria-controls="main-nav"`. Opening moves focus to the first nav item. Esc and `shell.nav.menu.close` close the menu and return focus to "Menü" |
| Strings | `shell.*` |

### 3.2 Skip link

- First focusable element on every page. Visually hidden until focused, then shown top-left above the header as a filled button (Figma: focus doc, example "Sprunglink").
- Target `<main id="main" tabindex="-1">`.
- String: `shell.skipLink`.

### 3.3 `pa-notice`

Figma: set `2032:486`, doc `2032:471`.

```ts
@Component({ selector: 'pa-notice', … })
export class PaNotice {
  kind  = input.required<'info' | 'attention' | 'error'>();
  title = input<string>();                                   // required when kind === 'error' (assert in dev mode)
  live  = input<'off' | 'polite' | 'assertive'>('off');      // only for notices that appear dynamically
  focusOnShow = input(false);                                // error summary only
}
// content projection: <ng-content> = text (may contain links)
```

| Kind | Background | Accent (4 px left border) | Icon | SR prefix (visually hidden) | Text colour |
|---|---|---|---|---|---|
| info | surface-container-high | outline | `info`, on-surface-variant | `common.notice.info` | on-surface |
| attention | secondary-container | primary | `warning`, primary | `common.notice.attention` | on-secondary-container |
| error | error-container | error | `error`, error | `common.notice.error` | on-error-container |

- Layout: row = icon 20 px + content column (title `title/small`, text `body/medium`), padding `--pa-space-sm` `--pa-space-md`, gap `--pa-space-sm`, radius `corner-small`.
- **ARIA:** static notices have no live region (role `note` is acceptable for info). If a notice appears after an action: `live="polite"` → `role="status"`, error → `role="alert"`.
- **As error summary** (§6.4): `kind="error"`, `focusOnShow`, the title is rendered as `<h2>`, the host gets `tabindex="-1"`, and each line is a link to the field.

### 3.4 Focus, live announcements, page titles (services)

| Service | Responsibility |
|---|---|
| `A11yAnnouncerService` (exists per ARCHITECTURE §9.4) | Wraps `LiveAnnouncer`. `announce(key, params, { politeness = 'polite', throttleMs, throttleKey })`. Throttle per key (autosave: 5 s, counters: 1 s): a call inside the interval waits for its end and a later call replaces it, so the newest text wins; keys that count one thing (the plural forms of `common.results.shown`) share one throttle through `throttleKey`. Messages are announced in call order (`LiveAnnouncer` drops a message that is not shown yet when the next one comes). All announcement strings are keys of the UX copy |
| `TitleStrategy` (custom) | Builds `<title>` from route data `pageTitleKey` + params → `shell.pageTitle`. After a failed submit, the form sets the error prefix (`shell.pageTitle.error`) and removes it when valid. On navigation, focus moves to the H1 (`tabindex="-1"`) and the title is announced (A11Y-03) |

---

## 4. Domain components

These carry the product rules of ARCHITECTURE §8.4 and the invariants of TESTING §4. They are linked to Figma through documentation links and `@figma` JSDoc tags (`figma_code_mapping_procureaccess_v1.md`; Code Connect is not available on the Figma plan in use). The **interfaces below are proposals** that follow the Figma properties 1:1 so that the mapping stays direct. Adjust the names to the final DTOs in SPEC §8, but keep the variant → input correspondence.

**Mobile-first:** each component is specified with its narrow (base) layout first; wide layouts are enhancements (§2.2). Components with layout variants in Figma: `pa-entry-row`, `pa-entry-card`, K3 `pa-source-label` (Layout = Narrow | Wide, container query 840 px). K6 has a compact form below 600 px (§4.6). K2 actions are links, not text buttons, so they wrap.

Shared types (proposal):

```ts
export type Channel = 'vendor' | 'independent';
export type ProfileKind = 'vendor' | 'auditor' | 'institution' | 'individual';
// BIT inklusiv rating scale (ARCHITECTURE §16.4.5) plus Unknown
export type AssessmentValue = 'Unknown' | 'Fulfilled' | 'SlightRestriction' | 'Restriction' | 'Barrier' | 'Blockade' | 'NotApplicable';
// "Geprüft nach …" criteria (ARCHITECTURE C30, C46): derived from test evidences, never entered, never counted
export type DerivedProcedureValue = 'yes' | 'no' | 'notStated';
export type CriterionKind = 'requirement' | 'testProcedure';
export interface FulfillmentCounts {          // directory: all eight present (SIG-07/08)
  fulfilled: number; slightRestriction: number; restriction: number; barrier: number;
  blockade: number; notApplicable: number; unknown: number;
  notCovered?: number;                         // absent in the workspace scope (SIG-13)
}
export type ContextSource = 'projectSelection' | 'vendorDeclared' | 'contributorDeclared';
export interface EntryContext { source: ContextSource; appTypes: string[]; useCases: string[]; }
export type TestTypeKey = 'softwareTest' | 'appTest' | 'pdfTest' | 'bikWeb' | 'bikApp';
export type TestKind = { kind: 'procedure'; testType: TestTypeKey } | { kind: 'other'; name: string } | { kind: 'own' };
// one test evidence as delivered by the API (ARCHITECTURE §7.3 documentation.testEvidences[]); testType is the display name
export interface TestEvidenceSummary { testType: string; testedBy?: string; testDate?: string; testedVersion?: string; evidenceUrl?: string; }
```

### 4.1 K1 `pa-fulfillment-breakdown` — Abgleich mit Kriterien

Figma `2014:341` · variants Scope = Configuration | Public, NotCovered = Some | None · 460 px wide in the card.

| Input | Type | Figma |
|---|---|---|
| `counts` | `FulfillmentCounts` (required) | Count Fulfilled, Count SlightRestriction, Count Restriction, Count Barrier, Count Blockade, Count NotApplicable, Count Unknown, Count NotCovered |
| `scope` | `'configuration' \| 'public' \| 'workspace'` | Scope |
| `configurationName` | `string` (when scope = configuration) | Region title |
| `entryRelease` / `configurationRelease` | `string` | release note line |

- **Not used for experience reports** (ARCHITECTURE C33): a report card never contains K1; the former `reportOnly` input is removed.
- **Procedure criteria** („Geprüft nach …“) are never part of the counts (C30).
- **Markup:** `<section aria-labelledby="…">` with `<h3>` (`signals.fulfillment.title.*`), intro, then `<dl>` with exactly eight (Scope Public/Configuration) or seven (Scope Workspace) `<dt>/<dd>` pairs in the fixed order fulfilled → slightRestriction → restriction → barrier → blockade → notApplicable → unknown → **notCovered** (visually separated: own block on `--mat-sys-surface-container`, radius `corner-small`, with `signals.fulfillment.notCovered.explain` directly below when > 0).
- **Forbidden:** sum, percentage, bar, chart, stars, traffic light, colour per category, sorting the categories by value, and a "konform / nicht konform" grouping (BIT inklusiv counts "Leichte Einschränkung" as conformant; ProcureAccess shows no verdict). The component has **no input** that could produce any of these (enforce by type; review rule).
- Zero values are shown ("0 Kriterien"). Never hide a row.
- `signals.fulfillment.release` only when the releases differ.
- Invariants: SIG-07, SIG-08, SIG-09, CAT-04.
- **No assessments (D2, PUB-14):** when the API returns `fulfillment: null` (vendor or auditor entry published without criterion assessments), K1 is not rendered. The entry card keeps the region (same `<section>` and heading `signals.fulfillment.title.*`) and shows the text `signals.fulfillment.none` instead of the list; `pa-entry-row` shows the same text in its Abgleich column.
- *As built (1.38, S6-16; owner decisions D5 (a), D7 (a)):* only the workspace scope exists; each row is `<dt>` = the level (`assessment.value.*`) and `<dd>` = `signals.fulfillment.count` („22 Kriterien“, „1 Kriterium“; UX copy U175), the level left and the count right on one line; the `<section>` has no accessible name while Firefox crashes axe on named regions (TESTING V229, V346) — SIG-09 decides it again with the directory; input `headingLevel` (3 by default, 4 below the H3 „Einschätzung nach Kriterien“ of S34).
- *As built (1.52, S7-28a; owner decision S7-28a (a)):* the scopes `public` and `configuration` show eight rows; the eighth row is the term `signals.fulfillment.notCovered.term` „Damals nicht im Katalog“ with `signals.fulfillment.count`, in its own block on surface-container, corner-small, with `signals.fulfillment.notCovered.explain` as a second `<dd>` when above 0. Every scope's `<section>` is named by its heading (`aria-labelledby`, SIG-09; V229 decided again, TESTING V492), the workspace scope included. Inputs `counts` (seven, eight or `null`), `scope`, `listName`, `entryRelease`, `configurationRelease`, `headingLevel`. `signals.fulfillment.details` is a link of the card on S41 to the table on S42 (input `details`: path, fragment `einschaetzung-je-kriterium`, `describedBy`; 1.54, S7-29), only with counts; `signals.fulfillment.unknown.explain` is not shown (no toggle text in the UX copy; open point of S7-28a).
- **Scope "workspace"** (S34 Überblick): the organisation's own assessment of a candidate. Figma variant `Scope=Workspace, NotCovered=None` (`2101:3180`). Seven rows only (no notCovered — the assessment is pinned to the list's release), no release line, no details button; title `candidate.overview.status.breakdownTitle`, intro `candidate.overview.status.breakdownIntro`. All count texts are bound to the component properties in every variant.

### 4.2 K2 `pa-documentation-signal` — Nachweise

Figma `2013:233` · variant Report = Yes | No.

| Input | Type |
|---|---|
| `hasReport` | `boolean` |
| `reportFormat`, `reportDate`, `ageMonths` | `string`, `Date`, `number` |
| `testEvidences` | `TestEvidenceSummary[]` — all evidences of the version (0..n); replaces the former single `testType` |
| `reportUrl`, `reportSizeBytes` | `string?`, `number?` (P1 upload) |

- `<section aria-labelledby>` with `<h3>` `signals.documentation.title`. **Never in the same container as K1** (SIG-09). In the entry card, K1 and K2 are sibling `<section>`s.
- **Art der Prüfung:** `signals.documentation.testType` with the `testType` of all evidences joined by ", " in the order delivered by the API; omitted when the list is empty.
- The report link text includes format and size (`signals.documentation.report.open`). Opens in the same tab (download via `Content-Disposition`).
- *As built (1.52, S7-28a; owner decision S7-28 5 (a)):* until `ConformanceReport` exists (O-33) the input is `testEvidences` only and the report line is always `signals.documentation.report.no`; format, date, age and the report link join with it. `headingLevel` 3 or 4. A card like K1 (surface-container-lowest, outline, corner-medium).
- "Was sagt ein Konformitätsbericht aus?" (`signals.documentation.explain.toggle`) is a **link-styled disclosure** (`<button>` styled as a link so it wraps, `aria-expanded`) that shows `signals.documentation.explain` inline. No tooltip.

### 4.3 K3 `pa-source-label` — Herkunft

Figma `2010:348` · variants Channel × Expanded.

| Input | Type |
|---|---|
| `channel` | `Channel` |
| `displayName` | `string` |
| `profileKind` | `ProfileKind` |

- The channel label is **plain text** (`title/small`), not a chip, not interactive (7e U8).
- "Was bedeutet das?" = `mat-button` disclosure (`aria-expanded`, `aria-controls`); the internal `expanded` state shows `signals.source.*.explain`. Add the display name to the button's name via `aria-describedby` (7f V5).
- Both channels look identical apart from the text (PRD §7).
- **Base = Layout=Narrow** (Figma variant): label, "veröffentlicht von …" and "Was bedeutet das?" stacked. **Layout=Wide** from 840 px container width: one wrapping row.
- *As built (1.52, S7-28a):* the publisher line is „veröffentlicht von {{displayName}} · {{kind}}“; input `headingLevel` (null = paragraph, 3 or 4 = the heading of the card it heads, as in the report card) and `labelId` (the card names its `<article>` after the label).

### 4.4 K4 `pa-tested-status` — Auf Barrierefreiheit geprüft

Figma `2009:103` · variant Tested = Yes | No.

| Input | Type |
|---|---|
| `tested` | `boolean` — **not** a tri-state; the directory never shows "Nicht bekannt" (SIG-11) |
| `testEvidences` | `TestEvidenceSummary[]` — used only when `tested` is true; one line per evidence |

- Always rendered for every **test-result** entry (Flows B and E), in both channels, also for "Nein" (SIG-03, SIG-11). No collapse, no hide.
- **Never** rendered for experience reports (E13, SIG-12): the report card shows `contribute.report.typeNote` instead.
- Text: `signals.tested.label`: `signals.tested.yes|no`. The visible text is the accessible name (no diverging `aria-label`, WCAG 2.5.3).
- **Several evidences (v1.12):** with „Ja“ a `<ul>` follows with one `<li>` per evidence, text `signals.tested.evidence.item` („{{testType}} – {{testedBy}}, {{date}}“, e.g. „BIT inklusiv Software-Test – Prüfstelle Beispiel, 14.03.2026“); a missing tester or date is omitted together with its separator. With `tested = true` and no evidence (possible for workspace publications) only „Ja“ is shown. The Figma component shows one line (§9, H18); the list repeats it.
- *As built (1.52, S7-28a):* with „Nein“ `signals.tested.no.explain` follows; a missing tester or date is left out with its separator; an own test (`testType` null) is named `testType.own`. A block on surface-container, corner-small.
- The project screen S34 does **not** use K4. There the status is a three-option radio group (§5.1, S34a).

### 4.5 K5 `pa-priority-indicator` — Priorität mit Begründung

Figma `2011:203` · variants Level = A | B | Hinweis, Expanded = false | true · properties Show override, Override text, Rationale, Matched rule, Weight.

| Input / output | Type |
|---|---|
| `level` | `model<'A' \| 'B' \| 'Info'>()` |
| `recommendedLevel` | `'A' \| 'B' \| 'Info'` (override shown when ≠ level) |
| `weight` | `model<number \| null>` (B only) — the weight that applies now |
| `recommendedWeight` | `number?` — the recommended weight of a recommended B |
| `weightRange` | `{ min, max }?` — with a range (S11: 🔧 1–10 from configuration) the weight of B is chosen in a field; without one it is shown in the level button |
| `rationale`, `matchedRule` | `string` |
| `criterionTitleId` | `string` — id of the criterion heading, for `aria-describedby` |
| `showRationaleToggle` | `boolean` (default `true`) — Figma property `Show why button`. **`false` in the criteria list (S11)**: there the rationale is the first section of the card's detail panel (`criteria.item.detail.priority`), so each card has only one disclosure (critique 2, U28) |
| `(restoreRecommendation)` | output → restores recommendation (Figma/earlier versions: `(reset)`; renamed in 1.20 because `reset` is a DOM event) |

- **Level button:** `mat-button` with `[matMenuTriggerFor]`, `aria-haspopup="menu"`. Name `criteria.priority.button` ("Priorität: A – Mindestanforderung") plus `aria-describedby=criterionTitleId`. The visible size is 32 px; the **hit area must be ≥ 48 px high** through padding or a pseudo-element (7f N3). Background `primary-container`, text `on-primary-container`, radius `corner-small`.
- Menu (`criteria.priority.changeLabel`) items: `role="menuitemradio"` with `aria-checked`, the text of each level, a `check` mark on the current one. After a choice, focus returns to the button, then `criteria.priority.changed` is announced; choosing the current level changes and announces nothing.
- **Weight (1.20, O-S4-40):** while B applies and a `weightRange` is given, an outlined `mat-select` `criteria.priority.weightLabel` with the values of the range follows the level button in the same row (described by the criterion title); it is empty after an override to B from a level without weight (O-S4-27). The level button then shows the level only; without a range the weight stays in the button (`criteria.priority.weight`), as in Figma.
- "Warum diese Priorität?" = expansion (disclosure) with `aria-describedby=criterionTitleId`. The panel shows rationale, matched rule and source. **The source line "Empfehlung des Projektteams …" is not optional** (UX copy G8).
- **Override:** shown below the level row, stacked: `criteria.priority.overridden` and then the "Empfehlung wiederherstellen" text button (layout changed in 7f so it never clips). CAT-08. When only the weight of a recommended B differs, the line reads `criteria.priority.overridden.weight` (1.20, O-S4-41; a recommended B without weight keeps `criteria.priority.overridden`). "Empfehlung wiederherstellen" moves the focus to the level button (the reset button goes away) and announces `criteria.priority.changed` with the recommended level.
- The row wraps (level button, then "Warum …" on the next line when narrow).

### 4.6 K6 `pa-assessment-input` — Einschätzung je Kriterium

Figma `2012:2430` · variant Value = Unknown | Fulfilled | SlightRestriction | Restriction | Barrier | Blockade | NotApplicable.

| Input / output | Type |
|---|---|
| `criterionTitle` | `string` |
| `allowedValues` | `AssessmentValue[]` — **union** of the `AllowedRatings` of the procedure texts of all selected app types (ARCHITECTURE C31); `Unknown` is always added; all six when no procedure text applies. Delivered by the API, never computed in the component |
| `value` | `model<AssessmentValue>('Unknown')` — default **Unknown** |
| `note` | `model<string>('')` |

- `<fieldset>`; `<legend>` contains the criterion title (rendered as `<h2>`-styled text, `title/medium`). The question `candidate.assessment.legend` is linked via `aria-describedby`.
- **Base (< 600 px), compact form (S34b-M):** `<fieldset>` with the criterion title as legend, `mat-select` "Einschätzung" (label `candidate.assessment.select`) listing `allowedValues` in the same order, "Nicht eingeschätzt" last; the note field sits behind a text button `candidate.assessment.note.add|edit` (disclosure, focus moves into the field). Input `layout: 'compact' | 'radios'` set by a `BreakpointObserver` — the same component, not two.
- **From 600 px:** `mat-radio-group` with up to seven options in fixed order (Erfüllt … Nicht anwendbar, then Nicht eingeschätzt); only `allowedValues` are rendered (the Figma variants show all seven). On desktop they lay out horizontally and wrap; on narrow screens they stack.
- Note field: outlined `mat-form-field` + `textarea cdkTextareaAutosize`, `aria-labelledby` = own label + criterion title.
- **Autosave** on change (debounce 800 ms). Announce `candidate.assessment.saved` via the announcer at most every 5 s.
- No sliders, no stars.
- **Procedure criteria are not K6** (ARCHITECTURE C46): in S34b they render as read-only rows — one per selected procedure, in catalog order — with the title in the K6 criterion-title style, the value line `assessment.procedure.derived` (value `DerivedProcedureValue`: Ja / Nein / Nicht angegeben), `assessment.procedure.derived.hint` and the text button `assessment.procedure.derived.edit` (link semantics, navigates to S34a, 48 px target). No input, no autosave, no Figma variant needed.
- **Union note:** S34b shows `candidate.assessment.unionNote` once above the list when the project's list has several app types with different procedures.

### 4.7 `pa-entry-row` — compact entry (S41)

Figma `2033:616` · variants Channel × Expanded × Layout (Wide | Narrow) · properties Published by, Date, Tested value, Documentation.

| Input / output | Type |
|---|---|
| `entry` | `PublishedEntrySummary` (channel, displayName, profileKind, publishedAt, catalogRelease, tested, documentation summary, `counts: FulfillmentCounts \| null` — null → `signals.fulfillment.none`, D2) |
| `comparison` | `{ name: string } \| null` — null → public wording |
| `expanded` | `model<boolean>(false)` |

- **Wide** (container ≥ 840 px): row with four columns — Source (230 px), Geprüft (80 px), Nachweise (170 px), Abgleich (fill). Dividers: 1 px `outline-variant` left border on the Nachweise and Abgleich columns. Padding `--pa-space-md`, column gap `--pa-space-lg`, radius `corner-medium`, background `surface-container-lowest`, 1 px `outline-variant` border.
- **Wide counts (critique 2, U30):** the seven assessment counts form a **two-column grid** in fixed order (`grid-template-columns: 1fr 1fr`, column gap `--pa-space-md`, row gap 2 px), reading row by row: Erfüllt | Leichte Einschränkung, Einschränkung | Barriere, Blockade | Nicht anwendbar, Nicht eingeschätzt. Each item puts the label first („Erfüllt: 22“, `directory.entry.row.*`) and does not wrap inside (`white-space: nowrap`). Then the notCovered tag. No "·" separators in Wide either. Every row of the list therefore has each value at the same position.
- **Narrow:** single column; dividers become top borders; the counts become a vertical list; the toggle moves to the bottom.
- **Markup:** `<li>` inside `<ul>` (one list per channel section). Source line = `<h3>`. The three facts = `<dl>`. The eight counts = `<ul>` with strings `directory.entry.row.*` (seven assessment counts, then the notCovered tag); the "·" separators are **CSS only** (`li + li::before`), never in the text. „Damals nicht im Katalog: N“ is a separate tag (`surface-container`, `corner-small`) and is **always shown, also at 0**.
- **Toggle:** `mat-button` `directory.entry.row.showDetails|hideDetails`, `aria-expanded`, `aria-controls` = id of the `pa-entry-card` rendered directly after the row. Focus stays on the toggle. Name extended with the source (`aria-describedby`).
- The row shows **no** combined value and is never sortable by its counts (D3, `directory.sort.*`).
- *As built (1.52, S7-28a):* the `<h3>` holds the channel label and „{{displayName}} · {{kind}}“ (two lines; a visually hidden comma between them for the name), so the rows of one section have distinct headings; then the day and `common.catalogRelease`. „Nachweise“ shows `signals.documentation.report.no` until O-33 (5 (a)). No „·“ between the counts in any layout (Narrow: one per line, Wide: two columns). The page renders the card after the row and passes its id as `cardId`; the expanded state is the row's model `expanded`.

### 4.8 `pa-entry-card` — full entry

Figma `2015:378` · variant Channel. Composition: K3 → metadata → K4 block → [K2 | K1] side by side (stacked below 840 px) → "Eintrag ansehen".

- `<article aria-labelledby="source-heading-id">`.
- K1 and K2 are separate `<section>`s inside separate cards. Never one container (SIG-09).
- **Base = Layout=Narrow** (Figma variants `Channel × Layout`): K3 Narrow, tested status, then K2 above K1, full width; padding 16 px. **Wide** from 840 px container width: K2 and K1 side by side.
- `directory.entry.stale` appears above the sections when the entry's current version is older than 18 months (SPEC SD7).
- *As built (1.52, S7-28a):* order K3 → `common.date.published` · `common.catalogRelease` → context line → `directory.entry.stale` (`pa-notice` Info) → K4 → K2 | K1 (H4). „Eintrag ansehen“ last, with `linked` (S41 only; 1.54, S7-29), described by the publisher line of K3 and the date line (owner decision S7-29 D4 (a)); `placement` `page` (S42) makes K3's label the H2 and K2, K1 H3. Input `comparison` (`{ name, release }` or null) chooses K1's scope; `cardId` is the id of the `<article>`.
- **Context line** (ARCHITECTURE C32): below the metadata, `directory.entry.context` with the suffix `directory.entry.context.vendorDeclared` (Flow E) or `.project` (Flow B); omitted when the entry has no context. Input `context: EntryContext | null`. Report cards use the same line with `.contributorDeclared` and app types only (D5).

### 4.9 `pa-product-result` — search result (S40)

Figma `2053:593` · properties Product name, Vendor line, Entries, Last published (TEXT). Path `features/directory/components/product-result/`.

| Input | Type |
|---|---|
| `product` | `DirectoryProductSummary` (id, name, vendor, appTypes — from its entries, vendorEntryCount, independentEntryCount, reportCount, lastPublishedAt, useCaseEntryCount? — only with an active use-case filter) |

- `<li>` in the result `<ul>`. The product name is a link inside an `<h2>`, `title/medium`, primary, underlined.
- Shows **only facts**: vendor, app types, the number of entries per origin, the last publication date (`directory.result.*`); with an active use-case filter additionally `directory.result.useCaseLine`.
- **Forbidden:** tested ratio ("2 von 3 geprüft"), any fulfilment number, stars, badges like "empfohlen", or a comparison with the user's list. The directory list must not read as a ranking (D3, §8.4). The comparison only exists on S41.
- Card: `surface-container-lowest`, 1 px `outline-variant`, `corner-medium`, padding `--pa-space-md` / `--pa-space-lg`. The whole card is **not** clickable, only the name link.

### 4.10 `pa-contribution-item` — "Meine Beiträge" (S53)

Figma `2056:593` · properties Title, Status, Meta (TEXT), Show update, Show withdraw (BOOLEAN). Path `features/directory/components/contribution-item/`.

| Input / output | Type |
|---|---|
| `contribution` | `MyContribution` (entryId, productName, kind, displayName, profileKind, publishedAt, version, state, withdrawnAt?) |
| `(withdraw)` | output → opens S36 |
| `(republish)` | output → S55 in republish mode (only kind = test result) |

- `<li>` in `<ul>`, title `<h3>` (`contribute.mine.item.title`), status as text `contribute.mine.status` in a `surface-container` tag. Status is never colour only.
- "Eintrag ansehen" only while the entry is visible. "Neues Prüfergebnis veröffentlichen" only for Kanal-1 test results. "Veröffentlichung zurückziehen" only while visible.
- After withdrawal: focus moves to the item's status line; announce `publish.withdraw.done`.
- *As built (1.62, S8-18b):* the inputs are `contribution` (`MyContribution` of §8.28: entryId, softwareProductId, productName, kind, profile { displayName, kind }, publishedAt, versionNumber, state, withdrawnAt) and `showRepublish` (off until S8-20, owner decision S8-18 D3 (a)); the page wraps each item in its `<li>`. „Eintrag ansehen“ opens S42, for an experience report S41, and carries the title as visually hidden text; the buttons are described by the title. A restricted item shows neither view nor withdraw (owner decision S8-18b 3 (a)). The kind words are `contribute.mine.kind.*` (UX copy U235).

---

### 4.11 `pa-rating-legend` — Erklärung der Bewertungsstufen

Figma `2099:760` · variant Expanded = false | true · 640 px (fills its container in screens).

| Input / output | Type |
|---|---|
| `expanded` | `model<boolean>(false)` |
| `values` | `AssessmentValue[]` (optional) — defaults to all seven; pass the levels to explain (S11, saved list, S16: the union of the list's `allowedRatings`, 1.31); shown in scale order |

- Text button `assessment.legend.show|hide` with `aria-expanded` / `aria-controls`; the panel follows the button directly in the DOM. No tooltip, no dialog.
- Panel: `surface-container-low`, `corner-small`, padding `--pa-space-md`; `<dl>` with term (label/medium, 168 px column, stacks below 600 px) and explanation (`assessment.value.*.explain`, body/medium); footnote `assessment.legend.footnote` (body/small).
- **Once per page**, never inside every K6: S41 below the comparison/sort row (collapsed, also S41-M), S34b above the list (expanded until the first criterion has been assessed, then collapsed; state in `withSettings()`), S42 above the table (collapsed), S11, a saved list and S16 above the list — after the filter row where there is one — (collapsed; the levels the criteria of the whole list allow, left out when they allow none; 1.31, owner decisions #279 (b), O-S5-31-1, O-S5-31-2), S34 Überblick below the breakdown (collapsed).
- Texts are proposals pending review (Kriterienkatalog K-8, UX copy O19).

## 5. Screens

### 5.1 Designed screens

| ID | Figma (desktop / variants) | Route | Built from | Key behaviour |
|---|---|---|---|---|
| **S10** Kriterien zusammenstellen | step 1 `2019:407`, step 2 `2086:2142`, step 3 `2088:2200`, step 4 `2089:2259`, reset `2089:2692` | `/kriterien` | header, `pa-stepper` (shared, on CDK `CdkStepper`, ARCHITECTURE C117 — not `mat-stepper`, whose headers are clickable; linear, **4 steps**: Verwendungszweck, Anwendungstyp, Funktionsbereiche, Prüfverfahren (optional); from 600 px an ordered list of the step names, finished steps with the icon `check` and the hidden `common.stepper.done`), card with: step 1 `mat-autocomplete` (single choice); steps 2–4 checkbox group in `fieldset` (one `pa-filter-option` per option); from step 2 the list "Bisherige Auswahl" (`surface-container-low`, one entry `criteria.select.summary` per earlier step, each with its own text button "Ändern" (`criteria.select.change`) described by the entry, SPEC R-CON-08; a layer without a value is left out); step 3 `mat-slide-toggle` "Erklärungen anzeigen"; actions Zurück (text) / Weiter (filled), step 4 primary "Kriterienliste anzeigen" | **Layers** (§5.4 below). Step header is display only (`aria-current="step"`), never a tab or button. A step change moves the focus to the first heading of the new step and announces the step label (`criteria.select.stepLabel`). "Weiter" validates on click and waits until the filter options answer the current selection (it stays on the step when they fail). "Kriterienliste anzeigen" lets the server check the selection with the button spinner of §6.2: accepted → S11; refused → the error at the step of the first named field (`criteria.select.error.excluded`, or the server's text for a `validation` problem; focus into the field or the first available option, as S10-E). Selection lives in `withConfigurator()` (works anonymously). Below 600 px: step indicator text instead of the horizontal stepper |
| **S11** Kriterienliste | `2020:70`, 320 px: `2039:2546` | `/kriterien/ergebnis`, `/kriterienlisten/:id` | header, title row, 2× `pa-notice` (info: priority note; attention: anonymous draft note), filter row (count text, search field, checkbox), criteria `<ul>` of cards (§5.5 below: checkbox + plain title, source title, short description, meta line, K5, "Details anzeigen" + "Notiz hinzufügen", expandable detail panel), "Geprüft nach …" cards for selected test types (priority B, deselectable, `criteria.item.testedBy.note` in the details), `pa-notice` info `criteria.list.noCriteriaFor` when `appTypesWithoutCriteria[]` is not empty, suggest link, sticky action bar | **Excluded card:** background `surface-container-low`, text "Nicht in Ihrer Liste" top right; never use opacity. **Search:** debounce 300 ms, client-side over the loaded release, announce `common.results.shown`. **Filter row (1.21):** group `criteria.list.filter.label` with the search field, a fieldset `criteria.list.filter.priority` with one checkbox per level (`criteria.priority.A|B|Info`; none checked = all) and `criteria.list.filter.included`; stacked below 600 px, a wrapping row from 600 px; every change the user makes announces `common.results.shown` once (≤ 1/s, the newest count); search and filter are cleared when the list is for another selection. **Empty filter:** `criteria.list.emptyFilter` + button `criteria.list.emptyFilter.reset` → filter cleared, focus into the search field. **No criteria for an app type:** the link „Auswahl ändern“ in `criteria.list.noCriteriaFor` opens S10 at step 2; with no criterion at all the notice is the empty state and the filter row is left out; `criteria.list.empty` only when `appTypesWithoutCriteria[]` is empty too. **Action bar:** status `criteria.list.status.count` + `criteria.list.unsaved`, buttons "Liste speichern" (outlined) and "Liste exportieren" (filled); sticky ≥ 600 px; `scroll-padding-bottom`. **As built (1.22):** until saving exists (step 3) only the counter and "Liste exportieren"; no action bar without a card; a focused element the sticky bar overlaps is scrolled above it. **Order above the list (1.22):** title row (H1, „Auswahl ändern“; side by side from 600 px, Figma `2020:102`, 1.32), summary (count + `<dl>`; terms label/medium in `on-surface-variant`, values body/medium, Figma `2101:3160`, 1.32), priority note, draft note (anonymous), `criteria.list.counts` (U106), filter row; the suggest link after the list is a link, not a button. Live counter politeness polite, ≤ 1/s. "Auswahl ändern" → S10 prefilled. **Project copy (D1):** for the list of a project, `criteria.list.projectCopy` replaces "Auswahl ändern" and there is no share button. **Older release:** "Neue Liste mit derselben Auswahl" creates the copy (D6) and opens it with `criteria.list.copy.*` |
| **S13** Export dialog | `2021:225`, error: `2039:1944` | dialog | `MatDialog` 600 px, fieldset "Dateiformat" (radio), scope text, info notice (release / anonymous), attention notice (legal), actions | Initial focus: the selected radio (the dialog's `autoFocus` selector, so also on iOS). Esc / "Abbrechen" closes and returns focus to "Liste exportieren". **Error:** `pa-notice` error with title `criteria.export.error.title`, `role="alert"`, primary button becomes `common.actions.retry`. **429:** `errors.rateLimit` in the same notice. **Outdated release** (`release-mismatch`): `criteria.export.outdated` in the same notice; the actions are `common.actions.close` (text button) and `criteria.export.outdated.reload` „Kriterien neu laden“ (filled, in place of the primary button), which takes the focus. It closes the dialog and S11 loads the list for the active release — the selection of the four steps kept, the changes to single criteria dropped — and moves the focus to its H1 (1.34, O-S6-5, #310). A saved list exports under its own release: there `common.actions.close` stays the only action (O-S4-72). Successful download: `criteria.export.success` announced, dialog closes |
| **S32** Projekt – Übersicht | `2148:3877`, 360 px: `2148:4697` | `/projekte/:id` | header, breadcrumb, title row (H1 + outlined `projects.detail.edit`), meta line `projects.detail.meta`, card "Kriterienliste" (H2, text button `projects.detail.criteria.adjust`, `<dl>` list/release/scope/use case/app types/test types, text `projects.detail.criteria.copyNote`, info notice `projects.detail.criteriaLocked` once an assessment exists), card "Produkte in diesem Projekt" (H2, button `projects.detail.addProduct` with a dropdown indicator (`arrow_drop_down`) and `aria-haspopup="menu"`, opening a `mat-menu` with `.fromDirectory` / `.new`; order note; `<ul>` of products: H3 product name as the **only** link to S34, vendor line, `<dl>` tested / progress / counts / publication) | **Tested** `dd`: e.g. „Ja – 2 Prüfnachweise: BIT inklusiv Software-Test, BIK BITV-Test (Web)“. **Counts** `dd` (`projects.detail.row.counts`): label first, all seven values in fixed order („Erfüllt: 22 · Leichte Einschränkung: 3 · …“), each item `white-space: nowrap`, separators via CSS only. **Scope** `dd`: procedure criteria are named separately and never counted („46 Kriterien: 12 Mindestanforderungen (A), 28 Bewertungskriterien (B), 6 Hinweise – dazu 2 × „Geprüft nach …“ (zählen im Abgleich nicht mit)“). **Publication** `dd`: „Im Produktverzeichnis seit {{date}}“ plus the link `projects.detail.lookup`, or „Nicht veröffentlicht“. No sorting or filtering by counts (ARCHITECTURE D3). Without a list: `projects.detail.noCriteria` + `.noCriteria.cta` instead of the dl. Empty project: `projects.detail.empty`. **Below 600 px (S32-M):** products are separated by dividers (no nested outlined cards); title row, card headers and `<dl>` rows stack (dt above dd); the counts are a list with one item per line; actions follow their heading in the DOM. After adding criteria via S11, announce `projects.detail.criteriaAdded` on return. Figma example data: list „HR-Software 2027“ (46 requirement + 2 procedure criteria); BewerberPro (Ja, 2 evidences, 36 von 46 eingeschätzt, 22/3/6/2/1/2/10, published since 02.09.2026); PersonalPlus Recruiting (Nicht bekannt, 12 von 46, 8/1/2/1/0/0/34); TalentFlow (Nein, 0 von 46) |
| **S34a** Produkt im Projekt – Prüfnachweis | `2022:267`, with "Ja" and open list: `2094:2525` (S34a-J) | `/projekte/:id/produkte/:pid` (tab route `pruefnachweis`) | title row with outlined button `candidate.publish.cta` + hint, vendor meta, `mat-tab-nav-bar` (Überblick, Prüfnachweis, Einschätzung nach Kriterien), card with tri-state radio, then a list of evidence cards | Tabs are **routes** (`mat-tab-nav-bar` with its `mat-tab-nav-panel`, so ARIA tabs with `aria-selected` and arrow keys, as built since 1.38 — see „S34 as built“ in §5.3), so each tab has its own page title. Default value "Nicht bekannt". Details fields + private notes appear **after the radio group in the DOM** only when "Ja" is chosen. No focus jump, no announcement. While "Nicht bekannt": `candidate.evidence.details.hint` below the group, and `candidate.publish.cta.hint` under the publish button (`aria-describedby`). The **publish button stays enabled** and leads to S35. **Art der Prüfung** (S34a-J): `mat-select` with the `testType.*` list (five procedures, divider, "Andere Prüfung" with second line, "Eigene Prüfung ohne festes Verfahren"); "Andere Prüfung" inserts a required field `candidate.evidence.testType.otherName` directly after the select. No exclusion rules here. **Several evidences (v1.9, C46; layout v1.12):** an H2 `candidate.evidence.list.title` („Prüfnachweise“) precedes the cards. Each evidence is a card with H3 `candidate.evidence.list.item` and, in this order, Art der Prüfung, `candidate.evidence.testedBy`, `candidate.evidence.testDate` (hint `common.date.hint`), `candidate.evidence.version` (optional), `candidate.evidence.url` (optional), the private note `candidate.evidence.qualification` and the text button `candidate.evidence.list.remove` („Prüfnachweis {{n}} entfernen“; announce `.removed`, focus to the previous card's heading or the add button). Below the last card a text button `candidate.evidence.list.add` adds a card and moves focus to its "Art der Prüfung". A procedure already used is rejected with `candidate.evidence.list.duplicate`. Switching from "Ja" with evidences opens a confirmation dialog `candidate.evidence.list.statusChange`. `candidate.publish.cta.hint` shows only while the status is „Nicht bekannt“. Figma: S34a-L `2144:3508` |
| **S34** Produkt im Projekt – Überblick | `2097:2627` | `/projekte/:id/produkte/:pid` (default tab) | title row (publish button + hint), vendor line, `mat-tab-nav-bar` (Überblick active), four cards: "Produktangaben" (`<dl>`, text button Bearbeiten → S33, link to S41 when linked), "Stand der Bewertung" (two columns: Prüfnachweis status + button; Einschätzung progress + K1 scope workspace + `pa-rating-legend` + button), "Veröffentlichung" (status + explanation), "Nur für Ihre Organisation" (`surface-container-low`, private text, `<dl>`, Bearbeiten) | Facts and paths only, no verdict. Columns stack below 840 px. Private card is a separate `<section>` with H2 `candidate.overview.private.title`; nothing from it is ever part of a publication (PRV-02). When published: `candidate.published.*` replace the publication text. If the entry was published under another contributor profile than the user's, `candidate.published.otherProfile` replaces the button `candidate.published.republish`; withdrawal stays available (D3, PUB-15). `candidate.publish.cta.hint` only while the test status is „Nicht bekannt“ |
| **S34b** Einschätzung nach Kriterien | `2022:841` | tab route `einschaetzung` | intro, progress row (progress text, release info, filter checkbox), `pa-rating-legend` (expanded), list of K6 (only `allowedValues` per criterion; first card shows 11.2.1.1 without "Nicht anwendbar"), then read-only rows for „Geprüft nach …“: one per selected procedure in catalog order, title in the K6 criterion-title style, value line „Ja“ / „Nein“ / „Nicht angegeben“ (`assessment.procedure.derived`), hint `assessment.procedure.derived.hint`, text button `assessment.procedure.derived.edit` with a 48 px target and link semantics (navigates to S34a) (Figma `2144:4217`, 360 px `2144:4222`) | Procedure rows are never counted in progress or counts ("36 von 46" counts requirement criteria only). Progress text announced (throttled). Filter `candidate.assessment.filter.unassessed` hides assessed criteria and announces the count. Each K6 autosaves. Last saved state survives navigation (store) |
| **S35** Eintrag veröffentlichen – gesperrt | `2023:633` | `/projekte/:id/produkte/:pid/veroeffentlichen` | breadcrumb, H1, intro, attention notice (`publish.blocked.*`), filled button "Zum Prüfnachweis", next-steps text, text button back | Shown instead of the stepper while TestStatus = Unknown (SIG-10). "Zum Prüfnachweis" navigates to S34a and focuses the radio group. The unblocked stepper is shown in S35 step 2 (next row) |
| **S35** Eintrag veröffentlichen – Schritt 2 „Inhalt prüfen“ | `2053:2438` | same route, stepper step 2 | breadcrumb, H1, intro, `pa-stepper` linear (4 steps: Produkt zuordnen, Inhalt prüfen, Unter welchem Namen?, Bestätigen), step card (h2, two `surface-container-low` boxes "Das wird veröffentlicht" / "Das wird nicht veröffentlicht" each with h3 + `<ul>`, attention notice `publish.step2.checkNotes`, text button `publish.step2.editAssessments`), actions Zurück / Weiter | Completed steps: primary circle with check icon + hidden `common.stepper.done`. "Einschätzungen und Begründungen bearbeiten" → S34b; S34b then shows `publish.backToPublish`, which returns to step 2 with the stepper state kept (store). Steps 1, 3, 4 follow the same card pattern with the strings `publish.step1/3/4.*` |
| **S40** Produktverzeichnis – Suche | `2053:2051` | `/produkte` | header, H1, intro, search field, filter row in layer order (Verwendungszweck as `mat-autocomplete` single choice, then selects Anwendungstyp and Prüfverfahren), fieldset "Herkunft der Angaben" (2 checkboxes), checkbox "Mit Konformitätsbericht", results header (count + sort select), info notice `directory.results.orderNote`, `<ul>` of `pa-product-result` | Search debounced 300 ms, previous request cancelled; filters apply immediately and are reflected in the URL query (shareable, back button works). Count `directory.results` visible and announced. Sort only `directory.sort.*` (default Name here). With a use case selected (Figma S40-V `2142:3850`): **one** info notice with two paragraphs — `directory.results.useCaseNote` first, then `directory.results.orderNote` — instead of two notices, and each result shows its use-case line (`pa-product-result` property "Show use case line") (DIR-01); filters work on entry context, entries without a use case do not match. Empty state `directory.empty` + `directory.empty.suggest`. Pagination with `mat-paginator` only above 20 results. Filter "Prüfverfahren" uses the full `testType.*` list incl. "Andere Prüfung" / "Eigene Prüfung …" (request: `testTypeIds[]` and `testKinds[]`); experience reports never match a use-case filter (D5); exclusion rules between Verwendungszweck and Anwendungstyp/Prüfverfahren apply as in S10 |
| **S41** Produktseite | `2025:676`, 320 px: `2039:2139` | `/produkte/:id` | breadcrumb, H1, vendor + website link, entry count, info notice (no verdict), compare select + sort select, section "Angaben der Anbieterseite" (`h2`, list of `pa-entry-row`, one expanded `pa-entry-card`), section "Unabhängige Angaben" (`h2`, rows, "Erfahrungsberichte" `h3` with report cards, "Erfahrungsbericht schreiben") | Channels are **separate sections**, never interleaved, never merged (PRD §7). Compare select only when signed in with an organisation; changing it reloads the entries (configuration-aware variant), keeps focus on the select, announces `directory.product.compare.updated`. Sort select: options `directory.sort.*`, default "Zuletzt veröffentlicht", announces `directory.sort.updated`. **Never** a sort by matching (D3). Website link in the same tab. **E13:** experience reports appear **only** under "Erfahrungsberichte" as report cards (never also as `pa-entry-row`); the card shows `contribute.report.typeNote` instead of K4 and, if the author assessed criteria, a disclosure `directory.product.reports.assessment` with a plain `<dl>` (`directory.product.reports.assessment.list`) — **no K1, no counts** (ARCHITECTURE C33); the report's context line shows app types only (`directory.entry.context.contributorDeclared`, D5). Entry count line as in S40: `directory.result.vendorEntries`, `directory.result.independentEntries` and `directory.result.reports`, one key per count with its plural forms (UX copy U89), so reports are counted separately. A vendor entry without assessments shows `signals.fulfillment.none` instead of counts in its row and card (D2). *Report card as built (1.52, S7-28a; owner decision S7-28 4 (a)):* `pa-report-card` — K3 as its H4, `contribute.report.typeNote`, `common.date.published` with `directory.product.reports.version` when stated, the context line, the staleness note, `directory.product.reports.at` when stated, the narrative; the assessed criteria as a `<dl>` of criterion (term), level and note (descriptions) behind the disclosure. „Erfahrungsbericht schreiben“ comes with S51 (6 (a)) |
| **S42** Eintrag – Detail | `2054:2542` | `/eintraege/:id` | breadcrumb, H1 `directory.entry.title`, full `pa-entry-card` (without its own "Eintrag ansehen" / details buttons), section h2 "Einschätzung je Kriterium" with intro (= table caption), `pa-rating-legend` (collapsed), select "Anzeigen", `mat-table` (Kriterium / Einschätzung / Begründung), text button `directory.entry.previousVersion` | Public view: K1 scope Public; the notCovered row shows 0 (projection against the entry's own scope) and the table has no „Damals nicht im Katalog“ rows. Entry without assessments (D2): `signals.fulfillment.none` instead of K1, and the section „Einschätzung je Kriterium“ is omitted. With a comparison list (signed in with organisation): K1 scope Configuration, table limited to the list's criteria, plus rows "Damals nicht im Katalog" with `directory.entry.notCovered.rationale`. Rows in catalog order, never sortable by assessment. Filter announces the row count. Empty rationale = empty cell |
| **S51** Erfahrungsbericht | `2026:1036`, error: `2039:1803` | `/produkte/:id/erfahrungsbericht` | breadcrumb, H1, intro, form card (required note, profile select, textarea, AT field, version field, app-type field `contribute.report.appType` (optional, multi), "Zusätzlich einzelne Kriterien einschätzen" → K6 list, consent checkbox (always) with its hint), actions | **Labels (v1.12):** on every width the long questions are visible labels above the fields with short `mat-label`s inside (pattern of S51-M; `contribute.report.*.short`). **App types (D5):** optional and always offered, directly after the version field; they decide the criteria and allowed ratings of the K6 list (all six levels without a statement); experience reports have no use case. **Consent (v1.9, C48; hint v1.12):** the checkbox `contribute.report.consent` is always shown, required, placed directly before the submit area with the single hint `contribute.report.consent.withdraw` (public visibility, withdrawal, deletion of text and assistive-technology details); there is no separate public-visibility notice. The consent-text version is sent with the request. Figma S51, S51-E, S51-M and S51-M2 show the consent at the end of the form (v1.10). Validation only on submit (§6.4). Submit carries a `clientRequestId` per form instance (PUB-06). Rate limit → `contribute.report.rateLimited` in an error notice |
| **S53** Beitragen – Meine Beiträge | `2056:2334` | `/beitragen` | header (SignedInNoOrg), H1 "Beitragen", intro, h2 "Meine Beiträge", `<ul>` of `pa-contribution-item`, link `contribute.mine.vendorCta` | Lists all contributions of the signed-in account across its contributor profiles; visible only to that account. Withdrawn items stay in the list with status text and without "Eintrag ansehen". Withdraw → S36 dialog. Empty state `contribute.mine.empty` + `contribute.mine.cta` |
| **S37** Bearbeitungskonflikt | `2056:2519` | dialog | `MatDialog` (`role="alertdialog"`) with title, body, attention notice `conflict.reload.hint`, actions "Neue Fassung laden" (text) and "Meine Änderungen kopieren" (filled, **initial focus**) | Opened on 409 when saving (API-03). "Meine Änderungen kopieren" copies the user's unsaved input as plain text to the clipboard, announces `conflict.copied`, dialog stays open. "Neue Fassung laden" discards, reloads, focuses H1. Esc only closes; saving stays blocked until reload |
| **S55** Prüfergebnis veröffentlichen (steps 1, 2, 4) | step 1 `2145:3653`, step 2 `2145:4312`, step 4 `2027:1125`, error: `2039:1644`, 320 px: `2039:2739` | `/beitragen/pruefergebnis` | H1, intro, `pa-stepper` linear (5 steps), step card (title `h2`, intro, required note, 2×2 fields, consent checkbox, info notice), actions | Step change moves focus to the step heading and updates the page title (`pageTitle.vendor.step`). Date field: `mat-datepicker` with free text input, hint `common.date.hint`, toggle name `common.date.openCalendar`, error `errors.field.dateFuture`. Consent data is never prefilled on republish (PUB-08). Below 600 px: step indicator text, fields stacked. **Stepper:** completed steps show a check icon (+ hidden `common.stepper.done`); only the current step label is bold. **Step 1** (S55-1), in this order: Produktname (`vendor.step1.search`) → match choice directly below it (`vendor.step1.matches` + radio list incl. `vendor.step1.new`) → Anbieter, Webseite → Verwendungszwecke (`vendor.step1.useCases`; optional, multi, chips, searchable; before the app types because a use case can exclude app types, as in S10) → Anwendungstypen (required checkbox fieldset; the question `vendor.step1.appTypes` is the `legend` inside the group; excluded types stay visible, `aria-disabled` with their reason) → info notice `vendor.step1.context.hint`. The secondary action of step 1 is „Abbrechen“ (`common.actions.cancel`), not „Zurück“. **Step 2** (S55-2): intro `vendor.step2.intro`, radio group `vendor.step2.tested`, rule hint `vendor.step2.rule` above the cards, then one card per test evidence as in S34a (H3 `candidate.evidence.list.item`; `vendor.step2.testType`, `vendor.step2.testedBy` with hint, `vendor.step2.date` with `common.date.hint`, `vendor.step2.version`, `vendor.step2.url`; remove button `candidate.evidence.list.remove`; no private note), add button `vendor.step2.add`. **Step 3:** without criteria the entry shows `signals.fulfillment.none` instead of K1 (D2); with criteria the product parts are required |

### 5.2 States shown in Figma

| State | Figma | What to take from it |
|---|---|---|
| Error after submit (form) | S51-E, S55-E | Error summary at the top of the form / step, field errors, checkbox error state. Pattern in §6.4 |
| Error in dialog | S13-E | Error notice above the actions; retry |
| 320 px / 400 % zoom | S41-M, S11-M, S55-M, S10-M | Rules in §2.2; S10-M: stepper → text line `criteria.select.stepLabel`, "Bisherige Auswahl" stacked, actions stacked with the **primary last** (DOM order = visual order, §2.2) |
| Error after "Weiter" without a selection | S10-E | Field error only (one field): focus into the field, `aria-invalid`, `mat-error` linked; page title prefix "Fehler:" |
| Reset after a higher layer changed | S10-R | Attention notice, all lower layers empty (§5.4) |
| Excluded options | S10 steps 2 and 4 | Disabled look + reason line (§5.4) |
| Focus | Komponenten → focus doc | §1.6 |
| Blocked flow | S35 | Explain why plus one clear action instead of a disabled UI |

### 5.3 Screens without a Figma design

Build these from Angular Material defaults, the foundations above and the strings in the UX copy. Reuse the patterns named.

| Screens | Pattern to reuse |
|---|---|
| S01–S03 auth, S20 organisation, S50 profile, S52 product request, S60 settings, S61 account | Form card as in S51 (`common.requiredNote`, outlined fields, hints, error summary §6.4), actions bottom right (stacked below 600 px) |
| S04 home | Content column, H1, intro, **four** entry cards (`home.card.criteria|directory|projects|contribute.*`), then the text link `home.card.vendor.text` → S55, then `home.disclaimer` |
| S12, S15, S31, S36 dialogs | S13 dialog rules (600 px, initial focus, return focus, error notice). S31 shows `projects.create.criteria.hint` (the project gets its own copy of the list, D1) |
| S16 shared list (D7) | S11 read-only: no checkboxes, no K5 menu, no action bar; header in the anonymous state; strings `criteria.shared.*`; readable without an account (TEN-09) |
| S14, S30 lists | `mat-table` or `<ul>` of cards. Sorting only by name/date/count. Results announced (`directory.results`, `common.loaded`). *S14 as built (1.26):* „Sortieren nach“ (`mat-select`, „Zuletzt geändert“ preselected, „Name“) above the list in every width, a change announced (`criteria.saved.sort.updated`); below 600 px a `<ul>` of cards (name as H2 link, then a `<dl>` „Zuletzt geändert“ / „Katalogversion“), from 600 px a `mat-table` with the same three columns and no sort headers; `common.loaded` after every load, also after the organisation switch; reached from „Kriterienlisten“ in the menu „Konto“ (U140) |
| S30 as built (1.36) | `/projekte`, signed in, reached from „Projekte“ in the header. H1 `projects.title`, then `projects.intro` and, for Editor and Owner, the filled button `projects.create` (opens S31; Readers do not see it). Above the list in every width „Sortieren nach“ (`projects.sort`, `mat-select`: „Zuletzt geändert“ preselected, „Name“; a change announces `projects.sort.updated`) and the checkbox `projects.filter.archived` (off; archived projects only when on; a change announces `projects.shown` with the number shown) — stacked below 600 px, in one row from 600 px. Below 600 px a `<ul>` of cards (name as H2 link to S32, then a `<dl>` „Stand“ / „Produkte“ / „Zuletzt geändert“), from 600 px a `mat-table` named by the H1 with the four columns `projects.list.name`, `projects.status.label`, `projects.list.products`, `projects.list.modified`, without sort headers. `common.loaded` after every load, also after the organisation switch. No project: `projects.empty` (no sort, no checkbox); every project archived and the checkbox off: `projects.empty.archivedOnly`; no membership: `projects.needOrg` with the filled link `projects.needOrg.cta` to S20; a failed load: S80 server text in place (UX copy U162 – U166) |
| S31 as built (1.36) | S13 dialog rules as S12: H2 `projects.create.title`, the name field `projects.create.name` (first focus) with `projects.create.name.hint`, checked on submit (required, ≤ 120 after trimming) with the error summary; `pa-confirm-required-notice` for an unconfirmed address (takes the focus); the error notice `projects.create.error.title` above the actions with `projects.create.error` or `projects.create.notAllowed`. Actions „Abbrechen“ and „Projekt anlegen“ (spinner and `aria-disabled` while sending). Success opens S32 (focus on its H1) and announces `projects.created` (U167). *1.37 (S6-12b):* below the name the `mat-select` `projects.create.criteria` with `.hint`, its first option `projects.create.criteria.none` „Keine Liste“ preselected, then the saved lists of the organisation by name; left out without saved lists. With a list, „Projekt anlegen“ keeps its spinner until the copy is made; a failed copy still opens S32, with the general notice (D5 (b)) |
| S32 as built (1.39) | `/projekte/:id`, signed in (Figma `2148:3877`, 360 px `2148:4697`, compared in a browser). Above the H1 `pa-breadcrumb`: a `nav` named `common.breadcrumb` „Sie sind hier“, „Projekte“ (link to S30) › the project name as text with `aria-current="page"`, „›“ by CSS (body/medium); S34 has the same path with the product as last item (D6 (a)). Title row: H1 (headline-small, from 600 px headline-large) and the outlined `projects.detail.edit` for Editor and Owner, also on an archived project; stacked below 600 px. Then `projects.detail.meta` (body/large, on-surface-variant) and for an archived project `projects.archived.note`. Two outlined cards (`outline-variant`, corner-large, surface-container-lowest, padding md / lg from 600 px), no `<section>` (TESTING V229); card head H2 (title/large) and its action, stacked below 600 px, side by side from 600 px. **Card „Kriterienliste“:** the text button `projects.detail.criteria.adjust` (Editor/Owner, not archived); a `<dl>` (dt label/medium in a 12.5rem column from 600 px, dt above dd below) with `.list` (link to S11 of the copy, primary), `.release`, `.scope` (`.scope.value` / `.noProcedures`; the included criteria of the copy), `.useCase` („Keiner davon passt“ = `criteria.select.step1.none`), `.appTypes`, `.testTypes` (left out without a selection), names joined with „, “ as the frame; then `copyNote`, `pa-notice` Info `criteriaAdded` (also announced, once) and `pa-notice` Info `criteriaLocked` while the server reports the lock; without a list `pa-notice` Info `noCriteria` without its button (D2 (a)). **Card „Produkte in diesem Projekt“:** the text button `projects.detail.addProduct` with `arrow_drop_down` at its end, a `mat-menu` (`aria-haspopup="menu"`) with only `.new` → S33 (`.fromDirectory` hidden until M6, D3 (a)); Editor/Owner, not archived. `projects.detail.empty` without products; else `orderNote` and a `<ul>`, the last added first: from 600 px each product an outlined box (corner-medium, padding md), below 600 px separated by a divider; H3 (title/medium, link to S34, primary) as the only link, `candidate.vendorLine`, a `<dl>` „Auf Barrierefreiheit geprüft“ (`row.tested.evidences` with the kinds: catalog procedure `testType.*`, „Andere Prüfung“ the name entered, `testType.own`; else `candidate.evidence.tested.*`), „Einschätzung“, „Abgleich“ (a `<ul>`, seven items `directory.entry.row.*`, `white-space: nowrap`; from 600 px in one run with „·“ by CSS at the end of each item but the last, so a wrapped line starts with a value; one per line below 600 px) — both only with a list —, „Veröffentlichung“ `row.publication.none` (D5 (a)). The organisation switch in the header opens S30. Page title `pageTitle.project`; „Seite nicht gefunden“ / S80 in place |
| S40 as built (1.51) | `/produkte`, public (Figma `2053:2051`, `2142:3850`, 360 px `2134:2905`, compared in a browser). As the S40 row of §5.1 and §2.2 „Filters (S40)“, with: the product name of `pa-product-result` is an H2 **without a link** until S41 exists (owner decision S7-26 1 (a)); the empty state shows `directory.empty` only — „Produkt vorschlagen“ comes with S52 (2 (a), UX copy U196); no checkbox „Mit Konformitätsbericht“ until `ConformanceReport` (SPEC v2.76-2, O-33). The 840 px breakpoint is the **page's own width**, measured (the toggle, the closed panel and the place of the sort follow it); below it „Filter und Sortierung (n aktiv)“ counts the set filters — use case, app types, procedures, one channel — never the sort (4 (a)); below 600 px `directory.filter.hint.mobile` in the panel instead of the field hints. Excluded app types and procedures stay in their select, unavailable, with the reason line of S10 (`criteria.select.excluded.*`) in the option; a value a higher filter makes invalid is removed and `directory.filter.reset` announced. The chosen values of a filter select wrap instead of being cut off. Without a vendor the result shows only the app types; without app types `directory.product.vendor`. `mat-paginator` with first/last buttons and the labels `common.paginator.*` (U195), the page size hidden; a page change is announced by the paginator's range only, a sort change by `directory.sort.updated`, every other change by `directory.results` (throttled) |
| S41 as built (1.53) | `/produkte/:id`, public (Figma `2025:676`, 320 px `2039:2139`, compared in a browser at 1440 px and 320 px with an open card). As the S41 row of §5.2, with: the copy button `directory.product.copyLink` below the entry counts (no frame shows it; v1.13 put it in the title row, which would push the H1 aside at 320 px) and, when the clipboard is refused, `criteria.share.copyFailed` with the address (U202); the compare hint `directory.product.compare.login` takes the place of the compare select for anonymous users, beside the sort from 600 px; the sort offers „Zuletzt veröffentlicht“ and „Name“ only (owner decision S7-28 3 (a)); the compare select lists the saved lists, then the copies of running projects (2 (a)(i)); every card starts closed (the frame shows the first one open to show the card) and stays in the DOM, hidden, for the row's `aria-controls`; K2 and K1 side by side keep their own height. No „Zu einem Projekt hinzufügen“ (sprint 08), no „Erfahrungsbericht schreiben“ and no „Eintrag ansehen“ until S51 and S42 (6 (a)). The section titles H2 in headline-small, the H1 headline-small below 600 px |
| S42 as built (1.54) | `/eintraege/:id`, public (Figma 360 px `2132:3382`, desktop `2054:2542`, compared in a browser at 1440 px and 360 px). As the S42 row of §5.2, with: the comparison is the list chosen in S41's compare select, remembered in memory for the tab — S42 has no compare select, and a direct link, a reload or another organisation shows the public view (owner decision S7-29 D1 (a)); with a list, the line `signals.fulfillment.title.config` under the intro names it (D2 (a)); the intro stays a paragraph above legend and select, as the frame shows, and names the table through `aria-describedby` instead of being its `<caption>`; the filter offers every level and, with a list, „Damals nicht im Katalog“ (`signals.fulfillment.notCovered.term`), and with no row left `criteria.list.emptyFilter` (D3 (a)); the criterion is the plain-language title where the catalog has one; „Frühere Fassung vom … ansehen“ is a link per version that is neither shown nor current, newest first, and `directory.entry.olderVersion.current` is a link inside the notice; another `?fassung=` keeps the page and focuses the H1; `#einschaetzung-je-kriterium` (K1's link on S41) focuses the table's H2. The page fills the content column, so the card has its wide layout from 840 px as the frame |
| S50 and the profile choice as built (1.56) | `/beitragen/profil`, signed in (no Figma frame; seen in a browser at 1280 px, 360 px dark and 320 px). **S50:** H1 `contribute.profile.title`, intro `contribute.profile.intro`, then the form card as S20: `common.requiredNote`, „Anzeigename“ (outlined, `autocomplete="off"`) with the hint `contribute.profile.name.hint` — a `mat-hint` in a field that grows with it (`subscriptSizing="dynamic"`); while the field shows an error Material shows the error in its place —, the field group `contribute.profile.kind` with four radio buttons and no preselection, then `contribute.profile.submit` (full width below 600 px, bottom right from there) with the button spinner. Checked on submit (§6.4): `errors.field.required`, `errors.field.maxLength` (60, counted without the spaces at the ends and with runs of spaces as one), `errors.field.requiredChoice` under the group; a taken name `contribute.profile.name.taken` at the field and in the summary until the field is edited; an unconfirmed address the notice of S20 with the focus. No character counter (no text). After creation: the page the caller named, else S40 until S53 exists, and the announcement `contribute.profile.created`. **As a dialog** (`publish.step3.createProfile`): S13 dialog rules, title `contribute.profile.title`, the intro, the same form with `common.actions.cancel` before the submit button; the actions scroll with the form. **Profile choice** (`pa-profile-chooser`; S35 step 3, S51, S55): a field group whose `legend` is the screen's own text, an optional hint, one radio button per profile with „{{displayName}} · {{kind}}“ (`signals.source.kind.*`, as K3; a long name breaks), no preselection, the screen's error under the group, then the outlined button „Neues Beitragsprofil anlegen“ (full width below 600 px), which opens the dialog; the new profile is chosen and announced, the focus returns to the button. Without a profile only the button shows. No colour tells kinds apart |
| S32 list dialog as built (1.48) | No Figma frame; the S13 dialog rules as S31 (owner decision O-S7-3, UX copy U192, U193). **On S32**, for Editor and Owner of a project that is not archived: without a list the outlined `projects.detail.noCriteria.cta` „Kriterienliste zuordnen“ below the `noCriteria` notice; with a list the text button `projects.detail.criteria.replace` „Kriterienliste ersetzen“ below `copyNote` — the place where `criteriaLocked` stands once the list is locked (the frame `2148:3877` shows that state), so the two never show together; „Kriterienliste anpassen“ stays in the card head. **The dialog:** H2 `projects.criteria.assign.title` / `projects.criteria.replace.title`; the required `mat-select` `projects.criteria.list` (first focus) with the organisation's saved lists by name and the hint `projects.criteria.list.hint`; when replacing, `pa-notice` Attention `projects.criteria.replace.warning` above the actions, which is also the description (`aria-describedby`) of the submit button; without saved lists `pa-notice` Info `projects.criteria.noLists` and only „Abbrechen“. Actions „Abbrechen“ and `projects.criteria.assign.submit` „Zuordnen“ / `projects.criteria.replace.submit` „Ersetzen“ (spinner and `aria-disabled` while sending); submitting without a choice shows the error summary. Errors as S31: `projects.criteria.error.title` with `projects.criteria.error`, the confirmation notice, S37 over the dialog for a conflict. **After it:** S32 reads the project again, its H1 takes the focus and `projects.criteria.assigned` is announced; after a refusal for the lock or an archived project S32 shows that notice in place of the action and announces its text. Below 600 px the dialog fills the screen and stacks its actions (S13-M) |
| Dialog „Projekt bearbeiten“ as built (1.39) | S13 dialog rules as S31: H2 `projects.edit.title`, the field `projects.create.name` (first focus, value the current name, checked on submit as in S31 with the error summary), below it „Stand“ (`projects.status.label`, title/small) as a `mat-radio-group` with `projects.status.open` / `.done` / `.archived`, one per line. For an archived project `pa-notice` Info `projects.archived.note` instead of the name field and the first focus on the chosen status. Actions „Abbrechen“ and „Speichern“ (`common.actions.*`; spinner, `aria-disabled` while sending; stacked below 600 px). Nothing changed closes without a request; success closes, returns the focus to „Projekt bearbeiten“ and announces `projects.edit.saved`; `pa-confirm-required-notice` for `email-unconfirmed`; the error notice `projects.edit.error.title` with `projects.edit.error`, `projects.archived.note` (409 `project-archived`) or `errors.antiforgery` (U177) |
| S11 of a project copy as built (1.37) | `/projekte/:id/kriterienliste` (D4 (a)), the page of a saved list (S11, Figma `2020:70`) with: below the H1 `pa-notice` Info `criteria.list.projectCopy` (and `projects.archived.note` for an archived project); no „Auswahl ändern“, no „Freigabelink erstellen“, no older-release notice; cards editable for Editor and Owner, read-only for a Reader and on an archived project (D3 (a)); action bar with „Liste exportieren“. Page title `pageTitle.project.criteria` (D6 (a)). No frame of its own Since 1.47 (S7-06, #429, owner decision O-S7-2 (a)) `pa-breadcrumb` above the H1, as on S32 and S34: „Projekte“ (link to S30) › the project name (link to S32) › the H1 of the page as text with `aria-current="page"`; shown in project-copy mode only, also for a Reader and on an archived project, never on `/kriterienlisten/:id` or S16. Leaving the page through the path still reports the criteria taken in to S32 (`criteriaAdded`). No Figma frame shows this variant; the Figma frame of S11 (`2020:70`) stays as it is. |
| S12 as built (1.26) | S13 dialog rules: H2 title, the name field (first focus) with hint, the organisation note, the error summary on submit, `pa-confirm-required-notice` for an unconfirmed address (takes the focus), the error notice `criteria.save.error.title` above the actions (`release-mismatch`: „Schließen“ only, focused); success opens the saved list. *1.49 (S7-13):* after `release-mismatch` „Schließen“ (text button) and „Kriterien neu laden“ (`criteria.save.outdated.reload`, filled, takes the focus) in place of „Abbrechen“ and „Liste speichern“, as S13 (1.34); it closes the dialog and loads S11 for the active release, the selection kept and the per-criterion changes dropped; the focus then goes to the H1 of S11 |
| Saved list (1.26; editing as built in S5-21b, recorded in 1.46) | `/kriterienlisten/:id`. **Editor and Owner** of the list's organisation (the role comes from the membership in the list's organisation, not from the organisation the header shows): S11 as on the draft — checkboxes, notes, K5 menu, filter row and the action bar `pa-criteria-action-bar` (shared with S11); every change is saved at once, a note after a pause in typing, a failed save is undone with the general error (S5-21b 1a); „Auswahl ändern“ below the H1 opens S10 at `/kriterienlisten/:id/auswahl` apart from the draft, „Abbrechen“ leads back (2a); on a list of an older release it is hidden and a notice offers „Neue Liste mit derselben Auswahl“, with a report on the new list; „Liste exportieren“ opens S13 for the stored list; „Liste löschen“ is on S14 (`ConfirmDialog`). **Readers** (5b, 6a): read only as follows, with the filter row and an action bar with only „Liste exportieren“, without the older-release notice. Read only (Readers, and the mode S16 uses): H1 = list name, summary, priority note, counts, cards without checkbox and note field (the note as text under H3 „Notiz“), K5 as text with the override line and without menu or „Empfehlung wiederherstellen“; no filter row, „Auswahl ändern“ or action bar — the read-only mode S16 will use |
| S15 as built (1.27) | Opened by „Freigabelink erstellen“ under the H1 of a saved list, for Editor and Owner (2a). S13 dialog rules: H2 title, `criteria.share.intro`, the focus on the dialog until the dates are loaded, then into „Gültig bis“ — the browser's date field (B (a)) with the server's default and `min`/`max`, hint `criteria.share.expiry.hint`, `criteria.share.expiry.error` with the error summary on submit. „Link erstellen“ keeps the dialog open (5a): the read-only field „Freigabelink“ with `criteria.share.link.hint` takes the focus, „Link kopieren“ announces `criteria.share.copied` or shows `criteria.share.copyFailed` (`pa-notice` attention) and selects the link. H3 „Gültige Links“ with one line per link (`criteria.share.active.item`, the button described by it) and „Link ungültig machen“, which revokes at once, announces `criteria.share.revoked` and moves the focus to the next link's button, else to the H3 (3a); `criteria.share.active.empty` without links. `pa-confirm-required-notice` for an unconfirmed address (takes the focus); the error notice `criteria.share.error.title` above the actions; a failed load offers `common.actions.retry`. Actions: „Schließen“, „Link erstellen“ |
| S16 as built (1.27) | `/geteilt/:token`, no sign-in; the header as the session is (4a). The read-only mode of a saved list (6a): H1 `criteria.shared.title`, an info notice with `criteria.shared.note` and the outlined link „Kriterien zusammenstellen“ to S10, the summary, the priority note, the counts and the read-only cards (detail panel kept); no filter row, no action bar. A link that does not work: H1 `criteria.shared.invalid.title` and `criteria.shared.invalid`; page title `pageTitle.criteria.sharedInvalid` |
| S33 candidate form | S34a title row and tabs; private section visually separated (`candidate.form.privateSection`) |
| S33 as built (1.38) | `/projekte/:id/produkte/neu` and `/projekte/:id/produkte/:pid/bearbeiten`, signed in; reached by its address (D4 (a)) and, since S6-14, from the menu „Produkt hinzufügen“ of S32 (`.new`). H1 `candidate.form.title.new` / `.edit`; when editing, the tabs of S34 below it with Überblick selected and the form in its panel. `common.requiredNote`, then a card (S20's form card) with Produktname (required, ≤ 200), Anbieter, Webseite des Anbieters (`type="url"`, https only), „Was kann das Produkt? (Stichworte)“ (textarea), all but the name with `common.optional` (U176); then the section „Nur für Ihre Organisation“ (H2 `candidate.form.privateSection`, title/large) on `surface-container-low` with an `outline` border, `candidate.form.privateSection.text`, Ansprechpersonen and Interne Notizen (textareas). Checked on submit with the error summary (§6.4; maximum lengths as the server's, an https address `errors.field.url`); `pa-confirm-required-notice` for an unconfirmed address. Actions „Abbrechen“ (back to S32 for a new product, to S34 when editing) and „Speichern“ (filled, spinner, `aria-disabled` while sending), stacked below 600 px, right-aligned from 600 px; at most 40rem wide. Success opens S34 Überblick (focus on its H1). A Reader sees „Kein Zugriff“ in place, an archived project `projects.archived.note` instead of the form. Page titles `pageTitle.candidate.new` / `.edit` (U171) |
| S34 as built (1.38) | As §5.1 with these differences: H1 = product name, then `candidate.vendorLine` („Anbieter: …“, U174; without a vendor no line) and `projects.archived.note` for an archived project; the title row holds the H1 and, since S8-14, the outlined link „Im Produktverzeichnis veröffentlichen“ with `candidate.publish.cta.hint` under it (right-aligned from 600 px, under the H1 below) — see „S35 as built“; the path `pa-breadcrumb` of S32 above the H1 since S6-14 (1.39). **Tabs** (`pa-candidate-tabs`): `mat-tab-nav-bar` not stretched, with its `mat-tab-nav-panel` — Angular Material 22 requires the panel, so the tabs are `role="tab"` with `aria-selected` and arrow keys, and the page is the `tabpanel` named by the selected tab (S6-16 F8); each tab is still a route with its own page title. **Überblick:** four outlined cards (`<section>`s without accessible names, D5 (a)), padding md / lg from 600 px; „Produktangaben“ `<dl>` (dt above dd below 600 px, a 10.5rem term column from 600 px) with the S33 labels as terms (the frame shortens two: „Was kann das Produkt?“, „Ansprechpersonen“), empty optional facts left out, „Anwendungstyp“ from the copy or `candidate.overview.appType.none`, „Im Produktverzeichnis“ `candidate.overview.directory.none`; „Stand der Bewertung“ with the test status line (with evidences `projects.detail.row.tested.evidences`), progress, K1 (H4), the collapsed legend and the two text buttons as links; without a list `projects.detail.noCriteria` instead of progress and K1; „Veröffentlichung“ with `.none` and `.explain`; the private card on `surface-container-low`. „Bearbeiten“ (described by its card's heading) only for Editor and Owner of a project that is not archived. Prüfnachweis and Einschätzung: rows „S34a as built“ and „S34b as built“ below |
| S34a as built (1.40) | As §5.1 (S34a, S34a-L `2144:3508`) with these differences, below the H1, vendor line and tabs of S34 (the publish button with its hint in the title row of S34 since S8-14). Opened by „Zum Prüfnachweis“ of S35, the focus goes to the chosen option of the radio group instead of the H1; the page title is announced as always. The radio group sits in an outlined card (fieldset, legend `candidate.evidence.tested`, hint `candidate.evidence.tested.hint` linked by `aria-describedby`); while the status is not „Ja“, `candidate.evidence.details.hint` follows the card. With „Ja“: H2 `candidate.evidence.list.title`, then `common.requiredNote` (forms with required fields, U176; not in the frame), then one outlined card per evidence with a focusable H3 (`candidate.evidence.list.item`, `.item.untyped` without a kind). Fields one per row below 600 px; from 600 px a two-column grid at most 40rem wide: „Art der Prüfung“ (and the name of „Andere Prüfung“ right after it) across both columns, then Wer hat geprüft? | Datum, Geprüfte Version | Link, the private note across both columns with its label **above** the field (too long to float at 320 px; §2.2 „Forms“, owner decision S6-17 D7 (a)) and the hint „Nur für Ihre Organisation: “ + `candidate.form.privateSection.text`. The list of „Art der Prüfung“ separates „Andere Prüfung“ (two lines) and „Eigene Prüfung ohne festes Verfahren“ with a top border on „Andere Prüfung“ instead of a divider element (a separator is no allowed child of a listbox). **Datum der Prüfung** is a text field TT.MM.JJJJ with `common.date.hint` (example: today) and no calendar toggle until the UX copy has the calendar's texts (D6 (a)). The first card appears when „Ja“ is chosen without evidences; a card nobody typed into is not saved (D4 (b)). „Prüfnachweis n entfernen“ and „Weiteren Prüfnachweis hinzufügen“ are text buttons; removing a saved evidence takes effect on „Speichern“. Leaving „Ja“ with evidences opens the confirmation dialog (title `.statusChange.title`, text `.statusChange`, action `.statusChange.confirm`, D2 (a)); „Abbrechen“ keeps „Ja“. **One „Speichern“** (filled button, right-aligned from 600 px) for status and cards (D1 (a)); success announces `candidate.evidence.saved` and keeps the focus (D3 (a)); errors use the S20 pattern with lines „Prüfnachweis n – Feld: Fehler“. Readers and archived projects: read only since S6-22, see the row of 1.45 below (D5 (a)) |
| S34b as built (part a, 1.41) | As §5.1 (S34b `2022:841`, S34b-M `2136:3127`) and §4.6, below the H1, vendor line and tabs of S34: `candidate.assessment.intro`, `candidate.assessment.unionNote` as an info notice once above the list when the server says the levels come from several procedures, then one K6 per requirement criterion (an outlined card on `surface-container-lowest`; its plain-language title, or its title until there is one, as legend; from 600 px the question and the radios in a row that wraps, then the note field; below 600 px the select „Einschätzung“ and the note behind „Begründung hinzufügen/bearbeiten“, collapsed also when a note exists, as the 360 frame). **Difference to the frames:** the note's question „Worauf stützt sich Ihre Einschätzung? (optional)“ is a visible label above its field, not a floating label inside it (§2.2 „Forms“; at 320 px the floating label was cut off, as on S34a, S6-17 D7 (a)). Then one card per „Geprüft nach …“ criterion: title (K6 title style), value line, hint (body/small), the text button „Prüfnachweis bearbeiten“ (a link to S34a, described by the title). Autosave without a spinner; the announcement is the feedback (§6.2). Without a list: `projects.detail.noCriteria` as an info notice; a failed read: the S80 texts as an error notice. Readers and archived projects: the read-only view of the row below (S6-22a). **Part b (1.42):** after the intro the progress row of the frames — `candidate.assessment.progress` (title/small) and `candidate.assessment.list` (body/small) side by side, the checkbox `candidate.assessment.filter.unassessed` right-aligned from 600 px, below them on narrow screens —, then `pa-rating-legend` (the list's levels and „Nicht eingeschätzt“; from 600 px expanded until the user's first assessment, below collapsed; the first assessment stores „collapsed“ but the legend stays open on that visit, S6-19b (a); opening or closing it is remembered as a user setting, S6-19 Q1 (b)), then the union note directly above the list. The filter takes effect when it is changed: a row assessed meanwhile stays; the derived rows are hidden while it is on; with no criterion left `criteria.list.emptyFilter` |
| S34 for Readers and archived projects, and removing a product, as built (1.45) | No frame (§5.3 patterns; owner decisions S6-22 D2 (a), D4 (a)). **Removing (R-CAN-09):** on Überblick, below the four cards, its own row with the outlined button `candidate.remove` at the start of the row — the last element of the tab in DOM and tab order, because it cannot be undone; only for Editor and Owner of a project that is not archived. It opens the confirmation dialog (as S36: `ConfirmDialog`, focus on the title `candidate.remove.title`, text `candidate.remove.body` with the product's name, „Abbrechen“ and the filled `candidate.remove.confirm`; Escape returns the focus to the button). After the removal S32 opens with the focus on its H1 and `candidate.removed` is announced (before the page title); no snackbar. A stale version shows the general error (no S37), and the tab shows the product as stored. `candidate.remove.publishedNote` comes with step 6. **Read only (R-CAN-10):** a Reader, and everyone in an archived project, sees the three tabs without any input. *Überblick:* as built, without „Bearbeiten“ and the removal. *S34a:* the same outlined cards as the form. The first holds a `<dl>` with the term `candidate.evidence.tested` and the stored answer (`candidate.evidence.tested.yes` / `.no` / `.unknown`); no hint. With „Ja“ and evidences: H2 `candidate.evidence.list.title`, then one card per evidence with the H3 of the form (`candidate.evidence.list.item`) and a `<dl>` — `candidate.evidence.testType`, for „Andere Prüfung“ `candidate.evidence.testType.otherName`, `candidate.evidence.testedBy`, `candidate.evidence.testDate` (TT.MM.JJJJ), then only when filled `candidate.evidence.version.heading`, `candidate.evidence.url.heading` (the address as a link) and `candidate.evidence.qualification.heading`, whose value is followed by a second line in body/small „`candidate.form.privateSection`: `candidate.form.privateSection.text`“ (UX copy U190). The `<dl>` as on Überblick: term above value below 600 px, a 10.5rem column of terms from 600 px; term label/medium, value body/medium, typed text keeps its line breaks. *S34b:* the progress row without the filter, `pa-rating-legend` (its state as for the form; the only button of the tab), then per requirement criterion an outlined card like K6's with the criterion title as H2 in K6's title style (title/medium) and a `<dl>`, term above value in every width: `candidate.assessment.select` with the level (`assessment.value.*`) and, when there is one, `candidate.assessment.note.heading` with the note (U191); then the derived rows as built, without `assessment.procedure.derived.edit`. No intro, no `candidate.assessment.unionNote`. Without a list `projects.detail.noCriteria`; a failed read the S80 texts, as for the form |
| S37 as built (part a, 1.43) | As §5.1 (Figma `2056:2519`, compared in a browser at 1440 px and 360 px, both appearances): `MatDialog` with `role="alertdialog"`, panel class `pa-dialog` (S13 sizes: full screen below 600 px with the actions stacked in DOM order, „Meine Änderungen kopieren“ last), H2 `conflict.title`, the body (`conflict.body` with the editor's display name, `conflict.body.unknown` without one, UX copy U188) as the dialog's description, `pa-notice` attention `conflict.reload.hint`, then „Neue Fassung laden“ (text) and „Meine Änderungen kopieren“ (filled, first focus). Copying writes „label: value“ per changed field (in S34a under each card's heading, U189) and announces `conflict.copied`; a refused clipboard shows the general error. Used by „Projekt bearbeiten“ (S37 opens over that dialog — the frame shows it over a page; „Neue Fassung laden“ closes both and S32 is read again), S33 and S34a (read again, focus to the H1). Escape returns the focus to „Speichern“, which opens S37 again without a request until the resource is read again. The saved-list edits on S11 and the selection change on S10 follow (S6-21b) |
| S37 as built (part b, 1.44) | The same dialog on S11 and on S10 of a saved list. **S11** (a saved list and a project's copy): an autosaved change that is refused opens S37; the cards keep what the user did (the refused change is not undone, D3 (a)); nothing more is saved, and every further change — a checkbox, a level, a weight, a note after its 800 ms pause — opens S37 again, so the focus returns to that control on Escape. The copied text has one group per changed criterion under the card's H2 (U189). „Neue Fassung laden“ shows the stored list in place with the loading bar and moves the focus to the H1. **S10** (`/kriterienlisten/:id/auswahl`): S37 after „Kriterienliste anzeigen“, with the changed layers under the labels of the S11 summary; after Escape the button opens S37 again without a request; „Neue Fassung laden“ opens the list's page (its route change focuses the H1) |
| S35 steps 1, 3, 4 | S35 step 2 and S55 step patterns |
| S35 as built (1.59) | `/projekte/:id/produkte/:pid/veroeffentlichen`, Editor and Owner only (a Reader gets „Kein Zugriff“, an archived project `projects.archived.note` and „Zurück zum Produkt“); compared with `2023:633` and `2053:2438` at 1440 px and 360 px. **Entry point** on S34: the outlined link `candidate.publish.cta` in the title row while the candidate has no entry, never `aria-disabled`; `candidate.publish.cta.hint` under it and in its `aria-describedby` only while the test status is „Nicht bekannt“. **Path** „Projekte › {{project}} › {{product}} › Veröffentlichen“ (`publish.breadcrumb`), H1 `publish.title`, intro. **Blocked** (frame `2023:633`): the attention notice `publish.blocked.title` / `.testStatus` and the filled link „Zum Prüfnachweis“ (→ S34a, focus on the chosen option of its radio group); without a list the attention notice `publish.blocked.noCriteria.title` / `.noCriteria` and the outlined button `projects.detail.noCriteria.cta`, which opens the dialog of S32 and then shows the stepper as a page changed in place (H1 focused, title announced); both when both apply, the test status first (S8-14a 4); then `publish.blocked.nextSteps` and the text link „Zurück zum Produkt“. **Stepper** (frame `2053:2438`): `pa-stepper` linear, its step line `criteria.select.stepLabel` below 600 px; each step an outlined card with the step name as H2 (focused on a step change), the actions under the card — „Zurück“ (text) at the start, „Weiter“ / „Eintrag veröffentlichen“ (filled) at the end from 600 px, stacked in DOM order below. **Step 1**: field group `publish.step1.question` (legend), `publish.step1.matches` above the matches, one radio per match with its name, then `candidate.vendorLine` and the website on their own lines in `on-surface-variant`, last `publish.step1.newProduct`; no preselection; without a match only the new product; `errors.field.requiredChoice` under the group with the focus on the first option. With an entry the step shows done and the stepper opens at step 2 without „Zurück“. **Step 2** as the frame: two `surface-container-low` boxes side by side from 600 px (stacked below), each an H3 and a real list; the attention notice `publish.step2.checkNotes`; the text link `publish.step2.editAssessments` → S34b, where the text link `publish.backToPublish` comes first and returns to step 2 with the form kept (in memory) until the tab is left. **Step 3**: `pa-profile-chooser` with `publish.step3.question` / `.hint`, then the info notice `publish.step3.sourceNote`; `profile-mismatch` shows the error notice `publish.error.title` / `.profileMismatch` above the chooser, focused. **Step 4**: the error summary, the checkbox `publish.step4.confirm` with `publish.step4.confirm.error` under it, `publish.step4.snapshotNote`; a refused send shows the error notice `publish.error.title` with `publish.error.busy` (`conflict`), `errors.server.body` (`request-conflict`) or `errors.antiforgery`, focused, or the notice of S20 for an unconfirmed address; the button spinner while sending. **Success** in place: H1 `publish.success.title` (focused, `pageTitle.publish.success`), `publish.success.text`, filled link `publish.success.view` → S42 and „Zurück zum Produkt“ |
| S34 with an entry, S35 updating and S36 as built (1.60) | **S34** (Figma desktop `2097:2627` shows this state; compared by structure, no browser screenshot in S8-15a): for the profile's user as Editor or Owner of a project that is not archived the outlined link `candidate.published.republish` „Eintrag aktualisieren“ takes the place of `candidate.publish.cta` in the title row, on all three tabs, with `candidate.published.changed` as its hint under it and in its `aria-describedby` while a published field changed (pattern of `candidate.publish.cta.hint`; owner decision S8-15 D4 (a)). The card „Veröffentlichung“: `candidate.published.status` with the day, `candidate.published.profile` (D1 (a)) or, for another Editor or Owner of a project that is not archived, `pa-notice` Info `candidate.published.otherProfile`; then the text button `candidate.published.withdraw` for every Editor and Owner (archived too) and for the profile's user. Its H2 is focusable (`tabindex="-1"`) and takes the focus after a withdrawal, when the button is gone; `publish.withdraw.done` is announced. „Im Produktverzeichnis“ in „Produktangaben“ is left out while the candidate has an entry (D5 (a); the row with the product follows with S8-21). **S35 updating:** H1 `publish.update.title`, the button `publish.update.submit`, the success H1 `publish.update.success.title` (D2 (a)); step 1 skipped as before; step 3 without `pa-profile-chooser`: `publish.step3.fixed` with the profile, `publish.step3.hint`, the channel note; for another user's entry `pa-notice` Fehler `publish.error.profileMismatch` (focusable, „Weiter“ focuses it). **S36** (no Figma frame, TD-80; S13 dialog rules): `MatDialog` with panel class `pa-dialog`, the first focus on the H2 `publish.withdraw.title`, `publish.withdraw.body`, then the text button `publish.withdraw.keep` and the filled `publish.withdraw.confirm` (stacked below 600 px in DOM order, the action last). While sending: spinner before the label, `aria-disabled`, neither Escape, the backdrop nor „Eintrag behalten“ closes it. A failure: `pa-notice` Fehler `publish.withdraw.error.title` (live assertive) above the actions with `publish.error.busy`, `errors.antiforgery` or `errors.server.body` (D3 (a)). When it does not fit (400 % zoom) the whole panel scrolls with the actions inside it, never the content alone, as the session warning (O-S8-1); `ConfirmDialog` does the same. One component (`features/directory/dialogs/withdraw-dialog/`) for S34 and S53. **Removing** a product with an entry: the confirmation adds `candidate.remove.publishedNote` with the profile's name as a second paragraph (`ConfirmDialog` `note`) |
| S51 as built (1.61) | `/produkte/:id/erfahrungsbericht`, signed in only (owner decision S8-16 1 (a): `authGuard` leads a signed-out user to S01 and back); compared with `2026:1036`, `2039:1803` and 360 px `2136:4005` in a browser at 1440 px, 360 px and 320 px, light and dark. As the S51 row of §5.1, with: **Path** „Produkte › {{product}} › Erfahrungsbericht“ (`contribute.report.breadcrumb`, U228). **Form card** (outlined, corner-medium): `common.requiredNote`, the error summary only when it has lines (Figma S51-E: inside the card, under the note), then `pa-profile-chooser` with `contribute.report.profile` and `publish.step3.hint` (owner decision 4 (a); radios per U212 instead of the frame's select, whose hint has no key), without a profile `contribute.report.noProfile` above it; „Ihre Erfahrung“ with its floating label and hint (autosize, five rows); the assistive-technology field, the version and the app types each with its question as visible text above (body-large) and `aria-labelledby` on the control, the short label inside; the text button `contribute.report.assessment` as a disclosure (`aria-expanded`, `aria-controls`; the focus stays) — the open panel holds `contribute.report.assessment.note` (info notice), the search `criteria.list.search` and the groups by product part, each an H2 (title-large), „Allgemeine Kriterien“ (`contribute.report.assessment.generalPart`, U230) first, with one K6 per criterion (radios from 600 px, compact below; no autosave; `common.results.shown` announced on search and after other app types); the consent checkbox with its error (body-small, error colour) and the hint `contribute.report.consent.withdraw` both in its `aria-describedby`. The summary line of the consent is the message alone (S51-E). The frame's counter „2 Angaben“ with one line is a frame error: every error is a line. **Below the card:** a failed send shows `pa-notice` Fehler `contribute.report.error.title` (U229) with `contribute.report.rateLimited`, `errors.antiforgery` or `errors.server.body`, focused; an unconfirmed address the notice of S20. Actions: „Abbrechen“ (text link to S41) and „Erfahrungsbericht veröffentlichen“ (filled, spinner and `aria-disabled` while sending), right-aligned from 600 px, stacked below with the primary last. No character counter (no text; SPEC v2.94-1). **After the send** S41 with `pa-notice` Info `contribute.report.success` below the H1 until it is left, announced (6 (a)). **S41:** the outlined link `directory.product.writeReport` last in „Unabhängige Angaben“, also signed out |
| S53 as built (1.62) | `/beitragen`, signed in, also without an organisation (Figma `2056:2334`; compared with the frame by structure in S8-18b, no browser screenshot — the local E2E stack was another session's). H1 `contribute.title`, `contribute.intro`, H2 `contribute.mine`, then a `<ul>` without bullets with one `pa-contribution-item` card per contribution, the newest publication first; without any, `contribute.mine.empty` and the filled button „Produkt suchen“ (S40). Below the list the link `publish.step3.createProfile` „Neues Beitragsprofil anlegen“ to S50 on its own 48 px line (UX copy U236) — the frame shows no such link; `contribute.mine.vendorCta` takes the place below it with S8-19. „Veröffentlichung zurückziehen“ opens S36 with `contribute.mine.withdraw.reportNote` (report), `contribute.mine.withdraw.testResultNote` (test result, U234) or `publish.withdraw.body` (entry from a project); afterwards the list is read again, the item's status line takes the focus and `publish.withdraw.done` is announced. A list that cannot be read shows the S80 server text in place. „Beitragen“ in the main navigation after „Produkte“ in every header state and in the compact menu, current on S53 and S50 (owner decision S8-18 D1 (a)); S50 returns to S53 |
| S52 as built (1.63) | `/beitragen/produkt-vorschlagen`, signed in only (`authGuard`, as S51); no Figma frame (TD-80), seen in a browser at 1280 px, 360 px and 320 px. As the S50 page (Handoff §5.3 „S50 and the profile choice as built“): H1 `contribute.productRequest.title` (headline-small below 600 px, headline-large from it), the intro, the form card (outlined, at most 40rem wide) with `common.requiredNote`, the error summary only with lines, „Produktname“ and „Anbieter“ (outlined, required) and „Webseite des Produkts (optional)“ (`type="url"`), then „Vorschlag senden“ (filled, full width below 600 px, bottom right from there; spinner and `aria-disabled` while sending). Checked on submit (§6.4): `errors.field.required`, `.maxLength`, `.url`; a server field error at its field; antiforgery a line of the summary; an unconfirmed address the notice of S20, focused. After the send `pa-notice` Info `contribute.productRequest.sent` with the server's working days replaces the form and takes the focus (6 (a)); the H1 and the page title stay. **S40:** the outlined link `directory.empty.suggest` below the empty text (and the sort) — the only way to S52 (7 (a)); signed out it leads to S01 first |
| S80 error pages | H1 + text + `errors.home` button; page title = H1 |
| Footer | Not designed: simple `<footer>` with a link list (`shell.footer.*`) on `surface-container`, body/medium links, wraps on narrow screens |
| Session warning (A11Y-04) | `MatDialog` with `role="alertdialog"`, focus on `shell.session.warning.stay`; the shell reads `expiresAt` and `absoluteExpiresAt` from `GET /auth/session` at start and from the response headers `X-Session-Expires-At` / `X-Session-Absolute-Expires-At` afterwards; "Angemeldet bleiben" calls `POST /auth/session/extend` (Identity cookie session, ARCHITECTURE C50, C60). Warning 5 minutes before the earlier of the idle limit (30 min) and the absolute limit (8 h); before the absolute limit show `shell.session.warning.absolute` without the extend button (C52) |
| Session warning as built (1.30) | Opened by the shell, without a Figma frame (H4): H2 `shell.session.warning.title`, the text (`.body`, or `.absolute` when the absolute limit is the earlier one; with `.one` for one minute, UX copy U160), the dialog described by it. Actions, DOM order = visual order, stacked below 600 px with the focused action last: „Jetzt abmelden“ (text button; signs out as „Abmelden“ in the menu „Konto“) and „Angemeldet bleiben“ (filled, first focus) or, before the absolute limit, „Schließen“ (filled, first focus) (D2 (a)). The minutes change at most once a minute, without a new announcement. „Angemeldet bleiben“ announces `shell.session.extended` and closes, the focus goes back to where it was; a failed extension keeps the dialog. Esc closes without extending. When the limit passes, the login overlay replaces the warning (D1 (b)). **1.57 (O-S8-1, #502):** when the panel is too low for its content (320 × 256 px at 400 % zoom), the whole panel scrolls — title, text and actions together, the actions inside the scroll —, never the text on its own, which held no focusable element; where everything fits the panel looks as before (full screen below 600 px with the actions at the bottom) |
| S60 settings (v1.13) | Form card as in S51; fieldsets „Sprache“ (only Deutsch, hint `settings.language.hint`), „Erscheinungsbild“ (`settings.appearance.*`, radio group), „Bewegung und Animationen“, „Kontrast“ (only the system option until H2); changes apply immediately and announce `settings.saved` |
| S60 as built (1.28) | `/einstellungen`, signed in only; „Einstellungen“ in the menu „Konto“ and the compact menu after „Kriterienlisten“. The page reads the settings when it opens (loading bar; a failed read shows S80 in place). H1 `settings.title`, `settings.intro`, one outlined card (as S20) with four `fieldset`s of radio groups, legends in title-small: „Sprache“ with the one chosen option `settings.language.de` and `settings.language.hint` linked by `aria-describedby` (D1 (a)); „Erscheinungsbild“ (system / Hell / Dunkel); „Bewegung und Animationen“ (system / Bewegungen reduzieren); „Kontrast“ with only `settings.contrast.system` until H2. No `common.requiredNote` (nothing is required) and no actions: a choice applies at once without reload and is saved; `settings.saved` is announced when the newest choice is stored. A failed save shows the system states of §6.5 (offline notice, S80, snackbar) and the choice stays applied for the session (D2 (a)) |
| S61 as built (1.29) | `/konto`, signed in only; „Konto“ in the menu „Konto“ and the compact menu. The page reads the account when it opens (loading bar; a failed read shows S80 in place). H1 `account.title`; for an unconfirmed address the notice `auth.confirm.required` with `auth.confirm.resend`; two outlined cards (as S60), each with H2, text and one outlined button bottom right (over the whole width below 600 px): `account.export.*` — the button hands the JSON file to the download, spinner and `aria-disabled` meanwhile — and `account.delete.*`. No change of e-mail address or password (owner decision S5-28 1a). „Konto löschen“ opens a dialog as S13 (focus on its title): `account.delete.confirm.body`, one outlined field labelled `auth.login.email` (UX copy U159), „Konto behalten“ and „Konto endgültig löschen“, which is `aria-disabled` and focusable until the address matches, with the reason `account.delete.confirm.unavailable` visible below the buttons and linked by `aria-describedby`. After the deletion the start page shows with the focus on its H1, without a message (decision P3 (a)). A refusal (409 `sole-owner`) shows `pa-notice` Error `account.delete.error.title` (`role="alert"`) in the deletion card with `account.delete.soleOwner` once per organisation (U158) |
| S71 legal pages (v1.13) | Content column, H1 `legal.*.title`, Markdown rendered with real headings and lists; links in the footer |
| S71 as built (1.35) | `/impressum`, `/datenschutz`, `/barrierefreiheit`, without an account, no Figma frame. One column of the full `main` width with `--pa-space-md` between blocks: H1 `legal.*.title` (headline/medium, hyphenated), then — while the page's file is a placeholder — `pa-notice` Info `legal.placeholder`, then the Markdown of `content/legal/*.de.md`: `##` → H2 in headline/small with `--pa-space-sm` more above it, `###` → H3 in title/medium, `####` → H4 in title/small (all hyphenated); paragraphs, lists, bold and links as `pa-catalog-text` (body/medium; a link opens in a new tab with `common.newTab`). Page title and H1 focus as on every page (ARCHITECTURE C169) |
| S81 administration (v1.13, confirmed SPEC SD22) | `<ul>` of request cards (`admin.requests.*`) with accept / reject (reason dialog as S13); merge dialog as S13 with a product search like S40 |
| S21 members, invitations (v1.13) | `mat-table` (desktop) / `<ul>` (base) per §2.2; role select per member; errors `org.members.lastOwner` in an error notice above the table |
| E-mail confirmation (v1.13) | `pa-notice` Attention `auth.confirm.required` with button `auth.confirm.resend` where a gated action was refused (403 `email-unconfirmed`) and on S61; result pages `auth.confirm.done|invalid` as S80 |
| Removing a candidate (v1.13, confirmed SPEC SD21) | Text button `candidate.remove` at the end of the „Produktangaben“ card in S34; confirmation dialog as S36 with `candidate.remove.*`; afterwards S32 with H1 focus and `candidate.removed` |
| Product page additions (v1.13) | S41 title row: text buttons `directory.product.copyLink` and, for Editors/Owners, `directory.product.addToProject` (project chooser dialog as S13); S42 with `?fassung=<n>`: `pa-notice` Info `directory.entry.olderVersion` above the card |
| Login overlay after 401 (C60) | `MatDialog` with the S01 form (`auth.login.*`) and the hint `shell.session.expired.title|body`, opened by the interceptor without navigation; the page and its form input stay underneath; after sign-in the failed request is retried and `shell.session.restored` is announced; closing the dialog leaves the user on the page, signed out |
| Login overlay as built (1.30) | Also opened by the shell when the session ended at its limit (D1 (b)). Closing it („Schließen“, Esc) leaves the page as it is and the header in the anonymous state. Another account than the one of the ended session (D3 (b)): no retry and no `shell.session.restored`; the start page with the focus on its H1, the previous user's draft and lists gone |
| Another account in another tab as built (1.58) | No frame (owner decision O-S8-2, #487). When the session of the tab became another account's in another tab, open dialogs close, the start page shows with the focus on its H1, and the snackbar shows `shell.session.otherAccount` at the top with `common.actions.close`: it stays until closed (§1.7: no auto-dismissing snackbar for important content) and its own live region announces it once, politely; it takes no focus. Not after a sign-in with another account in this tab's login overlay (D3 (b)). **Organisation switch (TD-66):** choosing another organisation outside S21 announces `shell.org.switched` with its name; the menu button keeps the focus |

### 5.4 S10 filter layers, exclusions and reset

Source of truth: `kriterienkatalog_bit_inklusiv_v1.md` §2–§3, ARCHITECTURE §5.1, SPEC R-CON-01 – R-CON-08. Invariants CFG-01–CFG-04, CAT-11/12.

| Layer | Control | Rules |
|---|---|---|
| 1 Verwendungszweck | `mat-form-field` + `matInput` + `mat-autocomplete` (`role="combobox"`), single choice | Filters while typing; "Keiner davon passt" is always the last option (also when filtering), separated by a divider, with second line `criteria.select.step1.none.hint`. Match count announced (`criteria.select.step1.matches`). Active option via `aria-activedescendant`, active background `secondary-container` **Trailing icons (1.23, S10 step 1 `2019:407`, S10-E `2139:3332`):** while the field shows its error, the `error` icon (`aria-hidden`; the message is the linked `mat-error`); while the field holds text, an icon button `cancel` named `common.actions.clearInput` (48 px target). It empties the text and shows every option, keeps the focus in the field with the list open and announces the match count like typing; the current answer stays until another option is chosen, so leaving the field shows it again |
| 2 Anwendungstyp | checkbox group (`fieldset`/`legend`) | Multi. Hint lines for offen/geschlossen (`criteria.select.step2.*.hint`) linked with `aria-describedby`; they come from the UX copy by app-type key, the catalog's own hint of the filter options is not shown (one source for wording). While an app type is excluded, the step hint adds `criteria.select.step2.hint.excluded`. "Weiter" without an app type shows `criteria.select.error.noAppType` under the group (in its `aria-describedby`) and focuses the first available option |
| 3 Funktionsbereiche | checkbox group | Multi. `Basisfunktionalität` checked + `aria-disabled="true"`, description "Immer ausgewählt." Toggle "Erklärungen anzeigen" (`mat-slide-toggle`, default off) shows the catalog explanation under each option (body/medium, `on-surface-variant`) and links it with `aria-describedby` while visible |
| 4 Prüfverfahren (optional) | checkbox group | Multi, may stay empty. Hint line per option with link to the procedure |

**Excluded options** (catalog `FilterExclusion`; in steps 2, 3 and 4 — a product part can be excluded too): stay visible in place, checkbox `State=Disabled` look, label in `on-surface-variant`, reason line below (`criteria.select.excluded.*`) **in place of** the option's hint, explanation and link (Figma). Use `aria-disabled="true"` — **not** the `disabled` attribute — so the option stays focusable and its reason is read (`aria-describedby`). Toggling it does nothing. If both the use case and an app type exclude a value, the reason names both (`criteria.select.excluded.both`); an exclusion by a product part is a line of its own (`criteria.select.excluded.productPart`). Several excluding values of one layer are joined as a list in the document language (`Intl.ListFormat`, „oder“), never by text in code.

**Reset** (S10-R): when the user changes a higher layer (via "Ändern" or Zurück), all selections of the lower layers are cleared except `Basisfunktionalität`. Show `pa-notice` Kind=Attention with `criteria.select.reset.title` and the text of the changed layer (`criteria.select.reset.text.useCase|appType|productPart`) at the top of the step card, inside a `role="status"` region (polite) that every step renders before the notice appears, no focus move. It appears only when a lower layer held a selection (O-S4-20). The notice disappears as soon as the user selects something again. Never silently keep a lower selection that has become invalid.

**Links in option hints (step 4):** link text "Verfahren ansehen ({{domain}})", opens in a new tab (`common.newTab`); a separate tab stop after the checkbox.

**Data flow:** the filter-options endpoint (ARCHITECTURE §7.2, shape in SPEC §8.1) returns each layer's values for the current selection with `excludedBy[]`; the configurator state (`withConfigurator()`) turns them into the reason lines and refuses a change to an excluded option. The server validates the final selection again (CAT-12).

### 5.5 S11 criterion card: compact and detail

| Part | Compact (default) | Detail (expanded in place) |
|---|---|---|
| Title row | checkbox + plain-language title (`PlainLanguageDe` title), **H2** (sections in the detail panel are H3) | same |
| Source title | `criteria.item.sourceTitle` — "11.2.1.1 Ohne Maus nutzbar · BIT inklusiv", body/small | same |
| Short description | `ShortDescriptionDe` (ADR-016; not yet in the criteria answer, so the card leaves it out until its follow-up task) | same |
| Meta line | `criteria.item.meta` — "Basisfunktionalität · EN 301 549 11.2.1.1" | same |
| Priority | K5 | same |
| Actions | `criteria.item.showDetails` + `criteria.item.note.add` / `.edit` (text buttons) | `criteria.item.hideDetails` |
| Detail panel | – | `surface-container-low`, `corner-small`, padding `--pa-space-md`; sections with `<h3>` (title/medium; the criterion title is `<h2>`): **Warum diese Priorität?** (rationale, matched rule, source; K5 in the card has `showRationaleToggle=false`) · Was wird verlangt? · Wann gilt das? · Wen betrifft es? · Woran erkennt man es? (So ist es gut / So ist es nicht gut; first three examples, then `criteria.item.detail.examples.more`) · Wie wird bewertet? · So wird es geprüft (link to the BIT inklusiv anchor, opens in a new tab with `common.newTab` hint) · Gilt für · source line |

- **Title row (1.20):** the checkbox has no visible text of its own (Figma S11); its accessible name is `criteria.item.include` followed by the criterion title (`aria-labelledby`). An **excluded card** (R-LST-04) shows `criteria.item.excluded` at the end of the title row (it wraps below the title when narrow), takes `surface-container-low` and keeps every control — K5, note, details; its detail panel moves one step up to `surface-container` so it stays distinct.
- **Note (1.20, O-S4-42, O-S4-43):** `criteria.item.note.add` (no note yet) or `.edit` is a disclosure (`aria-expanded`, `aria-controls`, criterion title per `aria-describedby`) for an outlined `textarea` `criteria.item.note` with `cdkTextareaAutosize`, which takes the focus when opened; it starts open when a note exists. Text is kept as typed (no `maxlength`, 1 000 characters, SPEC §7.2); `errors.field.maxLength` shows once the field was left and then follows the text until it fits (there is no submit on S11; the export dialog checks again).
- The panel's id is the target of `aria-controls`; the toggle keeps focus. Each criterion has an anchor (`#k-11-2-1-1`, the id of its title) so links can point at it.
- With several matching procedures (e.g. Website + Mobile Anwendung): `mat-tab-group` inside the panel with one tab per procedure, labelled `criteria.item.detail.tabs.<testType>` („Software-Test“, „App-Test“, „PDF-Test“; 1.19, U101); sections with identical text in every procedure are shown once above the tabs; each tab holds the other sections, „So wird es geprüft“ and its source line `criteria.item.detail.source`; „Gilt für“ (`appliesTo[]`, SPEC §8.2) follows the tabs. With one procedure there are no tabs and the order is the one of the table above. A section without text is left out.
- Examples (1.19, O-S4-37): each group („So ist es gut“, „So ist es nicht gut“, H4) shows its first three top-level list items; a group with more gets `criteria.item.detail.examples.more` with its own count, named through `aria-describedby` by the group heading and the criterion title. Notes after the list (e.g. „Wenn obige Anforderungen nicht voll erfüllt sind …“) stay visible. After activation the button is gone and the focus moves to the fourth example.
- „Wie wird bewertet?“: the allowed ratings of the procedure (`assessment.value.*`) in the order of the BIT inklusiv scale, as a list shown in one line with „ · “ between the items. The section has no legend of its own: `pa-rating-legend` explains the levels once above the list (§4.11, 1.31).
- Texts in the panel are catalog content (`CriterionProcedureText`), verbatim, never edited in the UI. Their Markdown lines render as paragraphs, lists (nested by indentation), bold and links; a link (http(s) only) opens in a new tab with the `common.newTab` hint (1.19, O-S4-30, O-S4-36). Nothing in a text is rendered as HTML.
- "Geprüft nach {{testType}}" items (from S10 step 4) use the same card with `criteria.item.testedBy.text` as short description, meta line `criteria.item.testedBy.meta`, priority B (K5, changeable like any other), the checkbox to deselect them, and a short detail panel: „Warum diese Priorität?“ (rationale, matched rule, source — never left out, CAT-02) and `criteria.item.testedBy.note` (1.18, O-S4-33).

---

## 6. Global states and interactions

### 6.1 Interaction states

Use Material's state layers (hover 8 %, focus via strong indicators, pressed 10 %). Do not customise them.

| Element | Hover | Focus | Pressed | Disabled |
|---|---|---|---|---|
| Buttons (filled, outlined, text) | Material state layer | §1.6 ring | ripple | **Avoid.** If an action is not available yet, keep it enabled and explain on activation (S34a → S35), or use `aria-disabled="true"` + `aria-describedby` with the reason. Never `disabled` without a visible reason |
| Links | underline stays; no colour change needed | ring | – | – |
| Cards (criterion, entry) | **no hover effect**; the card itself is not clickable | – | – | – |
| Radio, checkbox | Material | ring | Material | Material |

### 6.2 Loading

- Initial page load of data: `mat-progress-bar mode="indeterminate"` at the top of the content column, announce `common.loading` once (via the shared `withLoading()` counter), then `common.loaded` with the count where a count exists. **No skeleton screens.** They read badly with screen readers and imply layout that may not come.
- Button actions (save, publish, export): the button keeps its label, shows a 20 px `mat-progress-spinner` before the label, gets `aria-disabled="true"` until done, and announces the result.
- Autosave (K6): no spinner; the announcement is the feedback.

### 6.3 Empty states

Text + one action, never an illustration. Strings: `criteria.saved.empty`, `projects.empty`, `projects.detail.empty`, `directory.empty`, `directory.product.vendor.empty`, `directory.product.independent.empty`, `contribute.mine.empty`. In S41, an empty channel section **keeps its H2** and shows the empty text. The section never disappears (both channels always visible).

### 6.4 Form errors (E11, E12)

Figma: S51-E, S55-E.

1. Validate **on submit** only (and on blur for format errors such as dates, without announcing).
2. On a failed submit:
   - field: `aria-invalid="true"`, `mat-error` (body/small, `--mat-sys-error`) linked via `aria-describedby` (Material does this);
   - error summary at the top of the form or step: `pa-notice kind="error"`, title `errors.summary.title(.one)` as `<h2>`, one line per error `errors.summary.item` = **field label (link to `#field-id`) + ": " + the identical field error text**;
   - **focus moves to the summary** (`tabindex="-1"`), and the page title gets `shell.pageTitle.error`.
3. Clicking a summary link focuses the field.
4. The summary updates on the next submit. It does not change live while the user is typing.
5. Server errors (Problem Details `errors` map, ARCHITECTURE §7.1) use the same rendering. Unknown field → summary line without link, `errors.field.server`.
6. Checkbox errors: Material checkbox "error" type + `mat-error` text below the label (S51-E, S55-E).

### 6.5 Other system states

| Situation | Behaviour | Strings |
|---|---|---|
| 409 conflict | Dialog S37 (§5.1) | `conflict.*` |
| 429 rate limit | Error notice in context (dialog or form) | `errors.rateLimit`, `contribute.report.rateLimited` |
| Offline | Attention notice at the top of `main`, `role="status"` | `errors.offline` |
| 404 / 403 / 500 | S80 pages (404 also for foreign resources, TEN-03) | `errors.*` |
| Session about to expire | Shell alertdialog | `shell.session.*` |
| 401 (session ended) | Login overlay without navigation, request retried after sign-in (§5.3) | `auth.login.*`, `shell.session.expired.*`, `shell.session.restored` |
| Catalog release changed during export | Error notice in S13 | `criteria.export.outdated` |

---

## 7. Accessibility specification (summary of 7f)

The full rationale is in `accessibility_review_procureaccess_v1.md` (round 1) and `accessibility_review_procureaccess_v2.md` (round 2). The per-screen details are in the Figma annotations (category "Barrierefreiheit").

| Topic | Rule |
|---|---|
| Landmarks | Skip link → `header` → `nav aria-label="Hauptnavigation"` → `main#main` → `footer`. One `main` per page |
| Headings | One `h1` per page (= page subject). S11: criterion titles `h2`. S41: channel sections `h2`, entries `h3`, "Erfahrungsberichte" `h3`. K1/K2 region titles `h3` in cards, `h4` inside an entry card that already has an `h3` |
| Page titles | `pageTitle.*` keys (UX copy §5.16), most specific first |
| Route change | Focus H1, announce title (A11Y-03) |
| Keyboard | Everything reachable by Tab in visual order. Radio groups and tabs: one tab stop, arrow keys inside. Menus: Esc closes and returns focus. Dialogs trap focus and return it |
| Target size | ≥ 48 × 48 px for all controls (density 0). Breadcrumb links: ≥ 24 px high (body/medium + padding-block) |
| Names | Repeated controls get context via `aria-describedby` (criterion title or entry source): "Warum diese Priorität?", "Notiz hinzufügen", "Empfehlung wiederherstellen", "Details anzeigen", "Was bedeutet das?", "Eintrag ansehen" |
| Live regions | Only through `A11yAnnouncerService`. Keys: `common.results.shown`, `criteria.list.status.count`, `criteria.priority.changed`, `candidate.assessment.saved`, `directory.product.compare.updated`/`off`, `directory.sort.updated`, `criteria.export.success`, `criteria.share.copied`, `shell.session.extended`, `shell.session.restored` |
| Colour | Never the only carrier (notice icons + prefixes, active nav border) |
| Zoom / reflow | §2.2; test at 200 % and 400 % |
| Motion | §1.7 |
| Language | `<html lang>` from i18n state; English proper names (VPAT) need no `lang` change |

**Testing hooks:** the Playwright + axe run (TESTING §8.2 stage 6) covers what can be automated. These manual checks are part of TESTING §7.2:
- error summary focus with NVDA, JAWS and VoiceOver;
- `pa-entry-row` heard in Wide and Narrow;
- autosave announcement frequency;
- datepicker text input;
- sticky bar at 200 %;
- compact menu at 400 %.

---

## 8. Content specification and edge cases

### 8.1 Text handling

- **No truncation (ellipsis) anywhere in v1.** All text wraps. This applies especially to rule-carrying text (counts, source labels, tested status, criterion titles) and to product, vendor and display names.
- German strings are long. Layouts are built with the German strings; English must fit (UX copy §7).
- Numbers and dates are formatted in code with the active locale (`de-DE`: `14.05.2026`, thousands separator `.`). Counts always come with their label or noun („Erfüllt: 51 Kriterien“, „Erfüllt: 51“), never a bare number (UX copy G6).
- Pluralisation: ICU or separate keys (UX copy O9). It must be decided before the first count is rendered.

### 8.2 Limits (confirmed in SPEC_v2 §7.2)

| Field | Max | Behaviour at limit |
|---|---|---|
| Display name (contributor profile) | 60 chars | `errors.field.maxLength` on submit; counter hint from 50 chars |
| Experience report text | 5 000 chars | same; `mat-hint align="end"` counter from 4 500, announced only on blur |
| Criterion note / assessment note | 1 000 chars | same |
| Project name, list name | 120 chars | same |

Confirmed and extended in `SPEC_v2.md` §7.2 (more fields there, e.g. AT context, candidate fields, URLs); the DTO validation uses the same values.

### 8.3 Edge cases

| Case | Behaviour |
|---|---|
| Experience report without assessments | No K1 and no counts (C33); the card has no `directory.product.reports.assessment` disclosure |
| Test-result entry with all counts 0 | Show all eight with 0. In the row, show „…: 0“ for all seven plus the notCovered tag. Never hide the block |
| Vendor or auditor entry without assessments (D2) | `fulfillment: null`: no K1 and no counts; `signals.fulfillment.none` in the Abgleich region of the card and in the row (PUB-14) |
| Criterion allows only some ratings | K6 renders only `allowedValues` (union over the selected app types) + Nicht eingeschätzt; S42 table can still show any stored value |
| Only Hardware and/or Vermittlungs-/Notrufdienst selected | S11 shows `criteria.list.noCriteriaFor` (info, not an error); "Geprüft nach …" items, if selected, are still listed |
| No procedure text for a selected app type (Hardware, Vermittlungs-/Notrufdienst) | Detail panel shows only the sections from ProcureAccess (Gilt für, priority); no empty headings |
| `notCovered` = 0 | Row: tag „Damals nicht im Katalog: 0“ still shown. K1 (Scope Public/Configuration): the notCovered line shows 0, the explanation is hidden (variant NotCovered=None). K1 Scope Workspace never has the line |
| Entry release ≠ comparison list release | `signals.fulfillment.release` line in K1 |
| No entries in a channel | Section with H2 + empty text (§6.3) |
| Signed in without organisation | No compare select, no "Projekte". `directory.product.compare.login` is **not** shown (it is for anonymous users only); show nothing instead |
| Anonymous on S11 | Attention notice `criteria.list.draftNote`; "Liste speichern" → login with `auth.login.reasonSave`, selection kept |
| Very long criteria lists (48+ in S11/S34b) | No pagination, no virtual scrolling (breaks find-in-page and screen readers). Filters reduce the list |
| Slow connection | Search requests are debounced (300 ms) and the previous one is cancelled (`switchMap`). Loading pattern §6.2. Autosave retries once, then shows an error notice with retry |
| Missing optional data (tester, date, report) | Omit the part. Never print placeholders like "–" or "unbekannt" (exception: tested status, which is always Ja/Nein) |
| Product or display name with 80+ characters | Wraps; layout must not break (test with a 120-character name) |
| Double submit (publish, report) | `clientRequestId` per form instance (PUB-06); button `aria-disabled` while pending |

---

## 9. Open items for implementation

| # | Item | Owner | Before |
|---|---|---|---|
| ~~H1~~ | ~~Verify the generated Angular palette against §1.2; pin deviations with `mat.theme-overrides`~~ **done** — light values S4-29 (O-S4-22, O-S4-23), dark values S7-19 (H20) | – | – |
| H2 | Design and review a high-contrast variant for `settings.contrast.high` (A11Y-06) | Philipp | Before pilot |
| ~~H3~~ | ~~Dark theme: design + review, or out of scope~~ **decided (SPEC SD11):** in v1; follow-up work in H20 | – | – |
| ~~H20~~ | ~~Dark mode for the Figma variables and designed screens; accessibility review of the dark values; pin deviations (§1.1)~~ **done** (S7-19, owner decision O-S7-13): the Dark mode of the M3 library's variables counts as the Figma dark mode; no screen frame is drawn in dark; review per §1.1; the tester confirms in A11Y-07 | – | – |
| H21 | Optional Figma frames for the new screens without design (§5.3: settings appearance, administration, organisation members, removal dialog) | Philipp | Optional |
| H4 | Footer and session warning are specified only in text (§5.3). Add them to Figma if a visual check is wanted | Philipp | Optional |
| H5 | ~~Conflict dialog S37~~ designed (`2056:2519`) | – | – |
| ~~H10~~ | ~~S55 steps 1 and 2 not designed~~ **done (v1.10):** S55-1 `2145:3653`, S55-2 `2145:4312`. Former text: reuse S34a-J (Art der Prüfung select incl. "Andere Prüfung"); S55 step 1 fields for app types and use cases not designed either | Philipp | Migration step 6 (Flow E is built there) |
| H11 | ~~Exclusion HR-Anwendung → Mobile Anwendung~~ decided: no exclusion; remove seed rows | – | – |
| H12 | Hardware and Vermittlungs-/Notrufdienst have no test procedure yet (open to-do, Kriterienkatalog K-2) | Projektteam | open |
| H13 | Review the rating-level explanations (`assessment.value.*.explain`; = ARCHITECTURE O-16, UX-O19) | Projektteam | Pilot (SPEC §13 O-16) |
| ~~H18~~ | ~~K4/K2 show a single evidence line~~ **done (2026-10-13):** K4 `2009:103` has an evidence list (properties `Evidence 1`, `Evidence 2`, `Show evidence 2`; the code renders all evidences); K2 default lists all procedures; S42/S42-M show two evidences | – | – |
| H19 | S55-1 use-case field: the file has no chip component; Figma shows plain text. Build as `mat-chip-grid` + autocomplete — see the Development annotation on node `2145:3813` | Implementation | Migration step 6 |
| H9 | ~~Decision E13 vs. SIG-03/SIG-11~~ done: ARCHITECTURE_v11 C28, TESTING_v9 SIG-12; since v1.8 also no counts (C33, SIG-14) | – | – |
| ~~H14~~ | ~~K6 Ja/Nein form~~ obsolete: procedure criteria are derived (v1.9) | – | – |
| ~~H15~~ | ~~Procedure answers vs. test evidence~~ decided: derived from test evidences (ARCHITECTURE_v11 C46) | – | – |
| ~~H16~~ | ~~S34a list and S51 consent not in Figma~~ **done (v1.10):** S34a-L `2144:3508`; consent moved to the end of the form in S51, S51-E, S51-M, S51-M2 | – | – |
| ~~H17~~ | **done (v1.11):** S32 `2148:3877`, S32-M `2148:4697`. Former text: Project page (S32, not designed): once assessments exist, `projects.detail.criteriaLocked` replaces "Kriterienliste wechseln"; "Kriterienliste anpassen" stays and leads to S11 for the assigned list; after adding criteria announce `projects.detail.criteriaAdded` (ARCHITECTURE_v11 C51) | Philipp | SPEC_v1 |
| ~~H6~~ | ~~Field length limits~~ **done:** SPEC_v1 §7.2 | – | – |
| H7 | Pluralisation approach (UX copy O9) | Implementation | Migration step 1 |
| H8 | ~~Code Connect mapping (step 7h)~~ Done without Code Connect (Figma Professional plan): documentation links + usage in component descriptions, see `figma_code_mapping_procureaccess_v1.md` | – | – |

---

## 10. Traceability: Figma nodes

| Item | Node |
|---|---|
| K1 `pa-fulfillment-breakdown` | `2014:341` |
| K2 `pa-documentation-signal` | `2013:233` |
| K3 `pa-source-label` | `2010:348` |
| K4 `pa-tested-status` | `2009:103` |
| K5 `pa-priority-indicator` | `2011:203` |
| K6 `pa-assessment-input` | `2012:2430` |
| `pa-entry-card` | `2015:378` |
| `pa-entry-row` | `2033:616` |
| `pa-notice` | `2032:486` |
| `pa-app-header` | `2017:650` |
| `pa-app-header-compact` | `2039:2131` |
| `pa-product-result` | `2053:593` |
| `pa-contribution-item` | `2056:593` |
| Focus spec | `2039:515` |
| S10 steps 1–4 / S10-R | `2019:407` / `2086:2142` / `2088:2200` / `2089:2259` / `2089:2692` |
| S11 / S11-M | `2020:70` / `2039:2546` |
| S10-M | `2103:2940` |
| S10-E (step 1 error) | `2139:3332` |
| Mobile-first base (360 px): S42-M / S40-M / S10-M1 (viewport) / S34-M / S13-M / S34b-M / S51-M / S51-M2 (viewport) | `2132:3382` / `2134:2905` / `2134:3174` / `2134:3184` / `2134:3825` / `2136:3127` / `2136:4005` / `2136:4187` |
| `pa-entry-card` Narrow variants / K3 Narrow variants | `2132:3174`, `2132:3249` / in set `2010:348` |
| K1 variant Scope=Workspace | `2101:3180` |
| S11 criterion detail panel | `2091:2387` |
| S13 / S13-E | `2021:225` / `2039:1944` |
| S32 / S32-M | `2148:3877` / `2148:4697` |
| S34 Überblick / S34a / S34a-J / S34a-L (several evidences) / S34b | `2097:2627` / `2022:267` / `2094:2525` / `2144:3508` / `2022:841` |
| S34b derived „Geprüft nach …“ rows (desktop / 360 px; one per procedure) | `2144:4217`, `2151:4493` / `2144:4222`, `2151:4505` |
| `pa-rating-legend` | `2099:760` |
| S35 blocked / step 2 | `2023:633` / `2053:2438` |
| S37 | `2056:2519` |
| S40 / S40-V (use case selected, v1.8) | `2053:2051` / `2142:3850` |
| S42 | `2054:2542` |
| S53 | `2056:2334` |
| S41 / S41-M | `2025:676` / `2039:2139` |
| S51 / S51-E | `2026:1036` / `2039:1803` |
| S55 step 4 / S55-E / S55-M | `2027:1125` / `2039:1644` / `2039:2739` |
| S55-1 step 1 (app types, use cases) / S55-2 step 2 (several tests) | `2145:3653` / `2145:4312` |

Link format: `https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=<id with "-" instead of ":">`.
