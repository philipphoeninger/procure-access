<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S9-09 — The tester's guide extended to M6

> **Sprint:** 09, task S9-09 (TD-49, GP.5). **Issues:** #311 (named, not closed: it closes with the pass, not with the guide), #102 (named); filed from the open points: #597 (open point 2), #596 (open point 3). **Requirements / invariants:** A11Y-07 (TESTING §7.2); no invariant activated (A11Y-07 stays `planned` until a pass protocol exists in `docs/a11y-reports/`).
> **Status:** done by Claude Code (2026-12-17); pull request open, not merged. **E2E left to CI:** another session used the local E2E stack at the same time, so it was not started; the task changes no code, no screen and no spec anyway. No EF migration, no new dependency, no UI string.
> **Scope:** exactly the sprint row: `docs/a11y_pruefanleitung_v2.md` (German) in v1's structure and tone, extended by S40, S41, S42, S35, S36, S50, S51, S52, S53, S55 and S81 — per screen the way there with the seeded test data, what to check with screen reader and keyboard, the expected announcements with their UX copy texts, the states that are easy to miss — and a section for the owner with the open points of TD-49. v1 stays as the second-newest version. No code change.
> **Owner decisions:** none for this task. The owner could not be asked during this run; the plan below stood in for the approval of step 2.

## Plan (step 2, written before the work)

- **Starting point:** v1 (S7-17) covers M2 – M5; TD-49 in `TECH_DEBT_v8.md` asks for M6 (S35, S36, S50 – S53, S55, S81; the row adds S40 – S42) and lists the schedule, the phone checks, the double `alertdialog` check with short limits and #102 as open. The dev stack seeds the test directory (`TestDirectoryData`, S7-24) together with T.1; its four contributor profiles belong to no user, so whatever the tester publishes or withdraws comes from profiles of their own. Staging has no active release and no directory, so part C runs locally like part B.
- **How:** three read-only research passes over the client, the UX copy and the seed data (S40 – S42; S35, S36, S50, S53; S51, S52, S55, S81), each fact with file and line; then the guide written from them; then every quote of the new part checked against `de.json` by a script and the rest by hand.
- **Files:** `docs/a11y_pruefanleitung_v2.md` (new); this protocol; `docs/codebase/quality.md` §2.180 (renumbered from §2.179 in the rebase onto S9-07), its row in `README.md` §3 and the section list of §1, an entry in `summary.md`. `layout.md` already names the guide by its pattern (`a11y_pruefanleitung_v*.md`); `commands.md` and `TECHNICAL.md` gain nothing (the `roles` command and the rebuild of the Development users are already there); `CLAUDE.md` unchanged (no rule across the codebase).
- **Invariants / tests / migration:** none / none / none. **Figma:** not applicable (no screen built). **One session.**

## 1. Starting point

