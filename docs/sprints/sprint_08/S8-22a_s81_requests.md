# S8-22a — S81 on the server: the product requests

> **Sprint:** 08 · **Task:** S8-22, part a (of 3 points) · **Issues:** none
> **Requirements / invariants:** R-ADM-02 (server, the requests), R-CTR-04 (the e-mails); no invariant changes status — **TEN-06** gains the first endpoints of `PlatformAdmin`, **ARC-07** a third creator of a product identity, **PUB-07** the matches of the administration's list and the identity read; cases for PUB-03, PRV-03, PRV-04, TEN-01, TEN-04, OPS-03, SIG-02. New versions `TESTING_v159.md` (V626 – V633; v157 deleted), `ARCHITECTURE_v145.md` (C233; v143 deleted), SPEC v2.101 (§8.29, §8.30)
> **Status:** done — pull request #558 open (2026-12-10)
> **Scope:** the policy `PlatformAdmin` with its TEN-06 rows and test user; `GET /api/v1/admin/product-identity-requests`, `POST …/{id}/accept`, `POST …/{id}/reject`; the two e-mails to the requester; the stored administration log with its Directory migration; `GET /api/v1/directory/products/{id}/identity` and S51's read of it. **Not in this part (S8-22b):** `POST /api/v1/admin/products/{id}/merge`, the folding of a duplicate's entries in every directory read, the redirect of a duplicate's address, the merged product of the seeder. **Not in S8-22 (S8-23):** the screen S81. **One EF migration** (Directory: `AddAdministrationLog`); no new package, project or project reference, no UI string.
> **Owner decisions (2026-12-10, on the plan: „1a 2a 3a 4a 5a 6a 7a“):** **O-S8-5 / 1 (a)** a stored, append-only administration log in the Directory module for accept, reject and merge; role changes stay console-logged until M7 (TD-43); no read endpoint · **2 (a)** S51 reads a product through a signed-in identity read, so the link of the acceptance e-mail leads to a form; the public product page keeps „only with a visible entry“ · **3 (a)** accept always creates a new product; the list shows the matches and the administrator rejects a product that is listed already · **4 (a)** a duplicate's id answers its target's content and S41 and S51 replace their address (S8-22b) · **5 (a)** chains are flattened at merge time (S8-22b) · **6 (a)** the decision stands when the e-mail cannot be sent or the account is gone, the answer says `requesterNotified: false`; the reason of a rejection is required, at most 1 000 characters, stored in the log · **7 (a)** the split a / b. · **P1 (a)** (2026-12-10, after the first report): the identity read says whether the product has a page, and S51 links to S40 otherwise.

## 0. Plan (written before the code)

- **Starting point:** `main` at 11ef875c (S8-16b merged). `ProductIdentityRequest` with open requests, `ProductIdentityResolver`, `SoftwareProduct.MergeInto` without a caller and the texts `email.productRequest.*` exist; no endpoint, policy or test user of `PlatformAdmin`; no way for the Directory to learn an account's address.
- **Part a:** policy and TEN-06 rows; the three request endpoints below `/api/v1/admin`; two message classes and their composition; a contract in IdentityAccess.Contracts for the address; the log table (one Directory migration); the identity read with the one change in S51's load.
- **Part b:** the merge endpoint, the folding in search, product page, entries, entry detail, comparison and „Meine Beiträge“, the redirect, the seeder. No migration: the log's column for the merge target comes with part a.
- **Invariants:** none flips; TEN-06 and PUB-07 gain cases.
- **Sessions:** more than one — split proposed and taken (7 (a)).
- **Seven questions for the owner** — decided as recommended.

