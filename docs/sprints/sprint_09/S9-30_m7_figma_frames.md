<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S9-30 — Figma frames for the new M7 screens

> **Sprint:** 09, task S9-30 (M7.0, 2 points; process steps 7c, 7e, 7f). **Issues:** none (TD-80 stays the backlog of as-built screens without a frame).
> **Requirements / invariants:** R-P1-01 – R-P1-03, R-VEN-08, R-ENT-02; in detail R-CST-01, R-CST-04, R-MOD-01, R-MOD-08, R-MOD-09, R-MOD-14, R-REP-01 – R-REP-04, R-REP-08; Handoff §1, §3 – §5; A11Y-01, A11Y-09 as design targets. No invariant changes its status.
> **Status:** done in the owner's claude.ai chat with the Figma connection (2026-12-17). The four frame groups were approved by the owner step by step; the design critique and the accessibility review are done, their findings fixed (§3.3) or recorded (§5). **Not committed, no branch, no pull request:** this file is the only change in the repository. S9-11 round 3 takes the node IDs of §2.2 into the Figma mapping and the Handoff.
> **Scope:** Figma file „ProcureAccess“ (`rPeSyK8NNe3d8AnUEXW9mt`), **one new page „M7 (Entwurf)“ (`2203:3`)** and, after the owner's approval, **two new Doc frames with the two new components at the end of the page „Komponenten“** (§2.1). No existing node of the pages „Cover“, „Komponenten“ and „Screens“ was changed. No code, no UX copy, no Handoff change.
> **Owner decisions (2026-12-17, in the chat):**
> - Plan points 1 – 8 „ok“: clone existing frames onto the new page instead of rebuilding the stepper and the table by hand (1); S83 follows SPEC R-MOD-08 — the current version as a card, the reported version as a link per report (2); the statement blocks stand below the card instance on S41 (3); **the statement block has no card shape** (4, against the outlined card of the Handoff draft, S9-11 §7.9 no. 2); no report card of S41 is drawn (5); the uploaded field and the update choice are both shown (6); K2's link text is an instance override (7); dark appearance for the statement frames (8).
> - Two new components and four draft keys accepted as proposals (§2.1, §5 P1).
> - The term stays **„Stellungnahme“** (SPEC K3, SD30, ⚖️); the owner asked whether „Gegendarstellung“ would be better and kept the decision.
> - Review findings B1 – B5 fixed, L1 – L10 recorded, „as proposed“.
> - The two new components approved and moved to the page „Komponenten“.

## 1. Starting point

