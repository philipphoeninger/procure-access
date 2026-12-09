# S8-17a — Flow E on the server: a vendor or auditor publishes and republishes

> **Sprint:** 08 · **Task:** S8-17, part a (of 4 points) · **Issues:** none
> **Requirements / invariants:** R-VEN-01 – R-VEN-05 and R-VEN-07 (server), the submit of R-VEN-06; **PUB-05**, **PUB-08** → `active`; Flow E parts of PUB-02, PUB-04, PUB-06, PUB-07, PUB-11, PUB-12, PUB-14, PUB-15, MOD-06, CAT-15, ARC-07; cases for SEC-10, API-05, PRV-03, PRV-04, PRV-08, SIG-03
> **Status:** done — pull request #552 open (2026-12-09)
> **Scope:** `POST /api/v1/directory/vendor-publications` and `PUT …/vendor-publications/{entryId}` — the test result of a vendor or auditor profile through `PublishedEntryFactory`, with its rate limit and the problem type `profile-kind`. **Not in part a (S8-17b):** the preview endpoint that returns the real entry-card projection without storing. **No EF migration**, no new package, project or project reference, no UI string, no client change.
> **Owner decisions (2026-12-09, on the plan — „go on with your recommendations“):** **split** into S8-17a and S8-17b · **1 (a)** `productIdentity` is `{ softwareProductId }` or `{ name, vendor, website }`; a product of the directory keeps its stored vendor and website; the `PUT` does not read the member · **2 (a)** a profile of another kind answers 403 with the new problem type `profile-kind`, without a client text · **3 (a)** `consent.confirmed: true` is required and not stored — no migration · **4 (a)** a missing or incomplete consent is a 400 `validation` with field errors; `consentedAt` is a day, stored as its start in `App:TimeZone` · **5 (a)** product parts without an assessment are refused (400 at `scope`) · **6 (a)** the preview (part b) takes the body without `consent` and `clientRequestId`, has no rate limit of its own, and its entry `id` is the entry's for a republication and all zeros for a new one · the product parts of a version are not stored: S55's update mode derives them (P2)

## 0. Plan (written before the code)

- **Starting point:** `main` at 9b0bf019 (S8-13b, S8-15b merged). The factory holds every rule of Flow E; `PublicationConsent` is stored since S7-21; `EntryRowLock`, the resolver, the catalog contracts and the profile contracts exist. Missing: the write path, its endpoints, the body checks, the rate limit, the preview. SPEC §8 had no contract for it.
- **Endpoints and service:** `POST` and `PUT /directory/vendor-publications`, `VendorPublicationService` as the third caller of the factory and the second of `Create`; republication in a transaction with the entry's row lock.
- **Catalog:** the existing contracts — `ICatalogFilterCheck` for the context, `ICatalogSelectionResolver` with `ScopeRatings.ScopeCriterionOf` for the scope.
- **Invariants:** PUB-05 and PUB-08 flip; Flow E parts of the others above.
- **Migration:** none (with decision 3 (a)).
- **Sessions:** more than one — split proposed and taken.

