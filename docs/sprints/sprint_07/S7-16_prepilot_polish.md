# S7-16 — Pre-pilot polish: one time zone, `.contrast-more`, content links

> **Sprint:** 07 · **Task:** S7-16 (1 point) · **Issues:** none (TECH_DEBT_v7 TD-47, TD-69, TD-67)
> **Requirements / invariants:** SPEC §8.3, §8.4 (EXP-01 – EXP-03 stay green), R-SAV-04 / SD15 and R-CAN-05 (behaviour unchanged), R-SET-04 (stays open until H2); A11Y-01, A11Y-06, A11Y-08 gain cases; no invariant changes status
> **Status:** done — pull request #496 open (2026-12-03); main merged in on 2026-12-03 (§6: renumbered to ARCHITECTURE v119 / C207, TESTING v124 / V448 – V451, SPEC v2.74, CODEBASE §2.132)
> **Scope:** exactly the row of S7-16. No EF migration, no new dependency, project or project reference, no endpoint, no problem type, no UI string.
> **Owner decisions:** O-S7-9 (2026-12-03): one 🔧 `App:TimeZone` with the default `Europe/Berlin` replaces `ShareLinks:TimeZone` and `Workspace:TimeZone`, and every date the task names uses the German day of that zone; `.contrast-more` shows the reviewed standard theme until H2 (the legacy, unreviewed colours go). On the old keys (owner, 2026-12-03): the API fails the start with a clear message naming `App:TimeZone` while `ShareLinks:TimeZone` or `Workspace:TimeZone` is still set — no fallback.

## 0. Plan (written before the code)

The owner cannot be asked in this batch, so the plan stands here instead of waiting for approval.

- **Starting point:** two 🔧 zones (`ShareLinkSettings.TimeZone` in Platform, `WorkspaceSettings` in Workspace), both Europe/Berlin; the criteria export (`ExportFileWriter`, `XlsxExportFormatter` „Info“) and the account export (`AccountExportEndpoints.FileNameOf`) use the UTC day. `.contrast-more` applies the legacy mixin `high-contrast-overrides`. Content links get their colour per component, or none (S01's registration link has the browser's colour).
- **Time zone:** `AppTimeZone` in `Platform.Contracts/Time` (every module that needs it already references `Platform.Contracts`, so no reference changes and `ModuleMap` stays), read once by Platform (`Platform/Time/AppTimeZoneSetting`) and registered as a singleton; the reader fails the start for a missing or unknown zone and for either old key (decided: no fallback). Share links, the evidence date, the export file name and „Info“, and the account export file name take it from the services. `ExportDocument` gets `GeneratedOn` (the German day), set by the writer, so name and sheet cannot differ.
- **`.contrast-more`:** delete the rule and the legacy mixin; keep the class (`AppearanceService`) as the hook for H2.
- **Content links:** one zero-specificity rule `:where(a) { color: var(--mat-sys-primary) }` in `main.scss` (Handoff §1.2 „Links“, §6.1); remove the per-component copies of the same colour; the footer keeps its own.
- **Tests:** unit — the reader (old keys, missing, unknown, appsettings), `DayOf`/`StartOf` at 0:30 CET and CEST, the writer at 0:30 German time (file names and „Info“); integration — the real host refuses each old key, and the criteria and account exports at 0:30 German time with the fake clock; E2E — forced `prefers-contrast: more`: the colours equal the standard theme in both appearances, axe in both appearances (start page, S01), the colour of S01's registration link. E2E left to CI (another session uses the local E2E stack).
- **Invariants:** none flipped; EXP-01 – EXP-03 stay green; A11Y-01, A11Y-06, A11Y-08 gain cases (TESTING v124 after the merge of main, §6).
- **EF migration:** none. **Figma:** no frame is touched (S01 has no frame in the mapping; the link colour follows Handoff §1.2).
- **Size:** one session.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | `ShareLinks:TimeZone` (S5-23) and `Workspace:TimeZone` (S6-15) are read by two settings classes with the same checks | One `AppTimeZone`; both classes lose the zone (`WorkspaceSettings` had nothing else and is deleted) |
| F2 | `ExportFileWriter` names the file by `GeneratedAt.ToString("yyyy-MM-dd")` of a UTC moment; `XlsxExportFormatter` writes `GeneratedAt.UtcDateTime.Date` on „Info“; `AccountExportEndpoints.FileNameOf` uses `UtcDateTime` | Between 0:00 and 1:00 (CET) or 2:00 (CEST) German time all three named the day before (TD-47) |
| F3 | `XlsxExportFormatterTests` pinned that behaviour: 23:30 UTC on 12 November → „12.11.2026“ | Now „13.11.2026“, the German day |
| F4 | The integration fixture's fake clock is shared and only moves forward; `ShareLinkTests` sets it to 23:30 UTC | Every export test that compared the file name with the UTC day would fail after it once the day is German: they count the German day now (`Tests.Shared/Time/GermanTime`) |
| F5 | `appsettings.json` already has an `App` section (`BaseUrl`, S7-09); compose passes the API only the variables it lists, and lists neither old key | `App:TimeZone` sits beside `BaseUrl`; no compose or `.env.example` change, because the default needs no variable |
| F6 | `AddPlatformModule` is also called by the `catalog` and `roles` command hosts | They read and check the zone too; with `appsettings.json` they start as before |
| F7 | `.contrast-more` is the only reader of `high-contrast-overrides`/`_high-contrast-value`; Handoff §1.1 already says „honour `prefers-contrast: more` only by keeping Material's defaults; do not ship a half-designed theme“ | Rule and mixin deleted; the code now does what the Handoff says |
| F8 | Ten component stylesheets set `color: var(--mat-sys-primary)` on their links; S01's „Noch kein Konto? Jetzt registrieren“, the website and report links of S33/S34 and the links of the legal pages set nothing (browser blue, also in the dark appearance) | One global rule; the copies go (TD-67) |

