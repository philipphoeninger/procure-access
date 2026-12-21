<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S9-11 — SPEC_v3: moderation and P1 in detail, with UX copy keys and Handoff descriptions

> **Sprint:** 09, task S9-11 (M7.0, 3 points). **Issues:** none closed; #488 and #544 are decided here and built in S9-21.
> **Requirements / invariants:** R-P1-01 – R-P1-06, R-SET-04, R-VEN-08, R-DIR-02; MOD-01 – MOD-06, TEN-07, SEC-04, SEC-05, ARC-04, API-05, EXP-05 — all planned for step 7, **none changes its status here**.
> **Status:** done — round 3 of 3 finished on 2026-12-17 and merged as #603, its proposals decided on 2026-12-21 (§5 P7 – P13). Rounds 1 and 2 were merged as #601 (`SPEC_v3.md`, the lists of §6 – §8); round 3 was: UX copy v66, Handoff 1.70, Figma mapping 1.50, SPEC v3.1, the proposals for TESTING and ARCHITECTURE (§10, §11), the `@spec` proposal (§12), the room in `CLAUDE.md` (§13) and the re-estimate (§14). Documents only: no product code, no test, no EF migration, no new dependency. Two generated or listed files outside `docs/` changed (§2.2).
> **Scope:** the sprint row: SPEC_v3 as the next full version (SPEC_v1 deleted, SPEC_v2 second-newest); as lists for approval the UX copy keys with their German wording, the Handoff §5.3 descriptions and the Figma mapping rows. After the approval (round 3): the next UX copy version exactly as approved, the Handoff and the mapping, proposals for TESTING and ARCHITECTURE, the `@spec` references, the re-estimate of S9-12 – S9-22.
> **Owner decisions:**
> - **O-S9-1** — M7 in this sprint: taken as „yes“ because the owner started this task; `SPRINT_09.md` still shows it as open (§5 P1).
> - **O-S9-8 (2026-12-17)** — the four contradictions K1 – K4 and the 40 questions A1 – I2 of round 1: **„as proposed for all“**. §9 lists each with its options and what was decided; SPEC §0.1 records them as SD27 – SD38.
> - **Approval of round 2 (2026-12-17):** „approved as proposed, N1 – N7 as written“ — SPEC_v3, the UX copy keys (§6, with the three changed texts of §6.10), the Handoff descriptions (§7, with the two new shared pieces of §7.9) and the mapping rows (§8).
> - **S9-30 (2026-12-17, the owner's separate chat;** `S9-30_m7_figma_frames.md`**):** the frames of the page „M7 (Entwurf)“; `pa-counter-statement` without a card shape; four draft keys accepted; S83 as SPEC R-MOD-08 says. Round 3 takes its node IDs and its corrections of §7 (§2.2).
> - **Decisions on round 3 (2026-12-21):** „as proposed for all six decisions“ — the ⚖️ marker is shown without the glyph (P7 (a)); the statement list sits inside the entry's `<article>` on S41 and S83 (P8 (a)); TESTING T1 – T13 with three new invariants MOD-07 – MOD-09 (P9, T13 (a)); ARCHITECTURE A1 – A13 with A2 (a) and A7 (a) (P10); the `@spec` tags become the pattern in one mechanical pull request (P11 (a)); the re-estimate of §14 with both splits (P13). Nothing of this is written into TESTING or ARCHITECTURE here: §5 names who writes each. `SPRINT_09.md` and `TASK_PROMPTS.md` follow §14 since 2026-12-21, at the owner's request (§15).

## 1. Starting point

Rounds 1 and 2: `main` at `267375c1` (#593, sprint 09 prepared). Round 3: `main` at `5348e3c4` (#601, round 2 merged), the branch `sprint09/S9-11-spec-v3-step7` created anew from it; the protocol of S9-30 read from its open pull request #602. Findings F9 – F12 are of round 3.

| # | Finding | Consequence |
|---|---|---|
| F1 | SPEC v2.110 (`SPEC_v2.md`, 367 000 characters, 1 100 lines of change tables) outlines step 7 in six rows (FA-18, R-P1-01 – 06); §7.3 says „defined in SPEC_v3“ | SPEC_v3 with FA-18 – FA-21; the change tables stay in SPEC_v2 (I1 (a)) |
| F2 | TESTING J6 („restricts → counter-statement → both visible“) contradicts „restricted hides“; MOD-01 has no reinstatement and no way to act without a report; the PRD says „Gegendarstellung“, the UX copy „Stellungnahme“; the PRD ties the counter-statement to Kanal 2 and the affected vendor, SPEC and TEN-07 say „vendor/auditor profiles“ | K1 – K4 decided (§9); TESTING follows in round 3 as a proposal |
| F3 | The UX copy (v65) has S90 as „nicht in v1 dieses Dokuments“ (open point O10) and eleven P1 keys already (`directory.filter.hasReport`, `signals.documentation.report.*`, `contribute.mine.state.restricted`, `vendor.step2.report`, `.hint`, `settings.contrast.high`, the two advice notes) | §6 builds on them; two of them change (§6.10) |
| F4 | The Handoff (1.69) has no moderation screen and no file-upload pattern; K2 already has the report inputs (§4.2) | §7; the file field and the statement block need the owner's OK (§7.9) |
| F5 | As built: `EntryVisibility` already treats `Restricted` as hidden; `PublishedEntry.Withdraw` leads from every state; S53 offers no withdrawal for a restricted item (S8-18 P4); S32's link of a restricted entry 404s (S8-10b P4); republication by another profile answers 409 for a hidden entry (S8-17a P6); a product whose entries are all hidden stays in the identity matches (S8-14a P2) | R-MOD-10 – R-MOD-12 settle each |
| F6 | `CLAUDE.md` has 38 165 characters, over its own limit of 38 000 | Nothing is added to it; round 3 proposes what to move out (the sprint's DoD gives `CLAUDE.md` to S9-23) |
| F7 | 88 client files name `docs/SPEC_v2.md` in an `@spec` tag (TECH_DEBT says 87) | SPEC_v2 stays in `docs/`, so no tag is dead; the choice is a round-3 proposal |
| F9 | `check-i18n.mjs` strips a „⚖️“ at the start of a text: it marks a preliminary text in the UX copy and is not part of it (UX copy §5.13). The approved marker „⚖️ Text folgt nach der rechtlichen Prüfung.“ therefore reaches `de.json` and the e-mail texts as „Text folgt nach der rechtlichen Prüfung.“; a placeholder in backticks would be refused as Markdown | The UX copy carries the marker as approved, the placeholders without backticks; SPEC v3.1-2 and UX copy U264 say what is shown; §5 P7 |
| F10 | The three texts §6.10 changes are read by no template: `documentation-signal` shows only `signals.documentation.report.no`, no file uses `vendor.step2.report*` | The generated change of `de.json` changes nothing a user sees and no test |
| F11 | S9-30 corrects three points of §7: the statement block has no card shape (owner decision 4); the action rows stand on S42 and the report cards only, not at an entry card of S41 (SPEC R-MOD-01, R-CST-01 — §7.6 was wrong); no icon `flag` in the kit | The Handoff follows the frames and SPEC; §3 below lists each difference from the approved §7 |
| F12 | `CLAUDE.md` §2 already says „a code comment names a versioned file by its pattern“; the 87 `@spec` tags that name `docs/SPEC_v2.md` (one further file names it elsewhere in a comment) do not follow it | §12 |
| F8 | New UX copy keys in areas the i18n check carries in full (`directory`, `contribute`, `vendor`, `signals`, `projects`, `candidate`, `email`, `shell`, `pageTitle`) must be copied into `de.json` and the Platform's e-mail texts by `check-i18n.mjs --write` | Round 3 includes that generated change; the new areas `moderation` and `statement` join `AREAS` with the task that builds their screens |

## 2. Changes

### 2.1 Round 2 (merged as #601)

| File | Change |
|---|---|
| `docs/SPEC_v3.md` | **New**, v3.0. Header and versioning rewritten (no change tables of v2); §0.1 decisions SD27 – SD38 and N1 – N7; §5 scope rows FA-18 – FA-21; §6: the umbrella table, **FA-18** (states and transitions of an entry, a counter-statement and a report; R-MOD-01 – 18), **FA-19** (R-CST-01 – 09), **FA-20** (R-REP-01 – 10), **FA-21** (R-ADV-01, R-EXT-01 – 03); R-SET-04, R-DIR-02, R-ENT-02, R-VEN-08, R-CTR-05, R-AUTH-07, R-AUTH-10 name their step-7 part; §7.2 six limits; §7.3 three policies; §7.6 the message types of step 7; §8.6 four problem types; §8.33 – §8.39 new contracts and a „v3.0“ paragraph in §8.4, §8.12 – §8.17, §8.20, §8.21, §8.26 – §8.28; §10 – §12; §13 with O-4 extended and O-40 – O-45; §14.3. Everything else is the text of v2.110, word for word |
| `docs/SPEC_v1.md` | Deleted (third-newest; `CLAUDE.md` §2) |
| `docs/sprints/sprint_09/S9-11_spec_v3_step7.md` | This protocol |

### 2.2 Round 3 (this pull request)

| File | Change |
|---|---|
| `docs/ux_copy_procureaccess_v66.md` | **New** (v64 deleted, v65 second-newest). The keys of §6 exactly as approved, in the sections of their key roots: §5.1 `shell.nav.moderation`; §5.8 `projects.detail.*`, `candidate.published.restricted`; §5.10 `directory.entry.report`, `.moderate`, `.statements`, `directory.empty.werteit.link`; §5.11 K2; §5.12 `contribute.mine.moderation.*`, `.restricted.*`; §5.13 `vendor.step2.report.*`; §5.16 four page titles; §5.17 the e-mails; **new §5.20** `moderation.*` (S90, S82, S83) and **§5.21** `statement.*` (display, S91, S53); §6.3 four problem types; §2 glossary, §3 inventory; O10 closed; change rows U256 – U265. The three changed texts of §6.10. From S9-30 (P1, accepted by the owner there): `vendor.step2.report.file.choose`, `.file.replace`, `signals.documentation.age.one`, `.age.zero`; `vendor.step2.report.file.uploaded` is also visible text. The examples of K2 name „VPAT 2.x EU“ (S9-30 P9). **How the list was written out:** a row „`….subject`, `.body`“ became two rows; a ⚖️ subject carries the marker alone, the body the marker and its placeholders |
| `docs/design_handoff_procureaccess_v1.md` | **1.70.** §0.1 and §10: the page „M7 (Entwurf)“ and its nodes; **§3.5 `pa-counter-statement`** and **§3.6 `pa-file-field`** (the two pieces of §7.9, as the frames draw them); §4.2 K2 with the report as a file or a link; §4.7 the statements count and the report short form in the entry row; §4.10 the restricted and moderator-withdrawn item; §5.1 rows S83 and its decision dialog; §5.2 four state rows; §5.3 nine rows „Step 7: …“ (S90 with the actions on the page, S82, S83, S91, S54, S53, S34 / S32 / S41 / S42, S55 step 2 / K2 / S40 / advice note, S84) |
| `docs/figma_code_mapping_procureaccess_v1.md` | **1.50.** §2 two component rows (not built); §2.1 their properties and K2's step-7 inputs; §2.2 rows S83 and its decision dialog, further frames for S41, S42, S55; the screens without a frame with their planned paths; §4 counts |
| `docs/SPEC_v3.md` | **v3.1**, clarifications only: N1 – N7 confirmed; what the marker of SD38 is as shown (F9); which screens have frames; §14.3 says what was taken over; the current-versions line |
| `docs/codebase/quality.md` §2.182, `README.md` §3, `summary.md` | The entry of this task |
| `CLIENT/…/public/i18n/de.json`, `src/ProcureAccess.Modules.Platform/Email/Texts/de.json` | **Generated** by `node scripts/check-i18n.mjs --write` (F8): 59 new keys and three changed texts in the client's file, 16 new `email.*` keys in the Platform's. Nothing reads them yet (F10); `EmailTexts.Required` is unchanged |
| `scripts/check-figma-links.mjs` | `COMPONENTS` + 2, `PAGES` + 2 (mapping §4 and §6 ask for both in one pull request); the four files do not exist, the check reports „4 not built yet“ |
| This protocol | Status, F9 – F12, §2.2, §3 – §5, §10 – §14 |

Not changed, on purpose: `TESTING` and `ARCHITECTURE` (proposals in §10, §11 — the approved plan of round 2, §2.2 there), `CLAUDE.md` (§13), `SPRINT_09.md` and `TASK_PROMPTS.md` (§14 names the rows), the client's `@spec` tags (§12), `AREAS` of `check-i18n.mjs` (the areas `moderation` and `statement` join with their first screen).

## 3. Self-review

Round 2, against the task and `CLAUDE.md` §6:

| # | Check | Result |
|---|---|---|
| 1 | Nothing outside step 7 changes except references | The body from §0 on was copied from `SPEC_v2.md` by line range; the edits are the rows named in §2.1. `diff` of the two bodies shows only those places (§4) |
| 2 | Every decision of round 1 is in the text | §9 maps each label to its requirement |
| 3 | No ⚖️ text is worded | The ⚖️ keys of §6 carry the marker; SPEC names what each must say only as its purpose |
| 4 | No decision taken silently | N1 – N7 are marked in SPEC §0.1 and listed in §5 P2 with an alternative each |
| 5 | Product rules (`CLAUDE.md` §8) | A report, a statement and a conformance report are in no count, no order and no K1 (R-MOD-04, R-CST-04, R-REP-08); no reporter and no account in any moderation answer (PRV-04); the anonymous export stays without files (R-REP-10) |
| 6 | Precedence | SPEC now differs from TESTING (MOD-01, MOD-02, J6) and ARCHITECTURE (§5.5, §5.6, §7.2, §7.3) where the owner decided; SPEC §14.3 lists each; round 3 proposes the wording |

Round 3:

| # | Check | Result |
|---|---|---|
| 7 | The UX copy is exactly the approved list | Every key of §6 is in v66 with its text (compared by script: 201 keys of §6, each found in a key cell of v66; the texts were copied from §6, not retyped). Additions beyond §6: the four keys of S9-30 P1. No ⚖️ text is worded |
| 8 | The Handoff against the approved §7 — **differences, each from S9-30 or SPEC** | (a) §7.9 no. 2: no card shape, a line above (owner decision 4 of S9-30). (b) §7.6: no action row at an open entry card of S41 (SPEC R-MOD-01, R-CST-01; S9-30 P2). (c) §7.1: „Eintrag melden“ without the icon `flag` (S9-30 P4) and the actions in two rows at every width (S9-30 B2). (d) §7.2: `moderation.case.back` on a 48 px line of its own (B1); the notice of the decision dialog is its `aria-describedby` (L1); `moderation.case.statements.title` is an H3 and a statement an H4 on S83 (B4). (e) §7.9 no. 1: the button texts `.file.choose` / `.file.replace`; `.file.uploaded` visible; a long file name wraps (L4). (f) error-summary lines are links (L2); „Stellungnahme melden“ is described by its statement's heading (L3). Everything else is §7 word for word in content |
| 9 | Where the statement list sits in the DOM (S9-30 P3 left it to round 3) | Written as: inside the entry's `<article>` on S41 and S83, a page section on S42 — a proposal the owner confirms with this pull request (§5 P8) |
| 10 | Nothing a user sees changes | F10; the Vitest suite was not run for a text file — the three changed keys and the new keys are read by no template or test (`grep`), and `check-i18n.mjs` check 4 resolves every literal key of the templates |
| 11 | No decision taken silently | §5 P7 – P13; §10 – §13 are proposals; no invariant flipped; `CLAUDE.md` untouched |

## 4. Checks

Round 3 (before the push):

| Check | Result |
|---|---|
| `node scripts/check-invariants.mjs` | „Invariant gate passed.“ (TESTING v169 unchanged) |
| `node scripts/check-figma-links.mjs` and its self-test | 26 checked, 4 not built yet, 0 pending; self-test 10 passed |
| `node scripts/check-i18n.mjs` | 0 errors in the three text files against UX copy v66 |
| `reuse lint` | compliant, 2271 / 2271 files |
| `node scripts/check-icons.mjs`; `npm run lint` in `e2e/` (covers `scripts/*.mjs`) | 0 errors; clean |
| CI on the pull request | see the pull request; reported in the final message |

Round 2 (documents only):

| Check | Result |
|---|---|
| `node scripts/check-invariants.mjs` | „Invariant gate passed.“ (TESTING v168 unchanged) |
| `node scripts/check-figma-links.mjs` | 26 checked, 0 not built yet, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors in the client, the export texts and the e-mail texts (the UX copy is unchanged in round 2) |
| `reuse lint` | compliant, 2257 / 2257 files |
| Body of SPEC_v3 against SPEC_v2 (`diff` from „## 0.“ on) | 26 lines of v2 changed or replaced — the rows named in §2.1 and the six-row outline of FA-18 — and nothing else; everything else is added text |


## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | *Closed 2026-12-21: both are marked as taken in `SPRINT_09.md` and `TASK_PROMPTS.md`, at the owner's request.* O-S9-1 and O-S9-8 were still „open“ in `SPRINT_09.md` | – |
| P2 | *Closed: confirmed „as written“ by the owner on 2026-12-17 (SPEC v3.1-1).* **N1 – N7**, filled in while writing because round 1 did not ask them. **N1** after a moderator removed a statement the profile may post a new one (alternative: not for this entry). **N2** a moderator opens an unreported entry through „In der Moderation öffnen“ on S42 and the report card (alternative: the moderator reports it like anyone). **N3** the author reads a restricted item on a page of its own, S54 (alternative: status and reason on S53 only — B12 (b)). **N4** the release check refuses a build with ⚖️ markers (alternative: a manual release step). **N5** the declaration of a statement and the rights confirmation of a file are required and not stored, as the consent confirmation of Flow E (alternative: store the time and the text version — a question for O-4 either way). **N6** S83 shows no consent record (SPEC O-41). **N7** the author of an experience report a moderator withdrew can still withdraw the consent, which purges the text (alternative: only the account deletion purges) | Confirmed |
| P3 | The Directory's public reads must show counter-statements the Moderation module owns, and the Directory may not reference Moderation (`ARCH §4.3`) | §11 A7, with its options |
| P4 | SPEC O-40: a restriction can be left behind by withdrawing and publishing anew | Owner, before the pilot |
| P5 | The second host name for files, the volume and D14 are O-S9-9 (S9-18) | Unchanged; SPEC names the setting only |
| P6 | Estimates: S54 (N3) and the statement list on S53 are more than the sprint rows assumed | §14 |
| P7 | *Decided 2026-12-21: (a).* **The ⚖️ marker as shown (F9).** The approved marker text starts with „⚖️“; the i18n check strips a leading „⚖️“, as for every ⚖️ text. Shown is „Text folgt nach der rechtlichen Prüfung.“ (which also settles S9-30 P6: Roboto has no ⚖️ glyph) | (a) **keep** — recommended: one rule for all ⚖️ texts, no script change, the release check looks for the sentence; (b) show the glyph: change `check-i18n.mjs` for these keys and add a glyph to the font subset |
| P8 | *Decided 2026-12-21: (a), as Handoff §3.5 says.* **Where the statement list sits in the DOM** (S9-30 P3) | (a) **inside the entry's `<article>`** on S41 and S83, a page section on S42 — recommended and written into Handoff §3.5: a screen reader meets the statements as part of their entry; (b) a sibling after the article, as the frames draw it |
| P9 | *Decided 2026-12-21: T1 – T13 accepted as proposed, T13 (a) — three new invariants MOD-07 – MOD-09.* **TESTING** — §10 | Each task of the column „First in“ writes the accepted wording into the next TESTING version when it flips its invariants; S9-12 is the first |
| P10 | *Decided 2026-12-21: A1 – A13 accepted as proposed; A2 (a) — the file entity in Directory, the store behind an interface in `Platform.Contracts`; A7 (a) — an interface in `Directory.Contracts` that Moderation implements.* **ARCHITECTURE** — §11 | The task that builds a change writes it into the next ARCHITECTURE version with its change number: S9-12 (A3, A4, A8 and A10 as far as it builds them), S9-13, S9-16 (A5 – A7), S9-18 (A1, A2, A11), S9-20, S9-21 (A10: #488, the administration log) |
| P11 | *Decided 2026-12-21: (a).* **`@spec` tags** — §12 | One mechanical pull request on a quiet `main`, with S9-22 or S9-23; until then a new step-7 file writes `@spec docs/SPEC_v*.md` |
| P12 | **`CLAUDE.md`** — §13: 38 156 characters, 156 over its limit; nothing added | S9-23 moves the two bullets named there; until then no step-7 task adds a rule |
| P13 | *Decided 2026-12-21: the re-estimate of §14 accepted, with the splits S9-13a/b and S9-15a/b and the release check for the ⚖️ markers in S9-22.* **Estimates** — §14: + 7.5 points for S9-12 – S9-22 | Written into `SPRINT_09.md` and `TASK_PROMPTS.md` on 2026-12-21 at the owner's request (§15). M7.3 at 59 committed points — decided by the owner on 2026-12-21: **it stays in sprint 09, the cut line as written** (it moves first only if the server line is late at the mid-sprint check) |
| P14 | S9-30: the header shows an active item on S81 – S83 in the frames (P5), K2 has no property for the link text (P7), defects of existing Figma components (P8), `pa-counter-statement` and `pa-file-field` have no documentation link (P11) | Figma to-dos for the tasks that build the components (S9-17, S9-19); in code no navigation item is current on S82 and S83 (Handoff §5.3) |
| P15 | `errors.forbidden.body` on S82 and S83 names the role „Verwalten“ of an organisation, as on S81 today (§6.10, shown to the owner and approved unchanged) | A text of its own for platform-role pages would be a UX copy change for S9-15, if wanted |

## 6. For approval: UX copy keys with their German wording

*Approved by the owner on 2026-12-17 „as proposed“; written into `ux_copy_procureaccess_v66.md` (§2.2). Kept as the record of what was approved.*

To be written into the next UX copy version exactly as approved. **⚖️M** in the text column stands for the marker text of SD38 — proposed as `⚖️ Text folgt nach der rechtlichen Prüfung.` followed by the placeholders the text will carry, so that a build can be tested with it; no ⚖️ text is worded here. Placeholders follow G11. „(reuse)“ names an existing key that is used unchanged.

### 6.1 Glossary (§2) and screen inventory (§3)

| Internal term | Term in the UI | Not used |
|---|---|---|
| `CounterStatement` | **Stellungnahme** ⚖️ | Gegendarstellung, Antwort, Kommentar |
| `ContentReport` | **Meldung** (Aktion: „melden“) | Beschwerde, Anzeige |
| Moderator, moderation | **die Moderation** (keine Person wird genannt) | Moderator, Administrator, Prüfer |
| `Restricted` | **Eingeschränkt** (seit v1) | gesperrt, versteckt |
| Reinstate | **Wieder sichtbar machen** | freischalten, entsperren |
| Moderator's withdrawal | **Eintrag zurückziehen** (Moderation); „Veröffentlichung zurückziehen“ bleibt die Aktion der Beitragenden | löschen |
| `ConformanceReport` | **Konformitätsbericht** (seit v1) | – |

| ID | Screen | Route | Persona | Anmeldung | Prio |
|---|---|---|---|---|---|
| S54 | Mein eingeschränkter Eintrag | `/beitragen/eintraege/:id` | Beitragende | ✓ | P1 |
| S82 | Meldungen (Moderation) | `/verwaltung/meldungen` | Moderator | ✓ (Plattformrolle) | P1 |
| S83 | Fall (Moderation) | `/verwaltung/meldungen/eintraege/:id`, `/verwaltung/meldungen/stellungnahmen/:id` | Moderator | ✓ (Plattformrolle) | P1 |
| S84 | In anderen Verzeichnissen suchen (Dialog auf S32) | – | Einkauf | ✓O | P1 |
| S90 | Eintrag melden (Dialog) | – | alle | ✓ | P1 |
| S91 | Stellungnahme schreiben | `/eintraege/:id/stellungnahme` | Anbieterseite | ✓ | P1 |

### 6.2 S90 Eintrag melden (`moderation.report.`), with the two actions

| Key | Element | Text | Note |
|---|---|---|---|
| `directory.entry.report` | Button unter dem Eintrag (S42, Berichtskarte S41) | Eintrag melden | R-MOD-01 |
| `statement.report` | Button an einer Stellungnahme | Stellungnahme melden | |
| `moderation.report.title` | Dialog-Titel | Eintrag melden | |
| `moderation.report.title.statement` | Dialog-Titel | Stellungnahme melden | |
| `moderation.report.subject` | Text | Sie melden den Eintrag von {{displayName}} zu {{product}} vom {{date}}. | |
| `moderation.report.subject.statement` | Text | Sie melden die Stellungnahme von {{displayName}} zu {{product}} vom {{date}}. | |
| `moderation.report.intro` | Text | Die Moderation von ProcureAccess prüft Ihre Meldung. Wer den Inhalt veröffentlicht hat, erfährt nicht, wer ihn gemeldet hat. | A8 |
| `moderation.report.reason` | `legend` | Grund der Meldung | Pflicht, eine Auswahl |
| `moderation.report.reason.falseClaim` | Option | Eine Tatsache ist falsch dargestellt | ⚖️ nur die Vollständigkeit der Liste |
| `moderation.report.reason.rightsViolation` | Option | Der Inhalt verletzt Rechte, zum Beispiel durch persönliche Daten, eine Beleidigung oder geschützte Inhalte | |
| `moderation.report.reason.missingConsent` | Option | Der Inhalt wurde ohne die nötige Zustimmung veröffentlicht | |
| `moderation.report.reason.wrongProductOrSpam` | Option | Falsches Produkt, doppelter Eintrag oder Werbung | |
| `moderation.report.reason.other` | Option | Anderer Grund | |
| `moderation.report.description` | Label | Beschreibung | Pflicht |
| `moderation.report.description.hint` | Hint | Beschreiben Sie, was nicht stimmt und woran Sie das erkennen. Höchstens {{max}} Zeichen. | 2 000 |
| `moderation.report.submit` | Button | Meldung senden | |
| `moderation.report.sent.title` | Überschrift der Bestätigung | Meldung gesendet | erhält den Fokus |
| `moderation.report.sent` | Text | Ihre Meldung ist eingegangen. Sie erhalten eine E-Mail, sobald darüber entschieden wurde. | keine Frist (A7) |
| `moderation.report.error.title` | Titel des Fehlerhinweises | Meldung nicht gesendet | |
| `moderation.report.own` | Text im Fehlerhinweis | Das ist Ihr eigener Beitrag. Sie können ihn unter „Beitragen“ zurückziehen. | 409 `own-content` |
| `moderation.report.exists` | Text im Fehlerhinweis | Sie haben diesen Inhalt schon gemeldet. Ihre Meldung wird noch geprüft. | 409 `report-exists` |
| `moderation.report.gone` | Text im Fehlerhinweis | Dieser Inhalt ist nicht mehr im Produktverzeichnis. | 404 |
| `moderation.report.rateLimited` | Text im Fehlerhinweis | Sie haben heute schon viele Meldungen gesendet. Bitte versuchen Sie es morgen wieder. | 429 |

Reused: `common.actions.cancel`, `common.actions.close`, `errors.field.requiredChoice`, `errors.field.required`, `errors.field.maxLength`, `errors.summary.*`, `auth.confirm.required`, `errors.antiforgery`, `common.error.retry`.

### 6.3 S82 and S83 Moderation (`moderation.`)

| Key | Element | Text | Note |
|---|---|---|---|
| `shell.nav.moderation` | Menü „Konto“ | Meldungen | nur mit der Rolle `Moderator`, nach `shell.nav.admin` |
| `pageTitle.moderation.cases` | S82 | Meldungen – Verwaltung | |
| `pageTitle.moderation.case` | S83 | Fall: {{product}} – Verwaltung | |
| `moderation.cases.title` | H1 | Meldungen | |
| `moderation.cases.open.title` | H2 | Offene Fälle | |
| `moderation.cases.empty` | Leerzustand | Es gibt keine offenen Fälle. | |
| `moderation.cases.item` | Link je Fall | {{kind}} zu „{{product}}“ von {{displayName}} | `kind` = `contribute.mine.kind.*` oder `moderation.kind.statement` |
| `moderation.cases.item.reports` | Zeile | {{count}} offene Meldungen, die erste vom {{date}} | |
| `moderation.cases.item.reports.one` | Zeile (Einzahl) | 1 offene Meldung vom {{date}} | |
| `moderation.cases.item.reports.zero` | Zeile | Keine offene Meldung | Fall ohne Meldung (N2), neue Fassung |
| `moderation.cases.more` | Hinweis | Angezeigt werden {{shown}} von {{total}}. | ab 51 |
| `moderation.kind.statement` | Wert von `{{kind}}` | Stellungnahme | |
| `moderation.state` | Statuszeile | Status: {{state}} | |
| `moderation.state.published` / `.flagged` / `.underReview` / `.restricted` / `.restrictedNewVersion` / `.withdrawn` / `.removed` | Status | Sichtbar / Gemeldet / In Prüfung / Eingeschränkt / Eingeschränkt, neue Fassung / Zurückgezogen / Entfernt | nicht nur Farbe |
| `moderation.restricted.title` | H2 | Eingeschränkte Einträge | |
| `moderation.restricted.empty` | Leerzustand | Es gibt keine eingeschränkten Einträge. | |
| `moderation.restricted.item.meta` | Zeile | eingeschränkt am {{date}} | |
| `moderation.case.title` | H1 | {{kind}} zu „{{product}}“ | |
| `moderation.case.back` | Link | Zurück zu den Meldungen | |
| `moderation.case.content.title` | H2 | Inhalt | die Karte des Eintrags oder die Stellungnahme |
| `moderation.case.newVersion` | Hinweis (`pa-notice` Info) | Seit der Einschränkung gibt es eine neue Fassung vom {{date}}. Sie ist nicht öffentlich sichtbar. | |
| `moderation.case.reports.title` | H2 | Meldungen | |
| `moderation.case.reports.empty` | Text | Zu diesem Inhalt gibt es keine Meldung. | |
| `moderation.case.reports.item` | H3 je Meldung | {{reason}} · gemeldet am {{date}} | `reason` = `moderation.report.reason.*` |
| `moderation.case.reports.version` | Zusatz | zur Fassung vom {{date}} | nur bei einer früheren Fassung |
| `moderation.case.reports.version.link` | Link | Diese Fassung ansehen | → S42 `?fassung=` |
| `moderation.case.reports.closed` | Zusatz | erledigt | |
| `moderation.case.statements.title` | H2 | Stellungnahmen zu diesem Eintrag | |
| `moderation.case.log.title` | H2 | Bisherige Entscheidungen | |
| `moderation.case.log.empty` | Text | Bisher wurde nichts entschieden. | |
| `moderation.case.log.item` | Zeile | {{action}} am {{date}} | `action` = `moderation.log.*` |
| `moderation.case.log.reason` | Zeile | Begründung: {{reason}} | |
| `moderation.log.beginReview` / `.keep` / `.restrict` / `.withdraw` / `.reinstate` / `.keepStatement` / `.removeStatement` | Wert von `{{action}}` | Prüfung begonnen / Sichtbar gelassen / Eingeschränkt / Zurückgezogen / Wieder sichtbar gemacht / Stellungnahme stehen gelassen / Stellungnahme entfernt | |
| `moderation.case.actions.title` | H2 | Entscheidung | |
| `moderation.case.noActions` | Text | Für diesen Inhalt ist keine Entscheidung mehr möglich. | zurückgezogen oder entfernt |
| `moderation.action.beginReview` | Button | Prüfung beginnen | ohne Dialog |
| `moderation.action.keep` | Button | Sichtbar lassen | |
| `moderation.action.restrict` | Button | Einschränken | |
| `moderation.action.withdraw` | Button | Eintrag zurückziehen | |
| `moderation.action.reinstate` | Button | Wieder sichtbar machen | |
| `moderation.action.keepStatement` | Button | Stellungnahme stehen lassen | |
| `moderation.action.removeStatement` | Button | Stellungnahme entfernen | |
| `moderation.decision.title.keep` / `.restrict` / `.withdraw` / `.reinstate` / `.keepStatement` / `.removeStatement` | Dialog-Titel | Eintrag sichtbar lassen / Eintrag einschränken / Eintrag zurückziehen / Eintrag wieder sichtbar machen / Stellungnahme stehen lassen / Stellungnahme entfernen | der Button im Dialog trägt den Text der Aktion |
| `moderation.decision.reason` | Label | Begründung | Pflicht, höchstens 2 000 Zeichen |
| `moderation.decision.reason.hint.author` | Hint | Die Begründung wird gespeichert und per E-Mail an die Person gesendet, die den Inhalt veröffentlicht hat. Öffentlich wird sie nicht angezeigt. | einschränken, zurückziehen, wieder sichtbar machen, entfernen |
| `moderation.decision.reason.hint.internal` | Hint | Die Begründung wird nur gespeichert. | sichtbar lassen, stehen lassen |
| `moderation.decision.note.restrict` | Hinweis (`pa-notice` Info) | Der Eintrag ist danach nicht mehr öffentlich sichtbar. Sie können ihn später wieder sichtbar machen. | |
| `moderation.decision.note.final` | Hinweis (`pa-notice` Achtung) | Das lässt sich nicht rückgängig machen. | zurückziehen, entfernen |
| `moderation.decision.error.title` | Titel des Fehlerhinweises | Entscheidung nicht gespeichert | |
| `moderation.case.decided` | Text im Fehlerhinweis | Über diesen Fall wurde inzwischen entschieden, oder der Inhalt wurde zurückgezogen. Die Seite zeigt jetzt den aktuellen Stand. | 409 |
| `moderation.case.done` | Ansage | Entscheidung gespeichert. | |
| `moderation.case.notNotified` | Hinweis und Ansage | Mindestens eine E-Mail zu dieser Entscheidung konnte nicht gesendet werden. Sie wird nicht wiederholt. | wie `admin.requests.notNotified` |
| `directory.entry.moderate` | Link unter dem Eintrag (nur mit der Rolle `Moderator`) | In der Moderation öffnen | N2 |

### 6.4 S53, S54, S34, S32: the author's and the project's view

| Key | Element | Text | Note |
|---|---|---|---|
| `contribute.mine.moderation.restricted` | Zeile unter dem Status | Die Moderation hat diesen Eintrag am {{date}} eingeschränkt. Er ist nicht öffentlich sichtbar. | |
| `contribute.mine.moderation.withdrawn` | Zeile unter dem Status | Die Moderation hat diesen Eintrag am {{date}} zurückgezogen. | |
| `contribute.mine.moderation.reason` | Zeile | Begründung: {{reason}} | auch bei einer entfernten Stellungnahme |
| `contribute.mine.restricted.title` | H1 (S54) | Ihr eingeschränkter Eintrag zu {{product}} | |
| `pageTitle.contribute.restricted` | S54 | Eingeschränkter Eintrag – {{product}} | |
| `contribute.mine.restricted.notice` | Hinweis (`pa-notice` Achtung) | Nur Sie sehen diese Seite. Der Eintrag ist nicht öffentlich sichtbar. | darunter `contribute.mine.moderation.restricted` und `.reason` |
| `contribute.mine.restricted.remedy` | Text im Hinweis | ⚖️M `{{contact}}` | an wen man sich wenden kann (B15) |
| `contribute.mine.restricted.back` | Link | Zurück zu „Meine Beiträge“ | |
| `candidate.published.restricted` | Hinweis in der Karte „Veröffentlichung“ (S34) | Dieser Eintrag ist eingeschränkt und nicht öffentlich sichtbar. Die Begründung hat die Person erhalten, die ihn veröffentlicht hat. | statt des Links zur Produktseite |
| `projects.detail.product.restricted` | Status in der Produktzeile (S32) | Eintrag eingeschränkt | statt des Links ins Verzeichnis |

Reused: `contribute.mine.state.restricted`, `contribute.mine.view`, `contribute.mine.withdraw` (now also for a restricted item), `contribute.mine.update`, `contribute.mine.withdraw.reportNote`.

### 6.5 Stellungnahmen (`statement.`): display, S91, S53

| Key | Element | Text | Note |
|---|---|---|---|
| `statement.action` | Button unter dem Eintrag | Stellungnahme schreiben | nur „Unabhängige Angaben“ |
| `statement.action.hint` | Text am Button | Für Anbieter und Prüfstellen: Hier können Sie zu diesem Eintrag öffentlich Stellung nehmen. | |
| `statement.list.title` | Überschrift über den Stellungnahmen | Stellungnahmen zu diesem Eintrag | |
| `statement.title` | Überschrift je Stellungnahme | Stellungnahme von {{displayName}} ({{kind}}) | `kind` = `signals.source.kind.*` |
| `statement.aboutVersion` | Zusatz | Bezieht sich auf die Fassung vom {{date}}. | nur bei einer neueren Fassung des Eintrags |
| `directory.entry.statements` | Zusatz in der Eintragszeile (S41) | {{count}} Stellungnahmen | nicht bei 0 |
| `directory.entry.statements.one` | Zusatz (Einzahl) | 1 Stellungnahme | |
| `statement.form.title` | H1 (S91) | Stellungnahme schreiben | |
| `pageTitle.statement` | S91 | Stellungnahme schreiben – {{product}} | |
| `statement.form.subject` | Text | Sie nehmen Stellung zum Eintrag von {{displayName}} zu {{product}} vom {{date}}. | |
| `statement.form.note` | Hinweis (`pa-notice` Info) | Ihre Stellungnahme erscheint öffentlich unter dem Eintrag, mit dem Namen Ihres Beitragsprofils. Sie können sie danach nicht mehr ändern, aber jederzeit zurückziehen. | |
| `statement.form.text` | Label | Ihre Stellungnahme | Pflicht |
| `statement.form.text.hint` | Hint | Höchstens {{max}} Zeichen. | 2 000 |
| `statement.form.declaration` | Checkbox | ⚖️M | Erklärung, für den Anbieter des Produkts zu handeln (D2) |
| `statement.form.declaration.error` | Feldfehler | Bitte bestätigen Sie die Erklärung. | |
| `statement.form.submit` | Button | Stellungnahme veröffentlichen | |
| `statement.form.error.title` | Titel des Fehlerhinweises | Stellungnahme nicht veröffentlicht | |
| `statement.form.own` | Text im Fehlerhinweis | Unter diesem Beitragsprofil wurde der Eintrag veröffentlicht. Zu einem eigenen Eintrag können Sie keine Stellungnahme schreiben. | 409 `own-content` |
| `statement.form.exists` | Text im Fehlerhinweis | Unter diesem Beitragsprofil gibt es schon eine Stellungnahme zu diesem Eintrag. Sie können sie unter „Beitragen“ zurückziehen und danach eine neue schreiben. | 409 `statement-exists` |
| `statement.form.gone` | Text im Fehlerhinweis | Dieser Eintrag ist nicht mehr im Produktverzeichnis. | 404 |
| `statement.rateLimited` | Text im Fehlerhinweis | Sie haben heute schon viele Stellungnahmen veröffentlicht. Bitte versuchen Sie es morgen wieder. | 429 |
| `statement.noProfile` | Hinweis (ohne passendes Beitragsprofil) | Um eine Stellungnahme zu schreiben, legen Sie zuerst ein Beitragsprofil für einen Anbieter oder eine Prüfstelle an. | wie `vendor.noProfile` |
| `statement.published` | Ansage | Ihre Stellungnahme ist veröffentlicht. | |
| `statement.mine.title` | H2 (S53) | Meine Stellungnahmen | nur mit mindestens einer |
| `statement.mine.item.title` | H3 | Stellungnahme zu {{product}} | |
| `statement.mine.item.meta` | Zeile | Veröffentlicht am {{date}} unter „{{displayName}}“, zum Eintrag von {{entryPublisher}} | |
| `statement.state.published` / `.withdrawn` / `.removed` | Status in `contribute.mine.status` | Sichtbar / Zurückgezogen / Entfernt | |
| `statement.mine.removed` | Zeile | Die Moderation hat diese Stellungnahme am {{date}} entfernt. | darunter `contribute.mine.moderation.reason` |
| `statement.mine.entryHidden` | Zeile | Der Eintrag, auf den sich die Stellungnahme bezieht, ist derzeit nicht öffentlich sichtbar. Ihre Stellungnahme ist es deshalb auch nicht. | |
| `statement.mine.view` | Link | Stellungnahme ansehen | → S42 oder S41; nur solange sichtbar |
| `statement.withdraw` | Button | Stellungnahme zurückziehen | |
| `statement.withdraw.title` | Dialog-Titel | Stellungnahme zurückziehen? | |
| `statement.withdraw.body` | Text | Ihre Stellungnahme ist danach nicht mehr sichtbar. Sie können zu diesem Eintrag eine neue schreiben. | |
| `statement.withdraw.done` | Ansage | Die Stellungnahme wurde zurückgezogen. | |
| `statement.withdraw.error.title` | Titel des Fehlerhinweises | Stellungnahme nicht zurückgezogen | |

Reused: `vendor.step5.profile` („Veröffentlichen als“), `publish.step3.createProfile`, `common.requiredNote`, `common.date.published`.

### 6.6 S55 step 2: Konformitätsbericht (`vendor.step2.report.`)

| Key | Element | Text | Note |
|---|---|---|---|
| `vendor.step2.report.title` | H3 | Konformitätsbericht (optional) | |
| `vendor.step2.report.intro` | Text | Wenn es für das Produkt einen Konformitätsbericht (VPAT oder ACR) gibt, können Sie ihn hochladen oder verlinken. | |
| `vendor.step2.report.mode` | `legend` | Möchten Sie einen Konformitätsbericht angeben? | |
| `vendor.step2.report.mode.none` / `.file` / `.link` | Optionen | Keinen Bericht angeben / Datei hochladen / Link angeben | „Keinen“ vorgewählt |
| `vendor.step2.report.file.selected` | Text nach der Auswahl | Ausgewählt: {{name}} ({{type}}, {{size}}) | der Dateiname wird nur hier gezeigt, nicht gespeichert |
| `vendor.step2.report.file.remove` | Button | Datei entfernen | |
| `vendor.step2.report.file.uploading` | Ansage und Text | Die Datei wird hochgeladen. | |
| `vendor.step2.report.file.uploaded` | Ansage | Die Datei wurde hochgeladen. | |
| `vendor.step2.report.error.required` | Feldfehler | Bitte wählen Sie eine Datei aus. | |
| `vendor.step2.report.error.type` | Feldfehler | Diese Datei können wir nicht annehmen. Bitte wählen Sie eine Datei im Format PDF, ODT oder DOCX. | |
| `vendor.step2.report.error.size` | Feldfehler | Die Datei ist zu groß. Sie darf höchstens {{maxMb}} MB haben. | |
| `vendor.step2.report.error.failed` | Feldfehler | Die Datei konnte nicht hochgeladen werden. Bitte versuchen Sie es noch einmal. | |
| `vendor.step2.report.url` | Label | Link zum Konformitätsbericht | Fehler `errors.field.url` |
| `vendor.step2.report.format` | Label | Format des Berichts | Pflicht mit Bericht |
| `vendor.step2.report.format.vpatEu` / `.vpatInt` / `.vpatWcag` / `.vpat508` / `.other` | Optionen | VPAT 2.x EU / VPAT 2.x INT / VPAT 2.x WCAG / VPAT 2.x 508 / Anderes Format | auch der Wert von `{{format}}` in K2 |
| `vendor.step2.report.format.otherName` | Label | Name des Formats | Pflicht bei „Anderes Format“ |
| `vendor.step2.report.date` | Label | Datum des Berichts | Hint `common.date.hint`; `errors.field.dateFuture` |
| `vendor.step2.report.publicNote` | Hinweis | Die Datei wird unverändert veröffentlicht. Jede Person kann sie ohne Konto herunterladen. | nur bei „Datei hochladen“ |
| `vendor.step2.report.rights` | Checkbox | ⚖️M | Bestätigung, die Datei veröffentlichen zu dürfen (F6) |
| `vendor.step2.report.rights.error` | Feldfehler | Bitte bestätigen Sie die Erklärung. | |
| `vendor.step2.report.update` | `legend` (Aktualisieren) | Was soll mit dem bisherigen Konformitätsbericht geschehen? | |
| `vendor.step2.report.update.current` | Text | Bisher angegeben: {{format}} vom {{date}} | |
| `vendor.step2.report.update.keep` / `.replace` / `.remove` | Optionen | Beibehalten / Ersetzen / Entfernen | |

### 6.7 K2 and S40

| Key | Element | Text | Note |
|---|---|---|---|
| `signals.documentation.report.link` | Link (Bericht als Link) | Konformitätsbericht öffnen | mit `common.newTab` |

Reused unchanged: `signals.documentation.report.yes`, `.no`, `signals.documentation.age`, `directory.filter.hasReport`.

### 6.8 Advice note and external directories

| Key | Element | Text | Note |
|---|---|---|---|
| `directory.empty.werteit.link` | Link hinter `directory.empty.werteit` | Zur Beratung des Projekts WERTE.IT | G2; mit `common.newTab` bei einer Webadresse |
| `projects.detail.noResults.werteit.link` | Link hinter `projects.detail.noResults.werteit` | Zur Beratung des Projekts WERTE.IT | |
| `projects.detail.addProduct.external` | Menüpunkt | In anderen Verzeichnissen suchen | nur mit mindestens einem Verzeichnis |
| `projects.detail.external.title` | Dialog-Titel (S84) | In anderen Verzeichnissen suchen | |
| `projects.detail.external.note` | Hinweis (`pa-notice` Info) | Diese Verzeichnisse gehören nicht zu ProcureAccess. ProcureAccess hat ihre Angaben nicht geprüft. Ein Produkt, das Sie dort finden, legen Sie hier mit „Neu erfassen“ an. | |

### 6.9 E-mails (`email.`)

| Key | Element | Text | Note |
|---|---|---|---|
| `email.moderation.newCase.subject` | Betreff | Neue Meldung im Produktverzeichnis | an die Adresse der Moderation |
| `email.moderation.newCase.body` | Text | Guten Tag,\n\nim Produktverzeichnis wurde ein Inhalt gemeldet: {{kind}} zu „{{product}}“.\n\nFall öffnen:\n{{link}} | kein Grund, keine Beschreibung |
| `email.statement.published.subject` | Betreff | Neue Stellungnahme zu Ihrem Eintrag | an die Person, die den Eintrag veröffentlicht hat |
| `email.statement.published.body` | Text | Guten Tag,\n\nzu Ihrem Eintrag zu „{{product}}“ wurde eine Stellungnahme veröffentlicht, unter dem Namen „{{displayName}}“. Sie steht direkt unter Ihrem Eintrag:\n{{link}}\n\nIhr Eintrag bleibt unverändert. | |
| `email.moderation.restricted.subject`, `.body` | Betreff, Text | ⚖️M `{{product}}` `{{reason}}` `{{contact}}` `{{link}}` | Eintrag eingeschränkt; Link zu S54 |
| `email.moderation.withdrawn.subject`, `.body` | Betreff, Text | ⚖️M `{{product}}` `{{reason}}` `{{contact}}` | Eintrag von der Moderation zurückgezogen |
| `email.moderation.reinstated.subject`, `.body` | Betreff, Text | ⚖️M `{{product}}` `{{reason}}` `{{link}}` | Eintrag wieder sichtbar |
| `email.moderation.reportClosed.subject` | Betreff | ⚖️M | an die meldende Person |
| `email.moderation.reportClosed.body.kept` / `.hidden` / `.withdrawnByAuthor` | Text je Ergebnis | ⚖️M `{{product}}` | nie die Begründung |
| `email.statement.removed.subject`, `.body` | Betreff, Text | ⚖️M `{{product}}` `{{reason}}` `{{contact}}` | Stellungnahme entfernt |

### 6.10 Existing texts that would change

| Key | Today | Proposed | Why |
|---|---|---|---|
| `vendor.step2.report` | Konformitätsbericht (VPAT oder ACR) hochladen (optional) | Datei mit dem Konformitätsbericht | It becomes the label of the file field inside the choice „Datei hochladen“, where the file is required; „(optional)“ moves to the H3 |
| `vendor.step2.report.hint` | PDF, ODF oder Office-Datei, höchstens {{maxMb}} MB. | PDF, ODT oder DOCX, höchstens {{maxMb}} MB. | F1 (a): three types, not every ODF or Office file |
| `signals.documentation.report.open` | Konformitätsbericht öffnen (Datei, {{size}}) | Konformitätsbericht herunterladen ({{type}}, {{size}}) | The file is served as a download; the note of the key already asks for the file format in the link text |
| `errors.forbidden.body` | … wenden Sie sich an ein Mitglied Ihrer Organisation mit der Rolle „Verwalten“. | unchanged — **question:** S82 and S83 show this text to a user without the role, as S81 does today | No change proposed; named so the owner sees it |

Open point O10 of the UX copy closes with the new version; S90's row of the inventory is replaced by the rows of §6.1.

## 7. For approval: Handoff §5.3 descriptions

*Approved by the owner on 2026-12-17 „as proposed“; written into Handoff 1.70 with the corrections of S9-30 that §3 no. 8 lists. Kept as the record of what was approved.*

Every screen is built from Angular Material defaults, the foundations and the patterns named; none has a Figma frame. Widths, focus and announcements follow the pattern unless stated.

### 7.1 S90 „Eintrag melden“ (dialog)

S13 dialog rules as S36 (600 px, title focused first, focus returns to the action). Title `moderation.report.title` (or `.title.statement`); `moderation.report.subject`; `moderation.report.intro`; `common.requiredNote`; a `mat-radio-group` with the legend `moderation.report.reason` and the five options, each on its own 48 px line, labels wrap; an outlined textarea `moderation.report.description` with its hint and the counter of S51 (from 1 800, announced on blur). Checked on submit: the error summary above the fields (§6.4), `errors.field.requiredChoice` under the legend, `errors.field.required` / `.maxLength` at the textarea. The error notice `moderation.report.error.title` above the actions with `.own`, `.exists`, `.gone`, `.rateLimited`, `errors.antiforgery` or `common.error.retry`. Actions „Abbrechen“ (text) and „Meldung senden“ (filled; spinner and `aria-disabled` while sending), stacked at full width below 600 px. After 201 the dialog's content is replaced: H2 `moderation.report.sent.title` (focused), `moderation.report.sent`, one filled button „Schließen“.

**The actions on the page:** „Eintrag melden“ is a text button with the icon `flag` (`aria-hidden`) in a row of its own at the end of the entry — on S42 below the versions list, on the report card of S41 below the text; „Stellungnahme schreiben“ (§7.3) stands before it, „In der Moderation öffnen“ (a link, only with the role) after it. Below 600 px the row stacks. No colour, no badge and no count marks a reported entry.

### 7.2 S82 „Meldungen“ and S83 „Fall“

As „S81 as built“: role-only routes, S80 „Kein Zugriff“ in place without the role, S01 first when anonymous; „Meldungen“ in the menu „Konto“ after „Produktvorschläge“ (in the drawer too), only with the role.

**S82** `/verwaltung/meldungen`: H1 `moderation.cases.title`; H2 `moderation.cases.open.title`, then a `<ul>` of outlined cards (as S81): the link `moderation.cases.item` as H3 (title-medium, the whole name is the link to S83), `moderation.state`, `moderation.cases.item.reports`. Empty: `moderation.cases.empty`. Then H2 `moderation.restricted.title` with the same cards and `moderation.restricted.item.meta`; empty: `moderation.restricted.empty`. `moderation.cases.more` under a list of more than 50. `common.loaded` after the load. A failed load: S80 server text in place.

**S83**: the link `moderation.case.back`; H1 `moderation.case.title`; `moderation.state`; `pa-notice` Info `moderation.case.newVersion` when it applies. Then four sections, each an H2:
1. `moderation.case.content.title` — `pa-entry-card` (K1 – K4, Layout by width) or the report card of S41, read-only: no compare select, no report or statement action; for a statement the statement block (§7.9) and below it its entry's card. For an entry, H3 `moderation.case.statements.title` with its statement blocks.
2. `moderation.case.reports.title` — a `<ul>`; each item an H3 `moderation.case.reports.item`, the description as text (line breaks kept), `moderation.case.reports.version` with the link, `.closed` for a closed one. Empty: `moderation.case.reports.empty`.
3. `moderation.case.log.title` — a `<ul>` of `moderation.case.log.item` with `moderation.case.log.reason`. Empty: `moderation.case.log.empty`.
4. `moderation.case.actions.title` — the buttons the state allows, in the order of SPEC R-MOD-09: the action that leaves the item public is outlined, „Prüfung beginnen“ filled; „Einschränken“, „Eintrag zurückziehen“ and „Stellungnahme entfernen“ are outlined too — **no error colour on a button**; the weight of the step is said in the dialog. Stacked at full width below 600 px. Without an action: `moderation.case.noActions`.

**Decision dialog:** S13 dialog rules as the reject dialog of S81: title `moderation.decision.title.*`; `pa-notice` `moderation.decision.note.restrict` (Info) or `.note.final` (Attention) where it applies; the outlined textarea `moderation.decision.reason` (first focus) with the hint `.hint.author` or `.hint.internal`; checked on submit with the error summary; the error notice `moderation.decision.error.title` with `moderation.case.decided`, `errors.antiforgery` or `common.error.retry`; „Abbrechen“ and the action. Afterwards the page is read again, the focus is on `moderation.state`, `moderation.case.done` is announced, and `pa-notice` Info `moderation.case.notNotified` stands above the sections when an e-mail failed.

### 7.3 S91 „Stellungnahme schreiben“

A page, form card as S51: breadcrumb back to the entry (S42) or the product (S41); H1 `statement.form.title`; `statement.form.subject`; `pa-notice` Info `statement.form.note`; `common.requiredNote`; the textarea `statement.form.text` with label above (as S51's long labels), hint and counter; „Veröffentlichen als“ as the profile chooser of S55 step 5 (only vendor and auditor profiles; without one `statement.noProfile` and „Neues Beitragsprofil anlegen“ → S50 as a dialog); the checkbox `statement.form.declaration`; actions bottom right „Abbrechen“ and „Stellungnahme veröffentlichen“ (stacked below 600 px). Error summary on submit; the error notice `statement.form.error.title` above the actions. Signed in only; without a confirmed address `auth.confirm.required`.

„Stellungnahme schreiben“ on S42 and the report card: an outlined button with `statement.action.hint` as its described-by text below it.

### 7.4 S54 „Mein eingeschränkter Eintrag“

`/beitragen/eintraege/:id`, signed in. H1 `contribute.mine.restricted.title`; `pa-notice` Attention with `contribute.mine.restricted.notice`, `contribute.mine.moderation.restricted`, `contribute.mine.moderation.reason` and `contribute.mine.restricted.remedy`; then `pa-entry-card` or the report card, read-only as on S83 (K2 names a conformance report without a link); then the link `contribute.mine.restricted.back`. 404 → S80 „Nicht gefunden“ in place. „Beitragen“ is the current navigation item.

### 7.5 S53 additions (`pa-contribution-item`, §4.10)

A restricted item: status „Eingeschränkt“, below it `contribute.mine.moderation.restricted` and `.reason`; „Eintrag ansehen“ → S54; „Veröffentlichung zurückziehen“ offered; „Neues Prüfergebnis veröffentlichen“ for a test result. An item a moderator withdrew: `contribute.mine.moderation.withdrawn` and `.reason` under the status. No colour carries the status. Below the list of contributions, only with at least one statement: H2 `statement.mine.title` and a `<ul>` of the same cards — H3 `statement.mine.item.title`, `statement.mine.item.meta`, `contribute.mine.status` with `statement.state.*`, `statement.mine.removed` with the reason or `statement.mine.entryHidden`, the link `statement.mine.view`, the outlined button `statement.withdraw` (dialog as S36 with `statement.withdraw.*`; afterwards the status line takes the focus).

### 7.6 S34, S32, S41, S42 additions

S34 card „Veröffentlichung“ of a restricted entry: `candidate.published.restricted` as `pa-notice` Attention in place of the link to the product page; „Veröffentlichung zurückziehen“ and — for the profile's user — „Eintrag aktualisieren“ stay. S32 product row: `projects.detail.product.restricted` as text in place of the directory link. S41 entry row: `directory.entry.statements` after the date, as text. S41 open entry card, S41 report card and S42: after the entry's content H3 (H2 on S42) `statement.list.title` with the statement blocks, only with at least one; then the action row of §7.1.

### 7.7 S55 step 2, K2, S40

**S55 step 2:** below the evidence cards (or below „Nein“) H3 `vendor.step2.report.title`, `vendor.step2.report.intro`, a radio group `vendor.step2.report.mode`. „Datei hochladen“ shows the file field (§7.9), `vendor.step2.report.publicNote` and the checkbox `vendor.step2.report.rights`; „Link angeben“ shows the outlined field `vendor.step2.report.url`; both show the select `vendor.step2.report.format` („Anderes Format“ reveals `vendor.step2.report.format.otherName`) and the date field `vendor.step2.report.date` (as the test date). In update mode with a report: `vendor.step2.report.update.current` and the radio group `vendor.step2.report.update`; „Ersetzen“ reveals the fields above. Errors join the step's error summary. **K2 (§4.2):** as specified since 1.52 — the report line `signals.documentation.report.yes` with `signals.documentation.age`, then the link: a file with `signals.documentation.report.open` (same tab, download), a link with `signals.documentation.report.link` (new tab, `common.newTab`); inputs `reportUrl`, `reportFileType`, `reportSizeBytes`. **S40:** the checkbox `directory.filter.hasReport` as the last filter, after the origin; the advice note below the empty state as a paragraph with its link (body-medium), not a `pa-notice`.

### 7.8 S84 „In anderen Verzeichnissen suchen“ (dialog)

S13 dialog rules: title `projects.detail.external.title` (first focus); `pa-notice` Info `projects.detail.external.note`; a `<ul>` — each item the directory's name as a link on its own 48 px line (new tab, `common.newTab`) and its description as body-medium below; one button „Schließen“. Opened from the third item of S32's menu „Produkt hinzufügen“; the focus returns to the menu button.

### 7.9 Two new shared pieces — need the owner's OK

1. **File field** (no pattern exists): a native `<input type="file">` with a visible `<label>` (`vendor.step2.report`) above it and the hint below, `accept` set to the three types; styled only through the Material outlined button look of its label-button, the input itself stays in the accessibility tree and takes the focus (focus ring §1.6). After a choice: `vendor.step2.report.file.selected` as text with „Datei entfernen“ (text button); while sending a `mat-progress-bar` (indeterminate, `aria-label` = `.file.uploading`) and the announcement; afterwards `.file.uploaded` announced. Errors as field errors under the field, linked with `aria-describedby`, and in the error summary. No drag-and-drop area.
2. **Statement block** (a small shared component, working name `pa-counter-statement`; not a K-component): an outlined card inside the entry's content column (`outline-variant`, corner-medium, surface-container-low, padding md), heading `statement.title` (title-small; the level is an input), `common.date.published`, `statement.aboutVersion` when it applies, the text as paragraphs (body-medium, line breaks kept, no links), then „Stellungnahme melden“ (text button). It looks the same under entries of every origin and carries no colour of its own.

## 8. For approval: Figma mapping rows

*Approved by the owner on 2026-12-17; superseded in part by S9-30, which drew S83, the decision dialog, the two components and further frames of S41, S42 and S55 — the mapping 1.50 carries their node IDs, and names the screens that stay without a frame.*

No new frame. The mapping gains, in its sentence „Screens without a frame (Handoff §5.3) have no row and no `@figma` tag“, the screens and dialogs of step 7 with their planned paths (confirmed by the task that builds each):

| Screen | Planned path | Handoff |
|---|---|---|
| S90 Eintrag melden | `features/moderation/dialogs/report-dialog/` | §5.3 „S90“ |
| S82 Meldungen | `features/moderation/pages/cases/` | §5.3 „S82, S83“ |
| S83 Fall | `features/moderation/pages/case-detail/`, `features/moderation/dialogs/decision-dialog/` | §5.3 „S82, S83“ |
| S91 Stellungnahme schreiben | `features/moderation/pages/counter-statement/` | §5.3 „S91“ |
| S54 Mein eingeschränkter Eintrag | `features/directory/pages/restricted-contribution/` | §5.3 „S54“ |
| S84 In anderen Verzeichnissen suchen | `features/workspace/dialogs/external-directories-dialog/` | §5.3 „S84“ |
| Statement block, file field | `shared/components/counter-statement/`, `shared/components/file-field/` | §5.3 (§7.9 above) |

Existing rows that gain a note: K2 `pa-documentation-signal` (the report inputs built with M7.3; the frame `2013:233` already has Report = Yes), `pa-contribution-item` (restricted and moderator-withdrawn states have no variant in the frame `2056:2334`), S53, S55 step 2 (`2145:4312` shows no report section), S40 (no frame shows the checkbox „Mit Konformitätsbericht“ — to be checked against the frame in round 3), S41, S42, S34, S32.

## 9. Round 1: the decisions (O-S9-8, all „as proposed“, 2026-12-17)

| Label | Question | Decided | In SPEC |
|---|---|---|---|
| K1 | J6 against „restricted hides“: (a) reinstate before the statement; (b) statements on a restricted entry | (a) | SD30, R-CST-07 |
| K2 | MOD-01 without reinstatement and without a case a moderator opens | the table of FA-18 „States“ (alternative: the moderator files a report) | FA-18, R-MOD-15 |
| K3 | „Gegendarstellung“ or „Stellungnahme“ | „Stellungnahme“, the term ⚖️ | SD30, FA-19 |
| K4 | Who may answer what | D1, D2 | R-CST-01, -03 |
| A1 | Who reports: (a) signed in, confirmed address; (b) without confirmation; (c) anyone | (a) ⚖️ | R-MOD-03 |
| A2 | What: (a) entries of both channels, experience reports, statements; (b) entries only | (a) | R-MOD-01 |
| A3 | Where: (a) S42 and report cards; (b) also every entry card of S41 | (a) | R-MOD-01 |
| A4 | Reasons | five fixed categories ⚖️ | R-MOD-02, §8.33 |
| A5 | Description: (a) required, ≤ 2 000; (b) only for „other“ | (a) | §7.2 |
| A6 | Limits | one open report per user and item; not one's own; 10 per day 🔧 | R-MOD-03, §7.3 |
| A7 | The reporter gets: (a) confirmation and one outcome e-mail; (b) plus a list; (c) confirmation only | (a) ⚖️ | R-MOD-02, R-MOD-13 |
| A8 | Reporter identity: (a) shown to nobody; (b) the moderator sees the address | (a) ⚖️ | R-MOD-08, §8.34 |
| B9 | Public view while reported: (a) unchanged; (b) a notice | (a) | R-MOD-04 |
| B10 | Author told about a report: (a) no; (b) when the review starts | (a) ⚖️ | R-MOD-04 |
| B11 | Public view of a restricted entry: (a) as withdrawn; (b) tombstone | (a) | R-MOD-11 |
| B12 | The author sees: (a) status, reason and the entry; (b) status and reason only | (a) | R-MOD-10, §8.36 |
| B13 | Workspace entries | status for Editors and Owners, reason only to the profile's account | R-MOD-12 |
| B14 | The author may: (a) withdraw and publish a new version; (b) withdraw only | (a) | R-MOD-10 |
| B15 | Complaint: (a) contact address in the e-mail; (b) a form | (a) ⚖️ | R-MOD-10 |
| B16 | Scope: (a) one item, the product identity stays; (b) hide the identity | (a) | R-MOD-11 |
| B17 | Moderator's withdrawal of an experience report: (a) content kept; (b) purge | (a) ⚖️ | R-MOD-14 |
| C18 | The role | `roles grant`, own policy, changes recorded | R-MOD-06, -18 |
| C19 | Own interest: (a) no block; (b) block | (a) | R-MOD-06 |
| C20 | Reason: (a) one required text; (b) two fields | (a) ⚖️ | R-MOD-09 |
| C21 | The moderator learns: (a) one e-mail per new case; (b) queue only | (a) | R-MOD-05 |
| C22 | Reports per case | one decision closes all | R-MOD-09 |
| C23 | #488: (a) probe on 403; (b) on navigation; (c) reload | (a) | R-MOD-06 |
| C24 | #544 | silent takeover, draft kept | R-AUTH-07 |
| D1 | Statements on: (a) Kanal 2, test results and reports; (b) both channels; (c) Kanal-2 test results only | (a) | R-CST-01 |
| D2 | By whom: (a) vendor or auditor profile with a declaration; (b) without; (c) after approval | (a) ⚖️ | R-CST-03 |
| D3 | How many, length, editing | one per profile and entry, 2 000, not editable, withdrawable, 5 per day 🔧 | R-CST-03, -06 |
| D4 | Reportable and removable | yes, with a state of its own | R-CST-08 |
| D5 | Display | under its entry, never counted, no replies | R-CST-04 |
| D6 | With a hidden entry | hidden with it, none can be posted | R-CST-07 |
| D7 | E-mails | to the entry's author; to the statement's author on removal | R-CST-09 |
| E1 – E3 | Message types, failed send, ⚖️ scope | as proposed | §7.6 |
| F1 | Formats: (a) pdf, odt, docx; (b) more | (a) | R-REP-02 |
| F2 | Size | 10 MB 🔧 | R-REP-02 |
| F3 | (a) file or link; (b) file only | (a) | R-REP-01 |
| F4 | Fields | format list, date required | R-REP-01 |
| F5 | New version: (a) keep, replace, remove; (b) upload again | (a) | R-REP-04 |
| F6 | Rights | required confirmation ⚖️ | R-REP-01 |
| F7 | After withdrawal or restriction | 404 at once, file kept ⚖️ | R-REP-07 |
| F8 | Download | public, separate origin, attachment | R-REP-06 |
| F9 | K2 and the filter | as proposed | R-REP-08, -09 |
| F10 | File field | proposed in §7.9, needs the OK | – |
| G1 | Advice note: (a) S40 and S32's dialog; (b) also S32 without products | (a) | R-ADV-01 |
| G2 | Its link | one 🔧 address served by the API, hidden while empty | R-ADV-01 |
| G3 | External directories: (a) dialog from the menu; (b) links in the menu | (a) | R-EXT-01 – -03 |
| G4 | „Hoher Kontrast“ | on arrival of H2 | R-SET-04 |
| H1 | Deleted account | reports without reporter, statements withdrawn, log kept ⚖️ | R-MOD-16 |
| H2 | Data export | gains reports and statements | §8.4 |
| I1 | Change history: (a) start clean; (b) carry over | (a) | header |
| I2 | IDs | FA-18 – FA-21; S90, S91, S82, S83, S84 (S54 added, N3) | §5, §6 |

## 10. Round 3: proposals for TESTING (no invariant flipped)

Checked: TESTING §4 MOD-01 – MOD-06, TEN-07, SEC-04, SEC-05, ARC-04, API-05, EXP-05, TEN-06 (V655), §7.3 J6 and §9 step 7 against SPEC FA-18 – FA-21. Each proposal names today's wording, what SPEC decides and the proposed wording. The task that flips an invariant writes the accepted wording into the next TESTING version (the „First in“ column).

| # | Where | Today | Proposed | First in |
|---|---|---|---|---|
| T1 | **MOD-01** | `Published → Flagged → UnderReview → (Published \| Restricted \| Withdrawn)`; all others fail | „`PublishedEntry.State` allows only the transitions of SPEC FA-18 „States“: `Published → Flagged` (the first open report); `Flagged → UnderReview` and `Published → UnderReview` (a moderator begins the review); `UnderReview → Published \| Restricted \| Withdrawn`; `Restricted → Published \| Withdrawn`; and `→ Withdrawn` from every other state (the author, the account deletion). Nothing leaves `Withdrawn`; all others fail“ — U. Reason: K2 (reinstatement, a case without a report), and the withdrawal from every state is built since S8-11 | S9-12 |
| T2 | **MOD-02** | Each action (restrict, withdraw, reinstate) changes only the state and appends a `ModerationAction` | „Each moderation action — begin review, leave visible, restrict, withdraw, reinstate; leave or remove a counter-statement — changes only the state of its item and appends exactly one `ModerationAction`; a decision closes the open reports of the item with their outcome in the same transaction; an integration test runs every action and compares the entry's version rows before and after“ (R-MOD-09) | S9-13; the statement actions S9-16 |
| T3 | **MOD-03** | unchanged | No change. Its test also covers a row that names a statement | S9-13 |
| T4 | **MOD-04**, **MOD-06** | deferred parts „step 7“ | No new wording. Due parts: the moderation endpoints delete no row (MOD-04); a report, a statement and an action store the version shown, and a republication keeps a `Restricted` state (MOD-06; R-MOD-10) | S9-12, S9-13, S9-16 |
| T5 | **MOD-05** | A counter-statement is returned alongside its entry, never replacing it — C | „… never replacing it; the entry's signals, counts and order are the same with and without statements; a statement that is withdrawn or removed, and every statement of a hidden entry, is in no public answer“ — C, I (R-CST-04, R-CST-07) | S9-16 |
| T6 | **TEN-07** | only by profiles of kind vendor or auditor | „Counter-statements may only be posted under a vendor or auditor profile of the caller, only on a visible entry of „Unabhängige Angaben“, never under the profile the entry was published under, and at most one published statement per profile and entry“ (R-CST-03) | S9-16 |
| T7 | **SEC-04** | disallowed MIME types or extensions and files above the cap are rejected; generated names; attachment; restrictive CSP | „Uploads: only `.pdf`, `.odt` and `.docx` whose extension, declared type and file signature name the same allowed type, at most the 🔧 size cap, are stored — under a generated name, outside the web root; a download is served only from the separate origin, for a version of a visible entry, with `Content-Disposition: attachment`, `nosniff`, the sandbox CSP and `no-store`, and that origin sets and reads no cookie“ (R-REP-02, R-REP-06, R-REP-07) | S9-18 |
| T8 | **SEC-05** | only from authenticated Flow E submitters | „Uploads are only accepted from a signed-in user with a confirmed address who holds a vendor or auditor profile; an upload can be named only by the account that sent it and only in a vendor publication; an upload no version names is deleted after 🔧 `Uploads:OrphanAfter`“ (R-REP-03; D14 boundary) | S9-18 |
| T9 | **API-05** | „… reports, counter-statements …“ | Names the three policies of SPEC §7.3 — content report, counter-statement, attachment upload, each per signed-in user — with one test each | S9-12, S9-16, S9-18 |
| T10 | **EXP-05** | „Active without the file-store part“ | The file-store part becomes due: the anonymous export writes no file to the store (R-REP-10) | S9-18 |
| T11 | **ARC-04**, **TEN-06** | unchanged | ARC-04: no new wording; its test names the interface of §11 A3. TEN-06: the test of V655 lists the routes of SPEC §8.34 for `Moderator`, and none of them accepts `PlatformAdmin` alone (R-MOD-06) | S9-12 |
| T12 | **J6** (§7.3) | report → moderator restricts → vendor posts counter-statement → both visible | „report an entry → the moderator begins the review and restricts it → the public gets 404, the author sees the status with the reason (S54) → the moderator reinstates it → a vendor posts a counter-statement → entry and statement are both visible“ (SD30, K1 (a); R-CST-07) | S9-14 (report), S9-15, S9-17 (complete) |
| T13 | **New invariants** (three, numbers free: MOD-07 – MOD-09) | – | **MOD-07** „A reported entry (`Flagged`, `UnderReview`) is the same in every public answer as before the report: no field, count, order or header differs“ — C (R-MOD-04). **MOD-08** „A `Restricted` entry is in no public answer, count, search or comparison; its counter-statements and its file answer as if they did not exist (404); its product identity stays in the identity matches“ — I (R-MOD-11, R-CST-07, R-REP-07). **MOD-09** „No answer outside the moderation endpoints, no e-mail and no log line above `Debug` holds a report's description, and no answer at all names a reporter“ — I, sentinel (R-MOD-08; PRV-04). §9 step 7 then lists MOD-01 – MOD-09, TEN-07, SEC-04, SEC-05, ARC-04, API-05 and the deferred parts of DIR-01 (`hasReport`), PUB-13, PRV-10, EXP-05, TEN-06 | S9-12 (07), S9-13 (08, 09) |

Options for T13: (a) **three new invariants** — recommended, they are the risks R3 of the sprint names; (b) the same clauses as additions to MOD-02 and MOD-05, no new IDs.

## 11. Round 3: proposals for ARCHITECTURE (only what SPEC_v3 decides differently)

As numbered changes for the next ARCHITECTURE version; the change numbers C238 … are given by the task that writes it. A2 and A7 are design choices SPEC leaves open and carry options.

| # | Section | Today | Proposed |
|---|---|---|---|
| A1 | §5.5 `ConformanceReport` | `Format` (VPAT 2.x EU/INT), `ReportDate`, `AttachmentId?`, `SourceUrl?` | `Format` (`VpatEu`, `VpatInt`, `VpatWcag`, `Vpat508`, `Other`), `FormatName?` (required with `Other`, ≤ 120), `ReportDate`, and exactly one of `AttachmentId` and `SourceUrl`. A child of the version, so immutable (`ImmutableTypes`); „keep“ in a republication names the same attachment in the new version (R-REP-01, R-REP-04) |
| A2 | §5.5, new: the uploaded file | – | An entity for the file: id, a random public token, the generated stored name, MIME type, size, the uploading account, the upload time. **Options:** (a) **the entity in Directory, the store behind an interface in `Platform.Contracts`** with a file-system implementation in Platform — recommended: the report is Directory's, the store is infrastructure the backup and the anonymous-export test (EXP-05) know; (b) entity and store both in Directory. The orphan clean-up runs as a hosted service like the log retention (one instance) |
| A3 | §5.5 `PublishedEntry.State`, §4.3 „Moderation only reads and state-transitions Directory entries“ | the chain of MOD-01 | The transitions of T1. The „designated API“ of ARC-04 is one interface in `Directory.Contracts` that Directory implements and only Moderation calls: flag, begin review, restore, restrict, withdraw — each returns whether the state allowed it — and the read a case needs (the entry's card data in its current version, also for a hidden entry) |
| A4 | §5.6 `ContentReport` | `PublishedEntryId`, `PublishedEntryVersionId?`, `ReporterUserId?`, `Reason`, `Description`, `State`, `CreatedAt` | + `CounterStatementId?` (a report names an entry **or** a statement), `Reason` with the five values of SPEC §8.33, `State` `Open` / `Closed`, `Outcome?` (`Kept`, `Hidden`, `WithdrawnByAuthor`), `ClosedAt?`; at most one open report per reporter and item; `ReporterUserId` is emptied by the account deletion (R-MOD-16) |
| A5 | §5.6 `CounterStatement` | `PublishedEntryId`, `PublishedEntryVersionId?`, `AuthorContributorProfileId`, `TextDe`, `PublishedAt` | + `State` (`Published`, `Withdrawn`, `Removed`) and `EndedAt?`; at most one `Published` statement per entry and profile; never changed after publication (R-CST-03, R-CST-06, R-CST-08) |
| A6 | §5.6 `ModerationAction` | `PublishedEntryId`, …, `Action`, `ReasonDe` | + `CounterStatementId?`; `Action` with `BeginReview`, `Keep`, `Restrict`, `Withdraw`, `Reinstate`, `KeepStatement`, `RemoveStatement`; `ReasonDe` empty only for `BeginReview` (R-MOD-09) |
| A7 | §4.3: how a directory read shows statements | not said; Directory may not reference Moderation | **Options:** (a) **an interface in `Directory.Contracts` that Moderation implements** (the published statements for a set of visible entry ids), called by the product-page and entry-detail reads; two queries, no join across contexts; the dependency table stays as it is — recommended, the pattern of `IEntrySourceAuthorizer`; (b) `CounterStatement` moves into Directory — simpler reads, but §4.3, §5.6 and MOD-05 change and the Moderation module shrinks to reports and the log; (c) a public statements endpoint of Moderation the client calls beside the entry — two requests and two cache ages per page. With (a) the statements are part of the cached public answers, so a new or removed statement shows within the cache age of SPEC §8.14, §8.15 |
| A8 | §7.2 endpoint map | two lines: `…/reports`, `…/counter-statements` | The endpoints of SPEC §8.33 – §8.38 |
| A9 | §7.3 | `hasConformanceReport`, `reportFormat`, `reportDate` flat in `documentation` | `documentation.conformanceReport` as SPEC §8.37 (absent without a report); `statements[]` beside the entry as SPEC §8.35; the search's `hasReport` |
| A10 | §9.1 | „step 7 brings the moderation endpoints with their policy“ | The policy for `moderation:review` is the role `Moderator` alone — `PlatformAdmin` does not include it (R-MOD-06); grants and revocations of a platform role are appended to the administration log (R-MOD-18, TD-43); a client that gets a 403 asks the session probe and takes over the roles it answers (#488, SD37) |
| A11 | §9.2 | „report submission, counter-statements“; uploads: „PDF, ODF, OOXML“ | The three policies of SPEC §7.3; uploads as T7 and T8 — three types with the signature check, the token address on the separate origin, bound to the account, the orphan clean-up. D14 unchanged |
| A12 | §9.3, §9.7, §10, §10.4 | – | The data export gains the user's reports and statements; the deletion rules of R-MOD-16; the 🔧 settings of step 7 (SPEC §7.6, §8.39 and FA-20); the second host name per environment and the file volume in the nightly backup (O-S9-9) |
| A13 | §12 step 7, §16.5 | „Content reports, counter-statements, moderation log …, ACR upload“ | Step 7 names the advice note and the external directories too; §16.5 mirrors SPEC O-40 – O-45 |

## 12. Round 3: the `@spec` references

87 client files carry `@spec docs/SPEC_v2.md R-…` (88 name the file in a comment). `SPEC_v2.md` stays in `docs/` as the second-newest version, so no tag is dead today; it becomes dead with `SPEC_v4.md`. `CLAUDE.md` §2 already has the rule: „a code comment names a versioned file by its pattern“.

| Option | What | For | Against |
|---|---|---|---|
| (a) **Pattern, in one mechanical pull request — recommended** | `@spec docs/SPEC_v2.md` → `@spec docs/SPEC_v*.md` in the 88 files; no rule changes, because §2 has it; a new tag follows the pattern | Never again; follows the existing rule; requirement IDs are stable across versions | 88 files touched once; not in this pull request (documents only) — proposed for S9-22 or S9-23, on a quiet `main` |
| (b) Rename to `docs/SPEC_v3.md` | the same files | Names the version that holds the requirement | Repeats with every SPEC version; against the §2 rule |
| (c) Leave | – | Nothing to do | 87 tags name the older of two versions; step-7 files would name v3 beside them |

No change of `CLAUDE.md` is needed for (a). The task prompt asked for the choice „in this pull request or the rule“; this pull request renames nothing.

## 13. Round 3: room in `CLAUDE.md`

`CLAUDE.md` has 38 156 characters, 156 over its limit of 38 000. This task adds nothing and moves nothing: the sprint's Definition of done gives `CLAUDE.md` to S9-23, and TD-135 names what moves. Proposed for S9-23, before any step-7 rule is added:

| Move | From | To | Room |
|---|---|---|---|
| The details of the bullet „E2E“ (§3; 1 005 characters), leaving two lines: axe only through the helper in both appearances; the seeded users are shared | `CLAUDE.md` §3 | `docs/codebase/quality.md` | ≈ 750 |
| The details of the bullet „Session (S5-29)“ (757 characters), leaving one line that names `SessionCookieEvents.ValidatePrincipal` and `SessionLimits` | `CLAUDE.md` §3 | `docs/codebase/accounts.md` | ≈ 550 |

That gives ≈ 1 150 characters under the limit. Rules step 7 will want there (≈ 600 characters, written by the task that builds each): Directory shows statements only through its contract interface (A7); only the designated interface changes an entry's state (ARC-04); files only through the store, never under the web root; a ⚖️ key of step 7 is never worded.

## 14. Round 3: re-estimate of S9-12 – S9-22 against SPEC_v3

| Task | Row | Now | Why |
|---|---|---|---|
| S9-12 | 4 | **4** | Adds `Published → UnderReview`, `own-content` and `report-exists`, the new-case e-mail and its 🔧 address; the report of a **statement** moves to S9-16, where statements exist |
| S9-13 | 4 | **5.5**, split proposed: **13a** decisions, log, closing of reports, the four ⚖️ e-mails with `authorNotified` / `reportersNotified` (3); **13b** the visibility duties, the author's read §8.36 for S54, the reason on S53, account deletion and data export, N7 (2.5) | „Begin review“ and „leave visible“ are actions too; reports get outcomes; S54 needs a read of its own; R-MOD-16 is larger than „the moderation records of a deleted account“ |
| S9-14 | 2 | **2** | Unchanged; the action stands on S42 and the report cards, not on S41's entry cards |
| S9-15 | 3 | **4.5**, split proposed: **15a** S82, S83, the decision dialog, the guard and the menu entry (3); **15b** S54, the restricted and moderator-withdrawn states on S53, the notices on S34 and S32 (1.5) | S54 is a new page (N3); two lists on S82; frames exist for S83 and the dialog |
| S9-16 | 2 | **4** | A state with withdraw and remove; reporting and moderating a statement (cases, two actions); two e-mails; the read interface of A7; statements in the account deletion, the data export and the list of S53 |
| S9-17 | 3 | **4** | `pa-counter-statement`, the count in the entry row, S91, „Meine Stellungnahmen“ with its withdrawal dialog, the statement case on S83; J6 is two steps longer (reinstate first) |
| S9-18 | 5 | **5** | The link as an alternative, the upload before the publication with its clean-up, the signature check and keep / replace / remove are added; the estimate was the largest already. Stays first to move at the cut line |
| S9-19 | 3 | **3.5** | `pa-file-field` as a shared component with five states; the choice of three modes and the update choice; K2 with two link forms |
| S9-20 | 3 | **3** | S84 is a dialog instead of menu links; both settings are served by the API (§8.39) |
| S9-21 | 2 | **2** | Unchanged: R-MOD-18, #488 as SD37 decides, TD-103; #544 is decided (R-AUTH-07) |
| S9-22 | 1.5 | **2.5** | The release check for the ⚖️ markers (N4, R-MOD-17) is in no row and fits here; three more invariants if T13 (a) is accepted |
| **Sum** | **32.5** | **40** | **+ 7.5** |

**Rows of `SPRINT_09.md` that would change:** the task rows S9-12 (text), S9-13, S9-15, S9-16, S9-17, S9-19, S9-22 (text and points; S9-13 and S9-15 as two rows each if the split is taken), S9-14 (text: „and on S41's entry cards if SPEC_v3 says so“ → the report cards of S41); the row of S9-11 and the Definition-of-done line „M7 documents“ (done with this pull request and #602); „Planned load“ (51.5 → 59 points, 76 % → 87 % of the assumed capacity; M7.1 13 → 16, M7.2 5 → 8, M7.3 8 → 8.5, M7.7d 3.5 → 4.5); the cut line (M7.3 is then 8.5 points; with 59 points committed the owner may want it to move to sprint 10 from the start); the dependencies (S9-14: the statement report after S9-16; S9-16 after the choice A7; S9-18 after the choice A2); the order of part 2 if the splits are taken (S9-13a → S9-13b; S9-15a after S9-13a, S9-15b after S9-13b); the owner decisions O-S9-1 and O-S9-8 (taken). `TASK_PROMPTS.md`: the prompts of the same tasks; its note that SPEC_v3 wins already covers the differences.

## 15. After round 3: `SPRINT_09.md` and `TASK_PROMPTS.md` follow §14 (2026-12-21)

At the owner's request („update SPRINT_09.md and TASK_PROMPTS.md as §14 says“). No other document changed.

| File | What changed |
|---|---|
| `SPRINT_09.md` | The rows S9-12, S9-14, S9-16, S9-17, S9-19 and S9-22 rewritten against SPEC_v3 with the points of §14; S9-13 and S9-15 are two rows each (S9-13a 3, S9-13b 2.5, S9-15a 3, S9-15b 1.5); S9-11 and S9-30 marked done, the success criterion „M7 documents“ ticked; planned load 59 points (87 %), M7 45 (M7.1 16, M7.2 8, M7.3 8.5, M7.7d 4.5); the cut line names 8.5 points; sequence, parallel work and dependencies with the splits and the two choices A2 and A7; O-S9-1 and O-S9-8 marked as taken; the success criteria of M7.1 and M7.2 name MOD-07 – MOD-09 and what SPEC_v3 added |
| `TASK_PROMPTS.md` | v2: the prompts of S9-12, S9-14, S9-16, S9-17, S9-19 and S9-22 changed in their requirements, dependencies and instructions; S9-13 and S9-15 are two prompts each with their own branch and protocol names; S9-18 names the choice A2, S9-21 its dependencies by half; each server prompt names the accepted proposals of §10 and §11 it writes into TESTING and ARCHITECTURE; overview, placeholders, rules, prompt 3 and the waves — nine instead of eight |

Decided while writing, because §14 names the change but not its detail — each is the owner's to change:

| # | Point | Written |
|---|---|---|
| S1 | **Where „Stellungnahme melden“ is built.** §14 says only that it cannot be in S9-14 (wave 4, before statements exist) | In S9-17, which builds the statement on the pages; S9-14 builds S90 for entries and keeps it open for a second kind of item |
| S2 | **The waves with two more tasks.** | 4: S9-13a ‖ S9-14 ‖ S9-20; 5: S9-13b ‖ S9-15a ‖ S9-10; 6: S9-16 ‖ S9-15b ‖ S9-21; 7: S9-18 ‖ S9-17; 8: S9-22 ‖ S9-19; 9: S9-23, S9-24. One wave more than before; S9-21 stays in wave 6 because it needs only S9-13a and S9-15a |
| S3 | **Which half the other tasks wait for.** | S9-16 after S9-13b (statements join its account deletion and export); S9-17 after S9-15b (both change S53); S9-22 after S9-13b |
| S4 | **Which task writes which accepted proposal** of §10 and §11 into TESTING and ARCHITECTURE | By the column „First in“ of §10; for §11 by who builds the change — named in each prompt's line „Owner decisions“ |
| S5 | **A split hint for S9-16** (4 points now) | Its prompt allows a split into a (model, post, withdraw, public read) and b (report, moderation, e-mails, account), as the prompts of S9-18 already did |
| S6 | **The areas `moderation` and `statement` in `AREAS`** of `check-i18n.mjs` | Named in the prompts of S9-14 and S9-17, the first tasks that build a screen of each |

Not changed: the rows and prompts of S9-18 (apart from A2) and S9-20, which §14 leaves at their points — S9-20's row still says „add-product menu“ where SPEC has the dialog S84 as its third item; SPEC_v3 wins, as the prompts' header says. `ROADMAP_v11.md` still shows M7 with 37.5 points: a change for the sprint's close-out.