**Deviations from the plan.** (1) The plan did not name the evidence's member names: they are the Workspace's (`testedBy`, not the `testedByName` of the sketch in ARCHITECTURE §7.2), with tester and date required as there (F5). (2) `ICatalogFilterCheck` did not say which release it applied; its result gained `ActiveReleaseVersion` — one property, no new contract (F3). (3) The plan answered a withdrawn entry with 409 `entry-withdrawn` for everyone; for another profile than the entry's it is 404, because a withdrawn entry is shown to nobody else (SPEC §8.21). (4) Control characters are refused in every one-line text, a U+0000 in a note (R2). (5) The 403 `profile-kind` is answered before the field errors, not among them: it is about the caller, not the form.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | **No contract in SPEC §8** for the vendor publication; ARCHITECTURE §7.2 sketches `productIdentity: { existingId } | { name, vendor, website }`, Flow B as built says `softwareProductId` | Asked; **decision 1 (a)**; SPEC §8.26 written as built |
| F2 | PUB-08 says „rejected (403)“ for a profile of another kind; SPEC §8.6 had no problem type for it | **Decision 2 (a):** `profile-kind` |
| F3 | No catalog contract names the active release without resolving something; `ICatalogFilterCheck` reads it for its exclusions | `CatalogFilterCheckResult.ActiveReleaseVersion` (init property; the three other callers are untouched) |
| F4 | `ICatalogFilterCheck` and `ICatalogSelectionResolver` take **one** use case (S10 selects one); Flow E states 0..n | The service asks once per stated use case; the scope is resolved without one, and once more per use case because a use case may exclude a product part (MiniCatalog: HR → Video) |
| F5 | SPEC and UX copy do not say which evidence fields are required on S55; `vendor.step2.version` and `.url` carry „(optional)“, tester and date do not; the Workspace requires both (R-CAN-05) | Tester and date required, as in the Workspace; recorded as SPEC v2.94-6 |
| F6 | `PublicationConsent` has four columns; the task names five things („… how, confirmation“) | **Decision 3 (a):** the confirmation is checked, not stored |
| F7 | PUB-08: „missing → field errors“; Flow D answers a missing consent with 422 `consent-required` | **Decision 4 (a):** 400 with field errors |
| F8 | R-VEN-04 does not say what product parts without any assessment mean | **Decision 5 (a):** refused |
| F9 | A version does not store the product parts of its scope, and R-VEN-07 wants S55 „prefilled except consent“ | No migration: the client derives them from the stored criteria (P2) |
| F10 | SPEC §7.3 lists „Workspace publication, vendor publication · user · 20 per hour“ in one row | Its own policy `VendorPublication`, one window for `POST` and `PUT` |
| F11 | PUB-05 (`planned`) also has two Flow B clauses, proven since S8-10 and S8-11 by tests without its tag | Tagged there (V588) |
| F12 | The factory's `CheckRepublication` already answers another profile and a withdrawn entry, after its replay lookup | The service does not check them a second time: a request sent again still replays |

## 2. Changes

**Directory** (`VendorPublications/`)
- `VendorPublicationContracts.cs`: the body records (unknown members refused) and `VendorPublicationResponse`.
- `VendorPublicationInput.cs`: `VendorPublicationBodyReader.Read(body, republishing, today, timeZone)` — the field checks of SPEC §7.2 and §8.26 — and `RequestHashOf`.
- `VendorPublicationService.cs`: `AskCatalogAsync` (context, procedures, scope), `PublishNewAsync` (product through `ResolveAsync` or `Create`), `RepublishAsync` (transaction, row lock), `OutcomeOf` for the factory's refusals.
- `VendorPublicationEndpoints.cs`: both endpoints on one handler; `DirectoryModule` registers and maps them.
- `Contribution/ContributionInput.cs`: `ContributionBodyReader.TryReadLevel`, so both readers share the level names.

**Catalog:** `CatalogFilterCheckResult.ActiveReleaseVersion`, set by `CatalogFilterCheck`.

**Platform and settings:** `ProblemTypes.ProfileKind`; `RateLimitPolicies.VendorPublication` in `UserPolicies`; `appsettings.json` — `RateLimits:VendorPublication` 20 per `01:00:00`; relaxed in the integration host and `docker-compose.e2e.yml`. No line in `.env.example`: no deployment must set it.

**Answers of the endpoints**

