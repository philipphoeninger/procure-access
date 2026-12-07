# S8-04 — The E2E stack in its own `E2E` environment

> **Sprint:** 08 · **Task:** S8-04 (P0, debt, 0.5 point; ROADMAP M6.10d) · **Issues:** #506 (`TECH_DEBT_v7.md` §3.4, §5 „E2E: no `E2E` environment“; S5-14 P5, S7-09 open point 6, S7-24 open point 1)
> **Requirements / invariants:** SEC-06, OPS-01, OPS-04 stay green; SEC-06 gains the case `E2E`. No invariant changes status. New versions `ARCHITECTURE_v134.md` (C222; v132 deleted), `TESTING_v141.md` (V525 – V527; v139 deleted).
> **Status:** done — pull request #532 open (2026-12-07); main merged in after S8-25 (#530) and S8-10a (#533), which took ARCHITECTURE v132/v133 with C220/C221, TESTING v139/v140 up to V524 and codebase §2.148/§2.149, so this task's numbers moved to v134/C222, v141/V525 – V527 and §2.150. **E2E left to CI:** another session used the local E2E stack, so it was not started here; the suite's first run in the new environment is CI stage 6 on all five browser projects (§4).
> **Scope:** exactly the sprint row: the API of the E2E stack runs as `ASPNETCORE_ENVIRONMENT=E2E`; every `IsDevelopment()`-only site checked; a soft-deleted seeded user no longer breaks the next start; the start-up refusal of default public addresses is exercised by the stack. No EF migration, no new package or project, no endpoint, no UI string, no Figma change.
> **Owner decisions:** none for this task. The owner could not be asked in this session, so the step-2 plan (§0) was not approved before the code. **Decision 1** below reads the sprint row against an earlier owner decision and is the one point the owner should confirm.

## 0. Plan (written before the code)

