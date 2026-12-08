# S8-05 — A tab in use notices another user; why the page changed; organisation switch announced

> **Sprint:** 08 · **Task:** S8-05 (P0, G-P, 1.5 points; GP.f) · **Issues:** #484 (TECH_DEBT_v7 §3.2), #487 (§3.1); TECH_DEBT TD-66
> **Requirements / invariants:** SPEC R-AUTH-07, R-SHL-03, §8.8 (v2.88); SEC-07 gains the session marker, TEN-04 that a public answer never carries it; SEC-08 and A11Y-03 stay green; no invariant changes status. New versions `ARCHITECTURE_v137.md` (C225; v135 deleted), `TESTING_v145.md` (V544 – V546; v143 deleted), `ux_copy_procureaccess_v56.md` (U213, U214; v54 deleted), Design handoff 1.58.
> **Status:** done — pull request #540 open (2026-12-08)
> **Scope:** exactly the row of S8-05. No EF migration, no new package or project, no new problem type, no endpoint. Two new UX keys.
> **Owner decisions (Philipp, 2026-12-08, at the plan):** **O-S8-2** — (1) the marker is a **random value per session** in the response header `X-Session-Marker`, kept in the cookie ticket; the client asks the probe when it changes · (2) the wording as proposed in `SPRINT_08.md`: `shell.session.otherAccount` „Sie wurden in einem anderen Tab mit einem anderen Konto angemeldet. Die Seite wurde neu geladen.“, shown **only when another tab caused the change** (not after a sign-in with another account in this tab's login overlay); `shell.org.switched` „Organisation gewechselt: {{name}}“ · (3) the notice is a **visible snackbar** that is also announced, not an announcement alone.

## 0. Plan (given before the code) and deviations

The plan named: the marker next to the expiry headers in `SessionCookieEvents`; an import-free holder beside `SessionLimits`, the interceptor, a small watch service, the notice in `SignOutService`, the announcement in `MainNav`; UX copy, ARCHITECTURE, TESTING, the codebase files; integration and unit tests and one J5 test; no migration, no dependency, one session. Three questions were asked, because the prompt's O-S8-2 line was still its placeholder: the form of the marker, the wording for the two paths of #487, and whether the notice is visible.

**Deviations.**

1. **E2E with two pages, not two contexts.** The row says „one E2E with two contexts“. Two browser contexts never share a cookie, so the case cannot happen between them; the test uses two pages (tabs) of one context, as S7-12 Q2 (a) decided. Named in the plan.
2. **`CLAUDE.md` unchanged.** The plan named one sentence for its Session rule. The file is at 40 169 characters, above the 40 000 it sets for itself, so the three rules of this task are in `docs/codebase/session.md` §2.154 instead (open point 5).
3. **`TECH_DEBT_v7.md` unchanged**, as in the other tasks of this sprint: the register gets its next version at the end of the sprint (process step 14), which marks #484, #487 and TD-66 resolved.
4. **SPEC and Handoff** got a row each (v2.88, 1.58), which the plan did not name: the header is part of the contract of §8.8, and the snackbar is new behaviour without a frame.
5. **Renumbered after the merge of `main` (2026-12-08).** S8-11 (#542) was merged while this pull request was open and took the numbers this task had used: ARCHITECTURE v136 with C224, TESTING v144 with V536 – V543, SPEC v2.87 and `docs/codebase/` §2.153. This task's rows moved to the next free ones — **ARCHITECTURE v137 (C225), TESTING v145 (V544 – V546), SPEC v2.88, §2.154** — also in the code comments; v136 and v144 are the versions of `main` unchanged, v135 and v143 were deleted as the third-newest. No wording and no code changed.

## 1. Starting point

- `main` at 24560872 (#531 merged). `SessionCookieEvents` writes `X-Session-Expires-At` and `X-Session-Absolute-Expires-At` for every request with a valid session — also the probe's and the sign-in's answer — and `authInterceptor` copies them into `SessionLimits`.
- **#484.** Since S7-12 `refreshSession()` answers `otherUser`, but only the session warning (at the tab's warning time, about 25 minutes without a request) and the login overlay closed without a sign-in ask it. Every answer moves the limits, so a tab in use never asks: it keeps the previous user's draft, lists and projects while its requests run as the new user.
- **#487.** `SignOutService.anotherUserSignedIn()` closes the dialogs, clears the data and shows the start page with the focus on its H1. Nothing says why.
- **TD-66.** `MainNav.switchTo` changes the active organisation; outside S21 nothing is announced, the button's name changes under the focus.
- The API sets up **no CORS** (one origin; the client's nginx proxies `/api/`), and every signed-in answer is `no-store` since S5-29.

## 2. Changes

### 2.1 Server (IdentityAccess)

- `Session/SessionCookieEvents.cs` — `SigningIn` adds 16 random bytes as base64url to the ticket (`MarkerKey` `pa:marker`, `TryAdd`: a renewal keeps it, a ticket from before this change gets one with its first renewal). `WriteSessionHeaders` (was `WriteExpiryHeaders`) writes it as `X-Session-Marker` (`MarkerHeader`) with the two limits; `SigningOut` removes it. No other server file changed: the header is written only where a valid session was found.

### 2.2 Client

- `core/session/session-marker.ts` (new) — `SessionMarker`, without imports like `SessionLimits`: `receive()` keeps the marker of an answer and counts a change (`changed`) when it differs from the one held; `forget()`.
- `core/interceptors/auth.interceptor.ts` — passes `X-Session-Marker` of every answer, also a failed one, to it.
- `core/session/other-session-watch.service.ts` (new) — `OtherSessionWatch`, started by `App`: on a change, in a tab that holds a user, `refreshSession()`; for `otherUser` `SignOutService.anotherUserSignedInElsewhere()`. The same user signed in again keeps the page.
- `features/identity/state/with-identity.ts` — `clearSession()` and the start of `signIn()` forget the marker: the tab's own new session is not another tab's.
- `features/identity/services/sign-out.service.ts` — `anotherUserSignedInElsewhere()`: `anotherUserSignedIn()`, then the snackbar with `shell.session.otherAccount` (`SnackbarService.showInfo`: top, until „Schließen“; MatSnackBar's live region announces it once).
- `core/session/session-warning.service.ts`, `features/identity/dialogs/login-overlay/login-overlay.ts` — their probe paths call the method with the notice; a sign-in with another account in the overlay keeps the silent one (O-S8-2 (2)).
- `layout/main-nav/main-nav.ts` — announces `shell.org.switched` with the name unless it navigates to S21.
- `public/i18n/de.json` — the two keys, written by `check-i18n.mjs --write`.

### 2.3 Tests

- **Integration** `CookieSessionTests`: `INV:SEC-07 Responses_SignedIn_CarryTheMarkerOfTheirSessionAndOthersNone` (new); `INV:TEN-04 PublicRead_SignedIn_IsNotStoredAndAnonymousKeepsItsCacheControl` (3 cases) also checks the marker.
- **Unit (client):** `session-marker.spec.ts` (2), `other-session-watch.service.spec.ts` (5), `auth.interceptor.spec.ts` (+3), `with-identity.spec.ts` (+1), `sign-out.service.spec.ts` (+1, one extended), `session-warning.service.spec.ts` and `login-overlay.spec.ts` (expectations), `main-nav.spec.ts` (+2).
- **E2E** `e2e/journeys/j5-session.spec.ts`: one new test (a tab in use), and the notice expected in the probe test of S7-12 and refused in the overlay test of D3 (b).

### 2.4 Documents

`ux_copy_procureaccess_v56.md` (U213, U214, §5.1); `ARCHITECTURE_v137.md` (C225, §7.1 header list, §8.3, §9.1); `TESTING_v145.md` (V544 – V546, the rows of SEC-07 and J5); `SPEC_v2.md` (v2.88-1, -2; §8.8; the rows of R-AUTH-07 and R-SHL-03; current-versions line); Design handoff 1.58 (§5.3 row); `docs/codebase/session.md` §2.154, `organisations.md` §2.64, `README.md`, `layout.md`. `TECHNICAL.md`: nothing for an operator — no setting, and a proxy passes the header like the expiry headers.

### 2.5 CORS, caches, S16 (asked by the task)

| Question | Finding |
|---|---|
| CORS | The API has no CORS setup; browser and API share one origin. No `Access-Control-Expose-Headers` list exists that the new header would have to join |
| Caches | The header is written only for a request with a valid session; such an answer is `no-store` (S5-29, TEN-04). The public answers of the catalog, the directory search and the settings carry no marker when anonymous — asserted in the `INV:TEN-04` theory |
| S16 | `GET /api/v1/shared/{token}` is anonymous by design; an anonymous request never reaches `ValidatePrincipal`, so its answer carries no marker. A signed-in reader of S16 gets the marker on a `no-store` answer, like every signed-in read. The nginx log format and `ShareTokenMaskingEnricher` are untouched: the marker is in no log |

## 3. Self-review (CLAUDE §6.7, §6.8)

| # | Finding | Sorting |
|---|---|---|
| R1 | Security: the marker is random (CSPRNG, 128 bits), made per sign-in, not derived from the user; it is readable by the page's JavaScript, which learns nothing from it and cannot use it for a request. The server decides every request by the cookie as before | No finding |
| R2 | The request that brings the new marker has already run as the new user, so one save of the previous user's page can be stored under the new account before the tab reacts | **Follow-up issue #543** — open point 1; beyond O-S8-2 |
| R3 | The tab's own sign-in changed the marker too: with the login overlay for another account the watch's probe could race the sign-in's and show the notice „in einem anderen Tab“ for a change made in this tab | **Fixed** — `signIn()` and `clearSession()` forget the marker first (test in `with-identity.spec.ts`) |
| R4 | The warning's own probe brings the new marker, so the watch asks the probe a second time | **Won't fix** — the second probe finds the store already holding the new user and answers `signedIn` (S7-12 R3); the page ends once, one request more in a rare case |
| R5 | A probe that fails or shows nobody after a changed marker changes nothing in the watch | Intended: offline is not another user, and an ended session opens the login overlay with the next request |
| R6 | A tab that holds nobody (signed out here, or never signed in) takes a marker silently when another tab signs in; its header keeps showing „Anmelden“ while its requests run signed in | **Follow-up issue #544** — open point 2; not the previous user's data, not in the row; as before this task |
| R7 | Accessibility: the snackbar takes no focus, stays until closed, and its text is announced once by its own live region after the start page's title; the „Schließen“ button is in the overlay container at the end of the page. The text says „Die Seite wurde neu geladen“, while the tab shows the start page without a reload | Wording is the owner's (O-S8-2 (2)); noted in open point 3 |
| R8 | `shell.org.switched` on S32, where the switch opens S30: the announcement and the page change are both announced, one after the other (the announcer queues) | Intended: the row says „outside S21“ |
| R9 | N+1, server load: no query added; 16 random bytes per sign-in; the cookie grows by about 40 bytes | No finding |
| R11 | Another tab completes a sign-in between this tab's 401 and its login overlay opening: the overlay's first probe brings the new marker, the watch ends the page and closes the overlay, and the closed overlay finds the other account too. `anotherUserSignedInElsewhere()` then runs twice | **Won't fix** — both calls do the same (data cleared, start page, the one snackbar replaced by the same text); the window is two tabs acting within one request |
| R10 | A session from before the deployment has no marker until its first renewed request, which is its next request | No finding |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet format --verify-no-changes`; `dotnet build -warnaserror` | green |
| `ProcureAccess.Tests.Unit`, `ProcureAccess.Tests.Architecture` | 1 212 and 84 passed |
| Integration: `CookieSessionTests`, `CacheHeaderTests`, `AntiforgeryValidationTests` | 38 passed. The other integration classes were not run locally (no code they cover changed); CI runs all |
| Client: `npm run lint`, `npx ng test` | green; 1 417 tests passed |
| `e2e/`: `npm run typecheck`, `npm run lint` | green |
| **E2E run** | **not run locally** — another session used the local E2E stack (owner instruction). The new J5 test and the two changed ones run first in the pull request's CI |
| `check-invariants`, `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images`, `check-api-notices` | green |
| `reuse lint-file` on the new files | green (full `reuse lint` runs in CI; a worktree cannot run it) |
| Figma | no frame: the snackbar and the announcements follow Handoff §5.3 (row added, 1.58) |

## 5. Open points

1. **One request still runs as the new user (R2).** To refuse it, the client would send the marker it holds (a request header) and the server would answer a mismatch with 409 before the endpoint runs; the client would then end the page without anything stored. It needs an owner and ARCHITECTURE decision (a new problem type, every state-changing request). **Issue #543** (created 2026-12-08 at the owner's request), milestone to be chosen by the owner.
2. **A tab that holds nobody is not told when another tab signs in (R6).** Its header shows „Anmelden“ although its requests are signed in; a reload corrects it. The watch could take the session over (`refreshSession()` answers `signedIn`). Not in the row. **Issue #544** (low; created 2026-12-08 at the owner's request).
3. **Wording.** `shell.session.otherAccount` says „Die Seite wurde neu geladen“; the tab shows the start page without a reload, and input of the previous page is gone. Decided as written (O-S8-2 (2)); for the UX copy list (TD-79) if the owner wants it exact.
4. **`TECH_DEBT`** marks #484, #487 and TD-66 resolved with its next version (deviation 3). TD-66 thereby leaves S7-18, as the row asks; the row of S7-18 in `docs/sprints/sprint_07/` was not changed.
5. **`CLAUDE.md` is above its own limit** (40 169 of 40 000 characters) before this task; nothing was added (deviation 2). It needs a pass that moves text to `docs/codebase/`.
6. **`SPEC_v2.md` status line** — settled: S8-11 brought it up to v2.87, and this task set it to v2.88.
7. **`figma_code_mapping_procureaccess_v1.md`** names `ux_copy_procureaccess_v54.md` in its „Related“ line, a version this task deleted as the third-newest. The line is a snapshot of mapping 1.42; left as found.
