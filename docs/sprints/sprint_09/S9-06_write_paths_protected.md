# S9-06 — The public write paths protected

> **Sprint:** 09 · **Task:** S9-06 (1.5 points) · **Issues:** #526, #543 (TECH_DEBT_v8 §3.2 #526, #543, TD-122; §6 O-34, O-36, O-39; protocols S8-12 P1, S8-05 R2 and R6, S8-13 P6 and R5, S8-17 R7)
> **Requirements / invariants:** R-CTR-01, R-AUTH-07, R-CTR-03, R-VEN-03, R-VEN-04; **SEC-07** stays `active` and gains the write of a changed session; **API-05** gains the policy of the profile creation; SEC-01 – SEC-03 and the other session cases untouched and green; TESTING v174 (V700 – V704), ARCHITECTURE v153 (C241), SPEC v3.4, UX copy v69 (U271 – U273)
> **Status:** done by Claude Code (2026-12-22), plan approved by the owner with the decisions below. Pull request #622, merged by the owner on 2026-12-22.
> **Scope:** exactly the row of S9-06: a rate limit on creating contributor profiles; the refusal of a write that names another session than its cookie's, on the server and in the client; limits on the assessments and test evidences of one body in Flows D and E, on the server and in S55. **No EF migration**, no new dependency or project, one new UI string.
> **Owner decisions (2026-12-22, in the plan):** **O-S9-4** — as proposed, all three: O-36 (a) 5 profiles per day per user 🔧; O-34 (a) the marker request header and 409 `session-changed`; O-39 at most the number of criteria of the release. **S9-06 2** — when the same account signed in again in another tab: a new key and no replay (`shell.session.changed` „Sie haben sich in einem anderen Tab neu angemeldet. Die Aktion wurde nicht ausgeführt. Bitte versuchen Sie es erneut.“). **S9-06 3** — test evidences of a vendor publication: 20 🔧, served to the client, the button „Weiteren Prüfnachweis hinzufügen“ hidden at the limit, no new text.

## 0. Plan (given before the code) and deviations

The plan: (1) a per-user policy on `POST /api/v1/contributor-profiles`, shown by S50 as `errors.rateLimit`; (2) the client sends `X-Session-Marker`, a middleware directly after authentication refuses a signed-in, state-changing request of another session with 409 `session-changed`, the client ends the page for another user and never replays; (3) count limits in Flows D and E. One session, no migration.

| # | Deviation | Why |
|---|---|---|
| D1 | **The sign-out is not refused.** The plan said a stale tab's sign-out is refused too | Found in the self-review (R1): the client forgets its session whatever the answer of the sign-out (R-AUTH-08, `withIdentity.signOut`). A refused sign-out would leave the browser signed in behind a page that shows „Anmelden“ — on a shared computer worse than what the task fixes. `POST /auth/logout` carries `EndsAnySessionMetadata` and always ends the browser's session |
| D2 | Flow D's limit needed a member on a Catalog contract (`CatalogReportCriteria.ReleaseCriterionCount`) | The decision says „the number of criteria of the release“; Flow D only knew the criteria offered for its app types. No module dependency changes |
| D3 | A read endpoint `GET /api/v1/directory/vendor-publications/settings` | Decision S9-06 3: the limit of evidences is served, not copied into the client (CLAUDE §3 „better, the API serves the value“) |

## 1. Starting point

`main` at e349121e (S9-04 merged). The task had the local E2E stack in its wave. Before the push `main` had gained S9-05 (021ac42b), which took ARCHITECTURE v151, UX copy v68 and §2.187: merged, and this task's versions renumbered. Then `main` gained S9-12 (5ccb3de8), which took ARCHITECTURE v152, TESTING v173, SPEC v3.3 and §2.188: merged again. This task now holds ARCHITECTURE v153 (C241), TESTING v174 (V700 – V704), SPEC v3.4, UX copy v69 (U271 – U273) and §2.189.

