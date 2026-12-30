# S9-20 — Advice note and links to external product directories

> **Sprint:** 09 · **Task:** S9-20 (3 points; M7.4, M7.5) · **Issues:** none
> **Requirements / invariants:** R-P1-04, R-P1-05 → R-ADV-01, R-EXT-01 – R-EXT-03, SPEC §8.39; **A11Y-01**, **A11Y-08**, **A11Y-09** stay `active` and gain the note and S84; no invariant flipped; TESTING v176 (V709 – V712), ARCHITECTURE v154 (C242), SPEC v3.6
> **Status:** done by Claude Code (2026-12-30), after the owner's decisions below. Pull request #630, not merged by Claude Code.
> **Scope:** exactly the row of S9-20: the advice note below the empty result of S40 and of S32's dialog, S84 „In anderen Verzeichnissen suchen“ from S32's menu, the two settings served by the API, the release check of the advice address. **Both features ship hidden.** No EF migration, no new dependency or project, no new UI string (the five keys came with S9-11).
> **Owner decisions (2026-12-30):** **O-S9-10** — „not yet“: neither the advice address nor the directories are named; SPEC O-43 and O-44 stay open. **D1** — both settings live in `appsettings.json`, one public value for every deployment, no variable of the host. **D2** — the description of a directory is optional; name and `https://` address are required.

## 0. Plan (given before the code) and deviations

The plan: (1) read and check both settings in Platform, serve them with `GET /api/v1/settings`; (2) the client holds the whole answer in one service; (3) the note as one shared component, S84 as a dialog; (4) the release check; one session.

| # | Deviation | Why |
|---|---|---|
| D1 | `ExternalDirectoriesDialog.open` takes the selector of the menu button as `restoreFocus` | Found in the browser check: the focus went to `BODY` after closing, because the menu item that opened the dialog is gone with the menu. Handoff §5.3 wants the menu button |

## 1. Starting point

`main` at 76a14480 (S9-06 merged). After the pull request was open `main` gained S9-14 (b7585c79), which took TESTING v175 (V705 – V708), SPEC v3.5 and §2.190: merged, and this task's versions renumbered to TESTING v176 (V709 – V712), SPEC v3.6 and §2.191; ARCHITECTURE v154 (C242) stayed.

| # | Finding | Consequence |
|---|---|---|
| F1 | The five UX keys were in the UX copy and `de.json` already | No text change |
| F2 | `ServerTimeZone` kept the answer of `GET /api/v1/settings` to itself; `serverTimeZoneGuard` already waits for it before S32 and S40 | The answer moves to `AppSettings`; no further request and no further guard |
| F3 | Anonymous answers are cached for up to an hour | An answer from before the deployment has neither member; the client takes that as nothing configured |
| F4 | The release check reads the repository, not a host's `.env` | Asked: decision D1 |
| F5 | SPEC R-EXT-01 named a description without saying whether it is required | Asked: decision D2, SPEC v3.6 |

## 2. Changes

| File | Change |
|---|---|
| `src/…/Platform/Settings/ExternalLinkSettings.cs` (new), `AppSettingsEndpoint.cs`, `PlatformModule.cs`; `API/…/appsettings.json` | 🔧 `Contact:Advice` and 🔧 `ExternalDirectories`, empty; read and checked at the start; `adviceUrl` and `externalDirectories` in the answer |
| `CLIENT/…/core/settings/app-settings.ts` (new), `core/time/server-time-zone.ts` | One service for the answer; the time zone reads from it |
| `CLIENT/…/shared/components/advice-note/` (new); `product-search`, `from-directory-dialog` | `pa-advice-note` below an empty result, only while the address is set |
| `CLIENT/…/features/workspace/dialogs/external-directories-dialog/` (new); `project-detail` | S84 and the third menu item, only with a configured directory |
| `scripts/check-release-config.mjs`, `.github/workflows/release-check.yml` (comment) | `checkAdvice`: a reserved domain is refused, empty passes |
| Tests | `ExternalLinkSettingsTests.cs` (new), `AppSettingsEndpointTests.cs`, `check-release-config.test.mjs`, the specs of the client parts with `testing/provide-app-settings.ts` (new), `e2e/reflow/directory.spec.ts`, `e2e/reflow/workspace.spec.ts`, `e2e/support/settings.ts` (new) |
| Documents | `ARCHITECTURE_v154.md` (new; v152 deleted), `TESTING_v176.md` (new; v174 deleted), `SPEC_v3.md` v3.6, `TECHNICAL.md` §3.2, §3.3, `figma_code_mapping_procureaccess_v1.md` (built paths), `docs/codebase/` (§2.191 in `workspace-directory.md`, `README.md`, `summary.md`, `layout.md`, `layout-client.md`, `commands.md`), `SPRINT_09.md`, `TASK_PROMPTS.md` |

