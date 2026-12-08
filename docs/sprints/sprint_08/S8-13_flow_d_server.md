# S8-13a — Flow D on the server: the experience report

> **Sprint:** 08 · **Task:** S8-13, part a (of 3 points) · **Issues:** none
> **Requirements / invariants:** R-CTR-02, R-CTR-03 and the first half of R-CTR-04 (server); **PUB-03**, **PUB-16**, **PRV-09** → `active`; Flow D cases for PUB-04, PUB-06, CAT-15, ARC-07, SEC-10, API-05, PRV-03, PRV-04, PRV-10, SIG-06, SIG-12
> **Status:** done — pull request #548 open (2026-12-08)
> **Scope:** `POST /api/v1/directory/products/{id}/contributions` — the experience report through `PublishedEntryFactory`, with its two rate limits, the consent-text setting and the catalog contract for the criteria a report may assess. **Not in part a (S8-13b):** the product request (S52: entity, Directory migration, endpoint, its rate limit) and the read `GET …/contribution-criteria` that serves the offered criteria to S51. **No EF migration**, no new package, project or project reference, no UI string, no client change.
> **Owner decisions (2026-12-08, on the plan):** **O-S8-10** a report is never updated — withdrawn and written anew —, earlier versions are shown nowhere · **1 (a)** the same profile may publish a second report about the same product · **3 (a)** the server accepts only the 🔧 configured version of the consent text · **4 (a)** the read of the offered criteria belongs to S8-13 (part b) · **5 (a)** the product request needs a confirmed address (part b) · **6 (a)** split into S8-13a and S8-13b · the new problem type `consent-required` and the 404 for an unknown product as planned. **Decision 2 — who a product request names, the user or a profile — is open** (discussion started; needed for S8-13b only).

## 0. Plan (written before the code)

- **Starting point:** `main` at e0967794 (S8-11, S8-12, S8-14b merged). The factory already holds every rule of Flow D; `ExperienceReport`, the purge and the read side exist. Missing: the write path, the scope of a report from the catalog, the product request, both rate limits. O-S8-10 had only a proposal.
- **Endpoint and service:** `POST /directory/products/{id}/contributions`, `ContributionService` as the second caller of the factory; the product only through `ResolveAsync`.
- **Catalog:** a small new contract for „the requirement criteria of the stated app types across all product parts“ — `ICatalogSelectionResolver` demands a complete selection.
- **Rate limit:** hourly as a user policy on the endpoint, daily as a keyed policy on the user id.
- **Invariants:** PUB-03, PUB-16, PRV-09 flip; cases for PUB-04, PUB-06, CAT-15, ARC-07, SEC-10, API-05, SIG-06.
- **Migration:** one in Directory for the product request; none for the report.
- **Sessions:** more than one — split proposed and taken (decision 6 (a)).

**Deviations from the plan.** (1) The plan listed TEN-01 and OPS-03 cases; both belong to the new entity and migration of the product request and move to part b. (2) Without consent *and* with other field errors the answer is one 400 that lists `consent` with them (API-02: a form shows all its errors at once); the 422 `consent-required` is the answer when the consent is the only thing missing. (3) The daily limit counts the requests whose body is in order, not every request: the hourly one already counts every request, and a typing mistake should not cost one of 20 reports. (4) The service method is `ContributeAsync`, not `PublishAsync`: the ARC-07 scan counts every `.PublishAsync(` call in the module as a call of the factory.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | **Owner decision missing.** The task prompt carried the placeholder of O-S8-10; SPRINT_08 had only the proposal | Asked; decided as proposed, with decision 1 (a) |
| F2 | **Contradiction (part b).** ARCHITECTURE §5.5 names `RequestedByContributorProfileId` on `ProductIdentityRequest`; the UX copy of S52 has no profile field, the task says „the requester“, and S8-22 must mail the requester | Stopped for part b; **decision 2 open** (P1) |
| F3 | `ICatalogSelectionResolver` requires an app type and the always-selected parts and applies the exclusions; `ICatalogFilterCheck` validates keys only. No contract answers „requirement criteria of these app types across all product parts“ or names the active release | New `ICatalogReportCriteria` on `CriteriaResolver.ResolveCriteria` with every product part selected — the code of S11, no second rule |
| F4 | SPEC §7.3: „Experience report · user · 5 per hour, 20 per day“ — two windows; an endpoint carries one policy of the middleware | `ExperienceReport` in `UserPolicies`, `ExperienceReportDaily` in `KeyedPolicies` with the user's id as the key |
| F5 | PRV-09 says „422 (field error)“; SPEC §8.6 had no type for it | New problem type `consent-required` (plan accepted) |
| F6 | Which consent-text versions a server accepts was said nowhere; the seeder stores `2026-1` | 🔧 `Directory:Contribution:ConsentTextVersion`, **decision 3 (a)** |
| F7 | No endpoint serves S51 the criteria the server will accept | **Decision 4 (a)**: `GET …/contribution-criteria` in part b, from the same contract |
| F8 | `contribute.report.*` is not yet an area of `check-i18n.mjs` (only `contribute.report.typeNote`), so the client has no text for the new problem type | The entry in `PROBLEM_TYPE_KEYS` comes with S51 (P3) |
| F9 | The factory checks its rules before it looks for an earlier request with the same id | See P5 |
| F10 | `PublishedEntryConstructionTests` (ARC-07) lists the callers of the factory and of `Create` in one list | Two lists now: `ContributionService` calls the factory and must never call `Create` (PUB-03) |

