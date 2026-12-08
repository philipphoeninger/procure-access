# S8-13b — Flow D on the server: the product request and the criteria a report may assess

> **Sprint:** 08 · **Task:** S8-13, part b (of 3 points) · **Issues:** none
> **Requirements / invariants:** R-CTR-04 (server) and the server source of R-CTR-03; no invariant changes status — **PUB-03** gains the product request, **CAT-15** the read of a report's criteria and its agreement with the report endpoint, **PRV-03** its one named exception; cases for PUB-04, SEC-10, API-05, PRV-04, TEN-01, OPS-03
> **Status:** done — pull request #549 open (2026-12-09)
> **Scope:** `POST /api/v1/directory/product-identity-requests` with the entity `ProductIdentityRequest`, its Directory migration and its rate limit; `GET /api/v1/directory/contribution-criteria`. Part a (the experience report): `docs/sprints/sprint_08/S8-13_flow_d_server.md`, PR #548, merged. **Not in this task:** S81's list, accept, reject and the e-mails (S8-22); the account deletion and the export of step 6 (S8-24); S51 and S52 (S8-16). **One EF migration** (Directory: `AddProductIdentityRequests`); no new package, project or project reference, no UI string, no client change.
> **Owner decisions:** from the plan of S8-13 (2026-12-08): **2 (a)** a product request names the account that asked, not a contributor profile (taken 2026-12-09 after the discussion) · **4 (a)** the read of the offered criteria belongs to S8-13 · **5 (a)** the request needs a confirmed address. On the plan of this part (2026-12-09): **1 (a)** the criteria read is for every signed-in user, never cached, without a rate limit of its own · **2 (a)** the same proposal sent twice is stored twice.

## 0. Plan (written before the code)

- **Starting point:** `main` at 5ca43a26 (S8-13a merged). `ICatalogReportCriteria` and `ContributionService` exist; `ProductIdentityRequest` does not (ARCHITECTURE: „follows in step 7“ — moved to step 6 by the sprint plan); SPEC §7.3 names the limit „5 per day“.
- **Product request:** entity, table, endpoint with `{ name, vendor, website? }`, confirmed address, 201 with the id and the 🔧 working days, `RateLimits:ProductIdentityRequest`.
- **Cost of decision 2 (a):** one named exception in the PRV-03 reflection test, an entry in `DirectoryPublicDataTests`, ARCHITECTURE §5.5 changed.
- **Criteria read:** `GET …/contribution-criteria?appTypeIds[]=` from the resolution the report endpoint uses; the contract gains number, titles and product part.
- **Invariants:** none flips; cases for PUB-03, SEC-10, API-05, TEN-01, PRV-03, OPS-03, CAT-15.
- **Migration:** one, Directory.
- **Sessions:** one.

**Deviations from the plan.** (1) The answer names the levels `allowedValues`, not `allowedRatings` as the catalog and the workspace do: the SIG-02 reflection test refuses a member named like a rating in any directory answer, and the rule is worth more than the same name in three places. (2) Name and vendor also refuse a control character, as the identity matches do (S8-14a): a U+0000 never reaches PostgreSQL.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | ARCHITECTURE §5.5 named `RequestedByContributorProfileId`; UX copy S52 has no profile field; S8-22 mails the requester (part a, F2) | **Decision 2 (a)**: `RequestedByUserId`; ARCHITECTURE C228 changes §5.5 |
| F2 | `PublicationRedactionTests` (PRV-03) fails for any Directory property that names a user | One named exception, `MayNameAnAccount`; the entity's properties pinned, so no profile, entry or product can join the row unnoticed |
| F3 | `DirectoryPublicDataTests` lists every Directory entity as public | The request is listed with its reason: not public, not tenant data. The list's name stays (P6) |
| F4 | UX copy: „Anbieter“ on S52 without „(optional)“; `SoftwareProduct.VendorName` may be null | The vendor of a request is required |
| F5 | No clientRequestId is planned for the request, and the form can be sent twice | **Decision S8-13b 2 (a)**: both stored |
| F6 | Which release is active must never be cached (CLAUDE §3); S51 is a signed-in page | **Decision S8-13b 1 (a)**: signed in, `no-store`, no limit |
| F7 | Accounts live in IdentityAccess; no foreign key crosses two contexts (ADR-014), and the account deletion does not know the Directory | The id stays on the request of a deleted account until S8-24 (P1) |
| F8 | SIG-02's reflection test scans every type in `Answers` | See deviation 1 |

## 2. Changes

**Catalog:** `CatalogReportCriterion` gains `Number`, `Title`, `PlainLanguageTitle`, `ProductPart` (`CatalogValueName` or null); `CatalogReportCriteriaReader` fills them.

**Directory**
- `Domain/ProductIdentityRequest.cs` with `ProductIdentityRequestState` (`Open` 1, `Accepted` 2, `Rejected` 3); `Persistence/Configurations/ProductIdentityRequestConfiguration.cs`; `DirectoryDbContext.ProductIdentityRequests`; migration `20261208231010_AddProductIdentityRequests` (`internal`): the table and two indexes, no foreign key.
- `Contribution/ProductRequestEndpoint.cs`: the endpoint, `Read` (field checks), `ProductRequestBody`, `ProductRequestResponse`, `ProductRequestSettings`.
- `Contribution/ContributionCriteriaEndpoint.cs`: the read and its two answer types.
- `Contribution/ContributionService.cs`: `OfferAsync` — app types, release and criteria in one place, used by the report (`ContributeAsync`) and by the read.
- `DirectoryModule`: registration and mapping.

