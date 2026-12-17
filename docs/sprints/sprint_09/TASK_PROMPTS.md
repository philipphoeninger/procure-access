# Sprint 09 — task prompts for Claude Code

> **Status:** v1 (2026-12-16). Companion to `SPRINT_09.md`: one ready-to-paste prompt per task, built from the generic template at the end of `docs/sprints/sprint_08/TASK_PROMPTS.md` (repeated, updated, at the end of this file). Claude Code implements; the owner's control chat for sprint 09 takes the decisions and reviews the reports. The model per task is the owner's choice and is not part of the prompts.
> **How to use:** copy the block of the task into a new Claude Code session (or a worktree session for parallel work). Replace only the placeholders in `<…>` after "Owner decisions for this task" (decisions not yet taken, see "Open placeholders"). `<invariant ID>`, `<NN>`, `<n>`, `<Name>`, `<area>`, `<topic>` or `<date>` elsewhere in a prompt are naming patterns for Claude Code, not placeholders for you. Everything else is filled in from `SPRINT_09.md`, `TECH_DEBT_v8.md` and the GitHub issues and pull requests as that register lists them on 2026-12-16.
> **Changes to the template since sprint 08:** step 5 names `summary.md`, `layout-client.md` and `commands.md` of `docs/codebase/` (S8-09 P3) and says that `CLAUDE.md` has no room; step 4 requires every required check green before a pull request is reported as ready (TECH_DEBT_v8 TD-118); step 2 names S8-10a/b as the example of a split; "the reflow specs" replaces `reflow.spec.ts` (split in S9-07). Decision IDs `O-S9-n` are this sprint's; O-25 – O-39, O-S6-8 and O-S7-14 keep their names.
> **M7 prompts:** S9-12 – S9-22 are written against the outline FA-18. Their source of truth is `SPEC_v3.md` once S9-11 is merged; where a prompt and SPEC_v3 differ, SPEC_v3 wins and Claude Code says so in its plan.
> **Floating task:** S7-18 (fixes after the tester's pass, O-S7-14) keeps its prompt in `docs/sprints/sprint_07/TASK_PROMPTS.md`; start it with prompt 4 below.

---

## Overview

| ID | Task | Issues | When |
|---|---|---|---|
| S9-01 | Vulnerability pull requests and the Dependabot batch | none (TD-120; pull requests #563, #568 – #574) | wave 1, first |
| S9-02 | E2E reliability: tabTo fails fast, the three hangs named, DI scopes validated | #584, #589 | wave 1 (local E2E) |
| S9-03 | Accessibility defects found without the tester (second batch) | #585, #586, #587 | wave 2 (local E2E), after O-S9-2 |
| S9-04 | Merged products on the write side | #562, #590 | wave 2, after O-S9-3 |
| S9-05 | Small fixes in one pull request; milestone M6 closes | #528, #588, #591, #579 | wave 3, after O-S9-2 (keys) |
| S9-06 | The public write paths protected | #526, #543 | wave 3 (local E2E), after O-S9-4 |
| S9-07 | reflow.spec.ts split by area | none (TD-83) | wave 1 (subagent batch), on a quiet reflow.spec.ts |
| S9-08 | Seeded platform roles and the administrator journey in E2E | #577 | wave 2, after O-S9-5 |
| S9-09 | The tester's guide extended to M6 | #311 (named, not closed) | wave 1 (subagent batch) |
| S9-10 | Production deploy workflow | #480, #481 | wave 5, after O-S9-6 |
| S9-11 | SPEC_v3: moderation and P1 in detail, with UX copy keys and Handoff descriptions | none (#488 and #544 are named in it) | wave 1 – 2, attended; first of M7 |
| S9-30 | Figma frames for the new M7 screens | none (TD-80 is the separate backlog of as-built screens without a frame) | wave 2, in the control chat, between rounds 2 and 3 of S9-11 |
| S9-12 | Moderation server 1: reports and the entry state machine | none | wave 3 (window A), after S9-11 |
| S9-13 | Moderation server 2: actions, append-only log, visibility | none | wave 4 (window A) |
| S9-14 | Report an entry: the dialog | none | wave 4 (local E2E) |
| S9-15 | The moderator's screens | none | wave 5 (local E2E) |
| S9-16 | Counter-statements (server) | none | wave 5 (window A) |
| S9-17 | Counter-statement on the pages; journey J6 | none | wave 6 (local E2E) |
| S9-18 | Conformance-report upload (server): file store and separate origin | none | wave 6 (window A), after O-S9-9 |
| S9-19 | Conformance report on S55, in K2 and as a filter on S40 | none | wave 7 (local E2E) |
| S9-20 | Advice note and links to external product directories | none | wave 4 (window C), after O-S9-10 |
| S9-21 | Step-7 debt: role changes on record, stale permissions | #488 (#544 is named, closed only if nothing is to build) | wave 6 (window C) |
| S9-22 | Contracts and the deferred invariant parts of step 7; M7 exit | none | wave 7 (window A) |
| S9-23 | Documentation session | none (TD-135) | wave 8, last |
| S9-24 | SECURITY.md and Prettier in CI | none (TD-77) | wave 8, after S9-23, alone |
| S7-18 | Fixes after the tester's pass (prompt in sprint 07) | #311 | on arrival (the tester's findings) |
| S9-25 | Backup part b and the staging leftovers | #455, #517, #469 | on arrival (the bucket), with the owner |
| S9-26 | Release 2026.1 with the project team's priorities | #299 | on arrival (the Excel file) |
| S9-27 | Legacy removal after the activation of 2026.1 | #52, #158 | on arrival, after S9-26 |
| S9-28 | The legal review worked in | #527 | on arrival (the lawyer's answers), attended |
| S9-29 | „Hoher Kontrast“ | none (TD-69) | on arrival (the H2 design and its review) |

## Open placeholders

| Placeholder | Where | Fill in after |
|---|---|---|
| O-S9-1 (M7 in this sprint) | no prompt — decides whether S9-11 – S9-22 run | owner choice (before D1) |
| O-S9-2 (#586, the TD-115 key, #587; the keys of #588 and #579) | S9-03, S9-05 | owner choice (before wave 2) |
| O-S9-3 (O-35, #562) | S9-04 | owner choice (before wave 2) |
| O-S9-4 (O-36, O-34, O-39) | S9-06 | owner choice (before wave 3) |
| O-S9-5 (seeded PlatformAdmin and Moderator) | S9-08 | owner choice (before wave 2) |
| O-S9-6 (production sender, digests, `PRODUCTION_URL`) | S9-10 | owner choice (before wave 5) |
| O-S9-7 (Prettier) | S9-24 | owner choice |
| O-S9-8 (moderation and P1 rules) | S9-11 | "as proposed" or your starting positions; the details are taken in its round 1 |
| O-S9-9 (upload formats, store, origin) | S9-18 | owner choice (before wave 6) |
| O-S9-10 (advice link, external directories) | S9-20 | owner choice, "not yet" is possible |
| O-S9-11 (bucket, alert address, #469) | S9-25 | owner choice, when the bucket exists |

O-S6-8 (2026.1 as a G-P criterion) needs no prompt.

## Rules for running tasks

- **Before anything:** the required checks on `main` are restored and `main` is deployed to staging (TD-118, TD-119 — owner). Free disk space (TD-74).
- **S9-01 first**, alone on the lock files. **S9-07** runs at the start, while no other branch touches `e2e/shell/reflow.spec.ts`.
- **S9-11 is attended** and comes before every other M7 task; it has three rounds and waits for the owner after each. Part 1 runs beside it.
- **S9-30 runs in a separate chat of the owner** (Figma connection), between rounds 2 and 3 of S9-11. Window A waits for it; S9-12 may start once SPEC_v3 is merged, the screen tasks S9-15, S9-17 and S9-19 need the frames.
- **Moderation server line (window A, one attended session at a time, in order):** S9-12 → S9-13 → S9-16 → S9-18 → S9-22. One open migration branch per module; these tasks carry the moderation, privacy and security invariants.
- **Screens follow their server task** in window B: S9-14 after S9-12, S9-15 after S9-13, S9-17 after S9-16 and S9-15, S9-19 after S9-18.
- **On arrival:** S7-18 (tester), S9-25 (bucket), S9-26 → S9-27 (Excel file), S9-28 (the lawyer's answers), S9-29 (H2). They take a free window B or C (prompt 4). If their input does not arrive, they move to sprint 10 uncounted.
- **EF migrations:** one open branch per context — Moderation (S9-12, S9-13, S9-16), Directory (S9-04 if needed, S9-12, S9-13, S9-18), IdentityAccess (S9-06 if needed, then S9-21), Workspace (S9-04 if needed).
- **Files in common:** S34a and S55 (S9-03 → S9-05 → S9-19), the error interceptor and session code (S9-06), S32 and the workspace views (S9-05, S9-20, S9-15), S41 and S42 (S9-14 → S9-17 → S9-19), S53 (S9-15 → S9-17), the navigation and permissions (S9-15 → S9-21), the seeders (S9-08 → S9-15), the workflows (S9-01 → S9-10), `CLAUDE.md` (S9-23 only).
- **TESTING and ARCHITECTURE versions:** the later pull request rebases and renumbers (prompt 5).
- **Local E2E:** one session at a time (shared host ports). In each wave it belongs to the task marked "local E2E"; every other window puts prompt 1 in front.
- **No merge with a red or missing check.** A red `main` is fixed or reverted the same day; no other pull request is merged around it.
- **Cut line:** at the mid-sprint check, decide whether S9-18 and S9-19 (M7.3) stay; if not, S9-22 runs without the upload part.
- **After each task:** the report and the protocol go to the control chat, which checks them against the row and the Definition of done, settles open decisions and fills the placeholders of the next task.
- **End of sprint:** S9-23, then S9-24 alone; close-out table in `SPRINT_09.md` and `TECH_DEBT_v9.md` (process step 14).

---

## Running order (waves)

At most three windows at a time: **A** is attended (first S9-11, then the Moderation server line); **B** and **C** run beside it. Every task gets a new session in its own worktree (`claude --worktree s9-nn`, or `/clear` before the next task). A wave starts only when the pull requests in the last column are merged. If B or C finishes early, it waits; never pull a task forward whose dependency is still open.

Before wave 1: TD-118 and TD-119 done (owner); O-S9-1 decided; O-S9-2 – O-S9-5 filled in above (wave 1 needs none of them, wave 2 needs O-S9-2, O-S9-3 and O-S9-5).

| Wave | Window A (attended) | Window B | Window C | Next wave once merged |
|---|---|---|---|---|
| 1 | S9-11 (SPEC_v3, rounds 1 – 2) | S9-01 (dependencies), then S9-02 (E2E reliability, **local E2E**) | Subagent batch S9-07, S9-09 (prompt 2) | S9-01, S9-07 |
| 2 | S9-30 (frames, in a separate chat), then S9-11 (round 3, until merged) | S9-03 (accessibility defects, **local E2E**) | S9-08 (seeded roles, S81 journey), then S9-04 (merged products) | S9-30, S9-11, S9-03, S9-04 |
| 3 | S9-12 (moderation server 1) | S9-06 (write paths protected, **local E2E**) | S9-05 (small fixes, M6 closes) | S9-12, S9-06, S9-05 |
| 4 | S9-13 (moderation server 2) | S9-14 („Eintrag melden“, **local E2E**) | S9-20 (advice note, external directories) | S9-13, S9-14 |
| 5 | S9-16 (counter-statements, server) | S9-15 (the moderator's screens, **local E2E**) | S9-10 (production workflow) | S9-16, S9-15 |
| 6 | S9-18 (report upload, server) | S9-17 (counter-statement on the pages, **J6 — local E2E**) | S9-21 (role record, stale permissions) | S9-18, S9-17, S9-21 |
| 7 | S9-22 (contracts, M7 exit) | S9-19 (report on S55, K2, S40, **local E2E**) | – (a task on arrival) | S9-22, S9-19 |
| 8 | S9-23 (documentation), then S9-24 alone | – | – | sprint end |

After each report: the result goes to the control chat, the owner merges, the table goes on. The tasks on arrival — S7-18, S9-25, S9-26, S9-27, S9-28, S9-29 — take any free window B or C once their input is there (prompt 4); S9-28 is attended.

**Without M7** (O-S9-1 "no"): waves 1 – 3 without S9-11 and S9-12, then S9-10, S9-23 and S9-24.

### Prompt 1 — put in front of every task prompt that does not have the local E2E stack

```text
Another session uses the local E2E stack at the same time. Do not start it; leave E2E to CI and say so in the protocol.
```

### Prompt 2 — subagent batch of wave 1 (window C)

```text
Run the tasks S9-07 and S9-09 from docs/sprints/sprint_09/TASK_PROMPTS.md in parallel: one subagent per task, each in its own git worktree (isolation: worktree), model Opus 5.5.

Give each subagent the complete prompt block of its task (the text inside its ```text block) unchanged, plus these rules:
- You cannot ask the owner. Write the plan of step 2 at the top of your protocol instead of waiting for approval, then implement it.
- If a stop condition of step 2 applies (contradiction, missing UX key, owner decision, new dependency) or the plan needs more than one session: stop before pushing and report the question.
- Do not start the local E2E stack; leave E2E to CI.
- Push the branch and open the PR. Do not merge.

Wait for both. Then give me one combined report: per task the PR link, protocol path, CI status, open questions and deviations. Check whether the PRs touch the same files; if they do, give me a merge order.
```

The model in this prompt is the owner's choice and may be changed. No other pair of this sprint is suited to a batch: the other tasks need a decision, the local E2E stack or the owner's attention.

### Prompt 3 — continue after a split (e.g. S9-13a merged)

```text
Continue with S9-13b as agreed in the plan of S9-13a (see docs/sprints/sprint_09/S9-13a_*.md, section 5). Use the prompt block of S9-13 in docs/sprints/sprint_09/TASK_PROMPTS.md with branch sprint09/S9-13b-<topic> and protocol S9-13b_<topic>.md. Start from an up-to-date main that contains S9-13a.
```

The same for any other split, with its ID.

### Prompt 4 — start a task on arrival

```text
The input for <S7-18 | S9-25 | S9-26 | S9-27 | S9-28 | S9-29> has arrived: <what arrived and where it is — issue numbers of the tester's findings, the bucket and alert address, the path of the filled Excel file, the path of the answered question list, the H2 values>. Run that task: read its prompt block (S7-18 in docs/sprints/sprint_07/TASK_PROMPTS.md, the others in docs/sprints/sprint_09/TASK_PROMPTS.md) and follow it exactly; for S7-18 use branch and protocol names of sprint 09 and the guide docs/a11y_pruefanleitung_v2.md. Begin by checking that the input is complete, and tell me what is missing before you plan.
```

### Prompt 5 — another pull request was merged first

```text
Another pull request was merged into main while yours was open. Bring your branch up to date: rebase onto main (no merge commit); if main now holds the document version you wrote (TESTING, ARCHITECTURE, SPEC, UX copy, Handoff, Figma mapping) or the section number you used in docs/codebase/, renumber yours and keep the other pull request's text unchanged; if it holds a migration of the same module, drop yours and generate it again; resolve conflicts in the reflow specs and in shared files by keeping both sides. Then run the checks of step 4 again, push, and tell me what changed and whether anything in your plan is affected. Do not merge.
```

---

## P0 — committed

### S9-01 — Vulnerability pull requests and the Dependabot batch

```text
Task S9-01 from docs/sprints/sprint_09/SPRINT_09.md — Vulnerability pull requests and the Dependabot batch
Issues: none (TD-120; pull requests #563, #568 – #574)
Requirements / invariants: none; CLAUDE §10 (licences)
Depends on: the required checks on main restored (TD-118, owner); no other branch changes a lock file

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-01 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.5 (TD-120), §9.4 (the rows on Dependabot, the SDK image, Microsoft.Extensions.Identity.Core, material-symbols, Playwright), §9.5 (Weekly); docs/sprints/sprint_08/S8-08_dependabot_batch.md; docs/BASE_IMAGES.md

Owner decisions for this task: none
Additional instructions: First task of the sprint. Order: the two alerts first — tell me whether #563 or #573 is the one to take (one supersedes the other) —, then #574, then #568 (push the matching global.json change onto its branch; run check-api-notices.mjs --write if stage 2 fails), then #569 – #572, one at a time per lock file. For each: the licence of every new version (CLAUDE §10), THIRD-PARTY-NOTICES.txt regenerated for NuGet updates, the two overrides of ClockedUserManager rechecked for the Identity update, the Playwright image bumped by digest together with @playwright/test if it moves, docs/BASE_IMAGES.md changed with any image tag, the icon subset for material-symbols. You prepare and verify each pull request and tell me when it is ready; I merge. After the last merge, confirm that alerts 20 and 22 are closed. One protocol for the whole batch.

Way of working:
1. Branch sprint09/S9-01-dependabot-batch from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-01_dependabot_batch.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-02 — E2E reliability: tabTo fails fast, the three hangs named, DI scopes validated

```text
Task S9-02 from docs/sprints/sprint_09/SPRINT_09.md — E2E reliability: tabTo fails fast, the three hangs named, DI scopes validated
Issues: #584, #589
Requirements / invariants: A11Y-02 (the journeys stay green); none activated
Depends on: S9-01 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-02 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 584, gh issue view 589) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.4 (TD-131, TD-132, TD-133, TD-134); e2e/support/keyboard.ts; docs/sprints/sprint_08/S8-15b_j2_journey.md, S8-20_s55_steps_4_5_j7.md (P5), S8-04_e2e_environment.md (R6, OP3), S8-26_contracts_deferred_invariants.md (OP5), S8-01_flaky_unit_test.md (OP1); docs/codebase/quality.md

Owner decisions for this task: none
Additional instructions: (1) tabTo fails fast with a message that names the control it waited for — no blanket retry, no longer timeout. (2) Name the cause of the three hung runs from their traces (run IDs in #584); fix it if it is in the product or in a test, otherwise record what was ruled out and what the next failure will show. (3) saved-list-page.spec.ts "shows the list name as H1 …": name the cause, or record what was ruled out. (4) #589: a unit test that builds the API's service provider with ValidateScopes and ValidateOnBuild; fix what it finds — if a finding is more than a registration lifetime, stop and report. This task has the local E2E stack in its wave.

Way of working:
1. Branch sprint09/S9-02-e2e-reliability from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-02_e2e_reliability.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-03 — Accessibility defects found without the tester (second batch)

```text
Task S9-03 from docs/sprints/sprint_09/SPRINT_09.md — Accessibility defects found without the tester (second batch)
Issues: #585, #586, #587
Requirements / invariants: A11Y-01, A11Y-08, A11Y-09 stay green; CLAUDE §9 (no truncation)
Depends on: O-S9-2

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-03 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 585, gh issue view 586, gh issue view 587) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.1 (TD-111, TD-112, TD-113, TD-115); docs/sprints/sprint_08/S8-03_a11y_defects.md (P1), S8-19_s55_steps_1_3.md (P2, P3), S8-20_s55_steps_4_5_j7.md (P4, R7), S8-16b_s52_j3.md (P3, R4); core/errors/chunk-reload.ts; Handoff (form fields, error summary); UX copy; docs/codebase/client-shell.md, contribute-client.md

Owner decisions for this task: O-S9-2: <#586 labels above the field below 600 px: yes / other; the key vendor.step1.appTypes.reset and its wording; #587: (a) the client maps the server's field codes to keys / other — decisions and date>
Additional instructions: (1) #585: a chunk-load failure while S80 already shows gives title, focus and announcement — the pattern of S8-03's fix for the error interceptor. (2) #587: the error summaries of S35, S51 and S55 show German texts by key for every field error the server can answer; list the field codes you find and the key each maps to; a code without a key stops that part with a proposed key and wording. (3) TD-115: S50's contribute.profile.created waits for afterTitleAnnouncement() like S52; the app type unticked by a newly chosen use case on S55 is announced with the decided key; the four pages that read currentNavigation() while they are created keep their navigation state when a parent renders them late (as fixed for S34a). (4) #586 as decided, on S55 and S34a, as a shared form-field rule if the decision says so; check at 320 px and at 400 % zoom. One regression test per defect. Scope is these four; anything else goes to the open points. This task has the local E2E stack in its wave.

Way of working:
1. Branch sprint09/S9-03-a11y-defects-2 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-03_a11y_defects_2.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-04 — Merged products on the write side

```text
Task S9-04 from docs/sprints/sprint_09/SPRINT_09.md — Merged products on the write side
Issues: #562, #590
Requirements / invariants: PUB-07, DIR-03 and the merge folding of S8-22b stay green
Depends on: O-S9-3; before S9-12 opens the server line

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-04 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 562, gh issue view 590) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.3 (TD-125), §6 (O-35); docs/sprints/sprint_08/S8-21a_merken_server.md (R1), S8-22b_merge_folding.md (P2, P4), S8-10b_candidate_publication_state.md; ARCHITECTURE §5.5 and C233; docs/codebase/directory-administration.md, workspace-directory.md, directory-publication.md

Owner decisions for this task: O-S9-3: <O-35: (a) rewrite the stored links at merge time / (b) resolve on use — decision and date>
Additional instructions: #562 as decided: a candidate's stored link to a product that was merged resolves to the merge target wherever the link is used — S32, S34, „Merken“ once per project, the product assignment of Flow B —, without rewriting stored rows unless the decision says so. #590: a republication through Flow B or Flow E of an entry that belongs to a merged duplicate goes to the target, and the preview of S55 names the target; reads already fold. Deterministic tests for both, including a merge that happens between the first publication and the republication, with the row lock held as in S8-10 and S8-11. Say in the plan whether a migration is needed (Directory or Workspace): I must know before you start, because the Moderation server line follows.

Way of working:
1. Branch sprint09/S9-04-merged-products-writes from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-04_merged_products_writes.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-05 — Small fixes in one pull request; milestone M6 closes

```text
Task S9-05 from docs/sprints/sprint_09/SPRINT_09.md — Small fixes in one pull request; milestone M6 closes
Issues: #528, #588, #591, #579
Requirements / invariants: none activated; R-PRJ-*, R-CAN-* and R-ENT-* unchanged besides the named rows
Depends on: O-S9-2 (the keys of #588 and #579); after S9-03 (both touch S34a and S55)

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-05 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 528, gh issue view 588, gh issue view 591, gh issue view 579) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.3 (TD-114, TD-116, TD-117, TD-129), §6 (#579); docs/sprints/sprint_08/S8-27_m6_followups_j4.md (P1), S8-15a_s34_card_s36.md (P2, P3), S8-21a_merken_server.md (P3), S8-16a_s51.md (P1, R7), S8-25_legacy_directory_removal.md (P4), S8-07_client_time_zone.md (OP1), S8-19_s55_steps_1_3.md (P4, P5), S8-12_contributor_profiles_s50.md; ARCHITECTURE C232

Owner decisions for this task: O-S9-2: <the key and wording for S32's published state („Im Produktverzeichnis seit {{date}}“); the keys of #579 — decisions and date>
Additional instructions: One pull request, one commit per item. (1) #528: one U+0000 check in Platform, used by every module that has its own today. (2) TD-117: S40's search and S42 read fresh while a user is signed in, as S41 does (C232). (3) #588: S34's „Im Produktverzeichnis“ row uses the count of visible entries; S32's „Veröffentlichung“ shows the published state with the decided key. (4) #591: a lint rule (no-restricted-imports) keeps LiveAnnouncer inside core/a11y/. (5) TD-116: S34a and S55 check "not in the future" against the server's day (serverToday(), serverTimeZoneGuard), and S34a shows common.date.hint the way S55's shownMessage does. (6) #579: same-named project copies are told apart by the rule of #482 with the decided keys — this closes milestone M6; say so in the report. If an item grows beyond a small fix, take it out of the pull request and report it.

Way of working:
1. Branch sprint09/S9-05-small-fixes-m6-close from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-05_small_fixes_m6_close.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-06 — The public write paths protected

```text
Task S9-06 from docs/sprints/sprint_09/SPRINT_09.md — The public write paths protected
Issues: #526, #543
Requirements / invariants: SEC-01 – SEC-03 and the session invariants stay green; API-05 for the new problem type
Depends on: O-S9-4

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-06 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 526, gh issue view 543) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.2 (#526, #543, TD-122), §6 (O-34, O-36, O-39); docs/sprints/sprint_08/S8-12_contributor_profiles_s50.md (P1), S8-05_other_user_marker.md (R2, R6), S8-13_flow_d_server.md (P6, R5), S8-17_flow_e_server.md (R7); docs/sprints/sprint_06/S6-26_rate_limits.md; ARCHITECTURE §9.2; SPEC §7.2; docs/codebase/session.md, directory-contributions.md

Owner decisions for this task: O-S9-4: <O-36: (a) 5 profiles per day 🔧 / other; O-34: (a) marker request header and 409 session-changed / other; O-39: at most the number of criteria of the release / other — decisions and date>
Additional instructions: (1) #526: the decided limit on creating contributor profiles per account, 🔧 by setting, answered the way the other rate limits are, with the notice the client already shows. (2) #543 as decided: a write sent by a tab whose session has changed (another user, or signed out and in again) is refused with 409 session-changed before it changes anything; the client shows the notice of #487 and does not replay the request. This is for every write path, not only the directory's: list them in the plan. The new problem type needs its UX key — stop with a proposal if it is missing. (3) TD-122: the decided limit on assessments and evidences per body in Flows D and E, in SPEC §7.2, on the server and on the client. This task has the local E2E stack in its wave (the two-tab cases of S8-05).

Way of working:
1. Branch sprint09/S9-06-write-paths-protected from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-06_write_paths_protected.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-07 — reflow.spec.ts split by area

```text
Task S9-07 from docs/sprints/sprint_09/SPRINT_09.md — reflow.spec.ts split by area
Issues: none (TD-83)
Requirements / invariants: A11Y-09, A11Y-01, A11Y-08 stay active with the same pages
Depends on: no other open branch touches e2e/shell/reflow.spec.ts (start of the sprint)

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-07 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.3 (TD-83); TESTING §7.1, §12.4; docs/codebase/quality.md; scripts/check-invariants.mjs

Owner decisions for this task: none
Additional instructions: Move only: split e2e/shell/reflow.spec.ts into one spec per area, with the shared helpers in one support file; no assertion, page, tag or browser project changes. Prove it: the list of test titles before and after is identical (both counts in the protocol), check-invariants.mjs still finds every INV tag, CI is green on all five browser projects. Update every document that names the file (TESTING, docs/codebase/quality.md; CLAUDE.md only if it names the path — it has no room, so shorten there). The task prompts of this sprint say "the reflow specs" from now on.

Way of working:
1. Branch sprint09/S9-07-reflow-spec-split from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-07_reflow_spec_split.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-08 — Seeded platform roles and the administrator journey in E2E

```text
Task S9-08 from docs/sprints/sprint_09/SPRINT_09.md — Seeded platform roles and the administrator journey in E2E
Issues: #577
Requirements / invariants: TEN-06 (PlatformAdmin), R-ADM-02; SEC-06 stays green
Depends on: O-S9-5

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-08 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 577) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §6 (#577); docs/sprints/sprint_08/S8-23_s81_client.md (P1), S8-22a_s81_requests.md, S8-22b_merge_folding.md, S8-04_e2e_environment.md; docs/codebase/quality.md, directory-administration.md; TECHNICAL.md (how platform roles are granted)

Owner decisions for this task: O-S9-5: <a seeded PlatformAdmin — and a seeded Moderator for M7 — in the E2E environment only: yes / no, date>
Additional instructions: Seed the decided account(s) in the E2E environment only — never in Development, staging or production; a test proves the seeder refuses elsewhere —, with no secret beyond the E2E stack's known test passwords. Then the E2E journey of S81: a product request accepted and one rejected, a merge, the log, on all five browser projects, with axe in both appearances. If the decision includes the Moderator, seed it now, so that S9-15 and S9-17 need no seeder change. Another session may hold the local E2E stack: then leave E2E to CI and say so.

Way of working:
1. Branch sprint09/S9-08-e2e-admin-journey from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-08_e2e_admin_journey.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-09 — The tester's guide extended to M6

```text
Task S9-09 from docs/sprints/sprint_09/SPRINT_09.md — The tester's guide extended to M6
Issues: #311 (named, not closed)
Requirements / invariants: A11Y-07 (TESTING §7.2)
Depends on: nothing

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-09 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 311) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: docs/a11y_pruefanleitung_v1.md; docs/sprints/sprint_07/S7-17_a11y_pass_guide.md; TECH_DEBT §3.1 (TD-49, #102); TESTING §7.2; Handoff §5; UX copy; the files of docs/codebase/ for S35, S36, S40 – S42, S50 – S53, S55, S81; the seeded test data (TestDirectoryData)

Owner decisions for this task: none
Additional instructions: A German document, because it is for the tester; no code change. Write docs/a11y_pruefanleitung_v2.md in v1's structure and tone, extended by the M6 screens — S40, S41, S42, S35, S36, S50, S51, S52, S53, S55, S81. For each: how to get there with the seeded test data, what to check with screen reader and keyboard, the expected announcements with their UX copy texts, and the states that are easy to miss (the blocked states of S35, withdrawal with content purge, the consent step, the preview of S55, the error summaries, the two channels and the comparison on S41 and S42). Take texts from the UX copy and behaviour from the code, never from memory; mark anything you could not verify. Add a section for me with the open points of TD-49: the schedule, the phone checks, the double alertdialog check with short limits, #102. v1 stays as the second-newest version.

Way of working:
1. Branch sprint09/S9-09-a11y-guide-m6 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-09_a11y_guide_m6.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-10 — Production deploy workflow

```text
Task S9-10 from docs/sprints/sprint_09/SPRINT_09.md — Production deploy workflow
Issues: #480, #481
Requirements / invariants: OPS-01 – OPS-04, SEC-06; R-SHL-07, R-SUG-01 (release checks)
Depends on: S9-01 merged (the workflows and images); O-S9-6

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-10 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 480, gh issue view 481) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECHNICAL.md §3.3, §4; TECH_DEBT §3.2 (#481, #480, TD-29), §3.5 (TD-105), §9.2; docs/sprints/sprint_07/S7-10_staging_from_ci.md, S7-14_release_pipeline.md (P1, P2), S7-15_base_image_licences.md (P3), S7-09_deployment_hardening.md (OP2); docs/sprints/sprint_08/S8-02_quick_wins.md (OP4); docs/BASE_IMAGES.md; .github/workflows/

Owner decisions for this task: O-S9-6: <the placeholder sender default; base images by digest; PRODUCTION_URL — decisions and date>
Additional instructions: A manually dispatched production workflow like the staging one, but: it deploys only a commit whose CI is green, it runs the release check first (placeholders stop it — it is expected to stop today), the images name their commit (a build argument served by the client and the API) and the smoke check proves that this commit runs (#480). #481: the built-in Email:From becomes the decided placeholder, and the release check refuses default and example sender domains. TD-105 as decided, with check-base-images.mjs still noticing a tag change. TD-29's checks: the release check requires green CI on the commit and refuses staging's or a loopback address as production. No deployment to production in this task; no secret in the repository.

Way of working:
1. Branch sprint09/S9-10-production-workflow from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-10_production_workflow.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-11 — SPEC_v3: moderation and P1 in detail, with UX copy keys and Handoff descriptions

```text
Task S9-11 from docs/sprints/sprint_09/SPRINT_09.md — SPEC_v3: moderation and P1 in detail, with UX copy keys and Handoff descriptions
Issues: none (#488 and #544 are named in it)
Requirements / invariants: R-P1-01 – R-P1-06, R-SET-04, R-VEN-08, R-DIR-02; MOD-01 – MOD-06, TEN-07, SEC-04, SEC-05, ARC-04, API-05, EXP-05 (planned for step 7; none flipped here)
Depends on: O-S9-1 (M7 in this sprint); O-S9-8; the owner, attended; S9-30 between rounds 2 and 3

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-11 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 488, gh issue view 544) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC §12, FA-18, SD4, §7.2, §8, §11, §13; PRD §7 („Recht auf Gegendarstellung statt Löschung“) and §9 (P1); ARCHITECTURE §4.3 – §4.6, §5.5, §5.6, §7.2, §8.3, §9.1, §9.7, §10.4, §12 step 7, D14, C55, C63, §16; TESTING §4.7, §4.8, §7.3, §9 step 7, §10, journey J6; TECH_DEBT §5 (the step-7 row), §9.3, §9.4 (the row "SPEC_v3.md is written"); Handoff §5.3 and the descriptions of S36, S53, S55, S81; UX copy (structure, the ⚖️ rule); docs/sprints/sprint_08/S8-11_withdrawal_server.md (P3), S8-10b_candidate_publication_state.md (P4), S8-18b_s53_my_contributions.md (P4), S8-14a_identity_matches.md (P2), S8-17_flow_e_server.md (P6), S8-24_account_step6.md (P2, P3), S8-09_documentation_session.md

Owner decisions for this task: O-S9-8: <the starting positions for round 1, see SPRINT_09.md — or "as proposed"; date>
Additional instructions: Documents only, no product code. Use /product-management:write-spec if it is available. This is attended work in three rounds; stop after each round and wait for my answer.
Round 1 — questions. List every decision SPEC_v3 needs from me, each with options and a recommendation: who may report and with which reasons; what the reporter, the author, the public and a moderator see in each state of MOD-01; what "restrict" hides and from whom; who is told by e-mail and when; how a Moderator gets the role; one counter-statement per entry and profile or several, its length, whether it can be changed, withdrawn or reported; upload formats, size cap, the separate origin, what K2 and the filter „Mit Konformitätsbericht“ show; the places and the link of the advice note; the list of external directories; „Hoher Kontrast“; and which of these wait for the legal review O-4 — mark those ⚖️ and never word a ⚖️ text yourself.
Round 2 — the draft. docs/SPEC_v3.md as the next full version of the SPEC (SPEC_v2 stays as the second-newest version, SPEC_v1 goes): FA-18 replaced by detailed feature areas with requirements, acceptance criteria, states and transitions, field limits (§7.2), problem types, the new screens and dialogs with screen IDs, the mapping §11 and the phasing §12 updated, §13 with the new open questions; nothing outside step 7 changes except references. With it, as separate lists for my approval: the proposed UX copy keys with German wording for every new screen, dialog, state, error, announcement and e-mail (the UX copy is my document — write its next version only after I approve, exactly as approved); the Handoff §5.3 descriptions of the new screens and dialogs, built from existing patterns (no new component without my OK); the Figma mapping rows "no frame, Handoff §5.3" for the screens S9-30 does not draw.
Between round 2 and round 3 the frames of S9-30 are drawn in a separate chat; round 3 starts when I give you their node IDs.
Round 3 — after my approval and S9-30. TESTING: check the step-7 invariants against SPEC_v3 and propose changes or additions (flip none). ARCHITECTURE: only what SPEC_v3 decides differently, as numbered changes. Handoff and Figma mapping: the frames of S9-30 with their node IDs. The @spec references: 87 client files name docs/SPEC_v2.md — propose renaming them in this pull request or changing the rule of CLAUDE §2 to a pattern; I decide. CLAUDE.md has no room: move text out before adding anything.
Finish with a re-estimate of S9-12 – S9-22 against SPEC_v3 and say which rows of SPRINT_09.md would change.

Way of working:
1. Branch sprint09/S9-11-spec-v3-step7 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-11_spec_v3_step7.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-30 — Figma frames for the new M7 screens

```text
Task S9-30 from docs/sprints/sprint_09/SPRINT_09.md — Figma frames for the new M7 screens
Issues: none (TD-80 is the separate backlog of as-built screens without a frame)
Requirements / invariants: R-P1-01 – R-P1-03, R-VEN-08, R-ENT-02; Handoff §1 (tokens), §3 – §5; A11Y-01, A11Y-09 (as design targets)
Depends on: S9-11 rounds 1 and 2 (the rules and keys of SPEC_v3 approved); before S9-11 round 3 and before S9-15, S9-17, S9-19

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-30 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: the draft of SPEC_v3 and its approved keys (S9-11); Handoff §1 – §5 and the descriptions of S36, S41, S42, S55, S81; figma_code_mapping (the frames of S41, S42, S55 and the components K1 – K6, `pa-entry-card`); UX copy; accessibility_review_procureaccess_v2.md; design_critique_procureaccess_v2.md

Owner decisions for this task: none (the owner approves the frames)
Additional instructions: Normally run in a separate claude.ai chat of the owner, which has the Figma connection. If it runs in Claude Code instead: use the skills /figma:figma-use and /figma:figma-generate-design, work in the file "ProcureAccess" (rPeSyK8NNe3d8AnUEXW9mt) on a page of its own named "M7 (Entwurf)", build only from the library's components and variables (no detached instances, no hard-coded colours), and put German texts from the approved keys only. Frames: (1) the counter-statement beside its entry on S42 and in the entry card of S41 — beside, never instead of the entry, and never styled like a rating or a signal (two-signal principle); (2) the moderator's detail — the version shown to the reporter and the current version, the actions with their reason dialog, the log; (3) S55 step 2 with the upload field and its states: empty, chosen, uploading, refused with a reason, uploaded with replace and remove; (4) K2 „Nachweise“ with the report's format, date, age and download link. Each at 360 and 1280 px, with the error and keyboard-focus states where they exist; the dark appearance only for the counter-statement. Then a design critique (/design:design-critique) and an accessibility review (/design:accessibility-review) of the frames; fix the findings or list them. No code, no change to the repository besides a short protocol docs/sprints/sprint_09/S9-30_m7_figma_frames.md with the node IDs, the findings and what stays without a frame. Do not change existing frames outside the new page.

Way of working:
1. Branch sprint09/S9-30-m7-figma-frames from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-30_m7_figma_frames.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-12 — Moderation server 1: reports and the entry state machine

```text
Task S9-12 from docs/sprints/sprint_09/SPRINT_09.md — Moderation server 1: reports and the entry state machine
Issues: none
Requirements / invariants: R-P1-01 (report part); MOD-01, MOD-06 (report part), ARC-04, API-05 (reports); PUB-13, PRV-* and SIG-* stay green
Depends on: S9-11 merged (SPEC_v3 and the keys approved); S9-04 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-12 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC (the moderation feature area of SPEC_v3, §7.2, §8); ARCHITECTURE §5.5, §5.6, §7.2, §9.1, §12 step 7, ADR-014, C55, C63; TESTING §4.8, §4.10 (ARC-04), §9 step 7; TECH_DEBT §5 (the step-7 row: the policy of moderation:review, EntryVisibility with MOD-01); src/ProcureAccess.Modules.Moderation and its Contracts project; docs/codebase/directory-domain.md, directory-read.md, accounts.md, foundation.md; docs/sprints/sprint_08/S8-11_withdrawal_server.md (P3), S8-26_contracts_deferred_invariants.md

Owner decisions for this task: none (the decisions of S9-11 are in SPEC_v3; anything it leaves open is a stop condition)
Additional instructions: First task of the Moderation server line (window A, attended). (1) The Moderation module gets its DbContext and its own migration history (ADR-014). ContentReport stores the PublishedEntryVersionId that was shown to the reporter; the report endpoint is for signed-in users, with the reasons, limits and rate limit SPEC_v3 names. Reports are private. (2) PublishedEntry.State allows only the transitions of MOD-01. Moderation reaches the entry only through the designated API in Directory.Contracts (ARC-04, with an architecture test) — no setter, no shared table, no second DbContext on the directory schema. Whether a report moves a published entry to Flagged is what SPEC_v3 says. (3) moderation:review gets a policy of its own; the queue read for moderators (reports with entry, the version shown, state) — no action yet. (4) EntryVisibility revisited: write in the plan what each state shows to the public, the author and a moderator as SPEC_v3 defines it, and list every read that S9-13 must change. A report never changes entry content (PUB-13); redaction and the two-signal rules stay untouched. Sentinel tests: report texts and reporter identities appear in no public answer and no log.

Way of working:
1. Branch sprint09/S9-12-moderation-reports-server from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-12_moderation_reports_server.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-13 — Moderation server 2: actions, append-only log, visibility

```text
Task S9-13 from docs/sprints/sprint_09/SPRINT_09.md — Moderation server 2: actions, append-only log, visibility
Issues: none
Requirements / invariants: R-P1-01; MOD-02, MOD-03, MOD-04 (moderation endpoints), MOD-06; R-AUTH-10 and PRV-06 (step-7 part); TEN-06 for the Moderator role; PUB-13
Depends on: S9-12 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-13 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: as S9-12, and: TECH_DEBT §5 (every bullet of the step-7 row), §3.3 (TD-103); docs/sprints/sprint_08/S8-10b_candidate_publication_state.md (P4), S8-18b_s53_my_contributions.md (P4), S8-14a_identity_matches.md (P2), S8-11_withdrawal_server.md (P3, the row lock), S8-17_flow_e_server.md (P6), S8-24_account_step6.md (P2, P3); the protocol of S9-12 (its list of reads to change); docs/codebase/workspace-directory.md, directory-contributions.md, directory-publication.md, account-settings.md

Owner decisions for this task: none (SPEC_v3)
Additional instructions: (1) The actions restrict, withdraw and reinstate for moderators. Each changes only PublishedEntry.State through the designated API and appends a ModerationAction with its reason and the version shown. MOD-02: an integration test runs every action and compares the entry's version rows before and after. MOD-03: ModerationAction has no update or delete path (architecture test and an integration attempt). MOD-04: nothing is hard-deleted by a moderation endpoint. The row lock of S8-10 and S8-11 holds for moderation actions too. (2) Visibility — every bullet of the step-7 row: Restricted on the workspace views and the S32 link; what S53 offers for a restricted item; the identity matches for products whose entries are all withdrawn or restricted; the 409 profile-mismatch that reveals a restricted entry; the interceptor and reinstate (only the path SPEC_v3 allows brings an entry back, a Withdrawn entry stays withdrawn); a restricted entry leaves public answers within Directory:Entries:CacheAge. (3) The e-mails to the author and to the reporter exactly as SPEC_v3 says, through the existing mail pattern, texts by key. (4) Account deletion: the moderation records, reports and counter-statements of a deleted account (step 7's part of R-AUTH-10), and the entries of a detached profile that only a moderator can handle. In the protocol, tick every bullet of the step-7 row: done here, done in S9-12, or left to which task. If the plan shows more than one session, split into a (actions and log) and b (visibility, e-mails, account deletion).

Way of working:
1. Branch sprint09/S9-13-moderation-actions-server from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-13_moderation_actions_server.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-14 — Report an entry: the dialog

```text
Task S9-14 from docs/sprints/sprint_09/SPRINT_09.md — Report an entry: the dialog
Issues: none
Requirements / invariants: R-P1-01 (report part); A11Y-01, A11Y-08, A11Y-09; API-05 (the client's mapping of the report problems)
Depends on: S9-12 merged; the keys approved in S9-11

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-14 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC (the report dialog of SPEC_v3); Handoff §5.3 (the description S9-11 added) and the description of S36; UX copy; docs/codebase/directory-client.md, layout-client.md; docs/sprints/sprint_08/S8-15a_s34_card_s36.md

Owner decisions for this task: none (SPEC_v3)
Additional instructions: The report action on S42 — and on the entry cards of S41 if SPEC_v3 says so — and its dialog: reason, description, the version shown, sign-in required with the return path kept, the rate-limit and error states, the confirmation announced. Anonymous readers see what SPEC_v3 says. There is no Figma frame: follow Handoff §5.3 and compare with S36 for focus, title and announcement. The dialog joins the reflow specs and the axe runs in both appearances, open. This task has the local E2E stack in its wave: the report half of journey J6 (a signed-in user reports a seeded entry).

Way of working:
1. Branch sprint09/S9-14-report-dialog from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-14_report_dialog.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-15 — The moderator's screens

```text
Task S9-15 from docs/sprints/sprint_09/SPRINT_09.md — The moderator's screens
Issues: none
Requirements / invariants: R-P1-01; TEN-06 (the client guard for the Moderator role); A11Y-01, A11Y-08, A11Y-09
Depends on: S9-13 merged; S9-30 (the frame of the moderator's detail); S9-08 (the seeded Moderator); the keys approved in S9-11

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-15 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC (the moderation screens of SPEC_v3); Handoff §5.3 and the description of S81 (list, detail, decision dialogs, log); UX copy; docs/sprints/sprint_08/S8-23_s81_client.md (P2, P3), S8-18b_s53_my_contributions.md; docs/codebase/directory-administration.md, contribute-client.md, workspace-directory.md, layout-client.md

Owner decisions for this task: none (SPEC_v3)
Additional instructions: The moderator's area as SPEC_v3 defines it: the queue of reports; the detail with the entry in the version that was shown to the reporter and in its current version; the actions restrict, withdraw and reinstate with their reason dialogs; the log of the entry. The navigation entry shows only for the role, the route is guarded, and the server's refusal is handled as S81 does. Also what the author sees of an item restricted or withdrawn by moderation on S53, S34 and S32, with the texts of SPEC_v3. The moderator's detail has a frame (S9-30, node IDs in the Figma mapping): compare with it; the queue and the author's views follow Handoff §5.3. Reflow specs and axe in both appearances. This task has the local E2E stack in its wave: journey J6 up to "moderator restricts it" on all five browser projects. If the plan shows more than one session, split into a (queue, detail, actions) and b (the author's views and the journey).

Way of working:
1. Branch sprint09/S9-15-moderation-screens from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-15_moderation_screens.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-16 — Counter-statements (server)

```text
Task S9-16 from docs/sprints/sprint_09/SPRINT_09.md — Counter-statements (server)
Issues: none
Requirements / invariants: R-P1-02; MOD-05, MOD-06 (statement part), TEN-07, API-05 (counter-statements); PRV-* (pseudonymity) and SIG-* stay green
Depends on: S9-13 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-16 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC (the counter-statement of SPEC_v3, §7.2); PRD §7; ARCHITECTURE §5.6; TESTING §4.5 (TEN-07), §4.8; docs/codebase/directory-read.md, accounts.md; docs/sprints/sprint_08/S8-12_contributor_profiles_s50.md, S8-26_contracts_deferred_invariants.md

Owner decisions for this task: none (SPEC_v3)
Additional instructions: CounterStatement as a first-class sibling of the entry, in the Moderation module: posted only by contributor profiles of kind vendor or auditor that SPEC_v3 entitles for that entry (TEN-07), with the version shown, the limits of SPEC §7.2 and a rate limit. It is returned alongside its entry in the product page and entry detail projections — never replacing the entry and never changing its signals (MOD-05 as a contract test). What happens to a statement when the entry is restricted, withdrawn or republished, and whether a statement can be withdrawn or reported, is exactly what SPEC_v3 says; where SPEC_v3 is silent, stop and ask. The author's display follows the pseudonymity rules already built.

Way of working:
1. Branch sprint09/S9-16-counter-statements-server from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-16_counter_statements_server.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-17 — Counter-statement on the pages; journey J6

```text
Task S9-17 from docs/sprints/sprint_09/SPRINT_09.md — Counter-statement on the pages; journey J6
Issues: none
Requirements / invariants: R-P1-02; MOD-05 (client); A11Y-02 (J6), A11Y-01, A11Y-08, A11Y-09
Depends on: S9-16 and S9-15 merged; S9-30 (the frames of the counter-statement)

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-17 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC (the counter-statement of SPEC_v3); Handoff §5.3 and the K components; UX copy; TESTING (journey J6); docs/codebase/directory-client.md, contribute-client.md, layout-client.md; docs/sprints/sprint_08/S8-27_m6_followups_j4.md (how J4 was built), S8-20_s55_steps_4_5_j7.md

Owner decisions for this task: none (SPEC_v3)
Additional instructions: The statement shown alongside its entry on S42 and S41 as SPEC_v3 describes it and the frames of S9-30 show it (compare before pushing) (heading level, the author's profile and kind, the date, the version it refers to), and the form for an entitled profile, reached from where SPEC_v3 says, with the shared profile chooser, the limits, the error summary and the announcement. This task has the local E2E stack in its wave: journey J6 complete — report an entry → moderator restricts it → vendor posts a counter-statement → both visible — on all five browser projects, with axe in both appearances. Flip in TESTING what J6 proves.

Way of working:
1. Branch sprint09/S9-17-counter-statement-client-j6 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-17_counter_statement_client_j6.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-18 — Conformance-report upload (server): file store and separate origin

```text
Task S9-18 from docs/sprints/sprint_09/SPRINT_09.md — Conformance-report upload (server): file store and separate origin
Issues: none
Requirements / invariants: R-P1-03, R-VEN-08, R-DIR-02 (hasReport), R-ENT-02; SEC-04, SEC-05, EXP-05 (file-store part); PUB-05, PUB-08, OPS-* stay green
Depends on: S9-16 merged (the server line); O-S9-9

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-18 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC (the upload of SPEC_v3; change notes v2.76-2, v2.77-2, v2.79-1, v2.110-1); ARCHITECTURE §8.3, §9.7, §10.4, D14; TESTING §4.7, §4.9 (EXP-05); TECH_DEBT §5 (the step-7 row: the file store in the backup and the runbook), §9.4; TECHNICAL.md §4, §7; docs/sprints/sprint_08/S8-17_flow_e_server.md, S8-17b_flow_e_preview.md; docs/sprints/sprint_07/S7-25_directory_search_server.md (decision 2), S7-11_backup_completion.md; the compose files; docs/BASE_IMAGES.md

Owner decisions for this task: O-S9-9: <formats and size cap; where files are stored (a volume on the host, or the bucket); the download origin per environment; the residual risk of D14 (no content scan) accepted: yes / no — decisions and date>
Additional instructions: (1) The file store behind an interface, with generated file names, as decided; ConformanceReport attached to a Flow E entry version. (2) Upload only from authenticated Flow E submitters (SEC-05). Disallowed types, extensions and sizes are refused before anything is stored, the type checked from the content and not only from the name (SEC-04). What happens to the file of a withdrawn or purged entry is what SPEC_v3 says. (3) Download with Content-Disposition: attachment and the restrictive CSP, from the separate origin as decided. Tell me in the plan what I must set up on the server (host name, proxy route, environment variables), and make the stacks work locally and in E2E without it. (4) The search gets hasReport; the read projections get the report's format, date and age (R-DIR-02, K2). (5) The store joins the backup, the restore runbook and the empty-dump check (TECHNICAL.md §7). EXP-05's file-store part becomes active: the anonymous export writes no file. Every new dependency needs a licence check and my OK; prefer none. If the plan shows more than one session, split into a (store, upload, download) and b (search, projections, backup). This is the first package to move to sprint 10 if the line is late: say at the plan whether you see that.

Way of working:
1. Branch sprint09/S9-18-report-upload-server from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-18_report_upload_server.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-19 — Conformance report on S55, in K2 and as a filter on S40

```text
Task S9-19 from docs/sprints/sprint_09/SPRINT_09.md — Conformance report on S55, in K2 and as a filter on S40
Issues: none
Requirements / invariants: R-P1-03, R-VEN-08, R-DIR-02, R-ENT-02; A11Y-01, A11Y-08, A11Y-09
Depends on: S9-18 merged; S9-30 (the frames of S55 step 2 and K2)

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-19 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC (the upload of SPEC_v3; R-DIR-02, R-ENT-02); Handoff (S55 step 2, K2, the S40 filters); Figma mapping (the frames of S9-30 for S55 step 2 and K2); UX copy; docs/codebase/contribute-client.md, directory-client.md; docs/sprints/sprint_08/S8-19_s55_steps_1_3.md, S8-20_s55_steps_4_5_j7.md; docs/sprints/sprint_07/S7-26 (the S40 filters)

Owner decisions for this task: none (SPEC_v3)
Additional instructions: S55 step 2: the upload field with its states — chosen, uploading, refused with the server's reason by key, replace, remove —, with the keyboard and screen-reader behaviour Handoff describes for file fields; compare with the frames of S9-30 (S55 step 2 and K2). The preview and the update mode show the report. K2 „Nachweise“ on S41 and S42: format, date, age and the download link, which leaves the origin — announce that as the UX copy says. S40: the checkbox „Mit Konformitätsbericht“ in the layer order of R-DIR-02, with URL state. This task has the local E2E stack in its wave: J7 extended by an upload and the download check.

Way of working:
1. Branch sprint09/S9-19-report-upload-client from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-19_report_upload_client.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-20 — Advice note and links to external product directories

```text
Task S9-20 from docs/sprints/sprint_09/SPRINT_09.md — Advice note and links to external product directories
Issues: none
Requirements / invariants: R-P1-04, R-P1-05; A11Y-01, A11Y-09
Depends on: S9-11 merged; O-S9-10

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-20 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC (R-P1-04, R-P1-05 as detailed in SPEC_v3); UX copy (projects.detail.noResults.werteit, directory.empty.werteit); docs/codebase/workspace-candidates.md, directory-client.md, operations.md; TECHNICAL.md (settings; the release check); docs/sprints/sprint_07/S7-14_release_pipeline.md

Owner decisions for this task: O-S9-10: <the advice link and the list of external directories (name and address each) — or "not yet": then both are built configurable and stay hidden; date>
Additional instructions: (1) The WERTE.IT advice note with a configurable link at the two places SPEC names; hidden while the setting is empty; the release check refuses a placeholder link in production. (2) The list of external product directories (configurable: name and https address), shown in the add-product menu of the workspace flow as SPEC_v3 describes, opening the way the UX copy announces; hidden while the list is empty. Serve the settings the way the client already receives public settings; document them in TECHNICAL.md. Invent no content: names and addresses come from me.

Way of working:
1. Branch sprint09/S9-20-advice-note-external-directories from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-20_advice_note_external_directories.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-21 — Step-7 debt: role changes on record, stale permissions

```text
Task S9-21 from docs/sprints/sprint_09/SPRINT_09.md — Step-7 debt: role changes on record, stale permissions
Issues: #488 (#544 is named, closed only if nothing is to build)
Requirements / invariants: TEN-06; R-ADM-02; PRV-06
Depends on: S9-13 and S9-15 merged (the append-only pattern, the moderator's navigation entry); the IdentityAccess migration branch free

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-21 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 488, gh issue view 544) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.2 (TD-43, #488), §3.3 (TD-103), §5 (the step-7 row), §6 (#544); docs/sprints/sprint_08/S8-22a_s81_requests.md (O-S8-5, the administration log), S8-23_s81_client.md (P3), S8-24_account_step6.md (P3, R6), S8-05_other_user_marker.md (R6); TECHNICAL.md (granting roles); docs/codebase/accounts.md, session.md

Owner decisions for this task: none (#544: silent, the anonymous draft kept — TECH_DEBT §6 proposal; tell me if you see a reason against it)
Additional instructions: (1) TD-43: grants and revokes of platform roles (PlatformAdmin, Moderator, CatalogEditor) are stored append-only with actor, subject, role and time, in the place the plan argues for (IdentityAccess owns the roles); the console command writes it too. (2) #488: an open tab learns of a changed role without a page load — reuse the marker mechanism of S8-05 if it can carry it, otherwise propose; the menu entries of S81 and of the moderator's area follow. (3) TD-103, third bullet: a publication from a second session during an account deletion cannot leave an entry under a detached profile — a deterministic test first, then the fix. (4) #544: record the decision in SPEC §13 and close the question; build nothing unless the decision asks for it. ⚖️: the stored actor id after that account's deletion is an item of the legal review (TD-121) — implement it as the administration log does and name it in the protocol.

Way of working:
1. Branch sprint09/S9-21-role-audit-stale-permissions from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-21_role_audit_stale_permissions.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-22 — Contracts and the deferred invariant parts of step 7; M7 exit

```text
Task S9-22 from docs/sprints/sprint_09/SPRINT_09.md — Contracts and the deferred invariant parts of step 7; M7 exit
Issues: none
Requirements / invariants: MOD-01 – MOD-06, TEN-07, TEN-06, SEC-04, SEC-05, ARC-04, API-05, EXP-05
Depends on: S9-13, S9-16 and S9-18 merged (S9-18 moved to sprint 10: then without the upload part, recorded)

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-22 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TESTING §4, §9 step 7, §10, §12; docs/sprints/sprint_08/S8-26_contracts_deferred_invariants.md (the pattern; OP3, OP4); TECH_DEBT §5 (deferred invariant parts), §3.4 (TD-134); the protocols of S9-12, S9-13, S9-16, S9-18

Owner decisions for this task: none
Additional instructions: The exit check of step 7 on the server side, as S8-26 was for step 6. Every invariant of TESTING §9 step 7 is active with a tagged test, or its deferred part is recorded with the reason. API-05 for the report, moderation, counter-statement and upload endpoints: the problem types, and no 4xx that reveals the existence of a restricted entry. TEN-06 for the Moderator role over every moderation route (PlatformRoleEndpointsTests lists them). The public-data scan covers the new public fields and excludes ContentReport and ModerationAction. Redaction sentinels through the report, action and statement paths. EXP-05 complete. No product change unless a contract fails — then stop and report. List what remains for the legal review (⚖️) and for M7.6.

Way of working:
1. Branch sprint09/S9-22-contracts-step7-exit from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-22_contracts_step7_exit.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-23 — Documentation session

```text
Task S9-23 from docs/sprints/sprint_09/SPRINT_09.md — Documentation session
Issues: none (TD-135)
Requirements / invariants: none
Depends on: every P0 task except S9-24 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-23 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: docs/sprints/sprint_08/S8-09_documentation_session.md (P1 – P7); TECH_DEBT §3.6 (TD-135, TD-79); docs/codebase/README.md, claude-md-history.md, quality.md, session.md, commands.md; TECHNICAL.md; the protocols of this sprint (their open points on documents)

Owner decisions for this task: none
Additional instructions: No product code. (1) Room in CLAUDE.md: move the details of the E2E rule to docs/codebase/quality.md, the session details to session.md and the E2E command block of §5 to commands.md, each leaving one sentence and a pointer; record it in claude-md-history.md; at least 2 000 characters free afterwards. (2) docs/codebase/ after M7: the Moderation area has its file and its rows; no file reaches 40 000 characters. (3) TECHNICAL.md: the moderator's runbook (granting the role, handling a report, reinstating, where the log is), the upload store and its origin, the new settings. (4) The two-versions rule: list every document in docs/ that has more than two versions, for me to delete — do not delete ROADMAP or SPEC versions yourself, ask. (5) A list for my control chat of what TECH_DEBT_v9 should resolve or correct, from this sprint's protocols.

Way of working:
1. Branch sprint09/S9-23-documentation-session from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-23_documentation_session.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-24 — SECURITY.md and Prettier in CI

```text
Task S9-24 from docs/sprints/sprint_09/SPRINT_09.md — SECURITY.md and Prettier in CI
Issues: none (TD-77)
Requirements / invariants: none
Depends on: every other task merged and no other branch open; O-S9-7

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-24 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.5 (TD-77), §9.2 (SECURITY.md, S6-30 P6); README.md; .prettierrc; .github/workflows/ci.yml; docs/sprints/sprint_05/S5-32_design_fidelity.md (R4)

Owner decisions for this task: O-S9-7: <Prettier: enforce or drop — decision and date>
Additional instructions: Two pull requests. (1) SECURITY.md for the public repository: how to report a vulnerability privately (GitHub private vulnerability reporting; ask me for the contact), what is in scope, no internal team context. (2) Prettier as decided: if enforced, one pull request that only formats (no other change; run it when no other branch is open — ask me), then a stage-1 CI check; if dropped, remove the config and its mentions.

Way of working:
1. Branch sprint09/S9-24-security-md-prettier from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-24_security_md_prettier.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

---

## On arrival — only when the input is there

### S9-25 — Backup part b and the staging leftovers *(on arrival)*

```text
Task S9-25 from docs/sprints/sprint_09/SPRINT_09.md — Backup part b and the staging leftovers
Issues: #455, #517, #469
Requirements / invariants: R-ADM-04; API-04, OPS-01 stay green
Depends on: the owner's bucket, data processing agreement and alert address; O-S9-11; staging current (TD-119); the owner at the server

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-25 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 455, gh issue view 517, gh issue view 469) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECHNICAL.md §4, §6, §7; TECH_DEBT §3.2 (TD-92, TD-110, #469, TD-119); docs/sprints/sprint_07/S7-11_backup_completion.md (OP1 – OP5), S7-10_staging_from_ci.md (§5, §6), S7-10_staging_checklist.md, S7-04_documentation_session.md (P6); docs/sprints/sprint_08/S8-02_quick_wins.md (OP1: SMTP_HOST, SMTP_PORT)

Owner decisions for this task: O-S9-11: <bucket and region, ALERT_EMAIL_TO, the rehearsal date; #469: (b) the outside monitor asks only /health/live / other — decisions and date>
Additional instructions: Gated: start only when I confirm that the bucket exists. You cannot reach the server: you prepare, I do the steps there. (1) A step list for me: OFFSITE_S3_* and ALERT_EMAIL_TO set before deploying; what to check after the next nightly run (the second, larger dump of TD-110); the settings S7-10 could not check on the server; pg_trgm; staging's SMTP_HOST and SMTP_PORT (they must name Lettermint on 587 or be removed). (2) The restore rehearsal on staging per TECHNICAL.md §7.5 (ETagEpoch raised), recorded in this folder with what I report back. (3) #469 as decided, with TECHNICAL.md §6. (4) The automatic proof that no proxy compresses /api/ waits for an active release on staging: record it, do not fake it. Never touch my local development database or volumes; no secret in the repository or in the protocol.

Way of working:
1. Branch sprint09/S9-25-backup-staging-rehearsal from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-25_backup_staging_rehearsal.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-26 — Release 2026.1 with the project team's priorities *(on arrival)*

```text
Task S9-26 from docs/sprints/sprint_09/SPRINT_09.md — Release 2026.1 with the project team's priorities
Issues: #299
Requirements / invariants: CAT-02, CAT-09, CAT-23; R-ADM-01
Depends on: the filled Excel file from the accessibility expert (O-1/K-1)

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-26 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 299) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: kriterienkatalog_2026_1_luecken and kriterienkatalog_bit_inklusiv; SPEC R-ADM-01, §13 (O-1, K-1, K-6, O-14, O-16); TECHNICAL.md §5.1; TECH_DEBT §3.2 (TD-110: no active release on staging), §3.3 (#299, TD-124), §9.4 (the rows on 2026.x and on a second active release); docs/sprints/sprint_03/S3-27, S3-15, S3-16, S3-17; docs/sprints/sprint_07/S7-20_criterion_splits.md, S7-13_s12_reload.md (P3); docs/sprints/sprint_08/S8-17_flow_e_server.md (P7, R6), S8-20_s55_steps_4_5_j7.md (P2); docs/codebase/catalog.md

Owner decisions for this task: none
Additional instructions: On arrival only. The input is the Excel file I give you (ProcureAccess_Prioritaeten_Kriterienkatalog_2026_1.xlsx): sheet „Kriterien“ — per criterion Nr., Stufe (A – Mindestanforderung / B – Bewertungskriterium / Hinweis → level A / B / Info), Gewichtung, Begründung, Verständlicher Titel, Kurzbeschreibung, Erläuterung; sheet „Abweichungen“ — per row Nr., Anwendungstyp, Verwendungszweck („alle“ = not set), Stufe, Gewichtung, Begründung; sheets „O-14 Prioritätsstufen“ and „O-16 Bewertungsstufen“ — the expert's verdict on the terms and explanations (report them to me; the UX copy is my document). Begin by checking completeness and tell me what is missing before you plan: every criterion needs a level and a rationale; nothing else is required. Carry the values into the release folder exactly as delivered — never invent, complete or reword a priority or a text; the column „Anmerkung an Philipp“ is for me, list its entries. A stored release never changes: if 2026.1 is imported in any environment I name, the folder becomes the next version. Validate, import and activate in development; give me the commands for staging. Before the staging commands: tell me whether a request repeated across the activation is still refused with 400 (TD-124) and whether a new statement may name an inactive use case (S8-17 P7) — a fix is its own small pull request that I approve first. Decide #299 with me.

Way of working:
1. Branch sprint09/S9-26-release-2026-1 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-26_release_2026_1.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-27 — Legacy removal after the activation of 2026.1 *(on arrival)*

```text
Task S9-27 from docs/sprints/sprint_09/SPRINT_09.md — Legacy removal after the activation of 2026.1
Issues: #52, #158
Requirements / invariants: CAT-10 retired; ARC-05 decided; A11Y-02 (J1 on the active release)
Depends on: S9-26 active where intended

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-27 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 52, gh issue view 158) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §5 (the first row, "Legacy filter"), §9.3, §9.4 (the row on S8-31), §3.3 (TD-70); ARCHITECTURE §12, §16.5 O-32; docs/sprints/sprint_08/S8-25_legacy_directory_removal.md (P1; what the legacy filter still holds), S8-09_documentation_session.md (P5); eslint.config.js (LEGACY_EXCEPTIONS); docs/codebase/configurator.md, catalog.md

Owner decisions for this task: none
Additional instructions: On arrival only. Remove the legacy filter /filters with configuratorReleaseGuard's switch, LEGACY_FILTER_PATH and the navigation constants; CAT-10 with ExistingCatalogSeed, LegacyCatalogReadTests and ProductsByCriteriaFilterTests (retired in TESTING with the reason); marked and ngx-markdown with their provider (O-32: the legal pages keep the project's parser unless I say otherwise); the three M2 entries of LEGACY_EXCEPTIONS; the stepper icons create, done, warning; /filters as the default path of scripts/smoke-dev-server.mjs; whatever S8-25 left for the filter. TD-70: the procedure keys of „Art der Prüfung“ served by the API. ARC-05 has no subject once the filter is gone: propose retiring it or keeping it as "no generic CRUD base"; I decide. The test release T.1 stays for E2E. Tick every item of TECH_DEBT §5's first row in the protocol.

Way of working:
1. Branch sprint09/S9-27-legacy-removal from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-27_legacy_removal.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-28 — The legal review worked in *(on arrival)*

```text
Task S9-28 from docs/sprints/sprint_09/SPRINT_09.md — The legal review worked in
Issues: #527
Requirements / invariants: PRV-06, PRV-07, R-AUTH-10 and the conditional invariants of TESTING §10; the ⚖️ texts of the UX copy
Depends on: the answers of the team's lawyer (the returned question list); the owner, attended

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-28 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 527) and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.2 (TD-121, TD-62, TD-93), §6 (O-27, O-37, O-38), §9.4 (a delayed purge; the consent wording); SPEC §13 (O-4), §14; ARCHITECTURE §16.2.1; TESTING §4.12, §10; UX copy (the ⚖️ texts); docs/sprints/sprint_08/S8-24_account_step6.md (P1, P4), S8-11_withdrawal_server.md (P8), S8-13_flow_d_server.md (P7), S8-12_contributor_profiles_s50.md (P3), S8-22a_s81_requests.md (P2)

Owner decisions for this task: none (the answers are the input; every change is approved part by part)
Additional instructions: On arrival only, attended. The input is the answered question list I give you (a Word file with the column „Kommentar / Antwort“). It stays outside the repository and its answers are internal: quote none of them in the repository, in the protocol or in a pull request — write only the resulting rule and "legal review, <date>". Begin with a table for me, in the chat only: per question the answer in one line, what it changes (a text, a rule, a setting, nothing) and the size; list unanswered or unclear questions — do not interpret an unclear answer, ask. Then a plan in parts that I approve one by one: ⚖️ texts exactly as given, never reworded, with Directory:Contribution:ConsentTextVersion and the client's CONSENT_TEXT_VERSION raised in the same release; each changed rule with its conditional invariant of TESTING §10 made active or retired. Split by rule if it is more than one session. The IT-law questions were not asked: list which built rules therefore stay placeholders.

Way of working:
1. Branch sprint09/S9-28-legal-review from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-28_legal_review.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S9-29 — „Hoher Kontrast“ *(on arrival)*

```text
Task S9-29 from docs/sprints/sprint_09/SPRINT_09.md — „Hoher Kontrast“
Issues: none (TD-69)
Requirements / invariants: R-P1-06, R-SET-04; A11Y-01, A11Y-08
Depends on: the H2 design (token values) and its accessibility review, from the owner

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_09.md the row of S9-29 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v8.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-SET-03, R-SET-04; Handoff §1.2; TECH_DEBT §3.1 (TD-69); docs/sprints/sprint_07/S7-19_dark_theme_release.md (the pattern), S7-16_prepilot_polish.md (.contrast-more); docs/codebase/account-settings.md, client-shell.md, quality.md

Owner decisions for this task: none (the values are the input)
Additional instructions: On arrival only: start when I give you the reviewed H2 values. The pattern is S7-19, the release of the dark theme: pin the reviewed values as tokens, enable the option on S60, let the API accept contrast: "high"; decide with me what a system that asks for more contrast gets by default (today the reviewed standard theme, S7-16). Axe and the reflow specs in the third appearance: say in the plan what that does to the E2E run time and propose a subset if it doubles. Never derive or adjust a colour value yourself.

Way of working:
1. Branch sprint09/S9-29-high-contrast from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_09/S9-29_high_contrast.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

---

## Appendix — generic template (for later sprints)

Replace `<S>` with the sprint number (e.g. 10), `<SS>` with the two-digit sprint folder number (e.g. 10) and `<v>` with the current tech-debt register version. Name documents without version numbers. Check that new decision IDs are not used yet.

```text
Task S<S>-<NN> from docs/sprints/sprint_<SS>/SPRINT_<SS>.md — <title of the row>
Issues: <#n, … | none>
Requirements / invariants: <R-… / INV IDs the task activates or must keep green>
Depends on: <tasks, owner decisions | nothing>

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_<SS>.md the row of S<S>-<NN> plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view <n>) and their entries in TECH_DEBT_v<v>.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: <documents and sections without version numbers, and earlier task protocols in docs/sprints/ that the row or an issue points to>

Owner decisions for this task: <none | O-S<S>-n: <decision> (decided <date>)>
Additional instructions: <none | …>

Way of working:
1. Branch sprint<SS>/S<S>-<NN>-<topic> from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S8-10a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8. Every required check must be green on the pull request before you report it as ready; never propose merging around a red check.
5. Write the protocol docs/sprints/sprint_<SS>/S<S>-<NN>_<topic>.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area with the next free number, its row in README.md §3, its short entry in summary.md, its folders and files in layout.md — the client's in layout-client.md —, a new manual check or command in commands.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase — it has no room: move text out first and record that in docs/codebase/claude-md-history.md; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```
