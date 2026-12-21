# S9-08 — Seeded platform roles and the administrator journey of S81 in E2E

> **Sprint:** 09 · **Task:** S9-08 (0.5 points) · **Issues:** #577 (TECH_DEBT_v8 §6; protocol S8-23 open point P1, S8-22b open point P3)
> **Requirements / invariants:** R-ADM-02, R-CTR-04; TEN-06 and A11Y-02 stay `active` and gain cases (A11Y-01, A11Y-08 with the axe runs); SEC-06 untouched and green; TESTING v171 (V682 – V685)
> **Status:** done by Claude Code (2026-12-21), plan approved by the owner with the decisions below. Pull request open, not merged.
> **Scope:** exactly the row of S9-08: the E2E seeder of IdentityAccess with its tests, two E2E helpers and one E2E spec. No EF migration, no new dependency or project, no UI string, no client or screen change.
> **Owner decisions (2026-12-21, in the plan):** **O-S9-5** — yes, both: a seeded `PlatformAdmin` and a seeded `Moderator`, in the environment `E2E` only. **S9-08 2** — the administration log stays with the integration tests (no screen or endpoint shows it); one new integration case checks the row of a seeded admin's decision. **S9-08 3** — the merge check writes a report on the target, checks the redirect of the duplicate's S41 and S51 addresses and withdraws the report at the end.

## 1. Starting point

