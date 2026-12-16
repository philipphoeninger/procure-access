# ProcureAccess — Feature Specification

> **Status:** v2.110 (2026-12-16; v2.109 of 2026-12-15, v2.108 of 2026-12-15, v2.107 of 2026-12-15, v2.106 of 2026-12-14, v2.105 of 2026-12-14, v2.104 of 2026-12-14, v2.103 of 2026-12-11, v2.102 of 2026-12-10, v2.101 of 2026-12-10, v2.100 of 2026-12-10, v2.99 of 2026-12-09, v2.98 of 2026-12-09, v2.97 of 2026-12-09, v2.96 of 2026-12-09, v2.95 of 2026-12-10, v2.94 of 2026-12-09, v2.93 of 2026-12-09, v2.92 of 2026-12-09, v2.91 of 2026-12-08, v2.90 of 2026-12-08, v2.89 of 2026-12-08, v2.88 of 2026-12-08, v2.87 of 2026-12-08, v2.86 of 2026-12-07, v2.85 of 2026-12-07, v2.84 of 2026-12-07, v2.83 of 2026-12-04, v2.82 of 2026-12-04, v2.81 of 2026-12-04, v2.80 of 2026-12-04, v2.79 of 2026-12-04, v2.78 of 2026-12-03, v2.77 of 2026-12-03, v2.76 of 2026-12-03, v2.75 of 2026-12-03, v2.74 of 2026-12-03, v2.73 of 2026-12-03, v2.72 of 2026-11-30, v2.71 of 2026-11-26, v2.70 of 2026-11-26, v2.69 of 2026-11-24, v2.68 of 2026-11-23, v2.67 of 2026-11-19, v2.66 of 2026-11-19, v2.65 of 2026-11-19, v2.64 of 2026-11-19, v2.63 of 2026-11-19, v2.62 of 2026-11-19, v2.61 of 2026-11-19, v2.60 of 2026-11-18, v2.59 of 2026-11-18, v2.58 of 2026-11-18, v2.57 of 2026-11-18, v2.56 of 2026-11-18, v2.55 of 2026-11-18, v2.54 of 2026-11-18, v2.53 of 2026-11-18, v2.52 of 2026-11-18, v2.51 of 2026-11-18, v2.50 of 2026-11-18, v2.49 of 2026-11-18, v2.48 of 2026-11-17, v2.47 of 2026-11-17, v2.46 of 2026-11-17, v2.45 of 2026-11-17, v2.44 of 2026-11-17, v2.43 of 2026-11-17, v2.42 of 2026-11-16, v2.41 of 2026-11-16, v2.40 of 2026-11-16, v2.39 of 2026-11-16, v2.38 of 2026-11-16, v2.37 of 2026-11-16, v2.36 of 2026-11-16, v2.35 of 2026-11-16, v2.34 of 2026-11-16, v2.33 of 2026-11-16, v2.32 of 2026-11-16, v2.31 of 2026-11-16, v2.30 of 2026-11-15, v2.29 of 2026-11-15, v2.28 of 2026-11-15, v2.27 of 2026-11-15, v2.26 of 2026-11-15, v2.25 of 2026-11-15, v2.24 of 2026-11-14, v2.23 of 2026-11-14, v2.22 of 2026-11-14, v2.21 of 2026-11-14, v2.20 of 2026-11-14, v2.19 of 2026-11-14, v2.18 of 2026-11-13, v2.17 of 2026-11-13, v2.16 of 2026-11-13, v2.15 of 2026-11-12, v2.14 of 2026-11-12, v2.13 of 2026-11-12, v2.12 of 2026-11-12, v2.11 of 2026-11-12, v2.10 of 2026-11-11, v2.9 of 2026-11-11, v2.8 of 2026-11-10, v2.7 of 2026-11-10, v2.6 of 2026-11-09, v2.5 of 2026-11-09, v2.4 of 2026-11-09, v2.3 of 2026-11-05, v2.2 of 2026-11-02, v2.1 of 2026-10-29, v2 of 2026-10-19) — output of Phase 3, step 8 ("Write the feature spec") of `ai_development_process.md`. Supersedes v1 (2026-10-15). v2 records the owner's confirmation of the proposals O-S1–O-S4 and O-S6 (decisions SD19–SD23); behaviour and acceptance criteria are otherwise unchanged. The detailed P1 specification therefore moves to SPEC_v3. **v2.1** (2026-10-29, owner): change row in this file instead of a new version (see "Versioning of this document"), so that SPEC_v3 stays the P1 version. **v2.2** (2026-11-02, owner decision O-S2-3, sprint 02 task S2-12): UX-O9 closed in the same way (SD25). **v2.3** (2026-11-05, sprint 03 task S3-05, issue #180): `email-unconfirmed` in §8.6 and the open footer targets in §13, recorded in the same way. **v2.4** (2026-11-09, owner decisions before sprint 03 task S3-20): the details of §8.2 and the use of `selection-excluded` in §8.6, recorded in the same way. **v2.5** (2026-11-09, owner decisions before sprint 03 task S3-21): where the suggestion channel is configured and what fails on its placeholder (R-SUG-01), recorded in the same way. **v2.6** (2026-11-09, sprint 03 task S3-27): §13 O-1 names the gap list of release 2026.1, recorded in the same way. **v2.7** (2026-11-10, sprint 04 task S4-07, issue #243): R-SHL-10, R-SET-03 and §11 name the invariants that check them, and the header names the current versions, recorded in the same way. **v2.8** (2026-11-10, sprint 04 task S4-02, issue #181): §8.6 names the UX key of each problem type (UX copy v17 §6.3), recorded in the same way; the owner approved the keys with UX copy v17 on 2026-11-11 (O-S4-4). **v2.9** (2026-11-11, sprint 04 task S4-15b, owner decision O-S4-29 (a)): §8.2 adds `appliesTo[]` to each criterion of the criteria answer, recorded in the same way. **v2.10** (2026-11-11, sprint 04 task S4-18b, owner decisions O-S4-48, O-S4-55, O-S4-56): §8.7 adds the contract of the usage event `CriteriaListShown` and §7.3 its rate limit, recorded in the same way. **v2.11** (2026-11-12, sprint 04 task S4-20a, owner decisions O-S4-6, O-S4-62 – O-S4-67): §8.3 names the text keys and the cell content of the export files, the Excel table and the CSV formula guard, recorded in the same way. **v2.12** (2026-11-12, sprint 04 task S4-21a, owner decisions O-S4-69, O-S4-70): §7.3 says how the client IP is found behind the proxies and adds the limit of `/health/ready`, recorded in the same way. **v2.13** (2026-11-12, sprint 04 task S4-22, owner decision O-S4-77 (a)): §11 lists A11Y-02 (J1) among the invariants of step 2, as TESTING §9 does, recorded in the same way. **v2.14** (2026-11-12, sprint 04 task S4-23, API-06): §8 says how the catalog answers name their language, recorded in the same way. **v2.15** (2026-11-12, sprint 04 task S4-24, owner decisions O-S4-6, O-S4-78 – O-S4-80): §8.3 fills the column „Kurzbeschreibung“ from the new catalog field, and §13 O-1 names the current gap list, recorded in the same way.
> **Combines** (the inputs of v1; the current versions are in the line „Current versions“ below):
> - `prd_procureaccess_werteit_v5.md` — product scope, personas, P0/P1/P2 (authoritative for *what* and *why*)
> - `ARCHITECTURE_v10.md` — modules, flows A–E, domain model, API (authoritative for *how it is built*)
> - `design_handoff_procureaccess_v1.md` (1.12) — screens, components, behaviour, tokens (authoritative for *how it looks and behaves*)
>
> **Also used:** `ux_copy_procureaccess_v12.md` (all UI strings and keys, screen inventory), `TESTING_v8.md` (invariant catalogue), `kriterienkatalog_bit_inklusiv_v1.md` (1.5), `pruefung_hauptdokumente_v1.md` (decisions D1–D7), `CLAUDE.md` (existing codebase), owner decisions of 2026-10-15 (§0).
>
> **Aligned follow-up documents (v2):** `ARCHITECTURE_v12.md`, `TESTING_v10.md`, `ux_copy_procureaccess_v14.md`, `design_handoff_procureaccess_v1.md` (1.14), `CLAUDE_v3.md`.
>
> **Current versions of the related documents (v2.110):** `ARCHITECTURE_v149.md`, `TESTING_v168.md`, `ux_copy_procureaccess_v65.md`, `design_handoff_procureaccess_v1.md` (1.69), `figma_code_mapping_procureaccess_v1.md` (1.49), `CLAUDE.md`, `docs/codebase/` (until 2026-12-04 `CODEBASE_v1.md`).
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
  - Priority: **P0** = MVP, **P1** = fast follow (short spec only, detailed in SPEC_v3), **P2** = future, design must not block it.
  - Acceptance criteria use **Given/When/Then** for stateful flows and **checklists** otherwise.
- **Placeholders** marked ⚖️ depend on the bundled legal review (PRD §11, ARCH O-4); marked 🔧 are configurable values whose defaults the owner confirmed on 2026-10-19 (SD23) and 2026-10-29 (SD24).

### Versioning of this document

`SPEC_v1.md` is versioned like the other documents (new file per version, change table at the top). A new version is due:

1. **At the start of sprint planning for migration step 7** (Moderation and P1): SPEC_v3 details the P1 feature areas (FA-18) that are only outlined here.
2. **Earlier, if** the bundled legal review returns results (O-4), or a migration step forces a deviation from an acceptance criterion here, or the owner changes a P0 decision.

v2 (2026-10-19) was created for the owner's confirmation of the proposals (SD19–SD23); because of it, the P1 version in item 1 is SPEC_v3.

Minor clarifications that do not change behaviour are recorded as "v1.x" in the change table of the same file only when the owner asks for it; otherwise a new version is created.

#### Changes in v2.1 (2026-10-29)

Recorded in this file at the owner's request; SPEC_v3 stays the P1 version of item 1. Source: the sprint-01 findings in `TECH_DEBT_v1.md` (TD-11, issue #123).

| # | Change | Driver |
|---|---|---|
| v2.1-1 | R-MET-01 names the table as built: `analytics."UsageEvents"` (entity `UsageEvent`); wording only, no behaviour change | Sprint 01, S1-23 (P2); `ARCHITECTURE_v14.md` C91 |
| v2.1-2 | Log retention **90 days 🔧**, confirmed as a default (SD24); R-ADM-04 names it | Owner, 2026-10-29; sprint 01, S1-22 (D4, P4) |

#### Changes in v2.2 (2026-11-02)

Recorded in this file like v2.1; the S2-12 task allowed recording the decision in §13. No behaviour or acceptance criterion changes.

| # | Change | Driver |
|---|---|---|
| v2.2-1 | UX-O9 closed: plural forms are separate keys chosen with `Intl.PluralRules` (SD25); removed from §13 | Owner decision O-S2-3, 2026-11-02; sprint 02, S2-12 (`docs/sprints/sprint_02/S2-12_pluralisation.md`) |

#### Changes in v2.3 (2026-11-05)