## 2. Changes

1. **`App:TimeZone`.** `Platform.Contracts/Time/AppTimeZone.cs` (`Setting`, `Zone`, `DayOf(moment)`, `StartOf(day)`); `Platform/Time/AppTimeZoneSetting.cs` reads the setting: either replaced key set (any value, also the same zone) → `InvalidOperationException` naming the key, its environment variable (`ShareLinks__TimeZone`, `Workspace__TimeZone`) and `App:TimeZone`; missing or blank → „App:TimeZone is required (Europe/Berlin)“; unknown → „… is not a time zone of this system (is tzdata installed?)“. `PlatformModule.AddPlatformModule` registers it right after `TimeProvider`. `appsettings.json`: `App:TimeZone` = `Europe/Berlin`; `ShareLinks:TimeZone` and the section `Workspace` removed.
2. **Users of the zone.** `ShareLinkSettings` keeps `MaxExpiryMonths` and `DefaultExpiryDays`; `ShareLinkService` takes `AppTimeZone` (`ExpiryWindow`, `LastDayOf`, `EndOf` = `StartOf(day + 1)`). `CandidateEndpoints` (add and change an evidence) take `AppTimeZone` for „today“; `WorkspaceSettings.cs` deleted, its registration removed.
3. **Export dates (TD-47).** `ExportDocument(Content, GeneratedAt, GeneratedOn)`; `ExportFileWriter` takes `AppTimeZone`, sets `GeneratedOn = DayOf(now)` and names the file by it; `XlsxExportFormatter` writes `GeneratedOn` as „Erstellt am“; the workbook's created and modified stay the UTC moment. `AccountExportEndpoints.FileNameOf(generatedAt, timeZone)`; the endpoint takes `AppTimeZone` from the services; `generatedAt` in the JSON stays the UTC moment.
4. **`.contrast-more` (TD-69).** `styles/theme.scss`: the rule is replaced by a comment (what the class means until H2, where it is tested); the comment on the pinned light values no longer mentions it. `styles/_theme-colors.scss`: `_high-contrast-value` and `high-contrast-overrides` deleted. `core/a11y/appearance.ts`: the doc comment says the class has no colours of its own until H2. `AppearanceService` and its tests are unchanged; the API still refuses `contrast: "high"`.
5. **Content links (TD-67).** `styles/main.scss`: `:where(a) { color: var(--mat-sys-primary); }` with the reason. Removed as duplicates: the link colours of `criteria-list`, `filter-option`, `catalog-text` (with their now empty classes in the templates), `procedure-sections`, `saved-lists-page`, `criterion-card`, `projects-page`, `project-detail`, `breadcrumb`, `register-page`. Links that look like something else keep their own colour through specificity: Material buttons and menu items, the skip link, the header's brand (`color: inherit`), the error summary (`inherit`); the footer keeps its rule.
6. **Tests.** Unit: new `Configuration/AppTimeZoneSettingTests` (9 cases), `Export/ExportFileNameTests.Write_AroundGermanMidnight_NamesTheGermanDayInTheFileAndOnInfo` (3 cases), `XlsxExportFormatterTests` and `CsvExportFormatterTests` with the day, `ShareLinkSettingsTests` without the zone. Integration: new `Operations/TimeZoneStartupTests` (3), `ExportEndpointTests.Export_AtHalfPastMidnightGermanTime_NamesTheGermanDayInTheFileNameAndOnInfo`, `AccountExportTests.Export_AtHalfPastMidnightGermanTime_NamesTheGermanDay` (both assert first that the UTC day is the day before); `ExportEndpointTests`, `SavedExportEndpointTests` and `AccountExportTests` count the German day. Shared: `Time/GermanTime` (`Zone`, `DayOf`, `HalfPastMidnightAfter`). E2E: `e2e/shell/appearance.spec.ts`, describe „More contrast and content links (S7-16)“ with `test.use({ contrast: 'more' })` — „INV:A11Y-06 …“ (class set, light roles = Handoff §1.2, dark roles = those of a context with `contrast: 'no-preference'`), „INV:A11Y-01 INV:A11Y-08 axe … in both appearances“ (start page, S01; the axe helper's `emulateMedia({ colorScheme })` keeps the context's contrast), and the colour of S01's registration link in both appearances.
7. **Documents.** `ARCHITECTURE_v119.md` (C207), `TESTING_v124.md` (V448 – V451), `SPEC_v2.md` v2.74 (v2.74-1, v2.74-2; §8.3 and §8.4 name the zone), `CODEBASE_v1.md` (§1, §2.0, §2.132, pointers in the share-link, candidate, theme and settings paragraphs, §3), `TECHNICAL.md` §3.2 (the setting, the start failure on the old keys, how a deployment would change it), `CLAUDE.md` §7 (a calendar day only through `AppTimeZone`; 39 316 characters after the merge of main). Handoff, UX copy and Figma mapping unchanged (F7; no string, no frame). TECH_DEBT stays at v7 (new version at the sprint end); TD-47, TD-69 and TD-67 are closed by this PR.

