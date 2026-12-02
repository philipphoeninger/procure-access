# S7-12 — Security small items: role changes at once, another user in another tab

> **Sprint:** 07 · **Task:** S7-12 (1.5 points) · **Issues:** #450 (TECH_DEBT_v7 §3.2); TD-63 (TECH_DEBT_v7 §3.1)
> **Requirements / invariants:** SPEC R-ADM-03, R-AUTH-06, R-AUTH-07; TEN-06 gains a case; SEC-03, SEC-07, SEC-08 and A11Y-04 stay green; no invariant flipped. New versions `ARCHITECTURE_v113.md` (C201; v111 deleted; renumbered after S7-11 merged v112 first), `TESTING_v119.md` (V425 – V427; v117 deleted)
> **Status:** done — pull request open (2026-12-02)
> **Scope:** exactly the row of S7-12. No EF migration, no new dependency, no new problem type, no new UX key.
> **Owner decisions (2026-12-02):** at the plan — **Q1 (a)** only the session probe detects another user, as the row says; a tab that keeps sending requests is an open point · **Q2 (a)** the E2E check uses two pages (tabs) of one browser context, because two contexts never share a cookie. After the plan, when the code contradicted the row — **#450 (a)** no security-stamp update: the texts are corrected and a test through the real command shows the behaviour.

## 0. Plan and the deviation from it

The plan followed the row: `roles grant` and `roles revoke` update the security stamp, tests on the fake clock; the probe's other user is treated like S5-30 D3 (b), with unit tests and one E2E check. One session, no migration, no invariant activated.