| Case | Answer |
|---|---|
| Published, or the same request again | 200 `{ softwareProductId, entryId, versionNumber, publishedAt }` |
| The caller's own profile is no vendor's or auditor's | 403 `profile-kind` |
| A field missing, too long or malformed; a profile that is missing, unknown or not the caller's; an unknown member; a consent that is missing or incomplete; a key the catalog does not know; a product that is not in the directory; an assessment outside the scope or with a level it does not allow; product parts without an assessment | 400 `validation` with field errors |
| A value the active release excludes, and nothing else wrong | 400 `selection-excluded` |
| Nothing wrong but assessments without product parts | 422 `validation`, field error `scope.productPartIds` |
| Address not confirmed | 403 `email-unconfirmed` |
| No catalog release active; `PUT`: the entry does not exist, is no vendor publication, or is withdrawn and of another profile | 404 `not-found` |
| `PUT`: another profile · a withdrawn entry · the entry is locked | 409 `profile-mismatch` · `entry-withdrawn` · `conflict` (`editorDisplayName: null`) |
| The request id used for another request | 409 `request-conflict` |
| Limit + 1 | 429 `rate-limit` |

**Tests:** see TESTING V586 – V597. Unit: `VendorPublicationBodyReaderTests` (21). Integration: `VendorPublicationTests` (87 cases), one case and the defaults in `RateLimitTests`, the PUB-05 tags in `CandidatePublicationTests`. Architecture: the callers in `PublishedEntryConstructionTests`, `VendorPublicationResponse` in the `Answers` of `DirectoryReadContractTests`.

**Documents:** TESTING v152 (v150 deleted), ARCHITECTURE v141 with C229 (v139 deleted), SPEC v2.94 with §8.26, `docs/codebase/` (directory-domain §2.162, README, layout), the Handoff's source lines, SPRINT_08 and TASK_PROMPTS (the split, the decisions). TECHNICAL: nothing — the new limit is one more of `RateLimits`, which it names with SPEC §7.3. CLAUDE.md: no new rule.

**Duties of TECH_DEBT §5 „Duties of the step-6 write paths“ met for Flow E:** `ResolveAsync` and `Create` are called, so ARC-07 counts its three services and two creators; the scope with its allowed levels comes from the catalog through `ScopeRatings.ScopeCriterionOf`; the factory's refusals are mapped to fields and problem types, `RequestConflict` to 409, every other rule thrown; the row lock for the republication; nothing saved after a result other than `Published`; the Flow E parts of PUB-06, PUB-11, PUB-15 and CAT-15; a PUB-04 test of its own; a SEC-10 case; the answer type in the read contract tests.

## 3. Self-review (CLAUDE §6.7, §6.8)

Checklist and `/engineering:code-review` on the whole diff.

| # | Finding | Sorting |
|---|---|---|
| R1 | The catalog is asked once per stated use case, and the list of use cases in a body has no limit: a body with thousands of invented keys would ask thousands of times | **Fixed:** the loop stops at the first unknown key (the body is refused anyway); the known use cases are as few as the catalog has |
| R2 | A U+0000 in a text reaches PostgreSQL as an error 22021 and answers 500 | **Fixed** for this path: no control character in a one-line text, no U+0000 in a note. Flow D's texts have the same gap (P5) |
| R3 | A repeated request whose context or assessments are no longer accepted — because another catalog release was activated between the two sendings — is refused with 400 instead of answering the first 200 again: the catalog is asked before the factory looks for the earlier request | **Follow-up** (S8-13 P5, unchanged): one change for all three paths in S8-26; it can happen only around `catalog activate` |
| R4 | `PUT` tells a signed-in vendor or auditor that an entry of another profile exists (409 `profile-mismatch`) | **Won't fix:** the entry is public. For a withdrawn entry the answer is 404. An entry a moderator restricted (step 7) would be told too — P6 |
| R5 | „No catalog release active“ answers 404 `not-found` | **Won't fix:** as Flow D and the criteria endpoint |
| R6 | An inactive use case is accepted (`ICatalogFilterCheck` knows it as a stored key) | **Won't fix now** (P7): the directory's filter accepts it too; whether a new statement may name one is a product question |
| R7 | The number of evidences and assessments in a body has no limit of its own | **Won't fix now:** a procedure once, a criterion once and only inside the scope, so both are bounded by the catalog; „other“ and „own“ evidences are bounded by the request size and 20 requests per hour (S8-13 P6 covers the SPEC side) |
| R8 | The 422 has the problem type `validation`, which elsewhere comes with 400 | **Won't fix:** PUB-14 names the status, and the body is that of a validation problem, so `FORM_SHOWS_FIELD_ERRORS` shows it; noted for S8-19 (P3) |
| R9 | The ARC-07 scan took `publications.PublishAsync(` in the endpoint for a call of the factory (as in S8-13 R1) | **Fixed:** the service method is `SubmitAsync` |
| R10 | A consent dated `0001-01-01` has no start in a zone east of UTC: `AppTimeZone.StartOf` threw, a 500 | **Fixed:** a field error at `consent.consentedAt`, with a unit test |