- **Starting point:** `main` at 78af293c (#529, S8-12 merged). `docker-compose.e2e.yml` sets no environment, so the API takes `ASPNETCORE_ENVIRONMENT=Development` from `.env` (locally and in CI, `.env.example`).
- **Compose:** `ASPNETCORE_ENVIRONMENT: E2E` for `api` in `docker-compose.e2e.yml` (an explicit value overrides `.env`); the dev stack (`docker-compose.dev.yml`) stays `Development`.
- **Sites:** check every `IsDevelopment()` and every `IHostEnvironment` read in `API/`, `src/`, `SERVICES/`, `DAL/`, `appsettings.Development.json`, and what `e2e/` uses (table §1).
- **Public addresses (S7-09):** the stack must start through the refusal of the defaults, so it gets real test values: `App__BaseUrl` is set already, `Email__From` gets an address of its own. The refusal itself spares `E2E` today (decision 1).
- **P5:** a seeded user deleted through `DELETE /api/v1/account` moved under `deleted.invalid`; check `SeedUsers.EnsureAsync` and `TestOrganizationSeeder` on a second start with a test in `TestUserSeedGuardTests`.
- **Tests:** unit (`ClientLinksTests`, `EmailSettingsTests`, a compose check in `PublicAddressDefaultsTests`); integration (`DatabaseRebuildGuardTests` SEC-06 case `E2E`, `SwaggerDocumentTests`, `PublicAddressStartupTests`, the P5 case). E2E: CI only (the local stack is in use).
- **Invariants:** none flipped; SEC-06 gains a case. **EF migration:** none. **Sessions:** one.
- **Docs:** TESTING §3.3, §6.3 (new version); ARCHITECTURE §9.7, §10.2 (new version); `TECHNICAL.md` §2.4, §3.1; `.env.example`; `docs/codebase/` (quality.md §2.150, README, layout.md, commands.md); the comments that say the stack runs as `Development`.

## 1. Starting point

**Every site that reads the environment, and what `E2E` needs:**

| # | Site | Before (stack in `Development`) | In `E2E` | Needed by the E2E specs? | Decision |
|---|---|---|---|---|---|
| E1 | `DatabaseRebuildExtensions` (`IsDevelopment()`, SEC-06) | `RebuildDatabase` of `appsettings.Development.json` deleted every user and organisation at each start and created the sample user from `SAMPLE_USER_PASSWORD` | does not run | No: the database is tmpfs, so every stack starts empty anyway; no spec signs in as `sample.user@example.org`; the legacy context has no sample data any more (S6-10) | Stays `Development` only (SEC-06). New SEC-06 case `E2E` |
| E2 | `SwaggerExtensions.ConfigureSwaggerExplorer` (`IsDevelopment()`, O-S3-2) | `/swagger` served | 404 | No spec, script or CI step reads `/swagger` (`check-client-proxy.mjs` reads an `/api/` answer and the health route) | Stays `Development` only; `SwaggerDocumentTests` gains `E2E` |
| E3 | `appsettings.Development.json` | `RebuildDatabase: true`, the test release path `../../tests/…/Releases`, `AppName: API.ProcureAccess_Dev` | not loaded | No: the override sets `Catalog__TestRelease__Path` and `__Version` itself; `AppName` only labels the log rows (`API.ProcureAccess` now); no logging level is set there | Nothing to add; no `appsettings.E2E.json` |
| E4 | Test catalog release (`TestCatalogSeedExtensions`), test directory (`TestDirectorySeedExtensions`), E2E users and organisation (`TestUserSeedExtensions`) | allowed | allowed (`Development` or `E2E`) | Yes | Unchanged |
| E5 | Test clock (`TestClockExtensions.IsTestClockAllowed`) | allowed | allowed | Yes (J5) | Unchanged |
| E6 | Session and antiforgery cookies without `Secure` on plain HTTP (`SessionCookiePolicy`) | allowed | allowed | Yes (`http://localhost:4200`) | Unchanged |
| E7 | Unencrypted key ring (`KeyRingCertificates.MayStoreKeysUnencrypted`) | allowed | allowed | Yes (the stack has no certificate) | Unchanged |
| E8 | SMTP without TLS or credentials (`EmailSettings.MaySendWithoutTlsOrCredentials`) | allowed | allowed | Yes (Mailpit) | Unchanged |
| E9 | Refusal of the default `App:BaseUrl` (`ClientLinks.EnsureDeploymentAddress`) and `Email:From` (`EmailSettings.From`), S7-09 | spared (`Development` and `E2E`) | spared | The stack sets `App__BaseUrl: http://localhost:4200`; `Email__From` came from the base compose file's default `noreply@procureaccess.tech` | **Decision 1:** refused in `E2E` too; the stack sets its own sender |
| E10 | Relaxed rate limits, Mailpit, test-release mount | set by the override, no environment check | same | Yes | Unchanged |
| E11 | Host defaults of `WebApplication` in `Development` (developer exception page, scope validation on build, user secrets) | on | off | No: Platform's middleware turns every error into Problem Details first; the integration host (`Testing`) never had scope validation either; the image has no user secrets | Nothing to do |

No other site reads the environment: `grep` for `IsDevelopment`, `IsEnvironment`, `IHostEnvironment` and `EnvironmentName` in `API/`, `src/`, `SERVICES/`, `DAL/` finds only the rows above; `e2e/` names neither `Development`, Swagger nor the sample user. `scripts/rehearse-restore.mjs` runs its own throwaway stack as `Development` and is not touched.

**Findings:**

| # | Finding | Consequence |
|---|---|---|
| F1 | **The refusal of the default public addresses spares `E2E`** (S7-09: `KeyRingCertificates.MayStoreKeysUnencrypted` and the `lenient` flag of `EmailSettings`; recorded as „outside `Development` and `E2E`“ under O-S7-5; unit tests `…InDevelopmentOrE2E_Starts`). Switching the stack to `E2E` alone would therefore **not** exercise the refusal, which the sprint row, the brief, TECH_DEBT v7 (#506 row) and S7-09 open point 6 all expect | Decision 1 |
| F2 | **P5 is half real.** A seeded user deleted through `DELETE /api/v1/account` (the only soft-delete path) moved to `deleted-…@deleted.invalid` and a new user name, so `FindByEmailAsync` does not find it and `EnsureAsync` creates the user again without `DuplicateUserName`. But the deletion also removed the member's memberships, and `TestOrganizationSeeder` kept an organisation whose Owner was unchanged — so after a deleted Editor or Reader the E2E organisation had **no** Editor or Reader any more. The new test fails on exactly that without the fix (§4) | `TestOrganizationSeeder` compares the members too |
| F3 | Deleting the seeded Owner is refused while the organisation has other members (409 `sole-owner`, TEN-11), so the Owner case cannot arise through the API | No case of its own |
| F4 | The E2E database is tmpfs: P5 matters only when the API restarts within one stack lifetime (`restart: on-failure`) | Documented in `TECHNICAL.md` §2.4 |

**Decision 1 — the refusal in `E2E` (taken here, to confirm).** The sprint row asks that „the start-up refusal of default public addresses is exercised“, and the brief says „the stack now exercises the start-up refusal … give it real test values“. The S7-09 protocol records O-S7-5 as „refuses the `appsettings.json` default outside `Development` and `E2E`“, while the sprint-07 row of S7-09 and the proposal of O-S7-5 said „outside Development“ / „defaults in Development only“, and `.env.example` already said „Outside Development the API does NOT start …“. The newer owner texts (the sprint-08 row and the brief) are read as the decision for this task:

- **(a) — built:** the refusal spares `Development` only (`ClientLinks.EnsureDeploymentAddress`, `EmailSettings.From`); the E2E stack sets `Email__From: e2e-noreply@example.invalid` next to its `App__BaseUrl`, so it starts through the refusal like a deployment, and a unit test ties the compose file to both checks. The SMTP leniency (no TLS, no credentials) stays for `E2E`: Mailpit needs it.
- **(b) — the way back:** keep `E2E` spared as S7-09 built it; the stack would still set its own sender, but would not exercise the refusal (the integration tests do). That is the two conditions back to `MayStoreKeysUnencrypted` / `lenient` and four test rows back — a few lines.

Recommendation: (a), because it is what the row asks for, it removes a configuration no other environment uses, and it costs the stack one line.

**Real test values.** `App__BaseUrl: http://localhost:4200` (already there: the links in the Mailpit mails must open the stack's client). `Email__From: e2e-noreply@example.invalid` — reserved (RFC 2606), like the E2E users' addresses. `Email__DisplayName`, `Export__ToolUrl` and `ProblemTypes__BaseUri` keep their defaults: they are not refused (O-S7-5), the problem types are „the same in every environment“ (`.env.example`), and the specs compare problem types by their name.

## 2. Changes

| File | Change |
|---|---|
| `docker-compose.e2e.yml` | `ASPNETCORE_ENVIRONMENT: E2E` and `Email__From: e2e-noreply@example.invalid` for `api`; the header lists what `E2E` means; the note „Not yet here: an E2E environment of its own … Until then the API runs as Development“ goes |
| `src/…IdentityAccess/Auth/ClientLinks.cs` | The default `App:BaseUrl` is refused outside `Development` (was: outside `Development` and `E2E`); message and doc comment |
| `src/…Platform/Email/EmailSettings.cs` | The default `Email:From` is refused outside `Development`; the TLS and credential rules keep `E2E` lenient; doc comments |
| `src/…IdentityAccess/Organizations/TestOrganizationSeeder.cs` | An existing E2E organisation is kept only when its Owner **and its memberships** (user and role) equal the seeded ones; otherwise it is replaced as before (F2) |
| `tests/…Architecture/Tenancy/IgnoreQueryFiltersAllowListTests.cs` | `TestOrganizationSeeder.cs`: 2 reads past the filter (the memberships), with the reason |
| `API/…/Extensions/TestUserSeedExtensions.cs`, `TestCatalogSeedExtensions.cs`, `src/…/KeyRingCertificates.cs`, `src/…/EmailSettings.cs` | Comments: the E2E stack runs in `E2E`; a deleted seeded user is created again |
| `tests/…Unit/IdentityAccess/ClientLinksTests.cs`, `…Unit/Email/EmailSettingsTests.cs` | `E2E` joins the refusing theories; the controls are `Development` only |
| `tests/…Unit/Operations/PublicAddressDefaultsTests.cs` | `E2EStack_RunsInE2EWithPublicAddressesOfItsOwn`: the override sets `E2E`, its two addresses are not the defaults, and both start-up checks pass with them in `E2E` |
| `tests/…Integration/Operations/TestUserSeedGuardTests.cs` | P5 case: in `E2E` the seeded Editor signs in for real and deletes the account; the next start creates it again and the organisation names the new account with its role. A `NewHost` helper; the comment of the Development rebuild case |
| `tests/…Integration/Operations/DatabaseRebuildGuardTests.cs` | INV:SEC-06 theory: case `E2E` |
| `tests/…Integration/Operations/SwaggerDocumentTests.cs`, `PublicAddressStartupTests.cs` | Case `E2E` (404; the host stops with either default) |
| `docker-compose.yml`, `.env.example` | Comments: the refusal outside `Development`; the E2E stack ignores the environment of `.env` |
| `docs/ARCHITECTURE_v134.md` (v132 deleted) | C222; §9.7 (the v108 sentence), §10.2 (`E2E` as an environment) |
| `docs/TESTING_v141.md` (v139 deleted) | V525 – V527; §3.3 state note, §6.3 |
| `docs/TECHNICAL.md` | §2.4 the E2E stack's environment and a restart within one stack; §3.1 the two rows and the paragraph on the public address |
| `docs/codebase/quality.md` §2.150, `README.md` (row, summary, area list), `layout.md`, `commands.md` | The task's section and pointers |

**Deviations from the plan:** (1) F2 turned the P5 check into a fix of `TestOrganizationSeeder`: the issue expected the seeder to „replace the organisation of the old Owner“, but the deleted member is never the Owner (F3), so the organisation was kept without the member. (2) The compose check is a unit test in `PublicAddressDefaultsTests` instead of a CI step: it reads the same file and runs the real checks without starting a stack.

## 3. Self-review (CLAUDE §6.7, §6.8)

| # | Finding | Sorting |
|---|---|---|
| R1 | **The refusal spared `E2E`** (F1) | **Fixed** per decision 1 (a); the owner confirms or takes (b) |
| R2 | **The E2E organisation lost a deleted and re-created member** (F2) | **Fixed:** members compared; the new test fails without it |
| R3 | The new membership read is a second `IgnoreQueryFilters()` in the seeder | **As designed:** outside a request the filter shows nothing (TEN-02); allow-list count 2 with the reason; `Development`/`E2E` only, as the first read |
| R4 | A seeded member whose role a test changed (not deleted) is now restored on the next start, where before it was kept | **Won't fix — wanted:** tests must not change the shared organisation (S5-16 7a); restoring it is the seeder's job |
| R5 | Replacing the organisation drops its invitations, and other modules' rows keep its id | **Won't fix:** the same as the existing Owner-change path (S5-16b); the id stays the same, so rows of other modules stay attached; only within one stack lifetime |
| R6 | The E2E stack no longer validates DI scopes on build (a `Development` default) | **Won't fix:** the integration host (`Testing`) never did either; the build-time check belongs in a test, not in the E2E environment (open point 3) |
| R7 | A soft-deleted user that kept its address (a manual change in the database, no code path does it) would still make `EnsureAsync` fail with `DuplicateUserName` | **Won't fix:** the only deletion path renames the account (S5-28a); the failure is loud (the start stops with the error code); no mechanism for a case no code produces (CLAUDE §6.8) |
| R8 | The SEC-06 test of `E2E` uses the integration host's own addresses, not the compose file's | **As designed:** the compose values are checked by the unit test of V526 |

Checked without a finding: no message of a refused start quotes a value; the dev stack still renders `ASPNETCORE_ENVIRONMENT: Development`, the E2E stack `E2E` with `Email__From: e2e-noreply@example.invalid` (`docker compose config` with `.env.example` and a placeholder password); the E2E specs and `check-client-proxy.mjs` read no Swagger, no sample user and no sender; the `watch` service's `EMAIL_FROM` is unaffected (profile `backup`, not in the E2E stack); no secret and no real address added.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | green, 0 warnings |
| `dotnet format ProcureAccess.sln --verify-no-changes` | green |
| Unit tests (`ProcureAccess.Tests.Unit`) | 1199 passed |
| Architecture tests | 83 passed |
| Integration tests, the touched classes (`TestUserSeedGuardTests`, `DatabaseRebuildGuardTests`, `SwaggerDocumentTests`, `PublicAddressStartupTests`, `TestClockGuardTests`, `TestCatalogSeedGuardTests`, `TestDirectorySeedTests`) | 62 passed |
| Integration tests, whole project | 1518 passed, 0 failed |
| Mutation check of the P5 test | with the old condition (Owner only) in `TestOrganizationSeeder` the new test fails („should be“ on the memberships); restored, it passes |
| `docker compose config` of the E2E and the dev stack | E2E: `ASPNETCORE_ENVIRONMENT: E2E`, `App__BaseUrl: http://localhost:4200`, `Email__From: e2e-noreply@example.invalid`; dev: `Development` |
| `node scripts/check-invariants.mjs` (TESTING v141) | passed |
| `node scripts/check-i18n.mjs`, `check-figma-links.mjs` | green (no UI change) |
| `reuse lint-file` on the new and changed files (fsfe/reuse image) | compliant |
| **E2E** | **not run locally:** another session held the local E2E stack (owner's rule for this run; TD-74). First run of the suite with the API in `E2E`: CI stage 6 on this pull request, all five browser projects |

## 5. Open points

1. **Owner: confirm decision 1** (the default public addresses refused in `E2E`), or choose (b). Either way the E2E stack sets its own sender.
2. **CI is the proof of the stack.** If stage 6 shows a spec that needed `Development` (none was found, §1), the fix belongs in this pull request before the merge.
3. **Scope validation on build** (R6): neither the integration host nor the E2E stack validates DI scopes now; a unit test that builds the service provider with `ValidateScopes` and `ValidateOnBuild` would cover what only `dotnet run` in `Development` checks today. Proposal for a follow-up issue, not part of this row.
4. **`TECH_DEBT`:** the #506 row (§3.4) and the §5 row („E2E: no `E2E` environment“) close with this pull request; the next `TECH_DEBT` version (end of sprint, process step 14) records it. The table „A new environment name — check `SessionCookiePolicy`, `TestClockGuardTests` and the start-up refusals of S7-09“ stays valid.
