# Sprint 08 — task prompts for Claude Code

> **Status:** v1 (2026-12-04). Companion to `SPRINT_08.md`: one ready-to-paste prompt per task, built from the generic template at the end of `docs/sprints/sprint_07/TASK_PROMPTS.md` as S7-04 left it (repeated, updated, at the end of this file). Claude Code implements; the owner's control chat for sprint 08 takes the decisions and reviews the reports. The model per task is the owner's choice and is not part of the prompts.
> **How to use:** copy the block of the task into a new Claude Code session (or a worktree session for parallel work). Replace only the placeholders in `<…>` after "Owner decisions for this task" (decisions not yet taken, see "Open placeholders"). `<invariant ID>`, `<NN>`, `<n>`, `<Name>`, `<area>`, `<topic>` or `<date>` elsewhere in a prompt are naming patterns for Claude Code, not placeholders for you. Everything else is filled in from `SPRINT_08.md`, `TECH_DEBT_v7.md` and the GitHub issues and pull requests as of 2026-12-04.
> **Changes to the template since sprint 07:** "Read first" and step 5 name `docs/codebase/` (the split of `CODEBASE_v1.md`, S7-04); step 6 allows a closing keyword only for issues the pull request finishes (lesson of #236, TECH_DEBT_v7 §7); step 2 names S7-27a/b as the example of a split. The local E2E stack belongs to the journey task of a wave, not to a fixed window. Decision IDs `O-S8-n` are this sprint's; O-25 – O-33 (ARCHITECTURE §16.5), O-S6-8 and O-S7-14 keep their names.
> **Floating task:** S7-18 (fixes after the tester's pass, O-S7-14) keeps its prompt in `docs/sprints/sprint_07/TASK_PROMPTS.md`; start it with prompt 5 below.

---

## Overview

Prompts are listed in task-ID order; the working order is in "Running order (waves)" below.

| Task | Title | Issues | Can start |
|---|---|---|---|
| S8-01 | Name the cause of the flaky unit test | #498 | ready (first) |
| S8-02 | Quick wins: legacy package, dead Sass, shared test helper, SMTP variables, importer lock, hook exit code | #479 | ready (subagent batch) |
| S8-03 | Accessibility defects found without the tester: S80 after a repeated 5xx, session warning at 400 %, reduced-motion switch | #467, #502, #468 | after O-S8-1 (subagent batch) |
| S8-04 | E2E environment for the E2E stack | #506 | ready (subagent batch) |
| S8-05 | A tab in use notices another user; why the page changed; organisation switch announced | #484, #487 | after O-S8-2 |
| S8-06 | Backup part b and the staging leftovers | #455, #517, #469 | gated: after the owner's bucket and O-S8-3 |
| S8-07 | Dates in the server's time zone on the client | none (TD-108) | ready (subagent batch) |
| S8-08 | Dependabot weekly batch | PR #493 | when no other branch changes a lock file |
| S8-09 | Documentation session | none | last |
| S8-10 | Flow B, server: publish and republish a candidate | none | after S8-01 (attended) |
| S8-11 | Withdrawal for entries of every kind and for reports, with the content purge | #516 | after S8-10 and O-S8-4 (attended) |
| S8-12 | Contributor profiles: server and S50 | none | after S8-01 |
| S8-13 | Flow D, server: experience report and product request | none | after S8-11, S8-12 and O-S8-10 (attended) |
| S8-14 | S35 „Im Produktverzeichnis veröffentlichen“: blocked states and the four steps | none | after S8-10, S8-12 |
| S8-15 | Publication card of S34, update mode, withdraw dialog S36, removed candidates; journey J2 complete | none | after S8-14, S8-11 (local E2E) |
| S8-16 | S51 experience report and S52 product request; journey J3 *(split 2026-12-09: S8-16a S51 — done, `S8-16a_s51.md`; S8-16b S52 and J3 — done, `S8-16b_s52_j3.md`)* | none | after S8-13, S8-12 (local E2E) |
| S8-17 | Flow E, server: vendor and auditor publication | none | after S8-13 (attended) |
| S8-18 | S53 „Beitragen – Meine Beiträge“ | none | after S8-11, S8-13, S8-15 and O-S8-10 |
| S8-19 | S55 „Prüfergebnis veröffentlichen“: steps 1 – 3 | none | after S8-17, S8-12 |
| S8-20 | S55 steps 4 – 5, republish from S53; journey J7 | none | after S8-19, S8-18 (local E2E) |
| S8-21 | „Merken“: a directory product becomes a candidate; name-match hint | none | after S8-15 |
| S8-22 | S81, server: product requests and merging duplicates *(split 2026-12-10: S8-22a the product requests — done, `S8-22a_s81_requests.md`; S8-22b the merge and the folding of the directory reads — done, `S8-22b_merge_folding.md`)* | none | after S8-17, S8-13 and O-S8-5 (attended) |
| S8-23 | S81, client: product-identity administration | none | after S8-22 |
| S8-24 | Account deletion and data export for step 6 | none | after S8-11, S8-12, S8-13 |
| S8-25 | The legacy directory goes | #82 | after S8-01 (alone on the root store and navigation) |
| S8-26 | Contracts across the three write paths and the deferred invariant parts | none | after S8-10, S8-13, S8-17, S8-22 (attended) |
| S8-27 | M6 follow-ups: comparison journey J4, test gaps, same-named lists | #515, #482 | after S8-25 and O-S8-6 (local E2E) |
| S8-28 | Production deploy workflow | #480, #481 | stretch, after P0 |
| S8-29 | SECURITY.md and Prettier in CI | none (TD-77) | stretch, last |
| S8-30 | Release 2026.1 with the project team's priorities | #299 | on arrival (the Excel file) |
| S8-31 | Legacy removal after the activation of 2026.1 | #52, #158 | on arrival, after S8-30 |

## Open placeholders

| Placeholder | Where | Fill in after |
|---|---|---|
| O-S8-1 (#502 and #468 fix choices) | S8-03 | owner choice (D1) |
| O-S8-2 (user marker, two UX keys) | S8-05 | owner choice (D1) |
| O-S8-3 (bucket, alert address, #469) | S8-06 | owner choice, when the bucket exists |
| O-S8-4 (cache age of public directory answers) | S8-11 | owner choice (before S8-11) |
| O-S8-5 (administration log) | S8-22 | owner choice — decided 2026-12-10: (a) |
| O-S8-6 (same-named lists) | S8-27 | owner choice |
| O-S8-7 (production sender, digests, `PRODUCTION_URL`) | S8-28 | owner choice (stretch) |
| O-S8-8 (Prettier) | S8-29 | owner choice (stretch) |
| O-S8-9 (O-33 „Mit Konformitätsbericht“) | S8-09 | owner choice (before the last task) |
| O-S8-10 (reports: update and earlier versions) | S8-13, S8-18 | owner choice (before S8-13) |

O-S6-8 (2026.1 as a G-P criterion) needs no prompt.

## Rules for running tasks

- **S8-01 first.** Free disk space before parallel sessions (TD-74).
- **Directory server line (one attended session, in order):** S8-10 → S8-11 → S8-13 → S8-17 → S8-22 → S8-26. The Directory module allows one open migration branch at a time; these tasks carry the two-signal and privacy invariants and the row lock.
- **Screens follow their server task** in the other windows: S8-14 → S8-15 (Flow B), S8-16 and S8-18 (Flow D), S8-19 → S8-20 (Flow E), S8-23 (S81), S8-21 („Merken“).
- **On arrival:** S7-18 after the tester's pass, S8-06 after the owner's bucket, S8-30 and S8-31 after the filled Excel file. If their input does not arrive, they move to sprint 09 uncounted.
- **EF migrations:** one open branch per context — Directory (S8-10, S8-11, S8-13, S8-17, S8-22), IdentityAccess (S8-12, then S8-24), Workspace (S8-10, then S8-21), legacy (S8-25, then S8-31).
- **Files in common:** S34 and the candidate views (S8-14 → S8-15 → S8-21), the shared profile chooser (S8-12 before S8-14, S8-16, S8-19), the shared S36 (S8-15 before S8-18), the root store and the main navigation (S8-25 early; S8-18 later), `reflow.spec.ts` (every screen task adds its page — rebase, never rewrite), the lock files (S8-08 alone), the workflows (S8-02 before S8-28).
- **TESTING versions:** almost every M6 task flips an invariant; the later PR rebases and renumbers.
- **Local E2E:** one session at a time (shared host ports). In each wave it belongs to the task marked "local E2E" (the journeys J2, J3, J7, J4); every other window puts prompt 1 in front.
- **Stretch tasks** (S8-28, S8-29) only after all P0 tasks; S8-29's formatting PR only when no other branch is open.
- **After each task:** the report and the protocol go to the control chat, which checks them against the row and the Definition of done, settles open decisions and fills the placeholders of the next task.
- **End of sprint:** close-out table in `SPRINT_08.md` and `TECH_DEBT_v8.md` (process step 14).

---

## Running order (waves)

At most three windows at a time: **A** is the attended Directory server line; **B** and **C** run beside it. Every task gets a new session in its own worktree (`claude --worktree s8-nn`, or `/clear` before the next task). A wave starts only when the PRs in the last column are merged. If B or C finishes early, it waits; never pull a task forward whose dependency is still open.

Before wave 1: free disk space (TD-74); the owner decisions O-S8-1 – O-S8-10 filled in above (wave 1 needs none, wave 2 needs O-S8-1).

| Wave | Window A (attended) | Window B | Window C | Next wave once merged |
|---|---|---|---|---|
| 1 | S8-01 (flaky unit test) | Subagent batch S8-02, S8-07 (prompt 2) | S8-12 (profiles, S50) | S8-01, S8-12 |
| 2 | S8-10 (Flow B, server) | S8-25 (legacy directory goes) | Subagent batch S8-03, S8-04 (prompt 3) | S8-10, S8-25 |
| 3 | S8-11 (withdrawal, purge) | S8-14 (S35) | S8-05 (other user in a tab), then S8-08 | S8-11, S8-14 |
| 4 | S8-13 (Flow D, server) | S8-15 (S34 card, S36, **J2 — local E2E**) | S8-06 if the bucket is there (with the owner) | S8-13, S8-15 |
| 5 | S8-17 (Flow E, server) | S8-16 (S51, S52, **J3 — local E2E**) | S8-18 (S53) | S8-17, S8-16, S8-18 |
| 6 | S8-22 (S81, server) | S8-19 (S55 steps 1 – 3) | S8-21 („Merken“), then S8-24 | S8-22, S8-19, S8-21 |
| 7 | S8-26 (contracts, deferred invariants) | S8-20 (S55 steps 4 – 5, **J7 — local E2E**) | S8-23 (S81, client) | S8-26, S8-20, S8-23 |
| 8 | S8-27 (**J4 — local E2E**, follow-ups) | stretch S8-28 | – | S8-27 |
| 9 | S8-09 (documentation, last), then stretch S8-29 alone | – | – | sprint end |

After each report: the result goes to the control chat, the owner merges, the table goes on. The tasks on arrival — S7-18, S8-06, S8-30, S8-31 — take any free window B or C once their input is there (prompt 5).

### Prompt 1 — put in front of every task prompt that does not have the local E2E stack

```text
Another session uses the local E2E stack at the same time. Do not start it; leave E2E to CI and say so in the protocol.
```

### Prompt 2 — subagent batch of wave 1 (window B)

```text
Run the tasks S8-02 and S8-07 from docs/sprints/sprint_08/TASK_PROMPTS.md in parallel: one subagent per task, each in its own git worktree (isolation: worktree), model Opus 5.5.

Give each subagent the complete prompt block of its task (the text inside its ```text block) unchanged, plus these rules:
- You cannot ask the owner. Write the plan of step 2 at the top of your protocol instead of waiting for approval, then implement it.
- If a stop condition of step 2 applies (contradiction, missing UX key, owner decision, new dependency) or the plan needs more than one session: stop before pushing and report the question.
- Do not start the local E2E stack; leave E2E to CI.
- Push the branch and open the PR. Do not merge.

Wait for both. Then give me one combined report: per task the PR link, protocol path, CI status, open questions and deviations. Check whether the PRs touch the same files; if they do, give me a merge order.
```

The model in this prompt is the owner's choice and may be changed.

### Prompt 3 — subagent batch of wave 2 (window C)

Prompt 2 with the first line changed to `Run the tasks S8-03 and S8-04 …`. Fill in O-S8-1 in the prompt block of S8-03 first.

### Prompt 4 — continue after a split (e.g. S8-10a merged)

```text
Continue with S8-10b as agreed in the plan of S8-10a (see docs/sprints/sprint_08/S8-10a_*.md, section 5). Use the prompt block of S8-10 in docs/sprints/sprint_08/TASK_PROMPTS.md with branch sprint08/S8-10b-<topic> and protocol S8-10b_<topic>.md. Start from an up-to-date main that contains S8-10a.
```

The same for any other split, with its ID.

### Prompt 5 — start a task on arrival

```text
The input for <S7-18 | S8-06 | S8-30 | S8-31> has arrived: <what arrived and where it is — issue numbers of the tester's findings, the bucket and alert address, the path of the filled Excel file>. Run that task: read its prompt block (S7-18 in docs/sprints/sprint_07/TASK_PROMPTS.md, the others in docs/sprints/sprint_08/TASK_PROMPTS.md) and follow it exactly; for S7-18 use branch and protocol names of the sprint that is running. Begin by checking that the input is complete, and tell me what is missing before you plan.
```

---

## P0 — committed

### S8-01 — Name the cause of the flaky unit test

```text
Task S8-01 from docs/sprints/sprint_08/SPRINT_08.md — Name the cause of the flaky unit test
Issues: #498
Requirements / invariants: R-MET-01; every unit test stays green
Depends on: nothing

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-01 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 498) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.4 (#498); docs/sprints/sprint_07/S7-16_prepilot_polish.md (P2); tests/…/UsageEventBackgroundWriterTests and the background writer of the usage events (docs/codebase/, search S1-23); CLAUDE §3 (test rules)

Owner decisions for this task: none
Additional instructions: First task of the sprint. Reproduce the failure of Write_StoreThrowsUnexpectedly_DropsThatBatchAndKeepsRunning in the full unit suite (it failed in 3 of 5 local runs, never in CI) and decide whether the test or the writer is wrong: a race between the dropped batch and the next write, a shared static, test order or the fake clock. A product defect gets a test that fails before the fix. No sleep, no retry, no skipped test. Show 20 consecutive green runs of the unit suite in the protocol.

Way of working:
1. Branch sprint08/S8-01-flaky-unit-test from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-01_flaky_unit_test.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-02 — Quick wins: legacy package, dead Sass, shared test helper, SMTP variables, importer lock, hook exit code

```text
Task S8-02 from docs/sprints/sprint_08/SPRINT_08.md — Quick wins: legacy package, dead Sass, shared test helper, SMTP variables, importer lock, hook exit code
Issues: #479
Requirements / invariants: CAT-23 stays green; SEC-10 stays green
Depends on: nothing

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-02 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 479) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.3 (TD-95, TD-104, TD-96), §3.2 (#479); docs/sprints/sprint_07/S7-02_quick_wins.md (P1), S7-16_prepilot_polish.md (P3), S7-08_workspace_correctness.md (OP3), S7-11_backup_completion.md (OP4, R7), S7-20_criterion_splits.md (R3, P3), S7-10_staging_from_ci.md (OP9); docs/sprints/sprint_06/S6-10a_users_identityaccess.md (P3)

Owner decisions for this task: none
Additional instructions: One PR, one commit per item. (1) Remove Microsoft.AspNetCore.Identity.EntityFrameworkCore and the Identity global usings from the host project if nothing needs them. (2) Dead Sass in _theme-colors.scss ($secondary-palette, $error-palette, the unused @use). (3) WaitForLockWaitersAsync once, in the integration test infrastructure. (4) Compose passes Email__Smtp__Host and __Port from SMTP_HOST and SMTP_PORT, so the relay is named once; .env.example and TECHNICAL.md follow. (5) An advisory lock in the catalog importer so two imports at the same moment cannot interleave (a deterministic test). (6) The deploy workflow's hook step prints curl's exit code instead of "no answer". (7) Registration and its confirmation token in one transaction, behaviour unchanged. Do not touch #493 (S8-08 owns the dependency updates).

Way of working:
1. Branch sprint08/S8-02-quick-wins from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-02_quick_wins.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-03 — Accessibility defects found without the tester: S80 after a repeated 5xx, session warning at 400 %, reduced-motion switch

```text
Task S8-03 from docs/sprints/sprint_08/SPRINT_08.md — Accessibility defects found without the tester: S80 after a repeated 5xx, session warning at 400 %, reduced-motion switch
Issues: #467, #502, #468
Requirements / invariants: R-SHL-04, R-SHL-08, R-AUTH-06; A11Y-01, A11Y-03, A11Y-06, A11Y-09; TESTING §12.4 (suppression list empty)
Depends on: O-S8-1

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-03 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 467, gh issue view 502, gh issue view 468) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.1 (#502, #467, #468); TESTING §12.4; Design handoff §1.7 (motion), §5.3 (session warning); docs/sprints/sprint_07/S7-01_e2e_causes.md (P1, P2), S7-19_dark_theme_release.md (P3); e2e/support/axe-suppressions.ts; docs/codebase/client-shell.md and session.md

Owner decisions for this task: O-S8-1: <#502 fix choice; #468 fix choice — decisions and date>
Additional instructions: Three commits. #467: while S80 already shows in place, a second 5xx must again set the title, move the focus to the H1 and announce — the error interceptor calls PageTitleStrategy.changePageInPlace as the issue proposes, or better if you find it. #502: the session warning at 400 % zoom (320 px) as decided; then remove its entry from e2e/support/axe-suppressions.ts so the list is empty again, and keep the reflow case. #468: the appearance switch under reduced motion as decided; a test that no inherited colour changes over several frames. A regression test per defect.

Way of working:
1. Branch sprint08/S8-03-a11y-defects from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-03_a11y_defects.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-04 — E2E environment for the E2E stack

```text
Task S8-04 from docs/sprints/sprint_08/SPRINT_08.md — E2E environment for the E2E stack
Issues: #506
Requirements / invariants: SEC-06, OPS-01, OPS-04 stay green
Depends on: nothing (CI verifies; a local run only with enough disk space, TD-74)

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-04 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 506) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.4 (#506), §5 ("E2E: no E2E environment"); TESTING §6.3; docs/sprints/sprint_05/S5-14_e2e_users_account_journey.md (P5, R2); docs/sprints/sprint_07/S7-24_directory_seeder.md (decision 1, open point 1), S7-09_deployment_hardening.md (OP6); docker-compose.e2e.yml; docs/codebase/quality.md and commands.md

Owner decisions for this task: none
Additional instructions: docker-compose.e2e.yml runs the API as ASPNETCORE_ENVIRONMENT=E2E. Check every IsDevelopment()-only site and decide per site whether E2E needs it (Swagger, RebuildDatabase, appsettings.Development.json values, the three seeders, the test clock, the relaxed rate limits, Mailpit); list them in the protocol. SeedUsers.EnsureAsync must survive a soft-deleted seeded user. The stack now exercises the start-up refusal of default public addresses (S7-09): give it real test values. The dev stack stays Development. Leave E2E to CI unless I tell you the local stack is free.

Way of working:
1. Branch sprint08/S8-04-e2e-environment from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-04_e2e_environment.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-05 — A tab in use notices another user; why the page changed; organisation switch announced

```text
Task S8-05 from docs/sprints/sprint_08/SPRINT_08.md — A tab in use notices another user; why the page changed; organisation switch announced
Issues: #484, #487
Requirements / invariants: SEC-07, SEC-08 stay green; R-SHL-03; A11Y-03
Depends on: O-S8-2

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-05 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 484, gh issue view 487) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.2 (#484), §3.1 (#487, TD-66); ARCHITECTURE §9.1, §9.2; docs/sprints/sprint_07/S7-12_role_stamp_other_user.md (open points 1 and 3, R7), S7-18_deferral.md (OP1); docs/sprints/sprint_05/S5-30_session_warning.md (D3), S5-18_header_states_org_switch.md (P3); docs/codebase/session.md and organisations.md

Owner decisions for this task: O-S8-2: <the marker (header, value), the two UX keys and their wording — decision and date>
Additional instructions: #484: authenticated answers carry the decided per-session user marker (opaque — never the user id or the address; not on public, cacheable answers); the client compares it on every answer and, on a mismatch, ends this tab's in-memory data exactly as the probe case of S7-12 does. Record the decision in ARCHITECTURE. #487: the notice why the page changed, with the decided key, announced once. TD-66: switching the organisation outside S21 is announced with the decided key. Unit tests, and one E2E with two browser contexts. Check that CORS, caches and the share page S16 are unaffected.

Way of working:
1. Branch sprint08/S8-05-other-user-marker from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-05_other_user_marker.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-06 — Backup part b and the staging leftovers

```text
Task S8-06 from docs/sprints/sprint_08/SPRINT_08.md — Backup part b and the staging leftovers
Issues: #455, #517, #469
Requirements / invariants: R-ADM-04; API-04, OPS-01 stay green
Depends on: the owner's bucket, data processing agreement and alert address; O-S8-3; the owner at the server

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-06 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 455, gh issue view 517, gh issue view 469) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECHNICAL.md §4, §6, §7; TECH_DEBT §3.2 (TD-92, TD-110, #469); docs/sprints/sprint_07/S7-11_backup_completion.md (OP1 – OP5), S7-10_staging_from_ci.md (§5, §6), S7-10_staging_checklist.md, S7-04_documentation_session.md (P6)

Owner decisions for this task: O-S8-3: <bucket and region, ALERT_EMAIL_TO, rehearsal date; #469 choice — decisions and date>
Additional instructions: Gated: start only when I confirm the bucket exists. You cannot reach the server: prepare, and I do the steps there. (1) A step list for me: OFFSITE_S3_* and ALERT_EMAIL_TO set before deploying, what to check after the next nightly run (the second, larger dump of TD-110), the settings S7-10 could not check on the server, pg_trgm. (2) The restore rehearsal on staging per TECHNICAL.md §7.5 (ETagEpoch bumped), recorded in this folder with what I report back. (3) #469 as decided, with TECHNICAL.md §6. (4) The automatic proof that no proxy compresses /api/ waits for an active release on staging: record it, do not fake it. Never touch my local dev database or volumes; no secret in the repository or in the protocol.

Way of working:
1. Branch sprint08/S8-06-backup-staging-rehearsal from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-06_backup_staging_rehearsal.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-07 — Dates in the server's time zone on the client

```text
Task S8-07 from docs/sprints/sprint_08/SPRINT_08.md — Dates in the server's time zone on the client
Issues: none (TD-108)
Requirements / invariants: R-ENT-07; A11Y-01
Depends on: nothing

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-07 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.3 (TD-108); docs/sprints/sprint_07/S7-16_prepilot_polish.md (App:TimeZone), S7-28a_signal_components.md (P4, R6), S7-26_directory_search_s40.md; SPEC §8.11 (settings endpoint); docs/codebase/directory-client.md

Owner decisions for this task: none
Additional instructions: One shared client formatter for calendar dates that uses the 🔧 App:TimeZone served by the API's settings (as the weight range is served since S5-22; extend that settings answer or add one, public and cacheable, with a test), used by S40, the signal components K1 – K4, S41, S42 and wherever a date of the server is shown. A unit test with the browser in another zone (e.g. UTC and America/Los_Angeles) shows the same day as the server; the staleness note follows the same day.

Way of working:
1. Branch sprint08/S8-07-client-time-zone from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-07_client_time_zone.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-08 — Dependabot weekly batch

```text
Task S8-08 from docs/sprints/sprint_08/SPRINT_08.md — Dependabot weekly batch
Issues: PR #493
Requirements / invariants: none; every test level stays green
Depends on: nothing (alone on the lock files)

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-08 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh pr view 493) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §7 (open Dependabot PRs), §9.5; CLAUDE §10; docs/sprints/sprint_07/S7-03_dependabot_batch.md (P1, P2); .github/dependabot.yml

Owner decisions for this task: none
Additional instructions: One PR at a time, each rebased on the previous merge (the ruleset requires up-to-date branches). #493 first (Npgsql EF 10.0.4 in the Directory module). Then whatever the weekly run opened; check that the ignores of S7-03 held (no PR for Serilog.AspNetCore 11 or Sinks.Postgresql.Alternative 4.4+). A package whose net10.0 build needs Microsoft.*, System.* or Npgsql of the next major is treated like that major (S7-03 P2): report it, do not take it. Regenerate THIRD-PARTY-NOTICES.txt where packages change. Do not merge: report per PR what changed and whether I can merge.

Way of working:
1. Branch sprint08/S8-08-dependabot-batch from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-08_dependabot_batch.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-09 — Documentation session

```text
Task S8-09 from docs/sprints/sprint_08/SPRINT_08.md — Documentation session
Issues: none
Requirements / invariants: R-MET-02; none else
Depends on: every other P0 task merged; O-S8-9

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-09 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: every protocol in docs/sprints/sprint_08/ (section 5, open points marked "documentation"); docs/sprints/sprint_07/S7-04_documentation_session.md (P1 – P5); TECH_DEBT §3.6 (TD-79, TD-80 as the owner's lists), §6 (ADR-013 rule, usage events); TECHNICAL.md §8; docs/codebase/README.md

Owner decisions for this task: O-S8-9: <O-33 „Mit Konformitätsbericht“: to P1 or before the release — decision and date>
Additional instructions: Last task. Carry the findings of sprint 08 into TESTING, SPEC (§13; §14 with the keys the tasks added), ARCHITECTURE (§16.5 closed questions, O-33 as decided, the ADR-013 rule of S7-03 P2), the Design handoff (S35, S36, S50 – S53, S55, S81 as built), the Figma mapping, and the index and summary of docs/codebase/. Make room in CLAUDE.md (at most 38 000 characters; candidates in S7-04 P4) without dropping a rule. TECHNICAL.md §8.2: the queries for published against private entries and for the growth of the two channels (S6-30 P8), tested like the other metric queries. ROADMAP and the SPRINT_08 close-out are done in my control chat; PRD, Kriterienkatalog and UX copy are owner documents — list proposed changes in the protocol.

Way of working:
1. Branch sprint08/S8-09-documentation-session from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-09_documentation_session.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-10 — Flow B, server: publish and republish a candidate

```text
Task S8-10 from docs/sprints/sprint_08/SPRINT_08.md — Flow B, server: publish and republish a candidate
Issues: none
Requirements / invariants: R-PUB-01 – R-PUB-07, R-PUB-09 (server); SIG-10, PUB-09, PUB-15 active; PUB-06, PUB-07, PUB-11, PUB-14 parts of Flow B; PRV-01, PRV-02, SIG-03 stay green; TEN-05 rows
Depends on: S8-01 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-10 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: ARCHITECTURE §4.3 (module dependencies), §4.4 (Flow B, steps 1 – 6, IPublicationGateway), §5.5, §7.1, §12 step 6, ADR-003, ADR-004; TESTING §4.1 – §4.3, §9 step 6; SPEC R-PUB-01 – R-PUB-09, §8 (publication endpoints); TECH_DEBT §5 ("Duties of the step-6 write paths", "Step 6 parts of the workspace"); docs/sprints/sprint_07/S7-22_entry_factory.md (P1, P3 – P6, P8, R3, R4), S7-23_identity_resolver.md (P1, P2), S7-21_directory_domain.md; docs/codebase/directory-domain.md and workspace-candidates.md

Owner decisions for this task: none
Additional instructions: First task of the Directory server line; it runs alone on the Directory and Workspace migrations. Workspace publishes through IPublicationGateway (Directory.Contracts) into PublishedEntryFactory — Directory never references Workspace. Blocked on the server while the test status is Unknown or the project has no list (SIG-10, PUB-14 → 422 with the field error the client turns into the blocked states). Product: the shared resolver (ResolveAsync or Create, so ARC-07 counts the caller), skipped when the candidate is linked; the candidate keeps the product id. Scope and allowed levels from the project's copy through ScopeRatings.ScopeCriterionOf, one row per criterion in scope (Unknown where empty). Profile: one of the user's profiles (PUB-09), fixed on an update (PUB-15: another profile → the answer the client shows as candidate.published.otherProfile). clientRequestId idempotent (PUB-06); RequestConflict → 409; PublicationError mapped to fields and problem types. A row lock on the entry for republication (S7-22 P1: two at once → one 409, never a 500; the raw SQL needs its TEN-02 allow-list entry and test). The candidate views gain the published state and the changed-since facts (R-PUB-09: assessment, evidence, test status, name or vendor changed after PublishedAt). Redaction sentinels through this real path. No withdrawal (S8-11), no screen (S8-14).

Way of working:
1. Branch sprint08/S8-10-flow-b-server from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-10_flow_b_server.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-11 — Withdrawal for entries of every kind and for reports, with the content purge

```text
Task S8-11 from docs/sprints/sprint_08/SPRINT_08.md — Withdrawal for entries of every kind and for reports, with the content purge
Issues: #516
Requirements / invariants: R-PUB-08 (server), R-CTR-06; TEN-10, MOD-04, MOD-06 (republication part), PRV-10 active; SIG-*, PUB-01, PUB-02 stay green
Depends on: S8-10 merged; O-S8-4

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-11 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 516) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: ARCHITECTURE §4.4 – §4.6, §5.5 (withdrawal, ContentPurge, tombstone), §9.3, ADR-004; TESTING §4.3 (PRV-10), §4.5 (TEN-10), MOD-04, MOD-06; SPEC R-PUB-08, R-CTR-06, R-CTR-05; TECH_DEBT §3.2 (TD-106), §5 (duties: row lock, seed a withdrawn entry); docs/sprints/sprint_07/S7-22_entry_factory.md (P1, R3, R4), S7-25_directory_search_server.md (P2, P5), S7-27a_read_projections.md (P4), S7-24_directory_seeder.md (P3); docs/codebase/directory-domain.md and directory-read.md

Owner decisions for this task: O-S8-4: <cache age of the public directory answers — decision and date>
Additional instructions: One withdrawal endpoint family in Directory for all kinds (project entries, vendor and auditor test results, experience reports). Who may: the user linked to the publishing profile; for project entries an Owner or Editor of the organisation only under that profile, as ARCHITECTURE says (TEN-10; everyone else 404 or 403 per the matrix). A withdrawn entry is never republished — the next publication creates a new entry (MOD-06 republication part). Withdrawing a report withdraws its consent: ContentPurge nulls narrative, AT context, version and assessment notes on every version in the same transaction and leaves a tombstone (PRV-10; the timing is 🔧 with default immediately, ⚖️ — do not change the legal texts). The immutability interceptor allows exactly this purge and nothing else: tests for both. The same row lock as S8-10: a withdrawal during a republication leaves a consistent entry (deterministic test). The read side: withdrawn entries disappear from the search, the product page and the entry detail; tombstones only where SPEC says. Cache age as decided (TD-106) with its test. Seed one withdrawn entry and one purged report through these paths.

Way of working:
1. Branch sprint08/S8-11-withdrawal-server from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-11_withdrawal_server.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-12 — Contributor profiles: server and S50

```text
Task S8-12 from docs/sprints/sprint_08/SPRINT_08.md — Contributor profiles: server and S50
Issues: none
Requirements / invariants: R-CTR-01; PUB-04 active, PRV-04 (identity part); SEC-10 (confirmation gate); A11Y-01, A11Y-09
Depends on: S8-01 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-12 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-CTR-01, R-PUB-05, R-VEN-01; ARCHITECTURE §4.5, §5.2 (ContributorProfile, UserContributorLink), §9.3; TESTING §4.3 (PRV-04), PUB-04; Design handoff §5.3; UX copy contribute.profile.*; TECH_DEBT §5 ("Display names are not normalised"); docs/sprints/sprint_04/S4-25 (profiles groundwork), docs/sprints/sprint_07/S7-24_directory_seeder.md (the four seeded profiles); docs/codebase/accounts.md

Owner decisions for this task: none
Additional instructions: IdentityAccess: create and list the signed-in user's profiles. Display name ≤ 60, unique case-insensitively across all profiles after trim and NFC normalisation (a migration if the stored names or the index change; the seeded profiles must survive); kind individual / institution / vendor / auditor, fixed after creation unless SPEC says otherwise; a confirmed e-mail address is required, no organisation (PUB-04); a user may hold several profiles, and no public answer ever links two profiles or a profile to a user (PRV-04 identity part — extend the endpoint scan, which must skip GET /api/v1/account/export). Client: S50 per Handoff §5.3 (no Figma frame) with contribute.profile.name.hint, and one shared profile chooser component (choose or create) that S35, S51 and S55 will use. S50 in reflow.spec.ts.

Way of working:
1. Branch sprint08/S8-12-contributor-profiles-s50 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-12_contributor_profiles_s50.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-13 — Flow D, server: experience report and product request

```text
Task S8-13 from docs/sprints/sprint_08/SPRINT_08.md — Flow D, server: experience report and product request
Issues: none
Requirements / invariants: R-CTR-02 – R-CTR-04 (server); PUB-03, PUB-16, PRV-09 active; CAT-15 (reports), API-05 (contribution); SIG-06 stays green
Depends on: S8-11 and S8-12 merged; O-S8-10

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-13 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: ARCHITECTURE §4.5 (Flow D), §5.5, §9.3; TESTING §4.1 (SIG-06), §4.3 (PRV-09), PUB-03, PUB-16, CAT-15; SPEC R-CTR-02 – R-CTR-06, §7.3 (rate limits), §8 (contribution endpoints); TECH_DEBT §5 (duties of the write paths); docs/sprints/sprint_07/S7-22_entry_factory.md (P3 – P6), S7-27b_entry_detail_comparison.md (P2); docs/codebase/directory-domain.md

Owner decisions for this task: O-S8-10: a report is not updated — it is withdrawn and written anew —, and earlier versions are shown nowhere (owner, 2026-12-08; the same profile may report on a product again, S8-13 decision 1 (a)). Split 2026-12-08: S8-13a (the experience report, built: docs/sprints/sprint_08/S8-13_flow_d_server.md, SPEC §8.23) and S8-13b (the product request with its migration and rate limit, and GET …/contribution-criteria — the criteria a report may assess), built: docs/sprints/sprint_08/S8-13b_product_request.md, SPEC §8.24, §8.25; a product request names the account that asked, not a profile (owner, 2026-12-08)
Additional instructions: An experience report goes through PublishedEntryFactory under one of the user's profiles, without organisation: only for an existing product (PUB-03); narrative required (≤ 5 000), AT context and version optional (≤ 200 each), app types optional; the consent is required and stored with the version of the consent text shown (PRV-09, ⚖️ — the text is a placeholder until the legal review, never reword it); optional assessments of single criteria validated against the stated app types, or all six levels without a statement (CAT-15), only assessed criteria stored; clientRequestId; the rate limit of SPEC §7.3, relaxed in E2E. Reports as decided in O-S8-10. Product request: name, vendor, optional website, the requester, stored for S81 (S8-22), with its own rate limit if SPEC names one. A test that scope and levels come from the catalog; the report never gets counts or a test status in any projection (SIG-06).

Way of working:
1. Branch sprint08/S8-13-flow-d-server from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-13_flow_d_server.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-14 — S35 „Im Produktverzeichnis veröffentlichen“: blocked states and the four steps

```text
Task S8-14 from docs/sprints/sprint_08/SPRINT_08.md — S35 „Im Produktverzeichnis veröffentlichen“: blocked states and the four steps
Issues: none
Requirements / invariants: R-PUB-01 – R-PUB-06 (UI); A11Y-01, A11Y-09
Depends on: S8-10 and S8-12 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-14 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-PUB-01 – R-PUB-06; Design handoff §2 (pa-stepper), §5.1 (S35 blocked `2023:633`, step 2 `2053:2438`); Figma mapping §2 (S35, features/workspace/pages/publish/); UX copy publish.*, candidate.publish.*; docs/codebase/workspace-candidates.md and directory-client.md (K1 – K4 components); docs/sprints/sprint_06/S6-17_evidence_s34a.md (P3)

Owner decisions for this task: none
Additional instructions: Compare with the two frames before building and before pushing; steps 1, 3 and 4 have no frame and follow step 2 and Handoff §5.3. The entry point „Im Produktverzeichnis veröffentlichen“ on S34, always enabled for Editors and Owners, with candidate.publish.cta.hint only while the test status is „Nicht bekannt“. Blocked states instead of the stepper: publish.blocked.testStatus with „Zum Prüfnachweis“ (focus to the radio group of S34a) and publish.blocked.noCriteria with projects.detail.noCriteria.cta. The stepper with four steps: (1) Produkt zuordnen — the matches of the resolver or a new product, skipped when linked; (2) Inhalt prüfen — what is and is not published, the link to edit assessments and the return with the stepper state kept (publish.backToPublish); (3) Unter welchem Namen? — the shared profile chooser, the channel note „Unabhängige Angaben“; (4) Bestätigen — checkbox, snapshot note, submit with a clientRequestId, the success page. A step change focuses the step heading. Server errors land on their fields. S35 in reflow.spec.ts.

Way of working:
1. Branch sprint08/S8-14-s35-publish from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-14_s35_publish.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-15 — Publication card of S34, update mode, withdraw dialog S36, removed candidates; journey J2 complete

```text
Task S8-15 from docs/sprints/sprint_08/SPRINT_08.md — Publication card of S34, update mode, withdraw dialog S36, removed candidates; journey J2 complete
Issues: none
Requirements / invariants: R-PUB-07 – R-PUB-09, R-CAN-09 (published entry); WSP-04 complete; A11Y-02 (J2)
Depends on: S8-14 and S8-11 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-15 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-PUB-07 – R-PUB-09, R-CAN-04, R-CAN-09; TESTING §7 (journey J2), WSP-04, PUB-15; Design handoff §5.1 (S34), §5.3 (S36 dialog rules); UX copy candidate.published.*, publish.withdraw.*; docs/sprints/sprint_06/S6-22a_remove_readonly.md, S6-22b_j2_journey.md; docs/codebase/workspace-candidates.md

Owner decisions for this task: none
Additional instructions: This task has the local E2E stack. S34's publication card: candidate.published.* with the date and the profile, „Eintrag aktualisieren“ (S35 in update mode: the profile fixed, the product step skipped), candidate.published.otherProfile instead of the update when the entry belongs to another user's profile, with „Veröffentlichung zurückziehen“ where the server allows it, and candidate.published.changed when a published field changed. S36: the withdraw dialog with the S13 dialog rules, built as a shared component because S53 uses it too; publish.withdraw.done announced. Removing a candidate with a published entry: the entry stays, SourceCandidateProductId becomes null, and afterwards only the publishing profile's user can withdraw it (second half of WSP-04). Journey J2 complete, keyboard only, axe in both appearances, all five browser projects: publish blocked by „Nicht bekannt“ → status set → publish → the entry on S41 → update → withdraw.

Way of working:
1. Branch sprint08/S8-15-s34-card-s36-j2 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-15_s34_card_s36_j2.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-16 — S51 experience report and S52 product request; journey J3

```text
Task S8-16 from docs/sprints/sprint_08/SPRINT_08.md — S51 experience report and S52 product request; journey J3
Issues: none
Requirements / invariants: R-CTR-02 – R-CTR-04 (UI); A11Y-01, A11Y-02 (J3), A11Y-09
Depends on: S8-13 and S8-12 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-16 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-CTR-02 – R-CTR-04, §7.1 (validation on submit, error summary); TESTING §7 (journey J3); Design handoff §5.1 (S51), §5.3 (S52); Figma mapping §2 (S51: 360 `2136:4005`, keyboard `2136:4187`, desktop `2026:1036`, error `2039:1803`); UX copy contribute.report.*, contribute.productRequest.*; docs/codebase/directory-client.md

Owner decisions for this task: none
Additional instructions: This task has the local E2E stack. Compare S51 with its frames. S51 from the product page S41 („Erfahrungsbericht schreiben“, sign-in required, the draft kept across the sign-in like „Liste speichern“): the profile chooser, the narrative, AT context and version, app types, the optional assessment — K6 for the requirement criteria that apply to the stated app types, grouped by product part and searchable, with contribute.report.assessment.note — the consent checkbox always shown and required with its text version, validation on submit with the error summary and the focus on it. S52 per Handoff §5.3 (no frame) from S40's empty state (directory.empty.suggest) and from S51: name, vendor, optional website, contribute.productRequest.sent with the 5 working days. Both in reflow.spec.ts. Journey J3 with its keyboard variant: a user without organisation, with a profile, writes a report with AT context, an app type and consent → the report is visible on S41 without test status and without counts.

Way of working:
1. Branch sprint08/S8-16-s51-s52-j3 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-16_s51_s52_j3.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-17 — Flow E, server: vendor and auditor publication

```text
Task S8-17 from docs/sprints/sprint_08/SPRINT_08.md — Flow E, server: vendor and auditor publication
Issues: none
Requirements / invariants: R-VEN-01 – R-VEN-07 (server); PUB-05, PUB-08 active; PUB-02, PUB-04, PUB-07, PUB-11, PUB-12, PUB-14, PUB-15, PRV-08 parts of Flow E; API-05 (vendor publication)
Depends on: S8-13 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-17 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: ARCHITECTURE §4.6 (Flow E), §5.5, §9.3; TESTING §4.1 – §4.3, PUB-*; SPEC R-VEN-01 – R-VEN-08, §8 (vendor publication endpoints); TECH_DEBT §5 (duties of the write paths; O-33); docs/sprints/sprint_07/S7-22_entry_factory.md (P3 – P6), S7-23_identity_resolver.md (P2); docs/codebase/directory-domain.md and directory-read.md

Owner decisions for this task (owner, 2026-12-09, on the plan): split into S8-17a (POST and PUT …/vendor-publications, built: docs/sprints/sprint_08/S8-17_flow_e_server.md, SPEC §8.26) and S8-17b (the preview, built: docs/sprints/sprint_08/S8-17b_flow_e_preview.md, SPEC §8.27). 1 (a) productIdentity is { softwareProductId } | { name, vendor, website }, an existing product keeps its vendor and website, the PUT does not read it; 2 (a) a profile of another kind answers 403 with the new problem type profile-kind, without a client text; 3 (a) consent.confirmed: true is required and not stored, no migration; 4 (a) a missing or incomplete consent is a 400 with field errors, consentedAt is a day stored as its start in App:TimeZone; 5 (a) product parts without an assessment are refused (400 at scope); 6 (a) the preview (S8-17b) takes the body without consent and clientRequestId, has no rate limit of its own, and its entry id is the entry's for a republication and all zeros for a new one
Additional instructions: Only a profile of kind vendor or auditor publishes on this path, without organisation or project (PUB-04, PUB-08; any other profile → the answer the client turns into "create a profile first"). Product: resolver matches or a new product (PUB-07); vendor, website; use cases and app types with the exclusions of the active release, context source „vom Anbieter angegeben“ (PUB-11). Tested yes/no; with yes at least one evidence, one per procedure, no date in the future (PUB-02, App:TimeZone). Assessments optional: none at all (no rows; the projections show signals.fulfillment.none, PUB-14) or product parts required and every criterion in scope stored with Unknown where empty (PUB-12), levels validated per path (CAT-15). Consent ⚖️: given by, on behalf of, date, how, confirmation — stored per publication and never carried over to a republication (PUB-05, PRV-08). A preview endpoint that returns the real entry-card projection without storing. clientRequestId; republish under the same profile with the row lock of S8-10; a withdrawn entry cannot be republished. No conformance report (R-VEN-08 is P1).

Way of working:
1. Branch sprint08/S8-17-flow-e-server from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-17_flow_e_server.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-18 — S53 „Beitragen – Meine Beiträge“

```text
Task S8-18 from docs/sprints/sprint_08/SPRINT_08.md — S53 „Beitragen – Meine Beiträge“
Issues: none
Requirements / invariants: R-CTR-05; TEN-10 stays green; A11Y-01, A11Y-09
Depends on: S8-11, S8-13 and S8-15 merged; O-S8-10

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-18 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-CTR-05, R-CTR-06, R-SHL-02 (navigation); Design handoff §4.10 (pa-contribution-item), §5.1 (S53 `2056:2334`); Figma mapping §2 (S53); UX copy contribute.mine.*; docs/codebase/directory-client.md and organisations.md (header states)

Owner decisions for this task: O-S8-10: a report is not updated — it is withdrawn and written anew —, and earlier versions are shown nowhere (owner, 2026-12-08; the same profile may report on a product again, S8-13 decision 1 (a))
Additional instructions: Compare with the frame. Server: one list endpoint of everything the account contributed across its profiles — reports, test results of vendor or auditor profiles, and entries published from projects under the user's profiles (kind „Eintrag aus einem Beschaffungsprojekt“) — with status and dates; private, no-store, never another user's items. Client: S53 at /beitragen with pa-contribution-item per Handoff §4.10: view (→ S42), withdraw (the shared S36; for a report with contribute.mine.withdraw.reportNote), republish → S55 only for test results; withdrawn items stay with status and date; „Neues Prüfergebnis veröffentlichen“ for vendor and auditor profiles; the link to create a profile (S50). „Beitragen“ is back in the main navigation for signed-in users (also without organisation). S53 in reflow.spec.ts.

Way of working:
1. Branch sprint08/S8-18-s53-my-contributions from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-18_s53_my_contributions.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-19 — S55 „Prüfergebnis veröffentlichen“: steps 1 – 3

```text
Task S8-19 from docs/sprints/sprint_08/SPRINT_08.md — S55 „Prüfergebnis veröffentlichen“: steps 1 – 3
Issues: none
Requirements / invariants: R-VEN-01 – R-VEN-04 (UI); A11Y-01, A11Y-09
Depends on: S8-17 and S8-12 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-19 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-VEN-01 – R-VEN-04; Design handoff §2 (pa-stepper, vendor.stepIndicator), §5.1 (S55); Figma mapping §2 (S55: step 1 `2145:3653`, step 2 `2145:4312`, error `2039:1644`, 320 px `2039:2739`); UX copy vendor.*; docs/codebase/configurator.md (the exclusions of S10) and workspace-candidates.md (evidence cards of S34a)

Owner decisions for this task: none
Additional instructions: Compare with the frames. S55 at /beitragen/pruefergebnis only for a vendor or auditor profile; without one, profile creation first (the shared chooser). The five-step pa-stepper; a step change focuses the step heading and updates pageTitle.vendor.step. Step 1: product name → matches as radios or a new product → vendor, website → use cases (chips, optional) → app types (required, legend in the group, exclusions as on S10) → the context hint; secondary action „Abbrechen“. Step 2: tested yes/no; with yes at least one evidence card, one per procedure, the date not in the future (vendor.step2.rule) — reuse the evidence card of S34a where it fits. Step 3 (optional): product parts and K6 per applicable criterion; skipping means no assessments. The draft stays in memory across the steps (never in browser storage). Steps 4 and 5 are S8-20: end this task with a working path to a placeholder for them. S55 in reflow.spec.ts including the 320 px frame.

Way of working:
1. Branch sprint08/S8-19-s55-steps-1-3 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-19_s55_steps_1_3.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-20 — S55 steps 4 – 5, republish from S53; journey J7

```text
Task S8-20 from docs/sprints/sprint_08/SPRINT_08.md — S55 steps 4 – 5, republish from S53; journey J7
Issues: none
Requirements / invariants: R-VEN-05 – R-VEN-07 (UI); A11Y-01, A11Y-02 (J7), A11Y-09
Depends on: S8-19 and S8-18 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-20 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-VEN-05 – R-VEN-07; TESTING §7 (journey J7); Design handoff §5.1 (S55 step 4 `2027:1125`); Figma mapping §2 (S55); UX copy vendor.step4.*, vendor.step5.*, vendor.success; docs/codebase/directory-client.md (entry card, K1 – K4)

Owner decisions for this task: none
Additional instructions: This task has the local E2E stack. Step 4: consent ⚖️ (given by, on behalf of, date, how, confirmation), never prefilled, the texts exactly as the UX copy has them. Step 5: the preview with the real entry card (K1 – K4) from the server's preview projection, the profile choice, submit with a clientRequestId, vendor.success with the link to the entry. Update mode from S53: everything prefilled except the consent, the profile fixed, a withdrawn entry not offered. Journey J7 on all five browser projects with axe in both appearances on every step: a user without organisation creates a vendor profile → „Prüfergebnis veröffentlichen“ → a new product identity (no match) → app types and use case → evidence with procedure → no assessments → consent → preview → published and visible on S41 under the vendor channel with signals.fulfillment.none.

Way of working:
1. Branch sprint08/S8-20-s55-steps-4-5-j7 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-20_s55_steps_4_5_j7.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-21 — „Merken“: a directory product becomes a candidate; name-match hint

*Split on 2026-12-10 (owner decision S8-21 1 (a)): **S8-21a** the server (`docs/sprints/sprint_08/S8-21a_merken_server.md`), **S8-21b** S32's dialog „Aus dem Produktverzeichnis übernehmen“ (decision 2 (a)), „Zu einem Projekt hinzufügen“ on S41, the hint on S33, UX copy v61 with the nine keys of decision 4 (a), S35 skipping step 1 for a linked candidate, and the E2E cases. The prompt below is the one of the whole task; for S8-21b read the protocol of S8-21a (decisions, open points) first.*

```text
Task S8-21 from docs/sprints/sprint_08/SPRINT_08.md — „Merken“: a directory product becomes a candidate; name-match hint
Issues: none
Requirements / invariants: R-CAN-01, R-ENT-11, R-CAN-02 (hint); TEN-05 rows; WSP-01 – WSP-04 stay green
Depends on: S8-15 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-21 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-CAN-01, R-CAN-02, R-ENT-11, §7.3, §14 (new keys); ARCHITECTURE §4.3 (Workspace → Directory.Contracts), §5.4; TECH_DEBT §5 ("Step 6 parts of the workspace"); docs/sprints/sprint_07/S7-23_identity_resolver.md (P1, R8), S7-28b_product_page.md; docs/sprints/sprint_06/S6-14_project_overview_s32.md (D3), S6-15_candidates_server.md (P3); docs/codebase/workspace-candidates.md, workspace-projects.md and directory-client.md

Owner decisions for this task: none
Additional instructions: Server: POST /projects/{id}/candidates { softwareProductId } creates a candidate with name, vendor and website prefilled from the directory product; the same product once per project (409 with a message — a new UX key, propose it and ask); archived projects and Readers refused. The name-match endpoint …/identity-matches is built by S8-14a (2026-12-08, SPEC §8.22): S33 asks it for the hint. Client: „Aus dem Produktverzeichnis übernehmen“ in S32's add-product menu with a search like S40 in a dialog or page as the Handoff says (ask if it says neither); „Zu einem Projekt hinzufügen“ on S41 for Editors and Owners with a chooser of the active projects of the active organisation; the hint candidate.form.name.match on S33 that offers linking. E2E: add from S41 and from S32, the second add refused. The legacy „Merken“/favourites code is not reused (S8-25 removes it).

Way of working:
1. Branch sprint08/S8-21-merken from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-21_merken.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-22 — S81, server: product requests and merging duplicates

```text
Task S8-22 from docs/sprints/sprint_08/SPRINT_08.md — S81, server: product requests and merging duplicates
Issues: none
Requirements / invariants: R-ADM-02 (server); TEN-06 (PlatformAdmin) active; PUB-07 stays green; DIR-01 – DIR-03, SIG-* stay green
Depends on: S8-17 and S8-13 merged; O-S8-5

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-22 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-ADM-02, SD22, R-CTR-04; ARCHITECTURE §5.5 (MergedIntoId, admin merge), §9.1 (platform roles), §12 steps 6 and 7; TESTING TEN-06, PUB-07; TECH_DEBT §5 ("Step 7": merged duplicates folded for every read; TD-43), §3.2 (TD-43); docs/sprints/sprint_07/S7-25_directory_search_server.md (P4), S7-23_identity_resolver.md; docs/sprints/sprint_04/S4-25 (roles); UX copy email.*; docs/codebase/directory-domain.md, directory-read.md and accounts.md

Owner decisions for this task: O-S8-5: <the stored administration log; role changes in it or not — decision and date>
Additional instructions: Endpoints for PlatformAdmin only (the policy and the TEN-06 rows for PlatformAdmin, with its user in the Tenants fixture). Open product requests: list; accept → the product is created through the resolver (never a silent merge with an existing product: show its matches first), the request closed, the requester mailed with a link to S51 for that product; reject with a reason → mail. The mail texts are email.* keys: propose missing ones and ask. Merge: SoftwareProduct.MergeInto marks a duplicate (MergedIntoId, chains followed, no cycle), and every directory read — search, product page, entry detail, comparison, „Merken“ — folds the duplicate's entries into its target and redirects the duplicate's address (S7-25 P4); entries and their immutable versions are not rewritten. Every action stored with user and timestamp as decided. Seed one merged product. No screen (S8-23).

Way of working:
1. Branch sprint08/S8-22-s81-server from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-22_s81_server.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-23 — S81, client: product-identity administration

```text
Task S8-23 from docs/sprints/sprint_08/SPRINT_08.md — S81, client: product-identity administration
Issues: none
Requirements / invariants: R-ADM-02 (UI); A11Y-01, A11Y-09
Depends on: S8-22 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-23 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-ADM-02, §14; Design handoff §5.3 (Angular Material defaults); UX copy admin.*; docs/codebase/client-shell.md (guards, error pages) and directory-client.md

Owner decisions for this task: none
Additional instructions: No Figma frame: Angular Material defaults per Handoff §5.3. A page for PlatformAdmin only (route guard on the permission; anyone else gets the 403 page; the link appears in the account menu only with the role): the list of open product requests with accept (showing the resolver's matches first) and reject with a reason; the merge action — search the duplicate and the target, a confirmation that names both and says the merge cannot be undone here. Missing admin.* keys: propose and ask. S81 in reflow.spec.ts; axe in both appearances.

Way of working:
1. Branch sprint08/S8-23-s81-client from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-23_s81_client.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-24 — Account deletion and data export for step 6

```text
Task S8-24 from docs/sprints/sprint_08/SPRINT_08.md — Account deletion and data export for step 6
Issues: none
Requirements / invariants: R-AUTH-09, R-AUTH-10; PRV-07 complete, PRV-06; TEN-11, PRV-10 stay green
Depends on: S8-11, S8-12 and S8-13 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-24 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: SPEC R-AUTH-09, R-AUTH-10, §8.4, R-CTR-06; ARCHITECTURE §9.3 (profiles detached, purge); TESTING PRV-06, PRV-07, PRV-10, TEN-11; TECH_DEBT §5 ("Account deletion and export, later steps"), §3.2 (TD-62 for what stays with the legal review); docs/sprints/sprint_07/S7-05_export_assessments.md (OP2), docs/sprints/sprint_06/S6-10b_user_foreign_keys.md (P3), S6-25_account_projects.md; docs/codebase/account-settings.md

Owner decisions for this task: none
Additional instructions: Deleting an account: its UserContributorLink rows go; its profiles are detached (they stay as names on what was published, linked to no user); its experience reports are withdrawn with the content purge (PRV-06 — ⚖️: if SPEC or ARCHITECTURE leave the rule to the legal review, implement the written default and record the open part, do not decide it); entries of projects stay under the detached profile and can then be withdrawn by nobody but a moderator later (record it for step 7). The export gains the section contributions per SPEC §8.4: the user's profiles and what was published under them, purged content as null; never another user's identity (sentinels). PRV-07 is complete with it. TD-62 stays out of scope.

Way of working:
1. Branch sprint08/S8-24-account-step6 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-24_account_step6.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-25 — The legacy directory goes

```text
Task S8-25 from docs/sprints/sprint_08/SPRINT_08.md — The legacy directory goes
Issues: #82
Requirements / invariants: ARC-05 without exception; A11Y-01; every E2E project stays green
Depends on: S8-01 merged (early, alone on the root store and the navigation)

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-25 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 82) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §5 ("Legacy directory, M6.6d"), §3.4 (#82); ARCHITECTURE §8.1, §12 step 6; TESTING ARC-05; docs/sprints/sprint_07/S7-26_directory_search_s40.md (P5), S7-28b_product_page.md, S7-01_e2e_causes.md (P4); docs/sprints/sprint_06/S6-23_retire_proposals.md (how a legacy area was retired); docs/codebase/directory-client.md, client-shell.md and layout.md

Owner decisions for this task: none
Additional instructions: Remove everything of the first-generation directory that S40 – S42 replaced: the routes /products, /product/:id and /favorites with their pages; withProducts(), withFavorites() and the root store's loadProducts() at app start; ProductsController, the commented-out FavoritesController, their services, repositories, DTOs (UpdateProductDto, UpdateCriterionDto, update-product.dto.ts) and the legacy tables in a legacy-context migration if nothing else reads them (the legacy filter /filters stays until S8-31 — check what it still needs and keep exactly that); [Produces] / [ApiVersion] and AssumeDefaultVersionWhenUnspecified with its #pragma if no legacy controller is left; the last LiveAnnouncer call and the snackbar error channel of those screens; the legacy TODOs. e2e/smoke/stack.spec.ts is rewritten onto the new directory in the same PR. #82: R4 disappears with the store — close it. ARC-05 loses its exception. List in the protocol what the legacy filter still holds for S8-31.

Way of working:
1. Branch sprint08/S8-25-legacy-directory-removal from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-25_legacy_directory_removal.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-26 — Contracts across the three write paths and the deferred invariant parts

```text
Task S8-26 from docs/sprints/sprint_08/SPRINT_08.md — Contracts across the three write paths and the deferred invariant parts
Issues: none
Requirements / invariants: ARC-07, PUB-07, SIG-01 – SIG-11, TEN-06, API-05, PRV-04, PRV-02 (client), DIR-03, R-SHL-03; every step-6 invariant active or its deferred part named
Depends on: S8-10, S8-13, S8-17 and S8-22 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-26 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TESTING §4.1 – §4.3, §9 step 6, §8.1; TECH_DEBT §5 ("Duties of the step-6 write paths", "Deferred invariant parts"); ARCHITECTURE §7.3, ADR-003; docs/sprints/sprint_07/S7-22_entry_factory.md (P3, P5, P6), S7-23_identity_resolver.md (P2), S7-27a_read_projections.md (decision 1), S7-25_directory_search_server.md; docs/codebase/directory-domain.md and directory-read.md

Owner decisions for this task: none
Additional instructions: Tests only, plus the smallest fixes they force (anything larger: stop and ask). ARC-07 counts the three callers of the resolver and of the factory, and nothing else constructs entries. PUB-07: the three paths get the same candidates for the same name and vendor. Per path a test that scope and allowed levels come from the catalog (ScopeRatings.ScopeCriterionOf). The two-signal contract tests run over entries created by each real path, not only seeded ones; SIG-10 with Flow B. TEN-06 for CatalogEditor and PlatformAdmin with their users in the Tenants fixture. API-05 for publication, contribution and vendor publication. The PRV-04 endpoint scan (skipping the account export). The PRV-02 client cases tagged. DIR-03 where S7-25 left it. R-SHL-03's organisation-switch test for projects and the compare select. Go through TESTING §9 step 6 line by line: every invariant is active, or its deferred part names its step.

Way of working:
1. Branch sprint08/S8-26-contracts-deferred-invariants from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-26_contracts_deferred_invariants.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-27 — M6 follow-ups: comparison journey J4, test gaps, same-named lists

```text
Task S8-27 from docs/sprints/sprint_08/SPRINT_08.md — M6 follow-ups: comparison journey J4, test gaps, same-named lists
Issues: #515, #482
Requirements / invariants: R-ENT-04, R-PRJ-05, TEN-03, TEN-04; A11Y-02 (J4)
Depends on: S8-25 merged; O-S8-6

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-27 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 515, gh issue view 482) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.4 (TD-109), §3.1 (#482); TESTING §7 (journey J4), TEN-03; docs/sprints/sprint_07/S7-28b_product_page.md (P1), S7-29_entry_detail_s42.md (P1), S7-27a_read_projections.md (P6), S7-07_assign_replace_list.md (R6, open point 2); e2e/support/accounts.ts; docs/codebase/directory-client.md and saved-lists.md

Owner decisions for this task: O-S8-6: <how same-named lists are told apart — decision and date>
Additional instructions: This task has the local E2E stack. Journey J4 on all five browser projects: an anonymous visitor opens a product (public variant) → signs in → the same product compared with a list of the own organisation → the eight counts and the separate documentation signal on S41 and on S42. The seeded E2E organisation must not be changed: the spec creates its own organisation and list through e2e/support/accounts.ts. A CookieSessionTests case for the signed-in no-store of the product page. The invariant test "an archived project is read-only" of R-PRJ-05 where TD-109 names it. #482 as decided, in S31's select, S32's list dialog and the compare select, with the key the owner confirmed.

Way of working:
1. Branch sprint08/S8-27-m6-followups-j4 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-27_m6_followups_j4.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

---

## P2 — stretch

### S8-28 — Production deploy workflow *(stretch)*

```text
Task S8-28 from docs/sprints/sprint_08/SPRINT_08.md — Production deploy workflow
Issues: #480, #481
Requirements / invariants: OPS-01 – OPS-04, SEC-06; R-SHL-07, R-SUG-01 (release checks)
Depends on: every P0 task; O-S8-7

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-28 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 480, gh issue view 481) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECHNICAL.md §3.3, §4; TECH_DEBT §3.2 (#481, #479, #480, TD-29), §3.5 (TD-105), §9.2; docs/sprints/sprint_07/S7-10_staging_from_ci.md, S7-14_release_pipeline.md (P1, P2), S7-15_base_image_licences.md (P3), S7-09_deployment_hardening.md (OP2); docs/BASE_IMAGES.md; .github/workflows/

Owner decisions for this task: O-S8-7: <placeholder sender default; base images by digest; PRODUCTION_URL — decisions and date>
Additional instructions: Stretch. A manually dispatched production workflow like the staging one, but: it deploys only a commit whose CI is green, it runs the release check first (placeholders stop it — it is expected to stop today), the images name their commit (a build argument served by the client and the API) and the smoke check proves that commit runs (#480). #481: the built-in Email:From becomes the decided placeholder and the release check refuses default and example sender domains. TD-105 as decided, with check-base-images.mjs still noticing a tag change. No deployment to production in this task; no secret in the repository.

Way of working:
1. Branch sprint08/S8-28-production-workflow from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-28_production_workflow.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-29 — SECURITY.md and Prettier in CI *(stretch)*

```text
Task S8-29 from docs/sprints/sprint_08/SPRINT_08.md — SECURITY.md and Prettier in CI
Issues: none (TD-77)
Requirements / invariants: none
Depends on: every other task merged and no other branch open; O-S8-8

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-29 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §3.5 (TD-77), §9.2 (SECURITY.md, S6-30 P6); README.md; .prettierrc; .github/workflows/ci.yml; docs/sprints/sprint_05/S5-32_design_fidelity.md (R4)

Owner decisions for this task: O-S8-8: <Prettier: enforce or drop — decision and date>
Additional instructions: Stretch, two PRs. (1) SECURITY.md for the public repository: how to report a vulnerability privately (GitHub private vulnerability reporting; ask me for the contact), what is in scope, no internal team context. (2) Prettier as decided: if enforced, one PR that only formats (no other change, run when no other branch is open — ask me), then a stage-1 CI check; if dropped, remove the config and its mentions.

Way of working:
1. Branch sprint08/S8-29-security-md-prettier from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-29_security_md_prettier.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

---

## On arrival — only when the input is there

### S8-30 — Release 2026.1 with the project team's priorities *(on arrival)*

```text
Task S8-30 from docs/sprints/sprint_08/SPRINT_08.md — Release 2026.1 with the project team's priorities
Issues: #299
Requirements / invariants: CAT-02, CAT-09, CAT-23; R-ADM-01
Depends on: the filled Excel file from the accessibility expert (O-1/K-1)

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-30 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 299) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: kriterienkatalog_2026_1_luecken and kriterienkatalog_bit_inklusiv; SPEC R-ADM-01, §13 (O-1, K-1, K-6, O-14, O-16); TECHNICAL.md §5.1; TECH_DEBT §3.2 (TD-110: no active release on staging), §3.3 (#299); docs/sprints/sprint_03/S3-27, S3-15, S3-16, S3-17; docs/sprints/sprint_07/S7-20_criterion_splits.md, S7-13_s12_reload.md (P3); docs/codebase/catalog.md

Owner decisions for this task: none
Additional instructions: On arrival only (was S7-30). The input is the Excel file I give you (ProcureAccess_Prioritaeten_Kriterienkatalog_2026_1.xlsx): sheet „Kriterien“ — per criterion Nr., Stufe (A – Mindestanforderung / B – Bewertungskriterium / Hinweis → level A / B / Info), Gewichtung, Begründung, Verständlicher Titel, Kurzbeschreibung, Erläuterung; sheet „Abweichungen“ — per row Nr., Anwendungstyp, Verwendungszweck („alle“ = not set), Stufe, Gewichtung, Begründung; sheets „O-14 Prioritätsstufen“ and „O-16 Bewertungsstufen“ — the expert's verdict on the terms and explanations (report them to me; UX copy is my document). Begin by checking completeness and tell me what is missing before you plan: every criterion needs a level and a rationale; nothing else is required. Carry the values into the release folder exactly as delivered — never invent, complete or reword a priority or a text; the column „Anmerkung an Philipp“ is for me, list its entries. A stored release never changes: if 2026.1 is imported in any environment I name, the folder becomes the next version. Validate, import and activate in development; give me the commands for staging. Decide #299 with me.

Way of working:
1. Branch sprint08/S8-30-release-2026-1 from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-30_release_2026_1.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

### S8-31 — Legacy removal after the activation of 2026.1 *(on arrival)*

```text
Task S8-31 from docs/sprints/sprint_08/SPRINT_08.md — Legacy removal after the activation of 2026.1
Issues: #52, #158
Requirements / invariants: CAT-10 retired; A11Y-02 (J1 on the active release)
Depends on: S8-30 active where intended; S8-25 merged

Read first: CLAUDE.md and the files of docs/codebase/ for the areas this task touches (index docs/codebase/README.md); in SPRINT_08.md the row of S8-31 plus the sections Dependencies, Owner decisions, Risks and Definition of done; the issues named above (gh issue view 52, gh issue view 158) and their entries in TECH_DEBT_v7.md; always the highest version of each document in docs/ (document names below carry no version on purpose).
Also read: TECH_DEBT §5 (first row, "Legacy filter"), §9.3, §3.3 (TD-70); ARCHITECTURE §12, §16.5 O-32; the protocol of S8-25 (what the legacy filter still holds); eslint.config.js (LEGACY_EXCEPTIONS); docs/codebase/configurator.md and catalog.md

Owner decisions for this task: none
Additional instructions: On arrival only (was S7-31). Remove the legacy filter /filters with configuratorReleaseGuard's switch, LEGACY_FILTER_PATH and the nav constants; CAT-10 with ExistingCatalogSeed, LegacyCatalogReadTests and ProductsByCriteriaFilterTests (retired in TESTING with the reason); marked and ngx-markdown with their provider (O-32: the legal pages keep the project's parser unless I say otherwise); the three M2 entries of LEGACY_EXCEPTIONS; the stepper icons create, done, warning; /filters as the default path of scripts/smoke-dev-server.mjs; what S8-25 left for the filter. TD-70: the procedure keys of „Art der Prüfung“ served by the API. The test release T.1 stays for E2E. Tick every item of TECH_DEBT §5's first row in the protocol.

Way of working:
1. Branch sprint08/S8-31-legacy-removal from an up-to-date main. Scope is exactly this row. Anything else you find goes into the protocol's open points (or a proposed issue), not into this PR.
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S7-27a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_08/S8-31_legacy_removal.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```

---

## Appendix — generic template (for later sprints)

Replace `<S>` with the sprint number (e.g. 9), `<SS>` with the two-digit sprint folder number (e.g. 09) and `<v>` with the current tech-debt register version. Name documents without version numbers. Check that new decision IDs are not used yet.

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
2. Before changing code, give me a short plan: starting point, files, invariants the task activates, tests, and whether the task adds an EF migration (and to which module). If the plan shows more than one session, propose a split (as S5-20a/b). For a screen or component: if the Figma MCP connection is available, look at its frame (node ID from the Figma mapping) before building and compare the result before pushing (CLAUDE §2, Figma files); screens without a frame follow Handoff §5.3. Stop and ask if the row, the documents and the code contradict each other, if a UX copy key or its wording is missing, or if the task needs an owner decision that is not given above (CLAUDE §2, §6.5, §6.6). Do not decide for me: give options with a recommendation.
3. Tests come with the code: a test for an invariant carries INV:<invariant ID> in its name (e.g. INV:API-01) and the Invariant trait (TESTING §8.1). Flip invariants to active in a new TESTING version and record deferred parts there; if another PR merged the same TESTING version first, rebase and renumber yours. If another PR merged a migration of the same module first, rebase and regenerate yours. UI strings only by key. Every new dependency or project needs a licence check (CLAUDE §10) and my OK. SPDX headers on new files.
4. Before pushing: the checklist of CLAUDE §6.7 (use /engineering:code-review if available), build, every test level the change touches, node scripts/check-invariants.mjs, node scripts/check-figma-links.mjs, node scripts/check-i18n.mjs, reuse lint. If another session runs the E2E stack locally at the same time, leave E2E to CI. Sort review findings per CLAUDE §6.8.
5. Write the protocol docs/sprints/sprint_<SS>/S<S>-<NN>_<topic>.md in the structure of the earlier sprints (header with sprint, task, issues, requirements / invariants, status, scope, owner decisions; 1 Starting point, 2 Changes, 3 Self-review, 4 Checks, 5 Open points). Update every document the change touches (docs/codebase/: the section in the file of the area, its row and summary entry in README.md, layout.md; TECHNICAL.md for anything an operator must know; CLAUDE.md only for a rule, command or convention that applies across the codebase; ARCHITECTURE, SPEC §13, Figma mapping, LEGACY_EXCEPTIONS …).
6. Open a pull request against main: task ID, R-/INV- IDs, summary, checks, open points, "Closes #n" only for issues this pull request finishes — name every other issue without a closing keyword in front of it. Do not merge.

Finish with a short report for my control chat: PR link, protocol path, owner decisions needed, deviations from the plan, open points, and whether the task fitted one session.
```