Security: antiforgery by the middleware, the confirmed-address policy, the profile check with one answer for foreign profiles, the kind check on the caller's own profile, no organisation read, only `https` links stored, nothing logged by the new code, no user id in the `directory` schema and no consent value in any read (tests). Queries: the catalog (1 + n use cases, bounded by the catalog), one product lookup or none, for a republication one entry read and the row lock, the factory's reads and one save, one read for the answer — no loop over rows. Accessibility: no screen.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | no changes |
| Unit | 1 322 passed |
| Architecture | 84 passed |
| Integration (whole suite, Testcontainers) | 1 809 passed |
| `node scripts/check-invariants.mjs` (TESTING v152) | passed |
| `node scripts/check-figma-links.mjs`, `check-i18n.mjs`, `check-base-images.mjs`, `check-api-notices.mjs` | passed |
| `reuse lint` (Docker image) | compliant |
| Client tests, client lint | not run: no client file changed |
| E2E | left to CI: no screen and no E2E test in this part; only the relaxed limit in `docker-compose.e2e.yml` |

## 5. Open points

| # | Point | For |
|---|---|---|
| P1 | **S8-17b:** `POST /directory/vendor-publications/preview` — the body without `consent` and `clientRequestId`, the same reading and catalog checks, entry and version built in memory by `PublishedEntryFactory.Build` and projected by the product page's `ToEntry`, nothing saved or tracked, no rate limit of its own, the entry `id` all zeros for a new entry (decision 6 (a)); R-VEN-06 | S8-17b |
| P2 | **Prefill of the update mode (R-VEN-07).** A version stores no product parts. S55 reads the current version from `GET /directory/entries/{id}` and takes as product parts those of the stored criteria (`GET /catalog/criteria` names each criterion's part). A part that was selected but has no criterion for the app types is not found again — it changes nothing in the scope. If the parts are to be stored instead, that is a Directory migration and a field of the request | S8-20; owner if stored |
| P3 | For the client: only vendor and auditor profiles in the chooser, S50 otherwise (403 `profile-kind` means the same); step 3 from `GET /catalog/criteria` with app types and product parts, only assessed criteria sent, the always-selected part always sent; the 422 carries a `validation` body; evidence members as in S34a; a new `clientRequestId` per form instance; 409 `entry-withdrawn` → `vendor.error.withdrawn`, 409 `profile-mismatch` → `publish.error.profileMismatch`, 409 `conflict` → send again | S8-19, S8-20 |
| P4 | Vendor of a new product is required, its website optional; a product of the directory keeps its stored vendor and website, so step 1 shows them read-only (or not at all) once a match is chosen. The UX copy has no text for that state | S8-19 (stop there if a key is needed) |
| P5 | R2 for Flow D: a U+0000 in the narrative, the two context texts or a note of an experience report answers 500. Proposal: the same check in `ContributionBodyReader` | proposed issue, or S8-26 |
| P6 | R4: once moderation can restrict an entry (step 7), decide what a republication of it answers to another profile | step 7 |
| P7 | R6: may a new statement name an inactive use case? | Owner / S8-26 |
| P8 | S8-26: a test that runs Flows B and E side by side on the same product input (PUB-07 „same candidates“) and the shared scope contract per path (V597) | S8-26 |