`CLAUDE.md` is unchanged (S9-23 owns it). The Handoff is unchanged: its two rows describe what was built.

**To show a feature later:** fill its setting in `appsettings.json` by pull request (`TECHNICAL.md` §3.2); no code changes.

## 3. Self-review

Checklist of CLAUDE §6.7 (skill `engineering:code-review`) on the diff of `src/`, `API/`, `CLIENT/`, `scripts/`, `tests/` and `e2e/`. No correctness or security finding is open.

| # | Finding | Sorting |
|---|---|---|
| R1 | S84 lost the focus on closing (D1) | **Fixed**, with a component test and the E2E case |
| R2 | „Produkt aus dem Verzeichnis übernehmen“ (S8-21b), opened from the same menu, loses the focus the same way on Escape | **Follow-up**, not in the row: P1, issue #633 |
| R3 | Both links go to addresses the repository sets; https or `mailto:` is checked at the start, Angular sanitises `href`, `noopener noreferrer` passes nothing on; neither the API nor the client requests an address | No finding |
| R4 | A file such as `appsettings.<Environment>.json` that sets `ExternalDirectories` too would be merged entry by entry with the list, as .NET configuration does | **Won't fix:** the setting lives in one file by decision D1 |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet test --solution ProcureAccess.sln` (unit, architecture, integration on PostgreSQL 17) | 3533 passed, 0 failed (15 min 42 s, beside the tests of another session); not run again after the merge of `main`, which changed no server file |
| Client: `npm run lint`, `npx ng test`, `npm run build:release` | lint clean; 1764 tests in 161 files passed; the release build succeeded. After the merge of `main` (S9-14): lint clean, 1790 tests in 164 files, release build |
| `e2e/`: `npm run typecheck`, `npm run lint` | clean |
| `node --test scripts/check-release-config.test.mjs` | 26 passed; the check itself still refuses the repository for the four known placeholders (O-6, three legal pages), none of them the advice address |
| `check-invariants.mjs`, `check-figma-links.mjs`, `check-i18n.mjs`, `check-icons.mjs` | passed |
| `reuse lint-file` on the new files (Docker; a worktree cannot run the full `reuse lint`, CI does) | compliant |
| E2E (Playwright, axe) | **Not run locally:** another session used the local E2E stack (owner's instruction, 2026-12-30). CI runs it |
| Browser check without the stack | The release build with every API answer mocked, Chromium, 320, 360 and 1 280 px, light and dark: S40 without a result, S84, S32's dialog — axe without violations, no horizontal scrolling, the first focus on the title, S84 returns it to „Produkt hinzufügen“ |
| Figma | No frame for S84 and the note (Handoff §5.3) |
| CI on the pull request (#630) | run 52749040850 on be449797: stages 1 – 8 and CodeQL green, E2E + a11y on all five browser projects; later commits: the checks on the pull request |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | „Produkt aus dem Verzeichnis übernehmen“ on S32 leaves the focus on `BODY` after Escape (R2; WCAG 2.4.3). It was so before this task | Issue #633 (opened 2026-12-30, owner's OK); the fix is the same one line, `restoreFocus`, with a test |
| P2 | The advice address (SPEC O-44, WERTE.IT) and the directories (O-43, project team) are not named | Hidden until then |
| P3 | A changed setting reaches an anonymous visitor after up to an hour (cache of `GET /api/v1/settings`) | Leave; named in `TECHNICAL.md` |