`main` at 94af7bdc (S9-02 merged). **Another session held the local E2E stack during this task: no E2E run here, the new spec runs first in CI** (owner's instruction).

| # | Finding | Consequence |
|---|---|---|
| F1 | `TestUserSeedExtensions` (host) decides whether `IdentityAccessModule.SeedTestUsersAsync` → `SeedUsers.EnsureAsync` runs: in `Development` and `E2E`, when `TestUsers:Password` is set. Only `docker-compose.e2e.yml` (`E2E`) and `docker-compose.rehearsal.yml` (`Development`, own password) set it | The role users need a guard of their own: `E2E` only, so the rehearsal's `Development` gets none |
| F2 | `PlatformAdmin`, `CatalogEditor`, `Moderator` are rows of `identity."Roles"` from the migration `AdoptIdentityTables`; the `roles` command grants them with `UserManager.AddToRoleAsync` | No migration; the seeder grants the same way |
| F3 | SPEC SD29: a PlatformAdmin does not moderate without the role `Moderator` | Two accounts, not one with both roles |
| F4 | `TestUserSeedGuardTests` asserted zero role rows in `Development` and `E2E`, and the active users of the deleted-account case equal to `Users` | Both adapted |
| F5 | No screen or endpoint reads `directory."AdministrationLog"` (TECHNICAL §5.3) — the task's „the log“ cannot be seen in a browser | Asked: decision S9-08 2 |
| F6 | S41 of a duplicate redirects only when its target has a visible entry (the product page exists only then, §8.15); S51 reads the identity, which needs none. A product accepted from a request has no entry | Asked: decision S9-08 3 |
| F7 | No E2E spec sends a real product request (S52 is checked only empty in `reflow/contribution.spec.ts`); S81 lists the 50 oldest open requests | The journey's requests are in the list on a fresh stack; the limit is noted (P2) |
| F8 | The identity matches of the merge search (`pg_trgm`, at most 10) list similar products of the other browser projects too | The journey moves to its own option by name with the arrow keys |

## 2. Changes

| File | Change |
|---|---|
| `API/API.ProcureAccess/Extensions/TestUserSeedExtensions.cs` | `PlatformAdminEmail` (`e2e-platform-admin@example.invalid`), `ModeratorEmail` (`e2e-moderator@example.invalid`), `PlatformRoleUsers` with their roles; `IsPlatformRoleUserSeedAllowed` (`E2E` only); `SeedTestUsersIfAllowedAsync` seeds them after the other E2E users when it is true |
| `src/ProcureAccess.Modules.IdentityAccess/IdentityAccessModule.cs` | `SeedTestPlatformRoleUsersAsync(services, users, password)` |
| `src/ProcureAccess.Modules.IdentityAccess/Accounts/SeedUsers.cs` | `EnsureWithRolesAsync`: refuses a name outside `PlatformRoles.All`, `EnsureAsync` (confirmed), then `AddToRoleAsync` where `IsInRoleAsync` is false — a role revoked by hand is back at the next start; error codes only in the exception |
| `tests/ProcureAccess.Tests.Integration/Operations/TestUserSeedGuardTests.cs` | New: `Startup_TestUsersConfiguredInDevelopment_CreatesNoPlatformRoleUserAndGrantsNoRole`, `Startup_TestUsersConfiguredInE2E_CreatesThePlatformAdminAndTheModeratorWithTheirRoleOnly`, `Startup_PlatformRoleUsersSeededInE2E_OnlyThePlatformAdminReadsTheProductRequests` (all `INV:TEN-06`), `Startup_SeededRoleRevokedInE2E_NextStartGrantsItAgain`, `Startup_PlatformRoleUsersSeededInE2E_TheSeededAdminsDecisionIsLoggedUnderItsAccount` (decision 2). Adapted: the Development/E2E control (renamed `…_CreatesThemWithThatPassword`, no zero-roles assertion), the deleted-account case (the role users are active too) |
| `e2e/support/users.ts` | `PLATFORM_ADMIN`, `MODERATOR` — shared, never changed |
| `e2e/support/accounts.ts` | `requestProductThroughApi(page, name, vendor)` |
| `e2e/admin/s81-journey.spec.ts` (new) | The journey, keyboard only, all five browser projects (`INV:TEN-06`, `INV:A11Y-02`, `INV:A11Y-01`, `INV:A11Y-08`): S52 (A) and two requests through the API by a registered requester; the seeded admin accepts A (Mailpit: subject, text, link to `/produkte/{A}/erfahrungsbericht`), rejects B with a reason (subject, product, reason), accepts C; the requester writes a report on A from the link (S51 → S41); the admin merges C into A; `/produkte/{C}` shows A with the report, `/produkte/{C}/erfahrungsbericht` A's S51, both with A's address; the report withdrawn on S53. Axe on S81, „Ablehnen“ and the merge confirmation in both appearances |
| `docker-compose.e2e.yml` | Comment of `TestUsers__Password` names the role users (no new variable) |
| `docs/TESTING_v171.md` (new; `TESTING_v169.md` deleted) | V682 – V685; §4 TEN-06, A11Y-02; §6.3 „Platform roles“; V666's deferral ends (V683) |
| `docs/TECHNICAL.md` | §5.2: the seeded role users exist on the E2E stack only; what to do if a deployment lists one |
| `docs/codebase/quality.md` §2.185 (§2.184 went to S9-03, merged first), `README.md` §3 and the area row, `summary.md`, `layout.md` (`e2e/admin/`) | The state as built |

## 3. Self-review

Checklist of CLAUDE §6.7 (`/engineering:code-review` on the diff):

- **Security, privacy:** an account with a platform role and a password from the repository exists only where the environment is `E2E`; the check sits inside the existing `Development`/`E2E` gate and is its own (`IsPlatformRoleUserSeedAllowed`), tested against `Development` with a mutation (the guard widened to `Development` → the new test fails). Staging and Production seed nothing as before (existing theory). No address or id in a log line; the grant's exception carries error codes only. The journey uses reserved addresses (`example.invalid`) and invented products.
- **Correctness:** idempotent — an existing account keeps password, stamp and id (the idempotence case covers the new users), a revoked role comes back, a deleted account is created again by `EnsureAsync` and gets its role. The seeded admin reaches `/api/v1/admin` with a real sign-in; the Moderator gets 403.
- **N+1, performance:** two accounts at start-up, one role check each.
- **Edge cases (E2E):** five browser projects share the admin and the request list — the test decides only its own cards (by the product in the H2), chooses its own match by name, never by a position or a count; mails are counted per requester address of the test. The duplicate's S41 redirect needs an entry on the target (decision 3), withdrawn at the end like J2 and J3.
- **Accessibility:** every control is reached by Tab or arrow keys; dialogs are waited for their first focus before the first key (S6-01); axe on the three S81 states in both appearances.

Findings, sorted (CLAUDE §6.8):

| # | Finding | Sorting |
|---|---|---|
| R1 | `Startup_TestUsersConfiguredInDevelopment_…` read the users twice | **Fixed** (style) |
| R2 | An API deployed with `ASPNETCORE_ENVIRONMENT=E2E` and `TestUsers__Password` would get an admin with a known password | **Won't fix:** the environment `E2E` already carries the test clock, the unencrypted key ring and the seeded users under the same gate (S8-04); a deployment never uses it. TECHNICAL §5.2 tells the operator what to do if the addresses show up |
| R3 | The journey counts the requester's mails absolutely (confirmation = 1, then 2 – 4), as `invitationLinkOf` does | **Follow-up only if it breaks** (P3) |

## 4. Checks

| Check | Result |
|---|---|
| E2E (all five browser projects) | **Not run locally** — another session held the local E2E stack (owner's instruction). **CI run 50803491941:** the journey failed on all five projects at one line — after the full `page.goto` of S51 it expected the H1 focused, but only a route change moves the focus there (a full load leaves it on the document); everything before it (seeder, S52, accept with its e-mail, reject with its e-mail, the second accept) had passed, the other 218 tests green. Assertion removed (64533bd4). **CI run 50808952485: every stage green, the journey on all five browser projects** |
| `npx playwright test admin/s81-journey.spec.ts --list` | 5 tests (one per browser project) |
| `npm run typecheck`, `npm run lint` (e2e, scripts) | green |
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `TestUserSeedGuardTests` | 16 passed; the `Development` case fails against a guard widened to `Development` (mutation, reverted) |
| `dotnet test` Unit, Architecture | 1 355 and 86 passed |
| `dotnet test` Integration (whole suite) | see 4.1 |
| `dotnet format ProcureAccess.sln --verify-no-changes` | green |
| `check-invariants.mjs`, `check-figma-links.mjs`, `check-i18n.mjs` | green |
| `reuse lint-file` on the new files (Docker) | green |
| Figma | no screen or component changed; nothing to compare |
| CI on the pull request | see the pull request; every required stage must be green before it is ready |

### 4.1 Integration suite

`dotnet test --project tests/ProcureAccess.Tests.Integration`: **1 947 passed**, 0 failed (8 min). After the fix of R1, `TestUserSeedGuardTests` again: 16 passed.

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | The journey ran only in CI (the local stack was held); its first run found a wrong assertion of the test (4.) | Fixed; green on all five projects since 64533bd4 |
| P2 | S81 lists the 50 oldest open requests. A failed run leaves up to three open requests; a long-lived local stack that collects more than about 50 pushes the journey's own out of the list | Nothing for CI (a fresh stack per run). Locally `npm run stack:down` empties it; stated in §2.185 |
| P3 | Mail counts per requester are absolute (R3) | Only if registration ever sends a second mail: a helper that counts the mails before a step |
| P4 | Issue #577 point 3: `reflow/admin.spec.ts` could sign in the real admin instead of routing the probe | Not taken: the routed list stays, a shared stack has no stable requests; the real role is now covered by the journey |
| P5 | `MODERATOR` has no user yet in `e2e/` | S9-15 and S9-17 use it without a seeder change (O-S9-5) |
| P6 | The headers of ARCHITECTURE, SPEC, the Handoff, the Figma mapping and ROADMAP may name `TESTING_v169.md`, deleted here as the third-newest | Each document's next version, as usual; git history has the file |
| P7 | TECH_DEBT (next version, sprint close-out): #577 done | TECH_DEBT_v9 |
