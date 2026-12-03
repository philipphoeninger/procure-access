<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S7-18 — Deferral until the tester's pass (O-S7-14)

> **Sprint:** 07, task S7-18 (GP.5), planning record only. The fixes themselves get their own protocol, `S7-18_a11y_fixes.md`, when they are built. **Issues:** #311 (stays open). **Requirements / invariants:** none changed; A11Y-07 stays `planned`.
> **Status:** done by Claude Code (2026-12-03) on branch `sprint07/S7-18-deferral`. **E2E left to CI:** another session was using the local E2E stack at the same time, so it was not started. The change touches only planning documents: no code, no screen, no test, no EF migration, no new dependency, no UI string.
> **Scope:** record the owner's decision to defer S7-18 in the sprint plan, its task prompt, the roadmap and the tech-debt register. Nothing is built.
> **Owner decision (2026-12-03):** **O-S7-14** — the owner asked whether S7-18 can move to a later sprint, or to the end of all tasks before the pilot, because the tester needs more time. Claude proposed a third option: bind it to no sprint and run it once the findings arrive. The owner asked for that to be written down.

## 1. Starting point

- S7-18 (4 points) is gated on the tester's pass (TD-49, #311). The guide for the pass is done (S7-17), but the tester needs more time.
- The plan already allowed a gated task to move to sprint 08 if its input was late (ROADMAP G-P, "What no sprint can finish alone"; `TASK_PROMPTS.md`, rules for running tasks).
- The task cannot move to after the pilot. "No open issue labelled `a11y` + `blocker`" is a G-P gate criterion (SPEC §12). Also, until the pass is done, M2 – M5 are development milestones, not pilot-ready ones (TD-49).
- S7-19, the other gated G-P task in this sprint, got its input and was merged (#501, O-S7-13).

## 2. Changes

| File | Change |
|---|---|
| `docs/sprints/sprint_07/SPRINT_07.md` | Owner decision O-S7-14. The S7-18 task row and its dependency row say it is bound to no sprint. Close-out row "Carried over to sprint 08": S7-18, its 4 points not counted in sprint 07 |
| `docs/sprints/sprint_07/TASK_PROMPTS.md` | The gated-task rule names the exception for S7-18. Its prompt block keeps the ID, the branch name and the protocol path if it runs after sprint 07, and its points count in the sprint that does it |
| `docs/ROADMAP_v9.md` (new; v7 deleted, v8 kept) | GP.5: the guide is done and the fixes float. GP.4 marked done (S7-19), because the paragraph "What no sprint can finish alone" names both tasks. That paragraph, the G-P line of the overview and the forecast line are updated, and the changes table has a v9 row. Every other number is left for the sprint-07 close-out, as v8 did |
| `docs/TECH_DEBT_v7.md` (in place, as S7-12, S7-13 and S7-19 did) | Status line. The *When* column of TD-49 and TD-41. The GP.5 line of §9.2 |

**What the decision means:**

- **One ID, one place.** S7-18 keeps its ID, its row in `SPRINT_07.md` and its prompt in `TASK_PROMPTS.md`, in whatever sprint it runs. A later sprint plan lists it as carried rather than giving it a new ID.
- **When it runs.** It starts in the next free window after the tester's findings arrive. It is counted in the sprint that does it, and each close-out carries it until then. A sprint that reserved its points pulls its M6 stretch work in instead.
- **The gate.** The pilot does not start before S7-18 is merged. No other task is deferred by this decision.

## 3. Self-review (CLAUDE §6.7, §6.8)

- **Consistency:** every place that described when S7-18 runs was checked: the sprint row, the dependency row, R1 and the sequence; the prompt rule and the prompt block; ROADMAP GP.5, the overview, the paragraph and the forecast; TECH_DEBT TD-49, TD-41 and §9.2. The sprint's success criterion "Accessibility pass prepared (GP.5) … *gated:* findings fixed" and risk R1 still hold as written, so they are unchanged. The planned load ("7 gated") is history and stays.
- **Not decided here:** TD-66, the announcement of an organisation switch, only needs the owner's UX key, not the tester. It could leave S7-18 and be done earlier. This is listed as an open point, not changed, because the owner did not decide it.
- **No findings to fix.**

## 4. Checks

| Check | Result |
|---|---|
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs` | passed (12 checked, 14 not built yet) |
| `node scripts/check-i18n.mjs` | passed, 0 errors |
| `reuse lint-file` (Docker image `fsfe/reuse`) on the five changed files | passed (exit 0); the full `reuse lint` scans build output in a worktree, so CI runs it |
| Build, unit, integration, component tests | not run: no code changed |
| E2E | left to CI: no code changed, and another session was using the local E2E stack at the same time, so it was not started |

## 5. Open points

1. **TD-66 out of S7-18 (owner's choice):** once the owner gives the UX key for the organisation-switch announcement (TD-79), it can be built as its own small task before the pass, which makes S7-18 smaller. TD-41 stays in S7-18, because the tester's pass is its *When*.
2. **The next sprint plan** (sprint 08) lists S7-18 as carried, with its 4 points reserved only if the tester has a date.
3. **The sprint-07 close-out (S7-04)** fills in the rest of the close-out table. ROADMAP's totals and forecast follow in the next full version.
