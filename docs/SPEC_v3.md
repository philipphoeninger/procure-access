# ProcureAccess — Feature Specification

> **Status:** v3.6 (2026-12-30; v3.5 of 2026-12-30, v3.4 and v3.3 of 2026-12-22, v3.2 of 2026-12-21, v3.1 and v3.0 of 2026-12-17) — the P1 version: migration step 7 (moderation, counter-statements, conformance report, advice note, external directories) in detail. `SPEC_v2.md` (v2.110 of 2026-12-16) is the previous version and holds the change tables v2.1 – v2.110.
> **Combines** (the inputs of v1; the current versions are in the line „Current versions“ below):
> - `prd_procureaccess_werteit_v5.md` — product scope, personas, P0/P1/P2 (authoritative for *what* and *why*)
> - `ARCHITECTURE_v10.md` — modules, flows A–E, domain model, API (authoritative for *how it is built*)
> - `design_handoff_procureaccess_v1.md` (1.12) — screens, components, behaviour, tokens (authoritative for *how it looks and behaves*)
>
> **Also used:** `ux_copy_procureaccess_v12.md` (all UI strings and keys, screen inventory), `TESTING_v8.md` (invariant catalogue), `kriterienkatalog_bit_inklusiv_v1.md` (1.5), `pruefung_hauptdokumente_v1.md` (decisions D1–D7), `CLAUDE.md` (existing codebase), owner decisions of 2026-10-15 (§0) and of 2026-12-17 (§0.1).
>
> **Aligned follow-up documents (v2):** `ARCHITECTURE_v12.md`, `TESTING_v10.md`, `ux_copy_procureaccess_v14.md`, `design_handoff_procureaccess_v1.md` (1.14), `CLAUDE_v3.md`.
>
> **Current versions of the related documents (v3.6):** `ARCHITECTURE_v154.md`, `TESTING_v176.md`, `ux_copy_procureaccess_v70.md`, `design_handoff_procureaccess_v1.md` (1.72), `figma_code_mapping_procureaccess_v1.md` (1.51), `CLAUDE.md`, `docs/codebase/`. What these documents took over from v3.0, and what TESTING and ARCHITECTURE still have to, is listed in §14.3.
>
> **Language:** English (project convention for technical documents). UI terms are quoted in German exactly as defined in the UX copy §2; the UX copy remains the only source for UI wording.
>
> **Purpose:** turn the product requirements into buildable, testable feature requirements with acceptance criteria. This document is the input for `CLAUDE.md` (step 9), `ROADMAP.md` (step 10) and sprint planning (step 11).

---

## How to read this document

- **Single source per statement.** This spec does not repeat what other documents already define. It references them:
  - architecture by section or change number (e.g. `ARCH §4.4`, `ARCH C53`),
  - invariants by ID (e.g. `SIG-08`) — an acceptance criterion that names an invariant is satisfied when that invariant's tagged tests pass,
  - UI strings by key (e.g. `criteria.list.draftNote`),
  - screens by ID (e.g. `S11`) and components by ID (e.g. `K1`) as in the Design Handoff.
- **Precedence on conflict:** PRD (scope) → this spec (behaviour and acceptance) → ARCHITECTURE (technical shape) → Handoff (visual detail) → UX copy (wording only). Report conflicts as an issue; do not guess.
- **IDs used here**
  - `FA-xx` feature area · `US-<AREA>-nn` user story · `R-<AREA>-nn` requirement.
  - Priority: **P0** = MVP, **P1** = fast follow (detailed since v3.0: FA-18 – FA-21), **P2** = future, design must not block it.
  - Acceptance criteria use **Given/When/Then** for stateful flows and **checklists** otherwise.
- **Placeholders** marked ⚖️ depend on the bundled legal review (PRD §11, ARCH O-4); marked 🔧 are configurable values whose defaults the owner confirmed on 2026-10-19 (SD23), 2026-10-29 (SD24) and, for step 7, on 2026-12-17 (§0.1). A ⚖️ **text** of step 7 has a key and a place but no wording yet: the legal review words it (SD38).
- **Change marks in the text.** A mark such as „(v2.76)“ or „*v2.94 (S8-17a): …*“ names the change of `SPEC_v2.md` that wrote the sentence; its row is in the change tables of that file. A mark „v3.0“ names this version.

### Versioning of this document

The spec is versioned like the other documents: a new file per version, the two newest stay in `docs/` (`CLAUDE.md` §2). `SPEC_v3.md` is the version announced for the start of sprint planning for migration step 7; it replaces the P1 outline (FA-18 of v2) by the feature areas FA-18 – FA-21. Outside step 7 the text of v2.110 is carried over word for word; only references changed (v3.0-12).

The change tables of v2.1 – v2.110 are **not** carried over (owner decision O-S9-8 I1 (a), SD36): they are in `SPEC_v2.md`, which stays as the second-newest version, and afterwards in the git history (`git log --oneline -- docs/SPEC_v2.md`).

A new version is due when the bundled legal review returns results (O-4), when a migration step forces a deviation from an acceptance criterion, or when the owner changes a decision. Clarifications that do not change behaviour are recorded as „v3.x“ in a change table of this file, as v2.x was.

#### Changes in v3.6 (2026-12-30)

Source: sprint 09 task S9-13a (`docs/sprints/sprint_09/S9-13a_moderation_decisions_server.md`), owner decisions D1 (a) – D4 (a) of 2026-12-30 on its plan. Notes on what is built; no requirement and no acceptance criterion changes.

| # | Change | Driver |
|---|---|---|
| v3.6-1 | §8.34: as-built note — the case and the actions of an entry are built; the queue fills `restricted`; `versionSinceRestriction` is a version number; a `reason` sent with `beginReview` is a 400; `authorNotified` is `true` when the action owes the author no e-mail; a reporter without an account is not counted as a failure; the statement routes follow with S9-16 | S9-13a |
| v3.6-2 | §7.6: 🔧 `Moderation:ContactAddress` fills `{{contact}}` of the author's e-mails and is empty by default (D3 (a); O-45 stays open); the link of the reinstated e-mail leads to the product page | S9-13a |
| v3.6-4 | §8.34: **`versionPublishedAt`** beside `version` in `reports[]` and `log[]` of the case — the moment the named version was published, `null` with `version`. S83 names a version by its day (`moderation.case.reports.version`), and the versions of a hidden entry are readable nowhere else | owner, 2026-12-30 (S9-13a P1 (a)) |
| v3.6-5 | §7.6: the link of the „reinstated“ e-mail leads to the product page S41 — confirmed | owner, 2026-12-30 (S9-13a P2) |
| v3.6-3 | §14.3: TESTING and ARCHITECTURE took over their step-7 wording as far as S9-13a builds it (`TESTING_v176.md` V709 – V717, `ARCHITECTURE_v154.md` C242) | S9-13a |

#### Changes in v3.5 (2026-12-30)

Source: sprint 09 task S9-14 (`docs/sprints/sprint_09/S9-14_report_dialog.md`), owner decisions D1 (a) and D2 (a) of 2026-12-30 on its plan. S90 for an entry as built; no requirement changes.

| # | Change | Driver |
|---|---|---|
| v3.5-1 | R-MOD-01: the address is checked **when the action is chosen** (`GET /api/v1/account`, after the sign-in where one was needed): `auth.confirm.required` with its resend button stands at the action, focused, and S90 does not open. A 403 `email-unconfirmed` on sending shows the same notice in S90, with the input kept | owner, D2 (a) |
| v3.5-2 | R-MOD-02, §7.2: the counter's text is the shared `common.counter` „{{current}} von {{max}} Zeichen“ (UX copy U274), from 1 800 characters; it counts the trimmed text, as the limit does. S51 and S50 have no counter yet | owner, D1 (a) |

#### Changes in v3.4 (2026-12-22)