Recorded in this file like v2.1 and v2.2 (owner, sprint 03, S3-05); SPEC_v3 stays the P1 version. Source: the sprint-02 findings in `TECH_DEBT_v2.md` (TD-14, issue #180). No behaviour or acceptance criterion changes.

| # | Change | Driver |
|---|---|---|
| v2.3-1 | §8.6 names `email-unconfirmed`, as `ARCHITECTURE_v16.md` §7.1 and C72 already did; 13 problem types | Owner decision 3 of 2026-11-01; sprint 02, S2-10 P3 |
| v2.3-2 | §13: the open targets of the footer links of R-SHL-06 — „Über ProcureAccess“ (O-23) and „Projekt WERTE.IT“ (O-24) are new, „Kriterium vorschlagen“ is O-6 | Sprint 02, S2-15 P2; `ARCHITECTURE_v16.md` C99 |

#### Changes in v2.4 (2026-11-09)

Recorded in this file like v2.1 – v2.3; SPEC_v3 stays the P1 version. Source: the owner decisions of 2026-11-09 before sprint 03 task S3-20 (`docs/sprints/sprint_03/S3-20a_priority_resolution.md`, `S3-20b_criteria_endpoint.md`; `ARCHITECTURE_v23.md` C108, `ARCHITECTURE_v24.md` C109). §8.2 is as built in S3-20b; no acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.4-1 | §8.2: `productPart` is one value — of the criterion's applicability rows that match the selection, the selected part with the lowest sort order; `null` when none names a part (Kriterienkatalog K-4) | Owner decision 2 |
| v2.4-2 | §8.2: a procedure criterion („Geprüft nach …“) has `allowedRatings: []`, `number: null`, `productPart: null` and no procedure texts — it is never rated (C30) | Owner decision 3; SPEC §8.3 (empty number) |
| v2.4-3 | §8.2, §8.6: 400 `validation` for an incomplete selection (CAT-11), 400 `selection-excluded` for a value excluded by the rules of the release, both with field errors keyed as sent; 404 `not-found` for an unknown release, no active release, or a release `catalog activate` would refuse | Owner decisions 5, 7 |
| v2.4-4 | §8.2: the fields the example left open — `standardReferences[]` `{ standard, clause, url }`, `procedureTexts[]` with the BIT inklusiv texts and their own `allowedRatings`, `level` as `A` / `B` / `Info` (the UX keys `criteria.priority.A` …), `number` = the criterion key; the key scheme of the example follows S3-15 | S3-20b; `ARCHITECTURE_v20.md` C105 |

#### Changes in v2.5 (2026-11-09)

Recorded in this file like v2.1 – v2.4; SPEC_v3 stays the P1 version. Source: the owner decisions of 2026-11-09 before sprint 03 task S3-21 (`docs/sprints/sprint_03/S3-21_criteria_suggestion_link.md`; `ARCHITECTURE_v25.md` C110). The release build runs in CI, in the client image and in staging, so it cannot fail while O-6 is open; the fourth acceptance criterion of R-SUG-01 moves to a release check. Behaviour for the user is unchanged.

| # | Change | Source |
|---|---|---|
| v2.5-1 | R-SUG-01: `Contact:CriteriaSuggestion` is the client setting `criteriaSuggestion` of the environment files (`environment.ts`, `environment.prod.ts`), not an API setting — no endpoint (ARCH §16.4.2); one value for every environment, because it is WERTE.IT's channel. The 🔧 placeholder is a `mailto:` address on the reserved domain `.invalid`; the link is shown with it outside production | Owner decisions 2a, 3a |
| v2.5-2 | R-SUG-01: „production build fails“ → the release check `scripts/check-release-config.mjs` fails while the value is the placeholder or neither `mailto:<address>` nor an https URL; it runs before a production release, not on pull requests (its self-test runs in CI stage 1). R-SHL-07 (GP.3) can use the same check | Owner decision 1a |
| v2.5-3 | R-SUG-01: the hidden suffix is `suggest.external` for a `mailto:` channel and `suggest.external.url` for a URL (UX copy v16, U85); from the footer the mail has the subject `suggest.mailSubject` and no body — the body with the criterion key comes with S11 | Owner decision 4 |

#### Changes in v2.6 (2026-11-09)

Recorded in this file like v2.1 – v2.5; SPEC_v3 stays the P1 version. Source: sprint 03 task S3-27 (`docs/sprints/sprint_03/S3-27_release_2026_1_texts.md`).

| # | Change | Source |
|---|---|---|
| v2.6-1 | §13 O-1: release 2026.1 exists as a folder with the BIT inklusiv texts but without priorities and plain-language titles; `docs/kriterienkatalog_2026_1_luecken_v1.md` lists what is missing per criterion. The folder has no field for the short description (Kurzbeschreibung) of Kriterienkatalog §6.1 and the export column of §8.4 yet | S3-27 |

#### Changes in v2.7 (2026-11-10)

Recorded in this file like v2.1 – v2.6; SPEC_v3 stays the P1 version. Source: sprint 04 task S4-07 (`docs/sprints/sprint_04/S4-07_documentation_session.md`, issue #243, `TECH_DEBT_v3.md` TD-37). The acceptance criteria name the invariants that check them since sprint 03; behaviour is unchanged.

| # | Change | Source |
|---|---|---|
| v2.7-1 | R-SHL-10: the first acceptance criterion names A11Y-09 (reflow at 320 × 256 CSS px, `active` since `TESTING_v26.md`) for the pages of the new shell and every rebuilt screen; legacy screens stay a manual check per TESTING §7.2 until they are rebuilt | S3-05 P4 |
| v2.7-2 | R-SET-03: the second acceptance criterion names A11Y-08 (axe in both appearances, `active` since `TESTING_v29.md`) instead of „TESTING follow-up, §14“ | S3-10 P3 |
| v2.7-3 | §11 step 1 lists the invariants that TESTING §9 activates for it: API-05 (registration, password reset), A11Y-08 and A11Y-09 were missing | S3-10 P3 |
| v2.7-4 | Header: the current versions of the related documents (ARCHITECTURE v28, TESTING v40, UX copy v16, Handoff and Figma mapping 1.16) | TD-37 |

#### Changes in v2.8 (2026-11-10)

Recorded in this file like v2.1 – v2.7; SPEC_v3 stays the P1 version. Source: sprint 04 task S4-02 (`docs/sprints/sprint_04/S4-02_ux_copy_v17.md`, issue #181, S2-11 P1). No behaviour or acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.8-1 | §8.6 names the UX key the client shows for each problem type, as UX copy v17 §6.3 lists them: new keys for `antiforgery`, `profile-mismatch`, `entry-withdrawn`, `selection-excluded`; existing texts for `locked-criteria-list`, `test-status-unknown`, `no-criteria-list`, `release-mismatch`. Approved by the owner with UX copy v17 on 2026-11-11 (O-S4-4) | Sprint 04, S4-02; S2-11 P1, S3-20a P3 |

#### Changes in v2.9 (2026-11-11)

Recorded in this file like v2.1 – v2.8; SPEC_v3 stays the P1 version. Source: sprint 04 task S4-15b (`docs/sprints/sprint_04/S4-15b_detail_panel_sections.md`, owner decision O-S4-29 (a) of 2026-11-11). Acceptance criteria are unchanged.

| # | Change | Source |
|---|---|---|
| v2.9-1 | §8.2: each criterion carries `appliesTo[]`, the selected app types it applies to as `{ id, name }` in app-type order (empty for a procedure criterion), for „Gilt für“ in the detail panel of S11 (Handoff §5.5) | S4-15b, O-S4-29 |

#### Changes in v2.10 (2026-11-11)

Recorded in this file like v2.1 – v2.9; SPEC_v3 stays the P1 version. Source: sprint 04 task S4-18b (`docs/sprints/sprint_04/S4-18b_criteria_list_shown.md`, owner decisions O-S4-48, O-S4-55, O-S4-56 of 2026-11-11). Acceptance criteria are unchanged; §9.1 named no trigger for `CriteriaListShown`.

| # | Change | Source |
|---|---|---|
| v2.10-1 | §8.7 (new): `POST /api/v1/configurator/criteria-list-shown` writes `CriteriaListShown`; the client calls it once per new selection shown on S11, and a failure shows nothing | S4-18b, O-S4-48, O-S4-55 |
| v2.10-2 | §7.3: rate limit of that endpoint (client IP, memory only, 30 per 10 minutes 🔧), built with the limiter of the anonymous export (S4-21); the client ignores the 429 | S4-18b, O-S4-56 |

#### Changes in v2.11 (2026-11-12)

Recorded in this file like v2.1 – v2.10; SPEC_v3 stays the P1 version. Source: sprint 04 task S4-20a (`docs/sprints/sprint_04/S4-20a_texts_csv.md`, owner decisions O-S4-6 and O-S4-62 – O-S4-67 of 2026-11-12). Acceptance criteria are unchanged; §8.3 did not say what three columns hold.

| # | Change | Source |
|---|---|---|
| v2.11-1 | §8.3: the texts of the files are UX copy keys (`exportFile.*`, UX copy v24 U109; priority labels `criteria.priority.*`) | S4-20a, O-S4-62, O-S4-63 |
| v2.11-2 | §8.3: „Titel“ = plain-language title, else the catalog title; „Kurzbeschreibung“ empty until the catalog has the field; „Priorität (Ihre Wahl)“ = the level that applies (the user's choice, else the recommendation) | S4-20a, O-S4-6, O-S4-65 |
| v2.11-3 | §8.3: the data range of „Kriterien“ is an Excel table named `Kriterien` (no colour style) instead of a plain defined name; the tool URL on „Info“ is 🔧 `Export:ToolUrl` | S4-20a, O-S4-64, O-S4-66 |
| v2.11-4 | §8.3: a CSV text cell that a spreadsheet would read as a formula gets a leading apostrophe | S4-20a, O-S4-67 |

#### Changes in v2.12 (2026-11-12)

Recorded in this file like v2.1 – v2.11; SPEC_v3 stays the P1 version. Source: sprint 04 task S4-21a (`docs/sprints/sprint_04/S4-21a_rate_limit_health.md`, owner decisions O-S4-69 (a), O-S4-70 (a) of 2026-11-12).

| # | Change | Source |
|---|---|---|
| v2.12-1 | §7.3: „client IP“ is the address the trusted reverse proxies forward (private and loopback networks only, at most 🔧 2 proxies); an IPv6 client counts by its /64 network | S4-21a, O-S4-69 |
| v2.12-2 | §7.3: new row `/health/ready` — at most 2 checks at a time over all callers 🔧, no queue, 429 without `retryAfterMinutes`; the timeout of a ready check is 🔧 (5 s) | S4-21a, O-S4-70, #112 |
| v2.12-3 | §7.3: `retryAfterMinutes` is the length of the window, rounded up — an upper bound, never too short | S4-21a |

#### Changes in v2.13 (2026-11-12)

Recorded in this file like v2.1 – v2.12; SPEC_v3 stays the P1 version. Source: sprint 04 task S4-22 (`docs/sprints/sprint_04/S4-22_j1_export_m2_exit.md`, owner decision O-S4-77 (a) of 2026-11-12; open point P4 of S4-07).

| # | Change | Source |
|---|---|---|
| v2.13-1 | §11 step 2: A11Y-02 (J1 keyboard-only, anonymous part) among the invariants activated, as in TESTING §9 — it was active since sprint 04 (S4-13) but missing here | S4-22, O-S4-77 |

#### Changes in v2.14 (2026-11-12)

Recorded in this file like v2.1 – v2.13; SPEC_v3 stays the P1 version. Source: sprint 04 task S4-23 (`docs/sprints/sprint_04/S4-23_accept_language.md`, API-06; no owner decision needed).

| # | Change | Source |
|---|---|---|
| v2.14-1 | §8: the catalog answers of §8.1 and §8.2 honour `Accept-Language` (`de`, `en`), name the language served in `Content-Language` and vary by `Accept-Language`; while a release has German texts only, every request gets German, never 406 | S4-23, API-06 |

#### Changes in v2.15 (2026-11-12)

Recorded in this file like v2.1 – v2.14; SPEC_v3 stays the P1 version. Source: sprint 04 task S4-24 (`docs/sprints/sprint_04/S4-24_short_description.md`, issue #237; owner decisions O-S4-6 (a), O-S4-78 (a), O-S4-79 (a), O-S4-80 (a) of 2026-11-12; `ARCHITECTURE_v43.md` ADR-016, C129).

| # | Change | Source |
|---|---|---|
| v2.15-1 | §8.3: „Kurzbeschreibung“ is the criterion's short description, the new optional catalog field (`shortDescriptionDe` in the release folder); the cell stays empty while the project team has not written it. The criteria answer of §8.2 does not carry it yet (O-S4-78 (a)) | S4-24, O-S4-6, O-S4-78, O-S4-79 |
| v2.15-2 | §13 O-1 names the gap list `kriterienkatalog_2026_1_luecken_v3.md`, which now lists the short description as missing for every criterion (O-S4-80 (a)) | S4-24, O-S4-80 |

#### Changes in v2.16 (2026-11-13)

Recorded in this file like v2.1 – v2.15; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-07 (`docs/sprints/sprint_05/S5-07_cookie_session_server.md`; owner decisions S5-07 Q1 (A), Q2 (a), Q3 (a) of 2026-11-13; `ARCHITECTURE` C133). S5-07 changed §8.8 and §7.3 without this table; it was added with v2.69 (S6-09, TD-78).

| # | Change | Source |
|---|---|---|
| v2.16-1 | New §8.8 „Session probe, sign-in and sign-out“: `GET /auth/session` (always 200, never renews), `POST /auth/login` (204; every refused sign-in 400 `validation` keyed `$`, never 401), `POST /auth/logout` (204), and the antiforgery rule with its exemptions | S5-07, Q2 (a) |
| v2.16-2 | §7.3 client IP: the API also takes the scheme from `X-Forwarded-Proto` of a trusted proxy, because the Secure cookies of §8.8 need an HTTPS request behind the TLS-terminating proxy | S5-07 |

#### Changes in v2.110 (2026-12-16)

Recorded in this file like v2.1 – v2.109. Source: sprint 08 task S8-09 (`docs/sprints/sprint_08/S8-09_documentation_session.md`; owner decision O-S8-9 of 2026-12-16 and S8-09 decisions 1 (a) – 3 (a); `ARCHITECTURE` C237; TESTING V672 – V674). Documents only; the one requirement change is v2.110-1, which moves a filter that was never offered.

| # | Change | Source |
|---|---|---|
| v2.110-1 | R-DIR-02, R-ENT-02 — **O-33 decided (owner, 2026-12-16, O-S8-9):** the filter „Mit Konformitätsbericht“ is **P1**, built with the report upload (`ConformanceReport`, roadmap M7.3, step 7); S40 keeps no dead filter, as built (v2.76-2). The report part of K2 („Nachweise“) on S41 and S42 follows with it (v2.77-2, v2.79-1). §13 O-33 closed | O-S8-9 |
| v2.110-2 | §13 — six new open questions **O-34 – O-39** from the protocols of sprint 08, each with its row in `ARCHITECTURE` §16.5 (S8-09 decision 1 (a): only those that need an owner, architecture or legal decision) | S8-05 P1, S8-10a P3, S8-12 P1, P3, S8-13 P4, P6, S8-21a P1 |
| v2.110-3 | §14.2 new: the UX keys of sprint 08 by screen, with their UX copy version and rows (S8-09 decision 2 (a)); the requirement texts that said „(new key, §14)“ name their keys: R-AUTH-10 `account.delete.soleOwner`, R-SAV-06 `criteria.saved.delete.*`, R-PRJ-05 `projects.filter.archived`, R-CAN-09 `candidate.remove.*`, R-ENT-04 `directory.product.compare.projectCopy`, R-ENT-10 `directory.product.copyLink`, R-ENT-11 `directory.product.addToProject`, R-ORG-02 `org.invite.mismatch` | Sprint row S8-09 |
| v2.110-4 | §9.2 indicators „published vs. private workspace entries“ and „growth of Kanal-1 and Kanal-2 entries“: their queries are in `TECHNICAL.md` §8.2 (`published-workspace-entries`, `channel-growth`), checked by OPS-05 (TESTING V672) | S6-30 P8 |
| v2.110-5 | Header: the current versions of the related documents | – |

#### Changes in v2.109 (2026-12-15)

Recorded in this file like v2.1 – v2.108. Source: sprint 08 task S8-27 (`docs/sprints/sprint_08/S8-27_m6_followups_j4.md`; owner decision O-S8-6 and S8-27 1 – 3 (a) of 2026-12-15; UX copy v65 U255; TESTING V667 – V671; issues #482, #515). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.109-1 | R-PRJ-02, R-PRJ-04, R-ENT-04 — **saved lists of one name in a select** (#482): S31's `projects.create.criteria`, the list dialog of S32 (`projects.criteria.list`) and S41's compare select show a saved list by its name alone while no other list of the organisation carries the same name (case aside). Lists that share a name show the day of their last change after it (`criteria.saved.option`), and the time too for lists of one name changed on the same day (`criteria.saved.option.time`), in the server's time zone (🔧 `App:TimeZone`), so every option has its own accessible name. S37 over S32's dialog names the chosen list the same way. The copies of projects in S41's select are not affected | O-S8-6, S8-27 2 (a) |
| v2.109-2 | R-PRJ-05 — „archived projects are read-only for everyone“ is the invariant **WSP-05** (TESTING V669); its server behaviour is v2.60-3, v2.67-1, v2.67-4 and v2.71-1 | S8-27 3 (a), TD-109 |

#### Changes in v2.108 (2026-12-15)

Recorded in this file like v2.1 – v2.107. Source: sprint 08 task S8-23 (`docs/sprints/sprint_08/S8-23_s81_client.md`; owner decisions S8-23 1 (a) – 4 (a) of 2026-12-15; UX copy v64 U251 – U254; Handoff 1.67; TESTING V663 – V666). R-ADM-02 is met in the UI; no acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.108-1 | R-ADM-02, the screen S81 at `/verwaltung/produktvorschlaege` (Handoff §5.3 „S81 as built“): the open requests (§8.29) with the resolver's matches **before** accept and reject, reject with the required reason in a dialog; the merge (§8.31) as a section of the page — a search for the duplicate, then for the target (the identity matches of §8.22, so also a product without an entry), then a confirmation that names both and says the merge cannot be undone (`admin.merge.note`; owner decision 2 (a)). The German strings are in the UX copy (§14 follow-up of v1 done): twelve new keys (U251 – U253) | S8-23; decisions 2 (a), 3 (a) |
| v2.108-2 | Who reaches it: the platform role `PlatformAdmin` from the session probe's `roles` — the role grants no permission, and the server's policy checks the role alone (owner decision 1 (a)); a signed-in user without it gets S80 „Kein Zugriff“ in place, the address kept; an anonymous visitor the sign-in first; the entry „Produktvorschläge“ in the menu „Konto“ shows only with the role. The server stays the authority (TEN-06): a refused list shows „Kein Zugriff“ too | S8-23; decision 1 (a) |
| v2.108-3 | `requesterNotified: false` (§8.29, owner decision S8-22 6 (a)) is shown after the decision (`admin.requests.notNotified`); a request another administrator decided first shows `admin.requests.decided` in its card | S8-23; S8-22a open point P3 |

#### Changes in v2.107 (2026-12-15)

Recorded in this file like v2.1 – v2.106. Source: sprint 08 task S8-20 (`docs/sprints/sprint_08/S8-20_s55_steps_4_5_j7.md`; owner decisions S8-20 1 (a) – 4 (a) of 2026-12-14; UX copy v63 U247 – U250; TESTING V658 – V662). No acceptance criterion changes; the rows record how R-VEN-05 – R-VEN-07 are met on the client. No endpoint changes.

| # | Change | Source |
|---|---|---|
| v2.107-1 | R-VEN-05 on the client: S55 step 4 asks for „Zustimmung erteilt von“, „für (auftraggebende Stelle)“, the day (`TT.MM.JJJJ`, not in the future) and, optionally, how; the confirmation `vendor.step4.confirm` is required. The form starts empty in both modes; the update mode adds `vendor.republish.consentNote`. A 400 at `consent.*` returns from step 5 to step 4 with the server's message at its field | S8-20 |
| v2.107-2 | R-VEN-06 on the client: step 5 asks „Veröffentlichen als“ first (only vendor and auditor profiles; a profile created in the gate is chosen), because the preview names the profile; then it sends the statement to §8.27 — whenever the step opens or the profile changes — and shows `vendor.step5.preview` with the product's name and vendor line and the entry card K1 – K4 of the answer, not linked. A refused preview lists the server's messages in the step's error summary. „Prüfergebnis veröffentlichen“ sends §8.26 with the consent and one `clientRequestId` per page; the same id after a `conflict`, a new one after `request-conflict`. The success shows in place: H1 `vendor.success.title` with `pageTitle.vendor.success`, `vendor.success`, the link `publish.success.view` to S42 (owner decision S8-20 1 (a)) | S8-20 |
| v2.107-3 | R-VEN-07 on the client: S53 offers „Neues Prüfergebnis veröffentlichen“ on a visible test result and opens `/beitragen/pruefergebnis/{entryId}`. The page reads the current version from §8.16 (S8-17 P2): the profile is the user's own of the same display name and kind (§8.18 names are unique), a procedure is found again by its catalog name, the product parts from the stored criteria (§8.2), the levels the scope still allows; an entry that is unknown, withdrawn, from a project, of another account or named by no GUID is „not found“. Step 1 shows the product as text (owner decision S8-20 2 (a)), step 5 `publish.step3.fixed`; H1 `vendor.republish.title`, title `pageTitle.vendor.republish.step` (3 (a)); the send is the `PUT` | S8-20 |
| v2.107-4 | S53 shows `contribute.mine.vendorCta` → S55 below the list, before the link to S50 (owner decision S8-19 4 (a)) | S8-20 |

#### Changes in v2.106 (2026-12-14)

Recorded in this file like v2.1 – v2.105. Source: sprint 08 task S8-26 (`docs/sprints/sprint_08/S8-26_contracts_deferred_invariants.md`; TESTING V650 – V657). No requirement and no acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.106-1 | The header names `TESTING_v164.md`: the contract tests across the three write paths and DIR-03 `active`; every step-6 invariant of §11 is active or its deferred part is named with its step (TESTING V657) | S8-26 |

#### Changes in v2.105 (2026-12-14)

Recorded in this file like v2.1 – v2.104. Source: sprint 08 task S8-24 (`docs/sprints/sprint_08/S8-24_account_step6.md`; owner decisions S8-24 D1 (a), D2 (a), D3 (a) of 2026-12-14; ARCHITECTURE C236; TESTING V646 – V649). No acceptance criterion changes: the rows record how R-AUTH-09 and R-AUTH-10 are met for step 6 and what stays with the legal review.

| # | Change | Source |
|---|---|---|
| v2.105-1 | R-AUTH-10, §8.13: deleting an account withdraws every entry published under the user's contributor profiles that is not withdrawn yet — entries from a project, test results of the vendor side and experience reports alike —, an experience report with the purge of §8.21; no row of an entry is deleted. The sprint row of S8-24 had project entries stay; the requirement, ARCHITECTURE §9.3 and the ⚖️ text `account.delete.text` say „withdrawn“, and that is built | S8-24 D1 (a) |
| v2.105-2 | R-AUTH-10, §8.13, §8.18: „detached and anonymised“ means that the profile is linked to no account any more. The profile stays with its display name, which stays taken; after the deletion it shows on nothing public. ⚖️ Whether the name must be replaced or erased is the legal review's (O-4) | S8-24 D2 (a) |
| v2.105-3 | §8.13: the product requests the account sent (§8.24) are deleted with it, decided or not. The administration log keeps what an administrator decided and the administrator's account id, also of a deleted administrator (audit trail; O-4). Product requests are not part of the export of §8.4 | S8-24 D3 (a); S8-13b P1, S8-22a P2 |
| v2.105-4 | §8.13: new answer **409 `conflict`** (`editorDisplayName: null`) while another request publishes or withdraws one of the user's entries; the account is not deleted and the request can be sent again | S8-24 |
| v2.105-5 | §8.4: the section `contributions` is built — its fields and the two shapes of `content`; with it R-AUTH-09 is met in full (PRV-07 complete) | S8-24 |

#### Changes in v2.104 (2026-12-14)

Recorded in this file like v2.1 – v2.103. Source: sprint 08 task S8-21, part b (`docs/sprints/sprint_08/S8-21b_merken_screens.md`; owner decisions S8-21 2 (a), 4 (a) of 2026-12-10 and S8-21b 1 (a) – 4 (a) of 2026-12-14; UX copy v62 U241 – U246; TESTING V642 – V645). No acceptance criterion changes; the rows record how R-CAN-01, R-CAN-02 and R-ENT-11 are met on the client.

| # | Change | Source |
|---|---|---|
| v2.104-1 | R-CAN-01 on the client: S32's menu „Produkt hinzufügen“ offers `projects.detail.addProduct.fromDirectory`, a dialog with the rules of S13 — the search field `directory.search` searches as S40 (300 ms after typing, Enter at once), the results of S40's order with name and vendor (no entry count), 20 per page with S40's paginator, and „„{{product}}“ übernehmen“ per result. Success opens S34 of the new candidate. 409 `candidate-duplicate` shows `candidate.duplicate` in the dialog's error notice | S8-21b; decisions 2 (a), 4 (a), S8-21b 3 (a) |
| v2.104-2 | R-ENT-11 on the client: S41 offers „Zu einem Projekt hinzufügen“ to an Editor or Owner of the active organisation; its chooser lists the organisation's projects in the state „Laufend“ by name as radio options without a preselection (`directory.product.addToProject.empty` without one); success closes it and announces `directory.product.addToProject.done`; a refusal shows the dialog's error notice | S8-21b; decision 4 (a) |
| v2.104-3 | R-CAN-02, the name hint on S33: when the name or the vendor field is left with a name of at least 3 characters, and once when the form opens for an unlinked candidate, S33 asks §8.22 and shows every match below „Anbieter“ with „Mit „{{product}}“ verknüpfen“; the choice is sent with „Speichern“ as `softwareProductId` (§8.32) and can be taken back with „Verknüpfung aufheben“ until then. A linked candidate shows `candidate.form.linked` and asks nothing | S8-21b; decisions 4 (a), S8-21b 1 (a), 2 (a) |
| v2.104-4 | R-PUB-03: S35 skips step 1 for a candidate linked to a product of the directory too, as §8.32 asked — the request names no `productIdentity`, and the server publishes to the linked product | S8-21b; S8-21a F6 |

#### Changes in v2.103 (2026-12-11)

Recorded in this file like v2.1 – v2.102. Source: sprint 08 task S8-21, part a (`docs/sprints/sprint_08/S8-21a_merken_server.md`; owner decisions S8-21 1 (a) – 4 (a) of 2026-12-10; ARCHITECTURE C235; TESTING V638 – V641). No acceptance criterion changes; the rows record how R-CAN-01 and the server parts of R-CAN-02 and R-ENT-11 are met.

| # | Change | Source |
|---|---|---|
| v2.103-1 | R-CAN-01 on the server (new §8.32): `POST /projects/{id}/candidates { softwareProductId }` adds a candidate linked to that product of the directory; name, vendor and website the body leaves out are the product's, what it names is kept (`""` clears an optional field). A merged product means its target (PUB-07). The same product is in a project once: a second one answers **409 `candidate-duplicate`**, shown as `candidate.duplicate` (new row in §8.6); another project may have it too. An unknown product is 400 at `softwareProductId`; archived projects 409 `project-archived`, Readers 403 | S8-21a; decisions 3 (a), 4 (a) |
| v2.103-2 | R-CAN-02, the link of the name hint on the server: `PATCH /candidates/{id} { softwareProductId }` links an unlinked candidate to a product of the directory and leaves its facts as they are; the same product again changes nothing, another product than the linked one is 400 at `softwareProductId` — a linked candidate (also one linked by its first publication) keeps its product. The product another candidate of the project has: 409 `candidate-duplicate`. The candidate answer names its product as `directoryProduct { id, name }` | S8-21a |
| v2.103-3 | „Once per project“ is checked by the server under the project's row lock, without a unique index (owner decision S8-21 3 (a)): Flow B stores its link after the directory has committed, so its link is not checked — a publication may link a second candidate of a project to a product the project has (open point of S8-21a) | S8-21a; decision 3 (a) |
| v2.103-4 | The screens — „Aus dem Produktverzeichnis übernehmen“ on S32 as a dialog with the S13 rules (owner decision S8-21 2 (a)), „Zu einem Projekt hinzufügen“ on S41 and the hint on S33 — and their nine new UX keys (decision 4 (a)) come with S8-21b; R-ENT-11's chooser lists the projects in the state „Laufend“ of the active organisation | S8-21a; decisions 1 (a), 2 (a), 4 (a) |

#### Changes in v2.102 (2026-12-10)

Recorded in this file like v2.1 – v2.101. Source: sprint 08 task S8-22, part b (`docs/sprints/sprint_08/S8-22b_merge_folding.md`; owner decisions S8-22 4 (a), 5 (a) of 2026-12-10; ARCHITECTURE C234; TESTING V634 – V637). The second part of S8-22: the merge of duplicates. R-ADM-02 is met on the server; the screen S81 follows with S8-23.

| # | Change | Source |
|---|---|---|
| v2.102-1 | R-ADM-02, merge: new §8.31 — a PlatformAdmin merges a duplicate product into its target; once, never into itself, a merged target means its target; logged with user and time | S8-22b; decision 5 (a) |
| v2.102-2 | §8.14, §8.15, §8.16, §8.28, §8.30: a merged product is listed nowhere, its visible entries are its target's in every count, filter and list, and its address answers the target with the target's id (changes v2.77-4 „otherwise its address answers 404“ for a merged product); S41 and S51 replace the address | S8-22b; decision 4 (a) |

#### Changes in v2.101 (2026-12-10)

Recorded in this file like v2.1 – v2.100. Source: sprint 08 task S8-22, part a (`docs/sprints/sprint_08/S8-22a_s81_requests.md`; owner decisions O-S8-5 (a) and S8-22 2 (a), 3 (a), 6 (a), 7 (a) of 2026-12-10; ARCHITECTURE C233; TESTING V626 – V632). The first part of S8-22: the product requests on the server. No acceptance criterion changes; the merge of duplicates (`MergedIntoId`) follows with S8-22b, the screen S81 with S8-23.

| # | Change | Source |
|---|---|---|
| v2.101-1 | R-ADM-02 as built on the server, requests: new §8.29 — the list of open requests with the resolver's matches, accept (always a new product) and reject (reason required, at most 1 000 characters), for `PlatformAdmin` only; „every action is logged with user and timestamp“ is a stored, append-only administration log (O-S8-5 (a)); role changes stay in the application log (TD-43) | S8-22a; O-S8-5 (a), decisions 3 (a), 6 (a) |
| v2.101-2 | R-CTR-04: the two e-mails are sent — `email.productRequest.accepted.*` with the link to S51 for the new product, `email.productRequest.rejected.*` with the reason. The decision stands when the e-mail cannot be sent; the answer says so (`requesterNotified`) | S8-22a; decision 6 (a) |
| v2.101-3 | New §8.30: the identity of a stored product for the signed-in user. S51 reads it instead of the header of the product page (§8.15), which does not exist for a product without a visible entry — the state of a product right after its request was accepted | S8-22a; decision 2 (a) |

#### Changes in v2.100 (2026-12-10)

Recorded in this file like v2.1 – v2.99. Source: sprint 08 task S8-19 (`docs/sprints/sprint_08/S8-19_s55_steps_1_3.md`; owner decisions S8-19 1 (a) – 7 (a) of 2026-12-10; TESTING V620 – V625; UX copy v61 U237 – U240). No acceptance criterion changes; the rows record how R-VEN-01 – R-VEN-04 are met on the client. Steps 4 and 5 (R-VEN-05 – R-VEN-07) follow with S8-20.

| # | Change | Source |
|---|---|---|
| v2.100-1 | R-VEN-01 as built on the client: S55 at `/beitragen/pruefergebnis`, signed in only, no organisation needed; the five-step stepper (below 600 px the line `vendor.stepIndicator`), a step change focuses the step heading and fills `pageTitle.vendor.step`. Without a vendor or auditor profile the page shows `vendor.noProfile` and the shared profile chooser for these two kinds first; the created profile is kept for step 5. Steps 4 and 5 are a placeholder until S8-20 (step 4 shows its heading and intro and only „Zurück“) | S8-19; decisions 1 (a), 3 (a) |
| v2.100-2 | R-VEN-02 as built on the client: the matches of §8.22 below the name from three characters (after a pause in typing, and on „Weiter“ when typing has not paused), „Keines davon“ last, a choice required while matches exist; a chosen product of the directory shows its stored vendor and website read only, as §8.26 keeps them; vendor required and website optional for a new product. Several use cases as chips: their exclusions are read once per use case and an app type is excluded when one of them excludes it, as the publication refuses it then (§8.26); an app type a newly chosen use case excludes is unticked and shows its reason. „Abbrechen“ leads to S53 | S8-19; decision 7 (a) |
| v2.100-3 | R-VEN-03 as built on the client: „Ja“/„Nein“ only (no „Nicht bekannt“, SIG-03), with „Ja“ at least one card, always kept; each card as in S34a without the private note — who tested and the date required, the date not after today, each procedure once; leaving „Ja“ with typed evidences asks first | S8-19 |
| v2.100-4 | R-VEN-04 as built on the client: the product parts as in S10 step 3 (Basisfunktionalität always), with the exclusions of the stated app types and use cases; K6 per requirement criterion of `GET /catalog/criteria` for the app types and parts (§8.2, the scope the publication checks). „Ohne Kriterien weiter“, or no assessed criterion, sends neither `scope` nor `assessments`; with an assessment the product parts always contain Basisfunktionalität, so the 422 of §8.26 does not arise from the client | S8-19; decision 5 (a) |
| v2.100-5 | The draft of steps 1 – 3 lives in the page's memory only, never in browser storage (R-SET-02); a reload starts empty | S8-19 |
| v2.100-6 | Current-versions line: TESTING v158, UX copy v61, Handoff 1.64, Figma mapping 1.45 | S8-19 |

#### Changes in v2.99 (2026-12-09)

Recorded in this file like v2.1 – v2.98. Source: sprint 08 task S8-16, part b (`docs/sprints/sprint_08/S8-16b_s52_j3.md`; owner decisions S8-16 3 (a), 6 (a), 7 (a) of 2026-12-09; TESTING V614 – V619). No acceptance criterion changes; the rows record how R-CTR-04 is met on the client and that journey J3 runs.

| # | Change | Source |
|---|---|---|
| v2.99-1 | R-CTR-04 as built on the client: S52 at `/beitragen/produkt-vorschlagen`, signed in only (as S51), reached from the empty state of S40 („Produkt vorschlagen“) only. Name and vendor required, the website optional, all checked on submit as the server does (§8.24, §7.2); `contribute.productRequest.sent` with the server's `reviewWorkingDays` takes the place of the form. Antiforgery shows in the error summary (as S50); the rate limit keeps the general `errors.rateLimit`. The e-mails on acceptance or rejection come with S81 (S8-22) | S8-16b; decisions 3 (a), 6 (a), 7 (a) |
| v2.99-2 | R-CTR-02 – R-CTR-06: journey J3 runs complete with the keyboard — signed out from S40 to S41, the sign-in on the way to S51, the report on S41 without test status and counts, the withdrawal under „Meine Beiträge“ that removes its text and assistive technology (TESTING V614). The thanks of S51 is announced after S41's page title | S8-16b |

#### Changes in v2.98 (2026-12-09)

Recorded in this file like v2.1 – v2.97. Source: sprint 08 task S8-18, part b (`docs/sprints/sprint_08/S8-18b_s53_my_contributions.md`; owner decisions S8-18 D1 (a) – D3 (a) and S8-18b 1 (a) – 4 (a) of 2026-12-09; TESTING V611 – V613; UX copy v60 U234 – U236). The client part of R-CTR-05: S53 „Beitragen – Meine Beiträge“.

| # | Change | Source |
|---|---|---|
| v2.98-1 | R-CTR-05 as built in the client: S53 at `/beitragen`, signed in, also without an organisation, reads §8.28 and shows one `pa-contribution-item` per contribution (Handoff §4.10): title, status as text, meta line, „Eintrag ansehen“ — S42 for an entry from a project and a test result, S41 for an experience report, which has no detail page (§8.16) — and „Veröffentlichung zurückziehen“, both only while the entry is visible; a withdrawn item stays with its status and day. A restricted item offers neither, as the Handoff says; nothing sets that state before step 7. „Neues Prüfergebnis veröffentlichen“ and `contribute.mine.vendorCta` come with S55 (S8-19, S8-20). Below the list the link „Neues Beitragsprofil anlegen“ to S50 | S8-18 D3 (a); S8-18b 3 (a) |
| v2.98-2 | R-SHL-02: „Beitragen“ is in the main navigation after „Produkte“ in every header state, also Anonymous, as Handoff §3.1 and the Figma header show; an anonymous visitor signs in first (`authGuard`) and then sees S53. Current on S53 and S50. The task text had named signed-in users only | S8-18 D1 (a) |
| v2.98-3 | R-CTR-06: S36 opened from S53 shows `contribute.mine.withdraw.reportNote` for an experience report, the new `contribute.mine.withdraw.testResultNote` for a test result (a test result has no project for `publish.withdraw.body` to name) and `publish.withdraw.body` for an entry from a project. After the withdrawal the list is read again, the focus moves to the item's status line and `publish.withdraw.done` is announced | S8-18 D2 (a); S8-18b 1 (a) |
| v2.98-4 | R-CTR-01: S50 opened without a return address returns to S53 after the profile is created (before: the directory S40, until S53 existed) | S8-18b (plan) |
| v2.98-5 | Current-versions line: TESTING v155, UX copy v60, Handoff 1.61, Figma mapping 1.43 | S8-18b |

#### Changes in v2.97 (2026-12-09)

Recorded in this file like v2.1 – v2.96. Source: sprint 08 task S8-16, part a (`docs/sprints/sprint_08/S8-16a_s51.md`; owner decisions S8-16 1 (a) – 8 (a) of 2026-12-09; TESTING V606 – V610; UX copy v59 U228 – U233). No acceptance criterion changes; the rows record how R-CTR-02 and R-CTR-03 are met on the client. S52 (R-CTR-04 in the UI) and journey J3 follow in S8-16b.

| # | Change | Source |
|---|---|---|
| v2.97-1 | R-CTR-02 as built on the client: S51 at `/produkte/:id/erfahrungsbericht` is for signed-in users only — „Erfahrungsbericht schreiben“ (last in „Unabhängige Angaben“ on S41) leads a signed-out user to the sign-in first and back; a form already started survives an ended session, because the sign-in opens over the page (R-AUTH-03). The profile choice of R-CTR-01 with `publish.step3.hint`; without a profile `contribute.report.noProfile`. The consent is sent with the version of the text the client shows (`2026-1`). Validation on submit (§7.1); `consent-required` and the server's field errors at their fields; the rate limit, antiforgery and `request-conflict` in an error notice with `contribute.report.error.title`. After the send S41 shows `contribute.report.success` until it is left. No character counter for the narrative: §7.2 names one from 4 500, but no text exists for it (as for the display name, S8-12 P2) | S8-16a; decisions 1 (a), 4 (a), 6 (a), 8 (a) |
| v2.97-2 | R-CTR-03 as built on the client: the list opens from „Zusätzlich einzelne Kriterien einschätzen“ and reads §8.25 then and again when the stated app types change; an assessment keeps its level while the criterion still allows it and is dropped when the criterion is no longer offered. Groups by product part, the criteria of no part first under `contribute.report.assessment.generalPart`; the search covers number, title and plain-language title | S8-16a; decision 5 (a) |
| v2.97-3 | §8.6: the client entry of `consent-required` (`contribute.report.consent.error`) is built | S8-16a |

#### Changes in v2.96 (2026-12-09)

Recorded in this file like v2.1 – v2.95. Source: sprint 08 task S8-18, part a (`docs/sprints/sprint_08/S8-18_s53_my_contributions.md`; owner decisions S8-18 D1 (a) – D4 (a) of 2026-12-09 and O-S8-10; ARCHITECTURE C231; TESTING V602 – V605). The server part of R-CTR-05: the list „Meine Beiträge“. S53 itself follows in S8-18b. No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.96-1 | R-CTR-05 as built on the server: the contract of the list „Meine Beiträge“ (new §8.28) — every entry published under one of the account's own profiles, of every kind and every state, the newest publication first, with the date and number of the version the directory shows, the status and the date of a withdrawal; never another account's item, never an id of a profile or an account, never cached | S8-18a |
| v2.96-2 | R-CTR-05 „entries published from projects under the user's profiles“ made exact: an entry is listed when it was published under one of the account's profiles; an entry of a project that the account may withdraw as an Editor or Owner without its profile (§8.21) is not its contribution and is not listed | S8-18a |
| v2.96-3 | §8.21 names §8.28 as the endpoint of the list | S8-18a |
| v2.96-4 | Current-versions line: ARCHITECTURE v143, TESTING v154 | S8-18a |
#### Changes in v2.95 (2026-12-10)

Recorded in this file like v2.1 – v2.94. Source: sprint 08 task S8-17, part b (`docs/sprints/sprint_08/S8-17b_flow_e_preview.md`; owner decision S8-17 6 (a) of 2026-12-09; ARCHITECTURE C230; TESTING V598 – V601). The second part of S8-17; the screens follow in S8-19 and S8-20.

| # | Change | Source |
|---|---|---|
| v2.95-1 | R-VEN-06 as built on the server: the preview of a vendor publication (new §8.27) — the entry card of the product page for a statement that is not stored, for a new entry and for the update mode | S8-17b |
| v2.95-2 | The preview's body is the publication's without `consent` and `clientRequestId`; it has no rate limit of its own; a product or an entry that does not exist yet has an id of zeros | Owner decision S8-17 6 (a) |
| v2.95-3 | The preview needs a confirmed address and a vendor or auditor profile like the publication, and is refused where the publication would be — except for a busy entry, which only the publication can meet | S8-17b |
| v2.95-4 | Current-versions line: ARCHITECTURE v142, TESTING v153 | S8-17b |

#### Changes in v2.94 (2026-12-09)

Recorded in this file like v2.1 – v2.93. Source: sprint 08 task S8-17, part a (`docs/sprints/sprint_08/S8-17_flow_e_server.md`; owner decisions S8-17 1 (a) – 6 (a) and the split of 2026-12-09; ARCHITECTURE C229; TESTING V586 – V597). The preview of R-VEN-06 follows in S8-17b, the screens in S8-19 and S8-20.

| # | Change | Source |
|---|---|---|
| v2.94-1 | R-VEN-01 – R-VEN-05 and R-VEN-07 as built on the server: the contract of the vendor publication and its republication (new §8.26) | S8-17a |
| v2.94-2 | **The product of a vendor publication** is `productIdentity: { softwareProductId }` — a product of the directory, which keeps its stored vendor and website — or `{ name, vendor, website }` — a new one, vendor required, website optional —, never both; a republication does not read it | Owner decision S8-17 1 (a) |
| v2.94-3 | §8.6: new problem type `profile-kind` (403: the caller's profile is neither a vendor's nor an auditor's, PUB-08). No UX key: S55 offers only such profiles and leads to the profile creation first | Owner decision S8-17 2 (a) |
| v2.94-4 | R-VEN-05 ⚖️: the confirmation of step 4 is required (`consent.confirmed: true`) and not stored — a consent record exists only with it; the date of the consent is a day, stored as the start of that day in 🔧 `App:TimeZone`, and not in the future; a missing or incomplete consent answers 400 `validation` with one field error per field, not the 422 of an experience report | Owner decisions S8-17 3 (a), 4 (a) |
| v2.94-5 | R-VEN-04: product parts without any assessment are refused (400 at `scope`); only an assessment creates rows, so an entry without one always shows `signals.fulfillment.none`. Assessments without product parts answer 422 `validation` with a field error at `scope.productPartIds` (PUB-14) | Owner decision S8-17 5 (a) |
| v2.94-6 | R-VEN-03: an evidence needs who tested and the date, as in the Workspace (R-CAN-05); the tested version and the link are optional | S8-17a |
| v2.94-7 | §7.3: the vendor publication has its own limit of 20 per hour per user, for the publication and the republication together | S8-17a |
| v2.94-8 | Current-versions line: ARCHITECTURE v141, TESTING v152 | S8-17a |

#### Changes in v2.93 (2026-12-09)

Recorded in this file like v2.1 – v2.92. Source: sprint 08 task S8-15, part a (`docs/sprints/sprint_08/S8-15a_s34_card_s36.md`; owner decisions S8-15 D1 (a) – D6 (a) of 2026-12-08; TESTING V574 – V580; UX copy v58 U222 – U227). No acceptance criterion changes; the rows record how R-CAN-04, R-CAN-09, R-PUB-05 and R-PUB-07 – R-PUB-09 are met on the client. J2 complete follows in S8-15b.

| # | Change | Source |
|---|---|---|
| v2.93-1 | R-CAN-04 as built: for a candidate with an entry the card „Veröffentlichung“ shows `candidate.published.status` with the day of the version the directory shows (`publishedAt`, in the server's time zone) and `candidate.published.profile` with the profile's name (new key, UX copy U222) instead of `candidate.overview.publication.none` and `.explain`. The profile is not named when it is gone. „Im Produktverzeichnis“ of „Produktangaben“ is left out while the candidate has an entry; the row with the linked product comes with S8-21 (D5 (a)) | S8-15a; D1 (a), D5 (a) |
| v2.93-2 | R-PUB-07 as built: „Eintrag aktualisieren“ takes the place of „Im Produktverzeichnis veröffentlichen“ in the title row of S34 (on all three tabs; Figma `2097:2627`) for the user of the entry's profile as Editor or Owner of a project that is not archived. Another Editor or Owner of such a project reads `candidate.published.otherProfile` on the card instead. „Veröffentlichung zurückziehen“ is on the card for every Editor and Owner of the organisation — also of an archived project, since a withdrawal changes nothing in it — and for the profile's user whatever the role (§8.21) | S8-15a |
| v2.93-3 | R-PUB-09 as built: `candidate.published.changed` is shown only together with „Eintrag aktualisieren“, as its hint under the button and in its `aria-describedby`; the other members do not see it (D4 (a), UX copy U223). Leaving S34b reads the published state again, so the hint follows an assessment | S8-15a; D4 (a) |
| v2.93-4 | R-PUB-05 as built, „on update the profile is fixed“: S35 for a candidate with an entry (update mode) says „Eintrag aktualisieren“ in H1, page title, button and success page (UX copy U224, U225), skips step 1, and shows in step 3 `publish.step3.fixed` with the entry's profile instead of the chooser (U226); the request sends that profile. For an entry of another user's profile (S35 reached by its address) step 3 shows `publish.error.profileMismatch` and the form cannot be sent | S8-15a; D2 (a) |
| v2.93-5 | R-PUB-08 as built: S36 sends `DELETE /api/v1/directory/entries/{id}` itself and stays open meanwhile; a failure shows `publish.withdraw.error.title` (U227) with `publish.error.busy` for `conflict`, `errors.antiforgery`, or `errors.server.body`. After the withdrawal S34 shows the candidate unpublished at once, the card's heading takes the focus and `publish.withdraw.done` is announced. S36 is one component for S34 and S53 | S8-15a; D3 (a) |
| v2.93-6 | R-CAN-09, UI: removing a candidate with an entry adds `candidate.remove.publishedNote` with the profile's name to the confirmation (the note of v2.67-2 from step 6 on) | S8-15a |
| v2.93-7 | Current-versions line: TESTING v150, UX copy v58, Handoff 1.60 | S8-15a |

#### Changes in v2.92 (2026-12-09)

Recorded in this file like v2.1 – v2.91. Source: sprint 08 task S8-13b (`docs/sprints/sprint_08/S8-13b_product_request.md`; owner decisions S8-13 2 (a), 4 (a), 5 (a) of 2026-12-08 and S8-13b 1 (a), 2 (a) of 2026-12-09; ARCHITECTURE C228; TESTING V567 – V573). The second part of S8-13.

| # | Change | Source |
|---|---|---|
| v2.92-1 | R-CTR-04 as built on the server: the contract of the product request (new §8.24) — name, vendor, optional website; a confirmed address; stored with the account that asked; the answer carries the 🔧 working days of `contribute.productRequest.sent` | S8-13b; decisions 2 (a), 5 (a) |
| v2.92-2 | **The requester of a product request is the account, not a contributor profile.** S52 has no profile field; the request is never public and names no profile | Owner decision S8-13 2 (a) |
| v2.92-3 | The same proposal sent twice is stored twice; the rate limit bounds it | Owner decision S8-13b 2 (a) |
| v2.92-4 | R-CTR-03 gets its source on the server: the criteria a report may assess (new §8.25), for every signed-in user, never cached, without a rate limit of its own | S8-13b; decisions 4 (a), S8-13b 1 (a) |
| v2.92-5 | Current-versions line: ARCHITECTURE v140, TESTING v149 | S8-13b |

#### Changes in v2.91 (2026-12-08)

Recorded in this file like v2.1 – v2.90. Source: sprint 08 task S8-13a (`docs/sprints/sprint_08/S8-13_flow_d_server.md`; owner decisions O-S8-10 and S8-13 1, 3 – 6 of 2026-12-08; ARCHITECTURE C227; TESTING V558 – V566). The first part of S8-13: the experience report on the server. The product request (R-CTR-04, S52) and the read of the criteria a report may assess follow with S8-13b.

| # | Change | Source |
|---|---|---|
| v2.91-1 | R-CTR-02, R-CTR-03 and the first half of R-CTR-04 as built on the server: the contract of the experience report (new §8.23) — who may publish, the body, the order of the answers, what is stored | S8-13a |
| v2.91-2 | **A report is never updated** (R-CTR-05): it is withdrawn and written anew, earlier versions are shown nowhere, every request publishes a new entry, and the same profile may report on the same product again | Owner decisions O-S8-10 and S8-13 1 (a) |
| v2.91-3 | R-CTR-02 „consent-text version sent“ is made exact: the consent is stored only with the version of the consent text shown now (🔧 `Directory:Contribution:ConsentTextVersion`, `2026-1`); another version answers 400 at `consent.textVersion` ⚖️ | Owner decision S8-13 3 (a) |
| v2.91-4 | §8.6: new problem type `consent-required` (422 with a field error at `consent`, PRV-09), shown with `contribute.report.consent.error` | S8-13a; plan accepted by the owner |
| v2.91-5 | §7.3 „Experience report“ as built: two windows per signed-in user — 5 per hour on every request, 20 per day on the requests whose body is in order | S8-13a |
| v2.91-6 | Current-versions line: ARCHITECTURE v139, TESTING v148 | S8-13a |

#### Changes in v2.90 (2026-12-08)

Recorded in this file like v2.1 – v2.89. Source: sprint 08 task S8-14b (`docs/sprints/sprint_08/S8-14b_s35_publish.md`; owner decisions S8-14a 3 and 4 of 2026-12-08; TESTING V551 – V557; UX copy v57 U215 – U221). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.90-1 | R-PUB-01 – R-PUB-06 as built on the client (S35): the entry point on S34 is a link to S35, shown to Editor and Owner of a project that is not archived while the candidate has no entry (S8-15 adds „Eintrag aktualisieren“). R-PUB-02: when the test status is „Nicht bekannt“ and the list is missing, both notices show, the test status first. R-PUB-03: „skipped“ means step 1 shows as done and the stepper opens at step 2; the matches are asked only for a name of at least 3 characters after trimming (§8.22). R-PUB-04: the form is kept in memory while S34b is open; `publish.backToPublish` returns to it, a visit without it starts a new form with a new `clientRequestId` | S8-14b; owner decision S8-14a 4 |
| v2.90-2 | Current-versions line: TESTING v147, UX copy v57, Handoff 1.59 | S8-14b |

#### Changes in v2.89 (2026-12-08)

Recorded in this file like v2.1 – v2.88. Source: sprint 08 task S8-14a (`docs/sprints/sprint_08/S8-14a_identity_matches.md`; owner decisions S8-14a 1, 2 of 2026-12-08; `ARCHITECTURE` C226; TESTING V547 – V550).

| # | Change | Source |
|---|---|---|
| v2.89-1 | R-PUB-03 and the hint of R-CAN-02 get their source on the server: the identity matches as built (new §8.22) — every signed-in user, the name 3 – 200 characters after trimming, the vendor at most 200, the resolver's products in its order with id, name, vendor and website; §7.3 gains „Identity matches“, 30 per minute per user 🔧. The endpoint moves from S8-21 to S8-14a | S8-14a; owner decisions 1, 2 |
| v2.89-2 | Current-versions line: ARCHITECTURE v138, TESTING v146 | S8-14a |

#### Changes in v2.88 (2026-12-08)

Recorded in this file like v2.1 – v2.87. Source: sprint 08 task S8-05 (`docs/sprints/sprint_08/S8-05_other_user_marker.md`; issues #484, #487, TECH_DEBT TD-66; owner decision O-S8-2 of 2026-12-08; `ARCHITECTURE` C225; TESTING V544 – V546; UX copy v56 U213, U214).

| # | Change | Source |
|---|---|---|
| v2.88-1 | §8.8 „Session limits as built“: every answer that carries the expiry headers also carries **`X-Session-Marker`**, an opaque random value of its session; a tab that sees another one asks the probe, and for another user the previous user's page ends with the notice `shell.session.otherAccount` (R-AUTH-07: the notice only when the other account signed in in another tab). R-SHL-03: a switch outside S21 announces `shell.org.switched`. No acceptance criterion changes | S8-05; owner decision O-S8-2 (2026-12-08); ARCHITECTURE C225; TESTING V544 – V546; UX copy v56 U213, U214 |
| v2.88-2 | Current-versions line: ARCHITECTURE v137, TESTING v145, UX copy v56, Handoff 1.58 | S8-05 |

#### Changes in v2.87 (2026-12-08)

Recorded in this file like v2.1 – v2.86 (the rows v2.85-1 – v2.86-1 stand in the table of v2.84 below). Source: sprint 08 task S8-11 (`docs/sprints/sprint_08/S8-11_withdrawal_server.md`; issue #516; owner decisions O-S8-4 and S8-11 2 (a), 3 (a) of 2026-12-08; `ARCHITECTURE` C224; TESTING V536 – V543).

| # | Change | Source |
|---|---|---|
| v2.87-1 | R-PUB-08 (server) and R-CTR-06 as built: the contract of the withdrawal (new §8.21) — one endpoint for entries of every kind, who may withdraw, the answers, what stays and what the withdrawal of an experience report removes | S8-11 |
| v2.87-2 | §8.15, §8.16: the product page, its entries and the entry detail are cached for 🔧 five minutes (`Directory:Entries:CacheAge`) instead of an hour; the search (§8.14) keeps its hour | O-S8-4; TD-106, #516 |
| v2.87-3 | R-CTR-06: the 🔧 timing of the purge is „immediately“, in the transaction of the withdrawal, and the only timing built; a later one has no setting and would be built when the legal review asks for it ⚖️ | S8-11 decision 3 (a) |
| v2.87-4 | Current-versions line: ARCHITECTURE v136, TESTING v144; the status line names v2.85 – v2.87, which it had not followed | S8-11 |

#### Changes in v2.84 (2026-12-07)

Recorded in this file like v2.1 – v2.83; SPEC_v3 stays the P1 version. Source: sprint 08 task S8-12 (`docs/sprints/sprint_08/S8-12_contributor_profiles_s50.md`; owner decisions S8-12 2 (a) – 7 (a) of 2026-12-07; `ARCHITECTURE` C219; TESTING V508 – V513; UX copy v55 U208 – U212).

| # | Change | Source |
|---|---|---|
| v2.86-1 | R-PUB-07, R-PUB-09 and R-CAN-09 on the server as built: the published state of a candidate on the candidate and project answers (new §8.20) — since when, under which profile name, whether the profile is the caller's own, and whether something the entry says changed since. „Any published field“ of R-PUB-09 is made exact: name, vendor, test status, the evidences' public fields, an assessment; a change that is taken back still counts, a change of the project's list does not. A removed candidate's entry stays and forgets the candidate | S8-10b |
| v2.85-1 | R-PUB-01 – R-PUB-07 on the server as built: the contract of the publication endpoint (new §8.19) — the product choice, the answers of the blocked states, the replay of a `clientRequestId`, 409 `conflict` while another request changes the entry. The profile of a publication must be one of the caller's; no profile kind is excluded in Flow B. R-PUB-09 and the published state on the candidate views follow in S8-10b | S8-10a; owner decisions 1 (a), 3 (a) |
| v2.85-2 | §8.6: new problem type `request-conflict` (409, a `clientRequestId` used for another request); no text of its own | S8-10a; owner decision 2 (a) |
| v2.84-1 | R-CTR-01 as built: the contract of the profile endpoints (new §8.18), S50 at `/beitragen/profil` and as a dialog, the shared profile chooser of R-PUB-05, R-CTR-02 and R-VEN-01. „Unique case-insensitively“ is made exact: two display names are the same when they differ only in case, in white space (at the ends, or runs inside) or in Unicode composition; the 60 characters are counted on the normal form. Name and kind cannot be changed after creation | S8-12; owner decision 5 (a) |
| v2.84-2 | §8.6: new problem type `display-name-taken` (409) → `contribute.profile.name.taken` | S8-12; owner decision 2 (a) |
| v2.84-3 | §7.2: the counter hint „from 50“ of the display name is not built — the UX copy has no text for a counter (protocol S8-12 P2) | S8-12; owner decision 6 (a) |
| v2.84-4 | Current-versions line: ARCHITECTURE v131, TESTING v138, UX copy v55 (which holds the three new keys of S50), Handoff 1.56 | S8-12 |

#### Changes in v2.83 (2026-12-04)

Recorded in this file like v2.1 – v2.82; SPEC_v3 stays the P1 version. Source: sprint 08 task S8-07 (`docs/sprints/sprint_08/S8-07_client_time_zone.md`; `ARCHITECTURE` C218; TESTING V507; `TECH_DEBT` TD-108). No owner decision; no UI string, limit or rate limit changes.

| # | Change | Source |
|---|---|---|
| v2.83-1 | New §8.17 „Application settings“: `GET /api/v1/settings` answers the 🔧 `App:TimeZone` to every client, public and cacheable; the client shows the day of every date-time of the server in that zone — S40 – S42, the signal components, S14, S15 and S30 —, so a reader in another zone sees the day the server counts | S8-07, TD-108 |
| v2.83-2 | R-ENT-07: the date beside the staleness note is the day in the application's time zone, the one the age is measured from (v2.77-3) | S8-07 |
| v2.83-3 | Current-versions line: ARCHITECTURE v130, TESTING v137 | S8-07 |

#### Changes in v2.82 (2026-12-04)

Recorded in this file like v2.1 – v2.81; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-04 (`docs/sprints/sprint_07/S7-04_documentation_session.md`; `ARCHITECTURE` C217; TESTING V506). Documents only; no requirement, acceptance criterion or limit changes. §13 was checked against `ARCHITECTURE` §16.5 and the protocols of sprints 06 and 07: no question was decided since v2.81, O-33 is recorded.

| # | Change | Source |
|---|---|---|
| v2.82-1 | §9.2: the queries are in `TECHNICAL.md` §8, and the invariant OPS-05 runs them against the current schema | S7-04, `TECH_DEBT` TD-100 (S6-30 open point 5) |
| v2.82-2 | Current-versions line: ARCHITECTURE v129, TESTING v136, Handoff 1.55, mapping 1.42; the codebase state is `docs/codebase/` (one file per area, owner decision O-S7-12) | S7-04 |

#### Changes in v2.81 (2026-12-04)

Recorded in this file like v2.1 – v2.80; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-29 (`docs/sprints/sprint_07/S7-29_entry_detail_s42.md`; owner decisions S7-29 D1 (a) – D4 (a) of 2026-12-04; `ARCHITECTURE` C216; UX copy v54 U204 – U207; TESTING V500 – V505). The entry detail S42 is built.

| # | Change | Source |
|---|---|---|
| v2.81-1 | R-ENT-09: S42 compares with the list chosen in S41's compare select while the user is signed in with its organisation — remembered in memory for the tab, never in the address; a direct link, a reload or another organisation shows the public view. The table then names the list (`signals.fulfillment.title.config`, U204) | S7-29, D1 (a), D2 (a) |
| v2.81-2 | R-ENT-09: the filter „Anzeigen“ offers every level of the scale and „Nicht eingeschätzt“, with a list also „Damals nicht im Katalog“; with no row left it shows `criteria.list.emptyFilter` and announces the count (U205). `?fassung=` that is not a whole number from 1 shows „Seite nicht gefunden“; each other version that is not the current one has its link `directory.entry.previousVersion`, the current one is the notice's link (U206) | S7-29, D3 (a) |
| v2.81-3 | R-ENT-02: the card on S41 links to S42 with „Eintrag ansehen“ and K1's „Einschätzung je Kriterium anzeigen“ (to the table), both described by the card's publisher and date (U207); this completes v2.79-3 for S42 | S7-29, D4 (a) |

#### Changes in v2.80 (2026-12-04)

Recorded in this file like v2.1 – v2.79; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-28b (`docs/sprints/sprint_07/S7-28b_product_page.md`; owner decisions S7-28 2 (a)(i), 3 (a) of 2026-12-04; `ARCHITECTURE` C215; UX copy v53 U201 – U203; TESTING V494 – V499). The product page S41 is built.

| # | Change | Source |
|---|---|---|
| v2.80-1 | R-ENT-04: „active projects“ are the projects „Laufend“; their copies follow the organisation's saved lists, each group by name. The project list `GET /organizations/{orgId}/projects` answers `criteriaListId` per project (its copy, `null` without one), so the select needs two reads, not one per project. A failed comparison keeps the previous choice and its entries | S7-28, 2 (a)(i) |
| v2.80-2 | R-ENT-05: S41 sorts by „Zuletzt veröffentlicht“ (default) and „Name“ of the publisher only, inside each section and the reports; „Anzahl der Einträge“ is S40's alone (U201) | S7-28, 3 (a) |
| v2.80-3 | R-ENT-10: when the browser refuses the clipboard, S41 shows `criteria.share.copyFailed` with the address to copy by hand (U202) | S7-28b |

#### Changes in v2.79 (2026-12-04)

Recorded in this file like v2.1 – v2.78; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-28a (`docs/sprints/sprint_07/S7-28a_signal_components.md`; owner decisions S7-28 1 (a), 4 (a), 5 (a), 6 (a) and S7-28a (a) of 2026-12-04; UX copy v52 U197 – U200; TESTING V488 – V493). The components of S41 are built; the page follows with S7-28b.

| # | Change | Source |
|---|---|---|
| v2.79-1 | R-ENT-02: until `ConformanceReport` exists (O-33) K2 and the column „Nachweise“ of the entry row say `signals.documentation.report.no` „Kein Konformitätsbericht angegeben“; K1's eighth row is the term „Damals nicht im Katalog“ with the count, like the other seven (U197, U199) | S7-28, 5 (a); S7-28a (a) |
| v2.79-2 | R-ENT-06: the report card names the assistive technology („Genutzte Hilfsmittel: …“) and the software version used („genutzte Version …“) when the report states them (U198); the assessed criteria are a `<dl>` behind the disclosure | S7-28, 4 (a) |
| v2.79-3 | R-ENT-02, R-ENT-09: „Eintrag ansehen“ and „Einschätzung je Kriterium anzeigen“ appear with S42 (S7-29), „Erfahrungsbericht schreiben“ with S51 (sprint 08) — not before (U200) | S7-28, 6 (a) |

#### Changes in v2.78 (2026-12-03)

Recorded in this file like v2.1 – v2.77; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-27b (`docs/sprints/sprint_07/S7-27b_entry_detail_comparison.md`; owner decisions S7-27b 1 (a), 2 (a), 3 (a) of 2026-12-03; `ARCHITECTURE` C214; TESTING V482 – V487). R-ENT-04 and R-ENT-09 get their server part; the screens follow with S7-28 and S7-29.

| # | Change | Source |
|---|---|---|
| v2.78-1 | §8.16 (new): the contract of the entry detail `GET /api/v1/directory/entries/{id}` and of the comparison with a criteria list (`configurationId`) on it and on the entries of a product | S7-27b |
| v2.78-2 | §8.15: an entry also carries `procedureAnswers` and the answer `comparison`, both `null` in the public variant | S7-27b |
| v2.78-3 | R-ENT-04: compared are the **included requirement criteria** of the list; every member of the list's organisation may compare (Reader too), with any list of the organisation; another organisation's list answers 404. The list is named beside the entries (`comparison`), the counts stay the eight | S7-27b, decision 1 (a) |
| v2.78-4 | R-ENT-09: the entry detail exists for test-result entries; an experience report has none (404). An earlier version (`version`) can be compared like the current one; `versions[]` lists all with their dates | S7-27b, decisions 2 (a), 3 (a) |

#### Changes in v2.77 (2026-12-03)

Recorded in this file like v2.1 – v2.76; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-27a (`docs/sprints/sprint_07/S7-27a_read_projections.md`; owner decisions S7-27 1 (a) – 6 (a) of 2026-12-03; `ARCHITECTURE` C212; TESTING V471 – V478). R-ENT-01 – R-ENT-03 and R-ENT-06 – R-ENT-08 get their server part in the public variant; the comparison (R-ENT-04) and the entry detail (R-ENT-09) follow with S7-27b, the screens with S7-28 and S7-29.

| # | Change | Source |
|---|---|---|
| v2.77-1 | §8.15 (new): the contract of the product page as built — `GET /api/v1/directory/products/{id}` and `…/{id}/entries` in the public variant | S7-27a |
| v2.77-2 | R-ENT-02: K2 shows the test evidences only; the conformance report part of „Nachweise“ follows with `ConformanceReport` (P1). O-33 in §13 covers it | S7-27a, decision 2 (a) |
| v2.77-3 | R-ENT-07: the API sends the age in full months and whether the threshold is passed (`ageInMonths`, `isStale`), in days of the application's time zone; on the day of the threshold an entry is not yet stale. The threshold is the 🔧 setting `Directory:Entries:StaleAfterMonths` | S7-27a, decision 4 (a) |
| v2.77-4 | R-ENT-01, R-ENT-10: a product has a page while it is not merged and has at least one visible entry; otherwise its address answers 404, also a link shared earlier | S7-27a, decision 5 (a) |
| v2.77-5 | R-ENT-04: a request with `configurationId` is never the public, cached answer — anonymous it is 401 | S7-27a, decision 6 (a) |

#### Changes in v2.76 (2026-12-03)

Recorded in this file like v2.1 – v2.75; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-25 (`docs/sprints/sprint_07/S7-25_directory_search_server.md`; owner decisions S7-25 1 (a) – 6 (a), 4 (b) of 2026-12-03; `ARCHITECTURE` C210; TESTING V462 – V467). R-DIR-01 – R-DIR-06 get their server part; their client part follows with S40 (S7-26).

| # | Change | Source |
|---|---|---|
| v2.76-1 | §8.14 (new): the contract of the directory search `GET /api/v1/directory/products` as built — parameters, the answer with its facts-only item, the 400 answers and the caching | S7-25 |
| v2.76-2 | R-DIR-02: „Mit Konformitätsbericht“ is not offered until `ConformanceReport` exists (P1, step 7); the search has no `hasReport` parameter and S40 leaves the checkbox out. New open question O-33 in §13 | S7-25, decision 2 (a) |
| v2.76-3 | R-DIR-02, R-DIR-04: one visible entry of a product must meet every filter that is set (several values of one filter are alternatives); the counts of a result cover every visible entry of the product; „Anzahl der Einträge“ counts experience reports too | S7-25, decision 6 (a) |

#### Changes in v2.75 (2026-12-03)

Recorded in this file like v2.1 – v2.74; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-19 (`docs/sprints/sprint_07/S7-19_dark_theme_release.md`; issue #240; owner decision O-S7-13 of 2026-12-03; TD-34; `ARCHITECTURE` C209; TESTING V459 – V461). No acceptance criterion changes its wording.

| # | Change | Source |
|---|---|---|
| v2.75-1 | §13 O-S5 decided, R-SET-03 released: the Dark mode of the Figma variables (the M3 library of the design file) counts as the Figma dark mode; no screen frame is drawn in dark. The review is the contrast table of every role of Handoff §1.2 in the task protocol, the focus ring and `outline-variant` (decorative only), axe in both appearances on every page of the reflow list and the owner's look at the app; the tester confirms it in the manual pass (A11Y-07). The dark value of every role of Handoff §1.2 is pinned with `mat.theme-overrides` like the light one (§7.5). With it the third acceptance criterion of R-SET-03 is met | S7-19, O-S7-13 |

#### Changes in v2.74 (2026-12-03)

Recorded in this file like v2.1 – v2.73; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-16 (`docs/sprints/sprint_07/S7-16_prepilot_polish.md`; owner decision O-S7-9 of 2026-12-03; TD-47, TD-69, TD-67; `ARCHITECTURE` C207; TESTING V448 – V451). No requirement changes its status; R-SET-04 stays open until H2.

| # | Change | Source |
|---|---|---|
| v2.74-1 | §8.3, §8.4: the date `<YYYY-MM-DD>` of the export file names and the generation date on the „Info“ sheet are the calendar day in 🔧 `App:TimeZone` (Europe/Berlin), no longer the UTC day: an export at 0:30 German time names that day. The same one setting gives the days of the share links (SD15, §8.10) and „today“ for the date of a test evidence (R-CAN-05); it replaces `ShareLinks:TimeZone` and `Workspace:TimeZone`, and the API does not start while one of them is still set (no fallback). With the default nothing changes for share links and evidences | S7-16, O-S7-9 |
| v2.74-2 | R-SET-04, §7.5: until the high-contrast design H2 is reviewed, a system that asks for more contrast (`prefers-contrast: more`) gets the standard theme of its appearance — the legacy, unreviewed high-contrast colours are gone (Handoff §1.1). „Hoher Kontrast“ on S60 and `contrast: "high"` stay refused until H2. Content links take the primary colour of the appearance (Handoff §1.2) | S7-16, O-S7-9 |

#### Changes in v2.73 (2026-12-03)

Recorded in this file like v2.1 – v2.72; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-20 (`docs/sprints/sprint_07/S7-20_criterion_splits.md`; issue #238; owner decisions O-S7-10 (a) and S7-20 3 (a) of 2026-12-03; `ARCHITECTURE` C204; TESTING V442 – V446). No acceptance criterion, status code, body or UX key changes.

| # | Change | Source |
|---|---|---|
| v2.73-1 | §8.10 `POST /configurations/{id}/copies` (R-LST-14, CAT-22): a criterion of the old list that a later release **split** continues in every part the new list holds, and its whole decision (included or excluded, level, weight, note) goes to each of them; it is in `notCarried` only when no criterion took it. Until now a release could not store a split | S7-20, O-S7-10 (a), 3 (a) |

#### Changes in v2.72 (2026-11-30)

Recorded in this file like v2.1 – v2.71; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-07 (`docs/sprints/sprint_07/S7-07_assign_replace_list.md`; issue #420; owner decision O-S7-3 of 2026-11-30; `ARCHITECTURE` C198; UX copy v49 U192, U193; TESTING V422 – V424). No acceptance criterion changes; R-PRJ-04 is now met in the UI.

| # | Change | Source |
|---|---|---|
| v2.72-1 | **R-PRJ-04, UI part — met** (closes v2.55-4 and v2.60-4): S32 offers Editor and Owner of a project that is not archived `projects.detail.noCriteria.cta` „Kriterienliste zuordnen“ below `projects.detail.noCriteria`, and `projects.detail.criteria.replace` „Kriterienliste ersetzen“ while `criteriaListLocked` is false — `projects.detail.criteriaLocked` stands in its place once a product is assessed. Both open one dialog with the S13 rules: the required select „Kriterienliste“ with the saved lists of the project's organisation by name (no project's copy, WSP-02), `projects.criteria.list.hint`; when replacing, the warning `projects.criteria.replace.warning` above the actions (confirmation in one step); without saved lists `projects.criteria.noLists`. `PUT /projects/{id}/criteria-configuration` with `If-Match`; success reads S32 again, focuses the H1 and announces `projects.criteria.assigned`; 409 `locked-criteria-list` and 409 `project-archived` close the dialog and S32, read again, shows and announces `projects.detail.criteriaLocked` or `projects.archived.note` instead of the action; 409 `conflict` opens S37; 403 `email-unconfirmed` the confirmation notice; any other failure `projects.criteria.error` | S7-07, O-S7-3 D1 (a) – D4 (a) |
| v2.72-2 | **O-28 decided — yes:** assigning or replacing a project's list moves the project's last change (`modifiedAt` of `GET /projects` and `GET /projects/{id}`, shown and sorted on S30, R-PRJ-01), as candidates and evidences do; a refused assignment does not. No status code, body or header changes | S7-07, O-S7-3 D5 (a) |

#### Changes in v2.71 (2026-11-26)

Recorded in this file like v2.1 – v2.70; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-08 (`docs/sprints/sprint_07/S7-08_workspace_correctness.md`; `TECH_DEBT_v6.md` TD-86, TD-87; owner decision O-S7-4 of 2026-11-26; `ARCHITECTURE` C197; `TESTING` V420, V421).

| # | Change | Source |
|---|---|---|
| v2.71-1 | R-PRJ-05 and the copy (replaces v2.54-5): **`PATCH /configurations/{id}/criteria/{criterionRevisionId}`** on the copy of an archived project answers 409 `project-archived` (§8.6; the client text is `projects.archived.note`) and changes nothing — after the role check, 428 and a stale `If-Match` (409 `conflict`), before the criterion is looked for. A list of the organisation and the copy of a reopened project are not affected. A change sent in the moment the project is archived may still be stored | S7-08, O-S7-4 (O-30) |
| v2.71-2 | R-PRJ-04, R-CAN-06, R-PRJ-07: an assessment saved while the project's list is being assigned or replaced waits for the assignment (and the other way round). It is either stored first — then the replacement answers 409 `locked-criteria-list` — or checked against the new list (400 at `criterionRevisionId` when that list does not include the criterion). A rename or status change that meets an assignment answers 409 `conflict` itself; the assignment no longer answers 409 after its copy was stored (v2.59-2). No status code, body or header changes | S7-08, O-S7-4 (O-31) |

#### Changes in v2.70 (2026-11-26)

Recorded in this file like v2.1 – v2.69; SPEC_v3 stays the P1 version. Source: sprint 07 task S7-05 (`docs/sprints/sprint_07/S7-05_export_assessments.md`; issue #414; owner decision O-S7-1 of 2026-11-26 and its addition on excluded criteria; TESTING V419). No acceptance criterion changes; the row fills in what v2.57 left open in §8.4.

| # | Change | Source |
|---|---|---|
| v2.70-1 | §8.4: a candidate of `createdByMe.projects` ends with **`assessments [ { number, title, value, note } ]`** — the stored assessments only, in the order of the project's criteria list; the criterion by number and title of the list's release, as in `criteriaLists`; `value` in the spelling of the assessment API (`unknown` for a note without a value). No entry for a criterion nobody assessed or for a „Geprüft nach …“ criterion (CAT-17); the stored assessment of a criterion the list excludes by now is listed. No counts (SIG-01). The example shows it; `formatVersion` stays 1 (as v2.33-1) | S7-05, O-S7-1; #414 |

#### Changes in v2.69 (2026-11-24)

Recorded in this file like v2.1 – v2.68; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-09 (`docs/sprints/sprint_06/S6-09_documentation_session.md`; issue #389, `TECH_DEBT_v5.md` TD-78; owner decision S6-09 2 (a) of 2026-11-24; `ARCHITECTURE` C195). No behaviour or acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.69-1 | Header: the current versions of the related documents; the „Combines“ list is marked as the inputs of v1. The missing table „Changes in v2.16“ (S5-07) is added | TD-78 (S5-05 P2); S6-03 P3, S6-27 P4 |
| v2.69-2 | §7.6: the e-mail dependency is in ARCHITECTURE (the sentence said it was „not yet in `ARCHITECTURE_v10`“) | TD-78 (S5-05 P3) |
| v2.69-3 | R-SHL-07 names the folder of the legal texts as decided, `CLIENT/CLIENT.ProcureAccess/content/legal/*.de.md` (O-S6-6 (a)); wording only | S6-28 P3 |
| v2.69-4 | §13 gains the open questions O-25 – O-29 of the sprint-05 and sprint-06 protocols (numbers of `ARCHITECTURE` §16.5); O-4 names the restore of a deleted account (v2.68-2) | S6-09 2 (a) |

#### Changes in v2.68 (2026-11-23)

Recorded in this file like v2.1 – v2.67; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-29 (`docs/sprints/sprint_06/S6-29_backup_restore.md`; owner decisions S6-29 D1 (a) – D4 (a) of 2026-11-23; `ARCHITECTURE` C194).

| # | Change | Source |
|---|---|---|
| v2.68-1 | R-ADM-04: the nightly backup keeps its dumps for 14 days 🔧 (new SD26); the restore rehearsal is documented in `TECHNICAL.md`, run locally, and on staging with GP.1 | S6-29, D2 (a), D4 (a) |
| v2.68-2 | Open for the legal review (⚖️): an account deleted after a dump comes back with a restore of that dump, and nothing records the deletion | S6-29 |

#### Changes in v2.67 (2026-11-19)

Recorded in this file like v2.1 – v2.66; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-22a (`docs/sprints/sprint_06/S6-22a_remove_readonly.md`; owner decisions S6-22 D1 (a) – D4 (a) of 2026-11-19; ARCHITECTURE C193; TESTING V397 – V403; UX copy v48 U190, U191). No acceptance criterion changes; the rows record how R-CAN-09 and R-CAN-10 are met. The journey J2 up to the assessment follows with S6-22b.

| # | Change | Source |
|---|---|---|
| v2.67-1 | R-CAN-09 on the server — **`DELETE /candidates/{id}`**: Editor or Owner of the candidate's organisation (404 non-member, 403 Reader), a confirmed address (403 `email-unconfirmed`, SEC-10), antiforgery. **`If-Match`** with the candidate's tag is required (D3 (a), as v2.59-2): 428 `precondition-required` without it, after the role check; 409 `conflict` with `editorDisplayName` for a stale one. An archived project answers 409 `project-archived` (R-PRJ-05). **204**: the candidate is gone with its private section, its test evidences and their private notes and its assessments (WSP-04); the project's last change moves, its tag stays; a list that was locked only by this candidate's assessments can be replaced again (WSP-02). A second `DELETE` answers 404. No rate limit (§7.3) | S6-22a, D3 (a) |
| v2.67-2 | R-CAN-09, the second acceptance criterion („a published entry from it stays published; its `SourceCandidateProductId` becomes null; withdrawal only by the publishing profile“) is **deferred to migration step 6**: no candidate can be published before the publication exists. The removal of step 6 has to keep the entry and clear its link; `candidate.remove.publishedNote` is shown from then on | S6-22a; TESTING WSP-04 |
| v2.67-3 | R-CAN-09, UI: the outlined button `candidate.remove` is the last element of S34 Überblick, below the four cards (D4 (a)), for Editor and Owner of a project that is not archived. It opens the confirmation (Handoff §5.3, as S36) with `candidate.remove.title`, `.body` (the product's name) and `.confirm`; „Abbrechen“ and Escape change nothing. After the removal S32 opens, the focus on its H1, and `candidate.removed` is announced. A product another session removed meanwhile (404) counts as removed. A stale tag (409 `conflict`) shows the general error text — S37's „Meine Änderungen kopieren“ has nothing to copy (D3 (a), as deleting a list on S14, v2.66-2) —; the tab then shows the product as stored, and the next try can succeed | S6-22a, D3 (a), D4 (a) |
| v2.67-4 | R-CAN-10 — **what a Reader sees**, and everyone in an archived project (R-PRJ-05; replaces the empty tabs of v2.62-1 and v2.63-3): **S30** without `projects.create`; **S32** without „Projekt bearbeiten“, „Produkt hinzufügen“ and „Kriterienliste anpassen“; **S11 of the copy** read only (v2.55); **S33** is refused (`pageTitle.forbidden`); **S34 Überblick** without „Bearbeiten“ and the removal; **S34a** the question `candidate.evidence.tested` with the stored answer and, with „Ja“, one card per evidence under the same H3 — „Art der Prüfung“, the name of „Andere Prüfung“, „Wer hat geprüft?“, „Datum der Prüfung“ under the form's labels, then, only when filled, `candidate.evidence.version.heading`, `.url.heading` (a link) and `.qualification.heading` with „Nur für Ihre Organisation: …“ (D2 (a), U190) —; **S34b** the progress with the list line, `pa-rating-legend`, per criterion its title with „Einschätzung“ (`candidate.assessment.select`) and the stored level and, when there is one, `candidate.assessment.note.heading` with the note (U191), then the derived rows without `assessment.procedure.derived.edit`; no intro, no filter, no union note. No tab has an input; the only button of S34b opens and closes the legend. The publish button does not exist before step 6. The server refuses every change of a Reader with 403 (TEN-05, complete for the workspace endpoints: TESTING V398) | S6-22a, D2 (a) |

#### Changes in v2.66 (2026-11-19)

Recorded in this file like v2.1 – v2.65; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-21b (`docs/sprints/sprint_06/S6-21b_conflict_saved_lists.md`; owner decisions S6-21 D2 (a) – D4 (a) of 2026-11-19; ARCHITECTURE C192; TESTING V392 – V396). No acceptance criterion changes; the rows record how R-CAN-11 is met for the saved lists (R-SAV-03) and the project's copy (R-PRJ-07).

| # | Change | Source |
|---|---|---|
| v2.66-1 | R-CAN-11, R-SAV-03, R-PRJ-07 — **S37 on S11** (a saved list and a project's copy): an autosaved change refused with 409 `conflict` opens S37 (as v2.65-1). The shown decisions stay as the user made them — the refused one is not undone (D3 (a)) —, nothing more is saved, and every further change opens S37 again. „Meine Änderungen kopieren“ copies each changed criterion under its title with its changed parts: „In Liste aufnehmen: Ja/Nein“, „Priorität für dieses Kriterium: …“ (the level that applies), „Gewichtung: …“, the note (D2 (a)). „Neue Fassung laden“ shows the list as stored now, in place, and moves the focus to the H1. S37 opens once at a time. Leaving the page after a conflict drops the unsaved decisions | S6-21b, D2 (a), D3 (a) |
| v2.66-2 | R-SAV-03 — **S37 on S10's selection change of a saved list** (D4 (a)): a 409 `conflict` of „Kriterienliste anzeigen“ opens S37 with the changed layers („Verwendungszweck“, „Anwendungstyp“, „Funktionsbereiche“, „Prüfverfahren“ and the chosen names); after Escape „Kriterienliste anzeigen“ opens S37 again without a request; „Neue Fassung laden“ drops the new selection and opens the list as stored. v2.59-4's general error text for a `conflict` now remains only for deleting a list on S14 | S6-21b, D4 (a) |

#### Changes in v2.65 (2026-11-19)

Recorded in this file like v2.1 – v2.64; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-21a (`docs/sprints/sprint_06/S6-21a_conflict_dialog_s37.md`; owner decisions S6-21 D1 (a) – D5 (a) of 2026-11-19; ARCHITECTURE C191; TESTING V387 – V391; UX copy v47 U188, U189). No acceptance criterion changes; the rows record how R-CAN-11 is met on the client for the workspace forms. The saved-list edits on S11 and the selection change on S10 follow with S6-21b.

| # | Change | Source |
|---|---|---|
| v2.65-1 | R-CAN-11 UI, §8.6 `conflict` — **S37 for the workspace forms:** a 409 `conflict` when saving „Projekt bearbeiten“, S33 (editing a product) or S34a (test status and evidences) opens S37 (Handoff §5.1). The body names `editorDisplayName` (`conflict.body`); when it is `null` it says `conflict.body.unknown` „Eine andere Person …“ (D1 (a)). „Meine Änderungen kopieren“ copies the unsaved input as plain text — one line „label: value“ per changed field, in S34a each unsaved card under its heading (D2 (a)) — announces `conflict.copied` and keeps the dialog open. „Neue Fassung laden“ drops the input, reads the resource again and moves the focus to the H1 (for „Projekt bearbeiten“: both dialogs close and S32 is read again). Escape only closes S37; until the resource is read again a further „Speichern“ sends no request and opens S37 again. In S34a the requests before the conflict stay stored | S6-21a, D1 (a), D2 (a) |
| v2.65-2 | v2.59-4 ends for these forms: a `conflict` no longer shows the general error text there. It still does for the saved-list edits on S11, the selection change on S10 (both S6-21b, D4 (a)) and the delete on S14 | S6-21a, D5 (a) |

#### Changes in v2.64 (2026-11-19)

Recorded in this file like v2.1 – v2.63; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-19b (`docs/sprints/sprint_06/S6-19b_progress_filter_legend.md`; owner decisions S6-19 Q1 (b), Q2 (a) and S6-19b (a) of 2026-11-19; ARCHITECTURE C190; TESTING V383 – V386; UX copy v46 U186, U187). No acceptance criterion changes; the rows record how R-CAN-08 is met and the contract changes of §8.4 and §8.12.

| # | Change | Source |
|---|---|---|
| v2.64-1 | R-CAN-08 — **progress:** S34b shows `candidate.assessment.progress` „{{done}} von {{total}} Kriterien eingeschätzt“ (requirement criteria only; a „Geprüft nach …“ row is never counted) next to **`candidate.assessment.list`** „Kriterienliste: {{list}} (Katalogversion {{release}})“ (new key, UX copy v46 U186, Q2 (a)); a change of the count by a choice is announced, at most every 5 s | S6-19b, Q2 (a) |
| v2.64-2 | R-CAN-08 — **filter** `candidate.assessment.filter.unassessed`: ticking it shows the criteria not assessed at that moment and announces their number (`common.results.shown`); a criterion assessed while it is on stays until the filter changes; the „Geprüft nach …“ rows are hidden while it is on; with none left `criteria.list.emptyFilter` (U187) | S6-19b |
| v2.64-3 | R-CAN-08 — **rating legend:** `pa-rating-legend` above the list with the levels the list allows and „Nicht eingeschätzt“. From 600 px expanded until the user's first assessment, then collapsed; below 600 px collapsed (Handoff §2.2). The first assessment stores „collapsed“, but the legend stays as it is on that visit, so the list does not move under the focus (decision S6-19b (a)); opening or closing it stores the user's choice, which then applies on every width and device | S6-19b, Q1 (b), (a) |
| v2.64-4 | §8.12 — the settings gain a fifth member **`assessmentLegend`**: `auto` (default; also for every user who saved settings before), `expanded`, `collapsed`. `GET` answers all five; in the `PUT` the first four stay required and `assessmentLegend` is **optional** — missing keeps the stored value; another spelling is 400 `validation` at `assessmentLegend`. §8.4: `account.preferences` of the export lists it as well; `formatVersion` stays 1 (as v2.33-1). S60 does not show it | S6-19b, Q1 (b) |

#### Changes in v2.63 (2026-11-19)

Recorded in this file like v2.1 – v2.62; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-19a (`docs/sprints/sprint_06/S6-19a_assessment_s34b.md`; owner decisions S6-19 Q1 (b), Q2 (a), Q3 (a) of 2026-11-19; ARCHITECTURE C189; TESTING V379 – V382). No acceptance criterion changes; the rows record how R-CAN-06 and R-CAN-07 are met on the client. R-CAN-08 (progress, filter, legend) follows with S6-19b; its two decisions are recorded here so they are not lost.

| # | Change | Source |
|---|---|---|
| v2.63-1 | R-CAN-06, UI part: S34b at `/projekte/:id/produkte/:pid/einschaetzung` — `candidate.assessment.intro`, `candidate.assessment.unionNote` once above the list when `ratingsFromSeveralProcedures` (v2.56-1), then one K6 per included requirement criterion in list order with its plain-language title (its title until there is one), only the levels the server names and „Nicht eingeschätzt“ last (CAT-15); radios from 600 px, below a select „Einschätzung“ with the note behind `candidate.assessment.note.add|edit` (Handoff §2.2). The note's question `candidate.assessment.note` is a visible label above its field (Handoff §2.2 „Forms“). **Autosave:** each change shows at once; the whole row is sent 800 ms after its last change (v2.56-2), the saves of a row one after another; a change waiting when the tab is left is sent at once; a note longer than 1 000 characters after trimming is not sent while K6 shows `errors.field.maxLength`. Each save announces `candidate.assessment.saved`, at most every 5 s; no spinner. A failed save shows the error interceptor's text and keeps the change on screen (there is no text of its own for it). Coming back to the tab shows the last state at once. After leaving the tab, Überblick shows the server's new progress and counts | S6-19a |
| v2.63-2 | R-CAN-07: after the K6 cards one read-only row per included „Geprüft nach …“ criterion in list order — its title, the value `assessment.procedure.derived.yes|no|notStated` on its own line, `assessment.procedure.derived.hint` and the link `assessment.procedure.derived.edit` to S34a, described by the title; no input, never counted (CAT-17) | S6-19a |
| v2.63-3 | Who sees the tab: only Editor and Owner of a project that is not archived; Readers and archived projects see the empty tab until S6-22 builds the read-only view (R-CAN-10; decision Q3 (a), as S6-17 D5 (a)). Without a list the tab shows `projects.detail.noCriteria`; a failed read the S80 text (`errors.server.*`) in place | S6-19a, Q3 (a) |
| v2.63-4 | Decided for S6-19b (R-CAN-08): **Q1 (b)** — the state of `pa-rating-legend` on S34b („expanded until the first assessment“, then the user's own choice) is stored as a fifth member of the user's settings (§8.12, IdentityAccess; optional in `PUT /api/v1/account/preferences`, kept by S60), so it holds after a reload and on every device; **Q2 (a)** — the line „Kriterienliste: {{list}} (Katalogversion {{release}})“ of both frames gets the new key `candidate.assessment.list`, worded as the frames; the owner confirms it in the next UX copy version | S6-19, Q1 (b), Q2 (a) |

#### Changes in v2.62 (2026-11-19)

Recorded in this file like v2.1 – v2.61; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-17 (`docs/sprints/sprint_06/S6-17_evidence_s34a.md`; owner decisions S6-17 D1 (a) – D5 (a) of 2026-11-18 and D6 (a) of 2026-11-19; ARCHITECTURE C188; UX copy v45 U182 – U185). No acceptance criterion changes; the rows record how R-CAN-05 is met on the client and what is left.

| # | Change | Source |
|---|---|---|
| v2.62-1 | R-CAN-05, UI part: S34a at `/projekte/:id/produkte/:pid/pruefnachweis` — the radio group `candidate.evidence.tested` (Ja / Nein / Nicht bekannt, the server's „Nicht bekannt“ preset) with its hint; with „Ja“ the H2 `candidate.evidence.list.title`, `common.requiredNote` and one card per evidence with H3 `candidate.evidence.list.item` (**`.item.untyped`** „Prüfnachweis {{n}}“ without a kind) and the fields in the fixed order of the UX copy; „Andere Prüfung“ requires `candidate.evidence.testType.otherName`; the private note `candidate.evidence.qualification` carries `common.optional` (the open point of v2.53-3 for S34a is closed by the rule of U176). A second evidence of a catalog procedure shows `candidate.evidence.list.duplicate` (checked before sending, and for the server's 400 at `testTypeId`). Leaving „Ja“ with evidences asks `candidate.evidence.list.statusChange` with the title **`.statusChange.title`** and the button **`.statusChange.confirm`** (D2 (a)); a 409 `test-status-conflict` asks with the server's `evidenceCount` and repeats with `removeEvidences: true` (v2.53, §8.6). One „Speichern“ for the tab (D1 (a)) with `If-Match` on the status and on changing or removing an evidence (v2.59), then **`candidate.evidence.saved`** is announced (D3 (a)); a new product version changes the existing evidence (`PUT`, WSP-01). „Ja“ without evidence shows one empty card that is skipped while blank (D4 (b)). The test date is typed as TT.MM.JJJJ (`common.date.hint`, `errors.field.date`, `errors.field.dateFuture`); the calendar of `common.date.openCalendar` follows when the UX copy has its texts (D6 (a)). **Not built:** the publish button with `candidate.publish.cta.hint` (step 6), the Reader view (S6-22, D5 (a)) | S6-17, D1 (a) – D6 (a) |

#### Changes in v2.61 (2026-11-19)

Recorded in this file like v2.1 – v2.60; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-20b (`docs/sprints/sprint_06/S6-20b_etag_saved_lists.md`; owner decisions S6-20 D1 (a) – D4 (a) of 2026-11-18; ARCHITECTURE C187; TESTING V369 – V373). No acceptance criterion changes; the rows record how the criterion of R-SAV-03 („shared workspace resources use ETag/If-Match (API-03)“, deferred by v2.37-2) and R-PRJ-07 for the project's copy are met on the server. The dialog S37 follows with S6-21.

| # | Change | Source |
|---|---|---|
| v2.61-1 | R-SAV-03, R-PRJ-07 (copy), §8.10 — **ETag:** `GET /configurations/{id}` carries the header `ETag` of the list (format of v2.59-1), also for a project's copy; each list of `GET /configurations?organizationId=` names its tag as the body member **`etag`**, for the deletion on S14. The answers of `POST /configurations` and `POST …/copies` carry none; the client reads the new list | S6-20b |
| v2.61-2 | R-SAV-03, R-PRJ-07, R-CAN-11 — **`If-Match`** with the list's tag is required by `PATCH /configurations/{id}/criteria/{criterionRevisionId}` (**204 with the new `ETag`**), `PUT /configurations/{id}/selection` (200 with the new `ETag`) and `DELETE /configurations/{id}`, on an organisation list and on a project's copy alike. Without the header: 428 `precondition-required`, after the role check and before everything else. With a header that is not the tag of the stored version: 409 `conflict` with `editorDisplayName` (as v2.59-2) — before 404 for a criterion that is not on the list, before 409 `project-copy` and before the validation; also when another change of the list is stored while this one is saved, which answered 500 for a decision racing a selection change before (S5-21a R1). The last change of a decision no longer wins silently (v2.37-2 ends) | S6-20b, D2 (a), D3 (a) |
| v2.61-3 | R-SAV-03 — **what makes a list's tag stale:** every stored decision (also one that repeats the stored values) and every selection change. S11 of a saved list saves one change at a time and sends each with the tag the save before answered, so a user's own quick changes do not conflict with each other | S6-20b |

#### Changes in v2.60 (2026-11-18)

Recorded in this file like v2.1 – v2.59; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-14 (`docs/sprints/sprint_06/S6-14_project_overview_s32.md`; owner decisions S6-14 D1 (a) – D6 (a) of 2026-11-18; ARCHITECTURE C186; TESTING V363 – V368; UX copy v44 U177 – U181). No acceptance criterion changes; the rows record how R-PRJ-03 and R-PRJ-05 are met on the client and what is left of R-PRJ-04.

| # | Change | Source |
|---|---|---|
| v2.60-1 | **R-PRJ-03 is met:** S32 at `/projekte/:id` per Handoff §5.1 — the criteria card with list, release, scope, use case, app types and (with a selection) test types; the scope row names „Geprüft nach …“ separately (`.scope.value`; without such criteria `.scope.value.noProcedures`), it counts the **included** criteria of the project's copy; the product list with the last added product first after `projects.detail.orderNote`, the product name (H3) the only link to S34; per product „Auf Barrierefreiheit geprüft“ (`projects.detail.row.tested.evidences` with the kinds of the evidences, else `candidate.evidence.tested.*`), „Einschätzung“ (`candidate.assessment.progress`) and „Abgleich“ (`projects.detail.row.counts`: a list of the seven counts, label first, in the order of the scale, zeros included, the short forms `directory.entry.row.*`, UX copy U180) — progress and counts only while the project has a list —, and „Veröffentlichung“ `projects.detail.row.publication.none` until step 6 (D5 (a)); no sorting by counts; the add-product menu with „Neu erfassen“ → S33, `projects.detail.addProduct.fromDirectory` hidden until M6 (D3 (a)); above the H1 the path `common.breadcrumb` (D6 (a)), also on S34 | S6-14 |
| v2.60-2 | §8 contract, `GET /projects/{id}` (also the answers of creating and changing a project): each item of `candidates[]` carries **`testEvidences: [ { "testKind", "testTypeId", "otherTestTypeName" } ]`** in the order they were added (empty unless `tested`); the project carries **`criteriaListLocked`** — true once a candidate has an assessment other than „Nicht eingeschätzt“, the condition of 409 `locked-criteria-list` (v2.56-4). `PATCH /projects/{id}` of the dialog sends the project's tag in `If-Match` (v2.59) | S6-14, D4 (a) |
| v2.60-3 | **R-PRJ-05, UI part:** „Projekt bearbeiten“ (Editor and Owner, also for an archived project) opens a dialog with „Name des Projekts“ and „Stand“ (`projects.status.*` as a radio group) and `projects.edit.*` (UX copy U177): only what changed is sent; an archived project shows `projects.archived.note` instead of the name and changes only its status; success announces `projects.edit.saved`. Archived, S32 is read-only: no menu „Produkt hinzufügen“, no „Kriterienliste anpassen“ | S6-14, D1 (a) |
| v2.60-4 | **R-PRJ-04, UI part — partly:** S32 shows `projects.detail.criteriaLocked` while `criteriaListLocked` is true. Assigning or replacing the list from S32 (`projects.detail.noCriteria.cta`) is still not built (v2.55-4): S32 without a list shows `projects.detail.noCriteria` without its button; a follow-up issue with its dialog design | S6-14, D2 (a) |
| v2.60-5 | R-SHL-03 on S32: when the header switches to another organisation, S30 of that organisation opens | S6-14 |

#### Changes in v2.59 (2026-11-18)

Recorded in this file like v2.1 – v2.58; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-20a (`docs/sprints/sprint_06/S6-20a_etag_concurrency.md`; owner decisions S6-20 D1 (a) – D4 (a) of 2026-11-18; ARCHITECTURE C185; TESTING V357 – V362). No acceptance criterion changes; the rows record how R-PRJ-07 and R-CAN-11 are met on the server for the workspace resources. The saved lists and the project's copy (R-SAV-03, „copy“ in R-PRJ-07) follow with S6-20b, the dialog S37 with S6-21.

| # | Change | Source |
|---|---|---|
| v2.59-1 | R-PRJ-07, R-CAN-11 on the server — **ETag:** every answer with a project (`POST …/projects`, `GET` and `PATCH /projects/{id}`) or a candidate (`POST …/candidates`, `GET` and `PATCH /candidates/{id}`, `PUT …/test-status`) carries the header `ETag`, the strong tag `"<epoch>-<version>"` of the 🔧 `Concurrency:ETagEpoch` (default 1) and the version of the resource; it is not a member of the body. A test evidence names its tag as the body member **`etag`** (inside `testEvidences[]` and in the answers of adding and changing it, which carry it as header too), because an evidence is read only inside its candidate. The client treats a tag as opaque | S6-20a, D1 (a) |
| v2.59-2 | R-PRJ-07, R-CAN-11 — **`If-Match`** is required by `PATCH /projects/{id}` and `PUT /projects/{id}/criteria-configuration` (the project's tag — the assignment is a change of the project, and the `ETag` of its answer is the project's new tag), `PATCH /candidates/{id}` and `PUT /candidates/{id}/test-status` (the candidate's tag), `PUT` and `DELETE /test-evidences/{id}` (the evidence's tag). Without the header: **428 `precondition-required`** (new in §8.6), after the role check (404 non-member, 403 Reader) and before the validation. With a header that is not exactly the tag of the stored version — an older version, another epoch, `*`, a weak tag, a list of tags: **409 `conflict`** with **`editorDisplayName`**, the display name (the e-mail address, S6-10 4) of who made the stored version, or `null` when the row names nobody or the account is deleted; checked before `project-archived` and the other 409s. Creating a project, a candidate or an evidence and `PUT …/assessments/{criterionRevisionId}` need no `If-Match` (v2.56-2) | S6-20a, D2 (a), D3 (a) |
| v2.59-3 | R-CAN-11 — **what makes a tag stale:** a project's tag changes with its name, its status and the assignment of a list; a candidate's with its facts, its private section, its test status and an evidence added or removed; an evidence's with its fields and its private note. A request that changes nothing keeps the tag. A change below a resource does not change its tag, although it still moves its last change (`modifiedAt`): an assessment or a changed evidence leaves the candidate's and the project's tag valid, a changed candidate the project's. So S33 is not refused because a colleague assesses the same product | S6-20a, D1 (a) |
| v2.59-4 | §8.6: **`precondition-required`** (428). No UX key: the client always sends `If-Match`, so no screen reaches it; the general error text (as `project-copy`, v2.54). `conflict` keeps `conflict.*` (S37, S6-21); until S37 is built the client shows the general error text for it | S6-20a, D3 (a) |

#### Changes in v2.58 (2026-11-18)

Recorded in this file like v2.1 – v2.57; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-16 (`docs/sprints/sprint_06/S6-16_candidate_s33_s34.md`; owner decisions S6-16 D1 (a), D2 (a), D3 (b), D4 (a) – D7 (a) of 2026-11-18; ARCHITECTURE C184; UX copy v43 U171 – U176). No acceptance criterion changes; the rows record how R-CAN-02 – R-CAN-04 are met on the client and what is left.

| # | Change | Source |
|---|---|---|
| v2.58-1 | R-CAN-02, UI part: S33 at `/projekte/:id/produkte/neu` and `/projekte/:id/produkte/:pid/bearbeiten` (page titles **`pageTitle.candidate.new`**, **`pageTitle.candidate.edit`**); only „Produktname“ is required, the other fields carry `common.optional` — the open point of v2.53-3 for S33 is closed (UX copy U176); the private section „Nur für Ihre Organisation“ is a section of its own on another surface with `candidate.form.privateSection.text`. Editor and Owner only (a Reader sees „Kein Zugriff“), not for an archived project. Until S6-14 builds the menu of S32, S33 is reached by its address. **Not built:** the name-match hint `candidate.form.name.match` (needs the directory's products, v2.53-4) | S6-16, D1 (a), D4 (a) |
| v2.58-2 | R-CAN-03: the tabs are routes (Überblick without suffix, `pruefnachweis`, `einschaetzung`) with `pageTitle.candidate` per tab and the short label below 600 px. With Angular Material 22 they are ARIA tabs with the page in their tab panel (the bar requires its panel), not links with `aria-current`; the criterion „each tab has its own page title“ is met. Prüfnachweis and Einschätzung show an empty panel until S6-17 and S6-19 | S6-16 |
| v2.58-3 | R-CAN-04: facts only, no verdict; K1 in the workspace scope with the seven counts and the progress line of the candidate answer (`fulfillment`, `progress`, v2.56); the publication card shows `candidate.overview.publication.none` — `candidate.published.*` and `candidate.published.otherProfile` (PUB-15) come with publishing in step 6. „Anwendungstyp“ without a list shows **`candidate.overview.appType.none`** (and `projects.detail.noCriteria` replaces progress and K1), „Im Produktverzeichnis“ shows **`candidate.overview.directory.none`** until „Merken“ (M6); under the H1 **`candidate.vendorLine`** | S6-16, D2 (a), D3 (b), D6 (a), D7 (a) |

#### Changes in v2.57 (2026-11-18)

Recorded in this file like v2.1 – v2.56; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-25 (`docs/sprints/sprint_06/S6-25_account_projects.md`; owner decisions S6-25 D1 (a), D2 (a), D3 (a) of 2026-11-18; ARCHITECTURE C183). No acceptance criterion changes; the contracts fill in what §8.4 and §8.13 left to step 5.

| # | Change | Source |
|---|---|---|
| v2.57-1 | §8.4: `createdByMe.projects` is filled. An entry is `{ name, organization, status, createdAt, criteriaList, candidates [ { name, vendor, website, functionalSummary, testStatus, contactNotes, internalNotes, createdAt, testEvidences [ { testKind, testType, otherTestTypeName, testedBy, testDate, testedVersion, evidenceUrl, qualificationNote } ] } ] }` — the whole current content of the project, also what other members entered, in the spelling of the workspace API and without ids. It holds the projects the user created in organisations the user still belongs to | S6-25, decision D1 (a) |
| v2.57-2 | §8.4: `criteriaList` of a project is `{ name, release }` or `null`. The project's copy with its decisions is an entry of `createdByMe.criteriaLists` of the user who assigned it, as before | S6-25, decision D2 (a) |
| v2.57-3 | §8.13, R-AUTH-10: an organisation whose last member deletes the account is deleted with its procurement projects — candidates, test evidences, assessments, private fields and the projects' copies of a list. A project the user created in an organisation that lives on stays | S6-25 |
| v2.57-4 | The assessments of a candidate (S6-18) are deleted with it. Not built yet: the assessments in the export | S6-25, decision D3 (a) |

#### Changes in v2.56 (2026-11-18)

Recorded in this file like v2.1 – v2.55; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-18 (`docs/sprints/sprint_06/S6-18_assessment_server.md`; owner decisions S6-18 1 (a) – 5 (a) of 2026-11-18; ARCHITECTURE C182; TESTING V342 – V347). No acceptance criterion changes; the rows record the contracts by which R-CAN-06 – R-CAN-08 and the lock of R-PRJ-04 are met on the server. No new problem type and no new UX copy key.

| # | Change | Source |
|---|---|---|
| v2.56-1 | R-CAN-06, R-CAN-07, R-CAN-08 — **`GET /candidates/{id}/assessments`**, every member of the organisation (404 otherwise): `{ "candidateId", "releaseVersion", "ratingsFromSeveralProcedures", "progress": { "done", "total" }, "criteria": [ { "criterionRevisionId", "number", "title", "plainLanguageTitle", "productPart", "allowedRatings": [], "value", "note" } ], "procedureAnswers": [ { "criterionRevisionId", "testTypeId", "title", "answer" } ] }`. `criteria` are the **included requirement criteria** of the project's list in list order; `value` is `fulfilled`, `slightRestriction`, `restriction`, `barrier`, `blockade`, `notApplicable` or `unknown` (no row = `unknown`), `allowedRatings` the levels K6 offers (the union of §8.2; `unknown` is always allowed and not listed). `procedureAnswers` has one item per included „Geprüft nach …“ criterion in list order, `answer` `yes`, `no` or `notStated`, derived on the server (CAT-17). `progress` counts requirement criteria only. `ratingsFromSeveralProcedures` is true when the list's app types are tested by more than one procedure: then the client shows `candidate.assessment.unionNote` (decision 5 (a)). While the project has no list, `releaseVersion` is `null`, both lists are empty and the progress is 0 of 0 | S6-18, decisions 1 (a), 5 (a) |
| v2.56-2 | R-CAN-06, R-CAN-11 — **`PUT /candidates/{id}/assessments/{criterionRevisionId}`** `{ "value", "note" }`, the whole row: Editor or Owner (404 non-member, 403 Reader), a confirmed address (403 `email-unconfirmed`, SEC-10), antiforgery. `value` required; `note` ≤ 1 000 after trimming (§7.2), missing, `null` or empty for none. **200 `{ "criterionRevisionId", "value", "note" }`.** The last write wins, no `If-Match` — also after S6-20. A row is stored with the first value or note and removed when it has neither; a note without a value is no assessment. Errors: **400 `validation`** at `value` (missing, an unknown name, or a level the criterion does not allow — CAT-15), at `note`, or at `criterionRevisionId` when it is not an included requirement criterion of the project's list — a „Geprüft nach …“ criterion (CAT-17), an excluded one, one outside the list, or a project without a list (one answer for all, decision 2 (a)); **409 `project-archived`** (R-PRJ-05). No rate limit (§7.3 names none). A changed assessment moves the last change of the candidate and of its project (decision 3 (a)) | S6-18, decisions 2 (a), 3 (a) |
| v2.56-3 | R-CAN-08, R-PRJ-03 (data) — **counts on the views** (SIG-13): each item of `candidates[]` of `GET /projects/{id}` carries `"progress": { "done", "total" }`, `"fulfillment": { "fulfilled", "slightRestriction", "restriction", "barrier", "blockade", "notApplicable", "unknown" }` and `"procedureAnswers"`; `GET /candidates/{id}` and the answers of its changes carry `progress` and `fulfillment`. Always these seven counts in this order, never `notCovered`; they add up to `progress.total`, the included requirement criteria of the project's list; an excluded criterion and a „Geprüft nach …“ criterion are never counted. All three members are `null` while the project has no list | S6-18, decision 1 (a) |
| v2.56-4 | R-PRJ-04, the lock (completes v2.54-1): replacing the list answers **409 `locked-criteria-list`** once a candidate of the project has an assessment with a value other than „Nicht eingeschätzt“ — also on a criterion that is excluded at the moment; setting every such assessment back unlocks it. Notes without a value do not lock and are deleted when the list is replaced (decision 4 (a)). Adjusting the copy stays possible (R-PRJ-06): a criterion taken in later is „Nicht eingeschätzt“ for every candidate, an excluded one keeps its assessment and shows it unchanged when it is included again (WSP-03) | S6-18, decision 4 (a) |
| v2.56-5 | Not built yet: the assessment tab S34b (S6-19) and the counts row of S32 (S6-14). Lock check and copy are two saves in two modules: an assessment stored in the same moment as a replace is not seen by the check (open point 1 of S6-18, for S6-20) | S6-18 |

#### Changes in v2.55 (2026-11-18)

Recorded in this file like v2.1 – v2.54; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-12b (`docs/sprints/sprint_06/S6-12b_project_copy_client.md`; owner decisions S6-12 D3 (a), D5 (b), D6 (a), D7 (a), D8 (a) of 2026-11-18; ARCHITECTURE C181; UX copy v42 U169, U170). No acceptance criterion changes; the rows record how R-PRJ-02 and R-PRJ-06 are met on the client.

| # | Change | Source |
|---|---|---|
| v2.55-1 | R-PRJ-02, UI part: S31 offers „Kriterienliste (optional)“ (`projects.create.criteria` with `.hint`) with **`projects.create.criteria.none`** „Keine Liste“, preselected, and the saved lists of the active organisation by name; a project's copy is never offered, because `GET /configurations?organizationId=` does not list copies — the criterion „project copies of other projects are not offered“ is met. Without saved lists, or when they cannot be read, the field is left out (the list can be assigned later). After creating the project, the client assigns the chosen list (`PUT /projects/{id}/criteria-configuration`); when that fails, S32 of the created project opens, `projects.created` is announced and the general notice shows; the project has no list | S6-12, D5 (b) |
| v2.55-2 | R-PRJ-06, UI part: S11 of the project's copy at **`/projekte/:id/kriterienliste`** with the page title **`pageTitle.project.criteria`** „Kriterienliste – {{project}} – Beschaffungsprojekte“ and the notice `criteria.list.projectCopy`; „Auswahl ändern“, „Freigabelink erstellen“ and the older-release notice with „Neue Liste mit derselben Auswahl“ are not offered; including, excluding, priorities and notes are saved as on any list (R-SAV-03). Read-only for a Reader and for an archived project, which also shows `projects.archived.note` (R-PRJ-05). A project without a list shows „Seite nicht gefunden“. The address `/kriterienlisten/<id of a copy>` leads to the project's address | S6-12, D3 (a), D4 (a), D6 (a), D7 (a) |
| v2.55-3 | R-PRJ-06, „after adding criteria, `projects.detail.criteriaAdded` on return to S32“: the count is the criteria that were left out when S11 of the copy opened and are in the list when it is left; the next S32 of that project shows it in a notice and announces it once, whichever way the user returns. Until S6-14 the placeholder of S32 has a section „Kriterienliste“: the list name as a link to S11, its release, „Kriterienliste anpassen“ for Editor and Owner of a project that is not archived, or `projects.detail.noCriteria` without its button | S6-12, D8 (a) |
| v2.55-4 | Not built yet: assigning or replacing the list from S32 (`projects.detail.noCriteria.cta`, R-PRJ-04 in the UI, with `projects.detail.criteriaLocked` once assessments exist) — no dialog for it in the Handoff; open point of S6-12b for S6-14 | S6-12 |

#### Changes in v2.54 (2026-11-18)

Recorded in this file like v2.1 – v2.53; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-12a (`docs/sprints/sprint_06/S6-12a_project_copy.md`; owner decisions S6-12 D1 (a) – D4 (a) of 2026-11-18; ARCHITECTURE C180). No acceptance criterion changes; the rows record how R-PRJ-02, R-PRJ-04 and R-PRJ-06 are met on the server.

| # | Change | Source |
|---|---|---|
| v2.54-1 | R-PRJ-02, R-PRJ-04 on the server: **`PUT /projects/{id}/criteria-configuration`** `{ "sourceConfigurationId" }` — Editor or Owner of the project's organisation (404 non-member, 403 Reader), a confirmed address (403 `email-unconfirmed`, SEC-10), antiforgery. The project gets its own copy of the list: the same name, release, selection and decisions with the recommendations as stored (CAT-08); a copy it had before is deleted in the same step; the source is unchanged. **200 `{ "id", "name", "releaseVersion" }`**, the copy. Errors: **400 `validation`** at `sourceConfigurationId` when it is missing, unknown, a list of another organisation or a project's copy (one answer for all); **409 `project-archived`** for an archived project (R-PRJ-05); **409 `locked-criteria-list`** with an error at `sourceConfigurationId` once a candidate has an assessment other than „Nicht eingeschätzt“ (R-PRJ-04; the check comes with the assessments, S6-18). No `If-Match` until API-03 (S6-20): of two assignments at once, the later wins | S6-12, D1 (a) |
| v2.54-2 | `GET /projects/{id}` and the answer of `PATCH /projects/{id}` carry **`criteriaList`**: `{ "id", "name", "releaseVersion" }` of the project's copy, or `null`. `name` is the name of the list it was copied from (`projects.detail.criteria.copyNote`). Assigning a list does not change the project's „last change“ | S6-12 |
| v2.54-3 | §8.10, R-PRJ-06, R-SAV-02: a project's copy is read (`GET /configurations/{id}` with **`procurementProjectId`**, `null` for an organisation list) and its criteria are changed (`PATCH …/criteria/{criterionRevisionId}`) like any list, and exported; `GET /configurations?organizationId=` does not list copies. Changing its selection, deleting it and copying it to the active release answer **409 `project-copy`**; so does creating a share link to it (R-SAV-04, TEN-08) | S6-12, D2 (a) |
| v2.54-4 | §8.6: new problem type **`project-copy`** (409) for an action that only an organisation list allows, asked of a project's copy; no screen offers these actions on a copy, so it has no UX key of its own and the client keeps its general text (owner decision S6-12 D2 (a)); 19 problem types | S6-12, D2 (a) |
| v2.54-5 | R-PRJ-05 and the copy: the server does not yet refuse a change to the criteria of an archived project's copy (Configurator does not see the project's status); S11 shows that copy read-only (S6-12b, D3 (a)). Open point of S6-12 | S6-12, D3 (a) |

#### Changes in v2.53 (2026-11-18)

Recorded in this file like v2.1 – v2.52; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-15 (`docs/sprints/sprint_06/S6-15_candidates_server.md`; owner decisions S6-15 1 (a) – 5 (a) of 2026-11-18; ARCHITECTURE C179). No acceptance criterion changes; the rows record how R-CAN-02 and R-CAN-05 are met on the server and what the UX copy still has to mark.

| # | Change | Source |
|---|---|---|
| v2.53-1 | §8.6: new problem type `test-status-conflict` (409, field error `testStatus`, extension `evidenceCount`) when the test status and the evidences do not fit — an evidence while the status is not „Ja“, or leaving „Ja“ while evidences exist; the client asks `candidate.evidence.list.statusChange` and repeats the change with `removeEvidences: true`, which removes the evidences in the same save. 20 problem types | S6-15, decision 3 (a) |
| v2.53-2 | §7.2: the private qualification note of an evidence („Ihre Notiz zur Qualifikation der prüfenden Stelle“) has at most 2 000 characters, like the other private notes | S6-15, decision 4 (a) |
| v2.53-3 | R-CAN-02 and R-CAN-05 on the server: a candidate needs only its name; vendor, website, functional summary, contacts and internal notes are optional. An evidence needs its kind, the procedure (with a catalog procedure) or its name (with „Andere Prüfung“), who tested and the date, which may not lie after today (Europe/Berlin, `errors.field.dateFuture` as in S55); version, report link and qualification note are optional. „At most one per procedure“ holds for the catalog procedures; a second evidence of one is 400 at `testTypeId` (`candidate.evidence.list.duplicate`). The UX copy marks none of the S33 fields and not `candidate.evidence.qualification` with „(optional)“ yet (open point for S6-16, S6-17) | S6-15, decision 2 (a) |
| v2.53-4 | R-CAN-02, name-match hint: no data yet. `CandidateProduct.SoftwareProductId` is stored and stays empty; the match against the directory's products and the link come with „Merken“ (R-CAN-01, M6), when the directory has product identities | S6-15, decision 1 (a) |
| v2.53-5 | R-PRJ-01: the project's „last change“ moves with a change of a candidate, its private section, its test status or an evidence | S6-15, decision 5 (a) |

#### Changes in v2.52 (2026-11-18)

Recorded in this file like v2.1 – v2.51; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-13 (`docs/sprints/sprint_06/S6-13_projects_s30_s31.md`; owner decisions S6-13 D1 (a), D2 (a), D3 (a) of 2026-11-18; ARCHITECTURE C178; UX copy v41 U162 – U168). No acceptance criterion changes; the rows record how R-PRJ-01, R-PRJ-02 and R-SHL-02 are met on the client.

| # | Change | Source |
|---|---|---|
| v2.52-1 | R-PRJ-01 is met: S30 at `/projekte` lists the projects of the organisation the header shows (TEN-01; loaded again after the switch, R-SHL-03) with name, „Stand“, „Produkte“ and „Zuletzt geändert“; „Sortieren nach“ „Zuletzt geändert“ (preselected) or „Name“; archived projects only with „Archivierte Projekte anzeigen“ (R-PRJ-05; the „new key“ of the criterion is `projects.filter.archived`); `common.loaded` after a load, `projects.shown` after the filter; `projects.empty`, and `projects.empty.archivedOnly` when every project is archived; without a membership `projects.needOrg` | S6-13, D2 (a) |
| v2.52-2 | R-PRJ-02, UI part: S31 asks for the name (≤ 120, checked as the server checks it), shows `projects.create.error.title` with `projects.create.error` or, for a 403 of the role, `projects.create.notAllowed`, and the confirmation notice for `email-unconfirmed` (SEC-10); success opens S32 and announces `projects.created`. „Projekt anlegen“ is offered to Editor and Owner only. The optional organisation list with `projects.create.criteria.hint` and its acceptance criterion („project copies of other projects are not offered“) come with the project copy of S6-12, which builds `PUT /projects/{id}/criteria-configuration` (decision D1 (a)) | S6-13, D1 (a) |
| v2.52-3 | R-SHL-02: „Projekte“ is built — between „Kriterien“ and „Produkte“, only with a membership, `aria-current="page"` on S30 and every page of a project, in the bar and in the compact menu; S32 is a placeholder (name, `projects.detail.meta`, `projects.archived.note`) until S6-14 | S6-13 |

#### Changes in v2.51 (2026-11-18)

Recorded in this file like v2.1 – v2.50; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-26 (`docs/sprints/sprint_06/S6-26_rate_limits.md`; issue #318, TD-60; owner decision O-S6-2 of 2026-11-18; ARCHITECTURE C177). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.51-1 | §7.3: three new 🔧 limits — sign-in 30 per 10 minutes per client IP and 10 per hour per e-mail address, organisation creation 5 per day per user. The sign-in is not limited like the password reset: 5 per hour per IP would lock out an office behind one shared address; the per-account lockout (R-AUTH-03) stays | S6-26, O-S6-2 |
| v2.51-2 | §8.8 `POST /auth/login`: every attempt with both fields counts for its address, also a successful one, and the address counts before it is looked up, so the **429** is the same for an address with and without an account; an attempt refused with 429 does not count towards the lockout | S6-26 |
| v2.51-3 | §8.9 `POST /organizations`: **429** after the 🔧 limit per user; a request refused with 403 `email-unconfirmed` does not count | S6-26 |

#### Changes in v2.50 (2026-11-18)

Recorded in this file like v2.1 – v2.49; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-05 (`docs/sprints/sprint_06/S6-05_mail_token_hygiene.md`; issues #382, #383, #381; owner decision O-S6-3 of 2026-11-18; ARCHITECTURE C174, C175). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.50-1 | §7.6 Delivery: each SMTP operation (connect, sign-in, send) waits at most **15 s 🔧** (`Email:Smtp:Timeout`), validated at startup; a stalled server ends the attempt like any failed one, so with the retry a request waits at most about twice the timeout | S6-05, O-S6-3 (TD-58) |
| v2.50-2 | §8.8: account tokens, used or not, are deleted within an hour of their expiry (`Account:Tokens:CleanupInterval`, an operations setting), like the invitations (decision S5-17 D7 (a)). A second click on a used confirmation link answers 204 until the link would have expired, and 400 at `token` after that | S6-05, task decision D1 (a) (TD-59) |

#### Changes in v2.49 (2026-11-18)

Recorded in this file like v2.1 – v2.48; SPEC_v3 stays the P1 version. Source: sprint 06 task S6-11 (`docs/sprints/sprint_06/S6-11_projects_server.md`; owner decisions S6-11 1 (a), 2 (a), 3 (a), 4 (a) of 2026-11-18; ARCHITECTURE C172). No acceptance criterion changes; the rows record how R-PRJ-01 and R-PRJ-05 are met on the server.

| # | Change | Source |
|---|---|---|
| v2.49-1 | §8.6: new problem type `project-archived` (409) for a change of an archived project that is more than a change of its status; its UX key is the existing `projects.archived.note`; 18 problem types | S6-11, decision 1 (a) |
| v2.49-2 | R-PRJ-05 on the server: „read-only for everyone“ means that an archived project changes nothing but its status, to „Laufend“ or „Abgeschlossen“; a change that names a name is refused with `project-archived`, also together with a status. No endpoint deletes a project (§3) | S6-11, decision 2 (a) |
| v2.49-3 | R-PRJ-01 on the server: the list holds every project of the organisation the route names, with status, number of products and last change, the most recently changed first; sorting by name or date and the filter „Archivierte Projekte anzeigen“ are S30's (as S14 sorts its lists) | S6-11, decision 3 (a) |

#### Changes in v2.48 (2026-11-17)

Recorded in this file like v2.1 – v2.47; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-30 (`docs/sprints/sprint_05/S5-30_session_warning.md`; owner decisions S5-30 D1 (b), D2 (a), D3 (b), D4 (a), Q1 (a), Q2 (a) of 2026-11-17; ARCHITECTURE C166). No acceptance criterion changes; the rows record how R-AUTH-06 and R-AUTH-07 are met and the cases their criteria leave open.

| # | Change | Source |
|---|---|---|
| v2.48-1 | R-AUTH-06 is met (A11Y-04 `active`): §8.8 records the warning as built — the probe before the warning and at the limit, the minutes once a minute, the absolute warning with „Schließen“ (focus) and „Jetzt abmelden“ | S5-30, D2 (a) |
| v2.48-2 | §8.8: when the warning is left until the limit and the session ended, the login overlay of R-AUTH-07 replaces the warning over the same page, without a request of the user | S5-30, D1 (b) |
| v2.48-3 | R-AUTH-07 completed (§8.8): the overlay calls the probe for a new antiforgery token before it opens; closing it reads the session again, so the user is signed out on the same page also in the header; another account than the one of the ended session gets no retry, the previous user's in-memory data goes, and the start page shows | S5-30, D3 (b) |

#### Changes in v2.47 (2026-11-17)

Recorded in this file like v2.1 – v2.46; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-29 (`docs/sprints/sprint_05/S5-29_session_hardening.md`; owner decisions S5-29 1a, 2a, 3a, 4a of 2026-11-17; ARCHITECTURE C165). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.47-1 | R-AUTH-05 is met on the server (SEC-07, SEC-08 `active`): §8.8 records the renewal on every request, the expiry headers and `POST /auth/session/extend` as built; a session ends when a limit is reached | S5-29 |
| v2.47-2 | §8.8: the probe serves `warningLeadSeconds` (🔧 `Session:WarningLead`, 5 minutes) for a signed-in user, so R-AUTH-06 needs no client setting (decision 2a); the client reads the expiry headers into its session state (decision 1a). The warning dialog of R-AUTH-06 follows with S5-30 | S5-29, decisions 1a, 2a |
| v2.47-3 | §8.8, §8.13: a completed password reset and an account deletion end the user's other sessions with their next request (R-AUTH-04, R-AUTH-10; SEC-08): the security stamp is checked on every request (🔧 `Session:SecurityStampValidationInterval`, decision 4a) | S5-29, decision 4a |
| v2.47-4 | §8.8: a signed-in read of the catalog is answered `no-store`, because the answer renews the session cookie; an anonymous read keeps the catalog's cache headers (`ARCH §9.6`; decision 3a) | S5-29, decision 3a |

#### Changes in v2.46 (2026-11-17)

Recorded in this file like v2.1 – v2.45; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-28b (`docs/sprints/sprint_05/S5-28b_account_s61_client.md`; owner decisions S5-28 1a, 5a, P2 (a), P3 (a) and S5-28b 1 – 3 of 2026-11-17; ARCHITECTURE C164). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.46-1 | R-AUTH-09 and R-AUTH-10 are met for what is built: S61 at `/konto` with the export download and the account deletion (§8.13); the parts of R-AUTH-10 on profiles, entries, reports and projects still join with their steps | S5-28b |
| v2.46-2 | §8.13: `GET /api/v1/account` (`{ email, emailConfirmed }`), which S61 reads for the notice `auth.confirm.required`; the screen as built; the request of the deletion stays without a body (decision P2 (a) confirmed) | S5-28b, decisions S5-28b 1, P2 (a) |
| v2.46-3 | The legacy `DELETE /api/Users` and the legacy profile page `/profile` are removed (O-S5-4) | S5-28b |

#### Changes in v2.45 (2026-11-17)

Recorded in this file like v2.1 – v2.44; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-28a (`docs/sprints/sprint_05/S5-28a_account_deletion_server.md`; owner decisions S5-28 1a, 2a, 3, 4, 5a, 6a and P1 – P3 of 2026-11-17; ARCHITECTURE C163). No acceptance criterion changes; the contracts fill in what R-AUTH-10 left to them.

| # | Change | Source |
|---|---|---|
| v2.45-1 | New §8.13: `DELETE /api/v1/account` with its answers, what it deletes now and what joins with later steps (R-AUTH-10). S61 gets no change of e-mail address or password (decision 1a): a password is changed through „Passwort vergessen?“ (S03), and no requirement asks for a change of the address | S5-28a, decisions 1a, 2a, 3, 4, P2 (a) |
| v2.45-2 | §8.6: new problem type `sole-owner` (409) with the extension `organizations`, shown as `account.delete.soleOwner` once per organisation (decision 6a) | S5-28a, decision 6a |
| v2.45-3 | §8.10: `DELETE /configurations/{id}` deletes the list's share links too; §8.9: an organisation ends with the account of its only member (§8.13) | S5-28a; S5-23 R5 |

#### Changes in v2.44 (2026-11-17)

Recorded in this file like v2.1 – v2.43; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-26 (`docs/sprints/sprint_05/S5-26_settings_s60.md`; owner decisions S5-26 D1 (a), D2 (a) of 2026-11-17; ARCHITECTURE C162).

| # | Change | Source |
|---|---|---|
| v2.44-1 | R-SET-01 is met with S60 at `/einstellungen` (signed in only, „Einstellungen“ in the menu „Konto“): „Sprache“ offers only „Deutsch“, chosen (`settings.language.de`, UX copy v37 U157, decision D1 (a)); „Erscheinungsbild“ and „Bewegung und Animationen“ change the settings of §8.12; „Kontrast“ offers only „Wie im Betriebssystem eingestellt“ until H2 (R-SET-04). A choice takes effect without reload, is saved with `PUT /api/v1/account/preferences` and announces `settings.saved`; there is no save button (Handoff §5.3) | S5-26, D1 (a) |
| v2.44-2 | A failed save shows the system states of the error interceptor (offline notice, S80, snackbar of the problem type) and no error summary, because S60 has no field that can be wrong; the choice stays applied for the session and is saved with the next change (decision D2 (a)). S60 reads the settings again when it opens; a failed read shows the S80 server text in place | S5-26, D2 (a) |

#### Changes in v2.43 (2026-11-17)

Recorded in this file like v2.1 – v2.42; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-25b (`docs/sprints/sprint_05/S5-25b_user_preferences_client.md`; owner decisions S5-25 1a, 2a, 3 (i) of 2026-11-16; ARCHITECTURE C161).

| # | Change | Source |
|---|---|---|
| v2.43-1 | R-SET-02 and the persistence of R-SET-01 are built on the client: after the sign-in the client reads the settings of §8.12 and applies an explicit appearance, reduced motion or high contrast over the system; without a session, and after „Abmelden“, everything follows `prefers-color-scheme`, `prefers-reduced-motion` and `prefers-contrast` (decision 3 (i)), also when they change while the page is open; nothing is kept in browser storage, and blocked storage breaks nothing (A11Y-06, A11Y-08) | S5-25b |
| v2.43-2 | The legacy settings page `/settings` with its language switch is removed before S60 (decision 2a): until S5-26 builds S60 at `/einstellungen`, the menus have no „Einstellungen“ and the settings change only through §8.12. The UI language is German (R-SET-01, SD12) | S5-25b |

#### Changes in v2.42 (2026-11-16)

Recorded in this file like v2.1 – v2.41; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-25a (`docs/sprints/sprint_05/S5-25a_user_preferences_server.md`; owner decisions S5-25 1a, 3 (System/High, (i)), 4 of 2026-11-16; ARCHITECTURE C160).

| # | Change | Source |
|---|---|---|
| v2.42-1 | §8.12 (new): `GET` / `PUT /api/v1/account/preferences` — the four settings of R-SET-01 spelled `language` `de`, `appearance` `system` / `light` / `dark`, `motion` `system` / `reduced`, `contrast` `system` / `high`; the defaults (`de`, `system`) for a user who never saved any; the PUT replaces all four, `high` contrast is refused until H2 (decision 3, R-SET-04); a sign-in, no confirmed address, no rate limit | S5-25a |
| v2.42-2 | §8.4: `account.preferences` is `{ language, appearance, motion, contrast }` with the effective values in the spelling of §8.12 — the defaults for a user who never saved any, never `null` (decision 4); `formatVersion` stays 1 | S5-25a |

#### Changes in v2.41 (2026-11-16)

Recorded in this file like v2.1 – v2.40; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-24 (`docs/sprints/sprint_05/S5-24_share_s15_s16.md`; owner decisions S5-24 1a – 6a, A (a), B (a) of 2026-11-16; ARCHITECTURE C159).

| # | Change | Source |
|---|---|---|
| v2.41-1 | §8.10: `GET /configurations/{id}/share-links` answers `{ expiry: { earliest, default, latest }, links: [ { id, createdAt, expiresAt, expiresOn } ] }` — the dates (`yyyy-MM-dd`) a new link may end on today, counted by the server in its time zone, and each link's chosen last day. SD15: the default of 90 days is 🔧 `ShareLinks:DefaultExpiryDays` (decision S5-24 1a, A (a)) | S5-24 |
| v2.41-2 | R-SAV-04: the client part is built — „Freigabelink erstellen“ on a saved list for Editor and Owner, also of an older release (decision 2a); S15 with the S13 dialog rules, „Gültig bis“ as the browser's date field with the server's default and limits (decision B (a)), the created link shown once in a read-only field with „Link kopieren“ while the dialog stays open (decision 5a), the active links with „Link ungültig machen“, which revokes at once (decision 3a); texts UX copy v36 U150 – U156 | S5-24 |
| v2.41-3 | R-SAV-05: S16 is built at `/geteilt/:token` without an account — the read-only mode of a saved list without filter row (decision 6a), the header as the session is (decision 4a), „Link nicht mehr gültig“ for any 404. A token of the right length that is no Base64url answers 404 like every malformed token (it answered 500) | S5-24 |

#### Changes in v2.40 (2026-11-16)

Recorded in this file like v2.1 – v2.39; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-23 (`docs/sprints/sprint_05/S5-23_share_links_api.md`; owner decisions S5-23 1a – 4a, 5 – 9 and a of 2026-11-16; ARCHITECTURE C158).

| # | Change | Source |
|---|---|---|
| v2.40-1 | §8.5: the shared list has the shape of `GET /configurations/{id}` (§8.10) without `id`, `organizationId`, `createdAt` and `modifiedAt`, plus `expiresAt`: `{ name, releaseVersion, expiresAt, selection, criteria }`; the criteria texts come from `GET /catalog/criteria` of the release, as for S11 (decision S5-23 a; replaces the earlier shape with the texts of §8.2) | S5-23 |
| v2.40-2 | §8.10: the share links of a list — create with an expiry date, list the active ones, revoke — for Editor and Owner (decision S5-23 4a), creating and revoking with a confirmed address (SEC-10; decision S5-23 3a). R-SAV-04, SD15: the date names the last day the link works, from tomorrow to today plus one year (🔧 `ShareLinks:MaxExpiryMonths`), both counted in Europe/Berlin; the link ends at the following midnight there (decision S5-23 2a) | S5-23 |
| v2.40-3 | R-SAV-05, R-SAV-06: a link of a deleted list answers 404 like an unknown, revoked or expired one (decision S5-23 8). The token is part of the link's path; the server's logs and the client's access log keep the path with the token masked (decision S5-23 1a) | S5-23 |
| v2.40-4 | §7.3 unchanged: creating a link and the anonymous read have no rate limit, the token has 32 random bytes (decision S5-23 7) | S5-23 |

#### Changes in v2.39 (2026-11-16)

Recorded in this file like v2.1 – v2.38; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-22 (`docs/sprints/sprint_05/S5-22_saved_list_debt.md`; owner decisions S5-22 1a, 2a, 3b and 4 of 2026-11-16; ARCHITECTURE C157; TECH_DEBT TD-40, TD-45).

| # | Change | Source |
|---|---|---|
| v2.39-1 | §8.11 new: `GET /api/v1/configurator/settings` serves the 🔧 weight range `Configurator:PriorityWeight` to every client, signed in or not; the client keeps no copy of it any more (decision S5-22 1a). R-LST-03 names it | S5-22, TD-45 |
| v2.39-2 | R-LST-11: a note over 1 000 characters (§7.2) leads to the note — S13 names the first such criterion (`criteria.export.noteTooLong`) and „Zur Notiz“ (`criteria.export.toNote`) opens its note with the focus in it; no request is sent. The same on a saved list, whose too-long note is never stored (decision S5-22 2a; UX copy v35 U148, U149) | S5-22, TD-40 |
| v2.39-3 | R-LST-10: S11 shows `criteria.list.unsaved` under the counter of the action bar, signed in or not; a saved list does not, because it saves each change. `criteria.list.draftNote` stays for signed-out users only, its wording unchanged (decision S5-22 4; O-S4-54) | S5-22 |
| v2.39-4 | §7.3 unchanged; every answer below `/api/v1` without a `Cache-Control` of its own carries `no-store` (TEN-04 workspace part; decision S5-22 3b; ARCHITECTURE §9.6) | S5-22 |

#### Changes in v2.38 (2026-11-16)

Recorded in this file like v2.1 – v2.37; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-21b (`docs/sprints/sprint_05/S5-21b_edit_delete_client.md`; owner decisions S5-21b 1a – 6a of 2026-11-16; ARCHITECTURE C156).

| # | Change | Source |
|---|---|---|
| v2.38-1 | R-SAV-03: the client part is built — on a saved list Editor and Owner change include/exclude, priority, weight and note as on S11; every change is saved at once, a note after a pause in typing; a change the server does not save is undone and the general error shown (decision S5-21b 1a). „Auswahl ändern“ opens S10 at `/kriterienlisten/:id/auswahl` with the list's selection, apart from the draft, which stays as it was; „Abbrechen“ leads back without a change; the decisions that leave with the old selection are shown and announced (`criteria.list.selectionChanged.dropped`, UX copy v34 U145) (decision S5-21b 2a, 3a) | S5-21b |
| v2.38-2 | R-SAV-02, R-LST-12: a Reader sees a saved list read only with the filter row and „Liste exportieren“ (decision S5-21b 6a); S13 exports the stored list under its own release | S5-21b |
| v2.38-3 | R-LST-14: `criteria.list.olderRelease` and „Neue Liste mit derselben Auswahl“ show for Editor and Owner only (decision S5-21b 5b); the copy opens with `criteria.list.copy.done` and, where applicable, `.dropped` and `.notCarried` as one info notice, also announced | S5-21b |
| v2.38-4 | R-SAV-06: „Liste löschen“ on S14 with each list for Editor and Owner (decision S5-21 7a), confirmation `criteria.saved.delete.*`, then `criteria.saved.deleted` announced and the focus on the H1 | S5-21b |
| v2.38-5 | CAT-08 on screen: `criteria.priority.overridden` and `.weight` say „Geändert. Empfohlen war: …“ instead of „Von Ihnen geändert“ (UX copy v34 U146, decision S5-21b 4a); `criteria.list.copy.notCarried` names the remaining selection as a reason too (U147) | S5-21b |
| v2.38-6 | J1 (TESTING §5.4) is complete with the file comparison of the draft and the saved list (EXP-06); with it the M3 exit criterion. The current-versions line names `ARCHITECTURE_v70.md`, `TESTING_v78.md` and `ux_copy_procureaccess_v34.md` | S5-21b |

#### Changes in v2.37 (2026-11-16)

Recorded in this file like v2.1 – v2.36; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-21a (`docs/sprints/sprint_05/S5-21a_edit_delete_server.md`; owner decisions S5-21 1a – 8b and a of 2026-11-16, listed there; ARCHITECTURE C155).

| # | Change | Source |
|---|---|---|
| v2.37-1 | §8.10: the changes of a saved list — `PATCH /configurations/{id}/criteria/{criterionRevisionId}` (R-SAV-03), `PUT /configurations/{id}/selection` („Auswahl ändern“, R-SAV-03; owner decision S5-21 3a), `DELETE /configurations/{id}` (R-SAV-06), `POST /configurations/{id}/copies` (R-LST-14, D6) — and the saved export `POST /configurations/{id}/exports` (R-LST-12) with their values, answers and errors | S5-21a |
| v2.37-2 | R-SAV-03: the acceptance criterion „shared workspace resources use ETag/If-Match (API-03); conflict → S37“ applies to saved lists from migration step 5 (owner decision S5-21 2a); until then the last change of a decision wins. A list of an older release keeps its criteria editable, its selection not: „Auswahl ändern“ is for a list on the active release, an older one is copied (owner decision S5-21 5a). The decisions a selection change drops are named in the answer (owner decision S5-21 4a; their UX text comes with S5-21b) | S5-21a |
| v2.37-3 | R-LST-14, CAT-22: the copy keeps the list's name (owner decision S5-21 6a); a weight without a chosen level is kept as „B chosen“ when the new recommendation is not B (owner decision S5-21 a); `criteria.list.copy.notCarried` names only criteria with a decision (excluded, level, weight or note) | S5-21a |
| v2.37-4 | §8.3: the slug of a saved list's name stands after „Kriterien“: `ProcureAccess_Kriterien_<slug>_<release>_<YYYY-MM-DD>` — German umlauts and ß spelled out, accents dropped, every other character a hyphen, repeated hyphens merged, none at either end, at most 50 characters, case kept; left out when nothing is left (rule confirmed by the owner, S5-21a) | S5-21a |
| v2.37-5 | R-LST-12: every member of the list's organisation may export it, Readers too (owner, S5-21a); changing, deleting and copying need Editor and a confirmed address (SEC-10) like saving | S5-21a |
| v2.37-6 | The current-versions line names `ARCHITECTURE_v69.md` and `TESTING_v77.md` | S5-21a |

#### Changes in v2.36 (2026-11-16)

Recorded in this file like v2.1 – v2.35; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-20b (`docs/sprints/sprint_05/S5-20b_save_client.md`; owner decisions S5-20 2a – 7a and S5-20b 1a – 4a of 2026-11-16). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.36-1 | R-SAV-01: the client part is built — „Liste speichern“ on S11 (signed out S01 with `auth.login.reasonSave`, afterwards S11 shows `auth.login.draftKept` until the list is saved or S11 is left, decision S5-20b 1a; without a membership `criteria.save.needOrg` to S20, decision S5-20b 3a; hidden for a Reader), S12 with name, hint and organisation note and its errors (UX copy v33 U143), and after saving the saved list with the draft dropped (decision S5-20 4a) | S5-20b |
| v2.36-2 | R-SAV-02: S14 at `/kriterienlisten` (organisation lists of the active organisation, „Sortieren nach“ „Zuletzt geändert“ or „Name“ in every width, decision S5-20b 2a; results announced; name, date, catalog version, no creator, decision S5-20 3a) reached from „Kriterienlisten“ in the menu „Konto“ (decision S5-20b 4a, U140); a saved list opens as S11 read only with its name as H1 (decision S5-20 5a) until S5-21 makes it editable | S5-20b |
| v2.36-3 | v2.31-3 (R-SHL-03): the saved lists read the active organisation since S5-20b, not S5-21; their switch test is TESTING V251 | S5-20b |
| v2.36-4 | The current-versions line names `ARCHITECTURE_v68.md`, `TESTING_v76.md` and `ux_copy_procureaccess_v33.md` (U140 – U144, drafted for the owner's review, decision S5-20 3a) | S5-20b |

#### Changes in v2.35 (2026-11-16)

Recorded in this file like v2.1 – v2.34; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-20a (`docs/sprints/sprint_05/S5-20a_save_server.md`; owner decisions S5-20 1a, 3a, 7a, A (a′) and B (a) of 2026-11-16). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.35-1 | New §8.10: the saved-list endpoints — `POST /configurations` (the draft in the shape of the anonymous export, with organisation and name), `GET /configurations/{id}` and `GET /configurations?organizationId=` for S14 — with their values, answers and errors; the organisation is named in the body or the query (decision B (a)); a saved list shows no creator (decision 3a) | S5-20a |
| v2.35-2 | R-SAV-01, R-SAV-02: the server part is built (ARCHITECTURE C153); the screens S12 and S14 and the J1 save follow with S5-20b, the file comparison of J1 with S5-21 (decision 7a). The save request has the anonymous export's body limit (§7.2: ≤ 1 MB, the criteria array ≤ the criteria of the release); §7.3 sets no rate limit for saving | S5-20a |
| v2.35-3 | §8.2 / CAT-18: an inactive use case is accepted by the criteria endpoint and the anonymous export, but a new saved list refuses it (400 `validation` at `selection.useCaseTemplateId`) | S5-20a |
| v2.35-4 | The current-versions line names `ARCHITECTURE_v67.md` and `TESTING_v75.md` | S5-20a |

#### Changes in v2.34 (2026-11-16)

Recorded in this file like v2.1 – v2.33; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-19 (`docs/sprints/sprint_05/S5-19_configurator_persistence.md`; owner decisions S5-19 1a – 4 of 2026-11-16).

| # | Change | Source |
|---|---|---|
| v2.34-1 | §8.4: `createdByMe.criteriaLists` is filled. An entry is `{ name, organization, release, createdAt, selection { useCase, appTypes[], productParts[], testTypes[] }, criteria [ { number, title, isIncluded, recommendedLevel, effectiveLevel, weight, note } ] }` — the selection by the names of its values, every criterion of the selection in list order, levels as `A`, `B`, `Info`, no ids and no long catalog texts. It holds the lists of the organisations the user still belongs to | S5-19, decision 4 |
| v2.34-2 | R-LST-12, R-SAV-01 – R-SAV-03: the persistence of saved lists and the export source of saved lists are built (CAT-08, EXP-06; ARCHITECTURE C152); their endpoints follow with S5-20 (save, read, list) and S5-21 (edit, delete, saved export). The current-versions line names `ARCHITECTURE_v66.md` and `TESTING_v74.md` | S5-19, decision 3a |

#### Changes in v2.33 (2026-11-16)

Recorded in this file like v2.1 – v2.32; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-27 (`docs/sprints/sprint_05/S5-27_personal_data_export.md`; owner decisions S5-27 1a – 4a of 2026-11-16).

| # | Change | Source |
|---|---|---|
| v2.33-1 | §8.4: the export is built with the full shape and `formatVersion` 1; sections whose data a later task builds are empty arrays, `account.preferences` is `null` until `UserPreferences` exist (S5-25), and each of those tasks fills its section without a new format version. `account.createdAt` is `null` for accounts created before S5-27. Spellings: `memberships[].role` `owner` / `editor` / `reader`, `since` the acceptance of the membership; `contributorProfiles[].kind` `individual` / `institution` / `vendor` / `auditor`. The file carries no ids. Needs a sign-in, not a confirmed address | S5-27, decisions 1a, 2a |
| v2.33-2 | §8.4: only what §8.4 lists — the legacy proposals a user made and open invitations to the user's address are not part of the export (decision 3a); §7.3 sets no rate limit for the export (decision 4a) | S5-27, decisions 3a, 4a |
| v2.33-3 | R-AUTH-09: the server part is built (`GET /api/v1/account/export`, PRV-07 account part, ARCHITECTURE C151); the download on S61 follows with S5-28. The current-versions line names `ARCHITECTURE_v65.md` and `TESTING_v73.md` | S5-27 |

#### Changes in v2.32 (2026-11-16)

Recorded in this file like v2.1 – v2.31; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-10 (`docs/sprints/sprint_05/S5-10_legacy_auth_cleanup.md`; owner decisions O-S5-4, S5-10 2a and 3a of 2026-11-16).

| # | Change | Source |
|---|---|---|
| v2.32-1 | The current-versions line names `ARCHITECTURE_v64.md` and `TESTING_v72.md`; the legacy account actions answer Problem Details or are removed, so API-01 holds for the identity endpoints (ARCHITECTURE C150). No requirement changes | S5-10 |

#### Changes in v2.31 (2026-11-16)

Recorded in this file like v2.1 – v2.30; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-18 (`docs/sprints/sprint_05/S5-18_header_states_org_switch.md`; owner decisions S5-18 1a – 4a of 2026-11-16). The acceptance criteria of R-SHL-02 and R-SHL-03 stay; v2.31-2 and v2.31-3 record which parts wait for the screens they name

| # | Change | Source |
|---|---|---|
| v2.31-1 | §8.9: **`GET /organizations`** — the signed-in user's organisations with the user's role in each, for the header's organisation display and switch | S5-18, decision 4a default |
| v2.31-2 | R-SHL-02: the header states SignedIn and SignedInNoOrg are built (organisation display only with a membership; menu „Konto“ with „Konto“, „Organisation“, „Einstellungen“, „Abmelden“; the same entries flat in the compact menu). „Projekte“ comes with the projects screens of the workspace step, which it links (decision 1a). „Organisation“ opens S21 of the active organisation, without a membership S20 (decision 2a; UX copy v32 U138) | S5-18, decisions 1a, 2a |
| v2.31-3 | R-SHL-03: the switch is built — with more than one membership a menu button „Organisation: {{name}}“ whose menu `shell.org.switch` lists the organisations by name (UX copy v32 U139); below 600 px a list in the compact menu. „Persists for the session“ means in memory until a reload or a new sign-in, which start again from the first organisation by name (decision 3a: no browser storage, no server state). „The current page reloads its data“: S21 opens for the chosen organisation; lists, projects and the compare select read the active organisation when they are built — the saved lists in S5-21, the projects in the workspace step, the compare select in the directory step — and their switch test against TEN-01 comes with them (decision 4a; TESTING V232) | S5-18, decisions 3a, 4a |
| v2.31-4 | The current-versions line names `ARCHITECTURE_v63.md`, `TESTING_v71.md` and `ux_copy_procureaccess_v32.md` (U138–U139, confirmed by the owner on 2026-11-16) | S5-18 |

#### Changes in v2.30 (2026-11-15)

Recorded in this file like v2.1 – v2.29; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-17b (`docs/sprints/sprint_05/S5-17b_invitations_client.md`; owner decisions S5-17 D2 (a), S5-17b 1 (a), 2 of 2026-11-15). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.30-1 | §8.9: the invitation screens — on S21 the open invitations and the invite form for Owners (no preselected role, decision S5-17b 1 (a)), and the page of the link at `/organisation/einladung` with its states (signed out, invited address, other address, unconfirmed address, no longer valid) | S5-17b |
| v2.30-2 | The current-versions line names `ARCHITECTURE_v62.md`, `TESTING_v69.md` and `ux_copy_procureaccess_v31.md` (U133–U137, drafted for the owner's review; v30 confirmed, decision S5-17b 2); SEC-10 has its E2E accept case (ARCHITECTURE C148) | S5-17b |

#### Changes in v2.29 (2026-11-15)

Recorded in this file like v2.1 – v2.28; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-17a (`docs/sprints/sprint_05/S5-17a_invitations_server.md`; owner decisions S5-17 D1–D8 (a) and the mismatch answer (a) of 2026-11-15). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.29-1 | §8.6: new problem type `invitation-mismatch` (403, extension `invitedEmail`) when the signed-in account's address is not the invited one (R-ORG-02 „clear message“), shown as `org.invite.mismatch` | S5-17a |
| v2.29-2 | §8.9: the invitation endpoints of R-ORG-02 and R-ORG-03 — inviting (a new invitation replaces the open one of the same address, a member's address is refused, decision D3 (a)), the pending list for Owners only (D4 (a)), revoking, the read of a link without sign-in (D5 (a)) and accepting (confirmed address first, D6 (a); a member's second click answers the organisation, D7 (a)) — with their values and answers; the rate limit „invitation“ of §7.3 is its own counter per user (D8 (a)) | S5-17a |
| v2.29-3 | The current-versions line names `ARCHITECTURE_v61.md` and `TESTING_v68.md`; SEC-11 is complete with the invitation tokens, SEC-10 has its accept case (ARCHITECTURE C147) | S5-17a |

#### Changes in v2.28 (2026-11-15)

Recorded in this file like v2.1 – v2.27; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-16b (`docs/sprints/sprint_05/S5-16b_organisation_s20_s21.md`; owner decisions S5-16 5a – 7a of 2026-11-15). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.28-1 | §8.9: the screens S20 and S21 as built — routes, the confirmation notice on S20, the role select, removal and leaving with a confirmation, the last-Owner notice; no menu entry before R-SHL-02/03 (S5-18, decision 6a) | S5-16b |
| v2.28-2 | The current-versions line names `ARCHITECTURE_v60.md`, `TESTING_v67.md` and `ux_copy_procureaccess_v30.md` (U125–U132, drafted for the owner's review, decision 5a) | S5-16b |

#### Changes in v2.27 (2026-11-15)

Recorded in this file like v2.1 – v2.26; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-16a (`docs/sprints/sprint_05/S5-16a_organisation_server.md`; owner decisions S5-16 1a – 4a of 2026-11-15). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.27-1 | §8.6: new problem type `last-owner` (409) for a role change, a removal or a leaving that would leave an organisation without an Owner (R-ORG-03, R-ORG-04; TEN-11), shown as `org.members.lastOwner`; `conflict` stays the concurrent-edit type of API-03 with `editorDisplayName` and the dialog S37 (decision 3a) | S5-16a |
| v2.27-2 | New §8.9: the organisation endpoints of R-ORG-01, R-ORG-03 and R-ORG-04 (create, members, role change, removal and leaving) with their values and answers; revoking an invitation moves to S5-17 with the invitations (decision 2a) | S5-16a |
| v2.27-3 | The current-versions line names `ARCHITECTURE_v59.md` and `TESTING_v66.md`; TEN-11 is active for its organisation part (ARCHITECTURE C145) | S5-16a |

#### Changes in v2.26 (2026-11-15)

| # | Change | Source |
|---|---|---|
| v2.26-1 | The current-versions line names `ARCHITECTURE_v58.md` and `TESTING_v65.md`; of R-ORG-05's invariants TEN-01, TEN-02 and TEN-05 (skeleton) are active (ARCHITECTURE C144) | S5-15 |

#### Changes in v2.25 (2026-11-15)

Recorded in this file like v2.1 – v2.24; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-14 (`docs/sprints/sprint_05/S5-14_e2e_users_account_journey.md`; E2E users and journey J8, test infrastructure only). No requirement or acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.25-1 | The current-versions line names `ARCHITECTURE_v57.md` and `TESTING_v64.md` | S5-14 |

#### Changes in v2.24 (2026-11-14)

Recorded in this file like v2.1 – v2.23; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-13b (`docs/sprints/sprint_05/S5-13b_password_reset_client.md`; owner decisions S5-13 4 (a), S5-13b 1 (a), 2 (a) of 2026-11-14). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.24-1 | §8.8 antiforgery: the legacy `forgot-password` and `reset-password` are gone, so the anonymous export is the only exemption | S5-13b, decision 4 (a) |
| v2.24-2 | §8.8 screens: S03 at `/passwort` and `/passwort/neu` in place of the page; the new-password step takes the token out of the address and sends it with the new password; „Passwort vergessen?“ opens S03 in place on S01 and in a new tab from the login overlay; S01's error summary adds the fixed lockout note to every refused sign-in (R-AUTH-03, R-AUTH-04) | S5-13b, decisions 1 (a), 2 (a) |
| v2.24-3 | The current-versions line names `ARCHITECTURE_v56.md`, `TESTING_v63.md` and `ux_copy_procureaccess_v29.md` | S5-13b |

#### Changes in v2.23 (2026-11-14)

Recorded in this file like v2.1 – v2.22; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-13a (`docs/sprints/sprint_05/S5-13a_password_reset_lockout_server.md`; owner decisions S5-13 1–5 (a) and S5-13a (a) of 2026-11-14; S5-13 split into S5-13a server and S5-13b client). One acceptance criterion changes (R-AUTH-03, the lockout hint); the contracts fill in what R-AUTH-04 left to them.

| # | Change | Source |
|---|---|---|
| v2.23-1 | R-AUTH-03: a locked account answers the sign-in like a wrong password, and S01 shows a fixed lockout note with every refused sign-in instead of `auth.login.locked` with the minutes left, so no answer tells that an address has an account; §13 #319 closed | S5-13, decision 1 (a), #319 |
| v2.23-2 | §8.8: `POST /auth/password-reset` (200 `{ validHours }` for every well-formed address, the e-mail sent in the background so a known address answers as fast as an unknown one; any non-deleted account gets a link, confirmed or not) and `POST /auth/password-reset/complete` (password checked before the link is used; success confirms the address, ends a lockout and the other reset links, and changes the security stamp, so the other sessions end at its next check — the immediate end is SEC-08, S5-29) (R-AUTH-04) | S5-13a, decisions 2 (a), 3 (a), S5-13a (a) |
| v2.23-3 | §8.8 `POST /auth/login`: the lockout values are 🔧 settings (5 attempts, 15 minutes) | S5-13a |
| v2.23-4 | The current-versions line names `ARCHITECTURE_v55.md` and `TESTING_v62.md` | S5-13a |

#### Changes in v2.22 (2026-11-14)

Recorded in this file like v2.1 – v2.21; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-12b (`docs/sprints/sprint_05/S5-12b_registration_client.md`; owner decisions S5-12b 1 (a), 2 (a), 3 (a) of 2026-11-14). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.22-1 | §8.8 antiforgery: the legacy `signUp` is gone, so the exemptions are the anonymous export and, until S5-10/S5-13, `forgot-password` and `reset-password` | S5-12b, decision 3 (a) |
| v2.22-2 | §8.8 screens: S02 at `/registrieren` in place of the page, the confirmation page takes the token out of the address before it redeems it and shows its result like S80; the notice `auth.confirm.required` with „erneut senden“ is shown by the gated screens, the first in S5-16 (R-AUTH-01, R-AUTH-02) | S5-12b, decision 1 (a) |
| v2.22-3 | The current-versions line names `ARCHITECTURE_v54.md` and `TESTING_v61.md` | S5-12b |

#### Changes in v2.21 (2026-11-14)

Recorded in this file like v2.1 – v2.20; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-12a (`docs/sprints/sprint_05/S5-12a_registration_server.md`; issue #301; owner decisions O-S5-3 (a) and S5-12 2–5 of 2026-11-14). No acceptance criterion changes; the contracts fill in what R-AUTH-01 and R-AUTH-02 left to them.

| # | Change | Source |
|---|---|---|
| v2.21-1 | §8.8: contracts of `POST /auth/register`, `POST /auth/confirm-email` and `POST /auth/confirm-email/resend` | S5-12a, decisions 4 (a), 4 (b), 5 (a) |
| v2.21-2 | §8.6: new problem type `email-delivery` (503; `errors.email.sendFailed`, UX copy U119) for an e-mail that could not be sent while the action is kept (§7.6) | S5-12a, decision 4 (a) |
| v2.21-3 | The current-versions line names `ARCHITECTURE_v53.md`, `TESTING_v60.md` and UX copy v28 (texts of S02 and the confirmation pages, U113–U119) | S5-12a, decision 2 |

#### Changes in v2.20 (2026-11-14)

Recorded in this file like v2.1 – v2.19; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-11 (`docs/sprints/sprint_05/S5-11_email_sender.md`; issue #302; owner decisions S5-11 1 (A: plain text and HTML, as §7.6 already said), 2a, 3a, 4a, 2026-11-14). No acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.20-1 | §7.6 Provider: the setting `Email__Smtp__Security`, and outside Development and E2E the API refuses to start without SMTP credentials or without TLS | S5-11, decision 4a |
| v2.20-2 | §7.6 Code: the texts are the UX copy's `email.*` keys; the HTML part is built from the same text with the message's link as its only link and no image or style | S5-11, decisions 1 (A), 2a |
| v2.20-3 | §7.6 Delivery: the failure notice is `errors.email.sendFailed` (UX copy U72); an address SMTP cannot use counts as a failed send. Sender: `Email__DisplayName`. Environments: the compose overrides that hold Mailpit | S5-11 |
| v2.20-4 | The current-versions line names `ARCHITECTURE_v52.md` and `TESTING_v59.md` | S5-11 |

#### Changes in v2.19 (2026-11-14)

Recorded in this file like v2.1 – v2.18; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-09 (`docs/sprints/sprint_05/S5-09_login_s01_overlay.md`; issues #170, #319; owner decisions S5-09 1 (a), 2 (a), 3, „Passwort vergessen?“ (a), 2026-11-14). No acceptance criterion changes; the lockout hint of R-AUTH-03 waits for its decision with the lockout itself (S5-13).

| # | Change | Source |
|---|---|---|
| v2.19-1 | R-AUTH-03: how the client shows the lockout hint is an open question (§13 #319), decided with the lockout of S5-13; until then S01 shows `auth.login.error.invalid` for every refused sign-in | S5-09, decision 1 (a), #319 |
| v2.19-2 | §8.8 client paragraph: S01 shows in `main` of the shell in place of the page, which stays alive; the overlay uses the S01 form; sign-out clears the in-memory state and opens the start page with the focus on its H1 (R-AUTH-03, R-AUTH-07, R-AUTH-08) | S5-09, decision 2 (a) |
| v2.19-3 | The current-versions line names `ARCHITECTURE_v51.md` and UX copy v27 (`pageTitle.login`, U112) | S5-09, decision 3 |

#### Changes in v2.18 (2026-11-13)

Recorded in this file like v2.1 – v2.17; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-08 (`docs/sprints/sprint_05/S5-08_session_client.md`; issues #317, #320; owner decisions S5-08 1–5, all (a)). No requirement changes: §8.8 records the probe's `permissions`, the shorter antiforgery exemption list and the client behaviour as built (R-AUTH-05, R-AUTH-07).

| # | Change | Source |
|---|---|---|
| v2.18-1 | §8.8: `user` of the probe carries `permissions`; the shape is the contract record of `IdentityAccess.Contracts` | S5-08, decision 3 (a), #320 |
| v2.18-2 | §8.8: no Bearer exemption any more; the client paragraph (probe at start, overlay and retry on 401, dev server behind a proxy) | S5-08, decisions 1 (a), 4 (a), #317 |
| v2.18-3 | The current-versions line names `ARCHITECTURE_v50.md` and `TESTING_v58.md` | S5-08 |

#### Changes in v2.17 (2026-11-13)

Recorded in this file like v2.1 – v2.15; SPEC_v3 stays the P1 version. Source: sprint 05 task S5-05 (`docs/sprints/sprint_05/S5-05_documentation_session.md`, issue #313, `TECH_DEBT_v4.md` TD-50; owner decision D1 (a) of 2026-11-13). No requirement or acceptance criterion changes.

| # | Change | Source |
|---|---|---|
| v2.17-1 | The current-versions line names `ARCHITECTURE_v49.md`, `TESTING_v57.md`, UX copy v26, Handoff 1.25 and Figma mapping 1.24 (it was the line of v2.7) | S5-05, TD-50, D1 (a) |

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
| FA-18 | P1 outline: moderation, conformance-report upload, advice note, external directories | all | S90 | – | ✓ | P1 | 7 |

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
| R-AUTH-07 | P0 | Login overlay after 401 (`ARCH §8.3`) | **Given** an expired session and unsaved input **When** the user triggers a request **Then** the overlay opens without navigation, after sign-in the request is retried, the input is still there and `shell.session.restored` is announced · closing the overlay leaves the user signed out on the same page · J5 · *v2.88 (S8-05):* another account signed in in another tab ends the page with the notice `shell.session.otherAccount` (`ARCH` C225) |
| R-AUTH-08 | P0 | Sign-out (`shell.nav.logout`) | ☐ cookie cleared, new antiforgery token, in-memory stores cleared (except the anonymous configurator draft is also cleared) ☐ focus to H1 of the start page |
| R-AUTH-09 | P0 | Personal data export S61 (SD14) as JSON (§8.4) | ☐ download contains only the user's own data as defined in §8.4 (PRV-07) ☐ generated synchronously, `Cache-Control: no-store` ☐ never contains other users' identities or `UserContributorLink` beyond the user's own profiles · *v2.105 (S8-24): `contributions` built, the criteria met in full* |
| R-AUTH-10 | P0 | Account deletion S61 (`account.delete.*`) ⚖️ | **Given** a user who is the only Owner of an organisation with other members **When** they delete the account **Then** deletion is refused with a message naming the organisation (`account.delete.soleOwner`) until ownership is transferred · **Given** any other user **When** they confirm with their e-mail address **Then** credentials are removed, memberships removed, contributor profiles detached and anonymised, their visible entries are withdrawn, experience reports are purged (PRV-10), other sessions end (SEC-08) · an organisation whose last member leaves this way is deleted with its lists and projects; published entries from it remain under their (anonymised) profile only if they were not published by this user (PRV-06 stays conditional on the legal review) · *v2.45: server part built for memberships, organisations, lists, share links, settings and credentials (§8.13, S5-28a); profiles, entries, reports and projects join with their steps; S61 built in S5-28b (v2.46); the projects of an organisation that ends are deleted since v2.57 (S6-25)* · *v2.105 (S8-24): profiles, entries and reports built as §8.13 says — every entry under the user's profiles withdrawn, reports purged, the profiles linked to no account; „anonymised“ ⚖️ stays with the legal review (O-4)* |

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
| R-SET-04 | P1 | „Hoher Kontrast“ option | ☐ enabled only after H2 (design + review); target before the pilot |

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
| R-DIR-02 | P0 | Filters in layer order: use case (single, searchable), app types (multi), test procedures (multi, incl. „Andere Prüfung“ / „Eigene Prüfung …“), origin (2 checkboxes), „Mit Konformitätsbericht“ is P1 with `ConformanceReport` (M7.3) and not offered before (v2.76-2; O-33 decided, v2.110-1). One visible entry meets every set filter (v2.76-3) | DIR-01, DIR-02 ☐ exclusions as in S10 (`directory.filter.reset` when a higher filter invalidates a lower one) ☐ below 840 px container width inside the disclosure `directory.filter.toggle` |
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
| R-ENT-02 | P0 | Entry rows and expandable cards; K4 always for test-result entries; K2 and K1 in separate regions; K2 with the test evidences only until `ConformanceReport` exists (P1, M7.3; v2.77-2, v2.110-1), saying „Kein Konformitätsbericht angegeben“ (v2.79-1); links to S42 only with S42 (v2.79-3) | SIG-03, SIG-07, SIG-08, SIG-09, SIG-11, CAT-04 ☐ notCovered tag always shown, also at 0 |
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
| R-CTR-05 | P0 | My contributions S53: all contributions of the account across its profiles, with status, view, withdraw; „Neues Prüfergebnis veröffentlichen“ for test results of vendor/auditor profiles | TEN-10 ☐ withdrawn items stay with status and date ☐ also lists entries published from projects under the user's profiles (kind „Eintrag aus einem Beschaffungsprojekt“) · *v2.96 (S8-18a): the list is built on the server — §8.28; an entry of a project is listed for the account whose profile published it, not for another Editor who may withdraw it* · *v2.98 (S8-18b): S53 is built — the list, view and withdraw only while visible, the S36 text per kind, the link to S50; republish with S55 (v2.98-1, v2.98-3)* |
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
| R-VEN-08 | P1 | Conformance report upload (VPAT/ACR) in step 2 | FA-18 |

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

### FA-18 P1 outline (detailed in SPEC_v3)

| ID | Prio | Feature | Outline | Depends on |
|---|---|---|---|---|
| R-P1-01 | P1 | Report an entry and moderation | Any signed-in user reports an entry (reason, description, version shown); `Moderator` reviews: restrict, withdraw, reinstate; append-only log; reports rate-limited | MOD-01–06, ARC-04; moderation policy and legal review (O-4) |
| R-P1-02 | P1 | Counter-statement | Vendor/auditor profiles post a statement shown alongside the entry, never replacing it | MOD-05, TEN-07 |
| R-P1-03 | P1 | Conformance-report upload in S55 | PDF/ODF/OOXML, size cap, served as attachment from a separate origin; K2 shows format, date, age and link | SEC-04, SEC-05, D14 |
| R-P1-04 | P1 | WERTE.IT advice note | `projects.detail.noResults.werteit` and `directory.empty.werteit` with a configurable link | contact details from WERTE.IT |
| R-P1-05 | P1 | Links to external product directories in the workspace flow | List of external directories (configurable), shown in the add-product menu | selection of directories by the project team |
| R-P1-06 | P1 | „Hoher Kontrast“ setting | see R-SET-04 | H2 |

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
| Confirmation e-mail resend, invitation | user | 5 per hour |
| Workspace publication, vendor publication | user | 20 per hour · *v2.94 (S8-17a): each has its own window; the vendor publication's counts `POST` and `PUT` together (§8.26)* |
| Experience report | user | 5 per hour, 20 per day · *v2.91 (S8-13a): the hourly window counts every request to the endpoint, the daily one the requests whose body is in order (§8.23)* |
| Product-identity request | user | 5 per day · *v2.92 (S8-13b): built, §8.24* |
| Identity matches (v2.89, S8-14a) | user | 30 per minute |
| Reports, counter-statements (P1) | user | defined in SPEC_v3 |

All return 429 with Problem Details and a `retryAfterMinutes` extension used by `errors.rateLimit` / `contribute.report.rateLimited` (API-05); `retryAfterMinutes` is the length of the policy's window, rounded up to whole minutes (an upper bound: the counter may be free earlier, never later), and a `Retry-After` header carries the same wait in seconds. `/health/ready` is not shown to users: its 429 has no `retryAfterMinutes` (v2.12).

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

### 8.5 Shared list

`GET /api/v1/shared/{token}` → `{ name, releaseVersion, expiresAt, selection { useCaseTemplateId, appTypeIds[], productPartIds[], testTypeIds[] }, criteria [ { criterionRevisionId, isIncluded, resolvedLevel, overrideLevel, overrideWeight, note } ] }` — the shape of `GET /configurations/{id}` (§8.10) without its ids and dates; no organisation, user, project or ids of the source configuration (TEN-08). The texts and the order come from `GET /catalog/criteria?release=<releaseVersion>` as for S11 (v2.40, decision S5-23 a). No sign-in; **404** `not-found` for a malformed, unknown, revoked or expired token and for a deleted list (R-SAV-05, R-SAV-06). `expiresAt` is the midnight in Europe/Berlin after the chosen last day (v2.40). Built in S5-23 (ARCHITECTURE C158).

### 8.6 Problem types

`https://procureaccess.de/problems/<name>` 🔧 (base URI configurable): `validation`, `antiforgery`, `rate-limit`, `conflict` (409 with `editorDisplayName`), `locked-criteria-list`, `test-status-unknown`, `no-criteria-list`, `profile-mismatch`, `entry-withdrawn`, `selection-excluded` (v2.4: a selection with a value excluded by the rules of its release, §8.2), `release-mismatch`, `email-unconfirmed` (v2.3), `not-found`, `email-delivery` (v2.21: 503 when an e-mail could not be sent after its retry while the action itself is kept, §7.6), `last-owner` (v2.27: 409 when a change would leave an organisation without an Owner, §8.9), `project-archived` (v2.49: 409 when an archived project is to change more than its status, R-PRJ-05), `test-status-conflict` (v2.53: 409 at `testStatus` with `evidenceCount` when the test status and the evidences do not fit, R-CAN-05, WSP-01), `project-copy` (v2.54: 409 when a project's copy of a list is to change its selection, be deleted, copied or shared, R-PRJ-06, R-SAV-04), `precondition-required` (v2.59: 428 when a change of a shared workspace resource comes without `If-Match`, R-PRJ-07), `request-conflict` (v2.85: 409 when the `clientRequestId` of a publication was used before for another request, PUB-06, §8.19), `consent-required` (v2.91: 422 with a field error at `consent` when an experience report comes without the consent of its author, PRV-09, §8.23), `profile-kind` (v2.94: 403 when a test result of the vendor side is sent under a profile of the caller that is neither a vendor's nor an auditor's, PUB-08, §8.26), `candidate-duplicate` (v2.103: 409 when a product of the directory is added to or linked in a project that has it already, R-CAN-01, §8.32). The client maps them to the UX keys named in the feature areas and in this table (v2.8; UX copy v17 §6.3). Until the screen of a type is rebuilt, the client keeps the generic snackbar text for it (S2-11).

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
- **Session limits as built** (v2.47, S5-29; R-AUTH-05, `ARCH §9.1`, C165): every request of a signed-in user except the probe renews the idle limit like the extend endpoint. Every answer to such a request, also an error answer and the probe's, and the answer of the sign-in carry **`X-Session-Expires-At`** and **`X-Session-Absolute-Expires-At`** (ISO 8601 UTC, e.g. `2026-11-17T10:30:00Z`); an anonymous answer, a 401 and the sign-out carry none. A session ends when a limit is reached: the next request answers 401 and deletes the cookie. An answer that renews the cookie is `Cache-Control: no-cache,no-store`, so a signed-in read of the catalog is not stored (decision 3a). The client keeps the two times of the last answer in memory for the warning of R-AUTH-06 (decision 1a). *v2.88 (S8-05, C225):* the same answers carry **`X-Session-Marker`**, a random value of the session (22 characters, opaque — not the user id, not the address; another one after every sign-in). The client compares it with the one it saw before: another marker means the browser's session was replaced in another tab, the client asks the probe, and for another user it clears the previous user's in-memory data, shows the start page and the notice `shell.session.otherAccount`. Anonymous and public, cacheable answers never carry it.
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

### 8.17 Application settings (v2.83)

Built in S8-07 (ARCHITECTURE C218; TECH_DEBT TD-108). Like §8.11, a 🔧 value the server decides and the client needs is served, not copied.

- **`GET /api/v1/settings`** — open to everyone, no rate limit (like the catalog reads). **200** `{ "timeZone": "Europe/Berlin" }`: 🔧 `App:TimeZone` (SD23, S7-16) as an IANA name, the zone of every calendar day the API names or checks. Anonymous `Cache-Control: public, max-age=3600, must-revalidate`; signed in `no-cache,no-store` from the session renewal (ARCHITECTURE §9.6). The client loads it once per page load before a page that shows a date of the server opens; a failure shows the system state (offline notice or server page) and the page does not open.
- **Use on the client:** the day of every date-time the API sends (`publishedAt`, `lastPublishedAt`, `modifiedAt`, `createdAt`) is shown in this zone, as „14.05.2026“: S40, the entry row, entry card and report card (S41, S42), S14, S15 and S30. A calendar day the API sends as `yyyy-MM-dd` (`testDate`, `expiresOn`) is shown as it is, without a zone.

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
- **Gate.** Creating needs a confirmed address (403 `email-unconfirmed`, SEC-10) and no organisation (PUB-04); listing needs only the sign-in. No rate limit (§7.3 names none).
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
- **Product (R-PUB-03).** `productIdentity` names a product of the directory (one merged into another means its target) or asks for a new one, which is made from the candidate's name, vendor and website. It is **not read** when the candidate is linked to a product or has an entry already — the client then skips step 1 and may leave it out. After the publication the candidate is linked to the product. 400 `validation` at `productIdentity`: both members, none where one is needed, or an unknown product.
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


### 8.21 Withdrawal of an entry (v2.87)

R-PUB-08, R-CTR-05, R-CTR-06 (S8-11; ARCHITECTURE §7.2, C224).

- **`DELETE /api/v1/directory/entries/{id}`** — one endpoint for an entry published from a project, a test result of a vendor or an auditor, and an experience report. No body, no `If-Match`. **204**, also when the entry was withdrawn before. Antiforgery as for every change; no e-mail confirmation and no rate limit — withdrawing must not be harder than publishing.
- **Who (TEN-10).** The user of the contributor profile the entry was published under, for every kind. For an entry published from a project, also an Editor or Owner of that organisation, with or without the profile (R-PUB-07); after the candidate was removed only the profile's user (R-CAN-09).
- **Answers.** 401 anonymous. 400 `validation` for an id that is no GUID. **403** for a member of the project's organisation below Editor. **404** `not-found` for everyone else and for an unknown entry — the same answer, so it does not say whose entry it is (PRV-04). **409** `conflict` with `editorDisplayName: null` while another request publishes or withdraws the same entry (§8.19): the client may send the request again.
- **What happens.** The entry is withdrawn with the moment of the withdrawal and is in no public answer any more: not counted or found by the search (§8.14), not on the product page (§8.15), 404 as an entry detail (§8.16); a product without a visible entry has no page. A cache may show the earlier answer for up to five minutes 🔧 (§8.15), the search for up to an hour. The candidate it was published from reads `publication: null` at once and is otherwise unchanged (§8.20). Nothing is deleted (MOD-04). The entry is never published again: the next publication creates a new entry (§8.19; Flow E answers 409 `entry-withdrawn`).
- **Experience report (R-CTR-06, PRV-10).** Withdrawing it withdraws the consent: in the same transaction the report's text, its assistive-technology context, its product version and the notes of its assessments are removed on every version. What stays is a tombstone — the entry and its versions with their dates, the withdrawal date, when consent was given and to which text version, and the assessed values. 🔧 ⚖️ timing: immediately; no other timing is built.
- **Tombstones** are shown in no public answer. The list „Meine Beiträge“ (R-CTR-05, S53) shows a withdrawn item with its status and `contribute.mine.item.withdrawnAt`; its endpoint is §8.28 (v2.96).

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
- **Who (PUB-04, PUB-08, SEC-10, PRV-04).** A signed-in user with a confirmed address (403 `email-unconfirmed` otherwise) and a contributor profile of their own of the kind vendor or auditor. A missing profile, an unknown one and one of somebody else answer the same 400 at `contributorProfileId`. The caller's own profile of another kind answers **403 `profile-kind`**, before any other check of the body: the client leads to the profile creation. No organisation is needed or read.
- **Product (R-VEN-02, PUB-07).** `productIdentity` is either `softwareProductId` — a product of the directory, as the identity matches offer it (§8.22); one merged into another means its target; its stored vendor and website stay as they are — or `name`, `vendor` (both required, 1 – 200 characters, no control character) and the optional `website` (`https://`, at most 2 048) of a new product. 400 at `productIdentity` for both forms or none, at `productIdentity.softwareProductId` for a product that is not in the directory, at `productIdentity.name`, `.vendor` or `.website`. The path never refuses a second product of the same name: duplicates are merged by the administration (R-ADM-02).
- **Context (PUB-11).** `context.appTypeIds` needs at least one app type; `context.useCaseTemplateIds` is optional and may name several. Both are published as the vendor's own statement (`vendorDeclared`, §8.15). 400 at `context.appTypeIds`, `context.appTypeIds[i]` or `context.useCaseTemplateIds[i]` for a missing or unknown key; 400 `selection-excluded` at the excluded value when the rules of the active release exclude an app type for a stated use case, as in S10.
- **Tested (R-VEN-03, PUB-02, SIG-03).** `wasTested` is required. With `true` at least one evidence, with `false` none (400 at `testEvidences`). An evidence has `testKind` (`procedure`, `other`, `own`), with `procedure` the catalog's `testTypeId` — each procedure once —, with `other` its `otherTestTypeName` (≤ 120), always `testedBy` (≤ 200) and `testDate`, which is not after the current day of 🔧 `App:TimeZone`, and optionally `testedVersion` (≤ 200) and `evidenceUrl` (`https://`). 400 at `testEvidences[i].<member>`.
- **Assessments (R-VEN-04, PUB-12, PUB-14, CAT-15).** Optional. **Without** any, the version has no assessment rows and every read answers `fulfillment: null` (`signals.fulfillment.none`); `scope` must then be left out (400 at `scope`). **With** at least one, `scope.productPartIds` is required — **422 `validation`** with a field error at `scope.productPartIds` when it is missing or empty and nothing else is wrong, otherwise it is one more field error of the 400 — and must contain the parts that are always selected. The scope is the requirement criteria of the active release that apply to the stated app types and product parts, resolved as `GET /api/v1/catalog/criteria` resolves them (§8.2); every criterion of it is stored, „Nicht eingeschätzt“ where the body names none. `value` is one of the six levels, never `unknown`: a criterion that is not assessed is left out. 400 at `assessments[i].criterionRevisionId` for a criterion outside the scope (another product part, another release, a „Geprüft nach …“ criterion) or named twice, at `assessments[i].value` for a level the criterion does not allow for the stated app types (the union), at `assessments[i].note` for more than 1 000 characters, at `scope.productPartIds[i]` for an unknown product part; 400 `selection-excluded` for an excluded one. Release, criteria and levels are read from the catalog at the moment of the request, never taken from the client.
- **Consent (R-VEN-05, PUB-05, PUB-08, PRV-08) ⚖️.** Required for every publication and every republication: `givenBy` and `onBehalfOf` (1 – 200), `consentedAt` — a day, not in the future, stored as the start of that day in 🔧 `App:TimeZone` —, the optional `evidenceNote` (≤ 200, how the consent was given) and `confirmed: true`, the publisher's confirmation, which is required and not stored: a consent record exists only with it. A missing or incomplete consent answers 400 `validation` with a field error at each of `consent.givenBy`, `consent.onBehalfOf`, `consent.consentedAt`, `consent.confirmed` that is wrong. The record is stored with its version and is part of no answer of the directory or the workspace.
- **Republication (R-VEN-07, PUB-05, PUB-15, MOD-06).** The `PUT` publishes a new, immutable version of the entry `{entryId}` and shows it; the earlier versions stay readable (§8.16), and links, reports and the entry's address stay attached. The body is the complete new statement — nothing is taken over from the earlier version, the consent least of all. `productIdentity` is not read: the entry keeps its product. 404 `not-found` for an entry that does not exist or is not a test result of the vendor side; 409 `profile-mismatch` under another profile than that of the first publication; 409 `entry-withdrawn` for a withdrawn entry — the test result is then published as a new entry with the `POST` (for another profile a withdrawn entry answers 404, as it is shown to nobody else); 409 `conflict` with `editorDisplayName: null` while another request publishes or withdraws the same entry: the client may send the request again. 400 `validation` for an `{entryId}` that is no GUID.
- **Idempotent (PUB-06).** The same `clientRequestId` with the same content answers the same 200 again and publishes nothing new — no second product either; the order of app types, use cases, evidences and assessments does not matter. The same id with other content, for another entry or for the other endpoint answers 409 `request-conflict`.
- **Other answers.** 400 `validation` at `clientRequestId` or `wasTested`; 400 `antiforgery`; 401; 404 `not-found` while no catalog release is active; 429 `rate-limit`.
- **In the directory.** The entry appears under `entries` of its product with the channel `vendorOrAuditor` (§8.15), has an entry detail with its versions (§8.16) and counts as `vendorEntryCount` in the search (§8.14). It is withdrawn with `DELETE /api/v1/directory/entries/{id}` by the user of its profile (§8.21).
- **Not built here.** The preview of step 5 (R-VEN-06) is §8.27 (v2.95); the conformance report (R-VEN-08) is P1.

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
- **Once per project.** A product another candidate of the project has — added or linked — answers 409 `candidate-duplicate` and stores nothing; other projects may have it. The check holds the project's row from the check to the commit, so two requests at once cannot both pass it.
- **The link is set once.** `PATCH` links only an unlinked candidate; the same product again changes nothing, another one is 400 at `softwareProductId`. A candidate's first publication links it too (§8.19); a linked candidate publishes to its product whatever the publication names (R-PUB-03), so S35 skips its step 1 for it (since v2.104, S8-21b).
- **`directoryProduct`.** Every candidate answer names the linked product's id and name, `null` without a link. Facts only, nothing about its entries.
- **Who.** As every change of a candidate: Editor and Owner of the project's organisation with a confirmed address (SEC-10), Readers 403, others 404 (TEN-05); an archived project 409 `project-archived`. No rate limit (§7.3 names none).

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
| VPAT/ACR als Einreichungsformat | P1 | R-P1-03 |
| Verlinkung externer Produktverzeichnisse | P1 | R-P1-05 |
| Verweis auf WERTE.IT-Beratung | P1 | R-P1-04 |
| Basis-Moderation | P1 | R-P1-01, R-P1-02 |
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
| 7 Moderation and P1 | FA-18 (after SPEC_v3) | MOD-*, TEN-07, SEC-04/05, ARC-04 |

Legal pages (R-SHL-07), the dark theme release check (R-SET-03, O-S5) and the accessibility statement content are release prerequisites, not tied to a step.

## 12. Timeline and phasing (SD18)

- No external deadline and no pilot date yet. Phasing follows the migration steps (§11); a working application exists after each step.
- **First pilot-ready milestone:** end of step 2 (anonymous configurator and export) — the earliest point where a cooperation partner can try the core flow. Requires O-1 (priorities) and K-1 (plain-language titles) for at least the criteria of the pilot's use case.
- **Pilot milestone (PRD §5 goal 4):** end of step 5 plus staging environment; requires O-S5 (dark theme review), H2 (target), legal pages, A11Y-07 pass.
- **Public release:** after step 6 and the bundled legal review (O-4).
- SPEC_v3: at the start of sprint planning for step 7 (see "Versioning of this document").

## 13. Open questions

**Blocking** = must be answered before the named step can be completed.

| # | Question | Blocks | Decides | Source |
|---|---|---|---|---|
| O-1 | Priorities and rationales per criterion, use case and app type; plain-language titles and summaries (K-1, K-6). The texts of release 2026.1 are in `catalog/releases/2026.1/` (S3-27); `docs/kriterienkatalog_2026_1_luecken_v3.md` lists what is missing per criterion (v2.15) | step 2 (content of release 2026.1) | Project team | ARCH O-1 |
| O-2 | Hardware and Vermittlungs-/Notrufdienst without a procedure | — (empty state exists) | Project team | ARCH O-2 |
| O-4 | Bundled legal review (consent texts ⚖️, purge timing, erasure vs. moderation record, vendor authenticity, export legal note, account deletion — since v2.105 also: whether a detached profile keeps its display name, whether withdrawing is enough where erasure is asked for, and the administrator's account id in the administration log; an account deleted after a backup dump comes back with a restore of that dump, v2.68-2) | public release | Legal review | ARCH O-4 |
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
| O-34 | A request the client sends while its session marker still names the previous user runs as the new user (§8.8, R-AUTH-07): refuse it with 409 by a request header carrying the marker, or keep it as built | Pilot | Owner | ARCH O-34; #543 |
| O-35 | A candidate linked to a product that is merged later keeps the duplicate's id (R-CAN-01, §8.31): the merge re-points the links, or stored links are resolved on read and in the duplicate check | before merges happen in the pilot | Owner | ARCH O-35; #562 |
| O-36 | A limit on creating contributor profiles (R-CTR-01, §7.3 name none): a per-user rate limit like organisation creation, or a maximum per user | before the pilot opens Flow D | Owner | ARCH O-36; #526 |
| O-37 | Look-alike display names of contributor profiles (homoglyphs, „l“/„I“) are not refused (R-CTR-01): a confusables check on creation, or moderation only | Legal review (O-4) | Owner | ARCH O-37; #527 |
| O-38 | Which profile kinds may publish in Flows B and D (R-PUB-05, R-CTR-02): today any kind, also a vendor about its own product, with the kind shown | Legal review (O-4) | Owner | ARCH O-38 |
| O-39 | A maximum number of assessments in one experience report (R-CTR-03, §7.2); proposal: at most the number of criteria of the release | before the pilot opens Flow D | Owner | ARCH O-39 |

Closed by this spec: O-8 (§8.1), O-15 (SD7), H3 (SD11), H6 (SD9), UX-O8 (SD7).

Closed in v2 (owner, 2026-10-19): O-S1 (SD20), O-S2 (SD22), O-S3 (SD21), O-S4 (SD19), O-S6 (SD23). O-S5 stays open.

Closed in v2.2 (owner, 2026-11-02): UX-O9 (SD25).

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