## 2. Changes

**Catalog**
- `Catalog.Contracts/ICatalogReportCriteria.cs`: `GetAsync(appTypeKeys)` → `CatalogReportCriteria { ReleaseVersion, Criteria[{ RevisionId, Key, AllowedRatings }] }`, `null` without an active release.
- `Catalog/Criteria/CatalogReportCriteriaReader.cs`: the stated app types (or all of them) with every product part and no test procedure through `CriteriaResolver.ResolveCriteria`; without a statement every level. Registered in `CatalogModule`.

**Directory** (`Contribution/`)
- `ContributionContracts.cs`: body records (unknown members refused) and `ContributionResponse`.
- `ContributionInput.cs`: `ContributionBodyReader.Read` (field checks, levels by the names of the read side, never `unknown`) and `RequestHashOf`.
- `ContributionSettings.cs`: 🔧 `Directory:Contribution:ConsentTextVersion`, validated at startup.
- `ContributionService.cs`: app types → criteria and release → product → factory; `FieldErrorsOf` for the factory's assessment rules.
- `ContributionEndpoint.cs`: the endpoint; `DirectoryModule` registers and maps it.

**Platform and settings:** `ProblemTypes.ConsentRequired`; `RateLimitPolicies.ExperienceReport` (`UserPolicies`) and `ExperienceReportDaily` (`KeyedPolicies`); `appsettings.json` — `RateLimits:ExperienceReport` 5 per `01:00:00`, `RateLimits:ExperienceReportDaily` 20 per `1.00:00:00`, `Directory:Contribution:ConsentTextVersion` `2026-1`; both limits relaxed in the integration host and `docker-compose.e2e.yml`. No line in `.env.example` or the compose `environment`: no deployment has to set any of them.

**Answers of the endpoint**

| Case | Answer |
|---|---|
| Published, or the same request again | 200 `{ softwareProductId, entryId, versionNumber, publishedAt }` |
| A field missing, too long or malformed; a profile that is missing, unknown or not the caller's; an unknown member; a consent to another text version; an unknown app type; an assessment the catalog does not offer | 400 `validation` with field errors |
| Nothing wrong but no `consent.given: true` | 422 `consent-required`, field error `consent` |
| Address not confirmed | 403 `email-unconfirmed` |
| Product not in the directory; no catalog release active | 404 `not-found` |
| The request id used for another request | 409 `request-conflict` |
| Limit + 1 | 429 `rate-limit`, `retryAfterMinutes` 60 or 1 440 |

**Tests:** see TESTING V558 – V566. Unit: `CatalogReportCriteriaReaderTests`, `ContributionBodyReaderTests`. Integration: `ContributionEndpointTests` (56 cases), two cases and the defaults in `RateLimitTests`. Architecture: the callers in `PublishedEntryConstructionTests`, `ContributionResponse` in the `Answers` of `DirectoryReadContractTests`.

**Documents:** TESTING v148 (v146 deleted), ARCHITECTURE v139 with C227 (v137 deleted), SPEC v2.91 with §8.23, `docs/codebase/` (directory-domain §2.158, README, layout), TECHNICAL (the new setting), the Handoff's source lines, SPRINT_08 and TASK_PROMPTS (O-S8-10, the split).

**Duties of TECH_DEBT §5 „Duties of the step-6 write paths“ met for Flow D:** the scope with its allowed ratings resolved from the catalog; the request hash computed by the write path; the refusals of the factory mapped to fields, every other rule thrown; nothing saved after a result other than `Published`; a PUB-04 test of its own; a SEC-10 case; the endpoint in the answer list of the read contract tests.

## 3. Self-review (CLAUDE §6.7, §6.8)

Checklist and `/engineering:code-review` on the whole diff.