Source: sprint 09 task S9-06 (`docs/sprints/sprint_09/S9-06_write_paths_protected.md`; issues #526, #543, TECH_DEBT TD-122), owner decision O-S9-4 of 2026-12-22. Three limits on the public write paths; no requirement is withdrawn.

| # | Change | Driver |
|---|---|---|
| v3.4-1 | §13: **O-36 decided (a)** — §7.3 gains „Contributor profile creation“, 5 per day per user 🔧; §8.18 names the 429, and S50 shows `errors.rateLimit` (R-CTR-01) | owner, 2026-12-22 (O-S9-4); #526 |
| v3.4-2 | §13: **O-34 decided (a)** — the client names the session it last saw in the request header `X-Session-Marker`; a signed-in, state-changing request that names another session than its cookie's answers 409 **`session-changed`** before anything runs (§8.6, §8.8); the sign-out is exempt. The client never sends it again by itself: for another user the page ends with `shell.session.otherAccount`, for the same user it stays with the new text `shell.session.changed` (R-AUTH-07) | owner, 2026-12-22 (O-S9-4); #543 |
| v3.4-3 | §13: **O-39 decided** — §7.2 gains two rows: at most as many assessments in one body of Flow D or E as the release has criteria, and at most 20 🔧 test evidences in one body of Flow E (`Directory:VendorPublication:MaxTestEvidences`); §8.23, §8.26 and §8.27 name the 400, and §8.26 the read `GET …/vendor-publications/settings`, from which S55 takes the limit (R-CTR-03, R-VEN-03, R-VEN-04) | owner, 2026-12-22 (O-S9-4); TD-122 |

#### Changes in v3.3 (2026-12-22)

Source: sprint 09 task S9-12 (`docs/sprints/sprint_09/S9-12_moderation_reports_server.md`), owner decisions D1 (a) and D2 of 2026-12-22 on its plan. The contracts of §8.33 and of the queue in §8.34 as built; no requirement changes and no member renamed.

| # | Change | Driver |
|---|---|---|
| v3.3-1 | §8.33: built for the report of an **entry** (the report of a counter-statement with S9-16). A report that meets a publication or a withdrawal of the same entry at work waits for it and then succeeds — no 409 for a busy entry. „The same transaction“ spans the Moderation and the Directory context through the Directory's designated API (`ARCH` ADR-014 rule 7) | S9-12; owner D1 (a), D2 |
| v3.3-2 | §8.34: `GET /api/v1/moderation/cases` built with the open cases of entries. Until the decisions exist (S9-13a), `restricted` is empty and `restrictedTotal` 0; `firstReportAt` is `null` for a case nobody reported (R-MOD-15) and such a case is listed after the reported ones | S9-12 |
| v3.3-3 | §14.3: TESTING and ARCHITECTURE took over their step-7 wording as far as S9-12 builds it (`TESTING_v173.md` V690 – V699, `ARCHITECTURE_v152.md` C240) | S9-12 |

#### Changes in v3.2 (2026-12-21)

Source: sprint 09 task S9-04 (`docs/sprints/sprint_09/S9-04_merged_products_writes.md`; issues #562, #590), owner decision O-S9-3 (b) of 2026-12-21. The contracts as built; no requirement changes.

| # | Change | Driver |
|---|---|---|
| v3.2-1 | §13: **O-35 decided (b)** — a candidate's stored link to a product that is merged later is resolved where it is used and never rewritten | owner, 2026-12-21 (O-S9-3) |
| v3.2-2 | §8.32: „once per project“ and „the link is set once“ compare the products the stored links **mean now**: a link stored before a merge counts for the target (409 `candidate-duplicate` for the target and for the duplicate), and naming the target for a candidate linked to its duplicate changes nothing (200, until now 400) | #562, S8-21a R1 |
| v3.2-3 | §8.19, §8.26: a republication of an entry whose product was merged since joins the same entry; `softwareProductId` of the answer, and `product` of the preview (§8.26), name the merge target. §8.19: a publication links only a candidate without a link | #590, S8-22b P2 |

#### Changes in v3.1 (2026-12-17)

Source: sprint 09 task S9-11, round 3 (`docs/sprints/sprint_09/S9-11_spec_v3_step7.md`), after the owner's approval of v3.0 and of the lists on 2026-12-17 and after the frames of S9-30 (`docs/sprints/sprint_09/S9-30_m7_figma_frames.md`). Clarifications only: no requirement changes its behaviour.

| # | Change | Driver |
|---|---|---|
| v3.1-1 | §0.1: N1 – N7 are confirmed by the owner („as written“, 2026-12-17) | owner, 2026-12-17 |
| v3.1-2 | SD38, R-MOD-17: the marker a ⚖️ key carries is the sentence „Text folgt nach der rechtlichen Prüfung.“, followed by the placeholders of the later text; the „⚖️“ in front of it marks the row in the UX copy and is not part of the shown text, as for every ⚖️ text (UX copy U264). The release check looks for that sentence | UX copy v66; `check-i18n.mjs` |
| v3.1-3 | FA-18 – FA-20: S83 with its decision dialog, the counter-statement on S41 and S42, the conformance report in S55 step 2 and K2 with a report have Figma frames (S9-30); the other screens of step 7 stay without one (Handoff §5.3). `pa-counter-statement` and `pa-file-field` are shared components the owner approved (Handoff §3.5, §3.6) | S9-30 |
| v3.1-4 | §14.3: what was taken over (UX copy, Handoff, Figma mapping) and where the proposals for TESTING and ARCHITECTURE are; this header | – |

#### Changes in v3.0 (2026-12-17)

Source: sprint 09 task S9-11 (`docs/sprints/sprint_09/S9-11_spec_v3_step7.md`); owner decisions O-S9-8 of 2026-12-17 (§0.1). No requirement of steps 0 – 6 changes its behaviour.

| # | Change | Driver |
|---|---|---|
| v3.0-1 | FA-18 „P1 outline“ is replaced by **FA-18 Reporting and moderation** (`R-MOD-01` – `-18`), **FA-19 Counter-statements** (`R-CST-01` – `-09`), **FA-20 Conformance report** (`R-REP-01` – `-10`) and **FA-21 Advice note and external directories** (`R-ADV-01`, `R-EXT-01` – `-03`). `R-P1-01` – `-06` stay as umbrella IDs (table before FA-18) | SD4, SD36; O-S9-8 I2 |
| v3.0-2 | The states of an entry and of a counter-statement with every transition, who triggers it and what each party sees (FA-18 „States“). The chain of MOD-01 gains the reinstatement, the case a moderator opens without a report and the withdrawal from every state | O-S9-8 K2, B9 – B17 |
| v3.0-3 | New screens and dialogs: S90 „Eintrag melden“, S91 „Stellungnahme schreiben“, S82 „Meldungen“, S83 „Fall“, S84 „Andere Verzeichnisse“, S54 „Mein eingeschränkter Eintrag“; S53, S34, S32, S41, S42, S55 step 2, K2 and S40 gain the parts named in FA-18 – FA-21 | O-S9-8 I2 |
| v3.0-4 | §7.2: limits for the description of a report, the reason of a decision, the text of a counter-statement, the name of another report format, the uploaded file and the configured external directories | O-S9-8 A5, C20, D3, F1, F2, F4 |
| v3.0-5 | §7.3: the row „Reports, counter-statements (P1)“ becomes three policies with their 🔧 defaults (content report, counter-statement, attachment upload) | O-S9-8 A6, D3 |
| v3.0-6 | §7.6: six message types of step 7; which of them are ⚖️ texts | O-S9-8 E1 – E3 |
| v3.0-7 | §8.6: problem types `own-content`, `report-exists`, `statement-exists`, `statement-not-offered` | FA-18, FA-19 |
| v3.0-8 | §8: new contracts §8.33 – §8.39; §8.4, §8.12, §8.13 – §8.17, §8.20, §8.21, §8.26 – §8.28 gain a paragraph „v3.0“ each | FA-18 – FA-21 |
| v3.0-9 | R-SET-04 „Hoher Kontrast“, R-DIR-02 „Mit Konformitätsbericht“, R-ENT-02 (K2 with the report), R-VEN-08 (upload) and R-CTR-05 (restricted items) name their step-7 requirement | O-S9-8 F9, G4 |
| v3.0-10 | §10 and §11 name the new feature areas; §12 the release prerequisite for the ⚖️ texts of step 7 | v3.0-1 |
| v3.0-11 | §13: O-4 extended by the legal questions of step 7; new open questions O-40 – O-45; issues #488 and #544 decided (SD37) | O-S9-8 C23, C24 |
| v3.0-12 | References only: „SPEC_v3“ as a future document is gone from §5, §6, §7.3, §11 and §12 (SD4 in §0 keeps its wording as the decision of 2026-10-15); this header | – |
| v3.0-13 | §14.3: what TESTING, ARCHITECTURE, the UX copy, the Handoff and the Figma mapping take over from v3.0 | – |

---

## 0. Decisions for this spec (owner, 2026-10-15)

| # | Topic | Decision |
|---|---|---|
| SD1 | Output | Markdown, `claude/SPEC_v1.md` in the project knowledge, later `docs/SPEC_v1.md` in the repository; English |
| SD2 | Structure | Feature areas grouped by persona; each with user stories, requirements, acceptance criteria and references; mapping to migration steps 0–7 (§11) |
| SD3 | Acceptance criteria | Given/When/Then for stateful flows, checklists otherwise; reference other documents by ID instead of copying |
| SD4 | P1 depth | Short specification only (FA-18); details in SPEC_v3 at the start of sprint planning for migration step 7 |
| SD5 | Success metrics | PRD indicators without target values; targets after the pilot. Final usage-event list in §9 |
| SD6 | Priority terms | „A – Mindestanforderung“, „B – Bewertungskriterium“, „Hinweis“ used as **provisional** (O-14 stays open) |
| SD7 | Staleness note | Threshold **18 months** (closes O-15 / UX-O8) |
| SD8 | Rating-level explanations | Used as **provisional**; review stays open (O-16 / UX-O19 / H13) |
| SD9 | Field lengths | Handoff §8.2 proposals adopted (§7.2) (closes H6) |
| SD10 | API shapes | `excludedBy[]`, `appTypesWithoutCriteria[]` and the filter-options response are fixed in §8.1 (closes O-8) |
| SD11 | Dark theme | **In v1 from the start** (P0). Requires a dark scheme in Figma and an accessibility review before release (§7.5, H3 changed) |
| SD12 | Personal settings | v1: language (UI German only), appearance (system / light / dark, follows S11), reduced motion, contrast „wie im System“. „Hoher Kontrast“ follows when H2 is designed and reviewed (target: before the pilot). No text-size setting (browser zoom) |
| SD13 | E-mail | Existing e-mail service **Lettermint** (EU, transactional) is used; e-mail address confirmation at registration is part of v1 (§7.6) |
| SD14 | Personal data export | JSON file (§8.4) |
| SD15 | Share links | Expiry required, default 90 days, maximum 1 year (🔧 `ShareLinks:DefaultExpiryDays`, `ShareLinks:MaxExpiryMonths`; v2.40, v2.41) |
| SD16 | Criteria suggestion contact | Configurable placeholder until the address or form exists (O-6 stays open) |
| SD17 | Legal pages | Imprint, privacy notice, accessibility statement as static pages (P0); content supplied by WERTE.IT, outside this spec |
| SD18 | Pilot date | None yet; phasing without dates (§12) |
| SD19 | Supported browsers (2026-10-19, closes O-S4) | Proposal of §7.4 adopted: two latest major versions of Chrome, Edge, Firefox, Safari (desktop); Safari on iOS and Chrome on Android, current and previous major version |
| SD20 | Catalog maintenance (2026-10-19, closes O-S1) | Releases from data files with CLI import (R-ADM-01); **no catalog-editor UI for now** — may be reconsidered as P1/P2 if the project team is to maintain the catalog itself |
| SD21 | Removing candidates (2026-10-19, closes O-S3) | Part of v1 (R-CAN-09); a published entry from the removed candidate stays published |
| SD22 | Product-identity administration (2026-10-19, closes O-S2) | Minimal admin pages as proposed (R-ADM-02); the owner (Philipp) holds the `PlatformAdmin` role in operation |
| SD23 | 🔧 default values (2026-10-19, closes O-S6) | All proposed defaults adopted (password length, lockout, token and invitation lifetimes, 5 working days, 18 months, weight, rate limits §7.3); they stay configurable; the anonymous-export limit is reviewed after the pilot (UX-O11) |
| SD24 | 🔧 log retention (2026-10-29, v2.1) | Log entries are deleted after **90 days** 🔧, configurable (`AppLoggingSettings:Retention:RetentionDays`) like the defaults of SD23. How often the job runs is an operations setting, not a 🔧 value |
| SD25 | Plural forms (2026-11-02, v2.2, closes UX-O9) | A text with a count has up to three keys: `<key>` = plural, `<key>.one` = singular, optional `<key>.zero` = count 0; the client picks one with `Intl.PluralRules` of the current language (pipe `translatePlural`). No ICU MessageFormat: no new dependency, no `'unsafe-eval'` in the Content Security Policy, the `{{…}}` placeholders stay. In the nested `de.json`, `.one` and `.zero` are property names with a dot next to the base key |
| SD26 | 🔧 backup retention (2026-11-23, v2.68; owner decision S6-29 D2 (a)) | A nightly dump is kept for **14 days** 🔧, configurable (`BACKUP_RETENTION_DAYS`). The time of the nightly run is an operations setting, not a 🔧 value. A deleted account stays in the dumps until they expire, and a restore brings it back: how to handle that is open for the legal review (⚖️, `TECHNICAL.md` §1.4) |

**Proposals of v1** (catalog maintenance without an editor UI, minimal administration screens for product identities, removal of candidate products, supported browsers, 🔧 defaults) were confirmed by the owner on 2026-10-19 as SD19–SD23; none is open any more.

### 0.1 Decisions for v3 (owner, 2026-12-17; O-S9-8)

The owner decided the 40 questions and four contradictions of round 1 of task S9-11 „as proposed“ (`docs/sprints/sprint_09/S9-11_spec_v3_step7.md` lists each with its options). The labels in brackets are those of that list. A rule marked ⚖️ is the default until the legal review (O-4) answers; it is built as written.

| # | Topic | Decision |
|---|---|---|
| SD27 | Reporting (A1 – A8) | Signed-in users with a confirmed address report ⚖️. Reportable: test-result entries of both channels, experience reports, counter-statements — not display names (O-37). The action sits on S42 and on every experience-report card of S41. One reason from a fixed list of five ⚖️ and a required description (≤ 2 000). One open report per user and item; never one's own item; 10 per day per user 🔧. The reporter gets a confirmation on the screen without a deadline ⚖️ and one e-mail with the outcome, without the moderator's reason. Nobody sees who reported — not the author, not the public, not the moderator's screens ⚖️ (retention) |
| SD28 | States and visibility (K2, B9 – B17) | The transitions of FA-18 „States“. A reported entry stays visible without any marker and its author is not told ⚖️. A **restricted** entry is public exactly like a withdrawn one (404, not counted, not found). Its author sees the status with the moderator's reason and can read the entry under a notice; may withdraw it and publish a new version, which stays restricted. No appeal form: the decision e-mail names a 🔧 contact address ⚖️. A restriction covers one entry or one counter-statement, never a product identity. A moderator's withdrawal of an experience report is final and keeps the content as the record ⚖️ |
| SD29 | The moderator (C18 – C22) | The role `Moderator` is granted by `roles grant` (R-ADM-03) and has a policy of its own; `PlatformAdmin` does not moderate without it. No technical block on a case about one's own item. Every decision needs one reason (≤ 2 000), stored in the log and sent to the author, never public ⚖️. One e-mail to a 🔧 address when an item gets its first open report. One decision closes every open report of the item |
| SD30 | Counter-statements (K1, K3, K4, D1 – D7) | UI term **„Stellungnahme“** ⚖️ (not „Gegendarstellung“). On entries of „Unabhängige Angaben“ only — test results and experience reports. By any vendor or auditor profile (TEN-07) of an account with a confirmed address, never the entry's own profile, with a required declaration ⚖️. One per profile and entry, ≤ 2 000 characters, not editable, withdrawable, then one new one; 5 per day 🔧. Reportable, removable by a moderator. Shown directly under its entry, never counted, no replies. Public only while its entry is; none can be posted on a hidden entry. Journey J6 therefore runs: report → restrict → the public gets 404 and the author sees the notice → reinstate → a vendor posts a statement → both visible |
| SD31 | E-mails (E1 – E3) | The six message types of §7.6. No receipt for a report, nothing to the author about a report that changed nothing. A failed send never undoes the decision. Every decision e-mail is a ⚖️ text; the two notifications („new case“, „statement posted“) are worded normally |
| SD32 | Conformance report (F1 – F10) | `.pdf`, `.odt`, `.docx`, checked by extension, MIME type and file signature; 10 MB 🔧. An uploaded file **or** an `https://` link. Format from a fixed list, report date required; one report per entry version. Updating offers keep, replace or remove. A required rights confirmation with a file ⚖️. Hidden with its entry at once; the file stays in the store ⚖️ (how long). Public download from a separate origin as an attachment. K2 shows format, date, age and the link; „Mit Konformitätsbericht“ finds a product with one visible entry whose current version has a report and meets every other filter. The file field is a new pattern of the Handoff (owner's OK with the Handoff list of round 2) |
| SD33 | Advice note and external directories (G1 – G3) | The note stands with the empty result of S40 and of S32's dialog „Produkt aus dem Verzeichnis übernehmen“; its link is one 🔧 address the API serves; the note is hidden while the address is empty. External directories are a 🔧 list (name, address, description) the API serves, shown in a dialog opened from S32's menu „Produkt hinzufügen“; the menu item is hidden while the list is empty |
| SD34 | „Hoher Kontrast“ (G4) | Stays „on arrival“ of the design (H2): nothing is built before it. Then the option is enabled on S60, the API accepts `high`, „wie im System“ follows `prefers-contrast: more`, in both appearances; forced-colours mode is untouched |
| SD35 | Account deletion and data export (H1, H2) | A deleted account's reports stay without the reporter, its counter-statements are withdrawn, the log keeps its actions as a moderator ⚖️. The personal data export gains the user's own reports and counter-statements |
| SD36 | Shape of v3 (I1, I2) | A new file without the change tables of v2; four feature areas with `R-MOD-`, `R-CST-`, `R-REP-`, `R-ADV-`/`R-EXT-`; `R-P1-01` – `-06` stay as umbrella IDs |
| SD37 | Two tabs (C23, C24) | #488: after a 403 the client asks the session probe again and takes over the roles it answers. #544: a signed-out tab takes the session of another tab over silently and keeps its anonymous draft |
| SD38 | ⚖️ texts of step 7 | A text that needs the legal review gets its key and its place now and **no wording**: the UX copy carries a marker instead — the sentence „Text folgt nach der rechtlichen Prüfung.“ with the placeholders of the later text (v3.1-2) —, and the release check refuses a build that still shows one (R-MOD-17) |

**Filled in while writing v3.0 and confirmed by the owner on 2026-12-17, „as written“ (v3.1-1)** (round 1 did not ask them; each is marked „(N*n*)“ where it is used and listed in the protocol): N1 a profile may post a new statement after a moderator removed its earlier one; N2 a moderator opens an unreported entry from S42 or the report card; N3 the author's view of a restricted item is a page of its own (S54); N4 the release check for ⚖️ markers (SD38); N5 the declaration of a counter-statement and the rights confirmation of a file are required and not stored, as the consent confirmation of Flow E; N6 a moderator's screens show no consent record; N7 the author of an experience report a moderator withdrew can still withdraw the consent, which purges the text.

---

## 1. Problem statement

Procuring organisations — public bodies and private companies — still buy software that employees with disabilities cannot use, and those employees then leave. Buyers lack orientation (which criteria apply to my purchase?), understandable criteria (EN 301 549 / BITV are written for specialists), product knowledge (which products meet them?) and a way to carry requirements into a tender (PRD §2). The existing *Standardanforderungskatalog des Bundes* offers filtering and export, but no prioritisation by use case, no plain-language criteria and no shared product knowledge (PRD §3). Without ProcureAccess, accessibility requirements stay generic or missing in tenders, and every organisation evaluates products alone.

## 2. Goals

From PRD §5; the column "Verified by" says how this spec makes each goal checkable.

| # | Goal | Verified by |
|---|---|---|
| G1 | Buyers without prior knowledge find the prioritised criteria for their case within a short time | FA-04/FA-05 without account; J1 completes keyboard-only (A11Y-02); usage events §9; pilot feedback |
| G2 | Tender teams take criteria into the tender documents without significant rework | XLSX export spec §8.3; EXP-01–07; manual check of the export with a screen reader (TESTING §7.2) |
| G3 | A growing base of shared product statements (Kanal 1 + Kanal 2) without a central product database | FA-10, FA-13, FA-14; counted per §9 |
| G4 | At least one pilot with a cooperation partner validates the prioritisation logic | Stored `ResolvedLevel` vs. overrides (`ARCH §5.3`, CAT-08); staging environment (`ARCH §10.2`) |
| G5 | The tool meets the requirements it promotes, also on smartphones (mobile-first) | §7.4, §7.5, FA-03; A11Y-01–07; no open `a11y`+`blocker` issue at release |

## 3. Non-goals

PRD §6 applies unchanged (no audit/certification tool and no overall verdict; no generic vendor tool; no central product database maintained by WERTE.IT; no ISO 9241 in the catalog; no DIN EN 17161). Additional non-goals for v1 of this spec:

| Non-goal | Why |
|---|---|
| English user interface | UX copy §0: English texts follow later; API already honours `Accept-Language` (API-06) so nothing blocks it |
| Text-size setting | Browser zoom up to 400 % is supported (§7.4); a second mechanism adds test effort without benefit |
| Share links for projects | D7; criteria lists only |
| Carrying assessments over to a newer catalog release | O-13; v1: new project (ARCH §5.4) |
| Catalog editor user interface | SD20 (FA-17): releases are prepared as data files in the repository and imported; a handful per year does not justify a UI for a solo maintainer |
| Verification of vendor and auditor profiles | Depends on legal review §16.2.7; hook prepared (`ARCH §16.2.7`) |
| Real-time collaboration, offline mode, public write API | `ARCH §3.3` |
| Deleting procurement projects | Projects are archived via status (R-PRJ-05); deletion follows with the data-retention rules of the legal review |

## 4. Personas and terms

Personas: PRD §4 (Einkäuferin, ausschreibungsverantwortliche Person, Anbieter/Prüferin, Menschen mit Behinderung als Beitragende). Additional operational roles used in this spec: **Organisation roles** Owner/Editor/Reader (UI: Verwalten/Bearbeiten/Lesen), **Platform roles** `PlatformAdmin`, `CatalogEditor`, `Moderator` (`ARCH §9.1`). UI terms: UX copy §2 (binding). Internal terms (Kanal 1/2, Workspace, Konfiguration, Release, Kandidat) never appear in the UI (UX copy G10).

## 5. Scope overview

"Acc." = account requirement: ✗ none · ✓ account · ✓O account and organisation. "Step" = migration step in `ARCH §12` in which the feature is built.

| FA | Feature area | Persona | Screens | Flow | Acc. | Prio | Step |
|---|---|---|---|---|---|---|---|
| FA-01 | App shell, navigation, legal pages, error pages | all | S00, S04, S80, legal pages | – | ✗ | P0 | 1–3 |
| FA-02 | Account, sign-in, session, e-mail | all | S01–S03, S61, login overlay, session warning | – | ✗/✓ | P0 | 3–4 |
| FA-03 | Personal settings and appearance (incl. dark theme) | all | S60 | – | ✓ (theme also ✗) | P0 | 1, 3 |
| FA-04 | Criteria configurator | buyers | S10 | A | ✗ | P0 | 2 |
| FA-05 | Criteria list and export | buyers, tender teams | S11, S13 | A1 | ✗ | P0 | 2 |
| FA-06 | Saved lists, sharing, new list for a newer release | buyers | S12, S14, S15, S16 | A2 | ✓O (S16 ✗) | P0 | 3 |
| FA-07 | Organisations and members | buyers | S20, S21 | – | ✓ | P0 | 3 |
| FA-08 | Procurement projects | buyers | S30, S31, S32 | B | ✓O | P0 | 5 |
| FA-09 | Products in a project: evidence and assessment | buyers | S33, S34, S34a, S34b, S37 | B | ✓O | P0 | 5 |
| FA-10 | Publication from a project | buyers | S35, S36 | B | ✓O | P0 | 6 |
| FA-11 | Product directory search | all | S40 | C | ✗ | P0 | 6 |
| FA-12 | Product page and entry detail | all | S41, S42 | C | ✗ (compare ✓O) | P0 | 6 |
| FA-13 | Contributor profiles, experience reports, my contributions | contributors | S50, S51, S52, S53 | D | ✓ | P0 | 6 |
| FA-14 | Test-result publication by vendors and auditors | vendors, auditors | S55 | E | ✓ | P0 (report upload P1) | 6 |
| FA-15 | Criteria suggestion (external channel) | all | S70 | – | ✗ | P0 | 2 |
| FA-16 | Usage events for the success metrics | – | – | – | – | P0 | 1–6 |
| FA-17 | Operation and administration (catalog releases, product identities) | operators | admin pages | – | platform roles | P0 | 2, 6 |
| FA-18 | Reporting and moderation | all; moderators | S90, S82, S83, S54 (and parts of S41, S42, S53, S34, S32) | – | ✓ (S82, S83: platform role `Moderator`) | P1 | 7 |
| FA-19 | Counter-statements („Stellungnahmen“) | vendors, auditors | S91 (and parts of S41, S42, S53) | – | ✓ (reading ✗) | P1 | 7 |
| FA-20 | Conformance report (VPAT/ACR): upload, K2, filter | vendors, auditors; all | S55 step 2, K2, S40 | E, C | ✓ (reading and download ✗) | P1 | 7 |
| FA-21 | Advice note of WERTE.IT, external product directories | buyers | S40, S32, S84 | – | ✗ / ✓O | P1 | 7 |

---

## 6. Feature areas

Every feature area lists user stories, requirements with priority and acceptance criteria, and references. Requirements apply on every viewport width from 320 px (mobile-first, Handoff §2) and in light and dark appearance (§7.5, FA-03) unless stated otherwise.

### FA-01 App shell, navigation, legal and error pages

**User stories**
- US-SHL-01 — As any user, I want to reach every part of the tool by keyboard and screen reader, starting with a skip link, so that I can work without a mouse.
- US-SHL-02 — As any user on a smartphone, I want a compact menu, so that the navigation does not cover the content.
- US-SHL-03 — As a visitor, I want a start page that tells me what I can do without an account, so that I find the right entry point.
- US-SHL-04 — As a member of several organisations, I want to switch the active organisation, so that I see the lists and projects of the right team.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-SHL-01 | P0 | Page structure and landmarks per Handoff §2.1 and §7 | ☐ skip link `shell.skipLink` is the first focusable element and moves focus to `main#main` ☐ one `h1` per page ☐ `nav` with `shell.nav.label` ☐ A11Y-01 passes on every page |
| R-SHL-02 | P0 | Header `pa-header` with three states (Anonymous, SignedIn, SignedInNoOrg) and the compact layout below 600 px (Handoff §3.1); *as built (v2.31-2, S5-18):* „Projekte“ with the projects screens; *v2.98-2 (S8-18b):* „Beitragen“ to S53 after „Produkte“ in every state | ☐ „Projekte“ and the organisation display appear only with a membership ☐ active item carries `aria-current="page"` and the 3 px bottom border ☐ compact menu: `aria-expanded`, focus moves to first item, Esc closes and returns focus to „Menü“ |
| R-SHL-03 | P0 | Organisation switch for users with more than one membership (`shell.org.switch`) | **Given** a user with memberships in A and B **When** they switch to B **Then** lists, projects and the compare select show only B's data (TEN-01), the choice persists for the session, and the current page reloads its data · *as built (v2.31-3, S5-18):* the switch and the active organisation; the session is the page's memory (a reload starts from the first by name); each list joins with its screen · *v2.88 (S8-05):* outside S21 the switch is announced with `shell.org.switched` |
| R-SHL-04 | P0 | Route change: page title from `pageTitle.*` via `shell.pageTitle`, focus on H1, announcement (A11Y-03) | ☐ title is most-specific-first (UX copy §5.16) ☐ dialogs do not change the title |
| R-SHL-05 | P0 | Start page S04 (Handoff §5.3) | ☐ four cards `home.card.*`, then link `home.card.vendor.text` → S55, then `home.disclaimer` ☐ no card requires an account to open |
| R-SHL-06 | P0 | Footer with `shell.footer.*` links (imprint, privacy, accessibility statement, source code, WERTE.IT, „Kriterium vorschlagen“) | ☐ links wrap on narrow screens ☐ legal pages reachable without account |
| R-SHL-07 | P0 | Legal pages as static routes `/impressum`, `/datenschutz`, `/barrierefreiheit` (SD17) | ☐ content is loaded from versioned Markdown files in the repository (`CLIENT/CLIENT.ProcureAccess/content/legal/*.de.md`, O-S6-6 (a), v2.69-3), rendered as accessible HTML with real headings ☐ missing content shows a visible placeholder in non-production environments and fails the production build (so the site never goes live without them) |
| R-SHL-08 | P0 | Error pages S80 for 404, 403, 500 (`errors.*`) and the offline notice | ☐ foreign resources return 404, not 403 (TEN-03) ☐ page title = H1 ☐ `errors.home` button |
| R-SHL-09 | P0 | Loading, empty and system states per Handoff §6.2–§6.5 | ☐ `mat-progress-bar` + one `common.loading` announcement ☐ no skeleton screens ☐ empty states are text + one action |
| R-SHL-10 | P0 | Every page usable at 320 px CSS width and 400 % zoom without horizontal page scrolling (Handoff §2.2) | ☐ A11Y-09 for the pages of the new shell and every rebuilt screen; legacy screens: manual check per TESTING §7.2 ☐ DOM order = visual order |

### FA-02 Account, sign-in, session and e-mail

**User stories**
- US-AUTH-01 — As a buyer, I want to create an account with e-mail and password, so that I can save lists and work in projects.
- US-AUTH-02 — As a user, I want to confirm my e-mail address once, so that password resets and invitations reach me.
- US-AUTH-03 — As a user who forgot the password, I want to reset it by e-mail without the tool revealing whether an account exists.
- US-AUTH-04 — As a user whose session ended, I want to sign in again without losing what I typed (WCAG 2.2.1).
- US-AUTH-05 — As a user, I want to be warned before my session ends and to extend it.
- US-AUTH-06 — As a user, I want to download my data and delete my account.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-AUTH-01 | P0 | Registration S02 with e-mail, password, privacy acknowledgement (`auth.register.*`) | ☐ password: at least 12 characters 🔧, no composition rules, maximum 128 ☐ duplicate e-mail gives the same success page as a new one (no account enumeration); the existing account owner receives an e-mail „already registered“ instead ☐ validation per §7.1 |
| R-AUTH-02 | P0 | E-mail confirmation (SD13) | **Given** a new account **When** registration succeeds **Then** `auth.register.success` is shown and a confirmation e-mail is sent (§7.6) · **Given** an unconfirmed account **When** the user signs in **Then** sign-in succeeds, but saving, creating organisations, accepting invitations and publishing are blocked with a notice and a „resend“ action until the address is confirmed (SD13) · confirmation link valid 24 h 🔧, single use |
| R-AUTH-03 | P0 | Sign-in S01 in the named `login` outlet; `auth.login.reasonSave` when coming from „Liste speichern“; draft kept (`auth.login.draftKept`) | ☐ `auth.login.error.invalid` does not name the wrong field ☐ lockout after 5 failed attempts for 15 minutes 🔧 (Identity lockout); a locked account answers like a wrong password, and S01 shows `auth.login.error.invalid` plus a fixed lockout note with every refused sign-in (new key, UX copy with S5-13b; v2.23, #319 decided) ☐ J1 second part passes |
| R-AUTH-04 | P0 | Password reset S03 (`auth.reset.*`) | ☐ same response for known and unknown addresses ☐ link valid 2 h 🔧, single use ☐ success ends all other sessions (SEC-08) |
| R-AUTH-05 | P0 | Session model per `ARCH §9.1` (Identity cookie, antiforgery, 30 min idle, 8 h absolute) | SEC-01, SEC-02, SEC-03, SEC-07, SEC-08, SEC-09, OPS-04 |
| R-AUTH-06 | P0 | Session warning dialog (Handoff §5.3) | **Given** 5 min before the earlier limit **When** the idle limit is next **Then** the alertdialog shows `shell.session.warning.body` with focus on `.stay`; choosing it calls `POST /auth/session/extend` and announces `shell.session.extended` · **When** the absolute limit is next **Then** `shell.session.warning.absolute` without the extend button · A11Y-04 |
| R-AUTH-07 | P0 | Login overlay after 401 (`ARCH §8.3`) | **Given** an expired session and unsaved input **When** the user triggers a request **Then** the overlay opens without navigation, after sign-in the request is retried, the input is still there and `shell.session.restored` is announced · closing the overlay leaves the user signed out on the same page · J5 · *v2.88 (S8-05):* another account signed in in another tab ends the page with the notice `shell.session.otherAccount` (`ARCH` C225) · *v3.0 (SD37; #544, built with step 7):* a tab that is signed out takes the session over silently when another tab signs in — the header shows the signed-in state, the page and an anonymous draft stay as they are, nothing is announced; *(#488):* after a 403 the client asks the session probe again and takes over the platform roles it answers (R-MOD-06) |
| R-AUTH-08 | P0 | Sign-out (`shell.nav.logout`) | ☐ cookie cleared, new antiforgery token, in-memory stores cleared (except the anonymous configurator draft is also cleared) ☐ focus to H1 of the start page |
| R-AUTH-09 | P0 | Personal data export S61 (SD14) as JSON (§8.4) | ☐ download contains only the user's own data as defined in §8.4 (PRV-07) ☐ generated synchronously, `Cache-Control: no-store` ☐ never contains other users' identities or `UserContributorLink` beyond the user's own profiles · *v2.105 (S8-24): `contributions` built, the criteria met in full* |
| R-AUTH-10 | P0 | Account deletion S61 (`account.delete.*`) ⚖️ | **Given** a user who is the only Owner of an organisation with other members **When** they delete the account **Then** deletion is refused with a message naming the organisation (`account.delete.soleOwner`) until ownership is transferred · **Given** any other user **When** they confirm with their e-mail address **Then** credentials are removed, memberships removed, contributor profiles detached and anonymised, their visible entries are withdrawn, experience reports are purged (PRV-10), other sessions end (SEC-08) · an organisation whose last member leaves this way is deleted with its lists and projects; published entries from it remain under their (anonymised) profile only if they were not published by this user (PRV-06 stays conditional on the legal review) · *v2.45: server part built for memberships, organisations, lists, share links, settings and credentials (§8.13, S5-28a); profiles, entries, reports and projects join with their steps; S61 built in S5-28b (v2.46); the projects of an organisation that ends are deleted since v2.57 (S6-25)* · *v2.105 (S8-24): profiles, entries and reports built as §8.13 says — every entry under the user's profiles withdrawn, reports purged, the profiles linked to no account; „anonymised“ ⚖️ stays with the legal review (O-4)* · *v3.0: what step 7 adds to an account — its reports, counter-statements and actions as a moderator — R-MOD-16* |

### FA-03 Personal settings and appearance

**User stories**
- US-SET-01 — As a user sensitive to motion, I want to reduce animations, so that the tool is comfortable to use.
- US-SET-02 — As a user who prefers a dark screen, I want the tool in a dark appearance that follows my system or my choice.
- US-SET-03 — As a user, I want my settings on every device.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-SET-01 | P0 | Settings page S60 with: language (only „Deutsch“ selectable in v1), appearance (system / hell / dunkel), motion (system / reduziert), contrast (only „Wie im Betriebssystem eingestellt“ until H2 is done) | ☐ saved in `UserPreferences`, applied on every device after sign-in (A11Y-06) ☐ change takes effect without reload and announces `settings.saved` ☐ no text-size setting (SD12) |
| R-SET-02 | P0 | Appearance without an account | ☐ anonymous users follow `prefers-color-scheme` and `prefers-reduced-motion` ☐ a signed-in user's explicit choice overrides the system preference ☐ no browser storage is required for this (works with storage blocked) |
| R-SET-03 | P0 | Dark theme (SD11) — implementation per §7.5 | ☐ every screen and component of the Handoff renders in both appearances ☐ A11Y-01 runs on each journey state in both appearances (A11Y-08) ☐ release blocked until the dark scheme is designed in Figma and has passed an accessibility review (O-S5) |
| R-SET-04 | P1 | „Hoher Kontrast“ option (SD34; O-S9-8 G4) | ☐ nothing is built before H2 (design + review); target before the pilot ☐ then: `settings.contrast.high` is offered on S60 and `PUT /api/v1/account/preferences` accepts `contrast: "high"` (§8.12) ☐ „Wie im Betriebssystem eingestellt“ follows `prefers-contrast: more`, for anonymous users too (R-SET-02) ☐ the high-contrast values exist for the light and the dark appearance, as tokens only (§7.5) ☐ forced-colours mode of the system is untouched: the browser's colours win ☐ A11Y-08 gains the high-contrast runs with the design |

### FA-04 Criteria configurator (S10)

Flow A, `ARCH §4.4`, §5.1; Handoff §5.4; Kriterienkatalog §2–§3.

**User stories**
- US-CON-01 — As a buyer without prior knowledge, I want to answer up to four questions about my purchase, so that I get the criteria that matter for it.
- US-CON-02 — As a buyer, I want to see why an option is not available instead of it silently missing.
- US-CON-03 — As a buyer, I want to change an earlier answer and be told what was reset.
- US-CON-04 — As a buyer on a smartphone, I want a searchable list for the use case that stays visible above the keyboard.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-CON-01 | P0 | Four steps in fixed order (use case → app types → product parts → test types), linear stepper; below 600 px the text line `criteria.select.stepLabel` | CFG-03, CFG-04, CAT-11 ☐ step headers are display-only (`aria-current="step"`) ☐ „Weiter“ validates on click (`criteria.select.error.*`) |
| R-CON-02 | P0 | Step 1: searchable single choice from active `UseCaseTemplate`s plus „Keiner davon passt“ always last | CFG-03, CAT-18 ☐ match count announced (`criteria.select.step1.matches`) ☐ combobox behaviour on the on-screen keyboard per Handoff §2.2 |
| R-CON-03 | P0 | Step 2: multi-select of the eight app types with hints for offen/geschlossen | ☐ at least one required (`criteria.select.error.noAppType`) |
| R-CON-04 | P0 | Step 3: multi-select of product parts; Basisfunktionalität checked and `aria-disabled`; toggle „Erklärungen anzeigen“ (default off) shows catalog explanations | CFG-03 |
| R-CON-05 | P0 | Step 4: optional multi-select of the five test procedures with link `testType.link` | CFG-04 ☐ each choice later adds one „Geprüft nach …“ criterion (CAT-16) |
| R-CON-06 | P0 | Exclusions from the catalog stay visible with reason (`criteria.select.excluded.*`), shape of `excludedBy[]` per §8.1 | CFG-02, CAT-12, CAT-19 |
| R-CON-07 | P0 | Changing a higher layer resets all lower layers (except Basisfunktionalität) with the notice `criteria.select.reset.*` | CFG-01 · **Given** steps 1–4 filled **When** the user changes the use case via „Ändern“ **Then** steps 2–4 are empty (step 3 keeps Basisfunktionalität), the attention notice is shown with `role="status"`, focus does not move, and the notice disappears with the next selection |
| R-CON-08 | P0 | „Bisherige Auswahl“ row from step 2 on, with „Ändern“ per layer | ☐ `criteria.select.summary` ☐ „Ändern“ carries the layer name via `aria-describedby` |
| R-CON-09 | P0 | Draft state lives only in `withConfigurator()` in memory (works anonymously; never written to browser storage) | ☐ FE unit test asserts no storage write ☐ reload loses the draft; S11 says so (`criteria.list.draftNote`) |
| R-CON-10 | P0 | „Kriterienliste anzeigen“ loads S11 for the selection; the server validates the selection again | CAT-11, CAT-12 ☐ a `CriteriaListShown` usage event is written once per complete selection shown (§9) |

### FA-05 Criteria list and export (S11, S13)

Flow A1, `ARCH §4.4`, §5.1; Handoff §5.1 S11, S13, §5.5.

**User stories**
- US-LST-01 — As a buyer, I want to see each criterion in plain language with its priority and the reason for it, so that I can judge whether it fits.
- US-LST-02 — As a buyer, I want to remove criteria, change priorities and add notes, so that the list fits my procurement.
- US-LST-03 — As a tender lead, I want to download the list as an Excel file without an account, so that I can put it into the tender documents directly.
- US-LST-04 — As a buyer, I want to read the full BIT inklusiv texts of a criterion, so that I understand what is required and how it is tested.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-LST-01 | P0 | List of criterion cards (compact + detail panel) per Handoff §5.5 | ☐ titles are H2, detail sections H3 ☐ detail texts are verbatim catalog content (`CriterionProcedureText`) with source line ☐ several procedures → tabs inside the panel ☐ each criterion has an anchor `#k-<number>` |
| R-LST-02 | P0 | Priority K5 with rationale, matched rule and source; „Empfehlung des Projektteams“ always present | CAT-01, CAT-02, CAT-14 ☐ in S11, rationale is the first detail section (`showRationaleToggle=false`) |
| R-LST-03 | P0 | Priority override per criterion via K5 menu; recommendation remains visible; reset | CAT-08 ☐ `criteria.priority.changed` announced ☐ B shows weight 🔧 (default from `PriorityRecommendation.Weight`, editable 1–10; the range from §8.11 since v2.39) |
| R-LST-04 | P0 | Include/exclude per criterion; excluded cards stay in the list (`surface-container-low`, „Nicht in Ihrer Liste“) | ☐ live counter `criteria.list.status.count` ≤ 1 announcement/s ☐ filter „Nur aufgenommene Kriterien anzeigen“ |
| R-LST-05 | P0 | Note per criterion (≤ 1 000 characters, §7.2) | ☐ `criteria.item.note` ☐ length error per §7.1 |
| R-LST-06 | P0 | Search (debounce 300 ms, client-side over the loaded release) and priority filter | ☐ `common.results.shown` announced ☐ `criteria.list.emptyFilter` |
| R-LST-07 | P0 | „Geprüft nach …“ cards for selected test types: priority B, deselectable, exported, short detail panel | CAT-16, CAT-17 (never counted) |
| R-LST-08 | P0 | Empty state for app types without criteria (`criteria.list.noCriteriaFor`) | CAT-20 |
| R-LST-09 | P0 | Notices: `criteria.list.priorityNote` always; `criteria.list.draftNote` when anonymous; `criteria.list.projectCopy` for a project list (no „Auswahl ändern“, no share button) | ☐ notices are not dismissible |
| R-LST-10 | P0 | Action bar: „Liste speichern“, „Liste exportieren“; sticky from 600 px width and height, in flow below | ☐ `scroll-padding-bottom` so focus is never covered (WCAG 2.4.11) ☐ on S11 `criteria.list.unsaved` under the counter (v2.39) |
| R-LST-11 | P0 | Export dialog S13: XLSX (default) or CSV, scope text, release note, anonymous note, legal note ⚖️ | ☐ initial focus on selected radio ☐ errors in the dialog with retry (`criteria.export.error.*`, `errors.rateLimit`, `criteria.export.outdated`) ☐ success announces `criteria.export.success` and closes ☐ a note over 1 000 characters: `criteria.export.noteTooLong` and „Zur Notiz“ to that note, no request (v2.39) |
| R-LST-12 | P0 | Anonymous export `POST /api/v1/exports` and saved export `POST /configurations/{id}/exports`; file format per §8.3 | EXP-01–EXP-07 ☐ rate limit per §7.3 |
| R-LST-13 | P0 | „Kriterium vorschlagen“ link at the end of the list (FA-15) | ☐ wraps as a link (`criteria.list.suggest`) |
| R-LST-14 | P0 | Older catalog release notice and „Neue Liste mit derselben Auswahl“ for saved organisation lists (D6) | CAT-22 · **Given** a saved list on release 2026.1 and active release 2026.2 **When** the user chooses `criteria.list.olderRelease.cta` **Then** a new organisation list on 2026.2 is created and opened, the old list is unchanged, and `criteria.list.copy.done` (plus `.dropped` / `.notCarried` where applicable) is shown and announced |

### FA-06 Saved lists, sharing, new list for a newer release (S12, S14, S15, S16)

Flow A2, `ARCH §5.3`, C58, C59.

**User stories**
- US-SAV-01 — As a buyer in an organisation, I want to save a list so that my team finds it again.
- US-SAV-02 — As a buyer, I want to share a list read-only with someone without an account (e.g. the legal department).
- US-SAV-03 — As a buyer, I want to revoke a share link.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-SAV-01 | P0 | Save dialog S12 with name (≤ 120) and organisation note | **Given** an anonymous user with a draft **When** they choose „Liste speichern“ **Then** sign-in opens with `auth.login.reasonSave`, and after sign-in the draft is still there and can be saved in one call · **Given** a user without organisation **Then** `criteria.save.needOrg` leads to S20 · Readers cannot save (403, button hidden) |
| R-SAV-02 | P0 | Saved lists S14: organisation lists only (project copies are not listed), sortable by name and date | ☐ `criteria.saved.empty` ☐ opening a list shows S11 with its name as H1 |
| R-SAV-03 | P0 | Editing a saved organisation list (include/exclude, priority, note) and „Auswahl ändern“ (creates the selection anew on the same list, criteria decisions carried over by key where still applicable) | ☐ shared workspace resources use ETag/If-Match (API-03); conflict → S37 |
| R-SAV-04 | P0 | Share link dialog S15: expiry date required, default today + 90 days, maximum today + 1 year (SD15) | TEN-08 ☐ token shown once, copy button, `criteria.share.copied` ☐ list of active links with revoke (`criteria.share.revoke`) ☐ project copies → no share action (409 from API) |
| R-SAV-05 | P0 | Shared list S16 `/geteilt/:token` without account | TEN-09 ☐ read-only S11 (no checkboxes, no K5 menu, no action bar) ☐ invalid, revoked or expired → `criteria.shared.invalid` (404) ☐ the shared DTO contains no organisation, user or project data |
| R-SAV-06 | P0 | Delete a saved organisation list (Owner, Editor) | ☐ confirmation dialog (`criteria.saved.delete.*`) ☐ active share links stop working ☐ project copies are unaffected (they are independent, D1) |

### FA-07 Organisations and members (S20, S21)

**User stories**
- US-ORG-01 — As a buyer, I want to create an organisation for my department, so that my team works on the same lists and projects.
- US-ORG-02 — As an Owner, I want to invite colleagues by e-mail and set their role.
- US-ORG-03 — As an invited person, I want to accept an invitation with a new or an existing account.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-ORG-01 | P0 | Create organisation S20 (name ≤ 120, type: public body / company / association); creator becomes Owner | ☐ `org.start.contributeNote` explains that contributing needs no organisation ☐ requires a confirmed e-mail address |
| R-ORG-02 | P0 | Invitations by e-mail (`org.invite.*`), valid 14 days 🔧, single use, role chosen on invitation | **Given** an Owner invites x@y **Then** an e-mail with an invitation link is sent (§7.6) and S21 shows `org.invite.pending` · **When** the recipient opens the link signed out **Then** they sign in or register and, after confirming the e-mail address, accept · an invitation for an address that differs from the signed-in account's address is rejected with a clear message (`org.invite.mismatch`) |
| R-ORG-03 | P0 | Members page S21: list members with role; Owner changes roles, removes members, revokes pending invitations | ☐ the last Owner cannot be demoted or removed and cannot leave (409, message, new key) ☐ a removed member loses access immediately (next request) |
| R-ORG-04 | P0 | Leave an organisation (member action) | ☐ same last-Owner rule ☐ published entries of the member stay (they belong to the contributor profile, not to the membership) |
| R-ORG-05 | P0 | Authorisation matrix Owner/Editor/Reader for all workspace and configurator endpoints | TEN-01, TEN-02, TEN-05, TEN-06 · Reader: read everything of the organisation, change nothing; Editor: create and edit lists, projects, candidates, assessments, publish and withdraw organisation entries; Owner: Editor + members and organisation settings |
| R-ORG-06 | P0 | No join requests or organisation directory | ☐ joining only by invitation (`org.join.text`) |

### FA-08 Procurement projects (S30, S31, S32)

Flow B context, `ARCH §5.4`, C47, C51, C53; Handoff S32.

**User stories**
- US-PRJ-01 — As a buyer, I want a project per procurement with its own copy of a criteria list, so that changes in one project never affect another.
- US-PRJ-02 — As a buyer, I want an overview of all candidate products with test status, assessment progress and counts, so that I see where I stand without a ranking.
- US-PRJ-03 — As a buyer, I want to adjust the project's list after assessments started, without losing assessments.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-PRJ-01 | P0 | Project list S30: name, status, number of products, last change; sort by name/date; `projects.empty` | ☐ only projects of the active organisation (TEN-01) |
| R-PRJ-02 | P0 | Create project S31: name (≤ 120), optional organisation list → project gets its own copy (`projects.create.criteria.hint`) | WSP-02 ☐ project copies of other projects are not offered |
| R-PRJ-03 | P0 | Project overview S32 per Handoff §5.1 (criteria card, product list, add-product menu) | SIG-13 ☐ counts row `projects.detail.row.counts` with seven values, label first ☐ scope row names „Geprüft nach …“ separately (`.scope.value`) ☐ the product name is the only link to S34 ☐ `projects.detail.orderNote`; no sorting by counts |
| R-PRJ-04 | P0 | Assign or replace the project's list (`PUT …/criteria-configuration`) | WSP-02 · **Given** no candidate has an assessment ≠ „Nicht eingeschätzt“ **When** a list is assigned **Then** the previous copy is replaced · **Given** at least one such assessment **Then** replacing returns 409 and the UI shows `projects.detail.criteriaLocked` instead of a replace action |
| R-PRJ-05 | P0 | Edit project name and status (Laufend / Abgeschlossen / Archiviert) | ☐ archived projects are read-only for everyone and listed under a filter „Archivierte Projekte anzeigen“ (`projects.filter.archived`) ☐ no deletion in v1 (§3) |
| R-PRJ-06 | P0 | Adjust the project copy via S11 (`projects.detail.criteria.adjust`) | WSP-03 ☐ selection layers are fixed (`criteria.list.projectCopy`) ☐ after adding criteria, `projects.detail.criteriaAdded` on return to S32 |
| R-PRJ-07 | P0 | Concurrency on project, copy, candidates | API-03 ☐ conflict → S37 |

### FA-09 Products in a project: evidence and assessment (S33, S34, S34a, S34b, S37)

`ARCH §5.4`, C46, C51, C65; Handoff S34, S34a, S34b, K6, `pa-rating-legend`.

**User stories**
- US-CAN-01 — As a buyer, I want to add a product from the directory or enter a new one, so that I can evaluate it in my project.
- US-CAN-02 — As a buyer, I want to record whether and how a product was tested, including several test evidences, so that „Geprüft nach …“ follows from facts.
- US-CAN-03 — As a buyer, I want to assess each criterion on the BIT inklusiv scale with a reason, saved automatically.
- US-CAN-04 — As a buyer, I want private notes that are never published.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-CAN-01 | P0 | Add from directory („Merken“): search like S40, choose a product → candidate with `SoftwareProductId`, name/vendor/website prefilled | ☐ `POST /projects/{id}/candidates { softwareProductId }` ☐ the same directory product can be added once per project (409 → message, new key) |
| R-CAN-02 | P0 | Create/edit candidate S33: name, vendor, website, functional summary, private section (contacts, internal notes) | PRV-01, PRV-02 ☐ name match hint `candidate.form.name.match` offers linking ☐ private section visually separated with `candidate.form.privateSection.text` |
| R-CAN-03 | P0 | Tabs as routes: Überblick (default), Prüfnachweis, Einschätzung nach Kriterien; short label below 600 px | ☐ each tab has its own page title `pageTitle.candidate` |
| R-CAN-04 | P0 | Overview S34 (Handoff §5.1) | ☐ facts only, no verdict ☐ K1 scope workspace with seven rows (SIG-13) ☐ publication card shows `candidate.published.*` or `candidate.overview.publication.none` ☐ `candidate.published.otherProfile` when the entry belongs to another profile (PUB-15) |
| R-CAN-05 | P0 | Test status tri-state (default „Nicht bekannt“) and evidence list S34a | WSP-01, SIG-03 (workspace part) ☐ evidence cards with H3, fields in fixed order, „Andere Prüfung“ requires a name ☐ duplicate procedure → `candidate.evidence.list.duplicate` ☐ switching away from „Ja“ with evidences asks `candidate.evidence.list.statusChange` ☐ a new product version updates the existing evidence of that procedure |
| R-CAN-06 | P0 | Assessment S34b: K6 per requirement criterion with allowed values only; autosave (debounce 800 ms); note per criterion (≤ 1 000) | CAT-15, CAT-17 ☐ `candidate.assessment.saved` max every 5 s ☐ default „Nicht eingeschätzt“; rows created lazily ☐ compact K6 below 600 px ☐ `candidate.assessment.unionNote` when applicable |
| R-CAN-07 | P0 | Derived „Geprüft nach …“ rows (read-only) with link to S34a | CAT-17 ☐ one row per selected procedure in catalog order ☐ never counted in progress or counts |
| R-CAN-08 | P0 | Progress, filter „Nur noch nicht eingeschätzte“, rating legend expanded until the first assessment | ☐ progress counts requirement criteria only („36 von 46“) ☐ legend state stored in settings (`withSettings()`) |
| R-CAN-09 | P0 (SD21) | Remove a candidate from a project (Owner, Editor) | ☐ confirmation dialog (`candidate.remove.*`) ☐ a published entry from it stays published; its `SourceCandidateProductId` becomes null (PRV-03); withdrawal is then only possible by the publishing profile (TEN-10) |
| R-CAN-10 | P0 | Readers see all tabs read-only (no inputs, no publish button) | TEN-05 |
| R-CAN-11 | P0 | Conflict dialog S37 on 409 for candidate, evidence or list edits; autosaved assessments use last-write-wins per criterion row (single-field rows, no If-Match) | API-03 ☐ S37 behaviour per Handoff §5.1 |

### FA-10 Publication from a project (S35, S36)

Flow B, `ARCH §4.4`, C54, C55, D16; Handoff S35.

**User stories**
- US-PUB-01 — As a buyer, I want to publish my assessment of a product as an independent entry under a pseudonymous profile, so that other organisations benefit without seeing my organisation.
- US-PUB-02 — As a buyer, I want to see exactly what will and will not be published before I confirm.
- US-PUB-03 — As a buyer, I want to update or withdraw my entry later.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-PUB-01 | P0 | Entry point „Im Produktverzeichnis veröffentlichen“ always enabled; hint `candidate.publish.cta.hint` only while test status is „Nicht bekannt“ | ☐ Editors and Owners only |
| R-PUB-02 | P0 | Blocked states instead of the stepper | **Given** test status „Nicht bekannt“ **When** S35 opens **Then** `publish.blocked.testStatus` with „Zum Prüfnachweis“ (focus to the radio group in S34a) · **Given** no criteria list **Then** `publish.blocked.noCriteria` with `projects.detail.noCriteria.cta` · server: SIG-10, PUB-14 (422) |
| R-PUB-03 | P0 | Step 1 „Produkt zuordnen“: trigram matches or new product (shared resolver); skipped when the candidate is already linked | PUB-07 |
| R-PUB-04 | P0 | Step 2 „Inhalt prüfen“: what is / is not published; link to edit assessments with return path | PRV-02 ☐ `publish.backToPublish` returns to step 2 with stepper state kept |
| R-PUB-05 | P0 | Step 3 „Unter welchem Namen?“: choose or create a contributor profile; channel note „Unabhängige Angaben“ | PUB-09 ☐ on update the profile is fixed (D3) |
| R-PUB-06 | P0 | Step 4 „Bestätigen“: confirmation checkbox, snapshot note; submit with `clientRequestId` | PUB-02, PUB-05, PUB-06, PUB-11, PUB-12 ☐ success page `publish.success.*` |
| R-PUB-07 | P0 | Update (republish) only under the original profile; other profile → hint + withdraw | PUB-15 · **Given** an entry published under profile P by user U1 **When** user U2 (Editor, without P) opens S34 **Then** `candidate.published.otherProfile` replaces „Eintrag aktualisieren“, and „Veröffentlichung zurückziehen“ is available |
| R-PUB-08 | P0 | Withdraw dialog S36 (the request: §8.21) | TEN-10, MOD-04, MOD-06 ☐ withdrawn entries are never republished; the next publication creates a new entry ☐ `publish.withdraw.done` announced |
| R-PUB-09 | P0 | Changed-since-publication hint `candidate.published.changed` | ☐ shown when any published field of the candidate changed after `PublishedAt` (assessment, evidence, test status, name/vendor) |

### FA-11 Product directory search (S40)

Flow C, `ARCH §5.5`, §7.2; Handoff S40, `pa-product-result`.

**User stories**
- US-DIR-01 — As a buyer, I want to find products that others assessed for the same use case or app type.
- US-DIR-02 — As a buyer, I want to filter by test procedure and by origin of the statements.
- US-DIR-03 — As a buyer, I want results that are clearly not a ranking.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-DIR-01 | P0 | Search field (name or vendor), debounce 300 ms, previous request cancelled | ☐ `directory.results` visible and announced (polite, throttled) |
| R-DIR-02 | P0 | Filters in layer order: use case (single, searchable), app types (multi), test procedures (multi, incl. „Andere Prüfung“ / „Eigene Prüfung …“), origin (2 checkboxes), „Mit Konformitätsbericht“ is P1 with `ConformanceReport` (M7.3) and not offered before (v2.76-2; O-33 decided, v2.110-1): its rule is R-REP-09 (v3.0). One visible entry meets every set filter (v2.76-3) | DIR-01, DIR-02 ☐ exclusions as in S10 (`directory.filter.reset` when a higher filter invalidates a lower one) ☐ below 840 px container width inside the disclosure `directory.filter.toggle` |
| R-DIR-03 | P0 | Filters and sort reflected in the URL query (shareable, back button works) | ☐ reload restores the same results |
| R-DIR-04 | P0 | Sort: name (default), last published, number of entries — nothing else | DIR-02 ☐ `directory.results.orderNote` always; with a use case selected combined with `directory.results.useCaseNote` in one notice (S40-V) |
| R-DIR-05 | P0 | Result item `pa-product-result`: facts only | ☐ no tested ratio, no fulfilment number, no badges (Handoff §4.9) |
| R-DIR-06 | P0 | Paging 20 per page with `mat-paginator` only above 20 results | ☐ offset paging (`ARCH §7.1`) |
| R-DIR-07 | P0 | Empty state with `directory.empty.suggest` → S52 (sign-in required there) | |

### FA-12 Product page and entry detail (S41, S42)

Flow C, `ARCH §4.4` (two signals), §7.3; Handoff S41, S42, K1–K4, `pa-entry-row`, `pa-entry-card`.

**User stories**
- US-ENT-01 — As a buyer, I want to see vendor statements and independent statements separately, each with tested status, evidence and fulfilment counts, without an overall verdict.
- US-ENT-02 — As a buyer with a saved list, I want to compare each entry against my own list.
- US-ENT-03 — As a buyer, I want to read individual experience reports with the assistive technology used.
- US-ENT-04 — As a buyer, I want to see the full assessment per criterion of one entry and earlier versions.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-ENT-01 | P0 | Product page S41: header facts, `directory.product.noVerdict`, two channel sections (H2) that never merge and never disappear | SIG-04, SIG-09 ☐ empty section keeps its H2 with the empty text ☐ a product that is merged or has no visible entry has no page (404; v2.77-4) |
| R-ENT-02 | P0 | Entry rows and expandable cards; K4 always for test-result entries; K2 and K1 in separate regions; K2 with the test evidences only until `ConformanceReport` exists (P1, M7.3; v2.77-2, v2.110-1), saying „Kein Konformitätsbericht angegeben“ (v2.79-1) — with it, K2 as R-REP-08 says (v3.0); links to S42 only with S42 (v2.79-3) | SIG-03, SIG-07, SIG-08, SIG-09, SIG-11, CAT-04 ☐ notCovered tag always shown, also at 0 |
| R-ENT-03 | P0 | Vendor entry without assessments shows `signals.fulfillment.none` in row and card | PUB-14 |
| R-ENT-04 | P0 | Compare select (signed in with organisation): „Keine“ plus the organisation's saved lists and the project copies of its active („Laufend“) projects; project copies labelled with the project name (`directory.product.compare.projectCopy`; v2.80-1) | TEN-03 ☐ compared are the included requirement criteria of the list; every member of the organisation may compare; a list of another organisation is 404 (v2.78-3) ☐ changing it reloads entries with `configurationId`, keeps focus, announces `directory.product.compare.updated` / `.off` ☐ anonymous users see `directory.product.compare.login`; signed-in users without organisation see nothing |
| R-ENT-05 | P0 | Sort of entries: last published (default) and name of the publisher, inside each section (v2.80-2) — never by matching | DIR-02 rule applied to entries ☐ `directory.sort.updated` |
| R-ENT-06 | P0 | Experience reports only under „Erfahrungsberichte“: report card with `contribute.report.typeNote`, context line (app types only), assistive technology and version used when stated (v2.79-2), optional list of assessed criteria — no K1, no K4, no counts | SIG-06, SIG-12, SIG-14 |
| R-ENT-07 | P0 | Staleness note `directory.entry.stale` for entries whose current version is older than **18 months** 🔧 (SD7) | ☐ measured from `PublishedAt` of the current version, in days of the application's time zone; the API sends `ageInMonths` and `isStale` (v2.77-3) ☐ the publication date beside it is shown in the same zone, wherever the browser is (§8.17, v2.83-2) |
| R-ENT-08 | P0 | Context line `directory.entry.context` with source suffix | PUB-11 |
| R-ENT-09 | P0 | Entry detail S42: full card, table „Einschätzung je Kriterium“ in catalog order with filter, rating legend, previous versions | ☐ test-result entries only; an experience report has no detail page (v2.78-4) ☐ public view: projection against the entry's own scope ☐ with a comparison list — the one chosen on S41, in memory (v2.81-1): table limited to the list's criteria plus „Damals nicht im Katalog“ rows, the list named above the table ☐ without assessments (D2): section omitted ☐ previous versions at `/eintraege/:id?fassung=<n>` with a notice that a newer version exists (`directory.entry.olderVersion`; v2.81-2) ☐ filter with every level and an empty state (v2.81-2) |
| R-ENT-10 | P0 | „Teilen“ of a product = the public product URL; the page offers a copy-link button (`directory.product.copyLink`) | ☐ no account needed to open the link |
| R-ENT-11 | P0 | „Merken“ of a product = add to a project (FA-09 R-CAN-01); offered on S41 as „Zu einem Projekt hinzufügen“ for Editors/Owners (`directory.product.addToProject`) | ☐ project chooser lists active projects of the active organisation |

### FA-13 Contributor profiles, experience reports, my contributions (S50–S53)

Flow D, `ARCH §4.5`, C48, C56, C57; Handoff S51, S53.

**User stories**
- US-CTR-01 — As a person with a disability, I want to write an experience report under a pseudonym, without naming my disability or my employer.
- US-CTR-02 — As a contributor, I want to state how I used the software and, optionally, assess single criteria.
- US-CTR-03 — As a contributor, I want to withdraw my report at any time, and have my text and assistive-technology details deleted.
- US-CTR-04 — As a contributor, I want to propose a product that is not yet in the directory.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-CTR-01 | P0 | Create contributor profile S50: display name (≤ 60, unique case-insensitively across all profiles), kind (individual / institution / vendor / auditor) | PRV-04 ☐ hint `contribute.profile.name.hint` ☐ a user may hold several profiles; profiles are never linked publicly ☐ requires a confirmed e-mail address; no organisation needed (PUB-04) · *v2.84 (S8-12): built — §8.18; names that differ only in case, white space or Unicode composition are the same name (409 `display-name-taken`); name and kind are fixed after creation; S50 is a page and, from the profile choice of S35, S51 and S55, a dialog* |
| R-CTR-02 | P0 | Report form S51 (Handoff §5.1) | PUB-03, PUB-16, PRV-09 ☐ narrative required (≤ 5 000) ☐ AT context and version optional (each ≤ 200) ☐ app types optional, always offered ☐ consent checkbox always shown, required, consent-text version sent ⚖️ ☐ validation on submit with error summary (§7.1) ☐ `clientRequestId` ☐ rate limit (§7.3) · *v2.91 (S8-13a): built on the server — §8.23; the consent is stored only with the consent-text version shown now; without consent 422 `consent-required`; a report is never updated (O-S8-10) · v2.97 (S8-16a): S51 built, signed in only — v2.97-1* |
| R-CTR-03 | P0 | Optional single-criteria assessment inside S51: K6 list of the requirement criteria applicable to the stated app types (without a statement: all app types, all six levels), across all product parts, grouped by product part and searchable (no product-part selection on this path, `ARCH §4.5`) | CAT-15 ☐ only assessed criteria are stored ☐ `contribute.report.assessment.note` · *v2.91 (S8-13a): the server checks each assessment against the criteria and levels the active release offers for the stated app types (§8.23); the read that serves this list to S51 follows with S8-13b · v2.92 (S8-13b): built — §8.25 · v2.97 (S8-16a): the list in S51 built — v2.97-2* |
| R-CTR-04 | P0 | Report only for existing products; otherwise product request S52 | PUB-03 ☐ S52: name, vendor, optional website; confirmation `contribute.productRequest.sent` with **5 working days** 🔧 ☐ the requester gets an e-mail when the request is accepted (link to S51 for that product) or rejected (with reason) · *v2.91 (S8-13a): a report about a product that is not in the directory answers 404, and the path cannot create a product (§8.23); the product request follows with S8-13b · v2.92 (S8-13b): the request is built on the server — §8.24; the requester is the account (no profile); the e-mails and the acceptance come with S81 (S8-22) · v2.99 (S8-16b): S52 built — v2.99-1 · v2.101 (S8-22a): the e-mails are sent when a PlatformAdmin decides the request (§8.29); S51 reads a product without an entry through §8.30* |
| R-CTR-05 | P0 | My contributions S53: all contributions of the account across its profiles, with status, view, withdraw; „Neues Prüfergebnis veröffentlichen“ for test results of vendor/auditor profiles | TEN-10 ☐ withdrawn items stay with status and date ☐ also lists entries published from projects under the user's profiles (kind „Eintrag aus einem Beschaffungsprojekt“) · *v2.96 (S8-18a): the list is built on the server — §8.28; an entry of a project is listed for the account whose profile published it, not for another Editor who may withdraw it* · *v2.98 (S8-18b): S53 is built — the list, view and withdraw only while visible, the S36 text per kind, the link to S50; republish with S55 (v2.98-1, v2.98-3)* · *v3.0: a restricted item, its reason, its view and its withdrawal — R-MOD-10; the user's own counter-statements — R-CST-05* |
| R-CTR-06 | P0 | Withdrawing a report = withdrawing consent → `ContentPurge` (contract: §8.21) | PRV-10 · **Given** a visible report **When** the author withdraws it with `contribute.mine.withdraw.reportNote` **Then** it disappears from the directory, its narrative, AT context, version and assessment notes are null on all versions in the same transaction 🔧 (timing ⚖️, default immediately), and a tombstone remains |

### FA-14 Test-result publication by vendors and auditors (S55)

Flow E, `ARCH §4.6`, C54, C55, D16; Handoff S55.

**User stories**
- US-VEN-01 — As a vendor or test lab, I want to publish a test result with the commissioning party's consent, without an organisation or project.
- US-VEN-02 — As a vendor, I want to state app types and use cases so that buyers find the product through the filters.
- US-VEN-03 — As a vendor, I want to publish a new test result for the same product later.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-VEN-01 | P0 | Five-step stepper (Produkt, Prüfung, Kriterien (optional), Zustimmung, Vorschau und Veröffentlichen); only for profiles of kind vendor or auditor; otherwise profile creation first | PUB-04, PUB-08 ☐ step change focuses the step heading and updates `pageTitle.vendor.step` · *v2.94 (S8-17a): the server publishes only under a vendor or auditor profile of the caller and answers 403 `profile-kind` for another kind (§8.26); the screens follow with S8-19* · *v2.100 (S8-19): S55 steps 1 – 3 are built; without a vendor or auditor profile the profile comes first* |
| R-VEN-02 | P0 | Step 1: product name → matches (radio) → vendor, website → use cases (chips, optional) → app types (required, legend in group) → context hint | PUB-07, PUB-11 ☐ exclusions apply like S10 ☐ secondary action „Abbrechen“ · *v2.94 (S8-17a): a product of the directory by its id or a new one with name, vendor and optional website; at least one app type; the exclusions of the active release answer 400 `selection-excluded` (§8.26)* · *v2.100 (S8-19): built on the client, several use cases with the exclusions of each* |
| R-VEN-03 | P0 | Step 2: tested yes/no; with yes ≥ 1 evidence card (one per procedure), date not in the future | PUB-02 ☐ `vendor.step2.rule` · *v2.94 (S8-17a): who tested and the date are required per evidence, the date is a day of 🔧 `App:TimeZone` (§8.26)* · *v2.100 (S8-19): built on the client with the evidence cards of S34a* |
| R-VEN-04 | P0 | Step 3 optional: product parts + K6 per applicable criterion; skip = no assessments | PUB-12, PUB-14 · **Given** the user skips step 3 **Then** the published entry has no assessment rows and shows `signals.fulfillment.none` · **Given** at least one assessment **Then** product parts are required and all criteria in scope are stored (`Unknown` where empty) · *v2.94 (S8-17a): assessments without product parts answer 422; product parts without an assessment are refused, so „no assessment“ always means no rows (§8.26; owner decision S8-17 5 (a))* · *v2.100 (S8-19): built on the client; a skip sends no scope* |
| R-VEN-05 | P0 | Step 4 consent ⚖️ (given by, on behalf of, date, how, confirmation) — never prefilled on republish | PUB-05, PUB-08, PRV-08 · *v2.94 (S8-17a): given by, on behalf of, the date and how are stored with each version and shown in no answer; the confirmation is required and not stored; the date is not in the future (§8.26; owner decisions S8-17 3 (a), 4 (a))* · *v2.107 (S8-20): met on the client — S55 step 4, never prefilled* |
| R-VEN-06 | P0 | Step 5 preview with the real entry card (K1–K4), profile choice, submit with `clientRequestId` | PUB-06 ☐ `vendor.success` · *v2.94 (S8-17a): the submit with `clientRequestId` is built (§8.26); the preview follows with S8-17b · v2.95 (S8-17b): the preview is built — `POST …/vendor-publications/preview` and `…/{entryId}/preview` answer the entry card of the product page without storing anything (§8.27)* · *v2.107 (S8-20): met on the client — S55 step 5 with the profile, the preview and the success* |
| R-VEN-07 | P0 | Republish from S53 → S55 in update mode, prefilled except consent; same profile only; withdrawn entries cannot be republished | PUB-05, PUB-15, MOD-06 · *v2.94 (S8-17a): `PUT /api/v1/directory/vendor-publications/{entryId}` — a new version of the same entry with a consent of its own, 409 `profile-mismatch` under another profile, 409 `entry-withdrawn` (§8.26)* · *v2.107 (S8-20): met on the client — from S53 to `/beitragen/pruefergebnis/{entryId}`* |
| R-VEN-08 | P1 | Conformance report (VPAT/ACR) in step 2: an uploaded file or a link | FA-20: R-REP-01 – R-REP-05 (v3.0) |

### FA-15 Criteria suggestion via external channel (S70)

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-SUG-01 | P0 | „Kriterium vorschlagen“ in the footer and at the end of S11 opens the configured channel (`Contact:CriteriaSuggestion`, 🔧 placeholder until O-6 is decided) | ☐ supports `mailto:` (subject `suggest.mailSubject`, body `suggest.mailBody` with the criterion key when opened from a criterion) or an https URL ☐ hidden suffix `suggest.external` / `suggest.external.url` matches the channel type (v2.5-3) ☐ no data model, no endpoint (`ARCH §16.4.2`) ☐ the release check fails if the value is still the placeholder (like R-SHL-07; v2.5-2) |

### FA-16 Usage events for the success metrics

See §9 for the event list. Requirement:

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-MET-01 | P0 | Write exactly the events of §9.1 into the table `analytics."UsageEvents"` (entity `UsageEvent`) with date granularity and no personal reference | PRV-05 ☐ no third-party analytics, no client-side tracking script ☐ writing an event never fails the user's request (fire-and-forget with error log) |
| R-MET-02 | P0 | The indicators of §9.2 are reproducible by documented SQL queries in `TECHNICAL.md` | ☐ queries return aggregates only |

### FA-17 Operation and administration (SD20, SD22)

The handoff and the UX copy contain no administration screens. Platform roles exist (`ARCH §9.1`). Proposal for v1, chosen for a solo maintainer:

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-ADM-01 | P0 | **Catalog releases from data files** (SD20; no editor UI): each release is a folder in the repository (`catalog/releases/<version>/`, JSON) with criteria revisions, procedure texts, applicability, priorities, exclusions, procedure mapping; a CLI command `catalog import <version>` validates and imports it as an immutable release; `catalog activate <version>` sets the active release | CAT-05, CAT-06, CAT-07, CAT-13, CAT-19, CAT-21 ☐ import fails on any validation error (no partial release) ☐ the release folder is the review artefact for the project team (diff in a pull request) ☐ release 2026.1 is produced from Kriterienkatalog Teil A/B plus the priority document (O-1) |
| R-ADM-02 | P0 | **Product identity administration** (SD22) for `PlatformAdmin` (held by the owner in operation): a minimal list of open product-identity requests (accept → creates the product and notifies the requester; reject with reason) and a merge action for duplicates (`MergedIntoId`) | PUB-07 ☐ built from Angular Material defaults (Handoff §5.3), German strings to be added to the UX copy (§14) ☐ every action is logged with user and timestamp · *v2.101 (S8-22a): the requests are built on the server — §8.29, with the stored administration log (O-S8-5 (a)); the merge follows with S8-22b, the screen with S8-23 · v2.102 (S8-22b): the merge is built — §8.31; a merged product's entries show under its target in every read · v2.108 (S8-23): the screen S81 is built — v2.108-1 – 3; R-ADM-02 is met* |
| R-ADM-03 | P0 | Role assignment for platform roles via a CLI command (no UI) | TEN-06 |
| R-ADM-04 | P0 | Operations per `ARCH §9.5`, §10: health endpoints, log retention (90 days 🔧, SD24), nightly backup (retention 14 days 🔧, SD26), restore rehearsal documented (`TECHNICAL.md`; run locally in S6-29, on staging with GP.1) | OPS-01, OPS-02 ☐ `RebuildDatabase` guard (SEC-06) |

### P1 feature areas of step 7 (v3.0)

FA-18 – FA-21 replace the P1 outline of v2. The umbrella IDs of the outline stay valid, so the roadmap, the sprint rows and §10 keep their references:

| Umbrella ID | Feature | Detailed in |
|---|---|---|
| R-P1-01 | Report an entry and moderation | FA-18: R-MOD-01 – R-MOD-18 |
| R-P1-02 | Counter-statement | FA-19: R-CST-01 – R-CST-09 |
| R-P1-03 | Conformance-report upload in S55 | FA-20: R-REP-01 – R-REP-10 (with R-VEN-08, R-DIR-02, R-ENT-02) |
| R-P1-04 | WERTE.IT advice note | FA-21: R-ADV-01 |
| R-P1-05 | Links to external product directories in the workspace flow | FA-21: R-EXT-01 – R-EXT-03 |
| R-P1-06 | „Hoher Kontrast“ setting | FA-03: R-SET-04 |

Words used in FA-18 – FA-20: an **item** is what can be reported and moderated — an entry (a test-result entry of either channel or an experience report) or a counter-statement. An entry is **visible** in the states `Published`, `Flagged` and `UnderReview` and **hidden** in `Restricted` and `Withdrawn` (`EntryVisibility`, `ARCH` C210). A **case** is an item a moderator has to look at: an entry that is `Flagged` or `UnderReview`, a restricted entry with a version published since its restriction, or a counter-statement with an open report. The **author** of an entry is the account of the contributor profile it was published under; a profile without an account (R-AUTH-10) has no author.

### FA-18 Reporting and moderation (S90, S82, S83, S54)

PRD §7 („Umgang mit kritischen Einträgen“), §9 P1 „Basis-Moderation“; `ARCH §4.3` (module Moderation), §5.5 (`PublishedEntry.State`), §5.6, §7.2, §9.1; decisions SD27 – SD29, SD31, SD35, SD37, SD38. Contracts: §8.33, §8.34, §8.36. Frames: S83 and its decision dialog (S9-30; Handoff §5.1); the screens without a Figma frame: Handoff §5.3 (v3.1-3).

**User stories**
- US-MOD-01 — As a reader of the directory, I want to report an entry that I think is false or violates someone's rights, so that somebody responsible looks at it.
- US-MOD-02 — As a reporter, I want to learn what was decided, without my name being passed on.
- US-MOD-03 — As a moderator, I want to see what was reported in the wording that was shown, and decide: leave it, restrict it, withdraw it — and reinstate it later.
- US-MOD-04 — As the author of an entry, I want to learn of a decision about my entry with its reason, still see my entry, and correct or withdraw it.
- US-MOD-05 — As the operator, I want every decision recorded unchangeably, so that it can be explained later.

**States of an entry (MOD-01; SD28, O-S9-8 K2)**

| From | To | Triggered by | Condition |
|---|---|---|---|
| `Published` | `Flagged` | the first open report (R-MOD-03) | – |
| `Flagged` | `UnderReview` | a moderator: „Prüfung beginnen“ | – |
| `Published` | `UnderReview` | a moderator: „Prüfung beginnen“ on an entry nobody reported (R-MOD-15) | – |
| `UnderReview` | `Published` | a moderator: „Sichtbar lassen“ | reason |
| `UnderReview` | `Restricted` | a moderator: „Einschränken“ | reason |
| `UnderReview` | `Withdrawn` | a moderator: „Eintrag zurückziehen“ | reason; final |
| `Restricted` | `Published` | a moderator: „Wieder sichtbar machen“ (reinstate) | reason |
| `Restricted` | `Withdrawn` | a moderator: „Eintrag zurückziehen“ | reason; final |
| `Published`, `Flagged`, `UnderReview`, `Restricted` | `Withdrawn` | whoever may withdraw the entry (§8.21, TEN-10); the account deletion (§8.13) | as built |

Nothing leaves `Withdrawn` (`ARCH` C55); no other transition exists, and each is refused when the entry is not in its „from“ state (409 `conflict`). A new version of an entry keeps its state (C55). A moderator decides only from `UnderReview` or `Restricted`: a decision is never the first thing that happens to a case.

| State | The public | The author (S53) | The reporter | The moderator (S82) |
|---|---|---|---|---|
| `Published` | the entry | „Sichtbar“ | – | not listed |
| `Flagged` | the entry, **no marker** (R-MOD-04) | „Sichtbar“ — the author is not told | the confirmation of S90 | open case „Gemeldet“ |
| `UnderReview` | the entry, no marker | „Sichtbar“ | nothing new | open case „In Prüfung“ |
| `Restricted` | nothing: 404, not counted, not found (R-MOD-11) | „Eingeschränkt“ with the reason and the date; reads the entry on S54; may withdraw or publish a new version (R-MOD-10) | one e-mail with the outcome | list „Eingeschränkte Einträge“; an open case again after a new version |
| `Withdrawn` by a moderator | nothing | „Zurückgezogen“ with the reason and the date | one e-mail with the outcome | not listed; the log stays (R-MOD-14) |
| `Withdrawn` by the author or the account deletion | nothing | „Zurückgezogen“ with the date, as built | an e-mail if a report was open (R-MOD-13) | not listed |
| back to `Published` („Sichtbar lassen“, reinstated) | the entry | „Sichtbar“; after a reinstatement one e-mail | after „Sichtbar lassen“ one e-mail with the outcome | not listed |

**States of a counter-statement** (FA-19): `Published` → `Withdrawn` (its author, R-CST-05; the account deletion) or → `Removed` (a moderator, with a reason, R-CST-08). Both are final. A report does not change the state of a statement: a published statement with an open report is a case.

**States of a report:** `Open` → `Closed` with an outcome: `kept` (the item stays as it is), `hidden` (the entry was restricted or withdrawn by a moderator, the statement removed) or `withdrawnByAuthor` (the author withdrew the item first). A closed report never opens again.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-MOD-01 | P1 | **Where a report starts** (SD27; A2, A3): „Eintrag melden“ on S42 — for the version shown, also an earlier one — and on every experience-report card of S41; „Stellungnahme melden“ at every counter-statement (R-CST-04). Not on a collapsed entry row, not on S40, not at a display name (O-37) | ☐ the action is a text button below the entry's content, shown to everyone, also anonymously ☐ anonymous: S01 opens first and S90 afterwards (as `directory.product.compare.login` leads to S01) ☐ a signed-in user whose address is not confirmed gets `auth.confirm.required` instead of S90 (SEC-10), at the action (v3.5) ☐ nothing on the page says whether an entry was reported before |
| R-MOD-02 | P1 | **Dialog S90 „Eintrag melden“** (S13 dialog rules): names what is reported (product, publisher's display name, date of the version; for a statement its author's display name and date), one reason as radio buttons, a description, „Meldung senden“ and „Abbrechen“ (`moderation.report.*`) | ☐ reason required: the five values of §8.33 in this order — false factual claim; violates someone's rights; published without the required consent; wrong product, duplicate or advertising; other ⚖️ (whether the list is complete) ☐ description required, ≤ 2 000 (§7.2), counter from 1 800 (`common.counter`, v3.5), announced only on blur ☐ a text that says who learns what: the report is checked, the author is not told who reported (`moderation.report.intro`) ☐ validation on submit with the error summary (§7.1) ☐ after 201 the dialog shows `moderation.report.sent` with the heading focused and one button „Schließen“; closing returns the focus to the action ☐ no deadline is promised ⚖️ ☐ 409 `own-content` → `moderation.report.own`; 409 `report-exists` → `moderation.report.exists`; 429 → `moderation.report.rateLimited`; 404 → `moderation.report.gone`; each in the dialog's error notice |
| R-MOD-03 | P1 | **What the server does with a report** (§8.33) | MOD-01, MOD-06, ARC-04, API-05, SEC-10 · **Given** a visible entry in `Published` **When** a signed-in user with a confirmed address who is not its author reports it **Then** a `ContentReport` is stored with the entry, the version shown, the reporter, the reason, the description and the time, and the entry is `Flagged` in the same transaction · **Given** an entry that is `Flagged` or `UnderReview` **When** another user reports it **Then** the report is stored and the state does not change · ☐ at most one open report per user and item (409 `report-exists`); after it is closed the user may report the item again ☐ an item of one of the caller's own contributor profiles: 409 `own-content` ☐ a hidden or unknown item: 404, the same answer ☐ 10 reports per day per user 🔧 (§7.3) ☐ the Moderation module changes the entry's state only through the designated API of the Directory (ARC-04) and never its content |
| R-MOD-04 | P1 | **A report alone changes nothing anybody sees** (SD28; B9, B10) | ☐ no public answer has a field for `Flagged` or `UnderReview`: §8.14 – §8.16 answer a reported entry as before (`DirectoryReadContractTests`) ☐ §8.28 reads `published` for both, and S34's card stays as it is ☐ no e-mail to the author ⚖️ (whether the author must be heard before a restriction: O-4) ☐ counts, filters, comparison and „Merken“ are unchanged |
| R-MOD-05 | P1 | **The moderator learns of a new case** (SD29; C21) by one e-mail `email.moderation.newCase.*` to 🔧 `Moderation:NotificationAddress` | ☐ sent when an item gets its **first** open report (an entry becomes `Flagged`; a statement gets a report while it has no open one), not for further reports ☐ it names the kind of item, the product and the link to S83 — no reason, no description, nothing of the reporter ☐ an empty setting sends nothing; the queue S82 is then the only signal ☐ a failed send (§7.6) is logged and changes nothing for the reporter: the report is stored and the answer is 201 |
| R-MOD-06 | P1 | **Role and access** (SD29, SD37; C18, C23): only users with the platform role `Moderator` reach S82, S83 and the endpoints of §8.34 | TEN-06 ☐ the role is granted and revoked with the `roles` command (R-ADM-03); no screen grants it ☐ the policy `moderation:review` is its own: `PlatformAdmin` alone answers 403, `Moderator` alone does not reach S81 ☐ anonymous 401; signed in without the role 403 and S80 „Kein Zugriff“ in place, the address kept ☐ „Meldungen“ (`shell.nav.moderation`) in the menu „Konto“ only with the role ☐ **#488:** after any 403 the client asks the session probe (§8.8) again and takes over the platform roles it answers, so a tab opened before the role was revoked loses the menu entry with its first refused request; gaining a role needs a reload ☐ a moderator may decide a case about an item of their own or a report of their own; the log shows it (C19) |
| R-MOD-07 | P1 | **Queue S82 „Meldungen“** (`/verwaltung/meldungen`): the open cases, the oldest first report first, then the list „Eingeschränkte Einträge“ | ☐ a case shows the kind of item (`contribute.mine.kind.*`, „Stellungnahme“), the product, the display name of the publishing profile, the state („Gemeldet“, „In Prüfung“, „Eingeschränkt – neue Fassung“, for a statement „Gemeldet“), the number of open reports and the day of the first one, as a link to S83 ☐ „Eingeschränkte Einträge“ lists every restricted entry with the day of the restriction, the newest first ☐ at most 50 per list, the total named (as §8.29) ☐ empty states `moderation.cases.empty`, `moderation.restricted.empty` ☐ nothing of a reporter, no address, no account |
| R-MOD-08 | P1 | **Case S83** (`/verwaltung/meldungen/eintraege/{entryId}`, `…/stellungnahmen/{id}`): everything needed for the decision on one page | MOD-06 ☐ the item as the directory shows it — the entry card (K1 – K4) or the report card of the **current** version, a statement with the entry it belongs to; for an entry also its published counter-statements ☐ the reports, the oldest first: reason, description, day, and „zur Fassung vom …“ when the reported version is not the current one, with a link to that version ☐ the log of the item (R-MOD-14): action, day, reason ☐ never the reporter, never the account behind a profile (PRV-04), never a consent record (PRV-08; N6) ☐ the actions of R-MOD-09 that the state allows; none for a withdrawn entry or an ended statement ☐ for a restricted entry with a newer version: `moderation.case.newVersion` with the day of the version |
| R-MOD-09 | P1 | **Decisions** (SD29; C20, C22): „Prüfung beginnen“ (no dialog, no reason); from `UnderReview` „Sichtbar lassen“, „Einschränken“, „Eintrag zurückziehen“; from `Restricted` „Wieder sichtbar machen“, „Eintrag zurückziehen“; for a statement with an open report „Stellungnahme stehen lassen“, „Stellungnahme entfernen“. Every decision opens a dialog (S13 rules) with the reason | MOD-01, MOD-02 · **Given** an entry `UnderReview` with three open reports **When** the moderator restricts it with a reason **Then** in one transaction the entry is `Restricted`, one `ModerationAction` is appended, the three reports are closed with the outcome `hidden`, and afterwards the author and the three reporters are sent their e-mails (R-MOD-13) · ☐ reason required, ≤ 2 000 (§7.2), one paragraph as §8.29; for „Sichtbar lassen“ and „Stellungnahme stehen lassen“ it is stored and sent to nobody ☐ the dialog of „Eintrag zurückziehen“ and of „Stellungnahme entfernen“ says that this cannot be undone ☐ a decision changes only the state and appends the action: no content, version, count or product changes (MOD-02) ☐ 409 `conflict` when the item is no longer in the state the decision starts from — two moderators, or the author withdrew it — shown as `moderation.case.decided`; the page is read again ☐ after a decision S83 shows the new state, announces `moderation.case.done`, and shows `moderation.case.notNotified` when an e-mail could not be sent |
| R-MOD-10 | P1 | **What the author sees and may do** (SD28; B12, B14, B15): on S53 a restricted item shows „Eingeschränkt“, the reason of the decision and its day; an item a moderator withdrew shows „Zurückgezogen“ with the reason and the day (`contribute.mine.moderation.*`). „Eintrag ansehen“ of a restricted item opens **S54** (`/beitragen/eintraege/{entryId}`; N3) | TEN-10, PRV-04 ☐ S54 shows the entry card or the report card of the current version under a notice with the status, the reason and the ⚖️ text `contribute.mine.restricted.remedy` (whom to write to; 🔧 `Moderation:ContactAddress`); it is read through §8.36, never cached, and answers 404 to everyone else ☐ „Veröffentlichung zurückziehen“ is offered for a restricted item (it was offered only while visible, S8-18 P4) ☐ a test result of the vendor side can be updated while restricted: „Neues Prüfergebnis veröffentlichen“ → S55; the new version is not public either and the case returns to the queue (R-MOD-07) ☐ an experience report is never updated (O-S8-10): the author can only withdraw it ☐ an experience report a moderator withdrew keeps „Veröffentlichung zurückziehen“ with `contribute.mine.withdraw.reportNote` until its text is purged: the author's withdrawal of consent stays possible (PRV-10; N7 ⚖️) ☐ no form for an objection: the notice and the e-mail name the contact address ⚖️ |
| R-MOD-11 | P1 | **Restricted in the public reads** (SD28; B11, B16): exactly what §8.21 says for a withdrawn entry | DIR-01, PUB-15 ☐ not counted, not found, not on the product page, 404 as an entry detail and for each of its versions; a product without a visible entry has no page ☐ not in a comparison (§8.16), not offered for a counter-statement, not reportable ☐ its counter-statements and its conformance-report file are hidden with it (R-CST-07, R-REP-07) ☐ the caches of §8.14 and §8.15 may show the earlier answer for their 🔧 time ☐ the **product identity** stays: identity matches (§8.22), „Merken“ (§8.32), linked candidates and S81 still know a product whose entries are all hidden (S8-14a P2) — hiding it would create duplicates ☐ another profile's republication of a hidden entry answers 404, not 409 `profile-mismatch` (S8-17a P6); the entry's own profile gets its usual answers ☐ after a reinstatement the entry is in every read again, with its counter-statements and its file |
| R-MOD-12 | P1 | **A restricted entry of a project** (SD28; B13): S34's card „Veröffentlichung“ and the product row of S32 show „Eingeschränkt“ without a link into the directory | ☐ `publication.state` in §8.20 is `published` or `restricted`; the client offers the link to S41 only for `published` (S8-10b P4) ☐ Editors and Owners may withdraw (§8.21) and — the profile's user — update the entry; the update stays restricted ☐ the **reason** is not in §8.20: it is shown on S53 and S54 and sent by e-mail to the author only — an Editor who is not the author sees the status alone |
| R-MOD-13 | P1 | **E-mails of a decision** (SD31; E1 – E3; §7.6). To the author: restricted, withdrawn by a moderator, reinstated — each with the reason. To each reporter of a report the decision closed: the outcome, never the reason. To the reporters of an item its author withdrew: that it is gone | ☐ all are ⚖️ texts (SD38): `email.moderation.restricted.*`, `.withdrawn.*`, `.reinstated.*`, `email.moderation.reportClosed.*` ☐ recipient is the account's address at the moment of sending; an item without an author and a report without a reporter (R-MOD-16) get none ☐ „Sichtbar lassen“ sends nothing to the author ☐ sent after the decision is stored, each with one retry; a failure never undoes the decision and is not repeated; the answer names it (`authorNotified`, `reportersNotified`, §8.34) ☐ no e-mail names a reporter, an account or another profile's user |
| R-MOD-14 | P1 | **The log** (MOD-02, MOD-03, MOD-04): every action of a moderator — begin review, leave visible, restrict, withdraw, reinstate, leave or remove a statement — appends one `ModerationAction` with the item, the version shown, the moderator's account, the action, the reason and the time, in the transaction of the state change | ☐ no endpoint and no code path changes or deletes a row of the log, a report or a statement; the database refuses it (MOD-03) ☐ nothing of an entry is deleted by moderation (MOD-04): a moderator's withdrawal of an **experience report** keeps its text — unlike the author's withdrawal, which purges it (R-CTR-06) ⚖️ (B17) ☐ S83 reads the log; no other screen does |
| R-MOD-15 | P1 | **A case without a report** (N2): a moderator opens S83 for any visible entry through „In der Moderation öffnen“, shown on S42 and on the report card only with the role | ☐ „Prüfung beginnen“ moves a `Published` entry to `UnderReview`; from there R-MOD-09 ☐ this is how an entry under a profile without an account is withdrawn (`TECH_DEBT` TD-103): nobody else can ☐ nothing public shows that the case exists |
| R-MOD-16 | P1 | **Account deletion and data export** (SD35; H1, H2; R-AUTH-10, §8.13, §8.4) | PRV-06 ☐ deletion: the user's reports stay with their content and lose the reporter — an open one stays open and is decided like any other, without an outcome e-mail; the user's published counter-statements are withdrawn (R-CST-05); the user's entries are withdrawn as built, which closes their open reports (`withdrawnByAuthor`); the log keeps the account id of a moderator ⚖️ (O-4) ☐ export: `reports` and `counterStatements` as §8.4 says — the user's own texts, never a moderator's reason about somebody else's item |
| R-MOD-17 | P1 | **⚖️ texts are markers until the legal review** (SD38; N4): every ⚖️ key of step 7 carries the marker text of the UX copy instead of a wording | ☐ the keys: the e-mails of R-MOD-13 and R-CST-09 (removal), `contribute.mine.restricted.remedy`, `statement.form.declaration`, `vendor.step2.report.rights` ☐ `check-release-config.mjs` fails while a shipped text still is the marker, as it does for the placeholder of R-SHL-07 ☐ until then the features run on staging and in the pilot with the markers |
| R-MOD-18 | P1 | **Role changes are recorded** (`TECH_DEBT` TD-43): every grant and revocation of a platform role by the `roles` command appends a row — the account, the role, granted or revoked, the time, and the operating-system user who ran the command | ☐ stored in the administration log (§8.29), never changed or deleted ☐ no endpoint reads it (`TECHNICAL.md`) |

### FA-19 Counter-statements (S91)

PRD §7 („Recht auf Gegendarstellung statt Löschung“), §9 P1; `ARCH §5.6`, §16.2.7; decision SD30. Contracts: §8.35, §8.15, §8.28. The UI term is **„Stellungnahme“** ⚖️; „Gegendarstellung“ is a term of press law and is not used (K3).

**User stories**
- US-CST-01 — As a vendor, I want to answer an independent statement about my product in public, next to it, so that readers see both.
- US-CST-02 — As a reader, I want to see at once that an answer is not part of the entry and who wrote it.
- US-CST-03 — As the author of a statement, I want to take it back.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-CST-01 | P1 | **Where** (SD30; D1): „Stellungnahme schreiben“ on S42 of a test-result entry of „Unabhängige Angaben“ and on every experience-report card of S41 — never at an entry of „Angaben der Anbieterseite“ | ☐ shown to everyone; anonymous → S01 first; without a confirmed address `auth.confirm.required`; without a vendor or auditor profile the profile creation S50 first, as S55 does (R-VEN-01) ☐ a text beside the action says who may write one (`statement.action.hint`) |
| R-CST-02 | P1 | **Form S91** (`/eintraege/{entryId}/stellungnahme`; form card as S51): the entry it answers (product, publisher, date), the text, „Veröffentlichen als“ with the caller's vendor and auditor profiles, the declaration, „Stellungnahme veröffentlichen“ and „Abbrechen“ (`statement.form.*`) | ☐ text required, ≤ 2 000 (§7.2), counter from 1 800 ☐ the declaration is a required checkbox with the ⚖️ text `statement.form.declaration` (that the writer acts for the vendor of the product; SD38) ☐ `statement.form.note`: the statement is public under the profile's name, cannot be changed afterwards and can be withdrawn ☐ validation on submit with the error summary ☐ after 201 the user is on S42 (S41 for an experience report) with the focus on the new statement and `statement.published` announced |
| R-CST-03 | P1 | **Rules of the server** (§8.35) | TEN-07, MOD-05, MOD-06, SEC-10, API-05 ☐ only under a vendor or auditor profile of the caller — another kind 403 `profile-kind`, a missing or foreign profile 400 at `contributorProfileId` ☐ never under the profile the entry was published under: 409 `own-content` ☐ the entry is visible (else 404) and of „Unabhängige Angaben“ (else 409 `statement-not-offered`) ☐ one published statement per profile and entry: 409 `statement-exists` ☐ the version shown is stored (MOD-06) ☐ `declared: true` required and not stored, as the confirmation of Flow E (N5 ⚖️) ☐ 5 per day per user 🔧 (§7.3) |
| R-CST-04 | P1 | **Display** (SD30; D5): directly under its entry — on S42 below the entry's content, on S41 inside the open entry card and under the report card — under the heading `statement.title` with the profile's display name and kind (K3), the day, and `statement.aboutVersion` when the entry has a newer version than the one it was written about | MOD-05 ☐ the entry is unchanged: a statement is never an entry, has no channel, no K1, K2 or K4, is in no count of §8.14 or §8.15 and never moves or hides the entry ☐ several statements stand in the order they were published; no replies, no threads ☐ the collapsed entry row of S41 says how many statements there are (`directory.entry.statements`, plural forms) ☐ the text is shown as written, line breaks kept, no markup, no links made clickable ☐ „Stellungnahme melden“ at each (R-MOD-01) |
| R-CST-05 | P1 | **The author's own statements** on S53 under an H2 `statement.mine.title`: product, the entry's publisher, profile, day, status (`statement.state.*`: „Sichtbar“, „Zurückgezogen“, „Entfernt“ with the reason and the day), „Stellungnahme zurückziehen“ with a confirmation as S36 | TEN-10 ☐ only the user of the statement's profile may withdraw it; everyone else 404 ☐ withdrawn at once: in no public answer any more; the row stays (MOD-04) ☐ the section is absent for a user without a statement ☐ a statement whose entry is hidden shows `statement.mine.entryHidden` and stays withdrawable |
| R-CST-06 | P1 | **Never edited** (SD30; D3) | ☐ no endpoint changes the text ☐ after the author withdrew a statement, or a moderator removed it (N1), the profile may publish one new statement for the entry; the earlier one stays stored and ended |
| R-CST-07 | P1 | **A statement is public only while its entry is** (SD30; D6, K1) | ☐ hidden with a restricted or withdrawn entry, back with a reinstated one ☐ none can be published on a hidden entry (404) ☐ a statement written about version 1 stays when version 2 is published, with `statement.aboutVersion` ☐ journey J6: report → restrict → 404 for the public, the notice for the author → reinstate → statement → both visible |
| R-CST-08 | P1 | **Reported and removed** (SD30; D4): a statement is reported through S90 and decided on S83 (R-MOD-08, R-MOD-09) | MOD-02, MOD-03 ☐ „Stellungnahme entfernen“ needs a reason, is final and appends to the log ☐ a statement cannot be restricted or reinstated ☐ a removed statement is in no public answer; its author sees it on S53 with the reason |
| R-CST-09 | P1 | **E-mails** (SD31; D7; §7.6): the entry's author is told when a statement is published under their entry (`email.statement.published.*`, worded normally, with the link to the entry); the statement's author is told when a moderator removes it (`email.statement.removed.*` ⚖️, with the reason) | ☐ no e-mail for an entry without an author ☐ a failed send never undoes the publication or the removal ☐ the e-mail to the entry's author names the display name of the statement's profile, nothing else of its author |

### FA-20 Conformance report (S55 step 2, K2, S40)

PRD §9 P1 „VPAT/ACR als Einreichungsformat“; `ARCH §4.6`, §5.5 (`ConformanceReport`), §9.2, §10.4, D14, §16.2.2; decision SD32. Contracts: §8.37, §8.38, §8.14, §8.15, §8.26. A conformance report is documentation (signal 1, K2): it says how well a product is documented and is never read, parsed or counted for the fulfilment (SIG-04, SIG-09).

**User stories**
- US-REP-01 — As a vendor, I want to add my conformance report to my test result, as a file or as a link to where I publish it.
- US-REP-02 — As a buyer, I want to see whether a report exists, in which format and how old it is, and open it.
- US-REP-03 — As a buyer, I want to find the products that have one.

**Requirements**

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-REP-01 | P1 | **Section „Konformitätsbericht“ in S55 step 2** (R-VEN-08; SD32; F3, F4), optional, whatever „Auf Barrierefreiheit geprüft“ says: a choice — no report, upload a file, give a link — then the format, the date of the report and, for a file, the rights confirmation (`vendor.step2.report.*`) | ☐ format required with a report: „VPAT 2.x EU“, „VPAT 2.x INT“, „VPAT 2.x WCAG“, „VPAT 2.x 508“, „Anderes Format“ with its name (required then, ≤ 120) ☐ date required with a report, not after the current day of 🔧 `App:TimeZone` (`errors.field.dateFuture`) ☐ link: `https://`, ≤ 2 048 (`errors.field.url`) ☐ the rights confirmation is a required checkbox with the ⚖️ text `vendor.step2.report.rights` (SD38) ☐ `vendor.step2.report.publicNote`: the file is published unchanged and can be opened without an account ☐ at most one report per version ☐ Flows B and D have no report (SEC-05) |
| R-REP-02 | P1 | **The file** (SEC-04; SD32; F1, F2): `.pdf`, `.odt` or `.docx`, at most **10 MB** 🔧 (`Uploads:ConformanceReport:MaxBytes`) | SEC-04 ☐ the extension, the declared MIME type and the file's signature must name the same allowed type; anything else is refused before it is stored ☐ the client checks type and size before sending (`vendor.step2.report.error.type`, `.error.size`); the server is authoritative ☐ stored outside the web root under a generated name; the name the user's file had is neither stored nor shown ☐ the content is not changed, read or scanned (D14: no virus scanner, accepted) ☐ the file field is the pattern of Handoff §5.3: a native file input with a visible label, the hint `vendor.step2.report.hint`, the chosen file named in text with „Datei entfernen“, the progress announced, usable by keyboard and without drag and drop |
| R-REP-03 | P1 | **Upload before publication** (SEC-05; §8.37): the file is sent when it is chosen and the publication names it by an id | SEC-05, API-05 ☐ only a signed-in user with a confirmed address who holds a vendor or auditor profile may upload; no anonymous path exists ☐ an upload is usable only by the account that sent it and only in a vendor publication ☐ 20 uploads per hour per user 🔧 (§7.3) ☐ an upload no version names is deleted after 24 hours 🔧 (`Uploads:OrphanAfter`) ☐ a failed upload leaves the form as it was, with `vendor.step2.report.error.failed` and a retry |
| R-REP-04 | P1 | **Updating an entry** (SD32; F5): S55 in update mode shows the report of the current version — format, date, file type and size or the link — with „Beibehalten“, „Ersetzen“, „Entfernen“ | PUB-05, PUB-13 ☐ keep: the new version carries the same report; the same stored file serves both versions ☐ replace or remove: the earlier version keeps its report, readable as a previous version (§8.16) ☐ the rights confirmation is required again for every version that carries a file, as the consent is (R-VEN-05) |
| R-REP-05 | P1 | **Preview and publication**: step 5 shows K2 with the report as it will be published; the publication stores `ConformanceReport` with the version, immutable (PUB-13) | ☐ the preview's link is not active ☐ `ConformanceReport` joins `ImmutableTypes` ☐ a publication that names an unknown, foreign or expired upload answers 400 at `conformanceReport.attachmentId` and publishes nothing |
| R-REP-06 | P1 | **Download** (SEC-04; SD32; F8; §8.38): public, without an account, from a **separate origin** (🔧 `Uploads:PublicBaseUrl`, a host name of its own per environment, O-S9-9) | SEC-04 ☐ `Content-Disposition: attachment` with a generated file name, `X-Content-Type-Options: nosniff`, `Content-Security-Policy: default-src 'none'; sandbox`, the stored MIME type of the allow-list ☐ that origin sets and reads no cookie and serves nothing else ☐ the address carries a random, unguessable id and never the entry's id ☐ `no-store`: an answer is never cached ☐ no usage event, no log line with the address above `Debug` ☐ served only for a version of a visible entry |
| R-REP-07 | P1 | **A hidden entry hides its file** (SD32; F7) | **Given** an entry with a file **When** it is restricted or withdrawn **Then** the download answers 404 with the next request · ☐ the file stays in the store with its version — nothing is deleted (MOD-04) ⚖️ (how long: O-4) ☐ a reinstated entry serves it again ☐ S54 names the report without a link |
| R-REP-08 | P1 | **K2 with the report** (R-ENT-02; SD32; F9): `signals.documentation.report.yes` with format and date, `signals.documentation.age`, and the link — `signals.documentation.report.open` with file type and size for a file, `signals.documentation.report.link` for a link, which opens in a new tab (`common.newTab`) | SIG-04, SIG-09 ☐ without a report `signals.documentation.report.no`, as today ☐ the age is the number of full calendar months since the report's date, in days of the application's time zone; no text judges it ☐ the report never changes K1, K4, a count or the order of anything ☐ an experience report has no K2 (SIG-12) ☐ the entry row of S41 says the same in its short form |
| R-REP-09 | P1 | **Filter „Mit Konformitätsbericht“** on S40 (R-DIR-02; SD32; F9; O-33): one checkbox `directory.filter.hasReport` after the origin filter, in the URL as `hasReport=true` | DIR-01, DIR-02 ☐ a product is listed iff **one** of its visible entries meets every set filter and the **current** version of that entry has a conformance report ☐ no special case with „Unabhängige Angaben“ alone: only Flow E carries a report, so the result is empty and the empty state says so as for any filter ☐ never a sort key, never a badge on the result item (R-DIR-05) |
| R-REP-10 | P1 | **Operation** (`ARCH §10.4`; O-S9-9): the file store is a volume of the host, part of the nightly backup and of the restore rehearsal (`TECHNICAL.md` §7) | EXP-05, OPS-02 ☐ the anonymous export never writes there (EXP-05) ☐ a restore brings back the files of the dump's day; an entry whose file is missing shows K2 without the link and logs an error ☐ the personal data export names a report by format, date and link or file type (§8.4), not the file ☐ the account deletion withdraws the entries (§8.13); the files stay with their versions ⚖️ |

### FA-21 Advice note and external product directories (S40, S32, S84)

PRD §9 P1 „Verweis auf WERTE.IT-Beratung“, „Verlinkung externer Produktverzeichnisse“; decision SD33; owner decision O-S9-10 („not yet“ is a valid answer: both are built configurable and stay hidden while empty). Contract: §8.39.

| ID | Prio | Requirement | Acceptance criteria |
|---|---|---|---|
| R-ADV-01 | P1 | **Advice note** (G1, G2): `directory.empty.werteit` below the empty state of S40, and `projects.detail.noResults.werteit` below the empty result of S32's dialog „Produkt aus dem Verzeichnis übernehmen“, each with one link (`.link`) to 🔧 `Contact:Advice` | ☐ the address is an `https://` address or `mailto:`, served by `GET /api/v1/settings` (§8.39) — one client image for every environment ☐ while the setting is empty the note is not shown at all ☐ the release check fails for the placeholder value, as R-SUG-01; an empty value passes ☐ an `https://` link opens in a new tab with `common.newTab` ☐ the note is not shown with results, and not on S32 without products |
| R-EXT-01 | P1 | **List of external product directories** (G3): 🔧 `ExternalDirectories` — up to 20 entries of name (≤ 120), `https://` address (≤ 2 048) and one-line description (≤ 300), checked at start-up, served by §8.39 | ☐ an invalid entry stops the start ☐ the API and the client never request these addresses themselves (no third-party request, `CLAUDE.md` §8) |
| R-EXT-02 | P1 | **Dialog S84 „In anderen Verzeichnissen suchen“**: a third item of S32's menu „Produkt hinzufügen“ (`projects.detail.addProduct.external`) opens a dialog (S13 rules) with `projects.detail.external.note` — these directories are not part of ProcureAccess and their statements are not checked — and the list: name as a link, description | ☐ links open in a new tab with `common.newTab` and `rel="noopener noreferrer"`; nothing of the project is passed on ☐ only for Editors and Owners, like the menu ☐ one button „Schließen“ |
| R-EXT-03 | P1 | **Hidden while empty** | ☐ with an empty list the menu item does not exist ☐ which directories the list names is the project team's decision (O-43) |

---

## 7. Cross-cutting requirements

### 7.1 Validation and errors

- Validation on submit (format errors such as dates also on blur, silently). Error summary as focus target, field errors identical to the summary lines (UX copy §6.1, E11, E12; Handoff §6.4).
- All server validation errors are Problem Details with an `errors` map keyed by field path (API-01, API-02). Problem `type` URIs are fixed in §8.6.
- Client and server enforce the same limits (§7.2); the server is authoritative.

### 7.2 Field limits (SD9; closes H6)

| Field | Max | Notes |
|---|---|---|
| Display name (contributor profile) | 60 | unique, case-insensitive; counter hint from 50 · *v2.84: counted on the normal form (§8.18); the counter hint is not built, no text exists for it (S8-12 P2)* |
| Experience report narrative | 5 000 | counter from 4 500, announced only on blur |
| AT context, product version used (report) | 200 each | |
| Criterion note, assessment note, evidence fields (tester, version, other procedure name) | 1 000 / 200 / 200 / 120 | note also in the anonymous export (`ARCH §9.2`) |
| Project name, list name, organisation name | 120 | |
| Candidate name, vendor | 200 | |
| Functional summary, internal notes, contact notes, qualification note of an evidence (v2.53) | 2 000 each | private, never published |
| URLs (website, evidence, report link) | 2 048, `https://` only | `errors.field.url` |
| Consent fields (Flow E: given by, on behalf of, how) | 200 each | |
| Anonymous export request | criteria array ≤ number of criteria in the release; body ≤ 1 MB | EXP-07 |
| Assessments in one experience report or vendor publication (v3.4) | at most the number of criteria of the release | counted before the single assessments are checked: 400 `validation` at `assessments` (R-CTR-03, R-VEN-04; §8.23, §8.26) |
| Test evidences in one vendor publication (v3.4) | 20 🔧 (`Directory:VendorPublication:MaxTestEvidences`) | 400 `validation` at `testEvidences`; S55 offers no further evidence at the limit (R-VEN-03; §8.26) |
| Description of a report (S90; v3.0) | 2 000 | required; counter from 1 800, announced only on blur (R-MOD-02) |
| Reason of a moderator's decision (S83; v3.0) | 2 000 | required; one paragraph: line breaks and runs of white space become one space, as §8.29 (R-MOD-09) |
| Text of a counter-statement (S91; v3.0) | 2 000 | required; line breaks kept; counter from 1 800 (R-CST-02) |
| Name of another report format (S55 step 2; v3.0) | 120 | required with „Anderes Format“ (R-REP-01) |
| Conformance-report file (v3.0) | 10 MB 🔧 (`Uploads:ConformanceReport:MaxBytes`); `.pdf`, `.odt`, `.docx` | one file per version; extension, MIME type and signature agree (R-REP-02, SEC-04) |
| External directory in the configuration (v3.0) | name 120, description 300, address 2 048 (`https://`); at most 20 entries | checked at start-up (R-EXT-01) |

### 7.3 Rate limits (🔧 defaults confirmed, SD23; configurable; UX-O11 stays open until the pilot)

| Policy | Partition | Default |
|---|---|---|
| Anonymous export | client IP (memory only) | 30 per 10 minutes |
| Usage event `CriteriaListShown` (§8.7, v2.10) | client IP (memory only) | 30 per 10 minutes |
| `/health/ready` (v2.12, #112) | none: all callers together | at most 2 checks at a time, no queue; the ready check's timeout 5 s |
| Saved export | user | 60 per 10 minutes |
| Registration | IP | 5 per hour |
| Password reset request | IP and e-mail address | 5 per hour per IP, 3 per hour per address |
| Sign-in (v2.51, O-S6-2) | IP and e-mail address | 30 per 10 minutes per IP, 10 per hour per address |
| Organisation creation (v2.51, O-S6-2) | user | 5 per day |
| Contributor profile creation (v3.4, O-S9-4; R-CTR-01) | user | 5 per day; every request that passed the sign-in and the confirmed address counts, also one refused for its name |
| Confirmation e-mail resend, invitation | user | 5 per hour |
| Workspace publication, vendor publication | user | 20 per hour · *v2.94 (S8-17a): each has its own window; the vendor publication's counts `POST` and `PUT` together (§8.26)* |
| Experience report | user | 5 per hour, 20 per day · *v2.91 (S8-13a): the hourly window counts every request to the endpoint, the daily one the requests whose body is in order (§8.23)* |
| Product-identity request | user | 5 per day · *v2.92 (S8-13b): built, §8.24* |
| Identity matches (v2.89, S8-14a) | user | 30 per minute |
| Content report (v3.0; R-MOD-03) | user | 10 per day; reports of entries and of counter-statements count together |
| Counter-statement (v3.0; R-CST-03) | user | 5 per day |
| Upload of a conformance-report file (v3.0; R-REP-03) | user | 20 per hour |

All return 429 with Problem Details and a `retryAfterMinutes` extension used by `errors.rateLimit` / `contribute.report.rateLimited` (API-05; since v3.0 also `moderation.report.rateLimited` and `statement.rateLimited`, whose daily windows are worded without a number of minutes); `retryAfterMinutes` is the length of the policy's window, rounded up to whole minutes (an upper bound: the counter may be free earlier, never later), and a `Retry-After` header carries the same wait in seconds. `/health/ready` is not shown to users: its 429 has no `retryAfterMinutes` (v2.12).

**Client IP (v2.12, O-S4-69):** the browser reaches the API through Traefik and the client's nginx. The API takes the client address from `X-Forwarded-For` (and, since v2.16/S5-07, the scheme from `X-Forwarded-Proto`, because the Secure cookies of §8.8 need an HTTPS request behind the TLS-terminating proxy), but only from a proxy in a private or loopback network and for at most 🔧 2 proxies (`ForwardedHeaders:ForwardLimit`); a header from any other address is ignored. The API port itself must not be reachable from the internet. An IPv6 client counts by its /64 network, because it can choose any address of it. The address chooses the counter only; it is never stored or logged.

### 7.4 Accessibility, mobile-first and browsers

- Target: WCAG 2.1 AA / EN 301 549 / BITV 2.0 for the tool and its exports (PRD §5 goal 5); WCAG 2.2 AA rules reported, not blocking (TESTING §3.3).
- Mobile-first per Handoff §2; 360 px base, 320 px / 400 % zoom without horizontal page scrolling; touch targets ≥ 48 × 48 px.
- Automated gates A11Y-01–06; manual passes and release gate A11Y-07 (TESTING §7.2).
- **Supported browsers (SD19):** the two latest major versions of Chrome, Edge, Firefox and Safari on desktop; Safari on iOS and Chrome on Android, current and previous major version. Screen-reader combinations as fixed with the accessibility tester (TESTING §7.2). No support for Internet Explorer or legacy Edge.

### 7.5 Appearance: light and dark theme (SD11)

- Both appearances are part of v1. Handoff §1.1 („do not ship a dark theme in v1“) and H3 are superseded by this decision.
- Implementation: `html { color-scheme: light dark; }`; `mat.theme` with the same palettes in a dark variant; the active scheme is set by a class on `html` (`theme-light`, `theme-dark`) derived from the user setting or `prefers-color-scheme` (R-SET-02). Only `--mat-sys-*` and `--pa-*` tokens are used, never hex values (Handoff §1.2), so components need no per-theme code.
- Rules that apply in both appearances: no product-related colour coding; both channels identical; text that carries a rule ≥ body/medium; focus ring ≥ 3 : 1 against its background; all text ≥ 4.5 : 1.
- Prerequisites before release (O-S5): dark mode for the Figma variables and the screens of the Handoff; an accessibility review of the dark scheme (contrast of every role used in Handoff §1.2, focus ring, `outline-variant` remains decorative only). Development may start with the generated dark palette; values are pinned with `mat.theme-overrides` after the review (like H1). *Done (v2.75-1, S7-19, O-S7-13):* the dark values are the Dark mode of the Figma variables, pinned for every role of Handoff §1.2; the tester confirms the review in A11Y-07.
- Exports (XLSX/CSV) and e-mails are not themed.

### 7.6 E-mail (SD13)

| Aspect | Specification |
|---|---|
| Provider | Lettermint (EU-hosted transactional e-mail), via its **SMTP relay** with TLS; credentials only from environment variables (`Email__Smtp__Host`, `__Port`, `__Username`, `__Password`, `__Security` = `StartTls` (default), `SslOnConnect` or `None`; Lettermint uses its API token as password). SMTP keeps the code provider-neutral for a successor organisation (`ARCH §2.2` handover). Outside Development and E2E the API does not start without credentials or with `None` (v2.20) |
| Code | `IEmailSender` in Platform; implementation with MailKit (MIT); one template per message type (plain text + simple accessible HTML, German), rendered on the server: the texts are the `email.*` keys of the UX copy, and the HTML part is built from the same text — one paragraph per paragraph, the message's link as the only link, written out in full; no image, no style (v2.20) |
| Privacy | open and click tracking switched off in the Lettermint project; no tracking pixels, no rewritten links; e-mails contain no data beyond what the recipient needs; recipient addresses are not written to logs above `Debug` |
| Message types (v1) | address confirmation; password reset; „already registered“ notice (R-AUTH-01); organisation invitation; product-identity request accepted / rejected |
| Message types of step 7 (v3.0; SD31) | to the moderator's address: new case (R-MOD-05) · to the author of an entry: restricted, withdrawn by a moderator, reinstated (R-MOD-13 ⚖️); a counter-statement was published under the entry (R-CST-09) · to a reporter: the report is closed, with its outcome (R-MOD-13 ⚖️) · to the author of a counter-statement: removed by a moderator (R-CST-09 ⚖️). The ⚖️ texts are markers until the legal review (SD38, R-MOD-17). These e-mails are sent **after** the decision or the publication is stored and never fail it: the answer says who could not be told, and the e-mail is not sent again. *v3.6 (S9-13a, as built):* the author's three e-mails and the reporter's are built for entries. `{{contact}}` is 🔧 `Moderation:ContactAddress` (`MODERATION_CONTACT_ADDRESS`), empty by default until O-45 names the mailbox; the link of „restricted“ leads to the author's view of the entry (S54), the link of „reinstated“ to the product page (S41; confirmed by the owner on 2026-12-30); „withdrawn“ has none |
| Delivery | sent synchronously within the request with one retry; on failure the user sees a notice with retry (`errors.email.sendFailed`) and the action itself (e.g. invitation record) is kept. An address SMTP cannot use counts as a failed send (v2.20). Each SMTP operation (connect, sign-in, send) waits at most 15 s 🔧 (`Email__Smtp__Timeout`, owner decision O-S6-3; v2.50), so a stalled server ends the request after about twice that |
| Environments | Development and E2E use a local SMTP catcher (Mailpit, MIT) in docker-compose (`docker-compose.dev.yml`, `docker-compose.e2e.yml`); Staging and Production use Lettermint with separate API tokens/projects |
| Sender | configurable sender address and name (`Email__From`, `Email__DisplayName`); domain set up with SPF/DKIM in Lettermint (operations, `TECHNICAL.md`) |
| Texts | e-mail texts are UI texts: new keys `email.*` in the UX copy (§14) |

Architecture: the e-mail dependency is in ARCHITECTURE — `IEmailSender` in Platform (§4.3, §9.3; C71, C138) (v2.69-2).

### 7.7 Privacy

`ARCH §9.3` applies. In addition:
- No external fonts, scripts or CDNs (Handoff §1.3, §1.8).
- Personal data export: §8.4. Account deletion: R-AUTH-10.
- No `UsageEvent` carries personal reference (PRV-05).
- E-mail: §7.6.

### 7.8 Security

`ARCH §9.1`, §9.2, §9.7 apply; SEC-01–SEC-09. Additional: password policy and lockout per R-AUTH-01/03; all links in e-mails are single-use tokens with expiry; tokens stored hashed.

---

## 8. API and file contracts decided in this spec

Endpoints not listed here are as in `ARCH §7.2`. JSON uses camelCase; enums are serialised as camelCase strings.

(v2.14) The catalog answers of §8.1 and §8.2 honour `Accept-Language` (`de`, `en`; API-06): the answer is in the client's preferred language the release has texts in, names it in `Content-Language` and carries `Vary: Accept-Language`. Every release has German texts only so far, so every request — `en`, any other language or none — gets the German answer with `Content-Language: de`, never 406.

### 8.1 Filter options (closes O-8)

```jsonc
// GET /api/v1/catalog/filter-options?release=2026.1&useCase=hr&appTypeIds[]=web&productPartIds[]=base
{
  "release": "2026.1",
  "layers": {
    "useCases":     [ { "id": "hr", "name": "HR-Anwendung", "hint": null, "excludedBy": [] }, … ],
    "appTypes":     [ { "id": "document", "name": "Dokument", "hint": null,
                        "excludedBy": [ { "layer": "useCase", "id": "hr", "name": "HR-Anwendung" } ] }, … ],
    "productParts": [ { "id": "base", "name": "Basisfunktionalität", "explanation": "…",
                        "alwaysSelected": true, "excludedBy": [] }, … ],
    "testTypes":    [ { "id": "pdfTest", "name": "BIT inklusiv PDF-Test", "url": "https://…",
                        "excludedBy": [ { "layer": "useCase", "id": "hr", "name": "HR-Anwendung" },
                                        { "layer": "appType", "id": "web", "name": "Website oder Webanwendung" } ] }, … ]
  }
}
```

- `excludedBy[]` lists every currently selected higher-layer value that excludes the option (empty = available). `layer` ∈ `useCase | appType | productPart`. No reason text is sent; the client builds the reason from `criteria.select.excluded.*` (one source for wording). The `ReasonDe` column stays for catalog documentation.
- Query parameters are optional; without them every `excludedBy` is empty. Inactive use cases are omitted (CAT-18).

### 8.2 Criteria for a selection

```jsonc
// GET /api/v1/catalog/criteria?release=…&useCase=…&appTypeIds[]=…&productPartIds[]=…&testTypeIds[]=…
{
  "release": "2026.1",
  "criteria": [ { "revisionId": 101, "key": "11.2.1.1", "kind": "requirement", "number": "11.2.1.1",
                  "title": "…", "plainLanguage": "…", "productPart": "base",
                  "appliesTo": [ { "id": "web", "name": "Website oder Webanwendung" } ],
                  "standardReferences": [ { "standard": "en301549", "clause": "11.2.1.1", "url": "https://…" } ],
                  "allowedRatings": [ "fulfilled", "restriction", "barrier", "blockade" ],
                  "procedureTexts": [ { "testType": "softwareTest", "originalNumber": "…", "originalTitle": "…",
                                        "applicability": "…", "requirement": "…", "rationaleWhy": "…",
                                        "allowedRatings": [ … ], "positiveExamples": "…", "negativeExamples": "…",
                                        "sourceUrl": "https://…#…" } ],
                  "resolvedPriority": { "level": "A", "weight": null, "rationale": "…",
                                        "source": "expertJudgement",
                                        "matchedRule": { "kind": "appTypeAndUseCase", "appType": "web", "useCase": "hr" } } } ],
  "appTypesWithoutCriteria": [ { "id": "hardware", "name": "Hardware" } ]
}
```

- `appTypesWithoutCriteria[]` contains the selected app types for which the release has no applicable requirement criterion (today Hardware, Vermittlungs-/Notrufdienst); it may be non-empty while `criteria` is not empty. `matchedRule.kind` ∈ `appTypeAndUseCase | appType | useCase | default` (maps to `criteria.priority.rule.*`). `allowedRatings` never contains `unknown` (always allowed). (v2.4) `productPart`: of the applicability rows that match the selection, the selected part with the lowest sort order, `null` when none names a part. (v2.9) `appliesTo[]`: the selected app types the criterion applies to (an applicability row names the app type and no product part or a selected one), in app-type sort order — „Gilt für“ in the detail panel. A procedure criterion („Geprüft nach …“, one per selected test type) has `number: null`, `productPart: null`, `appliesTo: []`, `allowedRatings: []` and no `procedureTexts`. `procedureTexts` are those of the procedures the release maps to a selected app type; `allowedRatings` is their union, all six levels when none applies (C31). `level` is `A`, `B` or `Info`. Errors: 400 `validation` for an incomplete selection (CAT-11), 400 `selection-excluded` for a value excluded by the rules of the release, both with field errors as sent; 404 `not-found` for an unknown release, no active release, or one `catalog activate` would refuse.

### 8.3 Export file (XLSX and CSV)

- One data sheet „Kriterien“ (an Excel table named `Kriterien` over header row and data, without a colour style, header row frozen; v2.11, O-S4-66) and one sheet „Info“.
- **Columns, in this order** (German headers; export language = UI language): Nr. (running) · Kriterium (key) · Nummer (EN 301 549 / BIT inklusiv) · Titel · Originaltitel · Kurzbeschreibung · Funktionsbereich · Priorität (empfohlen) · Priorität (Ihre Wahl) · Gewichtung · Begründung der Empfehlung · Ihre Notiz · Link zum Prüfschritt.
- Sheet names, column headers and „Info“ labels are UX copy keys (`exportFile.*`, UX copy v24 U109), like every UI text (v2.11).
- Cell content (v2.11): „Titel“ is the plain-language title, else the catalog title; „Kurzbeschreibung“ is the criterion's short description, empty while the project team has not written it (v2.15, O-S4-6, ADR-016); „Priorität (Ihre Wahl)“ is the level that applies — the user's choice, else the recommendation (O-S4-65); „Gewichtung“ the weight that applies (B only).
- Only included criteria; „Geprüft nach …“ rows with key `PROC-<testType>`, empty number and original title.
- Priority labels are the provisional terms of SD6 (O-14).
- „Info“ sheet: tool name and URL (🔧 `Export:ToolUrl`, O-S4-64), generation date, catalog release, the four selection layers, number of criteria per priority, the notes `criteria.list.priorityNote` and `criteria.export.legalNote` ⚖️, and the source line for BIT inklusiv texts.
- CSV: same columns, UTF-8 with BOM, **semicolon** separator (German spreadsheet default), CRLF, RFC 4180 quoting; the „Info“ content is not part of the CSV, except the catalog release in an extra first column „Katalogversion“ (EXP-03). A text cell that starts with `=`, `+`, `-`, `@`, a tab or a carriage return gets a leading apostrophe, so a spreadsheet does not run it as a formula (v2.11, O-S4-67).
- File name: `ProcureAccess_Kriterien_<release>_<YYYY-MM-DD>.xlsx|.csv`, the date the day of the export in 🔧 `App:TimeZone` (Europe/Berlin; v2.74), as on the „Info“ sheet; saved lists additionally include a slug of the list name after „Kriterien“, `ProcureAccess_Kriterien_<slug>_<release>_<YYYY-MM-DD>` (v2.37: umlauts and ß spelled out, accents dropped, other characters a hyphen, at most 50 characters, case kept; left out when empty).
- Accessibility per EXP-02.

### 8.4 Personal data export (SD14)

`GET /api/v1/account/export` → `application/json`, `Content-Disposition: attachment; filename="ProcureAccess_Daten_<YYYY-MM-DD>.json"` (the day in 🔧 `App:TimeZone`, v2.74).

```jsonc
{
  "generatedAt": "…", "formatVersion": 1,
  "account": { "email": "…", "createdAt": "…", "emailConfirmed": true, "preferences": { … } },
  "memberships": [ { "organization": "…", "role": "editor", "since": "…" } ],
  "contributorProfiles": [ { "displayName": "…", "kind": "individual", "createdAt": "…" } ],
  "contributions": [ { "product": "…", "kind": "experienceReport", "state": "published",
                       "versions": [ { "versionNumber": 1, "publishedAt": "…", "content": { … } } ] } ],
  "createdByMe": { "criteriaLists": [ … ],
                   "projects": [ { "name": "…", "candidates": [ { "name": "…", "testEvidences": [ … ],
                       "assessments": [ { "number": "…", "title": "…", "value": "restriction", "note": "…" } ] } ] } ] }
}
```

- `createdByMe` contains lists and projects whose `CreatedByUserId` is the user, with their current content (including private fields of those projects, which the user can read anyway). The UX text `account.export.text` is adjusted accordingly (§14).
- Purged content appears as null. Consent records of Flow E versions published by the user are included (they are the user's own statements).
- (v2.34) An entry of `createdByMe.criteriaLists` is `{ name, organization, release, createdAt, selection { useCase, appTypes[], productParts[], testTypes[] }, criteria [ { number, title, isIncluded, recommendedLevel, effectiveLevel, weight, note } ] }`: the selection by the names of its values; every criterion of the selection in list order with its number (`null` for „Geprüft nach …“), its title, the level the tool recommended when the list was saved, the level that applies (`A`, `B`, `Info`), the weight while B applies and the note. It holds the lists the user created in organisations the user still belongs to.
- (v2.42) `account.preferences` is `{ "language": "de", "appearance": "system", "motion": "system", "contrast": "system" }` in the spelling of §8.12: the user's effective settings, the defaults when the user never saved any.
- (v2.57) An entry of `createdByMe.projects` is `{ name, organization, status, createdAt, criteriaList, candidates [ … ] }`: `status` is `open`, `done` or `archived`; `criteriaList` is `{ name, release }` of the project's own copy or `null` — the copy with its decisions is among the `criteriaLists` of the user who assigned it. A candidate is `{ name, vendor, website, functionalSummary, testStatus, contactNotes, internalNotes, createdAt, testEvidences [ … ] }` with `testStatus` `tested`, `notTested` or `unknown`, in the order the candidates were added; an evidence is `{ testKind, testType, otherTestTypeName, testedBy, testDate, testedVersion, evidenceUrl, qualificationNote }` with `testKind` `procedure`, `other` or `own` and `testType` the catalog key of the procedure. The entry holds the whole current content of the project, also what other members entered. It holds the projects the user created in organisations the user still belongs to.
- (v2.70) A candidate ends with `assessments [ { number, title, value, note } ]`: the stored assessments of the candidate, in the order of the project's criteria list. `number` and `title` name the criterion under the release the list is pinned to, as in `criteriaLists`; `value` is `fulfilled`, `slightRestriction`, `restriction`, `barrier`, `blockade`, `notApplicable` or — for a note without a value — `unknown`; `note` is the note „Worauf stützt sich Ihre Einschätzung?“ or `null`. Only what is stored: a criterion nobody assessed has no entry, and a „Geprüft nach …“ criterion never has one, because it is derived from the test evidences (CAT-17). The assessment of a criterion the list excludes by now stays stored (R-PRJ-06, WSP-03) and is listed; whether a criterion is included says the list among the `criteriaLists` of the user who assigned it. The file holds no counts or sums of the values (SIG-01).
- (v2.105) An entry of `contributions` is `{ product, kind, profile, state, withdrawnAt, versions [ { versionNumber, publishedAt, content } ] }`: every entry published under one of the user's own contributor profiles, in every state, the oldest first, with all its versions in the order of their numbers. `product` is the name the directory shows the entry under (the target of a merged duplicate, R-ADM-02); `kind` is `projectEntry`, `testResult` or `experienceReport` and `state` `published`, `restricted` or `withdrawn`, as in §8.28; `profile` is the display name of the profile; `withdrawnAt` is `null` unless withdrawn. An entry published from a project belongs to the export of the user whose profile it carries, not to that of the project's creator.
  - `content` of a `projectEntry` or `testResult`: `{ release, tested, testEvidences [ { testKind, testType, otherTestTypeName, testedBy, testDate, testedVersion, evidenceUrl } ], appTypes [ … ], useCases [ … ], assessments [ { number, title, value, note } ], consent }` — `release` the catalog release the version is pinned to; `tested` „Auf Barrierefreiheit geprüft“ as `true` or `false`; an evidence spelled as in `createdByMe.projects` without the private qualification note; app types and use cases by their catalog names; the stored assessments in the order of the release, named as in `createdByMe` (`unknown` for a criterion of the scope nobody assessed); `consent` is `{ givenBy, onBehalfOf, consentedAt, note }` for a test result of the vendor side and `null` for a project entry.
  - `content` of an `experienceReport`: `{ release, narrative, assistiveTechnologyContext, productVersionUsed, appTypes [ … ], assessments [ { number, title, value, note } ], consent { consentedAt, textVersion } }`. After the report was withdrawn, `narrative`, `assistiveTechnologyContext`, `productVersionUsed` and every `note` are `null` (PRV-10); the values, the dates and the consent stay.
  - No ids, no counts or sums of the values (SIG-01), nothing of another user or another user's profile (PRV-04). Product requests (§8.24) are not exported.
- (v2.33, v2.34, v2.57, v2.105) `contributions` is an empty array for a user without a profile or without a publication; `account.createdAt` is `null` for accounts from before S5-27. `role` is `owner`, `editor` or `reader`, `since` the acceptance of the membership; `kind` is `individual`, `institution`, `vendor` or `auditor`; the file carries no ids. Not exported: legacy proposals and open invitations.

- (v3.0; R-MOD-16, R-CST-05, R-REP-10) The file gains `"reports": [ { "product", "item", "reason", "description", "createdAt", "state", "outcome" } ]` — the user's own reports, the oldest first: `item` is `entry` or `counterStatement`, `reason` as in §8.33, `state` `open` or `closed`, `outcome` `kept`, `hidden`, `withdrawnByAuthor` or `null` — and `"counterStatements": [ { "product", "profile", "text", "publishedAt", "state", "endedAt" } ]` — the statements published under the user's profiles with `state` `published`, `withdrawn` or `removed`. Both are empty arrays without any. `formatVersion` becomes 2. The `content` of a `testResult` gains `conformanceReport`: `null` or `{ format, formatName, reportDate, sourceUrl, fileType }` — the file itself is not part of the export. Never exported: a moderator's reason about another user's item, who reported one of the user's items, the log.

### 8.5 Shared list

`GET /api/v1/shared/{token}` → `{ name, releaseVersion, expiresAt, selection { useCaseTemplateId, appTypeIds[], productPartIds[], testTypeIds[] }, criteria [ { criterionRevisionId, isIncluded, resolvedLevel, overrideLevel, overrideWeight, note } ] }` — the shape of `GET /configurations/{id}` (§8.10) without its ids and dates; no organisation, user, project or ids of the source configuration (TEN-08). The texts and the order come from `GET /catalog/criteria?release=<releaseVersion>` as for S11 (v2.40, decision S5-23 a). No sign-in; **404** `not-found` for a malformed, unknown, revoked or expired token and for a deleted list (R-SAV-05, R-SAV-06). `expiresAt` is the midnight in Europe/Berlin after the chosen last day (v2.40). Built in S5-23 (ARCHITECTURE C158).

### 8.6 Problem types

`https://procureaccess.de/problems/<name>` 🔧 (base URI configurable): `validation`, `antiforgery`, `rate-limit`, `conflict` (409 with `editorDisplayName`), `locked-criteria-list`, `test-status-unknown`, `no-criteria-list`, `profile-mismatch`, `entry-withdrawn`, `selection-excluded` (v2.4: a selection with a value excluded by the rules of its release, §8.2), `release-mismatch`, `email-unconfirmed` (v2.3), `not-found`, `email-delivery` (v2.21: 503 when an e-mail could not be sent after its retry while the action itself is kept, §7.6), `last-owner` (v2.27: 409 when a change would leave an organisation without an Owner, §8.9), `project-archived` (v2.49: 409 when an archived project is to change more than its status, R-PRJ-05), `test-status-conflict` (v2.53: 409 at `testStatus` with `evidenceCount` when the test status and the evidences do not fit, R-CAN-05, WSP-01), `project-copy` (v2.54: 409 when a project's copy of a list is to change its selection, be deleted, copied or shared, R-PRJ-06, R-SAV-04), `precondition-required` (v2.59: 428 when a change of a shared workspace resource comes without `If-Match`, R-PRJ-07), `request-conflict` (v2.85: 409 when the `clientRequestId` of a publication was used before for another request, PUB-06, §8.19), `consent-required` (v2.91: 422 with a field error at `consent` when an experience report comes without the consent of its author, PRV-09, §8.23), `profile-kind` (v2.94: 403 when a test result of the vendor side is sent under a profile of the caller that is neither a vendor's nor an auditor's, PUB-08, §8.26), `candidate-duplicate` (v2.103: 409 when a product of the directory is added to or linked in a project that has it already, R-CAN-01, §8.32), `own-content` (v3.0: 409 when a user reports an item of one of their own profiles, or answers an entry under the profile that published it, §8.33, §8.35), `report-exists` (v3.0: 409 while the user has an open report of the item, §8.33), `statement-exists` (v3.0: 409 while the profile has a published counter-statement for the entry, §8.35), `statement-not-offered` (v3.0: 409 for a counter-statement to an entry of the vendor side, §8.35), `session-changed` (v3.4: 409 for a state-changing request that names another session than its cookie's, before anything is changed, §8.8). The client maps them to the UX keys named in the feature areas and in this table (v2.8; UX copy v17 §6.3). Until the screen of a type is rebuilt, the client keeps the generic snackbar text for it (S2-11).

| Problem type | UX key |
|---|---|
| `validation` | field errors at the fields; heading `errors.summary.title` (API-02) |
| `antiforgery` | `errors.antiforgery` |
| `rate-limit` | `errors.rateLimit` |
| `conflict` | conflict dialog S37 (`conflict.*`, API-03) |
| `locked-criteria-list` | `projects.detail.criteriaLocked` (R-PRJ-04) |
| `test-status-unknown` | `publish.error.testStatus` on the field `testStatus`; without a field `publish.blocked.testStatus` (R-PUB-02) |
| `no-criteria-list` | `publish.blocked.noCriteria` (R-PUB-02) |
| `profile-mismatch` | `publish.error.profileMismatch` |
| `entry-withdrawn` | `vendor.error.withdrawn` |
| `selection-excluded` | `criteria.select.error.excluded` on the fields named in `errors` |
| `release-mismatch` | `criteria.export.outdated` |
| `email-unconfirmed` | `auth.confirm.required` |
| `email-delivery` | `errors.email.sendFailed` with a retry (v2.21) |
| `last-owner` | `org.members.lastOwner` in an error notice above the members table (v2.27; R-ORG-03, R-ORG-04) |
| `invitation-mismatch` | `org.invite.mismatch` with `{{email}}` from the extension `invitedEmail` (v2.29; R-ORG-02) |
| `sole-owner` | `account.delete.soleOwner` with `{{org}}`, once for each name of the extension `organizations` (v2.45; R-AUTH-10, TEN-11) |
| `project-archived` | `projects.archived.note` (v2.49; R-PRJ-05) |
| `project-copy` | none: no screen offers the refused actions on a project's copy; the general error text (v2.54; owner decision S6-12 D2 (a)) |
| `precondition-required` | none: the client always sends `If-Match`; the general error text (v2.59; owner decision S6-20 D3 (a)) |
| `test-status-conflict` | with `evidenceCount` > 0 the dialog `candidate.evidence.list.statusChange`, after which the client repeats the change with `removeEvidences: true`; otherwise the general error text (v2.53; R-CAN-05, WSP-01) |
| `request-conflict` | none: a form sends a new `clientRequestId` per instance; the general error text (v2.85; owner decision S8-10 2 (a)) |
| `not-found` | error page `errors.notFound.*` |
| `display-name-taken` | `contribute.profile.name.taken` at the field „Anzeigename“ and in the error summary (v2.84; R-CTR-01) |
| `profile-kind` | none: S55 offers only vendor and auditor profiles and leads to the profile creation otherwise; the general error text (v2.94; R-VEN-01, PUB-08; owner decision S8-17 2 (a)) |
| `consent-required` | `contribute.report.consent.error` at the checkbox and in the error summary (v2.91; R-CTR-02, PRV-09) — built on the client with S51 (v2.97) |
| `candidate-duplicate` | `candidate.duplicate` „Dieses Produkt ist schon in diesem Projekt.“ in the error notice of the dialog that added or linked the product (v2.103; R-CAN-01, R-CAN-02) |
| `session-changed` | `shell.session.changed` as a notice (snackbar, stays until closed) when the same user signed in again in another tab; for another user the page ends with `shell.session.otherAccount`. Shown after the client asked the probe, never by the general error text; the request is not sent again (v3.4; R-AUTH-07, §8.8) |
| `own-content` | `moderation.report.own` in the error notice of S90; `statement.form.own` in the error notice of S91 (v3.0; R-MOD-02, R-CST-03) |
| `report-exists` | `moderation.report.exists` in the error notice of S90 (v3.0; R-MOD-02) |
| `statement-exists` | `statement.form.exists` in the error notice of S91 (v3.0; R-CST-03) |
| `statement-not-offered` | none: no screen offers a counter-statement to an entry of the vendor side; the general error text (v3.0; R-CST-01) |
| `conflict` on S83 | `moderation.case.decided` (v3.0; R-MOD-09) |
| `rate-limit` on S90, S91 | `moderation.report.rateLimited`, `statement.rateLimited` (v3.0; §7.3) |


### 8.7 Usage event `CriteriaListShown` (v2.10)

`POST /api/v1/configurator/criteria-list-shown` (Configurator module), no body, answer **204** without body. Open to everyone; dimension 1 of §9.1 is `signedIn` when the request is signed in, else `anonymous`. The server writes one event per call, fire-and-forget (R-MET-01); it stores nothing about the selection.

- **When the client calls it (O-S4-55 (a)):** after S11 has loaded the criteria list of a complete selection (also one without criteria), when that selection differs from the last one counted in this session — A → B → A counts three times, a return to S10 and back without a change counts none. The selection lives in memory only (R-CON-09), so a reload starts again. Not for a failed load or the switch to the legacy filter (404).
- **Failure:** the client sends it once and never repeats it; no snackbar, no offline notice, no server page, no loading bar (a lost event is lost, as on the server).
- **Rate limit:** §7.3 (built with the anonymous export's limiter, S4-21); the 429 is ignored like any other failure.

### 8.8 Session probe, sign-in and sign-out (v2.16)

Built in S5-07 (ARCHITECTURE C133; R-AUTH-03, R-AUTH-05, R-AUTH-08). All three endpoints are in the IdentityAccess area under `/api/v1/auth`; the session itself follows `ARCH §9.1`.

- **`GET /auth/session`** — always **200**. Anonymous: `{ "user": null }`. Signed in: `{ "user": { "id", "email", "roles": [], "permissions": [] }, "expiresAt", "absoluteExpiresAt", "warningLeadSeconds" }` (ISO 8601 UTC; the two times are left out for a sign-in without session limits; `warningLeadSeconds` is 🔧 `Session:WarningLead`, 300, the lead time of the warning of R-AUTH-06, v2.47). `roles` are the platform roles of `ARCH §8.1`, `permissions` what they grant (e.g. `moderation:review`, v2.18, S5-08): the client shows controls by them, the server's policies decide. The shape is the record `SessionResponse` of `IdentityAccess.Contracts` (#320). Every answer sets the readable cookie `XSRF-TOKEN`, whose value a state-changing request sends as the header `X-XSRF-TOKEN`; the probe never renews the session. The client calls it once at start (`ARCH §8.3`).
- **`POST /auth/login`** — body `{ "email", "password" }`, both required (missing → 400 `validation` keyed `email` / `password`). Success: **204**, the session cookie and a new `XSRF-TOKEN`. A wrong address, a wrong password, a locked-out (R-AUTH-03) or a deleted account all answer **400 `validation` with one error for `$`** (the body as a whole): the answer names no field (`auth.login.error.invalid`), and it is never a 401, because the interceptor opens the login overlay on 401 (R-AUTH-07) and must not do so on the sign-in form itself (owner decision S5-07 Q2 (a)). A failed attempt counts towards the lockout (v2.23: 🔧 `Account:Lockout:MaxFailedAttempts` 5, `Account:Lockout:Duration` 15 minutes). Rate limits (§7.3, v2.51): **429 `rate-limit`** per client IP and per address; every attempt with both fields counts for its address, also a successful one, before the address is looked up, so the answer is the same with and without an account, and an attempt refused with 429 does not count towards the lockout.
- **`POST /auth/logout`** — **204**, deletes the session cookie and issues a new `XSRF-TOKEN`; also for a request without a session (R-AUTH-08).
- **`POST /auth/session/extend`** (v2.47, S5-29; R-AUTH-06) — needs a sign-in (401) and the antiforgery token; no body, no rate limit. **204** with the two expiry headers: the idle limit is now + 30 minutes 🔧, never later than the absolute limit, which stays with the sign-in time. Near the absolute limit it is not refused; it just cannot pass it.
- **Session limits as built** (v2.47, S5-29; R-AUTH-05, `ARCH §9.1`, C165): every request of a signed-in user except the probe renews the idle limit like the extend endpoint. Every answer to such a request, also an error answer and the probe's, and the answer of the sign-in carry **`X-Session-Expires-At`** and **`X-Session-Absolute-Expires-At`** (ISO 8601 UTC, e.g. `2026-11-17T10:30:00Z`); an anonymous answer, a 401 and the sign-out carry none. A session ends when a limit is reached: the next request answers 401 and deletes the cookie. An answer that renews the cookie is `Cache-Control: no-cache,no-store`, so a signed-in read of the catalog is not stored (decision 3a). The client keeps the two times of the last answer in memory for the warning of R-AUTH-06 (decision 1a). *v2.88 (S8-05, C225):* the same answers carry **`X-Session-Marker`**, a random value of the session (22 characters, opaque — not the user id, not the address; another one after every sign-in). The client compares it with the one it saw before: another marker means the browser's session was replaced in another tab, the client asks the probe, and for another user it clears the previous user's in-memory data, shows the start page and the notice `shell.session.otherAccount`. Anonymous and public, cacheable answers never carry it. *v3.4 (S9-06, O-34 (a)):* the client **sends** the marker it holds as the request header `X-Session-Marker` with every request to the API, and none before its first signed-in answer or after its own sign-in or sign-out. A request that is signed in, changes state (any method but GET, HEAD, OPTIONS, TRACE) and names another marker than the one of its cookie's session answers **409 `session-changed`** before authorization, rate limit, antiforgery check and endpoint: nothing is changed and no limit is counted. The answer carries the session headers of the cookie's session. A request without the header, a request without a session and every read pass as before. **`POST /auth/logout` is never refused:** it ends the browser's session whichever tab asks, because the client forgets its session whatever the answer (R-AUTH-08) and a refused sign-out would leave the browser signed in behind a page that says it is not. The marker is compared, not the user: the same user who signed out and in again in another tab is refused too. The client does not repeat the request; it asks the probe, and for another user it ends the page as above, for the same user it keeps the page and shows `shell.session.changed` — a second try by the user then names the new session.
- **`POST /auth/register`** (v2.21, S5-12a; R-AUTH-01) — body `{ "email", "password", "privacyAcknowledged" }`. **204** for a new and a known address alike, without a body: a new address gets an unconfirmed account without a role and the confirmation e-mail; a known one the „already registered“ e-mail with a link to S01. Errors: **400 `validation`** keyed `email` (missing, not one plain address, longer than 256), `password` (shorter than 🔧 12 or longer than 128 characters) and `privacyAcknowledged` (not `true`; checked, never stored — decision 5 (a)); 400 `antiforgery`; 429 `rate-limit` (§7.3). When the e-mail cannot be sent the answer is still 204 and the account is kept (decision 4 (a)): the user signs in and asks for the e-mail again.
- **`POST /auth/confirm-email`** (v2.21; R-AUTH-02) — body `{ "token" }`, the value of the link `/registrieren/bestaetigen?token=…`. **204** when the address is confirmed now, or when the token was used before and the account is confirmed (decision 4 (b): a second click, or a link opened by a mail scanner first, shows `auth.confirm.done`) — until the clean-up deletes the token within an hour of its expiry (v2.50); after that a used link answers like an unknown one. An unknown, malformed or expired token, or a used one of an unconfirmed account: **400 `validation`** at `token` (`auth.confirm.invalid`). Needs no sign-in.
- **`POST /auth/confirm-email/resend`** (v2.21; R-AUTH-02) — no body; signed in only (401 otherwise). **204**, also for a confirmed address (then nothing is sent); a new link does not end the earlier ones. **503 `email-delivery`** when the e-mail could not be sent; 429 `rate-limit` per user (§7.3).
- **`POST /auth/password-reset`** (v2.23, S5-13a; R-AUTH-04) — body `{ "email" }`. **200 `{ "validHours" }`** (the 🔧 lifetime of the link in whole hours, for `auth.reset.sent`) for every well-formed address, known or not; 400 `validation` at `email` for a missing or malformed one. The endpoint only queues the address; a background service looks the account up and sends the reset e-mail to the stored address, so a known address answers as fast as an unknown one (decision S5-13a (a)). Every non-deleted account gets a link, confirmed or not (decision 2 (a)); an unknown or deleted one gets nothing; a failed send is logged and changes nothing in the answer. The link is `/passwort/neu?token=…` (single use, 2 h 🔧, stored hashed; no address in the URL). 429 `rate-limit` per client IP and per address (§7.3); the per-address limit counts the address in any case.
- **`POST /auth/password-reset/complete`** (v2.23; R-AUTH-04) — body `{ "token", "newPassword" }`. The password is checked first (12 🔧 to 128 characters): 400 `validation` at `newPassword`, and the link stays valid. Then the token is redeemed: 400 `validation` at `token` for an unknown, expired or used link. **204**: the password is set, the address counts as confirmed (the link proves the mailbox) and a lockout ends (decision 2 (a)), the user's other reset links stop working, and the security stamp changes, so the user's other sessions end with their next request (SEC-08; since v2.47 the stamp is checked on every request, S5-29). It does not sign in.
- **Antiforgery** (SEC-02, SEC-09): every state-changing request without a valid `X-XSRF-TOKEN` — sign-in and sign-out included — answers **400 `antiforgery`** (§8.6). Exempt: the anonymous export (§8.3) only; the anonymous legacy identity endpoints are gone (`signUp` with S5-12b, v2.22; `forgot-password` and `reset-password` with S5-13b, v2.24). A request with a Bearer header was exempt until S5-08 removed the JWT (v2.18): there is no Bearer header any more.
- **Client (v2.18, S5-08; `ARCH §8.3`, C136):** the client calls the probe at start and after every sign-in and sign-out and holds nothing but its answer in memory (SEC-01); a 401 opens the login overlay (R-AUTH-07) and the failed request is sent once more after the sign-in; the dev server reaches the API through a proxy on its own origin (#317), because the cookie is `SameSite=Strict` and the antiforgery header goes only to a relative URL. **(v2.48, S5-30; C166)** The warning of R-AUTH-06: `warningLeadSeconds` before the earlier of the two limits the client asks the probe, which does not renew, and shows the alert dialog only for a session that is still there (another tab may have extended or ended it; a failed probe still warns); the minutes change at most once a minute without a new announcement; an answer that moves the limit closes the warning. At the limit it asks the probe again, and an ended session opens the login overlay over the page (decision D1 (b)). Before the absolute limit the dialog shows `shell.session.warning.absolute` with „Jetzt abmelden“ and „Schließen“ (focus) (D2 (a)). The overlay calls the probe before it opens (a new antiforgery token: the old one belongs to the ended session), reads the session again when it is closed without a sign-in, and for another account than the one of the ended session sends nothing again, clears the previous user's in-memory data and opens the start page with the focus on its H1 (D3 (b)); `shell.session.restored` is announced only for the same account. The client compares the server's times with the browser's clock.
- **Screens (v2.19, S5-09; `ARCH §8.3`, C137):** S01 opens in the `login` outlet inside the shell, in `main` in place of the page, which stays alive with its input and shows again with the focus on its H1 after the sign-in (R-AUTH-03; owner decision S5-09 2 (a)); the login overlay of R-AUTH-07 uses the same form (error summary, „Passwort anzeigen“, „Passwort vergessen?“); a refused sign-in shows `auth.login.error.invalid` without naming a field. Sign-out (R-AUTH-08) clears the session, the configurator draft and list and the other in-memory state also when the request fails, and opens the start page with the focus on its H1. **(v2.22, S5-12b; C140)** S02 opens at `/registrieren` in place of the page (S01's „Jetzt registrieren“ closes the `login` outlet); success replaces the form with `auth.register.success.title`, for a new and a known address alike. The confirmation page at `/registrieren/bestaetigen` takes the token out of the address before it sends it and shows `auth.confirm.done` or `auth.confirm.invalid` like S80 (a reload after that shows `invalid`; a failure that says nothing about the link shows the S80 server text). The notice `auth.confirm.required` with „Bestätigungs-E-Mail erneut senden“ appears where a gated action was refused (the first in S5-16). **(v2.24, S5-13b; C142)** S03 opens at `/passwort` in place of the page (S01's „Passwort vergessen?“ closes the `login` outlet; from the login overlay it opens in a new tab, so the page under the overlay keeps its input); success replaces the form with `auth.reset.sent`, for a known and an unknown address alike. The new-password step at `/passwort/neu` takes the token out of the address and keeps it in memory; it sends it with the new password, shows `auth.reset.done.title` and „Zur Anmeldung“ after the change, and „Link nicht mehr gültig“ with „Neuen Link anfordern“ for a link the server refuses or after a reload. Every refused sign-in adds the fixed lockout note `auth.login.error.lockout` (🔧 5 attempts, 15 minutes) to S01's error summary, also in the overlay (R-AUTH-03, #319 decided in v2.23).

### 8.9 Organisations and members (v2.27)

Built in S5-16a (ARCHITECTURE C145; R-ORG-01, R-ORG-03, R-ORG-04). The endpoints are under `/api/v1/organizations` and need a sign-in (401 otherwise); every state-changing one is validated against antiforgery (SEC-02). The organisation comes from the route and is checked before anything else: a user who is no member gets **404**, a member below the required role **403** (TEN-05). An organisation id that is not a GUID is 400 `validation`. Organisation types are named `publicBody`, `company`, `association` (`org.create.type.public`, `.company`, `.association`), roles `owner`, `editor`, `reader` (`org.members.role.*`); other spellings are 400 `validation`.

- **`POST /organizations`** (R-ORG-01) — body `{ "name", "type" }`; signed in with a confirmed address (403 `email-unconfirmed` otherwise, SEC-10). The name is trimmed and then required and at most 120 characters (§7.2). **201 `{ "id" }`** with `Location` to the members of the new organisation; the creator is its Owner from the next request on. Errors: **400 `validation`** keyed `name` and `type`; **429 `rate-limit`** after 🔧 5 per day per user (§7.3, v2.51; a request refused with 403 does not count).
- **`GET /organizations`** (v2.31, S5-18; R-SHL-02, R-SHL-03) — every signed-in user. **200** `[ { "id", "name", "type", "role" } ]`: the organisations the user is a member of, with the user's `role` in each, sorted by name (German collation, then id); `[]` without a membership. The organisation filter of the request decides the list (TEN-01), so no route id is checked. The header reads it after the session probe and after the user created, joined or left an organisation; the client marks it as a background request (a failure shows nothing).
- **`GET /organizations/{orgId}/members`** — every member (Reader and up). **200** `{ "organization": { "id", "name", "type" }, "members": [ { "userId", "email", "role" } ] }`, Owners first, then Editors and Readers, each sorted by address. `email` is the member's account address (owner decision S5-16 4a: members see each other's addresses), `null` for an account deleted before S5-28 removes memberships with it.
- **`PATCH /organizations/{orgId}/members/{userId}`** (R-ORG-03) — Owner only; body `{ "role" }` (400 `validation` at `role`). **204**, also when the member already has that role. **404** for a user who is no member of this organisation; **409 `last-owner`** when the last Owner would lose the role — also an Owner demoting themself.
- **`DELETE /organizations/{orgId}/members/{userId}`** (R-ORG-03, R-ORG-04) — removes a member (Owner only) or, with the caller's own user id, leaves the organisation (every member). **204**; the membership is gone from the next request on (R-ORG-03). **404** for a user who is no member; **409 `last-owner`** for the last Owner, whether removed or leaving. A sole member is its last Owner, so it cannot leave; deleting an organisation is not part of v1 so far (S5-16a open point 4); it ends with the account of its only member (§8.13, v2.45).
- **Concurrency:** role changes and removals of one organisation run one after the other, so two Owners who demote or remove each other at the same moment leave one Owner (TEN-11).
- **Invitations (v2.29, S5-17a; ARCH C147; R-ORG-02, R-ORG-03).** An invitation is bound to the invited address (compared as the sign-in compares addresses, regardless of case), grants the role chosen on invitation, is valid 14 days 🔧 (`Organizations:Invitations:Lifetime`) and accepted at most once; only a hash of its link's token is stored (SEC-11). The link is `/organisation/einladung?token=…` of the client; the token always travels in a request body.
  - **`POST /organizations/{orgId}/invitations`** — Owner only; body `{ "email", "role" }`. The address is trimmed, required, a valid address and at most 256 characters; an address of a member of this organisation is refused (400 `validation` at `email`). An open invitation of the same address is replaced, so its link stops working (decision D3 (a)). The invitation e-mail (§7.6) goes out within the request: **201 `{ "id", "validDays" }`**; when it cannot be sent, **503 `email-delivery`** and the invitation is kept — inviting again replaces it. Rate limit „invitation“ of §7.3: 5 per hour 🔧 per signed-in user, its own counter (decision D8 (a)).
  - **`GET /organizations/{orgId}/invitations`** — Owner only (decision D4 (a)): **200** `[ { "id", "email", "role", "expiresAt" } ]`, the open invitations (not accepted, not expired) by address; S21 shows them as `org.invite.pending`.
  - **`DELETE /organizations/{orgId}/invitations/{id}`** (R-ORG-03) — Owner only; **204**; **404** for an invitation that is not open (accepted, expired and deleted, or of another organisation). Its link stops working.
  - **`POST /invitations/view`** — no sign-in needed (decision D5 (a)); body `{ "token" }`. **200** `{ "organizationName", "role", "addressMatches", "invitedEmail", "alreadyMember", "organizationId" }`: `addressMatches` is `null` when signed out; `invitedEmail` only when signed in with another address (for `org.invite.mismatch`); `organizationId` only for a member. **400 `validation`** at `token` for an unknown, expired, revoked, replaced or accepted link (`org.invite.invalid`) — except an accepted link opened by the new member, which answers with `alreadyMember: true`.
  - **`POST /invitations/accept`** — signed in with a confirmed address (403 `email-unconfirmed` otherwise, SEC-10; accepting never confirms the address, decision D6 (a)); body `{ "token" }`. **200 `{ "organizationId" }`**: the user is a member with the invitation's role from the next request on — also when the new member opens the accepted link again (decision D7 (a)). **403 `invitation-mismatch`** with `invitedEmail` for another address; the invitation stays open. **400 `validation`** at `token` otherwise.
  - Expired invitations, open or accepted, are deleted within an hour (decision D7 (a)).
  - **Screens (v2.30, S5-17b; ARCH C148):** on S21 an Owner sees „Offene Einladungen“ (address, role, `org.invite.pending`, „Einladung zurücknehmen“ without a dialog) and „Mitglied einladen“ (address and the role as radio buttons with their hints, no preselection, decision S5-17b 1 (a)). The page of the link (`/organisation/einladung`) keeps the token only in memory and removes it from the address; it shows organisation and role signed out with „Anmelden“ (S01 over the page) and „Konto erstellen“ (S02; then the link is opened again after the confirmation), „Einladung annehmen“ for the invited address, `org.invite.mismatch` for another one, `auth.confirm.required` with „erneut senden“ for an unconfirmed address, and „Einladung nicht mehr gültig“ (also after a reload).
- **Screens (v2.28, S5-16b; ARCH C146):** S20 at `/organisation` and S21 at `/organisation/{id}/mitglieder`, signed in only; reached from „Organisation“ in the menu „Konto“ since S5-18 (v2.31-2: S21 of the active organisation, S20 without a membership), before that by address and from S20 (decision 6a). S20 shows `pa-confirm-required-notice` for 403 `email-unconfirmed` and keeps the input. S21 lists the members (Owners first) with a role select and „Aus der Organisation entfernen“ (with a confirmation, decision 5a) for an Owner, the roles as text for everyone else, and „Organisation verlassen“ (with a confirmation) for every member; a role change saves at once; `last-owner` shows `org.members.lastOwner` in an error notice above the list; an organisation the user cannot see shows „Seite nicht gefunden“ (TEN-05).

### 8.10 Saved criteria lists (v2.35)

Built in S5-20a (ARCHITECTURE C153; R-SAV-01, R-SAV-02). The endpoints are under `/api/v1/configurations` and need a sign-in (401 otherwise); saving is validated against antiforgery (SEC-02). Saving and listing name their organisation in the body or the query (owner decision S5-20 B (a)) — never in a header — and check it before anything else: a user who is no member gets **404**, a member below the required role **403** (TEN-05). Reading one list takes the organisation from the stored list, so another organisation's list is **404** (TEN-01). Levels are named `A`, `B`, `Info`. Changing, deleting, copying and exporting a list are built in S5-21a (v2.37, ARCHITECTURE C155): they take the organisation from the stored list (404 for another organisation's list); the changes need Editor or Owner (403 below), a confirmed address (403 `email-unconfirmed`, SEC-10) and antiforgery, the export any member. No `ETag`/`If-Match` until migration step 5 (owner decision S5-21 2a). Share links follow with S5-23.

- **`POST /configurations`** (R-SAV-01) — Editor or Owner of `organizationId`, signed in with a confirmed address (403 `email-unconfirmed` otherwise, SEC-10). Body `{ "organizationId", "name", "selection": { "releaseVersion", "useCaseTemplateId", "appTypeIds", "productPartIds", "testTypeIds" }, "criteria": [ { "criterionRevisionId", "isIncluded", "overrideLevel", "overrideWeight", "note" } ] }` — the draft in the shape of the anonymous export (§7.2, ARCH §4.4), without `format`; unknown members are refused. The name is trimmed and then required and at most 120 characters (§7.2). The draft passes the export's check (EXP-07): every criterion of the selection exactly once, only the active release, the weight within 🔧 `Configurator:PriorityWeight` and only while B applies, a note ≤ 1 000; in addition an inactive use case is refused (CAT-18). The server resolves the recommendation of each criterion and stores it with the list (CAT-08). **201 `{ "id" }`** with `Location: /api/v1/configurations/{id}`. Errors: **400 `validation`** keyed `organizationId`, `name`, `selection…` and `criteria…` (the name's and the draft's errors in one answer), **400 `selection-excluded`**, **400 `release-mismatch`** at `selection.releaseVersion` (the release is no longer active), **404 `not-found`** for an unknown release, **413** above 1 MB. No rate limit (§7.3).
- **`GET /configurations/{id}`** (R-SAV-02) — every member of the list's organisation. **200** `{ "id", "organizationId", "name", "releaseVersion", "createdAt", "modifiedAt", "procurementProjectId", "selection": { "useCaseTemplateId", "appTypeIds", "productPartIds", "testTypeIds" }, "criteria": [ { "criterionRevisionId", "isIncluded", "resolvedLevel", "overrideLevel", "overrideWeight", "note" } ] }`: the selection by the keys of the pinned release, one decision per criterion by revision id; `resolvedLevel` is the recommendation when the list was saved, `overrideLevel` `null` while it applies. Texts and order come from §8.2 with `release=<releaseVersion>`. **404** for an unknown list or one of another organisation; an id that is not a GUID is 400 `validation`.
- **`PATCH /configurations/{id}/criteria/{criterionRevisionId}`** (R-SAV-03) — body `{ "isIncluded", "overrideLevel", "overrideWeight", "note" }`, the whole decision as a row of the save request names it; unknown members are refused. `isIncluded` required; the level `A`, `B`, `Info` or `null`; the weight within 🔧 `Configurator:PriorityWeight` and only while B applies; a note ≤ 1 000. Also on a list of an older release (owner decision S5-21 5a). **204**. Errors: **400 `validation`** keyed by those members, **404** for a criterion that is not on the list. Also on a project's copy (R-PRJ-06, v2.54).
- **`PUT /configurations/{id}/selection`** (R-SAV-03, „Auswahl ändern“; owner decision S5-21 3a) — body `{ "selection": { "releaseVersion", "useCaseTemplateId", "appTypeIds", "productPartIds", "testTypeIds" } }` under the list's release, checked as for saving (CAT-11, CAT-12, CAT-18). Every criterion of the new selection gets its recommendation for it; the decisions of criteria that stay are kept (a weight without a chosen level as „B chosen“ when the recommendation is no longer B, owner decision S5-21 a). **200 `{ "droppedDecisions": [ { "criterionRevisionId", "number", "title" } ] }`** — the criteria with a decision that left with the old selection (owner decision S5-21 4a; `number` `null` for „Geprüft nach …“, `title` the plain-language title, else the catalog title). Errors: **400 `validation`**, **400 `selection-excluded`**, **400 `release-mismatch`** at `selection.releaseVersion` when the body names another release or the list's release is no longer active (an older list is copied instead, owner decision S5-21 5a); **409 `project-copy`** for a project's copy, whose selection is fixed (R-PRJ-06, v2.54).
- **`DELETE /configurations/{id}`** (R-SAV-06) — **204**; the list and its rows are gone, project copies are separate lists and stay (D1); its share links are deleted with it and answer 404 (v2.45, S5-28a; before, their rows stayed). A project's copy answers **409 `project-copy`**: it goes only when the project's list is replaced (v2.54).
- **`POST /configurations/{id}/copies`** (R-LST-14, D6, CAT-22) — body `{ "release": "active" }`. A new list of the same organisation with the same name (owner decision S5-21 6a) on the active release, created by the caller; the source list is unchanged. Values the active release no longer allows (an inactive use case, a value a kept higher-layer value excludes) are dropped; decisions move to the criterion that continues theirs by key or successor key; a criterion that was split gives its whole decision to every part (v2.73). **201 `{ "id", "releaseVersion", "droppedValues": [ name ], "notCarried": [ { "criterionRevisionId", "number", "title" } ] }`** with `Location` of the new list: `droppedValues` for `criteria.list.copy.dropped`, `notCarried` — criteria of the old list with a decision that has no place — for `criteria.list.copy.notCarried`. Errors: **400 `validation`** at `release` (anything but `active`, or the list is already on the active release), **400 `selection-excluded`** when nothing complete is left, **404** without an active release.
- **`POST /configurations/{id}/exports`** (R-LST-12) — body `{ "format": "xlsx" | "csv" }`, every member of the list's organisation. The file of §8.3 under the list's own release (CAT-06), with the slug of its name; `Cache-Control: no-store`; usage event `ExportCreated` (§9.1). Errors: **400 `validation`** at `format`, **404**, **429** (§7.3 „Saved export“, per user).
- **`POST /configurations/{id}/share-links`** (R-SAV-04, SD15; v2.40, S5-23) — Editor or Owner of the list's organisation, a confirmed address (SEC-10), antiforgery. Body `{ "expiresOn": "yyyy-MM-dd" }`, the last day the link works: required, from tomorrow to today plus one year (🔧 `ShareLinks:MaxExpiryMonths` 12), both in Europe/Berlin (TEN-12). **201** `{ "id", "token", "expiresAt" }` — the only answer with the token; the link is `/geteilt/<token>`. Errors: **400 `validation`** at `expiresOn` (missing, today or earlier, later than the maximum), **403**, **404**. A project's copy → **409 `project-copy`**, after the role check (C59; v2.54).
- **`GET /configurations/{id}/share-links`** (R-SAV-04, S15; v2.40, v2.41) — Editor or Owner. **200** `{ "expiry": { "earliest", "default", "latest" }, "links": [ { "id", "createdAt", "expiresAt", "expiresOn" } ] }`: the last days a new link may have today — tomorrow, today plus 🔧 `ShareLinks:DefaultExpiryDays` (90) and today plus the maximum, counted in Europe/Berlin (`yyyy-MM-dd`) — and the links neither revoked nor expired, the oldest first, each with its chosen last day; never a token (v2.41, S5-24).
- **`DELETE /share-links/{id}`** (R-SAV-04, US-SAV-03; v2.40) — Editor or Owner of the link's organisation, a confirmed address, antiforgery. **204**, also for a link already revoked or expired; **404** for another organisation's link.
- **`GET /configurations?organizationId=`** (R-SAV-02, S14) — Reader and up. **200** `[ { "id", "name", "releaseVersion", "createdAt", "modifiedAt" } ]`, the most recently changed first, without the projects' copies (v2.54); the client sorts by name or date. No creator (owner decision S5-20 3a), no paging. **400 `validation`** at `organizationId` without it.


### 8.11 Configurator settings (v2.39)

Built in S5-22 (ARCHITECTURE C157; TECH_DEBT TD-45; owner decision S5-22 1a). The settings of the configurator the server decides, so the client keeps no copy of a 🔧 value.

- **`GET /api/v1/configurator/settings`** (R-LST-03) — open to everyone, no rate limit (like the catalog reads). **200** `{ "priorityWeight": { "min", "max" } }`: the range of a user weight of a B criterion, from `Configurator:PriorityWeight` (SD23: 1–10). `Cache-Control: no-store`, the default of every answer below `/api/v1` (TEN-04). The client loads it once per page load before S11 or a saved list opens; a failure shows the system state (offline notice or server page).
### 8.12 User preferences (v2.42)

Built in S5-25a (ARCHITECTURE C160; owner decisions S5-25 1a, 3, 4). The settings of R-SET-01 are stored per user in IdentityAccess; the client applies them after the sign-in (R-SET-02, A11Y-06; built in S5-25b, C161) and S60 changes them (built in S5-26, C162).

- **`GET /api/v1/account/preferences`** — needs a sign-in (401), no confirmed address. **200** `{ "language": "de", "appearance": "system" | "light" | "dark", "motion": "system" | "reduced", "contrast": "system" | "high" }`; a user who never saved any gets the defaults `de` and `system`, nothing is stored by reading. `Cache-Control: no-store` (TEN-04).
- **`PUT /api/v1/account/preferences`** — the same body, all four required, replaces the settings; antiforgery (SEC-02), no rate limit (§7.3 names none). **200** with the stored settings. **400** `validation` keyed by field for a missing or unknown value, a language other than `de`, and `contrast: "high"` until the high-contrast design is reviewed (H2, R-SET-04). The spellings are exact (lower case).

- (v3.0; R-SET-04, SD34) `contrast: "high"` stays refused until the high-contrast design is reviewed (H2); from then on it is accepted and stored like the other values. No other member changes.

### 8.13 Account deletion (v2.45)

Server part built in S5-28a (ARCHITECTURE C163; R-AUTH-10; owner decisions S5-28 1a, 2a, 3, 4, 5a, 6a and P1 – P3 of 2026-11-17), S61 in S5-28b (v2.46, C164).

- **`GET /api/v1/account`** (v2.46) — needs a sign-in (401), no confirmed address. **200** `{ "email", "emailConfirmed" }` of the signed-in user; **404** when the account was deleted. `Cache-Control: no-store` (TEN-04). S61 reads it when it opens.

- **`DELETE /api/v1/account`** — needs a sign-in (401) and the antiforgery token (SEC-02), no confirmed address; no body and no rate limit (§7.3 names none). The address the user types on S61 is compared in the client and is not sent (decision P2 (a)).
  - **204**: the account is deleted and the session ended — the session cookie is deleted and a new `XSRF-TOKEN` issued, as `POST /auth/logout` does. The client clears its in-memory state and opens the start page with the focus on its H1, without a message (decision P3 (a); R-AUTH-08).
  - **409 `sole-owner`** with `organizations: [ name ]`: the user is the only Owner of these organisations, which have other members; sorted by name. Nothing is changed. S61 shows `account.delete.soleOwner` for each (TEN-11).
  - **409 `conflict`** with `editorDisplayName: null` (v2.105): another request publishes or withdraws one of the user's entries at this moment. The organisations that end with the account may be deleted already; the account is not, and the next request finishes the deletion.
  - **404** when the account was deleted before.
- **Contributor profiles, entries and reports** (v2.105; S8-24; owner decisions S8-24 D1 (a), D2 (a); PRV-06, PRV-10): every entry published under one of the user's contributor profiles that is not withdrawn yet is withdrawn as §8.21 says, with the moment of the deletion — an entry from a project, a test result of the vendor side, an experience report, in whatever state. An experience report loses its text, its assistive-technology context, its product version and the notes of its assessments on every version (the purge of §8.21, in the transaction of its withdrawal); a test-result entry keeps its content. No row of an entry is deleted, so the tombstone and the later moderation record stay. A candidate whose entry was withdrawn this way reads `publication: null` and can be published anew by its organisation (§8.19). Then the profiles are **detached**: no account is linked to them any more. A profile stays with its display name, which stays taken (§8.18); nobody can publish under it or withdraw anything of it again. ⚖️ Whether the display name must be replaced or erased, and whether withdrawing is enough where the user asks for erasure, is the legal review's (O-4; ARCHITECTURE §16.2.1).
- **Product requests** (v2.105; owner decision S8-24 D3 (a)): the requests the account sent (§8.24) are deleted, decided or not. The administration log (§8.29) keeps the decision without the requester; it also keeps the account id of an administrator who deletes the account (O-4).
- **What is deleted:** the user's memberships; every organisation whose only member the user is, with its criteria lists, share links and invitations and, since v2.57, its procurement projects with their candidates, test evidences, assessments, private fields and the projects' copies of a list (TEN-11); the user's settings (§8.12) and unused account links (confirmation, password reset). The account itself stays as a row without address, user name, password or confirmation (ARCHITECTURE §9.3 keeps the row; decision 2a), and its security stamp changes, so the user's other sessions end with their next request (SEC-08; since v2.47, S5-29). The old address can register again.
- **What stays:** criteria lists and procurement projects the user created in an organisation that lives on (they belong to the organisation); invitations other organisations sent to the address, until they expire (R-ORG-02).
- **Screen S61** (v2.46; `/konto`, signed in only, „Konto“ in the menu „Konto“): for an unconfirmed address the notice `auth.confirm.required` with „erneut senden“ (R-AUTH-02) — export and deletion need no confirmed address; „Daten herunterladen“ saves the file of §8.4 under the server's name (R-AUTH-09); „Konto löschen“ opens the dialog `account.delete.confirm.*`, whose action stays unavailable (`aria-disabled`, with the visible reason `.unavailable`) until the typed address equals the account's exactly. A failed read of the account shows S80 in place.
- **Joined with later steps** (decision 3): contributor profiles, entries and experience reports since v2.105 (above); what step 7 adds to an entry (reports about it, counter-statements, the moderation record) is that step's. The procurement projects of an organisation that ends are deleted with it since v2.57, with the assessments of their candidates; the assessments are in the export (§8.4) since v2.70, the contributions since v2.105.
- **Step 7** (v3.0; R-MOD-16, SD35): the user's reports keep their content and lose the reporter; the user's published counter-statements are withdrawn with the moment of the deletion (§8.35); the withdrawal of the user's entries closes the open reports of them as `withdrawnByAuthor`, and their reporters get the e-mail of R-MOD-13; the log keeps the account id of a moderator who deletes the account ⚖️ (O-4). An uploaded file no version names goes with the account; the files of published versions stay (R-REP-10).

---

### 8.14 Directory search (v2.76)

```jsonc
// GET /api/v1/directory/products?q=office&useCase=hr&appTypeIds[]=web&testTypeIds[]=softwareTest&testKinds[]=other
//                                &channel=independent&sort=name&page=1&pageSize=20        (public, no account)
{
  "total": 23, "page": 1, "pageSize": 20,
  "items": [
    { "id": "…", "name": "Beispiel Office", "vendor": "Beispiel GmbH",
      "appTypes": [ { "id": "web", "name": "Website oder Webanwendung" } ],
      "vendorEntryCount": 1, "independentEntryCount": 2, "reportCount": 1,
      "lastPublishedAt": "2026-03-11T09:00:00+00:00",
      "useCaseEntryCount": 1 }   // only with useCase, else null
  ]
}
```

- Every parameter is optional. `q` (at most 200 characters) is found without case and white-space differences in name or vendor; `%` and `_` are literal. `testKinds[]` is `other` and/or `own`, an alternative to `testTypeIds[]`; `channel` is `vendorOrAuditor` or `independent`, absent for both. `sort` is exactly `name` (default), `recent` or `entries`; `page` from 1, `pageSize` 1 – 20 (default 20).
- A product is listed iff it is not merged into another and **one** of its visible entries meets every filter that is set (`ARCH` C210); the counts cover every visible entry. *v2.102 (S8-22b):* the entries of a product are its own and those of the products merged into it (§8.31) — for the filters, the counts, `lastPublishedAt`, the app types and `sort=entries`; the name and vendor of a merged product are not searched. The item carries facts only (R-DIR-05).
- 400 `validation` for an unknown key or value or a number out of range, keyed by the query name (`appTypeIds[1]`, `sort`); 400 `selection-excluded` for a combination the exclusion rules of the active release forbid.
- Public and cached (`ETag`, `public, max-age=3600, must-revalidate`); `Content-Language: de`, `Vary: Accept-Language` (API-06).

- (v3.0; R-REP-09) `hasReport=true` limits the result to products with a visible entry that meets every other filter and whose current version has a conformance report (§8.37). (R-MOD-11) A restricted entry is not visible: it is in no count and meets no filter.

### 8.15 Product page (v2.77)

```jsonc
// GET /api/v1/directory/products/{id}                                   (public, no account)
{ "id": "…", "name": "Beispiel Office", "vendor": "Beispiel GmbH", "websiteUrl": "https://office.example",
  "vendorEntryCount": 1, "independentEntryCount": 2, "reportCount": 1,
  "lastPublishedAt": "2026-03-11T09:00:00+00:00" }

// GET /api/v1/directory/products/{id}/entries                           (public, no account)
{
  "product": { "id": "…", "name": "Beispiel Office", "vendor": "Beispiel GmbH" },
  "entries": [                              // test-result entries; Kanal 1 first, then newest first
    { "id": "…",
      "channel": "vendorOrAuditor",         // vendorOrAuditor | independent
      "originKind": "vendorPublication",    // vendorPublication | workspacePublication
      "contributor": { "displayName": "Prüfstelle Nord", "kind": "auditor" },   // individual | institution | vendor | auditor
      "version": 2, "publishedAt": "2026-03-11T09:00:00+00:00", "catalogRelease": "2026.1",
      "wasTested": true,                    // always a boolean
      "ageInMonths": 8, "isStale": false,
      "documentation": {                    // signal 1 — stored
        "testEvidences": [
          { "kind": "procedure",            // procedure | other | own
            "testType": "BIT inklusiv Software-Test",   // catalog name; the stated name for other; null for own
            "testedBy": "…", "testDate": "2026-02-10", "testedVersion": "4.2", "evidenceUrl": "https://…" } ] },
      "fulfillment": {                      // signal 2 — computed per request against the entry's own scope
        "fulfilled": 51, "slightRestriction": 3, "restriction": 12, "barrier": 5, "blockade": 9,
        "notApplicable": 4, "unknown": 6, "notCovered": 0 },   // null for an entry without assessments
      "context": { "source": "vendorDeclared",          // projectSelection | vendorDeclared | contributorDeclared
                   "appTypes": [ { "id": "web", "name": "Website oder Webanwendung" } ],
                   "useCases": [] },        // null when the entry states none
      "procedureAnswers": null }            // only in the comparison (§8.16)
  ],
  "experienceReports": [                    // newest first; no wasTested, no documentation, no counts
    { "id": "…", "contributor": { "displayName": "Nutzerin 42", "kind": "individual" },
      "version": 1, "publishedAt": "2026-08-21T10:00:00+00:00", "ageInMonths": 3, "isStale": false,
      "assistiveTechnologyContext": "…", "productVersionUsed": "4.2", "narrative": "…",
      "context": { "source": "contributorDeclared", "appTypes": [ … ], "useCases": [] },
      "assessments": [ { "criterionRevisionId": 17, "number": "9.1.1.1", "title": "…", "plainLanguageTitle": null,
                         "value": "barrier", "note": "…" } ] }
  ],
  "comparison": null                        // only in the comparison (§8.16)
}
```

- A product has a page while it is not merged into another and has at least one visible entry (`ARCH` C210, C212); otherwise both addresses answer 404 `not-found`. *v2.102 (S8-22b):* a visible entry of a product merged into it counts, and both addresses of a **merged product answer its target** — `id`, name, vendor and the statements of the target and of every product merged into it; the client replaces the address by the answered `id` (§8.31).
- No field of either answer is a score, a rating, a percentage, a total or an overall status; the eight counts are always complete and in this order, and nothing is ordered by them (SIG-02, SIG-07, D3). `documentation` and `fulfillment` share no field (SIG-04). A field that is not listed here does not exist: no organisation, account, candidate, consent record or profile id (PRV-03, PRV-04, PRV-08).
- `documentation` has no report fields until `ConformanceReport` exists (P1, M7.3; v2.110-1).
- `ageInMonths` counts full calendar months since the current version was published; `isStale` is true from the day after 🔧 `Directory:Entries:StaleAfterMonths` (18, SD7) months, both in days of the application's time zone.
- `value` of a report's assessment is a level of the scale (`fulfilled`, `slightRestriction`, `restriction`, `barrier`, `blockade`, `notApplicable`); a report lists only what it assessed.
- Public and cached with an `ETag` like the search (§8.14), but for 🔧 five minutes: `public, max-age=300, must-revalidate` (`Directory:Entries:CacheAge`; owner decision O-S8-4, v2.87) — a withdrawn entry and the purged content of a withdrawn report (§8.21) reach an anonymous reader at most that much later. `Content-Language: de`, `Vary: Accept-Language` (TEN-04, API-06).
- With `configurationId` the entries request is the comparison with a criteria list of the caller's organisation (R-ENT-04): authenticated and never cached; anonymous it is 401 (§8.16).

- (v3.0) `documentation` gains `conformanceReport` (§8.37; R-REP-08); every entry and every experience report gains `statements` (§8.35; R-CST-04). No answer says whether an entry was reported or is under review (R-MOD-04); a restricted entry is in no answer (R-MOD-11).

### 8.16 Entry detail and comparison with a criteria list (v2.78)

```jsonc
// GET /api/v1/directory/entries/{id}                 (public, no account; ?version=1 for an earlier version)
{
  "product": { "id": "…", "name": "Beispiel Office", "vendor": "Beispiel GmbH" },
  "entry": { … },                           // the entry of §8.15, with the version that is shown
  "isCurrentVersion": true,
  "versions": [ { "version": 2, "publishedAt": "2026-03-11T09:00:00+00:00", "isCurrent": true },
                { "version": 1, "publishedAt": "2025-11-02T10:00:00+00:00", "isCurrent": false } ],
  "assessments": [                          // „Einschätzung je Kriterium“; null for an entry without assessments
    { "criterionRevisionId": 17, "number": "9.1.1.1", "title": "…", "plainLanguageTitle": null,
      "value": "restriction", "note": "…" } ],
  "comparison": null
}

// GET /api/v1/directory/entries/{id}?configurationId={list}             (signed in, member of the list's organisation)
// GET /api/v1/directory/products/{id}/entries?configurationId={list}
{
  …,
  "entry": { …,                             // in the entries answer: every item of "entries"
    "fulfillment": { "fulfilled": 51, "slightRestriction": 3, "restriction": 12, "barrier": 5, "blockade": 9,
                     "notApplicable": 4, "unknown": 6, "notCovered": 2 },   // the list's criteria; still exactly eight counts
    "procedureAnswers": [ { "criterionRevisionId": 90, "testTypeId": "softwareTest",
                            "title": "Geprüft nach BIT inklusiv Software-Test", "answer": "yes" } ] },   // yes | no | notStated
  "assessments": [ …, { "criterionRevisionId": 31, "number": "9.4.1.3", "title": "…", "plainLanguageTitle": null,
                        "value": "notCovered", "note": null } ],
  "comparison": { "configurationId": "…", "name": "Liste HR-Software", "release": "2026.2" }
}
```

- The entry detail exists for a visible test-result entry *(v2.102, S8-22b: also of a merged product — `product` then names its target, §8.31; until then „of a product that is not merged“)*; an unknown or hidden entry and an experience report answer 404. `version` is a whole number from 1 (else 400); a version the entry does not have is 404. Public and cached like the product page (five minutes 🔧, §8.15).
- **Comparison.** With `configurationId` both requests are answered only for a signed-in member of the organisation the list belongs to (any role): anonymous 401; a list of another organisation or one that does not exist 404 — the same answer for both, never 403; a value that is not one id 400. The answer is never cached (`no-store`). A request that carries the parameter never gets the public answer.
- Compared are the included requirement criteria of the list, in the order of its catalog release: the level the entry states for the criterion (after a 1:1 rename, the level stated under the old criterion), `unknown` where the entry's catalog release had the criterion but the entry has no value, `notCovered` where that release did not have it — which is neither „Nicht eingeschätzt“ nor a barrier (CAT-04). `fulfillment` counts these values; an entry without assessments keeps `fulfillment: null` and `assessments: null`.
- `procedureAnswers` covers the included procedure criteria of the list: `yes` when the entry has an evidence of that procedure, `no` when it was not tested, else `notStated`. They are never counted (CAT-17).
- `comparison` names the list beside the entries; `fulfillment` holds the eight counts and nothing else in both variants (SIG-07). Experience reports are the same in both variants.

- (v3.0) `entry` carries `documentation.conformanceReport` of the version shown and the `statements` of the entry (§8.35, §8.37). A restricted entry answers 404 for every version, with or without `configurationId` (R-MOD-11); its author reads it through §8.36.

### 8.17 Application settings (v2.83)

Built in S8-07 (ARCHITECTURE C218; TECH_DEBT TD-108). Like §8.11, a 🔧 value the server decides and the client needs is served, not copied.

- **`GET /api/v1/settings`** — open to everyone, no rate limit (like the catalog reads). **200** `{ "timeZone": "Europe/Berlin" }`: 🔧 `App:TimeZone` (SD23, S7-16) as an IANA name, the zone of every calendar day the API names or checks. Anonymous `Cache-Control: public, max-age=3600, must-revalidate`; signed in `no-cache,no-store` from the session renewal (ARCHITECTURE §9.6). The client loads it once per page load before a page that shows a date of the server opens; a failure shows the system state (offline notice or server page) and the page does not open.
- **Use on the client:** the day of every date-time the API sends (`publishedAt`, `lastPublishedAt`, `modifiedAt`, `createdAt`) is shown in this zone, as „14.05.2026“: S40, the entry row, entry card and report card (S41, S42), S14, S15 and S30. A calendar day the API sends as `yyyy-MM-dd` (`testDate`, `expiresOn`) is shown as it is, without a zone.

- (v3.0) The answer gains `adviceUrl` and `externalDirectories` (§8.39).

### 8.18 Contributor profiles (v2.84)

```jsonc
// GET /api/v1/contributor-profiles        (signed in; the user's own profiles, oldest first; no-store)
[
  { "id": "5f0c…", "displayName": "Lese Lupe", "kind": "individual", "createdAt": "2026-12-07T09:00:00+00:00" }
]

// POST /api/v1/contributor-profiles       (signed in, confirmed address, antiforgery) → 201 with one such object
{ "displayName": "  Lese   Lupe ", "kind": "individual" }     // kind: individual | institution | vendor | auditor
```

- **Normal form.** The display name is stored and answered in its normal form: white space removed at both ends, every run of white space inside as one space, Unicode form NFC. The limit of §7.2 (60) is counted on it. An empty name, one that is too long or one with a control character (also U+0000) answers 400 `validation` at `displayName`, a missing or unknown kind at `kind`.
- **Uniqueness.** A name is taken when a profile of any user — also of the same user — has the same normal form apart from case: 409 `display-name-taken`. „Zoé“ and „Zoe“ are different names, „Lese Lupe“ and „LeseLupe“ too. The answer never says whose profile it is.
- **Gate.** Creating needs a confirmed address (403 `email-unconfirmed`, SEC-10) and no organisation (PUB-04); listing needs only the sign-in. *v3.4 (S9-06, O-36 (a)):* creating is limited to 5 requests per day per user 🔧 (§7.3): 429 `rate-limit` with `retryAfterMinutes`, which S50 shows as `errors.rateLimit` in its error summary. Listing has no limit.
- **Identity (PRV-04).** The answers hold these four fields and nothing of the account. `id` is given to the profile's own user only and is what the publication requests send as `contributorProfileId`; the directory never shows it. Several profiles of one user appear together only here and in the user's own export (§8.4).
- **No change.** There is no endpoint that renames a profile, changes its kind or deletes it; account deletion detaches profiles and leaves them as they are (R-AUTH-10, §8.13 v2.105).

### 8.19 Publication of a candidate (v2.85)

```jsonc
// POST /api/v1/candidates/{id}/publication   (Owner or Editor, confirmed address, antiforgery; 20 per hour per user, §7.3)
{
  "contributorProfileId": "5f0c…",                     // one of the caller's profiles (§8.18)
  "productIdentity": { "softwareProductId": "9b1e…" }, // or { "createNew": true }; see below
  "clientRequestId": "c1d2…"                           // a new UUID per form instance (PUB-06)
}
// → 200
{ "softwareProductId": "9b1e…", "entryId": "a7c4…", "versionNumber": 1, "publishedAt": "2026-12-07T09:00:00+00:00" }
```

- **Always „Unabhängige Angaben“.** The body has no channel; a `channel` member is refused like every unknown member (400, PUB-09).
- **Product (R-PUB-03).** `productIdentity` names a product of the directory (one merged into another means its target) or asks for a new one, which is made from the candidate's name, vendor and website. It is **not read** when the candidate is linked to a product or has an entry already — the client then skips step 1 and may leave it out. After its first publication the candidate is linked to the product; a link it has is never rewritten. *v3.2 (S9-04):* a linked product that was merged since means its target — a first publication creates the entry there, a republication adds its version to the candidate's entry, which keeps its stored product and is shown under the target (§8.31) —, and `softwareProductId` of the answer names the target. 400 `validation` at `productIdentity`: both members, none where one is needed, or an unknown product.
- **Profile (R-PUB-05, R-PUB-07).** 400 `validation` at `contributorProfileId` for a missing or unknown profile and for one of another user — one answer for all three (PRV-04). Any kind of profile may publish. When the candidate has an entry that is not withdrawn, the request publishes a **new version** of it, under the profile of the first publication only: another profile answers 409 `profile-mismatch`. After a withdrawal the next publication creates a new entry.
- **Blocked (R-PUB-02).** 422 `test-status-unknown` with a field error at `testStatus` while the test status is „Nicht bekannt“ (SIG-10); 422 `no-criteria-list` while the project has no criteria list (PUB-14). 409 `project-archived` for an archived project.
- **What is published.** „Geprüft: Ja/Nein“; with „Ja“ the test evidences without the qualification note; the app types and the use case of the project's list; one assessment per included requirement criterion of that list, „Nicht eingeschätzt“ where the candidate has none, with its note. Never: contacts, internal notes, the functional summary, anything of the project or the organisation (PRV-01, PRV-02).
- **Idempotent (PUB-06).** The same `clientRequestId` with the same body answers the same 200 again and publishes nothing new — also when the candidate changed in between. The same id with another body, or for another candidate, answers 409 `request-conflict`.
- **One at a time.** While another request publishes or withdraws the same entry: 409 `conflict` with `editorDisplayName: null`; the client may send the request again.


### 8.20 The published state of a candidate (v2.86)

```jsonc
// GET /api/v1/candidates/{id}   (also the answers of PATCH and PUT …/test-status)
{
  "id": "…", "name": "…",                      // … the members as before
  "publication": {                             // null while the candidate has no entry that is not withdrawn
    "softwareProductId": "9b1e…",              // the product page S41
    "entryId": "a7c4…",
    "firstPublishedAt": "2026-12-07T09:00:00+00:00",   // „Im Produktverzeichnis seit …“
    "publishedAt": "2026-12-09T14:30:00+00:00",        // the version the directory shows: „Veröffentlicht am …“
    "versionNumber": 2,
    "profileDisplayName": "Beschaffung Nord",  // null when the profile is gone
    "ownProfile": true,                        // false → `candidate.published.otherProfile` instead of „Eintrag aktualisieren“
    "contributorProfileId": "5f0c…",           // only with ownProfile; otherwise null
    "changedSince": false                      // true → `candidate.published.changed`
  }
}

// GET /api/v1/projects/{id}   → candidates[]
{ "id": "…", "name": "…", "publication": { "softwareProductId": "9b1e…", "firstPublishedAt": "2026-12-07T09:00:00+00:00" } }   // or null
```

- **Who reads what (PRV-04).** Every member of the organisation, Readers too, reads the display name of the profile — the name the directory shows to everyone — and whether the profile is their own. The profile's id is given to its own user alone, for the next publication (§8.19).
- **`changedSince` (R-PUB-09).** True when the name, the vendor, the test status, a test evidence (added, removed, or one of its published fields changed) or an assessment changed after `publishedAt`. Not for the contacts, the internal notes, a qualification note, the website or the functional summary. A change that was taken back still counts; a change of the project's criteria list does not.
- **Withdrawn.** After a withdrawal `publication` is null at once, whoever withdrew; the next publication creates a new entry (§8.19).
- **Removed candidate (R-CAN-09).** The entry stays in the directory as it is and no longer names the candidate.
- **Restricted (v3.0; R-MOD-12).** `publication` gains `"state": "published" | "restricted"`, in the candidate answer and in the project's list of candidates. `published` also while the entry is flagged or under review. For `restricted` the client shows „Eingeschränkt“ and offers no link into the directory; the moderator's reason is not part of this answer. After a moderator's withdrawal `publication` is null, as after any withdrawal.


### 8.21 Withdrawal of an entry (v2.87)

R-PUB-08, R-CTR-05, R-CTR-06 (S8-11; ARCHITECTURE §7.2, C224).

- **`DELETE /api/v1/directory/entries/{id}`** — one endpoint for an entry published from a project, a test result of a vendor or an auditor, and an experience report. No body, no `If-Match`. **204**, also when the entry was withdrawn before. Antiforgery as for every change; no e-mail confirmation and no rate limit — withdrawing must not be harder than publishing.
- **Who (TEN-10).** The user of the contributor profile the entry was published under, for every kind. For an entry published from a project, also an Editor or Owner of that organisation, with or without the profile (R-PUB-07); after the candidate was removed only the profile's user (R-CAN-09).
- **Answers.** 401 anonymous. 400 `validation` for an id that is no GUID. **403** for a member of the project's organisation below Editor. **404** `not-found` for everyone else and for an unknown entry — the same answer, so it does not say whose entry it is (PRV-04). **409** `conflict` with `editorDisplayName: null` while another request publishes or withdraws the same entry (§8.19): the client may send the request again.
- **What happens.** The entry is withdrawn with the moment of the withdrawal and is in no public answer any more: not counted or found by the search (§8.14), not on the product page (§8.15), 404 as an entry detail (§8.16); a product without a visible entry has no page. A cache may show the earlier answer for up to five minutes 🔧 (§8.15), the search for up to an hour. The candidate it was published from reads `publication: null` at once and is otherwise unchanged (§8.20). Nothing is deleted (MOD-04). The entry is never published again: the next publication creates a new entry (§8.19; Flow E answers 409 `entry-withdrawn`).
- **Experience report (R-CTR-06, PRV-10).** Withdrawing it withdraws the consent: in the same transaction the report's text, its assistive-technology context, its product version and the notes of its assessments are removed on every version. What stays is a tombstone — the entry and its versions with their dates, the withdrawal date, when consent was given and to which text version, and the assessed values. 🔧 ⚖️ timing: immediately; no other timing is built.
- **Tombstones** are shown in no public answer. The list „Meine Beiträge“ (R-CTR-05, S53) shows a withdrawn item with its status and `contribute.mine.item.withdrawnAt`; its endpoint is §8.28 (v2.96).

- **Step 7 (v3.0; R-MOD-10, R-MOD-11, R-CST-07, R-REP-07).** A restricted entry is withdrawn through this endpoint like a visible one, by the same people. Withdrawing an entry closes its open reports as `withdrawnByAuthor` and hides its counter-statements and its conformance-report file with it. An experience report that a **moderator** withdrew keeps its text (R-MOD-14); this endpoint, called by its author afterwards, purges it as above and answers 204 — the one case in which a withdrawn entry still changes (N7 ⚖️).

### 8.22 Identity matches (v2.89)

```jsonc
// GET /api/v1/directory/products/identity-matches?name=Beispiel%20Office&vendor=Beispiel%20GmbH   (signed in; 30 per minute per user, §7.3)
// → 200
{ "matches": [ { "id": "9b1e…", "name": "Beispiel Office", "vendor": "Beispiel GmbH", "websiteUrl": "https://…" } ] }   // or []
```

- **What it offers (R-PUB-03, PUB-07).** The stored products whose name is similar to `name` by trigram similarity, at most 🔧 `Directory:Identity:MaxMatches` (10): the more similar vendor first, then the more similar name. `vendor` never excludes a product, it only orders. A product merged into another is never offered. It is the one source of matches for S35 step 1, S55 and the name hint of S33, so the same input gets the same products everywhere. The id is what the publication sends as `productIdentity.softwareProductId` (§8.19).
- **Facts only.** A match is the product's id, name, vendor and website — nothing about its accessibility, no similarity value, no count.
- **Who.** Every signed-in user — also without an organisation or a confirmed address (asking writes nothing); anonymous 401. Never cached.
- **Refused.** 400 `validation` at `name` when it is missing, has fewer than 3 or more than 200 characters after trimming, or holds a control character; at `vendor` for more than 200 characters or a control character.

### 8.23 Experience report (v2.91)

```jsonc
// POST /api/v1/directory/products/{id}/contributions   (signed in, confirmed address; 5 per hour and 20 per day per user, §7.3)
{
  "contributorProfileId": "…",
  "clientRequestId": "…",
  "narrative": "Das Formular für Urlaubsanträge lässt sich nur mit der Maus absenden.",   // required, ≤ 5 000
  "assistiveTechnologyContext": "Screenreader",                                          // optional, ≤ 200
  "productVersionUsed": "12.3",                                                          // optional, ≤ 200
  "context": { "appTypeIds": ["web"] },                                                  // optional
  "consent": { "given": true, "textVersion": "2026-1" },                                 // required ⚖️
  "assessments": [ { "criterionRevisionId": 4711, "value": "barrier", "note": "…" } ]    // optional; note ≤ 1 000
}
// → 200
{ "softwareProductId": "…", "entryId": "…", "versionNumber": 1, "publishedAt": "2026-12-08T10:15:00+00:00" }
```

- **What it publishes (R-CTR-02, PUB-03, PUB-16).** An experience report about the product `{id}` under one of the caller's contributor profiles: always an independent statement („Unabhängige Angaben“), without a test status, a test evidence or a use case. The body has no member for any of them, and an unknown member — `channel`, a use case in any place, `wasTested` — answers 400. The texts are trimmed; an empty optional text is stored as none. A product that was merged into another means that product, which the answer names.
- **Only an existing product (R-CTR-04, PUB-03).** An id that is not in the directory answers 404 `not-found`, whose `detail` names the product request; this path never creates a product.
- **Always a new report (R-CTR-05; owner decision O-S8-10).** A report is not updated: its author withdraws it (§8.21) and writes a new one, and earlier versions are shown nowhere. Every request publishes a new entry with version 1, and the same profile may report on the same product more than once.
- **Who (PUB-04, SEC-10, PRV-04).** A signed-in user with a confirmed address (403 `email-unconfirmed` otherwise) and a contributor profile of their own: a missing profile, an unknown one and one of somebody else answer the same 400 at `contributorProfileId`. No organisation is needed or read. A profile of any kind may report.
- **Consent (PRV-09) ⚖️.** Without `consent.given: true` nothing is published: 422 `consent-required` with a field error at `consent`; when other fields are wrong too, one 400 `validation` that lists `consent` with them, so a form shows all its errors at once. `consent.textVersion` must be the version of the consent text shown now (🔧 `Directory:Contribution:ConsentTextVersion`, `2026-1`); another one answers 400 at `consent.textVersion` — a tab that shows an older wording loads the form again. The moment of the consent is the server's clock. Neither the moment nor the text version is part of any answer of the directory.
- **How many assessments (v3.4; §7.2, O-39).** A body with more assessments than the active release has criteria answers 400 `validation` with one error at `assessments`, before the product is looked up and before any single assessment is checked. Up to that number each assessment is checked as before (a criterion once, only an offered one).
- **App types (PUB-16, C57).** Optional; a key the catalog does not know answers 400 at `context.appTypeIds[i]`, a combination the exclusion rules of the active release forbid 400 `selection-excluded`. They are published as the contributor's own statement (`contributorDeclared`, §8.15).
- **Assessments (R-CTR-03, CAT-15).** Optional, each of a requirement criterion of the **active** catalog release, to which the report is pinned. With app types stated: a criterion that applies to one of them — across all product parts, a report selects none — with a level its procedures allow for these app types (the union, all six without a procedure text). Without a statement: every requirement criterion that applies to any app type, with any of the six levels. `value` is `fulfilled`, `slightRestriction`, `restriction`, `barrier`, `blockade` or `notApplicable`, never `unknown`: a criterion that is not assessed is left out, and only the assessed ones are stored. 400 at `assessments[i].criterionRevisionId` for a criterion that is not offered (another release, a „Geprüft nach …“ criterion, another app type) or named twice, at `assessments[i].value` for a level it does not allow, at `assessments[i].note` for more than 1 000 characters. Release, criteria and levels are read from the catalog at the moment of the request, never taken from the client.
- **Idempotent (PUB-06).** The same `clientRequestId` with the same content answers the same 200 again and publishes nothing new; the order of app types and assessments does not matter. The same id with other content, or for another product, answers 409 `request-conflict`.
- **Other answers.** 400 `validation` at `clientRequestId`, `narrative`, `assistiveTechnologyContext`, `productVersionUsed` (missing or too long) or for an `{id}` that is no GUID; 400 `antiforgery`; 401; 404 `not-found` while no catalog release is active; 429 `rate-limit` with `retryAfterMinutes` — 60 for the hourly window, which counts every request, 1 440 for the daily one, which counts the requests whose body was in order (`contribute.report.rateLimited`).
- **In the directory (SIG-06, SIG-12).** The report appears under `experienceReports` of the product's entries (§8.15) with its own assistive-technology context and its assessments as a plain list; it has no counts and no test status in any answer, the search counts it as `reportCount` only, and it has no entry detail (§8.16: 404).

### 8.24 Product request (v2.92)

```jsonc
// POST /api/v1/directory/product-identity-requests   (signed in, confirmed address; 5 per day per user, §7.3)
{ "name": "Beispiel Office", "vendor": "Beispiel GmbH", "website": "https://example.org/office" }   // website optional
// → 201
{ "id": "…", "reviewWorkingDays": 5 }
```

- **What it does (R-CTR-04, PUB-03).** It stores the proposal of a product that is not in the directory for the review of the platform's administration (S81, R-ADM-02). It creates no product and publishes nothing: the product exists once the request is accepted. `reviewWorkingDays` is the 🔧 number of `contribute.productRequest.sent` (`Directory:ProductRequests:ReviewWorkingDays`, 5), so the client keeps no copy of it.
- **Fields (§7.2).** `name` and `vendor` required, 1 – 200 characters after trimming, without control characters; `website` optional, an `https://` address of at most 2 048 characters, an empty one counts as none. 400 `validation` at `name`, `vendor` or `website`; an unknown member is refused.
- **Who (SEC-10, PUB-04).** A signed-in user with a confirmed address (403 `email-unconfirmed` otherwise) — the answer to a request comes by e-mail. No organisation and no contributor profile is needed or read.
- **The requester (owner decision S8-13 2 (a)).** The request is stored with the account that sent it, so that the acceptance or the rejection can be mailed (S8-22). It is never public, names no contributor profile and is linked to no entry; no answer of the directory returns it or the account.
- **Again.** The same proposal sent twice is stored twice (owner decision S8-13b 2 (a)).
- **Other answers.** 400 `antiforgery`; 401; 429 `rate-limit`.

### 8.25 Criteria an experience report may assess (v2.92)

```jsonc
// GET /api/v1/directory/contribution-criteria?appTypeIds[]=web&appTypeIds[]=mobileOpen   (signed in)
// → 200
{
  "release": "2026.1",
  "criteria": [
    { "criterionRevisionId": 4711, "number": "9.1.1.1", "title": "…", "plainLanguageTitle": null,
      "productPart": { "id": "base", "name": "Basisfunktionalität" },      // or null
      "allowedValues": ["fulfilled", "slightRestriction", "restriction", "barrier", "blockade", "notApplicable"] }
  ]
}
```

- **What it offers (R-CTR-03, CAT-15).** Under the active catalog release, in catalog order: with `appTypeIds[]` the requirement criteria that apply to one of these app types — across all product parts, a report selects none — each with the levels its procedures allow for these app types (the union, all six without a procedure text); without `appTypeIds[]` every requirement criterion that applies to any app type, each with all six levels. Never a „Geprüft nach …“ criterion. An app type to which no criterion applies gives an empty list.
- **One rule with the report.** It is the resolution the report endpoint checks against (§8.23): a criterion of this answer with one of its `allowedValues` is accepted for the same app types, every other criterion or level is refused. S51 asks again when the stated app types change.
- **`productPart`** is the product part the K6 list groups the criterion under: of the rules that match the app types, the named part first in the catalog's order; `null` for a criterion of no particular part.
- **Catalog data only.** Nothing about a product, an entry or a person. The member is `allowedValues`: no answer of the directory has a member named like a rating (SIG-02).
- **Who.** Every signed-in user, also without a confirmed address or an organisation (reading writes nothing); anonymous 401. Never cached, because which release is active is never cached; no rate limit of its own.
- **Refused.** 400 `validation` at `appTypeIds[i]` for an unknown key; 400 `selection-excluded`; 404 `not-found` while no catalog release is active.

### 8.26 Vendor publication (v2.94)

```jsonc
// POST /api/v1/directory/vendor-publications            (signed in, confirmed address; 20 per hour per user for both, §7.3)
// PUT  /api/v1/directory/vendor-publications/{entryId}  (a new version of the same entry; `productIdentity` is not read)
{
  "contributorProfileId": "…",                                    // a vendor or auditor profile of the caller (§8.18)
  "clientRequestId": "…",                                         // a new UUID per form instance (PUB-06)
  "productIdentity": { "softwareProductId": "9b1e…" },            // or { "name": "…", "vendor": "…", "website": "https://…" }
  "context": { "appTypeIds": ["web"], "useCaseTemplateIds": ["hr"] },   // at least one app type; use cases optional
  "wasTested": true,
  "testEvidences": [ { "testKind": "procedure", "testTypeId": "bikWeb", "otherTestTypeName": null,
                       "testedBy": "Prüfstelle Nord", "testDate": "2026-11-09",
                       "testedVersion": "4.2", "evidenceUrl": "https://…" } ],
  "scope": { "productPartIds": ["base", "video"] },               // only together with assessments
  "assessments": [ { "criterionRevisionId": 4711, "value": "restriction", "note": "…" } ],   // optional; note ≤ 1 000
  "consent": { "givenBy": "Leitung IT", "onBehalfOf": "Beispiel GmbH", "consentedAt": "2026-12-02",
               "evidenceNote": "schriftlich per E-Mail", "confirmed": true }                   // required ⚖️
}
// → 200
{ "softwareProductId": "9b1e…", "entryId": "a7c4…", "versionNumber": 1, "publishedAt": "2026-12-09T10:15:00+00:00" }
```

- **Always „Angaben der Anbieterseite“ (R-VEN-01, PUB-08).** The body has no channel; a `channel` member is refused like every unknown member (400), and so is any member that would name an organisation, a project or a candidate. The texts are trimmed; an empty optional text is stored as none.
- **How much (v3.4; §7.2, O-39).** More than 🔧 20 `testEvidences` answer 400 `validation` with one error at `testEvidences` and none for the single evidences; more `assessments` than the active release has criteria answer 400 `validation` at `assessments`. Both hold for `POST`, `PUT` and the two previews (§8.27). **`GET /api/v1/directory/vendor-publications/settings`** (signed in, 401 otherwise; `no-store`) answers `{ "maxTestEvidences": 20 }`, the configured limit: S55 reads it with its other data and offers „Weiteren Prüfnachweis hinzufügen“ only below it.
- **Who (PUB-04, PUB-08, SEC-10, PRV-04).** A signed-in user with a confirmed address (403 `email-unconfirmed` otherwise) and a contributor profile of their own of the kind vendor or auditor. A missing profile, an unknown one and one of somebody else answer the same 400 at `contributorProfileId`. The caller's own profile of another kind answers **403 `profile-kind`**, before any other check of the body: the client leads to the profile creation. No organisation is needed or read.
- **Product (R-VEN-02, PUB-07).** `productIdentity` is either `softwareProductId` — a product of the directory, as the identity matches offer it (§8.22); one merged into another means its target; its stored vendor and website stay as they are — or `name`, `vendor` (both required, 1 – 200 characters, no control character) and the optional `website` (`https://`, at most 2 048) of a new product. 400 at `productIdentity` for both forms or none, at `productIdentity.softwareProductId` for a product that is not in the directory, at `productIdentity.name`, `.vendor` or `.website`. The path never refuses a second product of the same name: duplicates are merged by the administration (R-ADM-02).
- **Context (PUB-11).** `context.appTypeIds` needs at least one app type; `context.useCaseTemplateIds` is optional and may name several. Both are published as the vendor's own statement (`vendorDeclared`, §8.15). 400 at `context.appTypeIds`, `context.appTypeIds[i]` or `context.useCaseTemplateIds[i]` for a missing or unknown key; 400 `selection-excluded` at the excluded value when the rules of the active release exclude an app type for a stated use case, as in S10.
- **Tested (R-VEN-03, PUB-02, SIG-03).** `wasTested` is required. With `true` at least one evidence, with `false` none (400 at `testEvidences`). An evidence has `testKind` (`procedure`, `other`, `own`), with `procedure` the catalog's `testTypeId` — each procedure once —, with `other` its `otherTestTypeName` (≤ 120), always `testedBy` (≤ 200) and `testDate`, which is not after the current day of 🔧 `App:TimeZone`, and optionally `testedVersion` (≤ 200) and `evidenceUrl` (`https://`). 400 at `testEvidences[i].<member>`.
- **Assessments (R-VEN-04, PUB-12, PUB-14, CAT-15).** Optional. **Without** any, the version has no assessment rows and every read answers `fulfillment: null` (`signals.fulfillment.none`); `scope` must then be left out (400 at `scope`). **With** at least one, `scope.productPartIds` is required — **422 `validation`** with a field error at `scope.productPartIds` when it is missing or empty and nothing else is wrong, otherwise it is one more field error of the 400 — and must contain the parts that are always selected. The scope is the requirement criteria of the active release that apply to the stated app types and product parts, resolved as `GET /api/v1/catalog/criteria` resolves them (§8.2); every criterion of it is stored, „Nicht eingeschätzt“ where the body names none. `value` is one of the six levels, never `unknown`: a criterion that is not assessed is left out. 400 at `assessments[i].criterionRevisionId` for a criterion outside the scope (another product part, another release, a „Geprüft nach …“ criterion) or named twice, at `assessments[i].value` for a level the criterion does not allow for the stated app types (the union), at `assessments[i].note` for more than 1 000 characters, at `scope.productPartIds[i]` for an unknown product part; 400 `selection-excluded` for an excluded one. Release, criteria and levels are read from the catalog at the moment of the request, never taken from the client.
- **Consent (R-VEN-05, PUB-05, PUB-08, PRV-08) ⚖️.** Required for every publication and every republication: `givenBy` and `onBehalfOf` (1 – 200), `consentedAt` — a day, not in the future, stored as the start of that day in 🔧 `App:TimeZone` —, the optional `evidenceNote` (≤ 200, how the consent was given) and `confirmed: true`, the publisher's confirmation, which is required and not stored: a consent record exists only with it. A missing or incomplete consent answers 400 `validation` with a field error at each of `consent.givenBy`, `consent.onBehalfOf`, `consent.consentedAt`, `consent.confirmed` that is wrong. The record is stored with its version and is part of no answer of the directory or the workspace.
- **Republication (R-VEN-07, PUB-05, PUB-15, MOD-06).** The `PUT` publishes a new, immutable version of the entry `{entryId}` and shows it; the earlier versions stay readable (§8.16), and links, reports and the entry's address stay attached. The body is the complete new statement — nothing is taken over from the earlier version, the consent least of all. `productIdentity` is not read: the entry keeps its product. *v3.2 (S9-04):* when that product was merged into another since, the version still joins the same entry, which is shown under the merge target (§8.31); `softwareProductId` of the answer and `product` of the preview name the target. 404 `not-found` for an entry that does not exist or is not a test result of the vendor side; 409 `profile-mismatch` under another profile than that of the first publication; 409 `entry-withdrawn` for a withdrawn entry — the test result is then published as a new entry with the `POST` (for another profile a withdrawn entry answers 404, as it is shown to nobody else); 409 `conflict` with `editorDisplayName: null` while another request publishes or withdraws the same entry: the client may send the request again. 400 `validation` for an `{entryId}` that is no GUID.
- **Idempotent (PUB-06).** The same `clientRequestId` with the same content answers the same 200 again and publishes nothing new — no second product either; the order of app types, use cases, evidences and assessments does not matter. The same id with other content, for another entry or for the other endpoint answers 409 `request-conflict`.
- **Other answers.** 400 `validation` at `clientRequestId` or `wasTested`; 400 `antiforgery`; 401; 404 `not-found` while no catalog release is active; 429 `rate-limit`.
- **In the directory.** The entry appears under `entries` of its product with the channel `vendorOrAuditor` (§8.15), has an entry detail with its versions (§8.16) and counts as `vendorEntryCount` in the search (§8.14). It is withdrawn with `DELETE /api/v1/directory/entries/{id}` by the user of its profile (§8.21).
- **Not built here.** The preview of step 5 (R-VEN-06) is §8.27 (v2.95); the conformance report (R-VEN-08) is P1.

- **Conformance report (v3.0; R-VEN-08, R-REP-01 – R-REP-05).** Both bodies gain the optional member `conformanceReport` (§8.37). **Restricted (R-MOD-10, R-MOD-11):** the `PUT` publishes a new version of a restricted entry under its own profile as of any other; the entry stays restricted and the version is not public. For another profile a restricted entry answers 404, as a withdrawn one does.

### 8.27 Preview of a vendor publication (v2.95)

```jsonc
// POST /api/v1/directory/vendor-publications/preview             (signed in, confirmed address; no rate limit of its own)
// POST /api/v1/directory/vendor-publications/{entryId}/preview   (the update mode; `productIdentity` is not read)
{ "contributorProfileId": "…", "productIdentity": { … }, "context": { … }, "wasTested": true,
  "testEvidences": [ … ], "scope": { … }, "assessments": [ … ] }   // the body of §8.26 without `consent` and `clientRequestId`
// → 200
{
  "product": { "id": "9b1e…", "name": "Beispiel Office", "vendor": "Beispiel GmbH" },
  "entry": { "id": "a7c4…", "channel": "vendorOrAuditor", "originKind": "vendorPublication", "contributor": { … }, "version": 2,
             "publishedAt": "…", "catalogRelease": "2026.1", "wasTested": true, "ageInMonths": 0, "isStale": false,
             "documentation": { … }, "fulfillment": { … }, "context": { … }, "procedureAnswers": null }
}
```

- **What it is (R-VEN-06).** The entry card of step 5: `entry` is an item of `entries` of the product page (§8.15), built from the body by the rules of the publication and projected by the code that serves the product page — after the publication of the same statement the product page shows this card, member for member. `product` is the `product` of that answer. Nothing else is in the answer: no consent, nothing of the account.
- **Nothing is stored.** No product, no entry, no version; an entry that is updated keeps showing its current version. The answer is never cached.
- **What does not exist yet has no id.** `product.id` is all zeros for a product the publication would create, `entry.id` for a new entry; in the update mode `entry.id` is the entry's and `entry.version` the number the new version would get. `publishedAt` is the moment of the preview.
- **Body.** The publication body without `consent` and `clientRequestId`: both are refused here like every unknown member (400), so the consent is not sent to an endpoint that stores nothing (owner decision S8-17 6 (a)).
- **Refused like the publication.** The same checks in the same order with the same answers as §8.26 — 403 `profile-kind`; 400 `validation` at the fields; 400 `selection-excluded`; 422 `validation` at `scope.productPartIds`; 404 `not-found` while no catalog release is active; in the update mode 404 for an entry that does not exist or is no test result of the vendor side, 409 `profile-mismatch` and 409 `entry-withdrawn` — so step 5 shows an error before the user confirms a consent. Not answered: 409 `conflict` (the preview takes no lock; an entry that is busy says so when the publication is sent), 409 `request-conflict` and 429.
- **Who.** As the publication: signed in with a confirmed address (403 `email-unconfirmed`), a vendor or auditor profile of the caller. 400 `antiforgery`; 401.

- (v3.0) The preview bodies carry `conformanceReport` like the publication; the answered card shows it in `documentation` with `url: null` (§8.37).

### 8.28 My contributions (v2.96)

R-CTR-05 (S8-18a; ARCHITECTURE §7.2, C231).

```jsonc
// GET /api/v1/directory/my-contributions   (signed in; no-store)
// → 200
{
  "items": [
    {
      "entryId": "a7c4…",                    // S42 for a project entry or a test result; the withdrawal (§8.21)
      "softwareProductId": "9b1e…",          // S41 — where an experience report is shown (§8.16 has none)
      "productName": "Beispiel Office",
      "kind": "testResult",                  // projectEntry | testResult | experienceReport
      "profile": { "displayName": "Beispiel Software", "kind": "vendor" },   // as K3 names it (§8.15)
      "publishedAt": "2026-12-09T14:30:00+00:00",   // the version the directory shows
      "versionNumber": 2,
      "state": "published",                  // published | restricted | withdrawn
      "withdrawnAt": null                    // the moment of the withdrawal, else null
    }
  ]
}
```

- **What it lists (R-CTR-05).** Every entry published under one of the caller's own contributor profiles (§8.18): experience reports, test results of vendor or auditor profiles and entries published from projects („Eintrag aus einem Beschaffungsprojekt“), in every state — a withdrawn entry stays with `withdrawnAt` (§8.21). The newest `publishedAt` first. An entry of a project that the caller may withdraw as an Editor or Owner without its profile (§8.21, TEN-10) is not the caller's contribution and is not listed.
- **State.** `published` while the directory shows the entry — also while it is flagged or under review (step 7) —, `restricted` and `withdrawn` as stored (`contribute.mine.state.*`). No public answer shows a withdrawn entry; this list is the only place it is named.
- **No content.** An item holds no text of the statement, no assessment, no count. A withdrawn report, whose text and assistive-technology context are gone (PRV-10), reads like any other item.
- **Only the caller's own (PRV-04).** The caller's profiles are read for the signed-in account; nothing in the request names an account or a profile, so the list never holds another account's item. An item names its profile by display name and kind only — no id of a profile, no account, no address. Several profiles of one account appear together only here, in §8.18 and in the account's export (§8.4).
- **Who.** Every signed-in user, also without a confirmed address or an organisation (reading writes nothing); anonymous 401. Never cached (`no-store`, a signed-in answer); no rate limit (§7.3 names none). No paging: an account holds few contributions.

- **Step 7 (v3.0; R-MOD-10, R-CST-05).** An item gains `"moderation": null | { "reason": "…", "decidedAt": "…" }` — set for an entry that is restricted or that a moderator withdrew, with the reason of that decision — and `"withdrawable": true | false`: true for a published or restricted entry and for an experience report a moderator withdrew whose text is still stored (§8.21). The answer gains `"statements": [ { "id", "softwareProductId", "productName", "entryId", "entryPublisher": { "displayName", "kind" }, "entryVisible", "profile": { "displayName", "kind" }, "publishedAt", "state", "endedAt", "removalReason" } ]` — the counter-statements published under the caller's profiles, the newest first; `state` is `published`, `withdrawn` or `removed`, `removalReason` the moderator's reason of a removed one, else null. No text of a statement is part of the list.

### 8.29 Administration of product requests (v2.101)

R-ADM-02, R-CTR-04 (S8-22a; ARCHITECTURE §7.2, C233). For the role `PlatformAdmin` only (TEN-06): anonymous 401, every other user 403. Never cached.

```jsonc
// GET /api/v1/admin/product-identity-requests        (also ?state=open — the only state listed)
// → 200
{
  "total": 1,                                // all open requests; at most 50 are listed, the oldest first
  "requests": [
    {
      "id": "…",
      "name": "Beispiel Office", "vendor": "Beispiel GmbH", "websiteUrl": null,
      "createdAt": "2026-12-10T09:00:00+00:00",
      "matches": [ { "id": "9b1e…", "name": "Beispiel Office Suite", "vendor": "Beispiel GmbH", "websiteUrl": null } ]
    }
  ]
}

// POST /api/v1/admin/product-identity-requests/{id}/accept        (no body)
// → 200
{ "softwareProductId": "…", "requesterNotified": true }

// POST /api/v1/admin/product-identity-requests/{id}/reject
{ "reason": "Das Produkt ist schon im Verzeichnis." }
// → 200
{ "requesterNotified": true }
```

- **The list.** The open requests with what was proposed and when — nothing of the requester (`admin.requests.item`). `matches` are the stored products the identity resolver offers for the proposed name, as §8.22 (PUB-07; `admin.requests.match`): what the administrator looks at before deciding. 400 `validation` at `state` for another value.
- **Accept.** Creates the product with the proposed name, vendor and website and closes the request. **It always creates a new product and never links or merges one** (owner decision S8-22 3 (a)): a product that is in the directory already is a reason to reject; a duplicate is merged afterwards (R-ADM-02, S8-22b). The product has no entry yet: the search and the product page do not show it (§8.14, §8.15), the report form does (§8.30). The requester gets `email.productRequest.accepted.*` with the link to S51 for the product, `/produkte/{id}/erfahrungsbericht`.
- **Reject.** `reason` is required, at most 1 000 characters; line breaks and runs of white space become one space — it is one paragraph of the e-mail —, another control character is refused. 400 `validation` at `reason`; an unknown member is refused. No product is created. The requester gets `email.productRequest.rejected.*` with the reason.
- **`requesterNotified`** (owner decision 6 (a)). `false` when the e-mail could not be sent (§7.6) or the account no longer exists. The decision stands either way and the e-mail is not sent again.
- **Once.** A request is decided once: 409 `conflict` for one that is accepted or rejected already, also when two administrators decide at the same time. 404 `not-found` for an unknown request.
- **Logged (owner decision O-S8-5 (a)).** Every decision is stored with the administrator's account, the time, the request, the product it created or the reason — in the same transaction as the decision, in a log whose rows are never changed or deleted. No endpoint reads the log (`TECHNICAL.md` §5.3).
- **Other answers.** 400 `antiforgery` on the two changes.

### 8.30 Identity of a stored product (v2.101)

R-CTR-02, R-CTR-04 (S8-22a; owner decision S8-22 2 (a); ARCHITECTURE C233).

```jsonc
// GET /api/v1/directory/products/{id}/identity   (signed in; no-store)
// → 200
{ "id": "9b1e…", "name": "Beispiel Office", "vendor": "Beispiel GmbH", "hasPage": false }   // vendor may be null
```

- **What it is for.** The report form S51 names the product a report is about. The header of the product page (§8.15) exists only for a product with a visible entry; a product a PlatformAdmin took from a request (§8.29) has none until its first report, and the requester's e-mail links to S51 for it. So S51 reads here.
- **Identity only.** No count, no entry, no website, nothing about the accessibility of the product.
- **`hasPage`** (owner decision S8-22 P1 (a)). Whether the product page (§8.15) exists — the product has a visible entry. S51 links the product in its path and „Abbrechen“ to S41 only then, and to the search S40 otherwise.
- **Merged products (PUB-07).** The id of a product merged into another answers that product, with its `id` — as a report sent for it is stored (§8.23).
- **Who.** Every signed-in user, like S51 (owner decision S8-16 1 (a)); anonymous 401. 404 `not-found` for an id that is not stored.

### 8.31 Merging a duplicate product (v2.102)

R-ADM-02 (S8-22b; ARCHITECTURE §5.5, §7.2, C234; ADR-005). For the role `PlatformAdmin` only (TEN-06), like §8.29.

```jsonc
// POST /api/v1/admin/products/{id}/merge        ({id}: the duplicate)
{ "targetProductId": "9b1e…" }
// → 200
{ "softwareProductId": "3c7a…", "targetProductId": "9b1e…" }   // the duplicate, and the product the merge ended at
```

- **What it does.** Marks the product `{id}` as a duplicate of the target. From then on the directory knows it only through the target: it is listed nowhere (§8.14), the identity matches never offer it (§8.22), and every statement published for it is shown as a statement about the target — in the search's counts and filters, on the product page, in the entry detail, in the comparison, under „Meine Beiträge“ and where a project links to the directory. **No entry and no version is changed** (PUB-13).
- **The duplicate's address.** `GET /directory/products/{id}`, `…/entries` and `…/identity` answer the id of a duplicate with the target, whose `id` the answer names; S41 and S51 then replace the address in the browser, so a link shared earlier keeps working (owner decision S8-22 4 (a)). A public answer may be cached for its age (§8.14, §8.15): for that long a cache may show the state before the merge.
- **The target.** Required. A target that is itself merged means the product it was merged into; `targetProductId` of the answer is the product the merge ended at. The products that were merged into `{id}` earlier follow it to the target, so no chain exists (owner decision 5 (a)). 400 `validation` at `targetProductId` when it is missing, not a stored product, the product itself or one of the product's own duplicates.
- **Once.** A merged product cannot be merged again and a merge cannot be undone (`admin.merge.note`): 409 `conflict`. 409 also when another merge of the same products ran at the same moment — send it again. 404 `not-found` for a product that is not stored.
- **Logged.** With the administrator's account, the time, the duplicate and the target, like §8.29.
- **Other answers.** 400 `antiforgery`; 401; 403.

### 8.32 A product of the directory in a project („Merken“, v2.103)

R-CAN-01, R-CAN-02 (the link of the name hint), R-ENT-11 (S8-21a; ARCHITECTURE §7.2, C235).

```jsonc
// POST /api/v1/projects/{id}/candidates   (Editor or Owner, confirmed address; antiforgery)
{ "softwareProductId": "9b1e…" }                     // name, vendor and website come from the product
{ "softwareProductId": "9b1e…", "name": "Office (Lizenz 2027)", "internalNotes": "…" }   // what the body names is kept
// → 201 with the candidate (as §8.6 v2.53's candidate answer), its Location and ETag
{ "id": "…", "name": "Beispiel Office", "vendor": "Beispiel GmbH", "website": "https://…", "testStatus": "unknown",
  "directoryProduct": { "id": "9b1e…", "name": "Beispiel Office" }, … }

// PATCH /api/v1/candidates/{id}   (Editor or Owner; If-Match)
{ "softwareProductId": "9b1e…" }                     // links an unlinked candidate; its facts stay
// → 200 with the candidate and its new ETag
```

- **Prefilled.** Name, vendor and website the body leaves out (missing or `null`) are the product's; a named field is kept, `""` clears an optional one. The name is required unless a product is named. The test status of a new candidate is „Nicht bekannt“, as always (SIG-03).
- **The product.** The id of a product of the directory (§8.14, §8.15, §8.22). A merged product means its target, which the candidate stores and `directoryProduct` names (PUB-07). Unknown: 400 `validation` at `softwareProductId`.
- **Once per project.** A product another candidate of the project has — added or linked — answers 409 `candidate-duplicate` and stores nothing; other projects may have it. The check holds the project's row from the check to the commit, so two requests at once cannot both pass it. *v3.2 (S9-04, O-35 (b)):* the check compares the products the links mean **now** — a candidate linked to a product before that product was merged counts for the merge target, by whichever of the two ids the request names it. Its stored link is not rewritten.
- **The link is set once.** `PATCH` links only an unlinked candidate; the same product again changes nothing, another one is 400 at `softwareProductId`. *v3.2 (S9-04):* „the same product“ is also the merge target of the product the candidate was linked to before a merge. A candidate's first publication links it too (§8.19); a linked candidate publishes to its product whatever the publication names (R-PUB-03), so S35 skips its step 1 for it (since v2.104, S8-21b).
- **`directoryProduct`.** Every candidate answer names the linked product's id and name, `null` without a link. Facts only, nothing about its entries.
- **Who.** As every change of a candidate: Editor and Owner of the project's organisation with a confirmed address (SEC-10), Readers 403, others 404 (TEN-05); an archived project 409 `project-archived`. No rate limit (§7.3 names none).

### 8.33 Content report (v3.0)

R-MOD-01 – R-MOD-05 (`ARCH §5.6`, §7.2). A contract of step 7: the building task may refine a member name and records it here.

```jsonc
// POST /api/v1/directory/entries/{id}/reports               (signed in, confirmed address; 10 per day per user, §7.3)
// POST /api/v1/directory/counter-statements/{id}/reports    (the same body without `version`)
{
  "version": 2,                    // the version of the entry that was shown; optional, default the current one
  "reason": "falseClaim",          // falseClaim | rightsViolation | missingConsent | wrongProductOrSpam | other
  "description": "…"               // 1 – 2 000 characters, trimmed
}
// → 201, no body
```

- **Who (SEC-10).** A signed-in user with a confirmed address (403 `email-unconfirmed`); anonymous 401. No contributor profile and no organisation is needed. ⚖️ Whether a notice may require an account at all is a question of the legal review (O-4); until then the address of the imprint is the way for everyone else.
- **What.** A visible entry — a test result of either channel or an experience report — or a published counter-statement of a visible entry. A hidden or unknown item answers 404 `not-found`, the same answer for both.
- **Stored (MOD-06).** The item, for an entry the version named (400 at `version` for one the entry does not have), the reporter, the reason, the description, the time. The first open report of a `Published` entry makes it `Flagged` in the same transaction (MOD-01); a further report changes no state.
- **Refused.** 409 `own-content` for an item of one of the caller's own contributor profiles. 409 `report-exists` while the caller has an open report of the item. 400 `validation` at `reason` or `description`; an unknown member is refused. 400 `antiforgery`; 429 `rate-limit` with `retryAfterMinutes` (API-05).
- **Nothing is answered about the item:** not whether others reported it, not its state. No public answer changes (R-MOD-04).
- *v3.3 (S9-12, as built for an entry):* the report and the state change are one transaction across the two modules, through the Directory's designated API (ARC-04; `ARCH` ADR-014 rule 7). A report that meets a publication or a withdrawal of the same entry at work **waits** for it — there is no 409 for a busy entry —, and answers 404 when the entry is hidden afterwards.
- **Afterwards** the moderator's address gets `email.moderation.newCase.*` when this is the item's first open report (R-MOD-05); the answer does not wait for a failed send to be retried more than once and is 201 either way.

### 8.34 Moderation: cases and decisions (v3.0)

R-MOD-06 – R-MOD-09, R-MOD-13 – R-MOD-15, R-CST-08. For the role `Moderator` only (policy `moderation:review`, TEN-06): anonymous 401, every other user — a `PlatformAdmin` without the role too — 403. Never cached.

```jsonc
// GET /api/v1/moderation/cases
// → 200
{
  "openTotal": 2, "restrictedTotal": 1,          // at most 50 of each are listed
  "open": [                                      // the oldest first open report first; a new version of a restricted entry by its day
    { "kind": "entry",                           // entry | statement
      "id": "a7c4…",                             // entry id or statement id: the address of S83
      "entryKind": "experienceReport",           // projectEntry | testResult | experienceReport; null for a statement
      "productName": "Beispiel Office",
      "publisher": { "displayName": "Nutzerin 42", "kind": "individual" },   // the profile of the item, as K3 names it
      "state": "flagged",                        // flagged | underReview | restrictedNewVersion; for a statement: flagged
      "openReports": 3, "firstReportAt": "2027-01-12T08:15:00+00:00" } ],
  "restricted": [ { "id": "…", "entryKind": "testResult", "productName": "…", "publisher": { … },
                    "restrictedAt": "2027-01-10T10:00:00+00:00", "hasNewVersion": false } ]   // the newest first
}

// GET /api/v1/moderation/entries/{id}            (any entry, in every state — also one nobody reported, R-MOD-15)
// GET /api/v1/moderation/counter-statements/{id}
// → 200
{
  "kind": "entry", "id": "a7c4…",
  "state": "underReview",                        // published | flagged | underReview | restricted | withdrawn; statement: published | withdrawn | removed
  "softwareProductId": "9b1e…", "productName": "Beispiel Office",
  "entry": { … },                                // the entry or the experience report as §8.15 answers it, current version; for a statement its entry
  "currentVersion": 2, "versionSinceRestriction": null,
  "statements": [ { "id": "…", "contributor": { … }, "publishedAt": "…", "aboutVersion": 1, "text": "…", "state": "published" } ],
  "statement": null,                             // for kind "statement": the statement itself, in the same shape
  "reports": [ { "reason": "falseClaim", "description": "…", "createdAt": "…", "version": 1, "versionPublishedAt": "…", "open": true } ],   // the oldest first; versionPublishedAt since v3.6
  "log": [ { "action": "beginReview", "createdAt": "…", "reason": null, "version": 2, "versionPublishedAt": "…" } ],   // the oldest first
  "actions": [ "keep", "restrict", "withdraw" ]  // what the state allows now
}

// POST /api/v1/moderation/entries/{id}/actions
// POST /api/v1/moderation/counter-statements/{id}/actions
{ "action": "restrict", "reason": "…" }
// → 200
{ "state": "restricted", "authorNotified": true, "reportersNotified": true }
```

- *v3.3 (S9-12, as built):* the queue lists the cases of entries; `restricted` is empty and `restrictedTotal` is 0 until the decisions exist (S9-13a). `firstReportAt` is `null` for a case nobody reported (R-MOD-15); such a case is listed after the reported ones.
- *v3.6 (S9-13a, as built):* the case and the actions of an **entry** are built; the two statement routes follow with S9-16, and `statements` is empty and `statement` `null` until then. The queue fills `restricted` from the log: an entry is listed while its state is `restricted`, with the moment of its last restriction; a current version other than the restricted one sets `hasNewVersion` and lists the entry in `open` as `restrictedNewVersion`, placed by the moment of that version. `versionSinceRestriction` is the number of the current version when it is newer than the restricted one, otherwise `null`. A `reason` sent with `beginReview` is refused (400 at `reason`). `authorNotified` is `true` for an action that owes the author no e-mail (`beginReview`, `keep`); a reporter whose account is gone gets no e-mail and does not make `reportersNotified` `false`. The log is the oldest first; rows of the same instant have no defined order. `versionPublishedAt` (owner, 2026-12-30): the moment the version a report or a log row names was published; `null` exactly when `version` is.
- **Actions.** For an entry `beginReview` (from `published` or `flagged`; no `reason`), `keep`, `restrict`, `withdraw` (from `underReview`), `reinstate`, `withdraw` (from `restricted`). For a statement with an open report `keepStatement` and `removeStatement`. `reason` is required for every action but `beginReview`: 1 – 2 000 characters, made one paragraph as §8.29. 400 `validation` at `action` or `reason`.
- **One transaction (MOD-01, MOD-02).** The state changes through the Directory's designated API (ARC-04), one row is appended to the log with the moderator's account, the version the directory shows, the action, the reason and the time, and every open report of the item is closed — `kept` after `keep`/`keepStatement`, `hidden` after `restrict`, `withdraw` or `removeStatement`. Nothing else changes: no content, no version, no product. A moderator's `withdraw` of an experience report does **not** purge its text (R-MOD-14 ⚖️).
- **409 `conflict`** with `editorDisplayName: null` when the item is not in a state the action starts from — decided meanwhile, or withdrawn by its author. 404 `not-found` for an unknown item.
- **E-mails (R-MOD-13).** After the transaction: the author for `restrict`, `withdraw`, `reinstate` and `removeStatement`, each reporter of a report the action closed. `authorNotified` is `false` when the e-mail could not be sent or the item has no author; `reportersNotified` is `false` when at least one could not be sent. Nothing is sent again.
- **What the answers never hold:** a reporter, an account, an address, a profile id, a consent record (PRV-04, PRV-08). The log names no moderator: one role, one screen.
- 400 `antiforgery` on the changes. No rate limit (§7.3 names none).

### 8.35 Counter-statements (v3.0)

R-CST-01 – R-CST-09 (`ARCH §5.6`, §7.2).

```jsonc
// POST /api/v1/directory/entries/{id}/counter-statements    (signed in, confirmed address; 5 per day per user, §7.3)
{
  "contributorProfileId": "…",     // a vendor or auditor profile of the caller (§8.18)
  "version": 2,                    // the version of the entry that was shown; optional, default the current one
  "text": "…",                     // 1 – 2 000 characters; line breaks kept, other control characters refused
  "declared": true                 // required ⚖️; not stored (N5)
}
// → 201
{ "id": "…", "softwareProductId": "9b1e…", "entryId": "a7c4…", "publishedAt": "2027-01-14T09:00:00+00:00" }

// DELETE /api/v1/directory/counter-statements/{id}          (the user of the statement's profile; 204, also when withdrawn before)
```

- **Who (TEN-07, SEC-10).** As §8.26: 403 `email-unconfirmed`; a missing, unknown or foreign profile 400 at `contributorProfileId`; the caller's profile of another kind 403 `profile-kind`.
- **On what.** A visible entry of „Unabhängige Angaben“ — a test result published from a project or an experience report. Hidden or unknown: 404. An entry of the vendor side: 409 `statement-not-offered`. Under the profile the entry was published under: 409 `own-content`. While the profile has a published statement for the entry: 409 `statement-exists`.
- **Stored (MOD-05, MOD-06).** The entry, the version named, the profile, the text, the time; published at once. Nothing of the entry changes. 400 `validation` at `text`, `version` or `declared`.
- **Read.** Every entry and every experience report of §8.15 and the entry of §8.16 gains `"statements": [ { "id", "contributor": { "displayName", "kind" }, "publishedAt", "aboutVersion", "text" } ]` — the published statements in the order of their publication, an empty array without any and always for an entry of the vendor side. `aboutVersion` is the version number the statement was written about. A statement is in no count (`vendorEntryCount`, `independentEntryCount`, `reportCount`) and in no filter. The public cache of §8.15 applies: a new, withdrawn or removed statement reaches an anonymous reader at most 🔧 five minutes later.
- **Withdrawal.** Only the user of the statement's profile: everyone else 404. The statement is `withdrawn` with the moment and in no public answer any more; open reports of it close as `withdrawnByAuthor`. Nothing is deleted (MOD-04). No endpoint changes a text (R-CST-06).
- **Afterwards** the author of the entry gets `email.statement.published.*` (R-CST-09); a failed send changes nothing.
- 400 `antiforgery`; 429 `rate-limit` on the `POST`. The `DELETE` has no rate limit and needs no confirmed address, as §8.21.

### 8.36 The author's view of a restricted entry (v3.0)

R-MOD-10 (N3). `GET /api/v1/directory/my-contributions/{entryId}` — signed in; `no-store`.

- **200** for an entry of one of the caller's own contributor profiles that is `restricted`: `{ "softwareProductId", "productName", "kind", "entry": { … } | null, "experienceReport": { … } | null, "moderation": { "state": "restricted", "reason": "…", "decidedAt": "…" } }` — `entry` or `experienceReport` as §8.15 answers the current version, with its conformance report named and without a download address (R-REP-07).
- **404** `not-found` for everyone else, for an unknown entry and for an entry in another state — a visible entry has its public pages, a withdrawn one is shown nowhere. 401 anonymous.
- An Editor or Owner who may withdraw a project's entry without being its author does not get this answer (R-MOD-12).

### 8.37 Conformance report: upload and publication (v3.0)

R-REP-01 – R-REP-05, R-REP-08 (`ARCH §5.5`, §9.2; SEC-04, SEC-05).

```jsonc
// POST /api/v1/directory/vendor-publications/attachments    (multipart/form-data, one part `file`;
//                                                            signed in, confirmed address; 20 per hour per user, §7.3)
// → 201
{ "attachmentId": "…", "fileType": "pdf", "sizeBytes": 482113 }     // pdf | odt | docx

// member of the bodies of §8.26 and §8.27:
"conformanceReport": {                      // optional; null or absent = no report
  "format": "vpatEu",                       // vpatEu | vpatInt | vpatWcag | vpat508 | other
  "otherFormatName": null,                  // required with "other", ≤ 120
  "reportDate": "2026-09-30",               // required; not after the current day of 🔧 App:TimeZone
  "attachmentId": "…",                      // exactly one of attachmentId, sourceUrl and keep
  "sourceUrl": null,                        // https://, ≤ 2 048
  "keep": false,                            // PUT only: take the report of the entry's current version over unchanged
  "rightsConfirmed": true                   // required with a file (attachmentId, or keep of a file) ⚖️; not stored (N5)
}

// member "documentation" of every test-result entry in §8.15, §8.16, §8.27 and §8.36:
"conformanceReport": {                      // null without a report
  "format": "vpatEu", "formatName": "VPAT 2.x EU",          // for "other" the stated name
  "reportDate": "2026-09-30", "ageInMonths": 3,
  "url": "https://files.example/berichte/3f9c…",            // the download (§8.38) or the stated link; null in §8.27 and §8.36
  "fileType": "pdf", "sizeBytes": 482113 }                  // both null for a link
```

- **Upload (SEC-04, SEC-05).** Only a caller who holds a vendor or auditor profile (403 `profile-kind` otherwise; 403 `email-unconfirmed`; 401). The file is at most 🔧 `Uploads:ConformanceReport:MaxBytes` (10 MB): a larger request is refused with 400 `validation` at `file` — or by the proxy with 413, which the client shows the same way. Extension, declared MIME type and signature must name one allowed type (400 at `file`). The file is stored outside the web root under a generated name; its own name is not kept.
- **An upload belongs to its account.** Only the account that sent it can name it, only in a vendor publication, and once it is part of a version it cannot be named for another entry. One no version names is deleted after 🔧 `Uploads:OrphanAfter` (24 hours). 400 at `conformanceReport.attachmentId` for an unknown, foreign, used or expired id.
- **Publication (PUB-13).** `ConformanceReport` is stored with its version and immutable. With `keep` the new version carries the same format, date and file or link as the current one; 400 at `conformanceReport.keep` when the current version has no report or on the `POST`. The idempotency of §8.26 covers the member: the same `clientRequestId` with another report is 409 `request-conflict`.
- **Read (SIG-04, SIG-09).** `conformanceReport` is a member of `documentation` only; `fulfillment` and every count are computed without it. `ageInMonths` counts full calendar months since `reportDate`, in days of the application's time zone. This member supersedes the flat names of the `ARCH §7.3` sketch (§14.3).
- **Search.** §8.14 gains `hasReport=true` (R-REP-09): the entry that meets the filters must have a `conformanceReport` on its current version. Another value than `true` is 400 at `hasReport`.

### 8.38 Download of a conformance-report file (v3.0)

R-REP-06, R-REP-07 (SEC-04). `GET <🔧 Uploads:PublicBaseUrl>/berichte/{token}` — public, no account, on a host name of its own (O-S9-9).

- **200** with the file: `Content-Type` the stored type of the allow-list, `Content-Disposition: attachment; filename="Konformitaetsbericht_<YYYY-MM-DD>.<ext>"` (the report's date), `X-Content-Type-Options: nosniff`, `Content-Security-Policy: default-src 'none'; sandbox`, `Cache-Control: no-store`. No cookie is set, none is read; the antiforgery token and the session do not exist on this origin.
- **404** for an unknown token and for the file of a hidden entry, at once (R-REP-07). The token is random (as the link tokens of §7.8, but stored readable: it is public) and never the id of an entry or a version.
- The origin serves nothing but these files and its 404. No usage event (§9.1 stays final); the token is logged only at `Debug`.

### 8.39 Advice address and external directories (v3.0)

R-ADV-01, R-EXT-01 – R-EXT-03. `GET /api/v1/settings` (§8.17) gains two members, served like the time zone:

```jsonc
{ "timeZone": "Europe/Berlin",
  "adviceUrl": null,                                   // 🔧 Contact:Advice: "https://…" or "mailto:…"; null while empty
  "externalDirectories": [                             // 🔧 ExternalDirectories; empty array while none is configured
    { "name": "…", "url": "https://…", "description": "…" } ] }
```

- Both are checked at start-up: an address that is neither `https://` nor — for the advice — `mailto:`, a missing name, a text over its limit (§7.2) or more than 20 directories stop the start. The release check refuses a placeholder value of `Contact:Advice`; empty is allowed (O-S9-10).
- The client shows the advice note and the menu item of S84 only with a value. Neither the API nor the client requests one of the addresses.

---

## 9. Success metrics and usage events (SD5)

### 9.1 Usage events (final list for v1)

| Event | When | Dimension 1 | Dimension 2 |
|---|---|---|---|
| `CriteriaListShown` | S11 shown for a complete selection (once per selection, not on re-render) | `anonymous` / `signedIn` | – |
| `ExportCreated` | export file generated successfully | `xlsx` / `csv` | `anonymous` / `signedIn` |

Stored with date only (`ARCH §5.7`). No other events in v1.

### 9.2 Indicators (PRD §10) and their source

| Indicator | Type | Source |
|---|---|---|
| Completed criteria configurations | leading | `CriteriaListShown` per month, split by dimension 1 |
| Exports with and without account | leading | `ExportCreated` per month and dimension |
| Saved lists | leading | count of `CriteriaConfiguration` without `ProcurementProjectId` |
| Workspace entries | leading | count of `CandidateProduct` |
| Published vs. private workspace entries | leading | candidates with a visible `WorkspacePublication` entry vs. all candidates |
| Growth of Kanal-1 and Kanal-2 entries | lagging | `PublishedEntry` by channel and origin per month (`FirstPublishedAt`) |
| Pilot procurements | lagging | recorded manually by the project team |
| Expert/pilot feedback on prioritisation | lagging | qualitative; supported by stored `ResolvedLevel` vs. overrides of saved lists (aggregated per criterion) |

No target values in v1; the project team sets them after the first pilot. Queries live in `TECHNICAL.md` §8 (R-MET-02); `MetricQueryTests` runs each of them against the current schema (TESTING OPS-05, v2.82-1).

---

## 10. Traceability: PRD requirements → feature areas

| PRD §9 requirement | Prio | Feature area / requirement |
|---|---|---|
| Auswahl des Verwendungszwecks | P0 | R-CON-02 |
| Auswahl des Anwendungstyps | P0 | R-CON-03 |
| Auswahl der Funktionsbereiche | P0 | R-CON-04 |
| Auswahl von Prüfverfahren | P0 | R-CON-05, R-LST-07 |
| Ausschlussregeln | P0 | R-CON-06, R-CON-07, R-DIR-02, R-VEN-02 |
| Kriterien in verständlicher Sprache | P0 | R-LST-01, R-ADM-01 (content: O-1) |
| Gewichtungen/Priorisierungen | P0 | R-LST-02, R-LST-03 (content: O-1) |
| Export als Excel-Datei | P0 | R-LST-11, R-LST-12, §8.3 |
| Workspace: Produkte anlegen und einschätzen | P0 | FA-08, FA-09 |
| Optionale Veröffentlichung (Kanal 2) | P0 | FA-10 |
| Direkte Veröffentlichung für Anbieter/Prüfstellen | P0 | FA-14 |
| Basisfeld „Auf Barrierefreiheit geprüft“ | P0 | R-ENT-02, R-CAN-05, R-PUB-02 |
| Getrennte Signale | P0 | R-ENT-02, R-ENT-03 |
| Filterung im Produktverzeichnis | P0 | FA-11 |
| Pseudonyme Teilnahme | P0 | FA-13 |
| Merken und Teilen; Vorschläge zum Katalog | P0 | FA-06 (lists), R-ENT-10, R-ENT-11, R-CAN-01 (products), FA-15 |
| Barrierefreiheit des Tools | P0 | §7.4, FA-01, FA-03 |
| Persönliche Einstellungen | P0 | FA-03 |
| VPAT/ACR als Einreichungsformat | P1 | R-P1-03: FA-20 (R-REP-01 – R-REP-10), R-VEN-08 |
| Verlinkung externer Produktverzeichnisse | P1 | R-P1-05: R-EXT-01 – R-EXT-03 |
| Verweis auf WERTE.IT-Beratung | P1 | R-P1-04: R-ADV-01 |
| Basis-Moderation (Meldefunktion, Recht auf Gegendarstellung) | P1 | R-P1-01: FA-18 (R-MOD-01 – R-MOD-18); R-P1-02: FA-19 (R-CST-01 – R-CST-09) |
| P2 items (Bewertungsmodelle, Vergabetext-Generator, Marktlagen-Übersicht, Import, MLBF, BIK Web, weitere Verwendungszwecke) | P2 | not specified; the design keeps them possible (`ARCH §15`) |

Not from PRD §9 but needed: FA-02 (accounts, session, e-mail), FA-07 (organisations), FA-16 (metrics), FA-17 (operation).

## 11. Mapping to migration steps and invariants

| Step (`ARCH §12`) | Feature areas / requirements delivered | Invariants activated (TESTING §9) |
|---|---|---|
| 0 Platform upgrade, test foundation | – (no user-visible change) | ARC-06, OPS-03, CAT-10, A11Y-01 |
| 1 Foundations | R-SHL-01, -04, -08, -09; R-SET-02 (system preferences incl. dark scheme scaffolding); R-MET-01 (table) ; §7.1 | ARC-01–03, API-01/02, API-05 (registration, password reset), OPS-01/02, SEC-06, PRV-05, A11Y-03/05, A11Y-08 (system appearance), A11Y-09 (shell pages) |
| 2 Catalog versioning and export | FA-04, FA-05 (anonymous part), FA-15, R-ADM-01 | CAT-*, CFG-*, EXP-01–05, -07, TEN-04, API-05/06, A11Y-02 (J1, anonymous part; v2.13) |
| 3 Identity, tenancy, session, saved lists | FA-02 (except R-AUTH-06), FA-06, FA-07, R-SET-01, R-SHL-02/03, R-ADM-03, §7.6 | TEN-01/02/05/06/08/09, SEC-01–03, SEC-09, EXP-06, CAT-22, OPS-04, A11Y-06 |
| 4 Session warning and hardening | R-AUTH-06, R-AUTH-07 completion | SEC-07, SEC-08, A11Y-04 |
| 5 Workspace | FA-08, FA-09 | WSP-01–03, SIG-13, API-03/04, ARC-05 |
| 6 Directory, publication, contribution | FA-10, FA-11, FA-12, FA-13, FA-14 (except P1), R-ADM-02 | SIG-*, PUB-*, PRV-*, DIR-*, TEN-03/10, ARC-07 |
| 7 Moderation and P1 | FA-18, FA-19, FA-20, FA-21; R-DIR-02 (filter „Mit Konformitätsbericht“), R-ENT-02 (K2 with the report), R-VEN-08; R-AUTH-07 (#544); R-SET-04 when H2 arrives | MOD-*, TEN-07, SEC-04/05, ARC-04; the step-7 parts of API-05 (reports, counter-statements, uploads), MOD-04, MOD-06 and EXP-05 (file store) |

Legal pages (R-SHL-07), the dark theme release check (R-SET-03, O-S5) and the accessibility statement content are release prerequisites, not tied to a step.

## 12. Timeline and phasing (SD18)

- No external deadline and no pilot date yet. Phasing follows the migration steps (§11); a working application exists after each step.
- **First pilot-ready milestone:** end of step 2 (anonymous configurator and export) — the earliest point where a cooperation partner can try the core flow. Requires O-1 (priorities) and K-1 (plain-language titles) for at least the criteria of the pilot's use case.
- **Pilot milestone (PRD §5 goal 4):** end of step 5 plus staging environment; requires O-S5 (dark theme review), H2 (target), legal pages, A11Y-07 pass.
- **Public release:** after step 6 and the bundled legal review (O-4).
- Step 7 (v3.0): its features may run on staging and in the pilot with the ⚖️ markers of SD38; a production release that contains step 7 needs the wording of the legal review (R-MOD-17, O-4) and the addresses of O-45.

## 13. Open questions

**Blocking** = must be answered before the named step can be completed.

| # | Question | Blocks | Decides | Source |
|---|---|---|---|---|
| O-1 | Priorities and rationales per criterion, use case and app type; plain-language titles and summaries (K-1, K-6). The texts of release 2026.1 are in `catalog/releases/2026.1/` (S3-27); `docs/kriterienkatalog_2026_1_luecken_v3.md` lists what is missing per criterion (v2.15) | step 2 (content of release 2026.1) | Project team | ARCH O-1 |
| O-2 | Hardware and Vermittlungs-/Notrufdienst without a procedure | — (empty state exists) | Project team | ARCH O-2 |
| O-4 | Bundled legal review (consent texts ⚖️, purge timing, erasure vs. moderation record, vendor authenticity, export legal note, account deletion — since v2.105 also: whether a detached profile keeps its display name, whether withdrawing is enough where erasure is asked for, and the administrator's account id in the administration log; an account deleted after a backup dump comes back with a restore of that dump, v2.68-2). **Since v3.0, for step 7:** whether reporting may require an account and what the way without one must be; whether the list of reasons is complete; whether a reaction time must be stated; how long a report and its reporter are kept; whether the author must be heard before a restriction; what the reasons given to the author must contain and which remedy and contact they must name; whether a moderator's withdrawal of an experience report must purge its text; the term „Stellungnahme“, who is entitled to one and whether the declaration must be stored; the rights confirmation and the liability for an uploaded file, and how long the file of a hidden entry is kept; the moderation records of a deleted account — and the wording of every ⚖️ key of step 7 (R-MOD-17) | public release | Legal review | ARCH O-4 |
| O-6 | Contact address or form for „Kriterium vorschlagen“; the footer link shows a placeholder channel until then (S3-21) | production release (R-SUG-01: release check, v2.5-2) | Project team | ARCH O-6 |
| O-7 | Handover target platform | — | WERTE.IT | ARCH O-7 |
| O-13 | Carrying assessments over to a newer release | — (later) | Owner | ARCH O-13 |
| O-14 | Priority terms A / B / Hinweis (provisional, SD6) | export column values before the pilot | Project team (accessibility expertise) | ARCH O-14 |
| O-16 | Rating-level explanations (provisional, SD8) | before the pilot | Project team, possibly BIT inklusiv | ARCH O-16 |
| O-23 | Target of the footer link „Über ProcureAccess“ (R-SHL-06): a page of its own or a text, and its content | release (footer complete) | Philipp / WERTE.IT | ARCH O-23 |
| O-24 | URL of the footer link „Projekt WERTE.IT“ (R-SHL-06) | release (footer complete) | WERTE.IT | ARCH O-24 |
| UX-O11 | Final rate limit of the anonymous export (§7.3 defaults) | pilot | Implementation with pilot feedback | UX copy §8 |
| H2 | High-contrast variant designed and reviewed | „Hoher Kontrast“ setting (P1) | Philipp | Handoff §9 |
| ~~O-S5~~ | ~~Dark theme: Figma dark mode and accessibility review (§7.5)~~ **Decided (owner, 2026-12-03, O-S7-13):** the Dark mode of the Figma variables, reviewed by contrast table, axe and the owner; the tester confirms in A11Y-07 (v2.75-1) | – | – | SD11 |
| O-25 | Changing the e-mail address of an account (no requirement; S5-28a decision 1 (a)) | — (only if users need it) | Owner | ARCH O-25 |
| O-26 | Deleting an organisation; a sole member cannot leave, because they are its last Owner (R-ORG-04 covers only the account deletion) | — (only if users need it) | Owner | ARCH O-26 |
| O-27 | `ModifiedByUserId` in the personal data export (§8.4) and on account deletion (R-AUTH-10): today handled like `CreatedByUserId` | Legal review (O-4) at the latest | Owner | ARCH O-27 |
| ~~O-28~~ | ~~Does assigning or replacing a project's list move the project's „last change“ on S30 (R-PRJ-01, R-PRJ-04)?~~ **Decided (owner, 2026-11-30, O-S7-3): yes** (v2.72-2) | – | – | ARCH O-28 |
| O-29 | Deleting a saved list on S14 after it was changed meanwhile: the 409 `conflict` shows the general error (no text in the UX copy) | — (design and UX copy) | Owner | ARCH O-29 |
| ~~O-33~~ | ~~„Mit Konformitätsbericht“ (R-DIR-02) needs `ConformanceReport`, which is P1 (step 7): move the checkbox to P1, or build the report before the release~~ **Decided (owner, 2026-12-16, O-S8-9):** P1 with the report upload (M7.3); S40 keeps no dead filter; the report part of K2 follows with it (v2.110-1) | – | – | ARCH O-33 |
| ~~O-34~~ | ~~A request the client sends while its session marker still names the previous user runs as the new user (§8.8, R-AUTH-07): refuse it with 409 by a request header carrying the marker, or keep it as built~~ **Decided (owner, 2026-12-22, O-S9-4): (a)** the request header and 409 `session-changed`, for state-changing requests (v3.4-2, §8.8) | – | – | ARCH O-34; #543 |
| ~~O-35~~ | ~~A candidate linked to a product that is merged later keeps the duplicate's id (R-CAN-01, §8.31): the merge re-points the links, or stored links are resolved on read and in the duplicate check~~ **Decided (owner, 2026-12-21, O-S9-3): (b)** resolved where it is used, never rewritten (v3.2-1, §8.32) | – | – | ARCH O-35; #562 |
| ~~O-36~~ | ~~A limit on creating contributor profiles (R-CTR-01, §7.3 name none): a per-user rate limit like organisation creation, or a maximum per user~~ **Decided (owner, 2026-12-22, O-S9-4): (a)** a per-user rate limit, 5 per day 🔧 (v3.4-1, §7.3) | – | – | ARCH O-36; #526 |
| O-37 | Look-alike display names of contributor profiles (homoglyphs, „l“/„I“) are not refused (R-CTR-01): a confusables check on creation, or moderation only | Legal review (O-4) | Owner | ARCH O-37; #527 |
| O-38 | Which profile kinds may publish in Flows B and D (R-PUB-05, R-CTR-02): today any kind, also a vendor about its own product, with the kind shown | Legal review (O-4) | Owner | ARCH O-38 |
| ~~O-39~~ | ~~A maximum number of assessments in one experience report (R-CTR-03, §7.2); proposal: at most the number of criteria of the release~~ **Decided (owner, 2026-12-22, O-S9-4):** at most the number of criteria of the release, in Flows D and E; test evidences of Flow E at most 20 🔧 (v3.4-3, §7.2) | – | – | ARCH O-39; TD-122 |
| O-40 | A restriction can be left behind: the author withdraws the restricted entry and publishes the same statement as a new entry, which is public until it is reported again (R-MOD-10, §8.21). Accept it, or keep a new entry of the same profile for the same product out of the public reads while an earlier one was restricted | before the pilot opens reporting | Owner | v3.0 (S9-11) |
| O-41 | Does a moderator see the consent record of a test result of the vendor side on S83 (R-MOD-08; PRV-08 says no today, `ARCH §4.6` keeps the record „for disputes and moderation“)? | Legal review (O-4) | Owner | v3.0 (S9-11, N6) |
| O-42 | More than one moderator: a deputy, and whether a moderator may then still decide a case about an item of their own (R-MOD-06) | — (only with a second moderator) | Owner | v3.0 (S9-11, C19) |
| O-43 | Which external product directories the list names (R-EXT-01); the menu item stays hidden until then | — | Project team | v3.0 (O-S9-10) |
| O-44 | The address of the WERTE.IT advice (`Contact:Advice`, R-ADV-01); the note stays hidden until then | — | WERTE.IT | v3.0 (O-S9-10) |
| O-45 | The mailbox that gets „new case“ (`Moderation:NotificationAddress`) and the contact address a decision names (`Moderation:ContactAddress`), and who reads them | production release with step 7 | Owner / WERTE.IT | v3.0 (S9-11) |

Closed by this spec: O-8 (§8.1), O-15 (SD7), H3 (SD11), H6 (SD9), UX-O8 (SD7).

Closed in v2 (owner, 2026-10-19): O-S1 (SD20), O-S2 (SD22), O-S3 (SD21), O-S4 (SD19), O-S6 (SD23). O-S5 stays open.

Closed in v2.2 (owner, 2026-11-02): UX-O9 (SD25).

Decided in v3.0 (owner, 2026-12-17, O-S9-8; §0.1): the 40 questions of step 7 (SD27 – SD36); **#488** — after a 403 the client asks the session probe again (R-MOD-06, SD37); **#544** — a signed-out tab takes the session of another tab over silently and keeps its draft (R-AUTH-07, SD37). Open for the owner's confirmation with v3.0: N1 – N7 (§0.1).

Closed in v2.23 (owner, 2026-11-14): #319 (R-AUTH-03: one answer for a wrong password and a locked account; S01 shows a fixed lockout note with every refused sign-in; S5-13 decision 1 (a)).

## 14. Follow-ups for other documents

| Document | Change |
|---|---|
| `ARCHITECTURE_v11.md` | e-mail dependency (`IEmailSender`, Lettermint SMTP, Mailpit; §2.1, §4.3 Platform, §10.1); dark theme (supersedes Handoff note); e-mail confirmation and lockout (§9.1); catalog import CLI (O-S1); admin endpoints for product-identity requests and merge (O-S2); candidate deletion (O-S3); data-export endpoint shape (§8.4); problem types (§8.6); `excludedBy[]` shape (§8.1, O-8 closed); O-15 closed |
| `TESTING_v9.md` | axe runs in both appearances; invariants for e-mail confirmation gate, lockout, last-Owner rule, account deletion refusal, share-link expiry bounds, staleness threshold, candidate deletion (published entry stays), catalog import atomicity; E2E uses Mailpit for J1/J2 sign-up flows |
| `ux_copy_procureaccess_v13.md` | new keys: `email.*` (all message types), appearance setting, lockout hint, unconfirmed-address notice and resend, e-mail send failure, invitation address mismatch, last-Owner messages, account deletion refusal, list deletion dialog, candidate removal dialog, duplicate candidate, archived-projects filter, compare-select label for project copies, copy product link, „Zu einem Projekt hinzufügen“, previous-version notice on S42, admin screens (R-ADM-02); `account.export.text` aligned with §8.4; O8 closed |
| `design_handoff_procureaccess_v1.md` (1.13) | §1.1 dark theme in v1 (SD11), H3 closed, H6 closed; dark mode in Figma (O-S5) |
| `prd_procureaccess_werteit_v6.md` | only if the owner wants SD11–SD13 reflected in the PRD (dark theme, e-mail confirmation); no scope change otherwise |
| `CLAUDE.md` (step 9) | reference this spec; rule: every feature requirement implemented names its `R-` ID in the PR description |

### 14.1 Follow-ups of v2 (done 2026-10-19)

| Document | Change |
|---|---|
| `ARCHITECTURE_v12.md` | O-17–O-20 closed; *proposal* markers removed from C74–C76 content; decisions SD19–SD23 in §16.4.16 |
| `TESTING_v10.md` | CAT-23 and WSP-04 from `conditional` to `planned`; §10 rows resolved; WebKit added to the CI browser matrix (SD19) |
| `ux_copy_procureaccess_v14.md` | „Vorschlag“ markers for S81, `admin.*` and `candidate.remove.*` removed |
| `design_handoff_procureaccess_v1.md` (1.14) | *proposal* markers in §5.3 removed; references updated |
| `CLAUDE_v3.md` | catalog data files no longer a proposal; supported browsers; references updated |

### 14.2 UX keys added in sprint 08 (S8-09)

The UX copy is the only source of every key's wording; this table only says which screen gained which keys in sprint 08 and where they are recorded (UX copy change rows U208 – U255). Keys an existing text reuses are in the rows named, not here.

| Screen or area | New keys | UX copy | Task |
|---|---|---|---|
| S50 „Beitragsprofil anlegen“, the profile chooser of S35, S51 and S55 | `contribute.profile.name.taken`, `contribute.profile.created`, `pageTitle.contribute.profile` | v55 (U208 – U212) | S8-12 |
| Shell: another account in another tab, organisation switch | `shell.session.otherAccount`, `shell.org.switched` | v56 (U213, U214) | S8-05 |
| S35 „Im Produktverzeichnis veröffentlichen“ | `publish.breadcrumb`, `publish.backToCandidate`, `publish.blocked.noCriteria.title`, `publish.step4.confirm.error`, `publish.error.title`, `publish.error.busy`, `pageTitle.publish.success` | v57 (U215 – U221) | S8-14b |
| S34 card „Veröffentlichung“, S35 updating, S36 | `candidate.published.profile`, `publish.update.title`, `publish.update.submit`, `publish.update.success.title`, `pageTitle.publish.update`, `pageTitle.publish.update.step`, `pageTitle.publish.update.success`, `publish.step3.fixed`, `publish.withdraw.error.title` | v58 (U222 – U227) | S8-15a |
| S51 „Erfahrungsbericht“, S52 „Produkt zur Aufnahme vorschlagen“ | `contribute.report.breadcrumb`, `contribute.report.error.title`, `contribute.report.assessment.generalPart`, `pageTitle.contribute.productRequest` | v59 (U228 – U233) | S8-16a, S8-16b |
| S53 „Meine Beiträge“, S36 for a test result | `contribute.mine.withdraw.testResultNote`, `contribute.mine.kind.experienceReport`, `contribute.mine.kind.testResult`, `contribute.mine.kind.projectEntry` | v60 (U234 – U236) | S8-18b |
| S55 „Prüfergebnis veröffentlichen“, steps 1 – 3 | `vendor.step1.intro`, `vendor.noProfile`, `vendor.step1.useCases.remove` | v61 (U237 – U240) | S8-19 |
| „Merken“: S32's dialog, S41 „Zu einem Projekt hinzufügen“, S33's name hint | `projects.detail.fromDirectory.title`, `projects.detail.fromDirectory.add`, `directory.product.addToProject.submit`, `directory.product.addToProject.empty`, `directory.product.addToProject.error.title`, `candidate.form.name.match.link`, `candidate.form.linked`, `candidate.form.unlink`, `common.error.retry` | v62 (U241 – U246) | S8-21b |
| S55 steps 4 – 5, its confirmation and updating | `vendor.success.title`, `pageTitle.vendor.success`, `pageTitle.vendor.republish.step` | v63 (U247 – U250) | S8-20 |
| S81 „Produktvorschläge“ | `shell.nav.admin`, `admin.requests.reject.title`, `admin.requests.error.title`, `admin.merge.duplicate`, `admin.merge.matches` and the further `admin.*` keys of U252, U253 | v64 (U251 – U254) | S8-23 |
| Saved lists of one name in S31, S32 and S41 | `criteria.saved.option`, `criteria.saved.option.time` | v65 (U255) | S8-27 |

### 14.3 Follow-ups of v3.0 (S9-11)

What the other documents take over from this version. *v3.1:* the owner approved the UX copy keys, the Handoff descriptions and the Figma mapping rows as lists on 2026-12-17; the three documents are written (UX copy v66, Handoff 1.70, Figma mapping 1.50). For TESTING and ARCHITECTURE the wording is proposed as numbered lists in the protocol of S9-11 (§10, §11); the task that starts step 7 (S9-12) writes their next versions from the proposals the owner accepted.

| Document | Change |
|---|---|
| TESTING | **MOD-01** names the transitions of FA-18 „States“ — the reinstatement, the review a moderator begins without a report, the withdrawal from every state, and that nothing leaves `Withdrawn`. **MOD-02** names every action that appends to the log (begin review, leave visible, restrict, withdraw, reinstate, leave or remove a statement) and the closing of the reports. **MOD-05**, **TEN-07**: a counter-statement only on an entry of „Unabhängige Angaben“, never under the entry's own profile, one per profile and entry. **SEC-04**, **SEC-05**: the three file types with the signature check, the separate origin, the upload bound to its account. **API-05**: the three policies of §7.3. **EXP-05**: the file store. Journey **J6** in the order of SD30. Proposals for new invariants: a reported entry is unchanged in every public answer (R-MOD-04); a restricted entry is in no public answer and its file answers 404 (R-MOD-11, R-REP-07); no moderation answer names a reporter (R-MOD-08). No invariant changes its status with this document *v3.3: MOD-01, ARC-04, the new MOD-07 and the report parts of MOD-04, MOD-06, API-05 and TEN-06 are written (`TESTING_v173.md`, S9-12); the rest with the tasks that flip them* *v3.6: MOD-02 and MOD-03 for the actions on an entry, the new MOD-09 and the action parts of MOD-04, MOD-06, PUB-13 and TEN-06 are written (`TESTING_v176.md`, S9-13a)* |
| ARCHITECTURE | §5.5: `ConformanceReport` with the format list, the name of another format and the upload; the uploaded file as an entity of its own. §5.6: `CounterStatement` with a state, the moment it ended and the removal; `ContentReport` with its outcome; `ModerationAction` for an entry **or** a statement and with the further actions. §7.2: the endpoints of §8.33 – §8.38. §7.3: `documentation.conformanceReport` instead of the flat names; `statements`. §4.3: how the Directory's reads get the counter-statements of the Moderation module without referencing it. §9.1: the policy `moderation:review` without `PlatformAdmin`; the record of role changes. §9.2: the three policies; the upload rules as decided. §10: the second host name and the file store in the backup. §16.5: O-40 – O-45 *v3.3: §4.3 and §5.5 (the states, the designated API), §5.6 `ContentReport`, §7.2 for the report and the queue, §9.1 the policy of `moderation:review` and ADR-014 rule 7 are written (`ARCHITECTURE_v152.md` C240, S9-12); the rest with the tasks that build it* *v3.6: §5.6 `ModerationAction` for an entry or a statement, §7.2 for the case and the actions, the opaque card of the designated API and the e-mails of a decision are written (`ARCHITECTURE_v154.md` C242, S9-13a)* |
| UX copy | *Done (v66, U256 – U265).* The next version with the keys of S90, S91, S82 – S84, S54, the additions to S53, S55 step 2, K2, S32, S40, the e-mails and the page titles — exactly as the owner approved them; the ⚖️ keys with the marker (SD38); „Stellungnahme“ in the glossary; S90 in the screen inventory and its open point O10 |
| Handoff | *Done (1.70), with the frames of S9-30 and the two shared components §3.5, §3.6.* §5.3: S90, S91, S82, S83, S84, S54 and the file field, from existing patterns; §4.2 K2 and §4.10 `pa-contribution-item` with the step-7 parts |
| Figma mapping | *Done (1.50).* Rows for the frames of S9-30 (S83, its decision dialog, the two components, the further frames of S41, S42 and S55 step 2); the screens without a frame are named with their planned paths |
| `@spec` tags of the client | The client's files name `docs/SPEC_v2.md`; the owner decides between renaming them and a pattern rule (S9-11, round 3) |
