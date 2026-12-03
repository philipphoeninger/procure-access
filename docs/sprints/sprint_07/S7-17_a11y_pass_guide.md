<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S7-17 — Guide for the manual accessibility pass

> **Sprint:** 07, task S7-17 (GP.5). **Issues:** #311, #102 (both stay open: they close with the pass, not with the guide). **Requirements / invariants:** A11Y-07; no invariant activated (A11Y-07 stays `planned` until a pass protocol exists in `docs/a11y-reports/`); `TESTING_v125.md` V452 (v123 deleted).
> **Status:** done by Claude Code (2026-12-03); pull request open, not merged. **E2E left to CI:** the task changes no code, no screen and no spec; another session used the local E2E stack at the same time, so it was not started. No EF migration, no new dependency, no UI string.
> **Scope:** exactly the sprint row: a German document for the accessibility tester — per screen of M2 – M5 the steps and what to check with keyboard and screen reader, the exported XLSX, the known open points to judge, test accounts and access, how a finding is reported. No code change.
> **Owner decisions (2026-12-03, asked before writing):**
> - **D1 — location and format:** `docs/a11y_pruefanleitung_v1.md`, Markdown, versioned like the other German documents.
> - **D2 — access:** both places, split by screen: staging for S01 – S03, S20, S21, S60, S61, the session warning and the login overlay; the owner's local dev stack with T.1 for J1, the export, S12 – S16 and J2. The local address is a placeholder the owner fills in when sending.
> - **D3 — reporting:** a plain-text finding template in the guide plus the three labels `blocker`, `major`, `minor` (created with gh in this task); no issue form under `.github/`.
> - **D4 — who files:** the tester reports to the owner, who opens the issues; the guide has no GitHub steps.

## Plan (step 2, given before writing)

- **Starting point:** TD-49 / #311 and #102 open; TESTING §7.2 defines the pass but there was no guide, no `docs/a11y-reports/`, no issue template, and of the severity labels only `a11y` existed. Staging has no active catalog release (S7-10 §1, checked live: the catalog answers 404), so S10, S11, S13, the XLSX, S12 – S16 and the assessments are not reachable there.
- **Files:** the guide; this protocol; `CODEBASE` §2.0, §2.133, §3; TESTING v125 (a pointer in §7.2).
- **Invariants / tests / migration:** none / none / none. One session.

## 1. Starting point

