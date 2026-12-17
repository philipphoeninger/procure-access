# S9-02 — E2E reliability: `tabTo` fails fast, the three hangs named, DI scopes validated

> **Sprint:** 09 · **Task:** S9-02 (1 point) · **Issues:** #584, #589 (TECH_DEBT_v8 TD-131, TD-132, TD-133)
> **Requirements / invariants:** A11Y-02 stays `active` and green (J1, J2, J4, J7 touched); no invariant flipped; TESTING v170 (V677 – V681)
> **Status:** done by Claude Code (2026-12-17), plan approved by the owner (decisions 1 (a), 2 (a) below). Pull request open, not merged.
> **Scope:** exactly the row of S9-02. E2E helpers and five specs; the API's service registrations moved into one method and a unit test on it. No EF migration, no new dependency, no UI string, no screen.
> **Owner decisions:** none in the sprint. In the plan: **1 (a)** the scope-validation test is a unit test on registrations extracted from `Program.cs` (not a switch in the integration host); **2 (a)** every layout probe without a wait of its own is fixed, not only J2's.

## 1. Starting point

`main` at 5348e3c4 (S9-01 merged). The Playwright reports of the three runs of #584 were still stored; their traces name the cause.

| # | Finding | Consequence |
|---|---|---|
| F1 | **Run 48372179005, J2 on mobile-chrome** (`j2-workspace.spec.ts`, the second assessment after the publication). Trace: `openTab` ends with the tab's H1 focused at 110 944 ms; `assess` asks `levelSelect.count()` at 110 950 ms and gets 0 — S34b has not rendered its list yet —, so it takes the layout from 600 px and `tabTo` waits from 110 953 ms for `radio[checked]`, which the compact layout (a select) never has. The test ends after 300 s inside `locator.evaluate`. The page in the failure snapshot is complete and correct | Cause in the test: `count()` does not wait |
| F2 | **Run 49571004302, J2 on mobile-safari:** the same sequence at the same line (H1 focused 205 381 ms, `queryCount` 205 387 ms, the wait for the radio from 205 394 ms). The J7 failure of the same run is another one (axe, `aria-required-children` on S55 step 1: #580, fixed by #581) | The same cause |
| F3 | **Run 49691542937, J7 on mobile-safari:** `page.goto('/produkte?q=…')` ends at 366 126 ms, `isVisible()` of „Filter und Sortierung“ answers at 366 144 ms (not yet rendered), the disclosure is skipped and `tabTo` waits for the combobox „Anwendungstyp“ behind it | The same kind of cause; fixed on `main` by 381e910d (wait for S40's H1), committed six minutes after the merge that this run tested |
| F4 | Why only this call of `assess`: the other two (`:313`, `:463`) come after expectations on the list; `:567` is the only one right after `openTab`, whose last expectation is the H1 of the parent page. Why only mobile projects: from 600 px the wrong answer "no select" is the right one | — |
| F5 | The same probe without a wait: `accountMenuButton(page).isVisible()` in `identity/account.spec.ts` and `identity/preferences.spec.ts` right after the H1 of `/` (the full header shows the menu „Konto“ only when the session probe has answered — the wrong answer there sends a desktop project to the compact „Menü“, which it does not have, and `click` waits until the test's timeout), in J1 and in `preferences.spec.ts`'s `signOut` later in the test; J4's `login.isVisible()` | Fixed with the same helper (decision 2 (a)) |
| F6 | Probes with a wait before them: J7's and `reflow/contribution.spec.ts`'s „Keines davon“ (after `expect(a.or(b)).toBeVisible()`), J7's disclosure (after 381e910d), the `count()` calls that read a number after an expectation on the same list (`s42-entry`, `workspace/assessment`, J2 `:226`, `:460`), `support/combobox.ts` (inside `toPass`) | Left as they are |
| F7 | `Program.cs` registered every service in its top-level statements; a unit test cannot call them | Moved unchanged into one extension method (decision 1 (a)) |
| F8 | `saved-list-page.spec.ts` „shows the list name as H1 …“: S8-20 kept no message of the one failure. Vitest runs with its default limit of 5 s a test | Measured (2., 4.) |

## 2. Changes

| File | Change |
|---|---|
| `e2e/support/keyboard.ts` | `tabTo` and `arrowTo`: before the first key `inPage` waits `TARGET_TIMEOUT` (5 s, the time an expectation gets) for the target and fails with „tabTo: <locator> was not in the page within 5 s, so the keyboard cannot reach it. Is it rendered at this viewport, and had the page rendered when the test chose the layout?“; every focus check (`hasFocus`) has the same bound and fails with „… did not answer within 5 s whether it has the focus: it left the page while the keyboard moved, or the page did not respond.“ Both keep the Playwright error as `cause`. New `isShownInsteadOf(control, alternative)`: waits until one of the two is visible, then answers whether it is `control`. No retry, no longer timeout |
| `e2e/support/session.ts` | `hasAccountMenu(page)`: `isShownInsteadOf` for the menu „Konto“ against the compact header's „Menü“ |
| `e2e/support/keyboard-helper.spec.ts` (new) | Self-test on pages built in the test, six cases per browser project: both helpers fail within seconds with the control's name; a control outside the tab order still fails with the 80 presses; a control that leaves the page under the keyboard; a control that renders 500 ms late is reached; `isShownInsteadOf` answers `true` where `count()` just said 0 |
| `e2e/journeys/j2-workspace.spec.ts` | `assess` chooses the layout with `isShownInsteadOf(select, checked radio)` (F1, F2) |
| `e2e/journeys/j1-configurator.spec.ts`, `j4-directory-read.spec.ts`, `e2e/identity/account.spec.ts`, `preferences.spec.ts` | The header probes through `hasAccountMenu` / `isShownInsteadOf` (F5) |
| `API/API.ProcureAccess/Extensions/ApiServiceRegistration.cs` (new), `Program.cs` | `AddProcureAccessApi(configuration, environment)` holds the registrations of `Program.cs`, moved unchanged with their comments; `Program.cs` calls it. No registration added, removed or reordered |
| `tests/ProcureAccess.Tests.Unit/Operations/ServiceProviderValidationTests.cs` (new) | Builds that container with `ValidateScopes` and `ValidateOnBuild` on the shipped `appsettings.json` for `Development`, `E2E` (both with the test clock) and `Production` (with a throwaway key-ring certificate); two cases add a scoped service to a singleton and an unregistered dependency and expect the failure that names them. Nothing connects |
| `docs/TESTING_v170.md` (new), `docs/TESTING_v168.md` (deleted) | V677 – V681; §3.3 row for the keyboard helpers |
| `docs/codebase/quality.md`, `README.md`, `summary.md`, `layout.md`; `e2e/README.md` | §2.183 with its rows and entry; the `e2e/support/` and API host entries; the helper's row |
| `CLAUDE.md`, `docs/codebase/claude-md-history.md` | §3 „E2E“: „choose a layout's control with its `isShownInsteadOf`, never `isVisible()`/`count()` (no wait, S9-02)“ and `hasAccountMenu`; room made in the same rule and by one example of „Backend modules“ (history line); 37 941 → 37 994 characters. In a commit of its own (5., P1) |

**Scope validation found nothing on `main`:** the container builds in all three environments. The two negative cases show that it would not have passed by being blind.

**The unit-test flake (TD-132), named as far as the evidence goes.** Not a race in the test: the limit of 5 s on a starved machine.

| Run of the whole client suite (479 files, 1 709 tests) | Result | `saved-list-page` first test | Slowest test |
|---|---|---|---|
| alone, twice | 0 failed, 0 failed | 2 197 ms, 2 396 ms (1 522 ms when the file runs alone) | 2 416 ms, 2 613 ms (`criteria-list.spec.ts`, first test) |
| beside the .NET suite (load average 19 on 8 cores), as in S8-26 OP5 | **3 failed, each „Test timed out in 5000ms“** (`product-administration`, `login-page`, `new-password.routing`; 10 – 14 s) | 3 235 ms, passed | 13 803 ms |

The five slowest tests of a quiet run are the first tests of page specs with an axe run (cold render plus the first axe run of the file); the saved-list test is the second slowest of 1 709, so it has the least room of nearly all. Which test fails under load is chance — the three of this run are not the three of S8-26. **Not changed:** the limit (no longer timeout), the test. **What the next failure shows:** „Test timed out in 5000ms“ means this cause — look at what else ran on the machine; an assertion message means something else, and then the cause is in the test or the page.

## 3. Self-review

Checklist of CLAUDE §6.7 (`/engineering:code-review` on the diff):

- **Security, privacy:** no request, header, right or data changes. The unit test's settings are invented (a connection string that never connects, `example.test`); the certificate is made in the test run.
- **Correctness:** the registrations moved textually (the diff of `Program.cs` is the removed block; the new file is that block with `builder.Services` → `services`); the API started from the branch in the environment `E2E` and served the whole suite; 3 383 .NET tests green. `isShownInsteadOf` uses `.or(…).first()`, so two visible controls do not break strict mode; by contract only one of the two exists.
- **N+1, performance:** one more round trip per `tabTo`/`arrowTo` call (`waitFor`), not per key.
- **Edge cases:** a target that is in the page but outside the tab order still fails with the count of presses; a target that renders late is waited for; a target that leaves the page fails within 5 s with the second message.
- **Accessibility:** nothing shown changes; the journeys still use the keyboard only.

Findings, sorted (CLAUDE §6.8):

| # | Finding | Sorting |
|---|---|---|
| R1 | The comment of `TARGET_TIMEOUT` said „the test's 5 minutes“; other specs have 30 s or 90 s | **Fixed** (wording) |
| R2 | The bound on the focus check turns a page that does not answer for more than 5 s into a failure where the old helper waited. Seen with Firefox on the local stack (4.): one evaluation took 8 s and 11 s in J1 | **Won't fix:** that is the point of the bound, and every expectation has the same 5 s; the message says which of the two cases it is. On CI the same evaluations take about 10 ms (trace of F1 – F3) |
| R3 | `ValidateOnBuild` does not see handler and controller parameters, factory-delegate registrations, or a scoped service resolved from the root provider | **Won't fix here:** stated in the test's summary, TESTING V680 and §2.183. The integration suite exercises the handlers; a check of the root-provider case would be the switch of plan option 1 (b) (5., P4) |
| R4 | A service registered in `Program.cs` after this change would escape the test | **Won't fix (no mechanism added):** the comment at the call, the class summary and §2.183 say so; `Program.cs` now registers nothing itself, so a new line there stands out in review |

## 4. Checks

| Check | Result |
|---|---|
| E2E locally, **chromium**, whole suite | **219 passed** (4.8 min), incl. the six new cases |
| E2E locally, **mobile-chrome**, whole suite | **219 passed** (4.2 min) — J2 and J7 at the viewport of the hangs |
| E2E locally, **firefox**: the changed specs alone (J1, J2, J4, J7, account, preferences) | **12 passed**; the helper spec 6 passed |
| E2E locally, **firefox**, whole suite | 208 passed, **10 failed** — generic test timeouts (`page.evaluate`, `locator.check`, `toBeVisible`) in J1 – J5, three workspace specs and `reflow/contribution`. **Baseline:** `main`'s unchanged specs on the same stack: 204 passed, 6 failed the same way in J1, J2, J3, `password-reset`, the reflow specs (plus two that only missed `docs/` in the exported copy). The machine was at load 16 from Firefox's four workers; so this is the local stack, not the change. **CI decides for Firefox** |
| E2E **webkit, mobile-safari** | CI only (no WebKit on this machine) |
| Local stack | No image build (2.3 GB free on `/`): PostgreSQL 17 in tmpfs and Mailpit as throwaway containers, the API of the branch with `dotnet run` in the environment `E2E` and the variables of `docker-compose.e2e.yml`, the client with `ng serve --port 4300`; all stopped and removed afterwards. The dev stack was not running and was not touched |
| `npm run typecheck`, `npm run lint` (e2e, scripts) | green |
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet test --solution ProcureAccess.sln` | **3 383 passed** (Unit, Architecture, Integration) |
| `dotnet format ProcureAccess.sln --verify-no-changes` | green |
| `npx ng test` (whole client, twice alone) | 1 709 passed both times; a third run beside the .NET suite failed three tests on purpose (2.) |
| `check-invariants.mjs`, `check-figma-links.mjs`, `check-i18n.mjs`, `check-icons.mjs`, `check-base-images.mjs`, `check-api-notices.mjs` | green |
| `reuse lint-file` on the four new files (Docker) | green |
| Figma | no screen or component changed; nothing to compare |
| CI on the pull request | see the pull request; every required stage must be green before it is ready |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | `CLAUDE.md` changed outside S9-23: the sprint says „`CLAUDE.md` only in S9-23“ (R9, Definition of done), the task prompt says to record a cross-codebase rule there after making room. Followed the task prompt, as S9-07 did, in a commit of its own | **Owner (2026-12-17): keep it** — the rule stays in `CLAUDE.md`; it is in `quality.md` §2.183, TESTING §3.3 and `e2e/README.md` too |
| P2 | **A fourth red run on `main`, not a hang: 50134646748 (2026-12-17, merge of #599), J4 on mobile-chrome.** `openSignIn` opens the compact menu, `tabTo` reaches the drawer's „Anmelden“ within 0.4 s of the drawer becoming visible, Enter follows — and S01 never opens (`toBeFocused` on its H1 fails after 5 s). The next run passed. Not caused by the probe fixed here (on a mobile viewport its answer was right). Suspected, not shown: the keys arrive while the drawer still opens and moves its focus — the rule „in a dialog, wait for its first focus before the first key“ (S6-01), which `openSignIn` and J1's compact branch do not follow for the drawer | **Owner (2026-12-17): a new issue, not this pull request — #605.** There: name the cause from the trace (artifact `playwright-report-mobile-chrome` of that run), then wait for the drawer's first focus |
| P3 | Firefox on the local dev-server stack times out in the long journeys, with `main`'s specs too (4.); under that load one focus check took 8 – 11 s | Nothing for CI. Locally run Firefox with `--workers=2`, or the changed specs alone |
| P4 | Scope validation does not cover a scoped service resolved from the root provider at run time; only `Development` checks that (R3) | If wanted: `UseDefaultServiceProvider(o => o.ValidateScopes = true)` in `ProcureAccessApiFactory` — plan option 1 (b), a line in the integration host. Proposed issue or TD row |
| P5 | TD-132: the first tests of the page specs take 2 – 2.6 s of the 5 s limit in a quiet run (cold render plus the first axe run) | Leave. If they fail in CI's client job, where nothing runs beside them, measure there before changing a limit |
| P6 | TECH_DEBT (next version, sprint close-out): TD-131 and TD-133 done; TD-132's first two items named (the limit under load), its third (S8-01 OP1: why S7-16 saw #498 three times locally) not looked at here — a starved machine fits it too, but nothing shows it | TECH_DEBT_v9 |
| P7 | `CLAUDE.md` §5 still names SDK 10.0.404 (S9-01 open point 1); this machine has 10.0.405 since this task | S9-23 |
| P8 | The headers of ARCHITECTURE, SPEC, the Handoff, the Figma mapping and ROADMAP name `TESTING_v168.md`, deleted here as the third-newest | Each document's next version, as usual; git history has the file |
| P9 | #584's second condition („the next 20 CI runs on `main` have no hang“) is replaced by the named cause; a hang of this kind can now last 5 s at most and names its control | Close #584 with this pull request |
| P10 | `main` gained S9-11 and S9-30 while the pull request was open; S9-11 took `docs/codebase/` §2.182 first | Merged `main` into the branch: this task's section is **§2.183** (README „How to use it“: the later pull request renumbers); TESTING v170's inputs name UX copy v66, Handoff 1.70 and Figma mapping 1.50. No code conflict |