**Platform and settings:** `RateLimitPolicies.ProductIdentityRequest` in `UserPolicies`; `appsettings.json` — `RateLimits:ProductIdentityRequest` 5 per `1.00:00:00`, `Directory:ProductRequests:ReviewWorkingDays` 5; the limit relaxed in the integration host and `docker-compose.e2e.yml`. No line in `.env.example` or the compose `environment`.

**Answers**

| Endpoint | Case | Answer |
|---|---|---|
| Product request | stored | 201 `{ id, reviewWorkingDays }` |
| | a field missing, too long or malformed; an unknown member | 400 `validation` |
| | address not confirmed | 403 `email-unconfirmed` |
| | limit + 1 | 429 `rate-limit` |
| Criteria read | signed in | 200 `{ release, criteria[] }`, `no-store` |
| | unknown app type | 400 `validation` at `appTypeIds[i]` |
| | no active release | 404 `not-found` |
| both | anonymous | 401 |

**Tests:** TESTING V567 – V573. Integration `ProductRequestAndCriteriaEndpointTests` (30 cases), one case and the default in `RateLimitTests`; unit `ProductRequestTests` and one more case in `CatalogReportCriteriaReaderTests`; architecture: the PRV-03 exception, two more `Answers`; `DirectoryPublicDataTests`.

**Documents:** TESTING v149 (v147 deleted), ARCHITECTURE v140 with C228 (v138 deleted), SPEC v2.92 with §8.24 and §8.25, `docs/codebase/` (directory-domain §2.159, README, layout), TECHNICAL (the new setting), the Handoff's source lines, SPRINT_08 and TASK_PROMPTS.

## 3. Self-review (CLAUDE §6.7, §6.8)

| # | Finding | Sorting |
|---|---|---|
| R1 | The answer member `allowedRatings` broke SIG-02's reflection test | **Fixed:** `allowedValues` (deviation 1) |
| R2 | The request of a deleted account keeps the account's id; nothing removes it yet | **Follow-up** (P1): S8-24 is the task for the account deletion and export of step 6; until then the id points at no account |
| R3 | The same proposal can be stored more than once | **Won't fix:** owner decision S8-13b 2 (a) |
| R4 | The criteria read has no rate limit | **Won't fix:** owner decision S8-13b 1 (a); signed in, answered from the cached release |
| R5 | A website with a host only by name (`https://localhost`) is accepted | **Won't fix:** as the candidate's website (S6-15); the address is shown to the PlatformAdmin, never fetched by the server |
| R6 | A part-a point still stands: a repeated report across a catalog activation is refused (S8-13a P5) | **Follow-up**, unchanged |

Security: antiforgery by the middleware, the confirmed-address policy, unknown members refused, no logging added, the account id in no answer and no public read (test). The website is stored and never requested by the server (no SSRF). Queries: the request is one insert; the read is the cached release plus the filter values. Accessibility: no screen.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | no changes |
| Unit | 1 301 passed |
| Architecture | 84 passed |
| Integration (whole suite, Testcontainers) | 1 721 passed |
| `node scripts/check-invariants.mjs` (TESTING v149) | passed |
| `check-figma-links.mjs`, `check-i18n.mjs`, `check-base-images.mjs`, `check-api-notices.mjs` | passed |
| `reuse lint` (Docker image) | compliant |
| Client tests, client lint | not run: no client file changed |
| E2E | left to CI: no screen and no E2E test in this part; the migration runs at the start of the E2E stack |

## 5. Open points

| # | Point | For |
|---|---|---|
| P1 | **Account deletion and export.** Deleting an account must delete its product requests or remove the account from them, and the export must list them; the Directory has no part in either yet. Until then a deleted account leaves its id on its requests. Proposal: delete the open ones, keep the decided ones without the id | S8-24 |
| P2 | S81: the list of open requests, accept (a product through `ProductIdentityResolver.Create` — a third caller for ARC-07 —, with the fields of the decision), reject with reason, the two e-mails to `RequestedByUserId` through an IdentityAccess contract, the stored administration log (O-S8-5) | S8-22 |
| P3 | S52 sends the three fields and shows `contribute.productRequest.sent` with `reviewWorkingDays`; S51 builds its K6 list from the criteria read, grouped by `productPart`, and asks again when the app types change. Whether a criterion without a product part needs a group heading of its own is a UX copy question | S8-16 |
| P4 | The request does not look for a product of the same name that already exists; S52's intro sends the user there after a search. The PlatformAdmin sees the matches on S81 | S8-22 |
| P5 | The limit of 5 requests per day and the missing check for a repeated proposal are 🔧 defaults to look at with the first real requests | pilot |
| P6 | `DirectoryPublicDataTests.PublicEntities` now holds two entities that are not public (the consent record, the product request); the name of the list says otherwise | a later tidy-up, no behaviour |
| P7 | The open points of part a stand: P3 (client entry `consent-required`), P4 (profile kinds), P5 (replay across a catalog activation), P6 (limit of assessments), P7 (consent wording) | as named there |
