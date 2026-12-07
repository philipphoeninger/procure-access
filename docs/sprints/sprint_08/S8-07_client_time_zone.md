# S8-07 — Dates in the server's time zone on the client

> **Sprint:** 08 · **Task:** S8-07 (P0, debt first, 0.5 point; GP.f) · **Issues:** none (TECH_DEBT TD-108, from S7-28a P4 / R6)
> **Requirements / invariants:** SPEC R-ENT-07 (the day beside the staleness note), new §8.17; A11Y-01 (no markup change, stays green). No invariant changes status; TEN-04 gains the new endpoint. New versions `ARCHITECTURE_v130.md` (C218; v128 deleted), `TESTING_v137.md` (V507; v135 deleted), SPEC v2.83.
> **Status:** done — pull request open (2026-12-04)
> **Scope:** one shared client formatter for the day of a server date-time, in the 🔧 `App:TimeZone` the API serves at a new public, cacheable `GET /api/v1/settings`; used by S40, the components of S41 (entry row, entry card, report card), S42, S14, S15 and S30. No EF migration, no new package or project, no UI string, no Figma change.
> **Owner decisions:** none for this task. The plan below was not approved before the code (the owner could not be asked in this session); it is written here as the step-2 plan.

## 0. Plan (written before the code)

- **Starting point:** `main` at 2ad38e0a (sprint 08 prepared, #519). S7-16 made 🔧 `App:TimeZone` (`Europe/Berlin`) the zone of every day the API names or checks; the client formats API date-times with `Intl.DateTimeFormat` without a zone, i.e. in the browser's zone: `shared/date/published-day.ts` (S40, entry row, entry card, report card, S42), `saved-lists-page.ts` (S14), `projects-page.ts` (S30), `share-dialog.ts` (S15 „Erstellt am“). Calendar days the API sends as `yyyy-MM-dd` (`testDate`, `expiresOn`) are already zone-free.
- **Server:** the configurator's `GET /configurator/settings` (S5-22) is the configurator's and `no-store`; the directory, the saved lists and the projects need the zone without it. So a new endpoint in the Platform module, which owns `App:TimeZone`: `GET /api/v1/settings` → `{ timeZone }` (IANA name), anonymous, no rate limit, `public, max-age=3600, must-revalidate`.
- **Client:** `ServerTimeZone` (root service, `ready()` / `zone()`, the `ConfiguratorSettings` pattern), `serverTimeZoneGuard` on the routes that show a server date (S14, a saved list with S15, S30, S40, S41, S42), `shared/date/server-day.ts` (`serverDayFormat`, `injectServerDay`) replacing `published-day.ts`.
- **Invariants:** none flipped; TEN-04 tests for the new endpoint (anonymous public, signed in `no-store`, out of the `no-store` sweep).
- **Tests:** .NET unit (IANA name) and integration (answer, cache header, another configured zone, signed in); Vitest: the formatter with the browser in `UTC` and `America/Los_Angeles`, the service and guard, S40's result and the entry card with its staleness note in Los Angeles; the existing component tests get the zone through a provider.
- **EF migration:** none. **Sessions:** one.
- **Figma:** no markup or visual change (the format „14.05.2026“ stays), so no frame comparison; the Figma MCP connection was not used.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | `injectPublishedDay` (S7-28a) formats in the browser's zone; S14, S30 and S15 had their own copies of the same formatter | One formatter, `serverDayFormat(language, timeZone)`, with the zone from the server; the copies go |
| F2 | `TimeZoneInfo.Id` is the configured id; on Windows or with a Windows id it is not an IANA name, which `Intl.DateTimeFormat` refuses | The endpoint answers the IANA name (`TimeZoneInfo.TryConvertWindowsIdToIanaId`) |
| F3 | The platform default makes every `/api/v1` answer `no-store`; the catalog and the directory set their own public header (ARCHITECTURE §9.6) | The handler sets `public, max-age=3600, must-revalidate`; signed in, the cookie handler's `no-cache,no-store` wins (C165). `CacheHeaderTests` leaves the path out of its sweep like the directory search |
| F4 | `app.routes.ts` imports no store or service (CLAUDE §4 client routing) | The guard lives in `core/guards/server-time-zone.guard.ts`, like `authGuard` |
| F5 | Changing `TZ` in a Vitest worker changes the zone of `Date` and of `Intl.DateTimeFormat` without a zone at once (Node) | The browser zone of a unit test is switched with `vi.stubEnv('TZ', …)`; each case first checks that the browser's own day really differs, so the test cannot pass by accident |
| F6 | The evidence form of S34a checks „not after today“ with the browser's day (`todayIsoDate`); the server checks in `App:TimeZone` (S7-16) | Not a date of the server that is *shown*; outside the row's scope (open point 1) |
| F7 | `CLAUDE.md` has 39,917 of 40,000 characters (R9 of the sprint) | The rule „a server date-time only through `injectServerDay`, its route with `serverTimeZoneGuard`“ is recorded in `docs/codebase/client-shell.md` §2.146, not in `CLAUDE.md` (open point 3) |

## 2. Changes

**Server** (`src/ProcureAccess.Modules.Platform/`)

- `Settings/AppSettingsEndpoint.cs` (new): `GET /api/v1/settings`, `AppSettingsResponse(TimeZone)`, `CacheControl`, `IanaNameOf(zone)`; mapped by `PlatformModule.MapPlatformApiEndpoints` next to `/shared/{token}`.

**Client** (`CLIENT/CLIENT.ProcureAccess/src/app/`)

- `core/time/server-time-zone.ts` (new): `ServerTimeZone` — reads the zone once per page load; a failure is not kept, the request is not marked, so the error interceptor shows the system state; `zone()` throws before `ready()`, naming the guard.
- `core/guards/server-time-zone.guard.ts` (new): `serverTimeZoneGuard`.
- `app.routes.ts`: the guard on S14 (after `authGuard`), the saved list (`/kriterienlisten/:id`, where S15 opens), S30 (after `authGuard`), S40, S41, S42.
- `shared/date/server-day.ts` (renamed from `published-day.ts`): `serverDayFormat`, `injectServerDay`. Users: `pa-product-result`, `pa-entry-row`, `pa-entry-card`, `pa-report-card`, `EntryDetailPage` (S42), `SavedListsPage` (S14), `ProjectsPage` (S30), `ShareDialog` (S15 „Erstellt am“; its `yyyy-MM-dd` expiry keeps the zone-free `UTC` format).
- `testing/provide-server-time-zone.ts`, `testing/browser-time-zone.ts` (new, test helpers).

**Tests**

- .NET: `Integration/Platform/AppSettingsEndpointTests` („INV:TEN-04 `Settings_Anonymous_AnswersTheTimeZoneOfAppSettingsCacheableForAnHour`“, `Settings_AnotherConfiguredZone_AnswersThatZone`); `CookieSessionTests` „INV:TEN-04 `PublicRead_SignedIn_…`“ with the new path; `CacheHeaderTests` (`PublicPlatformPaths`); `Unit/Configuration/AppSettingsEndpointTests` (3 cases, one a Windows id).
- Vitest: `shared/date/server-day.spec.ts` (4), `core/time/server-time-zone.spec.ts` (4), one case each in `product-result.spec.ts` and `entry-card.spec.ts`; eleven spec files provide the zone (`provideServerTimeZone()`).

The sprint row asks for „the same day as the server and the export“: the export names its day through the same `App:TimeZone` (`ExportFileWriter`, S7-16, tested there around Berlin's midnight); the formatter test uses moments just after Berlin's midnight in CET and CEST and expects the day `AppTimeZone.DayOf` counts.

**Documents:** `ARCHITECTURE_v130.md` (C218: §7.2, §9.6, §9.7), `TESTING_v137.md` (V507; TEN-04 names the endpoint), SPEC v2.83 (v2.83-1 – 3: §8.17 new, R-ENT-07 acceptance, current versions), `TECHNICAL.md` §3 (the browser reads the zone, cached an hour), `docs/codebase/client-shell.md` §2.146 (and its area line), `directory-client.md` (pointer at §2.141), `README.md` (row 2.146, summary entry, area row), `layout.md`. Unchanged: `CLAUDE.md` (F7), UX copy, Handoff, Figma mapping (no string, no component), `TECH_DEBT_v7.md` (new version at the sprint end; TD-108 is resolved by this PR).

## 3. Self-review (CLAUDE §6.7, §6.8)

Own pass over the diff with the code-review checklist.

| # | Finding | Sorting |
|---|---|---|
| R1 | Security: a new anonymous endpoint without a rate limit; it answers one configured value, no secret, no data of a user, and costs nothing | No finding (like `GET /configurator/settings`) |
| R2 | Privacy: a signed-in request to the endpoint renews the session like every authenticated request and is `no-store` (tested) | No finding |
| R3 | Correctness: a forgotten guard on a new route makes `injectServerDay()` throw in the component — visible at once in development and in its component test, never a wrong day | Kept on purpose (the `ConfiguratorSettings.weightRange()` pattern); the rule is in §2.146 |
| R4 | Correctness: a failed zone read cancels the navigation; the unmarked request shows the offline notice or S80, as S11 does for its settings. A later navigation asks again | No finding |
| R5 | Cache: an anonymous browser may keep an old zone up to an hour after a deployment changes `App:TimeZone` | Won't fix: a deliberate, rare change; written in `TECHNICAL.md` |
| R6 | Performance: one extra small request before the first page that shows a server date, once per page load; later navigations resolve at once; the guards of one route start side by side | No finding |
| R7 | A11y: no markup change; the date text keeps its format, only its day can differ | No finding (A11Y-01 stays covered by the E2E axe runs of the screens in CI) |
| R8 | The evidence form's „today“ uses the browser's day (F6) | Follow-up (open point 1) |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | green |
| `dotnet format --verify-no-changes` | green |
| Unit / Architecture tests | green: 1,180 / 83 |
| Integration tests (Testcontainers) | green: 1,479 (full suite) |
| `npx ng test` (client) | green: 130 files, 1,369 tests |
| `npm run lint`, `npm run build:release` | green |
| `node scripts/check-invariants.mjs` | passed with TESTING v137 |
| `node scripts/check-figma-links.mjs` | green: 21 checked, 5 not built yet, 0 pending |
| `node scripts/check-i18n.mjs`, `check-icons.mjs`, `check-base-images.mjs` | green (no string, icon or image changed) |
| `reuse lint-file` on the new files (Docker image `fsfe/reuse`) | compliant; a full `reuse lint` in a worktree scans build output, so CI runs it on a clean checkout |
| E2E | not run locally: another session uses the local E2E stack at the same time; left to CI. No E2E file changed; the offline spec's „Produkte“ step now also reads the zone, after the API answers again |

**Rebase (2026-12-07):** rebased onto `main` after S8-01 (#520) and S8-02 (#521) merged; both took the next codebase sections (2.144, 2.145), so this task's section is now **2.146**. Conflicts only in `docs/TECHNICAL.md` §3.2 (S8-02's SMTP wording kept, this task's sentence on the browser's zone added) and `docs/codebase/README.md` (rows and summary entry of all three tasks kept). ARCHITECTURE v130, TESTING v137 and SPEC v2.83 stay: no other PR took them.

## 5. Open points

1. **The evidence form's „today“ (S34a):** `todayIsoDate()` (future-date check and the example date) is still the browser's day, while the server checks the evidence date in `App:TimeZone`; near midnight a browser in another zone may refuse a date the server would take, or the reverse (the server's field error then applies). Proposal: a `serverToday()` beside `serverDayFormat` and `serverTimeZoneGuard` on the project routes, in a later touch of S34a.
2. **E2E with another browser zone:** the unit tests prove the day; a Playwright spec with `timezoneId: 'America/Los_Angeles'` on S41 would show it end to end but discriminates only in the hours where the days differ. Proposal: none unless the pilot shows a need.
3. **`CLAUDE.md`:** the rule „a server date-time on the client only through `injectServerDay`, its route with `serverTimeZoneGuard`“ belongs beside the `App:TimeZone` line of §7 once S8-09 makes room (F7).
4. **TD-108** is resolved by this PR; `TECH_DEBT_v8.md` (sprint end) closes it.
