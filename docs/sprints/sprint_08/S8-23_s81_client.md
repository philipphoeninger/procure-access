# S8-23 — S81 on the client: product-identity administration

> **Sprint:** 08 · **Task:** S8-23 (2 points) · **Issues:** none
> **Requirements / invariants:** R-ADM-02 (UI); A11Y-01, A11Y-08, A11Y-09 (S81 in the reflow and the axe runs); TEN-06 gains its client side. No invariant changes status. New versions `TESTING_v166.md` (V663 – V666; v164 deleted), `ux_copy_procureaccess_v64.md` (U251 – U254; v62 deleted), SPEC v2.108, Handoff 1.67, Figma mapping 1.48 — renumbered after S8-20 (#567) took TESTING v165, UX copy v63, SPEC v2.107, Handoff 1.66, Figma 1.47 and codebase §2.175 (§3 R11)
> **Status:** done — pull request #576 open (2026-12-15)
> **Scope:** the screen S81 at `/verwaltung/produktvorschlaege` for the platform role `PlatformAdmin`: the open product requests with the resolver's matches before accept and reject (reason in a dialog); the merge of a duplicate with two product searches and a confirmation; the route guard (anyone else signed in: „Kein Zugriff“), the entry in the menu „Konto“ with the role only; S81 in `reflow.spec.ts`. **No server change**, no EF migration, no package, no project.
> **Owner decisions (2026-12-15, on the plan):** **1 (a)** the guard and the menu read the platform role from the session probe's `roles` — `PlatformAdmin` carries no permission, and the server's policy checks the role alone (the task said „permission“) · **2 (a)** the merge is a section of the page (H2 `admin.merge.title`, the duplicate search, then the target search) with a short confirmation dialog, not one merge dialog · **3 (a)** twelve new UX keys as proposed (UX copy v64, U251 – U253) · **4 (a)** E2E with routed answers in `reflow.spec.ts` (the probe gains the role, the list and the matches are routed) plus a real-stack access case; the browser redirect of a merged product stays open until an E2E user holds the role.

## 0. Plan (written before the code)

- **Starting point:** `main` at 8bef49d6 (S8-26 merged). The server of S81 is complete (S8-22a/b): `GET /admin/product-identity-requests` with `matches`, `POST …/{id}/accept|reject`, `POST /admin/products/{id}/merge`; the identity matches (§8.22) offer every stored, unmerged product. The client has no admin code; the probe answers `roles` and `permissions`.
- **Files:** a new feature `features/admin/` (model, API service, guard, page with resolver, merge section, two dialogs); `withIdentity()` (`isPlatformAdmin`), the menu, `app.routes.ts`, `check-i18n.mjs` AREAS, UX copy v64 and `de.json`.
- **Tests:** Vitest for page, guard, dialogs, merge, API, menu, store; E2E S81 in `reflow.spec.ts` and an access spec. **Invariants:** none flips. **Migration:** none. **Sessions:** one.
- **Questions:** four, decided as recommended (header).

**Deviations from the plan.** (1) The guard redirects with `browserUrl` instead of `skipLocationChange`: with the latter an in-app navigation would leave the previous page's address in the bar, while „Kein Zugriff“ should show the address asked for, as „Seite nicht gefunden“ does (found by the guard test). (2) The questions of both searches stand as a `<label>` above the field, not as Material's floating label: the target question names a product, and the floating label stays on one line and overflowed the page at 320 px (found in the preview, below). (3) A request another administrator decided first keeps its card with the notice and without buttons; the UX copy note first said „die Liste wird neu geladen“ — corrected before the merge. (4) `ErrorSummaryItem.field` gained `labelParams`, so the summary line of the target search can name the duplicate. (5) The comment of the „Kein Zugriff“ case in `start-and-error-pages.spec.ts` said no route sends visitors there; it names S81 now.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The task says „route guard on the permission“; `PlatformAdmin` lost its only permission in S6-23, and the server's policy `IdentityAccessPolicies.PlatformAdmin` checks the role alone | Asked; **1 (a)**: `roles` of the probe |
| F2 | The UX copy has 11 `admin.*` keys and the page title; missing: the menu entry, the reject dialog's title, error texts of a decision and a merge, the note for `requesterNotified: false` (S8-22a P3), the duplicate search, the legend of the matches, the merge button and the confirmation text | Proposed; **3 (a)** |
| F3 | The UX copy calls `admin.merge.title` a dialog title and `admin.merge.target` a label; the task asks for a confirmation that names both products | Asked; **2 (a)**: a section plus confirmation; the title serves both |
| F4 | No seeded E2E user holds `PlatformAdmin`, and E2E users must not be changed; another session ran the local E2E stack | Asked; **4 (a)**; E2E left to CI |
| F5 | The request list shows a date of the server | `serverTimeZoneGuard` on the route, `injectServerDay` (§2.146) |
| F6 | The identity matches have a limit of 30 per minute per user (§7.3) | The searches ask 400 ms after typing, from three characters, a newer search wins |
| F7 | No Figma frame for S81 (Handoff §5.3) | Angular Material defaults and the patterns of S53, S36 and S55 step 1 |

## 2. Changes

**Client (`CLIENT/CLIENT.ProcureAccess/src/app/`).**

| File | Change |
|---|---|
| `features/admin/models/admin.ts` | New. Route path, `REJECTION_REASON_MAX_LENGTH`, the answer types (import-free) |
| `features/admin/services/api/admin-api.service.ts` | New. List, accept, reject, merge; `CALLER_SHOWS_FAILURES` |
| `features/admin/guards/platform-admin.guard.ts` | New. `isPlatformAdmin()` or S80 „Kein Zugriff“ with `browserUrl` |
| `features/admin/pages/product-administration/` | New. Page, load (403 → „Kein Zugriff“, else S80 server), routing with resolver and title |
| `features/admin/components/product-merge/`, `product-choice/` | New. The merge section and its search |
| `features/admin/dialogs/reject-request-dialog/`, `merge-confirm-dialog/` | New. S13 dialog rules as S36 |
| `features/identity/state/with-identity.ts` | `isPlatformAdmin` |
| `layout/main-nav/main-nav.{ts,html}` | „Produktvorschläge“ after „Einstellungen“, bar and drawer, with the role only |
| `app.routes.ts` | The route with `authGuard, platformAdminGuard, serverTimeZoneGuard` |
| `core/errors/error-summary-item.ts`, `shared/components/error-summary/error-summary.html` | `labelParams` |
| `testing/shell-test-doubles.ts` | The role and the route of S81 for the shell tests |
| `public/i18n/de.json` | `shell.nav.admin`, `admin.*` through `check-i18n.mjs --write` |

**Scripts.** `check-i18n.mjs`: AREAS gain `admin`.

**Tests.** FE `features/admin/**` (44), `main-nav.spec.ts` (+4), `with-identity.spec.ts` (+2). E2E `shell/reflow.spec.ts` (S81 with the role added to the probe's answer, routed list and matches, the reject dialog's error summary and the merge confirmation at 320 px, axe in both appearances; nothing decided or merged), `admin/s81-access.spec.ts` (a seeded user without the role gets „Kein Zugriff“ in place and no menu entry; an anonymous visitor S01).

**Documents.** UX copy v64 (U251 – U254), TESTING v166 (V663 – V666; the TEN-06 row names the client side), SPEC v2.108 (v2.108-1 – 3; R-ADM-02 met), Handoff 1.67 (row „S81 as built“), Figma mapping 1.48 (S81 named below §2.2, no frame), `TECHNICAL.md` §5.3 (the screen, the role through the probe), `docs/codebase/` (§2.176 in `directory-client.md`, README row, summary and §3, `layout.md`). No ARCHITECTURE change (client only, no store slice, no contract); no `CLAUDE.md` change (no rule across the codebase); `TECH_DEBT` gets its new version at the end of the sprint.

## 3. Self-review (CLAUDE §6.7, §6.8)

With the checklist of `/engineering:code-review` on the whole diff.

| # | Finding | Sorting |
|---|---|---|
| R1 | Security: the guard and the menu are convenience; every endpoint is the server's policy (TEN-06, V626, V634, V655), and a 403 of the list shows „Kein Zugriff“. Antiforgery by the interceptor on the three changes. The proposed website is a link: the server takes only `https://` (§8.24) and Angular sanitises `href` | No finding |
| R2 | Privacy: nothing of the requester is shown or sent (the answer has none; a test checks no address appears) | No finding |
| R3 | Requests: one list read per page load, one more only when the shown list is decided and more are open; the searches debounced, from three characters, a newer one wins — well under the limit of 30 per minute | No finding |
| R4 | A failed search (e.g. 429) showed „Kein Produkt gefunden.“ under the interceptor's message — false | **Fixed** — no result is shown; test added |
| R5 | The page at 320 px overflowed to 369 px once the target search showed: Material's floating label does not wrap | **Fixed** — the question as a `<label>` above the field (deviation 2) |
| R6 | „Kein Zugriff“ through `skipLocationChange` kept the previous address after an in-app navigation | **Fixed** — `browserUrl` (deviation 1) |
| R7 | The reject dialog open set the accept button's spinner (shared busy state) | **Fixed** — a flag of its own |
| R8 | After a merge the matches shown in the request cards may name the merged duplicate until the page is read again | **Won't fix** — the page shows the state it read; the next load is current, and accept creates a new product anyway (S8-22 3 (a)) |
| R9 | The error notice of a card is focused and is also a live region (`assertive`), so a screen reader may read it twice | **Won't fix** — the pattern of S36 and S35 (focus moves because the buttons go) |
| R10 | Focus after a dialog closes: the CDK restores the focus to the opener before `afterClosed`; the page then moves it to the next card or to the notice | No finding |
| R11 | `main` moved while the task was open: S8-20 (#567) took TESTING v165 (V658 – V662), UX copy v63 (U247 – U250), SPEC v2.107, Handoff 1.66, Figma mapping 1.47 and codebase §2.175 | Merged; this task renumbered to TESTING v166 (V663 – V666; v164 deleted), UX copy v64 (U251 – U254; v62 deleted), SPEC v2.108, Handoff 1.67, Figma mapping 1.48, §2.176; `de.json` regenerated from v64; no code conflict except the header comment of `reflow.spec.ts` |

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `npx ng test` (whole client) | ✅ 155 files, 1 688 tests after every fix of §3; after the merge of `main` (R11) 156 files, 1 703 tests |
| 2 | `npm run lint`, `npm run build:release` | ✅; S81 in its own lazy chunk (6.85 kB transferred) |
| 3 | `e2e/`: `npm run typecheck`, `npm run lint` | ✅ |
| 4 | `check-invariants`, `check-figma-links` (26 checked), `check-i18n` (0 errors), `check-icons`, `check-base-images` | ✅ |
| 5 | `reuse lint-file` on the 27 new files and the new document versions (Docker; the worktree cannot run the full `reuse lint`) | ✅ — the full lint runs in CI |
| 6 | Backend | not touched — no .NET change |
| 7 | Preview at 320 px | `ng serve` on port 4310 with every API answer routed by a throwaway Playwright script (no API, no E2E stack): list, reject dialog with error summary, missing choice, both searches with long matches, confirmation — page 320 px wide, every link and button inside, axe (WCAG 2.1 AA tags) without violations, in light and dark |
| 8 | E2E | **left to CI** — another session used the local E2E stack (instruction of the task); the two new cases run there first |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | No E2E journey decides a request or merges for real, and the browser redirect of a merged product's address (S8-22b P3) has no E2E case: no seeded E2E user holds `PlatformAdmin` (TESTING V666) | **Issue #577** (opened 2026-12-15): an E2E PlatformAdmin in the seeder (`e2e-platform-admin@example.invalid`), then a journey on accounts and products the test creates — request → accept → S51 link, reject with reason, merge → redirect |
| P2 | The list shows at most 50 requests (SPEC §8.29); after the shown ones are decided it reads the next ones, but there is no paging and no „50 of n“ (carried S8-22a P4) | enough while the owner decides them one by one |
| P3 | A client that holds an old probe still shows the menu entry after the role was revoked, until the next page load; the server refuses, and S81 shows „Kein Zugriff“ | no change; stated in `TECHNICAL.md` §5.3 |
| P4 | Carried: S8-22a P5 (accept by linking an existing product), S8-22b P1 (search by a duplicate's name) | as named there |
