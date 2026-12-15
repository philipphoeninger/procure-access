# ProcureAccess — Figma ↔ Code Mapping (step 7h)

> **Status:** v1.47 — output of Phase 2, step 7h ("Connect Figma components to code") of `ai_development_process.md`; updated 2026-10-06 for the BIT inklusiv rating scale (K1, K6, entry row) and the new S10/S34a frames; `pa-rating-legend` and S34 Überblick added; critique 2: K5 `Show why button`, K1 `Scope=Workspace`, S10-M; 2026-10-12: Layout=Narrow|Wide for `pa-entry-card` and K3, K6 compact form, mobile-first frames; page tags mobile-first (360 px frame first), references to TESTING_v3; v1.6 (2026-10-12, consistency audit): K1 Scope adds `workspace`, K6 `kind` (procedure criteria, Ja/Nein) and allowed-ratings union, entry context on `pa-entry-card`, references to ARCHITECTURE_v6 / TESTING_v4 / UX copy v8, Angular 22; v1.7: procedure criteria derived (no K6 kind), references to ARCHITECTURE_v7 / TESTING_v5 / UX copy v9, `pa-product-result` property "Show use case line"; v1.8 (2026-10-13): references to ARCHITECTURE_v8 / TESTING_v6 / UX copy v10; new screen frames S34a-L, S55-1, S55-2 (see handoff §10); v1.9: references to ARCHITECTURE_v9 / TESTING_v7 / UX copy v11; S32 and S32-M are pages without new components; v1.10 (2026-10-13, review of the main documents `pruefung_hauptdokumente_v1.md`): K2 and K4 take a list of test evidences (`testEvidences[]`); component counts corrected (14 Figma components, 13 files in the CI map, because both header components are one Angular class); the CI script lives at `scripts/check-figma-links.mjs` in the repository root; references to ARCHITECTURE_v10 / TESTING_v8 / UX copy v12 / handoff 1.12. v1.11 (2026-10-29, sprint 01, `TECH_DEBT_v1.md` TD-11): §4 no longer copies the script; it describes the script that exists since task S1-21 (exact node match, `PENDING` list) and points to `scripts/check-figma-links.mjs` as the source. v1.12 (2026-11-02, sprint 02, task S2-11): `pa-notice` built, with its `@figma` tag (§2 status). v1.13 (2026-11-02, sprint 02, task S2-15): `pa-header` reworked into `pa-app-header` / `pa-app-header-compact` (state Anonymous), tag `2017-650` on `layout/header/header.ts`, `PENDING` list of the CI check empty (§2 status). v1.14 (2026-11-04, sprint 02, task S2-22, issue #110): the CI check also maps the pages of §2.2 (their paths are now the ones it expects), finds a mapped component at another path and validates `PENDING` files (§4); `Header` carries one `@figma` line per Figma component it maps, so `pa-app-header-compact` has its own line (§2, §3); §6 adds a row for new pages. v1.15 (2026-11-05, sprint 03, task S3-05, issue #180): the related documents in the header name the current versions; no other change. v1.16 (2026-11-10, sprint 04, task S4-07, issue #243): the related line names the current versions, and the body cites ARCHITECTURE and TESTING by section or change number without a version (they named `ARCHITECTURE_v10`, `TESTING_v8` and `TESTING_v23`), so the version lives only in the related line; no other change. v1.17 (2026-11-11, sprint 04, task S4-10, issue #52): the S10 page `features/configurator/pages/criteria-select/` is built with step 1; it carries `@figma` lines for S10-M1 (`2134:3174`, first), step 1 (`2019:407`) and the error state S10-E (`2139:3332`), so the CI check now checks it (§4). Steps 2–4, reset and 320 px follow with S4-11 – S4-13. The stepper `pa-stepper` (`shared/components/stepper/`, ARCHITECTURE C117) is part of the S10 frames, not a Figma component, so §2 gets no row. v1.18 (2026-11-11, sprint 04, task S4-12): the S10 page adds the line for the reset frame S10-R (`2089:2692`); S11 `features/configurator/pages/criteria-list/` exists as a placeholder (H1 and „Auswahl ändern“) with its `@figma` lines `2020:70` (first) and `2039:2546` (320 px), so the CI check now checks it; the list itself follows with S4-14 – S4-18. Its selector is `pa-criteria-list-page`, because the legacy criteria list holds `pa-criteria-list`. v1.19 (2026-11-11, sprint 04, task S4-15a): K5 `pa-priority-indicator` is built in `shared/components/priority-indicator/` with its tag `2011-203`, for now display only (level, weight, override line); the level menu follows with S4-16, the `Show why button` toggle with the first screen that shows K5 outside a detail panel. Rationale, matched rule and source are `pa-priority-rationale` in the same folder, which the S11 card shows as the first section of its detail panel (§3). The S11 page shows the criteria as `pa-criterion-card` (`features/configurator/components/criterion-card/`), which is part of the S11 frames, not a Figma component, so §2 gets no row. v1.20 (2026-11-11, sprint 04, task S4-16): K5 has its level menu (`menuitemradio` items), the weight field of B where a weight range is given, and the output `restoreRecommendation` (Handoff 1.20 §4.5); `level` and `weight` are models (§3). The criterion card gets the include checkbox and the note; it is still part of the S11 frames, not a Figma component. v1.21 (2026-11-11, sprint 04, task S4-17): the S11 filter row `pa-criteria-list-filter` (`features/configurator/components/criteria-list-filter/`) is part of the S11 frames, not a Figma component, so §2 gets no row; the Figma filter row has no priority filter yet (Handoff 1.21 §5.1), so the S11 frames should get the checkbox group „Priorität“. v1.22 (2026-11-11, sprint 04, task S4-18a): the S11 page adds the summary `pa-criteria-list-summary` (`features/configurator/components/criteria-list-summary/`, Figma `2101:3160` inside the S11 frame), the two notices, the counts, the suggestion link and the action bar (Figma `2034:1193`, without „Liste speichern“ until step 3); all are part of the S11 frames, not Figma components, so §2 gets no row. The Figma frame still shows „Liste speichern“, „Noch nicht gespeichert“ and the suggestion link as a button; the code follows the UX copy (a link) and owner decision O-S4-49 (a). v1.23 (2026-11-12, issue #283): the S10 and S11 frames on the page „Screens“ follow the decisions of sprint 04, so the differences noted in v1.21 and v1.22 are resolved. S11 `2020:70` and S11-M `2039:2546` show: the fieldset „Priorität“ in the filter row (counts on their own line, then search and „Priorität“, then „Nur aufgenommene Kriterien anzeigen“); the weight of a B priority as its own outlined select „Gewichtung“ next to the K5 level button (the „Geprüft nach …“ card, Level B); the „Geprüft nach …“ card without the line „aus Ihrer Auswahl in Schritt 4“ and with „Details anzeigen“; the suggestion as a wrapping link; and the action bar without „Liste speichern“ and „Noch nicht gespeichert“ (hidden layers, „ab Migrationsschritt 3“). `pa-rating-legend` moved from the detail panel to once above the list (owner decision of 2026-11-12, #279); Handoff §4.11 still names the detail section and changes with #279. The S10 frames show „Bisherige Auswahl“ as one entry per earlier step, each with its own „Ändern“ (S4-12), and S10-M `2103:2940` a full-width „Weiter“ (Handoff §2.2). The K5 component `2011:203` keeps the weight in its button, which still holds where no weight range is given (§2.1). No node IDs of §2 or §2.2 changed. v1.25 (2026-11-16, sprint 05, task S5-18): `pa-app-header` is built in all three states (Auth = Anonymous | SignedIn | SignedInNoOrg; the organisation display, the menu „Konto“ and, beyond the frames, the organisation switch for more than one membership, ARCHITECTURE C149); the related line names the current versions. 1.24 (2026-11-13, sprint 05, task S5-05, issue #313): the related line names the current versions (Handoff 1.25, which names `pa-stepper` for S10, S35 and S55, ARCHITECTURE C117); no other change. v1.26 (2026-11-17, sprint 05, task S5-31, issue #279): `pa-rating-legend` is built in `shared/components/rating-legend/` with its tag `2099-760`, so the CI check now checks it (§2 status); it stands once above the list on S11 (as `2099:3165` in `2020:70`), a saved list and S16 (Handoff 1.31 §4.11); the related line names the current versions. v1.27 (2026-11-17, sprint 05, task S5-32, issues #278, #281, #282): the S10 stepper, the S11 title row, summary and action bar compared with `2019:457`, `2020:102`, `2101:3160` and `2034:1193` and built as they show (Handoff 1.32), with two differences kept on purpose: the action bar's status and buttons stay in the content column (the frame places them 32 px from the viewport edges; owner decision S5-32 3 (a)), and a finished step shows the check icon of Handoff §5.1 (the frames show its number); the related line names the current versions; no node ID changed. 1.28 (2026-11-18, sprint 06, task S6-13): „Projekte“ in `pa-app-header` is built as `2017:565` shows (between „Kriterien“ and „Produkte“); S30 and S31 have no frame (Handoff §5.3 „as built“, no row); the placeholder of S32 sits at the mapped path `features/workspace/pages/project-detail/project-detail.ts` and is on the `PENDING` list of `check-figma-links.mjs` until S6-14 builds the page from `2148:4697` / `2148:3877` and adds its tag; no node ID changed. 1.29 (2026-11-18, sprint 06, task S6-16): K1 `pa-fulfillment-breakdown` is built in the scope Workspace (`2101:3180`; term and count per row, owner decision S6-16 D7 (a)); S34 is built at the mapped path with the overview tab in `overview/candidate-overview.ts` (tags `2134:3184`, `2097:2627`), the tabs in `features/workspace/components/candidate-tabs/` (no Figma component of their own) and empty Prüfnachweis and Einschätzung tabs until S6-17 and S6-19; compared with the frames by structure, not side by side in a browser (protocol S6-16); no node ID changed. 1.30 (2026-11-18, sprint 06, task S6-14): S32 is built at the mapped path with its tags `2148:4697` (first) and `2148:3877`; the `PENDING` list of `check-figma-links.mjs` is empty again; compared with both frames side by side in a browser (protocol S6-14); the path `pa-breadcrumb` (`shared/components/breadcrumb/`) and the dialog „Projekt bearbeiten“ are part of the S32/S34 frames or have none, so §2 gets no row; no node ID changed. 1.31 (2026-11-19, sprint 06, task S6-17): S34a is built in `features/workspace/pages/candidate-detail/evidence/candidate-evidence.ts` (tags `2022:267`, `2144:3508`; S34a-J `2094:2525` is the older one-evidence layout that S34a-L replaces); compared with the frames by structure (protocol S6-17); no node ID changed. 1.32 (2026-11-19, sprint 06, task S6-19a): K6 `pa-assessment-input` is built in `shared/components/assessment-input/` with its tag `2012-2430`, so the CI check now checks it (§2 status); `layout` (`radios` | `compact`) is set by the page with `injectWideLayout()` (a `BreakpointObserver`, §2.1); S34b is built in `features/workspace/pages/candidate-detail/assessment/candidate-assessment.ts` (tags `2136:3127` first, `2022:841`); compared with both frames side by side in a browser (protocol S6-19a); the note's question stands above its field (Handoff §2.2 „Forms“), not inside it as the desktop frame shows; no node ID changed. 1.33 (2026-11-19, sprint 06, task S6-19b): S34b adds the progress row, the filter and `pa-rating-legend` as both frames show them (compared side by side in a browser at 1440 px and 360 px, protocol S6-19b); the legend's state is a user setting (the desktop frame's note „danach gemerkt (Nutzereinstellung)“); no node ID changed. 1.34 (2026-11-19, sprint 06, task S6-21a): S37 `2056:2519` is built as `shared/components/conflict-dialog/conflict-dialog.ts` (`@figma` tag), compared side by side in a browser at 1440 px and 360 px (protocol S6-21a); used by the workspace forms, the configurator's saved-list edits follow with S6-21b; no node ID changed. 1.35 (2026-11-19, sprint 06, task S6-21b): S37 is also used by the configurator — S11 of a saved list or a project's copy and S10's selection change of a saved list; no node ID changed. 1.36 (2026-11-24, sprint 06, task S6-09, issue #389, `TECH_DEBT_v5.md` TD-78): the related line names the current versions; the example tag and the `@spec` rule of §3 name the Handoff where it is, `docs/design_handoff_procureaccess_v1.md` (the documents never moved to `docs/design/`); no node ID changed. 1.37 (2026-11-30, sprint 07, task S7-07): S32's list dialog has no frame (§2.2 row). 1.38 (2026-12-03, sprint 07, task S7-26): `pa-product-result` and S40 are built at the mapped paths with their tags (`2053-593`; `2134-2905` first, `2053-2051`, `2142-3850`), so the CI check now checks them; compared side by side in a browser at 1440 px (with a use case, `2142:3850`) and 360 px (`2134:2905`, disclosure open). Differences kept on purpose: the product name is text until S41 exists (owner decision S7-26 1 (a)); no checkbox „Mit Konformitätsbericht“ (SPEC v2.76-2, O-33); no „Produkt vorschlagen“ until S52 (2 (a)); „Beitragen“ in the header frames is not built (S6-23). No node ID changed. 1.41 (2026-12-04, sprint 07, task S7-29): S42 is built at the mapped path `features/directory/pages/entry-detail/` with its tags (`2132-3382` first, `2054-2542` for the desktop), so the CI check now checks it; compared side by side in a browser at 1440 px and 360 px (protocol S7-29, Handoff 1.54 „S42 as built“); the section „Einschätzung je Kriterium“ is `features/directory/components/entry-assessments/` (part of the S42 frames, no Figma component, so §2 gets no row). Differences kept on purpose: „Frühere Fassung vom … ansehen“ is a link, not a text button (U206); K2 without report line, link and age until O-33 (as S41); a version without rationale shows empty cells. No node ID changed. 1.40 (2026-12-04, sprint 07, task S7-28b): S41 is built at the mapped path `features/directory/pages/product-detail/` with its tags (`2025-676` first — there is no 360 px frame —, `2039-2139` for 320 px), so the CI check now checks it; compared side by side in a browser at 1440 px and 320 px with an open card (protocol S7-28b, Handoff 1.53 „S41 as built“); the name of `pa-product-result` is now the link to S41. No node ID changed. 1.39 (2026-12-04, sprint 07, task S7-28a): K1 has the scopes Public and Configuration (eight rows, the separate row „Damals nicht im Katalog“, the release line, „Keine Einschätzungen …“ for an entry without assessments); K2 `pa-documentation-signal`, K3 `pa-source-label`, K4 `pa-tested-status`, `pa-entry-row` and `pa-entry-card` are built at the mapped paths with their tags, so the CI check now checks them (§2 status); the report card of S41 is `features/directory/components/report-card/` (part of the S41 frames, no Figma component, so §2 gets no row); compared with `2014:341`, `2013:233`, `2010:348`, `2009:103`, `2033:616` and `2015:378` by structure — side by side in a browser with the page S41 (S7-28b). Differences kept on purpose: K2 says „Kein Konformitätsbericht angegeben“ and has no report link, format, date or age until O-33 (owner decision S7-28 5 (a)), and „Art der Prüfung“ is left out without evidence (UX copy) where the frame shows „keine Angabe“; no „Eintrag ansehen“ and no „Einschätzung je Kriterium anzeigen“ until S42 (6 (a)); the counts of the row read label first („Erfüllt: 51“, UX copy U54) where the frames show „51 erfüllt“; the narrow row keeps term above value for „Geprüft“ like the other facts. No node ID changed. 1.47 (2026-12-15, sprint 08, task S8-23): S81 „Produktvorschläge“ built without a frame (Handoff §5.3 „S81 as built“, SD22) at `features/admin/pages/product-administration/` with its merge section `features/admin/components/product-merge/`, `product-choice/` and the dialogs `features/admin/dialogs/reject-request-dialog/`, `merge-confirm-dialog/`; named below the table of §2.2, no row, no tag. No node ID, tag or status changed. 1.46 (2026-12-14, sprint 08, task S8-21b): S32's dialog „Produkt aus dem Verzeichnis übernehmen“ (`features/workspace/dialogs/from-directory-dialog/`) and S41's chooser „Zu welchem Projekt hinzufügen?“ (`features/directory/dialogs/add-to-project-dialog/`) built without a frame (Handoff §5.3 „Merken as built“), named in the rows of S32 and S41; S33's name hint has no frame either. No node ID, tag or status changed. 1.45 (2026-12-10, sprint 08, task S8-19): S55 steps 1 – 3 built at the mapped path (`VendorPublicationPage`, tags `2145-3653` first, `2145-4312`, `2039-1644`, `2039-2739`), so the CI check now checks it; compared side by side in a browser at 1440 px (light) and 320 px (dark) in a private preview (protocol S8-19). Differences kept on purpose: the page intro starts with `vendor.intro` before the frame's paragraph (owner decision S8-19 2 (a)); the use-case field has its question as a label above and no short label inside; a chosen match shows its stored vendor and website read only; the date is a text field (S6-17 D6 (a)); step 3 has no frame (Handoff §5.3). Step 4 `2027:1125` follows with S8-20. No node ID changed. 1.44 (2026-12-09, sprint 08, task S8-18b): `pa-contribution-item` and S53 built. 1.43 (2026-12-09, sprint 08, task S8-16a): S51 built (`ExperienceReportPage`) and compared with `2026:1036`, `2039:1803` and `2136:4005` in a browser; its criteria list `pa-report-assessments` uses K6 and has no frame of its own; 1.42 (2026-12-04, sprint 07, task S7-04): the related line names the current versions; no node ID, path, tag or status changed.
> **Figma file:** "ProcureAccess" (`rPeSyK8NNe3d8AnUEXW9mt`), page "Komponenten"
> **Repository:** https://github.com/philipphoeninger/procure-access (branch `main`), Angular app in `CLIENT/CLIENT.ProcureAccess/`
> **Related:** `design_handoff_procureaccess_v1.md` (1.65; component interfaces §3–§4), `ux_copy_procureaccess_v62.md` (strings), `SPEC_v2.md` (v2.105), `ARCHITECTURE_v147.md`, `TESTING_v162.md`

---

## 1. Why this is not Figma Code Connect (yet)

Step 7h names Figma Code Connect as the tool. The Figma account on this file is on the **Professional plan**, and Code Connect needs an **Organization or Enterprise plan** with the components published to a team library. The Figma MCP tools refuse every Code Connect call on this plan. In addition, the domain components do not exist in the code yet. They are built during the migration steps (ARCHITECTURE §12) on Angular 22.

Decision (2026-10-02): build the **two-way bridge without Code Connect**, with what the Professional plan offers:

| Direction | Mechanism | Where |
|---|---|---|
| Figma → Code | **Documentation link** on each component (Dev Mode "Documentation") pointing to the component folder on GitHub, plus a **Markdown description** with path, class, selector, an Angular usage example, the Figma-property → input mapping and the accessibility rules | Figma, page "Komponenten", 14 components |
| Code → Figma | **`@figma` JSDoc tag** with the node URL at the top of every mapped component class (§3), checked in CI (§4) | Angular source |
| Overview | The table in §2 (this document) | Project docs / later `docs/` in the repo |

**Upgrade path:** if the project later moves to an Organization plan, Code Connect templates (`*.figma.ts`, parserless `figma.code` templates) can be generated from §2 without design changes, because the Figma properties already map 1:1 to the component inputs. Prerequisites then: publish the "Komponenten" page as a team library, then run step 7h again with the skill `Figma/figma-code-connect`.

**Note on the links:** the documentation links point to the planned folders on `main`. They return 404 until the component is created. That is intended: the link becomes valid the moment the folder is pushed under the agreed path.

---

## 2. Mapping table

Base path in the repo: `CLIENT/CLIENT.ProcureAccess/src/app/`. Folder and file naming follows the existing convention (`shared/components/markdown-editor/markdown-editor.ts|html|scss`, class without suffix, selector prefix `pa` from `angular.json`).

| Figma component | Node | Angular path (folder) | Class | Selector | Handoff | Status in code |
|---|---|---|---|---|---|---|
| K1 `pa-fulfillment-breakdown` | [`2014:341`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2014-341) | `shared/components/signals/fulfillment-breakdown/` | `FulfillmentBreakdown` | `pa-fulfillment-breakdown` | §4.1 | built (S6-16) in the scope Workspace (S34 Überblick); Configuration and Public since S7-28a |
| K2 `pa-documentation-signal` | [`2013:233`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2013-233) | `shared/components/signals/documentation-signal/` | `DocumentationSignal` | `pa-documentation-signal` | §4.2 | built (S7-28a): the test evidences only until O-33 |
| K3 `pa-source-label` | [`2010:348`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2010-348) | `shared/components/signals/source-label/` | `SourceLabel` | `pa-source-label` | §4.3 | built (S7-28a) |
| K4 `pa-tested-status` | [`2009:103`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2009-103) | `shared/components/signals/tested-status/` | `TestedStatus` | `pa-tested-status` | §4.4 | built (S7-28a) |
| K5 `pa-priority-indicator` | [`2011:203`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2011-203) | `shared/components/priority-indicator/` | `PriorityIndicator` | `pa-priority-indicator` | §4.5 | built (S4-15a); level menu, weight field and „Empfehlung wiederherstellen“ (S4-16); the „Warum …“ toggle with the first screen outside S11 |
| K6 `pa-assessment-input` | [`2012:2430`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2012-2430) | `shared/components/assessment-input/` | `AssessmentInput` | `pa-assessment-input` | §4.6 | built (S6-19a): one per requirement criterion on S34b, radios from 600 px, compact below |
| `pa-entry-row` | [`2033:616`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2033-616) | `features/directory/components/entry-row/` | `EntryRow` | `pa-entry-row` | §4.7 | built (S7-28a); on S41 with S7-28b |
| `pa-entry-card` | [`2015:378`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2015-378) | `features/directory/components/entry-card/` | `EntryCard` | `pa-entry-card` | §4.8 | built (S7-28a); on S41 with S7-28b |
| `pa-notice` | [`2032:486`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2032-486) | `shared/components/notice/` | `Notice` | `pa-notice` | §3.3 | built (S2-11) |
| `pa-product-result` | [`2053:593`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2053-593) | `features/directory/components/product-result/` | `ProductResult` | `pa-product-result` | §4.9 | built (S7-26): facts only; the name links to S41 since S7-28b |
| `pa-contribution-item` | [`2056:593`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2056-593) | `features/directory/components/contribution-item/` | `ContributionItem` | `pa-contribution-item` | §4.10 | built (S8-18b); the republish button behind `showRepublish` until S8-20 |
| `pa-rating-legend` | [`2099:760`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2099-760) | `shared/components/rating-legend/` | `RatingLegend` | `pa-rating-legend` | §4.11 | built (S5-31): once above the list on S11, a saved list and S16 |
| `pa-app-header` | [`2017:650`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2017-650) | `layout/header/` | `Header` | `pa-header` | §3.1 | built (S2-15) in the state Anonymous; SignedIn and SignedInNoOrg since S5-18 (organisation display, menu „Konto“; with more than one membership the display is the organisation switch, which no frame shows — UX copy v32 U139); „Projekte“ since S6-13 as `2017:565`; nav and account in `layout/main-nav/` (`pa-main-nav`, no Figma component of its own) |
| `pa-app-header-compact` | [`2039:2131`](https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2039-2131) | `layout/header/` (same component, narrow layout) | `Header` | `pa-header` | §3.1 | built (S2-15), second `@figma` line of `header.ts` (S2-22); the menu is the shell's `mat-sidenav` in `app.html` |

**Why these locations:**
- K1–K4 are used in the directory (S41, S42), in contribution previews (S55 step 5) and in "Meine Beiträge" (S53). They cross feature boundaries, so they live in `shared/components/signals/`. Grouping them keeps the four rule-carrying components together for review (ARCHITECTURE §8.4).
- K5 and K6 are used by more than one feature (configurator and shared list; workspace and vendor flow), so they also go in `shared/`.
- `pa-entry-row` and `pa-entry-card` are only used by the directory feature.
- The header keeps the existing selector `pa-header`. The Figma name `pa-app-header` stays as it is; renaming either side would only create churn.

### 2.1 Figma properties → component inputs

These are the same rules that are written into each Figma description (section "Figma → Code").

| Component | Figma property | Input |
|---|---|---|
| K1 | Scope = Configuration \| Public \| Workspace | `scope: 'configuration' \| 'public' \| 'workspace'` |
| | NotCovered = Some \| None | derived from `counts.notCovered > 0` (no input) |
| | Count Fulfilled, Count SlightRestriction, Count Restriction, Count Barrier, Count Blockade, Count NotApplicable, Count Unknown, Count NotCovered | `counts: FulfillmentCounts` (eight properties, BIT inklusiv scale) |
| | Region title | `configurationName` |
| K2 | Report = Yes \| No | `hasReport` |
| | Report (text), Age | `reportFormat` + `reportDate`, `ageMonths` |
| | Test type | `testEvidences: TestEvidenceSummary[]` — the text joins the `testType` of all evidences (`signals.documentation.testType`); the Figma example shows one value (handoff H18) |
| K3 | Channel = Vendor \| Independent | `channel: 'vendor' \| 'independent'` |
| | Layout = Narrow \| Wide | no input — container query (`container-type: inline-size`), Narrow is the base, Wide from 840 px |
| | Expanded | internal state (disclosure) |
| | Published by | `displayName` + `profileKind` |
| K4 | Tested = Yes \| No | `tested: boolean` |
| | Evidence 1, Evidence 2 (TEXT), Show evidence 2 (BOOLEAN) | `testEvidences: TestEvidenceSummary[]` — one `<li>` per evidence (`signals.tested.evidence.item`); Figma shows up to two, the code renders all |
| K5 | Level = A \| B \| Hinweis | `level: model<'A' \| 'B' \| 'Info'>`, set by the level menu (S4-16) |
| | Show why button | `showRationaleToggle: boolean` (false in S11; not built yet: S11 shows the rationale in the card's detail panel, S4-15a) |
| | Expanded | internal state ("Warum diese Priorität?") |
| | Show override, Override text | `recommendedLevel`, `recommendedWeight` (override shown when the level differs, or only the weight of a recommended B); `(restoreRecommendation)` |
| | Rationale, Matched rule, Weight | `weight: model<number \| null>` and `weightRange` on K5 (a field while B applies and a range is given, as the S11 frames show since v1.23; else part of the button, as the K5 component shows); `rationale` and the rule text on `pa-priority-rationale` (same folder), which the S11 card and later the K5 toggle show |
| K6 | Value = Unknown \| Fulfilled \| SlightRestriction \| Restriction \| Barrier \| Blockade \| NotApplicable | `value: model<AssessmentValue>` (1:1); `allowedValues` (union over the selected app types, from the API) has no Figma property (all seven shown); procedure criteria do not use K6 (derived values, ARCHITECTURE C46) |
| | (no Figma property) compact form in S34b-M | `layout: 'compact' \| 'radios'` from `BreakpointObserver` (< 600 px compact) |
| | Criterion title | `criterionTitle` |
| `pa-entry-row` | Channel | `entry.channel` |
| | Expanded | `expanded: model<boolean>` |
| | Layout = Wide \| Narrow | **no input**: container query, Wide from 840 px container width |
| | Published by, Date, Tested value, Documentation | fields of `entry` |
| `pa-entry-card` | Channel | `entry.channel` |
| | Layout = Narrow \| Wide | no input — container query, Narrow is the base, Wide from 840 px |
| `pa-product-result` | Product name, Vendor line, Entries, Last published, Use case line, Show use case line | fields of `product` (`DirectoryProductSummary`); the use-case line shows only with an active use-case filter (`useCaseEntryCount` set) |
| `pa-contribution-item` | Title, Status, Meta | fields of `contribution` |
| | Show update / Show withdraw | derived: kind = test result / state = visible |
| `pa-notice` | Kind = Info \| Attention \| Error | `kind: 'info' \| 'attention' \| 'error'` |
| | Show title + Title | `title` (empty = no title; required for `error`) |
| | Text | content projection |
| `pa-app-header` | Auth = Anonymous \| SignedIn \| SignedInNoOrg | **no input**: from `withIdentity()` |
| | Active | `routerLinkActive` |

### 2.2 Screens → pages (proposal)

Screens are not linked by Dev Mode documentation links. This table is the reference, and every page component carries the `@figma` tag (§3). **Bold** = 360 px base frame (mobile-first), first `@figma` line of the page; a row without a bold node starts with its first node (S34 and S51: the first bold node). The CI check (§4) expects each page at `<folder><folder name>.ts` (e.g. `features/configurator/pages/criteria-select/criteria-select.ts`); a step that builds a page elsewhere changes this table and `PAGES` in the script in the same pull request.

| Screen | Figma node(s) | Planned page component |
|---|---|---|
| S10 Kriterien zusammenstellen (steps 1–4, S10-R, S10-E, S10-M, S10-M1) | **360: `2134:3174` (S10-M1, step 1)**; `2019:407`, `2086:2142`, `2088:2200`, `2089:2259`, `2089:2692` (reset), `2139:3332` (error), `2103:2940` (320 px) | `features/configurator/pages/criteria-select/` |
| S11 Kriterienliste | `2020:70`, `2039:2546` (320 px) | `features/configurator/pages/criteria-list/` |
| S13 Export-Dialog | **360: `2134:3825`**; `2021:225`, `2039:1944` (error) | `features/configurator/dialogs/export-dialog/` |
| S32 Projekt – Übersicht | **360: `2148:4697`**; `2148:3877` | `features/workspace/pages/project-detail/`; its dialog „Kriterienliste zuordnen / ersetzen“ `features/workspace/dialogs/assign-criteria-list-dialog/` has no frame (Handoff §5.3 S32 list dialog, 1.37, S7-07), nor its dialog „Produkt aus dem Verzeichnis übernehmen“ `features/workspace/dialogs/from-directory-dialog/` (Handoff §5.3 „Merken as built“, 1.65, S8-21b) |
| S34 Produkt im Projekt (Überblick, Prüfnachweis, Einschätzung) | **360: `2134:3184` (Überblick), `2136:3127` (Einschätzung)**; `2097:2627`, `2022:267`, `2094:2525` (S34a-J), `2144:3508` (S34a-L, several evidences), `2022:841` | `features/workspace/pages/candidate-detail/` (child routes `pruefnachweis`, `einschaetzung`); S34a in `evidence/candidate-evidence.ts` |
| S35 Eintrag veröffentlichen | `2023:633` (gesperrt), `2053:2438` (Schritt 2) | `features/workspace/pages/publish/` (`PublishPage`, built S8-14b; steps 1, 3, 4 and the success page have no frame, Handoff §5.3 „S35 as built“) |
| S37 Bearbeitungskonflikt | `2056:2519` | `shared/components/conflict-dialog/conflict-dialog.ts` (`ConflictDialog`; built S6-21a, used by „Projekt bearbeiten“, S33, S34a; S11 and S10 of a saved list since S6-21b) |
| S40 Produktsuche | **360: `2134:2905`**; `2053:2051`, `2142:3850` (S40-V, use case selected) | `features/directory/pages/product-search/` (`ProductSearch`, built S7-26) |
| S41 Produktseite | `2025:676`, `2039:2139` (320 px) | `features/directory/pages/product-detail/`; its chooser „Zu welchem Projekt hinzufügen?“ `features/directory/dialogs/add-to-project-dialog/` has no frame (Handoff §5.3 „Merken as built“, 1.65, S8-21b) |
| S42 Eintrag – Detail | **360: `2132:3382`**; `2054:2542` | `features/directory/pages/entry-detail/` |
| S51 Erfahrungsbericht | **360: `2136:4005`, `2136:4187` (keyboard)**; `2026:1036`, `2039:1803` (error) | `features/directory/pages/experience-report/` (`ExperienceReportPage`, built S8-16a; the criteria list `features/directory/components/report-assessments/` with K6, no frame, Handoff §5.3 „S51 as built“) |
| S53 Meine Beiträge | `2056:2334` | `features/directory/pages/my-contributions/` (`MyContributions`, built S8-18b) |
| S55 Prüfergebnis veröffentlichen | `2145:3653` (step 1), `2145:4312` (step 2), `2027:1125` (step 4), `2039:1644` (error), `2039:2739` (320 px) | `features/directory/pages/vendor-publication/` (`VendorPublicationPage`, steps 1 – 3 built S8-19; steps 4 – 5 S8-20) |

Screens without a frame (Handoff §5.3) have no row and no `@figma` tag; since 1.47 that includes S81 „Produktvorschläge“ (`features/admin/pages/product-administration/`, S8-23).

The feature names follow the store slices in ARCHITECTURE §8.1 (`withConfigurator`, `withWorkspace`, `withDirectory`). Flows D and E live in `directory` because their state lives in `withDirectory()`.

---

## 3. Convention in the code: `@figma` tag

Every component listed in §2 and §2.2 starts with a JSDoc block on the class:

```ts
/**
 * K1 · Abgleich mit Kriterien — all fulfilment counts of its scope (eight; seven in the workspace), never a summary value.
 *
 * @figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=2014-341
 * @spec docs/design_handoff_procureaccess_v1.md §4.1
 * @invariants SIG-07, SIG-08, SIG-09, CAT-04
 */
@Component({
  selector: 'pa-fulfillment-breakdown',
  templateUrl: './fulfillment-breakdown.html',
  styleUrl: './fulfillment-breakdown.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FulfillmentBreakdown { … }
```

**Rules:**
- `@figma` on **components**: one URL per Figma component the class maps, pointing to the **component set** (not a variant, not an instance). Almost every class maps one component; `Header` maps `pa-app-header` and `pa-app-header-compact`, so it has two lines.
- `@figma` on **pages (mobile-first)**: the **first** `@figma` line points to the 360 px base frame where one exists (S42-M, S40-M, S10-M1, S32-M, S34-M, S13-M, S34b-M, S51-M; see §2.2), the **second** to the desktop frame. Pages without a 360 px frame point to the desktop frame only. Further states (errors, 320 px zoom checks) may follow as additional lines with a short label, e.g. `@figma … (error)`.
- `@spec`: the handoff section, as `docs/design_handoff_procureaccess_v1.md §<n>` (the file keeps its name across versions), often with the SPEC requirement (`docs/SPEC_v2.md R-…`).
- `@invariants`: only for components that carry invariants from TESTING §4. Tests for these components carry the same IDs (`INV:SIG-08` …), see TESTING §8.1.
- If a component is renamed or moved, the Figma documentation link must be updated in the same pull request. The PR template gets a checkbox for it (step 9/10).

---

## 4. CI check

A small script keeps the bridge from rotting: **`scripts/check-figma-links.mjs`** (Node, no dependencies; since sprint 01, task S1-21; pages, moved components and `PENDING` checks since sprint 02, task S2-22). The script is the source of truth; this section only describes it. It runs in stage 1 ("Lint & licences") of the pipeline (TESTING §8.2), after its self-test `node --test scripts/check-figma-links.test.mjs`. Run it from anywhere: `node scripts/check-figma-links.mjs`.

What it checks (paths relative to `CLIENT/CLIENT.ProcureAccess/`):

- **`COMPONENTS`** lists the 13 component files of §2 with their node IDs and selectors. A file that exists must contain `@figma https://www.figma.com/design/rPeSyK8NNe3d8AnUEXW9mt/ProcureAccess?node-id=<node>` for **each** of its nodes; `layout/header/header.ts` has two (`2017-650`, `2039-2131`), because both header components are one Angular class.
- **`PAGES`** lists the 13 page and dialog files of §2.2 with their base frame. The **first** `@figma` line of a page that exists must point to that frame; further lines (desktop, error, 320 px) are not checked.
- A node ID must end where the tag says: node `2014-341` does not match a tag for `2014-3410`. A missing or wrong tag fails the build.
- A mapped file that does not exist yet is skipped, so the check tightens itself as components and pages appear during the migration.
- **Moved components:** a production `.ts` file under `src/app` (not `*.spec.ts`, not `src/app/testing/`) that declares the selector of a mapped component at another path fails the build, also when the mapped file exists. Pages are found by path only: their selectors are not in the mapping, and the legacy `pa-criteria-list` would collide with S11.
- **`PENDING`** lists mapped paths where a file exists that is not the mapped component or page yet (TESTING V60), with the reason. Such a file gets a notice while it carries no tag of this Figma file; a notice asks to remove the entry once the file carries its tag; a tag with a wrong node fails. A `PENDING` entry that is in neither list, or whose file no longer exists, fails. The list is empty since S2-15.
- The script prints how many files it checked, skipped as not built yet and kept pending.

Changes to the mapping (§6) update `COMPONENTS` or `PAGES` in the script and §2 or §2.2 in the same pull request.

---

## 5. What was changed in Figma

On each of the 14 components on the page "Komponenten" (11 in step 7h; `pa-product-result`, `pa-contribution-item` and `pa-rating-legend` added afterwards):
- **Documentation link** → GitHub folder from §2. It shows in Dev Mode under "Documentation" and in the component's properties panel.
- **Description** rewritten in Markdown, with these sections:
  - purpose and product rule (German)
  - **Code (Angular)**: path, class, selector, handoff section, usage example
  - **Figma → Code** mapping
  - **Barrierefreiheit** (short; the full rules are in the Dev Mode annotations from 7f)

The accessibility annotations from 7f stay unchanged.

---

## 6. Maintenance

| Event | Do |
|---|---|
| New domain component | Create it in Figma (page "Komponenten"), set documentation link + description as in §5, add a row to §2 and to `COMPONENTS` in `scripts/check-figma-links.mjs` (§4) |
| New page or screen | Add a row to §2.2 and to `PAGES` in the script, with the base frame first (§3) |
| Component or page renamed or moved in code | Update the Figma documentation link and description in the same PR; update §2 or §2.2 and `COMPONENTS` or `PAGES` in the script |
| Figma variant or property added | Update §2.1 and the component's inputs; the description section "Figma → Code" in Figma |
| Switch to Organization plan | Publish the library; generate Code Connect templates (`*.figma.ts`) from §2.1; keep the `@figma` tags (they still serve code → Figma) |