| # | Finding | Sorting |
|---|---|---|
| R1 | The ARC-07 scan took `contributions.PublishAsync(` in the endpoint for a call of the factory | **Fixed:** the service method is `ContributeAsync` |
| R2 | A test of mine ordered rows by a nullable column and assumed NULL first | **Fixed** (test only) |
| R3 | A weak assertion compared revision ids of unsaved entities (all 0) | **Fixed:** removed; the ids are checked through the endpoint |
| R4 | A repeated request whose assessments are no longer offered — because another catalog release was activated between the two sendings — is refused with 400 instead of answering the first 200 again: the factory checks its rules before it looks for the earlier request | **Follow-up** (P5): needs a change of the shared factory or a second lookup; it can happen only around `catalog activate` |
| R5 | The number of assessments in a body has no limit of its own; a duplicate or a criterion that is not offered is refused, so at most the offered criteria are stored | **Won't fix now** (P6): signed in, confirmed, 5 requests per hour, bounded by the request size; SPEC §7.2 names no limit |
| R6 | „No catalog release active“ answers 404 `not-found`, which a client shows as a missing page | **Won't fix:** as the criteria endpoint does; an installation without an active release has no directory to report on |
| R7 | The refusal of another consent-text version names the configured version in its message | **Won't fix:** the version is the client's own constant, not a secret |
| R8 | The daily limiter keeps one in-memory counter per user and day, like the address counters of sign-in and reset | **Won't fix:** the existing design of `KeyedRateLimiter`; lost at a restart like every limit |

Security: antiforgery by the middleware, the confirmed-address policy, the profile check with one answer, no organisation read, nothing logged by the new code, no user id in the `directory` schema (test). Queries: one catalog read from the cache, one product lookup, the factory's two reads and one save, one read for the answer — no loop over rows. Accessibility: no screen.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | no changes |
| Unit | 1 285 passed |
| Architecture | 84 passed |
| Integration (whole suite, Testcontainers) | 1 690 passed |
| `node scripts/check-invariants.mjs` (TESTING v148) | passed |
| `node scripts/check-figma-links.mjs`, `check-i18n.mjs`, `check-base-images.mjs`, `check-api-notices.mjs` | passed |
| `reuse lint` (Docker image) | compliant |
| Client tests, client lint | not run: no client file changed |
| E2E | left to CI: no screen and no E2E test in this part; only the two relaxed limits in `docker-compose.e2e.yml` |

## 5. Open points

| # | Point | For |
|---|---|---|
| P1 | **Owner decision 2: who a product request names.** (a) the user's id in the non-public request row — S52 stays as the UX copy has it; costs an ARCHITECTURE change, an exception in the PRV-03 reflection test and deletion and export duties for S8-24. (b) the profile id, as ARCHITECTURE §5.5 says — the Directory stays free of user ids; costs a profile chooser on S52 (possibly one new UX key) and an IdentityAccess contract that mails the user behind a profile. The author leans mildly to (a) only because a chooser without a visible effect is an odd question; (b) is the sounder data model | Owner, before S8-13b |
| P2 | **S8-13b:** the product request (entity, Directory migration `AddProductIdentityRequests`, `POST /directory/product-identity-requests`, confirmed address, `RateLimits:ProductIdentityRequest` 5 per day, TEN-01 and OPS-03 cases) and `GET /directory/contribution-criteria?appTypeIds[]=` from `ICatalogReportCriteria`, which then also carries number, titles and product part. S8-17 waits for the Directory migration branch | S8-13b |
| P3 | The client's entry `consent-required` → `contribute.report.consent.error` in `PROBLEM_TYPE_KEYS`, with the area `contribute.report` in `check-i18n.mjs`; a constant for the consent-text version beside the text; a new `clientRequestId` per form instance | S8-16 |
| P4 | A profile of any kind may publish a report, also a vendor's about its own product (as Flow B, S8-10 decision 3 (a)); the report shows the profile's kind. Whether that needs a rule is a product question | Owner / S8-26 |
| P5 | R4: a repeated request across a catalog activation. Proposal: the factory looks for the earlier request before it checks the rules of the new one — one change for all three paths | S8-26 (contracts across the write paths) |
| P6 | R5: a limit for the number of assessments of a report (proposal: SPEC §7.2 „at most the number of criteria of the release“, as for the anonymous export) | S8-26 or SPEC |
| P7 | When the ⚖️ consent wording changes, the setting and the client's constant change in the same release; reports keep the version they were given under. Whether older reports need anything then is the legal review's question | Legal review |
| P8 | #526 (no limit on creating profiles) still stands; a report needs a profile, so the report limits do not bound it | Issue #526 |