| # | Finding | Consequence |
|---|---|---|
| F1 | The prompt's line for O-S9-4 was a placeholder and SPRINT_09 said „decision open“ | Asked with the plan; taken on 2026-12-22 |
| F2 | `POST /api/v1/contributor-profiles` had no rate limit; S50's form had no case for a 429 | The policy `ContributorProfileCreation`; the form shows `errors.rateLimit` as S20 does |
| F3 | The server wrote `X-Session-Marker` on answers (S8-05); the client never sent it and nothing compared it. All tabs share the cookie and the antiforgery cookie, so neither stops the write of a stale tab | The request header and `SessionMarkerMiddleware` |
| F4 | UX copy v67 had no key for `session-changed`, and the notice of #487 („… mit einem anderen Konto angemeldet …“) is wrong when the same account signed in again | Asked: decision S9-06 2, UX copy v69 U271 |
| F5 | O-39 names only assessments. Evidences of the kinds „other“ and „own“ in Flow E are bounded by nothing but the request size, and S55 step 2 adds cards without end | Asked: decision S9-06 3 |
| F6 | There are 50 state-changing `/api/v1` endpoints in five modules and no legacy write controller | One middleware instead of a list (§2.1) |
| F7 | The error interceptor shows the general text for an unmapped problem type | It shows nothing for `session-changed`; the session watch decides after the probe |

## 2. Changes

### 2.1 The write paths the check covers (asked by the task)

Every state-changing request passes `SessionMarkerMiddleware`, so the list is what exists today, not something the code keeps:

| Module | Endpoints |
|---|---|
| IdentityAccess | `POST /auth/session/extend`; `PUT /account/preferences`; `DELETE /account`; `POST /auth/confirm-email/resend`; `POST /organizations`, `PATCH` and `DELETE …/members/{userId}`; `POST` and `DELETE …/invitations`, `POST /invitations/accept`; `POST /contributor-profiles`. Without a session these answer by their own rule: `POST /auth/login`, `/auth/register`, `/auth/confirm-email`, `/auth/password-reset`, `…/complete`, `/invitations/view` — compared only when the request is signed in and names another session. **Exempt:** `POST /auth/logout` (D1) |
| Configurator | `POST /configurations`, `PATCH …/criteria/{id}`, `PUT …/selection`, `DELETE`, `POST …/copies`; share links `POST` and `DELETE`; `POST /configurator/criteria-list-shown` |
| Export | `POST /exports` (anonymous export, when signed in), `POST /configurations/{id}/exports` |
| Workspace | projects `POST`, `PATCH`, `PUT …/criteria-configuration`; candidates `POST`, `PATCH`, `PUT …/test-status`, `DELETE`; test evidences `POST`, `PUT`, `DELETE`; `PUT …/assessments/{id}`; `POST …/publication` |
| Directory | `POST /directory/products/{id}/contributions`; `POST /directory/product-identity-requests`; vendor publications `POST`, `PUT` and both previews; `DELETE /directory/entries/{id}`; administration: merge, accept, reject |

### 2.2 Files