- **v1** (3 December 2026) had parts A (staging) and B (local), the points to judge (TD-41, S6-01 P3, TD-66, #102, S6-22a P4), the finding and report templates, and said the directory was not built yet.
- **Since v1:** M6 was built in sprint 08 (S8-12 – S8-27); the organisation switch is announced (S8-05, TD-66); the menu „Produkt hinzufügen“ of S32 has „Aus dem Produktverzeichnis übernehmen“ first (S8-21b); a PlatformAdmin has „Produktvorschläge“ in the menu „Konto“ (S8-23).
- **Seed data used by the guide:** „Beispiel Office“ (two products of that name and „Beispiel Office Pro“; the vendor entry of Beispiel GmbH republished, 15.06.2026 and 01.10.2026), „Zeiterfassung Kontor“ (empty vendor section), „Berichtsstudio Beispiel“ (Kanal 1 with „Nein“), „Urlaubsplaner Beispiel“ (J3's product), „Lernwelt Beispiel“, „Aktenplan Muster“ (reports only), the empty search term „Quarkwerk“, 25 listed products on two pages of 20, four products for „HR-Anwendung“.

## 2. Changes

| File | Change |
|---|---|
| `docs/a11y_pruefanleitung_v2.md` | New, German. §1 adds M6, the time for part C and how reliable the guide is (from the code and the UX copy, not from a browser run; „(ungeprüft)“ marks what the code cannot settle). §2 two local accounts, the seeded profiles, what the owner prepares. §4 adds step flows, the title prefix „Fehler:“, the notice prefixes and the two channels. §5 – §6 as v1, updated: the account menu with „Produktvorschläge“, S32's two add entries, the organisation switch. **§7 part C:** 7.1 preparation and the five-minute cache of anonymous reads; 7.2 S40; 7.3 S41 (both channels, the row with eight counts, the card with K4/K2/K1, reports, the comparison, „Zu einem Projekt hinzufügen“, the Reader); 7.4 S42 (table, filter, earlier version, fragment focus, comparison, narrow list); 7.5 „Merken“ from S32 and the name hint of S33; 7.6 S53 empty and S50; 7.7 S35 with the blocked states, the four steps, the update path without step 1, the Reader, a test status changed while publishing; 7.8 the published state, update and S36 from S34; 7.9 S51 with the consent checkbox and the rate limit; 7.10 S52; 7.11 S55 with the profile gate, the five steps, consent step 4, the preview and the republish mode; 7.12 S53 with entries and the withdrawal of a report (content purge); 7.13 S81 with accept, reject and the merge (marked as changing the test data). **§8** keeps 8.1, 8.2, 8.4, 8.5 (with the new M6 cases), turns 8.3 into a check of the fixed TD-66 and adds 8.6 (matches on S55 step 1 without an announcement) and 8.7 (same-named links, cards and report headings). §9 – §10 as v1 with part C and the new points; §11 what the test data cannot show; **§12 for the owner** (schedule and preparation, phones with options, the double `alertdialog`, #102). |
| `docs/codebase/quality.md` | §2.180 |
| `docs/codebase/README.md` | §3 row 2.180; §1 section list of `quality.md` |
| `docs/codebase/summary.md` | short entry |

Not changed: `TESTING` (§7.2 still names `docs/a11y_pruefanleitung_v1.md`; see open point 1), `TECH_DEBT` (a new version comes at the end of the sprint, process step 14), the issues #311 and #102 (they close with the pass), any code.

## 3. Self-review (CLAUDE §6.7, §6.8)

Documentation only, so the checklist reduces to whether the guide tells the tester the truth, privacy and scope.

- **Fix (done):** every outermost „…“ quote of part C and §8 was checked by a script against the values of `de.json` (a quote passes when it equals a value with its placeholders filled, or is a part of a value with „…“ for the gaps). 587 quotes with repeats; the 55 distinct ones the script could not settle were checked by hand: seed names against `TestDirectoryData` and T.1, composed lines (row heading, meta lines, summary entries „Feld: Meldung“, notice prefixes, breadcrumb) against their templates.
- **Fix (done):** the first draft wrote the breadcrumb as „Produkte › … “; the separator is drawn by CSS and not read (`breadcrumb.ts`), so the guide now names the path items.
- **Fix (done):** the research brief assumed a consent step in S35 and blocked states for missing assessments or evidence; the code has neither (S35 has a confirmation checkbox; its only blocks are the test status „Nicht bekannt“ and a project without a criteria list). The guide describes what the code does; the consent is checked on S51 (checkbox) and S55 (step 4 „Zustimmung“).
- **Won't fix (by design):** the guide repeats UI texts the UX copy owns and goes stale with it (as v1, S7-17 §3); TESTING §7.2 already says a pass after screen changes updates the guide first. The quote check of this task is a scratch script, not a CI check.
- **Won't fix:** product defects found while reading are not fixed in a documentation pull request (scope); they are open points 2 – 7 (issues #597 and #596, a follow-up and questions), and where the tester meets them the guide asks for a judgement instead of announcing a bug.
- **Privacy:** no person, real account or secret; test addresses use `example.invalid`; the profile names the guide proposes are invented.

## 4. Checks

| Check | Result |
|---|---|
| Quote check of part C and §8 against `de.json` (scratch script) | 587 quotes with repeats; 55 distinct ones checked by hand (seed names, composed lines); none wrong after the breadcrumb fix |
| `node scripts/check-invariants.mjs` | passed (A11Y-07 still `planned`) |
| `node scripts/check-figma-links.mjs` | passed (26 checked) |
| `node scripts/check-i18n.mjs` | passed, 0 errors (no UI string changed) |
| `reuse lint-file` (Docker image `fsfe/reuse`) on the guide, this protocol and the three changed `docs/codebase/` files | passed (full `reuse lint` scans build output and `node_modules` in a worktree, so only these files) |
| Build, unit, integration, component tests | not run: no code changed |
| E2E | left to CI (no code changed; another session used the local E2E stack) |

## 5. Open points

1. **TESTING §7.2 names `docs/a11y_pruefanleitung_v1.md`.** The rule for current-state text is to cite a document without its version. Not changed here because S9-07 writes the next TESTING version in parallel; proposal: the next TESTING version writes „`docs/a11y_pruefanleitung_v*.md` (highest version)“ there.
2. **Issue #597 — S35 shows no field error for `test-status-unknown`.** The server answers 422 with the field `testStatus` (`PublicationEndpoint.cs:115-122`); the UX copy (`publish.error.testStatus`, §6.3 table) wants the field error at S34a's radio group. The client reloads S35 into the blocked page instead (`publish.ts:480-483`), and `publish.error.testStatus` is used nowhere. The guide (7.7 step 8) asks the tester to judge the current behaviour. Options: (a) build the field error as the UX copy says; (b) keep the reload and drop the key and the line of the UX copy. Recommendation: wait for the tester's judgement, then (b) if the blocked page is understood.
3. **Issue #596 — a 429 shows the legacy generic text where the code comments promise `errors.rateLimit`.** `PROBLEM_TYPE_KEYS` (`core/errors/problem-details.ts`) has no `rate-limit`, so the error interceptor shows `ERROR.GENERIC` („Ein Fehler ist aufgetreten. …“) for a 429 that the caller leaves to it: S52 (`PRODUCT_REQUEST_PROBLEMS`; its comment says „keeps the error interceptor's `errors.rateLimit`“), the identity searches of S55 step 1 and S81 (`product-choice.ts:125`), by code reading, not run. Fix: `'rate-limit': 'errors.rateLimit'` with the minutes of `retryAfterMinutes` (the interceptor would need the plural and the parameter). The guide (7.10 step 5) asks the tester to note what they hear.
4. **Follow-up — legacy key `ERROR.GENERIC` in new screens:** S35's list dialog (`publish.ts:419`) and S41 (`product-detail.ts:43`) use it for a failed read of the lists or projects; the UX copy has `common.error.retry` / `errors.server.body`. Small; with open point 3.
5. **For the UX copy — „Kein Zugriff“ on S81:** `errors.forbidden.body` tells a signed-in user without the platform role to ask „ein Mitglied Ihrer Organisation mit der Rolle „Verwalten““, which does not apply to S81. The guide (7.13) asks the tester; the wording is the owner's.
6. **Possible a11y finding — the copy-failure notice of S41 is not announced:** when „Link zur Produktseite kopieren“ fails (no secure context, e.g. over a LAN address), the attention notice has no live role (`product-detail.html:37-42`). Reachable only with the LAN binding of guide §12.2 (b); left for the tester rather than filed now.
7. **Minor code note:** S50's `returnUrl` parameter is never set by a caller (the profile chooser opens the dialog instead), so the page always returns to S53 (`contributor-profile-page.ts:42-53`). Harmless; mention for S7-18 or a quick-win batch.
8. **For the owner (guide §12):** the schedule, the phone checks (options (a) – (c), recommendation (b) a LAN binding for the day), the double `alertdialog` with short limits (a local API from source, not at the same time as parts B and C), #102 (retitle after the pass), the PlatformAdmin grant for part C (the exact compose invocation with the dev files is marked „(ungeprüft)“), not restarting the Development API during the pass, `down -v` after it.
9. **TECH_DEBT at the end of the sprint:** TD-49 then points to v2 and waits only for the pass; TD-66 stays closed (8.3 checks the fix).
10. **Parallel work (resolved):** S9-07 (#594) merged first and took §2.179 with its rows in `README.md` §1 and §3 and its entry in `summary.md`. This pull request was rebased onto it and its section renumbered to §2.180; S9-07's text is unchanged. Main now has `TESTING_v169.md`; this pull request writes no TESTING version, so open point 1 stays open for the next one.