## 3. Self-review (CLAUDE §6.7, §6.8)

Security and privacy: no endpoint, no new log content; the start message quotes the configured zone, which is no secret. Correctness: `DayOf` converts the UTC moment with `TimeZoneInfo.ConvertTime`, `StartOf` the zone's midnight with `ConvertTimeToUtc` — midnight is never skipped or repeated in the DACH zones (as before in `ShareLinkService`); the unit tests cover CET, CEST and the evening before. Share links and evidences behave exactly as before with the default (their tests are unchanged and green). The minimal-API handlers receive `AppTimeZone` as a service, because it is registered (the integration tests prove the binding). N+1: no query changed. Accessibility: the colours of more contrast are the reviewed standard ones, checked by axe in both appearances in CI; links keep their underline (Handoff §6.1); the legal pages' links move from the browser's blue, which is dark on the dark surface, to the primary colour of the appearance.

| Finding | Sorting | Reason / fix |
|---|---|---|
| The old keys are refused also when they hold the same zone as `App:TimeZone` | won't fix | Decided by the owner (no fallback); a key that is never read must not look effective. The message says how to fix it |
| An old key set to an empty string (`Workspace__TimeZone=`) also stops the start | won't fix | Same reason; compose does not pass either key, so only a hand-made deployment can set it |
| The `catalog` and `roles` commands now fail with an old key too | won't fix | They call `AddPlatformModule` and would carry the same wrong configuration; one rule for every host |
| `:where(a)` colours every link without a class of its own, also in the legacy product screens | won't fix | That is TD-67's aim; the legacy screens go in sprint 08, and their links are plain text links |
| The usage events keep the UTC day (`OccurredOn`) | follow-up (owner) | Not named by O-S7-9 or the row; changing it changes the metric queries of `TECHNICAL.md` §8. Open point 1 |
| `$secondary-palette`, `$error-palette` and the `@use '@angular/material'` of `_theme-colors.scss` are unused | follow-up | Pre-existing legacy (the classes that used the palettes are gone); not this row. Open point 3 |
| Unit test `UsageEventBackgroundWriterTests.Write_StoreThrowsUnexpectedly_DropsThatBatchAndKeepsRunning` failed in 3 of 5 local runs of the whole unit suite and passed in the other two | follow-up issue | Untouched by this task (usage events); timing under load. Open point 2 |