`main` at `5348e3c4` (#601, S9-11 round 2 merged). Read: `CLAUDE.md`; the row and the prompt of S9-30; from `sprint09/S9-11-spec-v3-step7` (identical on `main`) `docs/SPEC_v3.md` FA-18 – FA-20, the lists §6 – §9 of `S9-11_spec_v3_step7.md`, `design_handoff_procureaccess_v1.md` §1 – §5, `figma_code_mapping_procureaccess_v1.md`, `ux_copy_procureaccess_v65.md`, `accessibility_review_procureaccess_v2.md`, `design_critique_procureaccess_v2.md`.

| # | Finding | Consequence |
|---|---|---|
| F1 | The library is the local page „Komponenten“ (14 components) plus the Material 3 Design Kit; colours and shapes are variables of the kit's collection „M3“ (modes Light, Dark, …), spacing the local collection „ProcureAccess / Spacing“, typography the kit's text styles `M3/*` | Everything built here is bound to these; no local style or variable was added |
| F2 | The stepper of S55 and the table of S42 are frames, not components | The frames of S42, S42-M, S41, S41-M, S55-2 and S55-M were **cloned** onto the new page and extended (owner decision 1); the originals are untouched |
| F3 | The existing screens are 1440 px wide, the task asks for 1280 px | The clones were set to 1280 px; the content column stays 1040 px |
| F4 | The task text and the owner's request name „the version shown to the reporter and the current version“; SPEC R-MOD-08 shows the current version and names the reported version per report with a link | Built as SPEC says (owner decision 2) |
| F5 | The kit has no icon `flag`; `pa-app-header` has no variant without an active navigation item; Roboto has no glyph for ⚖️ | §5 P4, P5, P6 |

## 2. Changes

### 2.1 New components (approved by the owner; on the page „Komponenten“)

Built on „M7 (Entwurf)“ and moved after the approval into the Doc frames „Doc / pa-counter-statement – Stellungnahme“ (`2225:854`) and „Doc / pa-file-field – Dateifeld“ (`2225:857`), below the existing content. Their node IDs did not change; the instances in the frames of §2.2 point to them.

| Component | Node | Properties | Planned path |
|---|---|---|---|
| `pa-counter-statement` | `2203:5` | Heading, Date, About version, Text (TEXT); Show about version, Show report action (BOOLEAN). No variants: it fills its width, the text column is at most 720 px. **No card shape:** a 1 px `outline-variant` line above, then heading (title/small), date (body/small), `statement.aboutVersion` (body/medium), text (body/medium), „Stellungnahme melden“ (text button) | `shared/components/counter-statement/` |
| `pa-file-field` | `2214:2498` | State = Empty `2214:2411` \| Selected `2214:2422` \| Uploading `2214:2440` \| Uploaded `2214:2469` \| Error `2214:2487`; Label, Hint, File, Error (TEXT); Show draft marker (BOOLEAN). Label (title/small), outlined button as the label of the native input, hint, field error (body/small, error), „Ausgewählt: …“, progress bar (kit, indeterminate) with its text, „Datei entfernen“ (text button) | `shared/components/file-field/` |

Both descriptions carry purpose, keys and the accessibility rules (heading level as an input; name, `aria-describedby`, announcements and focus of the file field).

### 2.2 Frames — for the Figma mapping (S9-11 round 3)

| Screen | State | Width | Node |
|---|---|---|---|
| S42 Eintrag – Detail | independent entry with two statements and the action rows, light | 1280 | `2205:6` |
| S42 | the same, light | 360 | `2206:237` |
| S42 | the same, dark | 1280 | `2208:1504` |
| S42 | the same, dark | 360 | `2207:1048` |
| S41 Produktseite | open entry card with its statements, entry row with „2 Stellungnahmen“, light | 1280 | `2207:411` |
| S41 | the same, light | 360 | `2207:695` |
| S41 | the same, dark | 1280 | `2207:1105` |
| S41 | the same, dark | 360 | `2207:1132` |
| Statement block, actions | keyboard focus on „Stellungnahme melden“, „Stellungnahme schreiben“, „Eintrag melden“, light / dark | 328 | `2208:1552` / `2208:1590` |
| S83 Fall | „In Prüfung“: content, two reports (one on an earlier version, with its link), log, three decisions | 1280 | `2210:1541` |
| S83 | the same | 360 | `2210:1706` |
| S83 | „Eingeschränkt, neue Fassung“: notice `moderation.case.newVersion`, reports closed, log with the reason, two decisions | 1280 | `2210:1839` |
| S83 | the same | 360 | `2210:2005` |
| S83 with the decision dialog | „Eintrag einschränken“ open over the page, scrim 32 %, focus in the reason field | 1280 | `2212:2518` |
| Decision dialog (sheet `2212:2248`) | restrict, first focus in „Begründung“ | 600 | `2212:2251` |
| | withdraw, note „Das lässt sich nicht rückgängig machen.“, keyboard focus on the action | 600 | `2212:2289` |
| | reinstate | 600 | `2212:2325` |
| | error: sent without a reason (error summary, field error) | 600 | `2212:2352` |
| | error: decided meanwhile (409, `moderation.case.decided`) | 600 | `2212:2397` |
| | full-screen dialog, open | 360 | `2212:2438` |
| | full-screen dialog, error | 360 | `2212:2475` |
| S55 step 2 | section „Konformitätsbericht“, file uploaded, format, date, rights confirmation | 1280 | `2216:2262` |
| S55 step 2 | errors after „Weiter“: summary, file too large, format missing, confirmation missing | 1280 | `2216:2481` |
| S55 step 2 | file uploaded | 360 | `2217:2587` |
| S55 step 2 | errors after „Weiter“ | 360 | `2217:2723` |
| File field (sheet `2217:2863`) | empty `2217:2867`, empty with keyboard focus `2217:2878`, chosen `2217:2896`, uploading `2217:2913`, uploaded `2217:2939` | 480 | see state |
| | refused: type `2217:2958`, size `2217:2972`, upload failed `2217:2984`, required `2217:2997` | 480 | see state |
| | empty `2217:3011`, uploading `2217:3022`, uploaded `2217:3048`, refused `2217:3066` | 328 | see state |
| | „Link angeben“ (link, format, date), its error, the update choice „Beibehalten / Ersetzen / Entfernen“ (R-REP-04) | 480 | in `2217:2863` |
| S42 with K2 and a report | report as a file, keyboard focus on the download link | 1280 | `2218:2952` |
| S42 with K2 and a report | the same | 360 | `2218:3163` |
| K2 (sheet `2218:3357`) | file `2218:3361`, link `2218:3373`, other format `2218:3386`, age singular `2218:3399`, no report `2218:3412` | 460 | see state |
| | file `2218:3422`, link `2218:3434`, no report `2218:3447` | 296 | see state |
| `pa-entry-row`, short form in „Nachweise“ | Wide `2218:3456`, Narrow `2218:3491` | – | see state |

Every frame ends with a design note that names its requirements and its accessibility rules.

### 2.3 Without a frame (Handoff §5.3, unchanged)

S90 „Eintrag melden“, S82 „Meldungen“, S91 „Stellungnahme schreiben“, S54, the author's notices on S53 / S34 / S32, the filter on S40, the advice note, S84. Also not drawn here: the report card of S41 with statements (owner decision 5 — the block is the same), K2 in the preview of S55 step 5 (link not active, R-REP-05) and on S54 (no link, R-REP-07), the decision dialogs for a statement („stehen lassen“, „entfernen“ — same dialog, other texts).

## 3. Self-review

### 3.1 Against the task

| # | Check | Result |
|---|---|---|
| 1 | No existing frame or component changed | „Screens“ was only read and cloned from; „Komponenten“ gained two Doc frames (15 → 17 top-level nodes), nothing else |
| 2 | Only library components, variables and styles | Audit over the page: no unbound fill or stroke and no text without a style outside instances, no detached instance. Exception inherited from the original: the evidence card cloned from S55-2 (`2145:4455`) has a raw fill, stroke and one unstyled heading |
| 3 | Texts from the approved keys | Yes, with the drafts of §5 P1, each marked „Entwurf“ in the frame; ⚖️ `vendor.step2.report.rights` is a placeholder (P6) |
| 4 | Two-signal principle | A statement has no card, no K-component, no count and no colour of its own; K2 with the report stays its own region beside K1 |
| 5 | 360 and 1280 px, error and focus states | §2.2 |

### 3.2 Contrast (from the variable values, Handoff §1.2)

| Pair | Light | Dark | Required |
|---|---|---|---|
| on-surface / on-surface-variant on surface | 16.2 / 8.9 | 14.4 / 10.9 | 4.5 |
| primary on surface / surface-container-high (links, text buttons) | 6.1 / 5.3 | 10.9 / 8.4 | 4.5 |
| error on surface / container-lowest / container-high | 6.2 / 6.5 / 5.3 | 10.9 / 11.3 / 8.4 | 4.5 |
| on-surface-variant on surface-container-high (dialog hint) | 7.6 | 8.4 | 4.5 |
| secondary (focus ring) on surface / container-high | 6.1 / 5.3 | 10.9 / 8.4 | 3 |
| outline (field border) on container-lowest / container-high | 4.6 / 3.7 | 6.1 / 4.5 | 3 |
| outline-variant (line above a statement) on surface | 1.6 | 2.0 | decorative: the heading separates |

### 3.3 Review findings fixed

| # | Finding | Fix |
|---|---|---|
| B1 | S83: „Zurück zu den Meldungen“ was a 20 px text line (WCAG 2.5.8, 48 px rule) | A 48 px line of its own in all five S83 frames |
| B2 | S42 at 1280 px: „Eintrag melden“ stood 420 px away from „Stellungnahme schreiben“ | Two rows as at 360 px, light and dark |
| B3 | „Format des Berichts“ was drawn without the select arrow at 360 px and on the sheet | The select of S55-2 |
| B4 | Heading levels of the statements were not stated (1.3.1) | S42: list H2, statement H3; S41 and S83: list H3, statement H4 — in the component description and the design notes |
| B5 | Keyboard and screen-reader behaviour of the file field and the dialog was not stated | In the description of `pa-file-field` and the design notes |

## 4. Checks

| Check | Result |
|---|---|
| Node IDs of §2.1 and §2.2 | Read back from the file after the last change (2026-12-17) |
| Repository checks (`check-figma-links`, `check-i18n`, `check-invariants`, `reuse lint`) | **Not run** — no code and no mapped file changed; this file carries its SPDX header. The pull request that takes this file runs them |
| Browser comparison | None: these are designs for screens that are not built |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | **Draft keys** (marked in the frames): `vendor.step2.report.file.choose` „Datei auswählen“ and `vendor.step2.report.file.replace` „Andere Datei auswählen“ (the button of the file field has no key); `signals.documentation.age.one` „1 Monat alt“ and `signals.documentation.age.zero` „Weniger als 1 Monat alt“ (plural forms, SD25). `vendor.step2.report.file.uploaded` is shown as visible text too, not only announced | S9-11 round 3 takes them into the UX copy or changes them |
| P2 | **Handoff draft against SPEC:** §7.6 puts the action row at the open entry card of S41; R-CST-01 and R-MOD-01 offer „Stellungnahme schreiben“ and „Eintrag melden“ only on S42 and the report cards. The frames follow SPEC | Correct §7.6 in round 3 |
| P3 | **Handoff draft against the frames:** the statement block is no card (owner decision 4); it stands below the entry card, indented to the card's content, not inside it (a Figma instance takes no children — the code may still render it inside the `<article>`); the hint and the field error of the reason field and the date hint are texts below the field, because the kit's supporting text does not wrap | Round 3 rewrites §7.9 no. 2 and decides where the block sits in the DOM |
| P4 | „Eintrag melden“ and „Stellungnahme melden“ have no icon: the kit has no `flag` | Keep the text buttons, or add the icon to the icon list with S9-14 |
| P5 | S83 shows „Produkte“ as the active navigation item: `pa-app-header` has no variant without one | A variant „Active = None“ for S81 – S83 (changes an existing component) |
| P6 | The ⚖️ marker reads „[Platzhalter Recht] Text folgt nach der rechtlichen Prüfung.“ in the frames, because Roboto has no ⚖️ glyph | In the app the marker of SD38 is shown as written; check that the glyph renders |
| P7 | K2's link text is an instance override („Konformitätsbericht herunterladen (PDF, 1,2 MB)“, „Konformitätsbericht öffnen“); the focus ring on it is a rectangle in `Schemes/Secondary` | A variant or a TEXT property for the link in K2 `2013:233` when the frames move to „Komponenten“ |
| P8 | **Defects of existing components and frames**, overridden only in the clones: `pa-entry-row` Narrow does not bind its „Nachweise“ text to the property Documentation; `pa-entry-card` Narrow shows the placeholder „Anzeigename · Profilart“ in K3; the floating labels of the evidence fields in S55-2 are cut off at the top | One issue for the Figma file |
| P9 | The frames show „VPAT 2.x EU“ (the approved option text); the existing frames and the K2 component show „VPAT 2.5 EU“ | Round 3 decides the example |
| P10 | **Recorded review findings, not a Figma change.** L1 the decision dialog starts in the reason field, so a screen reader does not read the note above it — make the note the dialog's `aria-describedby`. L2 the lines of the error summary must be links (drawn as text, as in S55-E). L3 „Stellungnahme melden“ occurs several times — describe it by its statement's heading. L4 a long file name without a break must wrap at 320 px (`overflow-wrap: anywhere`). L5 the three decisions look alike, also the final one — as decided (no error colour on a button). L6 the decision stands at the end of S83 — the order of R-MOD-08. L7 the floating label of the focused reason field has a white background in the dialog (kit). L8 the outlined button's border has 1.6 : 1 (existing pattern, the text names the button) | L1 – L4 into the Handoff in round 3; L5 – L8 no action |
| P11 | The two components have no documentation link and no mapping row yet (their code does not exist) | Round 3 adds the rows of §2.1 to the Figma mapping; the documentation links follow with S9-17 and S9-19 |