| File | Change |
|---|---|
| `src/…/IdentityAccess/Session/SessionMarkerMiddleware.cs` (new) | 409 `session-changed` for a signed-in, state-changing request whose `X-Session-Marker` differs from the ticket's `pa:marker`; `EndsAnySessionMetadata` |
| `src/…/IdentityAccess/IdentityAccessModule.cs`, `API/…/Extensions/IdentityExtensions.cs` | `UseIdentityAccessSessionMarker`, directly after `UseAuthentication` |
| `src/…/IdentityAccess/Auth/AuthEndpoints.cs` | The sign-out carries `EndsAnySessionMetadata` |
| `src/…/Platform.Contracts/Errors/ProblemTypes.cs` | `SessionChanged` |
| `src/…/Platform.Contracts/RateLimiting/RateLimitPolicies.cs`, `src/…/Platform/RateLimiting/RateLimitingRegistration.cs`, `appsettings.json`, `docker-compose.e2e.yml`, `tests/…/ProcureAccessApiFactory.cs` | The per-user policy `ContributorProfileCreation`, 5 per day 🔧, relaxed for tests |
| `src/…/IdentityAccess/Contributors/ContributorProfileEndpoints.cs` | The policy on the `POST` |
| `src/…/Catalog.Contracts/ICatalogReportCriteria.cs`, `src/…/Catalog/Criteria/CatalogReportCriteriaReader.cs` | `ReleaseCriterionCount` |
| `src/…/Directory/Contribution/AssessmentLimit.cs` (new), `ContributionService.cs` | Flow D: more assessments than the release has criteria → one error at `assessments` |
| `src/…/Directory/VendorPublications/VendorPublicationSettings.cs` (new), `VendorPublicationInput.cs`, `VendorPublicationService.cs`, `VendorPublicationEndpoints.cs`, `VendorPublicationContracts.cs`, `DirectoryModule.cs` | Flow E: the 🔧 limit of evidences in the reader, the limit of assessments with the catalog's answer (publication, republication, both previews), `GET …/vendor-publications/settings` |
| `CLIENT/…/core/session/session-marker.ts`, `core/interceptors/auth.interceptor.ts`, `error.interceptor.ts`, `core/errors/problem-details.ts`, `core/session/other-session-watch.service.ts` | The marker on every request to the API; a refused write is counted, never repeated, not shown by the error interceptor; the watch ends the page or shows `shell.session.changed` |
| `CLIENT/…/features/identity/components/profile-form/profile-form.ts`, `services/api/contributor-profile-api.service.ts` | S50 shows `errors.rateLimit` |
| `CLIENT/…/features/directory/…` (`models/vendor-publication.ts`, `services/api/directory-api.service.ts`, `pages/vendor-publication/vendor-publication-load.ts`, `vendor-draft.ts`, `vendor-publication.ts`, `steps/vendor-test-step.ts|html`) | S55 reads the limit and offers no further evidence at it |
| `CLIENT/…/public/i18n/de.json` | `shell.session.changed` (by `check-i18n.mjs --write`) |
| Tests | `IdentityAccess/SessionMarkerTests.cs` (new, 11 cases), `Api/RateLimitTests.cs`, `PublishedDirectory/VendorPublicationTests.cs`, `ContributionEndpointTests.cs`, unit `VendorPublicationBodyReaderTests.cs`; client specs of the two interceptors, the marker, the watch, the profile form and S55; `e2e/journeys/j5-session.spec.ts` (two two-tab cases) |
| Documents | `docs/ux_copy_procureaccess_v69.md` (new; v67 deleted), `docs/ARCHITECTURE_v153.md` (new; v151 deleted), `docs/TESTING_v174.md` (new; v172 deleted), `docs/SPEC_v3.md` v3.4, `docs/TECHNICAL.md` (the setting), `docs/codebase/session.md` §2.189 with `README.md`, `summary.md`, `layout.md`, the Handoff's header, `SPRINT_09.md`, `TASK_PROMPTS.md` |

`CLAUDE.md` is unchanged: the rules it would need (a middleware after the session check, no second exemption) are in `docs/codebase/session.md` §2.189, and the file has no room (S9-23 owns it).

## 3. Self-review

Checklist of CLAUDE §6.7 on the diff of `src/`, `API/`, `CLIENT/`, `tests/` and `e2e/`.