No finding affects correctness or security of the change; one review round is enough.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet test --solution ProcureAccess.sln` (unit, architecture, integration with Testcontainers) | 2450 passed, 0 failed, 0 skipped; the unit suite alone, five runs: 1063 passed twice, 1062 three times with the unrelated flaky test of open point 2 |
| `node scripts/check-api-notices.mjs` | 38 packages, 0 errors |
| Client `npm run lint` | all files pass |
| Client `npx ng test` | 109 files, 1188 tests passed |
| Client `npm run build:release` | built; the global stylesheet holds `:where(a){color:var(--mat-sys-primary)}` and no `contrast-more` |
| `e2e`: `npm run typecheck`, `npm run lint` | clean |
| `node scripts/check-invariants.mjs` | gate passed (TESTING v124 after the merge of main) |
| `node scripts/check-figma-links.mjs` | 12 checked, 14 not built yet, 0 pending |
| `node scripts/check-i18n.mjs`, `check-icons.mjs`, `check-base-images.mjs` | 0 errors |
| REUSE | `fsfe/reuse lint-file` on the five new source and test files, the two new document versions and this protocol: no finding. The full `reuse lint` scans build output in a worktree, so it was not run; CI runs it |
| E2E | not run locally: another session used the local E2E stack at the same time. The new cases of `e2e/shell/appearance.spec.ts` and every axe run of the journeys (content-link colour on all screens) are left to CI |
| Figma | no frame touched (S01 has none in the mapping; the link colour is Handoff §1.2) |

## 5. Open points

1. **Usage events (owner).** `OccurredOn` of the two usage events (SPEC §9.1, ARCHITECTURE §5.7) is still the UTC day. O-S7-9 names the export dates, the share links and the workspace; whether the metric day should also be German changes the queries of `TECHNICAL.md` §8 and needs a decision. Proposal: keep UTC (an aggregate over weeks, no user sees the day).
2. **Flaky unit test (proposed issue).** `UsageEventBackgroundWriterTests.Write_StoreThrowsUnexpectedly_DropsThatBatchAndKeepsRunning` fails now and then when the whole unit suite runs (`harness.Store.Stored` empty where `["next"]` is expected); untouched here.
3. **Dead Sass (follow-up).** `_theme-colors.scss` still exports `$secondary-palette` and `$error-palette` for legacy classes that no longer exist, and its `@use '@angular/material'` is unused since the mixin went.
4. **Merge order.** After the merge of main (§6) this PR writes `ARCHITECTURE_v119.md` (C207), `TESTING_v124.md` (V448 – V451), SPEC v2.74 and `CODEBASE` §2.132; a PR merged first with the same numbers means another renumbering here.
5. **H2.** R-SET-04 stays open: „Hoher Kontrast“ on S60 and its colours wait for the design and its review; `.contrast-more` is the hook.

## 6. Merge of main (2026-12-03)

#497 (S7-20), #495 (S7-13) and #494 (S7-14) merged into `main` after this PR was opened and took the numbers it used. `main` was merged into the branch (a merge, not a rebase). Conflicts: `docs/CODEBASE_v1.md` (§1, §2.0, the new sections, §3), `docs/SPEC_v2.md` (header line, the v2.73 change section) and `docs/TESTING_v122.md` (added on both sides). `CLAUDE.md` and `TECHNICAL.md` merged without a conflict; both keep S7-14's lines and this task's.

| Before | After | How |
|---|---|---|
| `ARCHITECTURE_v116.md`, C204 | `ARCHITECTURE_v119.md`, **C207** | Built from main's v118 with this task's change section on top; v116 and v117 deleted, so v118 and v119 remain |
| `TESTING_v122.md`, V442 – V445 | `TESTING_v124.md`, **V448 – V451** | Built from main's v123 (S7-14's V447 is the last before); v122 deleted, so v123 and v124 remain |
| SPEC v2.73 (v2.73-1, v2.73-2) | SPEC **v2.74** (v2.74-1, v2.74-2) | main's v2.73 is S7-20's; the header line names ARCHITECTURE v119 and TESTING v124 |
| CODEBASE §2.129 | CODEBASE **§2.132** | After S7-20's §2.129, S7-13's §2.130 and S7-14's §2.131; the §1, §2.0 and §3 lines carry both texts, and every S7-16 pointer names §2.132 |

No code conflicted. Checks after the merge: build with `-warnaserror` clean, `dotnet format` clean; unit 1082 and architecture 75 passed; the integration classes of the time zone and the exports (export, saved export, account export, time-zone start, share links, candidates, public address) 128 passed; client lint clean, Vitest 1190 passed, `build:release` built; e2e typecheck and lint clean; `check-invariants`, `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images`, `check-api-notices` green; `reuse lint-file` on the new and renamed files without a finding. E2E again left to CI.