- **TD-49 (#311)** lists the manual checks still owed: M2 — the XLSX with a screen reader (X2) and the A11Y-07 pass of step 2 (X3: the step-2 error and the `aria-disabled` options of S4-11 P2, the reset notice and „Ändern“ of S4-12 P3, the path skip link → card → S10 of S4-13 P6, „Wird geladen“ of TD-41, the S10-R frame of S4-12 P2) with #102; steps 3 and 4 — S01 – S03, S12 – S16, S20, S21, S60, S61, the session warning and the login overlay; step 5 — S30 – S34b, S37 and the remove dialog, with the announcement after a route change (S6-22a P4) and the double `alertdialog` (S6-01 P3).
- **TD-41** names the loading announcement on S10 and after the overlay sign-in; **TD-66** the organisation switch outside S21 without an announcement.
- **#102** asks whether a real tap opens the autocomplete on phones; it names the legacy `/filters` field „Produkt-Typen“. With a release active, S10 replaces that screen, and its combobox „Verwendungszweck“ is opened by `focus()` in `e2e/configurator/s10-step1.spec.ts` too.
- **Accounts:** the seeded E2E users exist only on the E2E stack (`TestUsers__Password` in `docker-compose.e2e.yml`); the dev stack seeds none, so the tester registers there and Mailpit holds the mail. Staging sends real mail.

## 2. Changes

| File | Change |
|---|---|
| `docs/a11y_pruefanleitung_v1.md` | New, German. §1 purpose and result; §2 access (staging, local, what the owner prepares); §3 the setup to record; §4 checks on every page (title, focus on the H1, skip link, landmarks, keyboard, unavailable controls, form errors, announcements, appearances, 400 % zoom, no overall verdict); §5 part A on staging: S02, S01, S03, S20, S21 with the invitation page, S60, S61, session warning and overlay; §6 part B locally: S04 → S10 (with the #311 sub-points), S11, S13 and the XLSX (X2), S01 from the list, S12, S14, S15, S16, the workspace S30 – S34b with the Reader view, the remove dialog and S37; §7 the known points to judge (TD-41, S6-01 P3 with a reproduction on short session limits, TD-66, #102, S6-22a P4); §8 the finding template and the severities; §9 the protocol template; §10 what is not checked. Steps and control names come from J1, J2, J5, the S10, S20/S21 and S37 specs and `de.json`; the claims were checked against the templates (menu „Konto, angemeldet als …“, the add-product menu without „Aus dem Produktverzeichnis übernehmen“, the export formats, the „Info“ rows) |
| `docs/TESTING_v125.md` | New version (v123 deleted). V452; §7.2 names the guide and says the severities are labels; the guide joins the input documents |
| `docs/CODEBASE_v1.md` | §2.0 sentence, §2.133, §3 line of `docs/` |
| GitHub labels | `blocker`, `major`, `minor` created (D3); `a11y` existed |

Not changed: `CLAUDE.md` (no rule, command or convention across the codebase; the documents table names document kinds that drive development, the guide is an output of TESTING §7.2); TECH_DEBT (a new version comes at the end of the sprint, process step 14: TD-49 then points to the guide and waits for the pass); the issues #311 and #102 (they close with the pass).

## 3. Self-review (CLAUDE §6.7, §6.8)

The change is documentation only, so the code checklist reduces to correctness of what the guide tells the tester, privacy and scope.

- **Fix (done before the commit):** three statements of the first draft were wrong against the code — the account menu button is named „Konto, angemeldet als …“, not „Konto“; projects are reached through „Projekte“ in the main navigation; the add-product menu has only „Neu erfassen“ (S6-14 D3 (a)). Also the S20 confirmation gate and the export's CSV option name were added.
- **Fix:** the first label descriptions exceeded GitHub's 100 characters; shortened.
- **Won't fix:** the guide repeats UI texts that the UX copy owns; nothing checks them, so they go stale when the copy changes. A check would mean a parser for German prose; TESTING §7.2 now says a pass after screen changes updates the guide first.
- **Won't fix:** the severity descriptions in guide §8.2 are an orientation the guide adds; TESTING §7.2 names the three severities without defining them, and the tester's judgement rules anyway. If the owner wants them binding, TESTING can take them over.
- **Privacy:** the guide names no person, no real account and no secret; the staging address is already public in `TECHNICAL` §4.4; test addresses use `example.invalid`.
- **Scope:** the Figma comparison of the S10 reset state (S4-12 P2) is a visual check and not in the guide (open point 4).

## 4. Checks

| Check | Result |
|---|---|
| `node scripts/check-invariants.mjs` | passed (reads TESTING v125; A11Y-07 still `planned`) |
| `node scripts/check-figma-links.mjs` | passed (12 checked, 14 not built yet) |
| `node scripts/check-i18n.mjs` | passed, 0 errors (no UI string changed) |
| `reuse lint-file` (Docker image `fsfe/reuse`) on the guide, this protocol, TESTING v125, CODEBASE | passed (full `reuse lint` scans build output in a worktree) |
| Build, unit, integration, component tests | not run: no code changed |
| E2E | left to CI (no code changed; another session used the local E2E stack) |

## 5. Open points

1. **Sending the guide (row's done criterion):** the owner fills in the local address and the commit, schedules the tester (TD-49, GP.5) and prepares §2.3 of the guide: the dev stack with T.1 and Mailpit, and — only if the double `alertdialog` (S6-01 P3) is to be checked — a local API from source with `Session__IdleTimeout=00:10:00`, `Session__AbsoluteTimeout=00:13:00` (`docker-compose.yml` does not pass `Session:*`).
2. **Phones on the local stack:** since S7-09 the stack's ports listen on the loopback only, so a phone cannot reach it. Without an owner-made exception for the pass (a LAN binding or a tunnel, by hand, for that day), the phone checks of part B and #102 on S10 drop out; #102 then runs only on staging's legacy `/filters`. Decision at the time of the pass.
3. **#102's target:** the issue names the legacy `/filters` field, which disappears with the activation of 2026.1. Proposal: after the pass, retitle #102 to S10's combobox „Verwendungszweck“ (the guide checks both) and, if a tap works, add the comment to `s10-step1.spec.ts` that #102 asks for.
4. **S4-12 P2 (S10-R against Figma):** a visual comparison, not for a screen-reader tester. S5-32 matched S10 and S11 to their frames; proposal: the owner confirms with a look at frame S10-R and #311 drops the item.
5. **Language of the pass protocol:** the guide's protocol template is German because the tester writes it; CLAUDE §2 makes technical documents English but does not name the a11y reports. Proposal: keep the tester's German protocol in `docs/a11y-reports/` as written, with the issues in English.
6. **Not covered by the guide:** the absolute limit of 8 hours (too long for a pass; J5 covers it automatically), the error flows of publication (step 6), rate-limit messages (hard to reach by hand). TESTING §7.2's list of error flows names them; the guide checks the server field errors and the 409 conflict.
7. **Staging data:** the tester's accounts and organisations stay on staging after the pass; the owner deletes them (S61 deletes an account with its sole-member organisation).