| # | Finding | Sorting |
|---|---|---|
| R1 | A refused sign-out leaves the browser signed in while the tab forgets its session (D1) | **Fixed:** the sign-out is exempt; `SignOut_NamingTheSessionOfThePreviousUser_StillEndsTheSessionOfTheBrowser` |
| R2 | A write of the previous user's page that is still under way when the page ends for another user is refused afterwards; the probe then answers „the same user“ and the watch would have replaced the notice of #487 with `shell.session.changed` | **Fixed:** the watch remembers the session it ended the page for (`endedFor`); spec case |
| R3 | The retry after the login overlay sent the request it had cloned before the sign-in, with the old marker — it would have been refused | **Fixed:** the header is added when the request leaves (`named`); spec case |
| R4 | A refused write still renews the idle limit of the session it was refused for (the cookie events run in authentication, before the middleware) | **Won't fix:** the browser is in use; the session is the cookie's, and the limits stay as SEC-07 states them |
| R5 | The profile limit counts every request that passed authorization, also one refused for a taken name: five tries a day | **Won't fix now**, as decided („like organisation creation“); P2 |
| R6 | A caller that shows failures itself (`CALLER_SHOWS_FAILURES`, a form's own error notice) shows its general text beside the notice of the watch | **Won't fix:** both are true, the notice says why; no screen needed a case of its own |
| R7 | Tenancy, privacy, logs: the middleware reads the ticket only and logs nothing; the marker stays opaque (compared, never derived); the new read answers one configured number to signed-in users, `no-store`; no raw SQL, no `IgnoreQueryFilters`, no new directory answer field | – |
| R8 | The assessments of a body are parsed before their number is known (the release is resolved afterwards) | **Won't fix:** parsing is linear and bounded by the request size; the limit stops the work per entry in the factory and the database |

Not checked: that each new case fails without the change (no run with the change taken out).

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet test --solution ProcureAccess.sln` (unit, architecture, integration on PostgreSQL 17) | After the second merge of `main` (S9-12): built without warnings, **not run locally** (owner's instruction, 2026-12-22: CI runs it). After the first merge (S9-05): 3427 passed, 0 failed; before it 3415 passed, 0 failed (8 min 22 s on an idle machine). A first run, beside two other sessions' suites at a load of about 100, had 1 failure of 3414 whose name the output cut off; it did not come back |
| Client: `npm run lint`, `npx ng test` | lint clean; 1751 tests in 158 files passed after the first merge of `main` (1735 before it); not run again after the second merge, which changed no client file of this task |
| `e2e/`: `npm run typecheck`, `npm run lint` | clean |
| `node scripts/check-invariants.mjs`, `check-figma-links.mjs`, `check-i18n.mjs`, `check-icons.mjs`, `check-base-images.mjs`, `check-api-notices.mjs` | passed |
| `reuse lint-file` on the new files (Docker; a worktree cannot run the full `reuse lint`, CI does) | compliant |
| E2E (Playwright, axe) | Local stack without image builds (PostgreSQL 17 on tmpfs, Mailpit, the API of the branch in `E2E`, `ng serve`; the root disk had 1.4 GB free): the whole suite on Chromium, 222 passed; `journeys/j5-session.spec.ts` and `identity/` with their reflow specs on Chromium, Firefox and mobile Chrome, 123 passed. Run before the merge of `main`; the merged state runs in CI. WebKit and mobile Safari run in CI only. The same-account case carries no axe run: the helper cannot switch the appearance of a page whose user chose one |
| Figma | no frame: the notice is the snackbar of #487 (Handoff §5.3), S55 step 2 only loses a button at the limit |
| CI on the pull request (#622) | run 51108731840 on b6954d27 (the state after the second merge of `main`): stages 1 – 8 and CodeQL green, E2E + a11y on all five browser projects; the commit after it changes only this row and the status line |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | A tab that holds nobody still takes over another tab's session without a word (#544). New with this task: its first write is refused once and explained with `shell.session.changed`, although the tab shows „Anmelden“ | #544 stays open; the watch could take the session over there |
| P2 | The profile limit counts refused requests (R5): a user who tries five taken names waits a day | Decide with pilot feedback: count only created profiles through the keyed limiter, as the daily window of the experience report does. Issue #624, no milestone |
| P3 | A read of a changed session still runs as the new user before the tab reacts (issue #543 option (a) named reads too; the row and the decision say „a write“) | Nothing is stored and the page ends with the answer. Leave |
| P4 | TECH_DEBT_v8 lists #526, #543 and TD-122 as open; SPEC §13, ARCHITECTURE §16.5 are closed here | S9-23 closes the rows in TECH_DEBT_v9 |
| P5 | The headers of `design_handoff_procureaccess_v1.md` and `figma_code_mapping_procureaccess_v1.md` still name `ARCHITECTURE_v149.md` (S9-04 P2) | S9-23 |
| P6 | The workspace's evidences per candidate (S34a) have no limit of their own; only Flow E's body got one | Not in the row. Note only; the same setting could bound both |