**Deviation (#450).** Before changing the command I read `CookieSessionTests` for the test pattern and found `Session_RoleTakenAway_LosesItsPermissionWithTheNextRequest` (S5-29): a role removed without a stamp update is gone from the running session one second later. I ran it; it passes. The row and the issue contradicted the code, so I stopped and asked (CLAUDE §2). The owner chose (a): no stamp update.

## 1. Starting point

- **#450.** Issue #450 (from S6-30 open point 4) says a revoked platform role stays in a running session for up to 8 hours, because the cookie principal is built at sign-in. That was true until S5-29. Since S5-29 `SessionCookieEvents.ValidatePrincipal` runs Identity's security-stamp validator on every signed-in request (🔧 `Session:SecurityStampValidationInterval`, `00:00:00`; owner decision S5-29 4a), and the validator, whenever it has checked, replaces the principal by one built from the database (S5-29 R3 names its cost). So roles and permissions follow the database with the next request.
- What was wrong were the texts: `TECHNICAL.md` §5.2 ("next sign-in … at the latest after 8 hours"), the remark of `RoleCommandLine`, and its two messages, which still spoke of a "token refresh (at most 30 minutes)" from the JWT time.
- A stamp update would add no security: the stamp is read in the same check at the same interval as the roles. It would only sign the user out at every grant and revoke.
- **TD-63.** `withIdentity().refreshSession()` took whatever user the probe reported into the store. Its callers — the session warning before the warning and at the limit, and the login overlay closed without a sign-in — did nothing more, so the previous user's draft, lists, projects and open dialogs stayed (S5-30 R7).

## 2. Changes

### 2.1 Server (IdentityAccess)

- `Commands/RoleCommandLine.cs` — texts only: the remark says why the command leaves the stamp alone; the messages say "It applies from the user's next request; a running session stays signed in." and "A running session loses it with its next request and stays signed in."

### 2.2 Client

- `features/identity/state/with-identity.ts` — `SessionCheck` has the fourth value `otherUser`: `refreshSession()` answers it when the probe shows another user than the store held. The session is taken over as before. A failed read of the new user's data no longer rejects, so the caller always learns of the other user.
- `core/session/session-warning.service.ts` — both probes go through `sessionEndedOrChanged()`: `signedOut` opens the login overlay as before; `otherUser` closes the warning and calls `SignOutService.anotherUserSignedIn()`. The new session's limits are planned by the existing effect.
- `features/identity/dialogs/login-overlay/login-overlay.ts` — closed without a sign-in, `sessionAfterClosing()` reads the session and compares it with the user from before the overlay (not with the store, which holds nobody when the warning opened the overlay); another user calls the same method.
- `features/identity/services/sign-out.service.ts` — `anotherUserSignedIn()` closes every open `MatDialog` first: a dialog may show the previous user's data and the router closes none. This also holds for the overlay case of S5-30 D3 (b).

### 2.3 Tests

- Integration: `CookieSessionTests.RolesCommand_RevokeAndGrant_ReachTheRunningSessionWithItsNextRequest INV:TEN-06` (fake clock, the real command on the host's services); `RoleCommandTests` expects the two messages in full.
- Unit: `with-identity.spec.ts` (three cases), `session-warning.service.spec.ts` (two), `login-overlay.spec.ts` (three), `sign-out.service.spec.ts` (the dialogs).
- E2E: one test in `e2e/journeys/j5-session.spec.ts` with two pages of one context.

### 2.4 Documents

`TECHNICAL.md` §5.2; `CODEBASE_v1.md` §2.0, §2.125, §4 (the comment of the `roles` commands); `ARCHITECTURE_v113.md` (C201, §8.3, §9.1); `TESTING_v119.md` (V425 – V427, the J5 row); `TECH_DEBT_v7.md` (#450 and TD-63 marked resolved in §1 and §3). `CLAUDE.md` is unchanged: no rule across the codebase changed.

## 3. Self-review (CLAUDE §6.7, §6.8)

| # | Finding | Sorting |
|---|---|---|
| R1 | Security: the server decides every request by the roles in the database; nothing in this task loosens it. No token, id or address is logged or stored anew | No finding |
| R2 | If the read of the new user's data failed, `refreshSession()` rejected: the tab held the new session and the previous user's data, and the callers never heard of it | **Fixed** — the failure is caught, the answer stays `otherUser` (test `…WhoseDataCannotBeRead…`) |
| R3 | Two probes on their way at once (warning and limit): the second reads the store after the first applied its answer and answers `signedIn`, so the page ends once | No finding |
| R4 | The previous user's data is cleared after the new user's data was read, so for the length of two requests the header names the new user above the old page | **Won't fix** — the slice cannot clear the root store's data; the window is the read's duration and the page goes right after |
| R5 | `anotherUserSignedIn()` closes all dialogs also in the overlay case of D3 (b), where it did not before | Intended: the same reason holds there; the overlay itself was already closed |
| R6 | The new warning of the other user's session can open right after the start page when that session is already in its warning time; it then takes the focus from the H1 | **Won't fix** — the warning is right for that session; the E2E test avoids the window on purpose |
| R7 | Accessibility: no new element or text; the start page gets the focus on its H1 as in D3 (b). No announcement tells the user why the page changed | **Open point 3** — it would need a new UX key (CLAUDE §6.5) |
| R8 | N+1, edge cases on the server: no query changed | No finding |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet format --verify-no-changes`; `dotnet build -warnaserror` | green |
| `ProcureAccess.Tests.Unit` | 946 passed |
| Integration: `CookieSessionTests`, `RoleCommandTests` | 31 passed. The other integration classes were not run locally (no code they cover changed); CI runs all |
| Client: `npm run lint`, `npx ng test`, `npm run build:release` | green; 1188 tests passed |
| `e2e/`: `npm run typecheck`, `npm run lint` | green |
| **E2E run** | **not run locally** — another session used the local E2E stack (owner instruction); the new J5 test runs first in CI |
| `check-invariants`, `check-figma-links`, `check-i18n`, `check-icons` | green |
| `reuse lint-file` on the changed and new files | green |

## 5. Open points

1. **A tab in use never asks the probe (Q1 (a)).** Every answer moves the tab's limits, so the probe runs only at the warning time (about 25 minutes without a request) or when the overlay closes. Until then a tab that keeps working shows the previous user's in-memory data while its requests run as the new user. Closing it needs a signal on every answer (for example a marker of the user in a response header) and an ARCHITECTURE decision. **Issue #484** (privacy, shared devices; milestone G-P, as TD-63 was).
2. **The client's copy of the permissions.** The server follows a role change with the next request; an open tab keeps the probe's `permissions` until its next probe or reload, so a link may answer 403. No screen of a platform role exists yet. **For step 7**, with the moderation screens: read the permissions again when a request of such a screen answers 403, or accept the reload. **Issue #488** (milestone M7).
3. **No announcement when the page changes for another user** (R7), neither here nor in D3 (b). A text would need a UX copy key and the owner's wording. **Issue #487** (a11y, milestone G-P).
4. **SPEC header.** Its line of current versions names `ARCHITECTURE_v113.md` and `TESTING_v119.md` since the owner asked for it after the report (2026-12-02); no SPEC text changed, so the SPEC keeps v2.72.
5. **Issue #450** is closed by the pull request although no stamp is updated: its text describes the state before S5-29. The pull request says so.