**Deviations from the plan.** (1) The plan named one contract for the address; the link of the e-mail needs 🔧 `App:BaseUrl`, which only IdentityAccess reads (`ClientLinks`), so `IAccountContact` also answers `ClientPage(path)`. (2) ARC-07 as written says „exactly two call `ProductIdentityResolver.Create`“; the acceptance is a third caller — the sprint row asks for exactly that („creates the product through the resolver“), the row of TESTING and the scan say so now. (3) The log carries the action `ProductMerged` and the column `TargetSoftwareProductId` already, unused until part b, so that part b needs no second Directory migration. (4) The reason of a rejection is collapsed to one paragraph (line breaks → one space): the e-mail text puts it inside a sentence, and the composer refuses a control character in a value. (5) Two points the plan had not seen are in §5 (P1, P2).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The prompt carried O-S8-5 only as a placeholder | Asked; **1 (a)** |
| F2 | S51 loads its product through `GET /directory/products/{id}`, which answers 404 for a product without a visible entry (S7-27 5 (a)); an accepted product has none, so the e-mail's link would lead to „not found“ | Asked; **2 (a)**: `GET …/products/{id}/identity` |
| F3 | The sprint row says „never a silent merge with an existing product: show its matches first“; the UX copy of S81 has accept, reject and a match hint, no „link to an existing product“ | Asked; **3 (a)** |
| F4 | `IUserDirectory` returns display names (which are the addresses, S6-10 4) „to show“; sending an e-mail is another purpose | New contract `IAccountContact`, for an e-mail to that account only |
| F5 | A `Contracts` project references no other (ADR-017), so IdentityAccess.Contracts cannot take an `EmailMessage` | The contract returns address and link; the Directory builds the message |
| F6 | „Merken“ (R-CAN-01, `POST candidates { softwareProductId }`) has no server code yet | Nothing to fold there; a candidate's stored link is covered by the redirect of part b |
| F7 | The texts `email.productRequest.accepted|rejected.*` are in the UX copy and in the e-mail `de.json` | No key missing; `EmailTexts.Required` gains the four |
| F8 | `CLAUDE.md` has 39 938 characters | No line added; the convention of the `/admin` group is in `docs/codebase/directory-domain.md` §2.169 |

## 2. Changes

**IdentityAccess.** `IdentityAccessPolicies.PlatformAdmin` (the role alone), registered in `IdentityRegistration`. `IAccountContact` (Contracts) with `AccountContact`: `FindEmailAddressAsync(userId)`, `ClientPage(path)`.

**Platform.** `ProductRequestAcceptedEmail`, `ProductRequestRejectedEmail` (`Platform.Contracts/Email`); `EmailComposer.Describe` composes them, the link of a message is optional now; four keys in `EmailTexts.Required`.

**Directory.**

| File | Change |
|---|---|
| `Domain/ProductIdentityRequest.cs` | `Accept()`, `Reject()`: an open request is decided once |
| `Domain/AdministrationLogEntry.cs` | New. The log row and `AdministrationAction` |
| `Persistence/…` | `AdministrationLogEntryConfiguration`; `DbSet`; `State` of a request as concurrency token; the interceptor refuses a changed or deleted log row; migration `AddAdministrationLog` (`internal`) |
| `Administration/ProductRequestAdministration.cs` | New. List with the resolver's matches, accept, reject, the e-mail after the save |
| `Administration/ProductRequestAdminEndpoints.cs` | New. The three endpoints, `ReadReason`, the answers |
| `Identity/ProductIdentityEndpoint.cs` | New. `GET /products/{id}/identity` |
| `DirectoryModule.cs` | The service; the identity read; the group `/admin` with the policy |

**Client.** `ProductIdentity` (model), `DirectoryApiService.productIdentity(id)`, `loadExperienceReport` reads it instead of the header of S41.

**Tests.** TESTING V626 – V633. Integration `ProductRequestAdministrationTests` (39 cases); unit `ProductRequestTests` (+ 14 cases), `EmailComposerTests` (+ 3 and two message types in the theory); architecture `PublishedEntryConstructionTests` (ARC-07), `PublicationRedactionTests` (PRV-03: the log's account column), `DirectoryReadContractTests` (four answers); `DirectoryPublicDataTests` (TEN-01); `TestUsers.PlatformAdmin`, `.CatalogEditor`. FE: `experience-report-load.spec.ts`, `directory-api.service.spec.ts` (+ 1), `experience-report.spec.ts` (the product as an identity).

**Documents.** TESTING v159, ARCHITECTURE v145 (C233), SPEC v2.101 (§8.29, §8.30; R-ADM-02, R-CTR-04), `TECHNICAL.md` §5.3 (the endpoints until S81 exists, how to read the log), `docs/codebase/` (directory-domain §2.169, README, layout), SPRINT_08 and TASK_PROMPTS (the split, O-S8-5). No UX copy, Handoff or Figma mapping change (no screen); no `CLAUDE.md` change (F8); `TECH_DEBT` gets its new version at the end of the sprint — TD-43 stays open by decision 1 (a), its step-7 row „`MergeInto` has no caller“ closes with S8-22b.

## 3. Self-review (CLAUDE §6.7, §6.8)

With the checklist of `/engineering:code-review` on the whole diff.

| # | Finding | Sorting |
|---|---|---|
| R1 | Security: the group `/admin` requires the role for every endpoint mapped into it; antiforgery by the middleware on both changes; no rate limit — only the administrator calls them (SPEC §7.3 names none) | No finding |
| R2 | Privacy: no answer holds the requester; the log names the administrator only; log events name the request id, never an address or a user (PRV-11, PRV-04) | No finding |
| R3 | The identity read answers every stored product to a signed-in user, also one without a visible entry — as the identity matches (§8.22) already do; identity only | No finding |
| R4 | Correctness: two administrators deciding the same request — the state is a concurrency token, the losing save stores nothing (test) | No finding |
| R5 | N+1: one resolver query per listed request, at most 50, administrator only | **Won't fix** — bounded and stated in the code |
| R6 | An exception other than `EmailDeliveryException` while sending (a stored address MimeKit cannot parse) would answer 500 after the decision was saved | **Won't fix** — an account's address was checked when it was registered; the decision is stored and logged either way |
| R7 | First full test run: two assertions of my own unit tests (HTML-encoded link; the theory expected a link in every message) and the PRV-03 scan, which lists every Directory property that names an account | **Fixed** — the tests; the log's `PerformedByUserId` joins `MayNameAnAccount` with its decision |
| R8 | TEN-06 is tested through the test authentication handler, not through a real cookie session | **Won't fix** — the role claims of a real session are `CookieSessionTests` (V425) |
| R10 | First full integration run: the API-01 scan (`ProblemDetailsTests`) sends every write endpoint an invalid route value as a Moderator and expects 400 `validation`; the two changes had `{id:guid}` (404) and answer only a PlatformAdmin | **Fixed** — `{id}` without a constraint, like every write endpoint; the scan calls the paths below `/api/v1/admin/` as PlatformAdmin |
| R9 | „Abbrechen“ and the path on S51 lead to S41, which does not exist for a product without an entry | **Fixed** by owner decision P1 (a): `hasPage` in the identity read; S51 links to S41 only with a page, else to S40 (the product in the path is text) |
| R11 | CI, first run: `6. E2E + a11y (mobile-safari)` failed in J3 at the sign-in — before S51, so before anything this task changed; `main` failed the same way at 11ef875c (webkit). For a moment both H1 (S41 and S01) are in `main`, and the strict `heading(page)` fails at once | **Fixed** in the test: the heading by its name (TESTING V633). Whether the two pages should overlap for a frame is not this task's (P7) |
| R12 | `main` moved (S8-19, #559) and took TESTING v158, SPEC v2.100 and codebase §2.168 | Merged; this task renumbered to TESTING v159 (V626 – V633), SPEC v2.101, §2.169; no code conflict |

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `dotnet format ProcureAccess.sln --verify-no-changes` | ✅ |
| 2 | `dotnet build ProcureAccess.sln -warnaserror …` | ✅ 0 warnings |
| 3 | Unit (1 346), Architecture (84) | ✅ |
| 4 | Integration | first full run: 3 302 tests of the solution, 4 failed (R7, R10) — fixed; second full run ✅ 3 302 of 3 302 (unit, architecture, integration) |
| 5 | Client: `ng test` of `features/directory` (209), `npm run lint` | ✅ |
| 6 | `check-invariants`, `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images` | ✅ |
| 7 | `reuse lint` (Docker) | ✅ 2 154 / 2 154 |
| 8 | `dotnet ef migrations has-pending-model-changes` | through `DirectoryMigrationTests` (OPS-03) |
| 9 | E2E | **left to CI** — another stack ran locally; no new case, J3 and the S51 reflow case read the new endpoint |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | ~~S51 of a product without an entry links to S41~~ | **Decided (a) and built** (R9) |
| P2 | **Account deletion and export (S8-24):** the log keeps the id of an administrator whose account is deleted, as the request keeps its requester's | S8-24 decides both rows together; the log row should stay (it is the audit trail) |
| P3 | The e-mail of a decision is not sent again after a failure (`requesterNotified: false`) | S8-23 shows it; a resend only if the pilot asks |
| P4 | The list has no paging beyond `total` and the 50 oldest | enough while the owner decides them one by one |
| P5 | A request for a product that is listed already can only be rejected with a reason; accept with a link to the existing product (plan option 3 (b)) needs a text on S81 | after pilot feedback |
| P6 | S8-22b: merge endpoint, folding, redirect, seeder — decisions 4 (a), 5 (a) are taken | next session |
| P7 | During the change from S41 to the sign-in, WebKit shows both pages' H1 in `main` for a moment (R11) | look at it with the next task that touches the login outlet; no user-visible defect seen |
