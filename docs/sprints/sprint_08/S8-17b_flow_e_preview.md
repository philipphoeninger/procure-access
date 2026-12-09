# S8-17b — Flow E on the server: the preview of the entry card

> **Sprint:** 08 · **Task:** S8-17, part b (of 4 points) · **Issues:** none
> **Requirements / invariants:** R-VEN-06 (server; the preview); no invariant changes status; cases for SIG-03, PUB-05, PUB-08, PUB-11, PUB-14, PUB-15, MOD-06, PRV-08, SEC-10, API-05
> **Status:** done — pull request #553 open (2026-12-10)
> **Scope:** `POST /api/v1/directory/vendor-publications/preview` and `POST …/vendor-publications/{entryId}/preview` — the entry card of the product page for a vendor publication that is not stored. **No EF migration**, no new package, project or project reference, no UI string, no client change. Part a (the publication and the republication) is `S8-17_flow_e_server.md`, merged with pull request #552.
> **Owner decisions:** none new. **S8-17 6 (a)** (2026-12-09, on the plan of part a): the preview takes the publication body without `consent` and `clientRequestId`, has no rate limit of its own, and its entry `id` is the entry's for a republication and all zeros for a new one.

## 0. Plan (written before the code)

- **Starting point:** `main` at e56894d4 (S8-17a merged, all CI stages green). `VendorPublicationService` reads, asks the catalog and publishes; `PublishedEntryFactory.Build` constructs entry and version from a request; `ProductPage.ToEntry` projects a stored entry. Missing: a way from a body to the card without storing.
- **Endpoints:** the two preview routes, with the checks and refusals of the publication.
- **Answer:** `{ product, entry }` with the product page's own types.
- **Invariants:** none flips; cases for PUB-14, PRV-08 and the read contract.
- **Tests:** the preview equals the card after publishing the same body; no row written; the update mode leaves the entry untouched.
- **Migration:** none. **Sessions:** one.

**Deviations from the plan.** (1) The plan named one preview route in its text for part a (`POST …/preview`); the update mode needs the entry, so there are two, as the publication has `POST` and `PUT`. (2) The id of a product that does not exist yet is all zeros too — decision 6 (a) named only the entry's. (3) The preview needs a confirmed address like the publication (F4).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | `ProductPage.ToEntry` is private and takes a stored entry with its loaded version; nothing in it reads the database | `ProductPage.PreviewEntryAsync(entry, version)`: looks up the profile and the catalog names as for a stored entry and calls the same `ToEntry` |
| F2 | `PublishedEntryFactory.Build` is `internal static` and needs a clock; `ProductIdentityResolver.Create` adds the new product to the context, which a later save in the same scope would store | `PublishedEntryFactory.Preview` (the factory's clock, `Build`, nothing added) and `ProductIdentityResolver.Preview` (the identity without `Add`). Construction stays in the factory (PUB-01); ARC-07's scan is untouched |
| F3 | `Build` calls `entry.ShowVersion(version)`: for an update it moves `CurrentVersionId` of the entry it is given | The entry of an update is read `AsNoTracking`; a test compares every row of the `directory` schema before and after |
| F4 | Nothing says who may preview. The preview writes nothing, but it is step 5 of a form whose submit needs a confirmed address and a vendor or auditor profile | The publication's gate (`ConfirmedEmail`, the profile checks): who cannot publish learns it here, and the answers of both are the same by construction |
| F5 | The reader and the factory require a request id and a consent; the preview's body has neither (decision 6 (a)) | The endpoint completes the body with a new id and a consent that names nothing; one reader for all four endpoints. Neither value is stored or answered (test) |
| F6 | The preview could take the entry's row lock to answer „busy“ like the publication | Not taken: a read-only request should not make a publication or a withdrawal fail with 409. A busy entry is answered when the publication is sent |

## 2. Changes

**Directory**
- `VendorPublications/VendorPublicationContracts.cs`: `VendorPublicationPreviewBody`, `VendorPublicationPreviewResponse(ProductReference, EntryResponse)`.
- `VendorPublications/VendorPublicationService.cs`: `PreviewAsync`; `RequestOf` shared with `SubmitAsync`; `VendorPublicationPreviewResult`.
- `VendorPublications/VendorPublicationEndpoints.cs`: the two routes; `ReadAsync` (profile and fields) and `Refusal` (the answers) shared by the publication and the preview.
- `Publication/PublishedEntryFactory.cs`: `Preview(product, republished, versionNumber, request)`.
- `Identity/ProductIdentityResolver.cs`: `Preview(name, vendor, website)`.
- `Entries/ProductPage.cs`: `PreviewEntryAsync(entry, version)`.

**Answers of the preview**

| Case | Answer |
|---|---|
| A statement the publication would accept | 200 `{ product: { id, name, vendor }, entry: <item of entries, SPEC §8.15> }`, `no-store` |
| `consent` or `clientRequestId` in the body; everything the publication answers 400 for | 400 `validation` (or `selection-excluded`) |
| The caller's own profile is no vendor's or auditor's · address not confirmed | 403 `profile-kind` · 403 `email-unconfirmed` |
| Assessments without product parts | 422 `validation`, field error `scope.productPartIds` |
| No catalog release active; update mode: the entry does not exist, is no vendor publication, or is withdrawn and of another profile | 404 `not-found` |
| Update mode: another profile · a withdrawn entry | 409 `profile-mismatch` · `entry-withdrawn` |
| Never | 409 `conflict`, 409 `request-conflict`, 429 |

**Tests:** see TESTING V598 – V601. Integration: `VendorPublicationPreviewTests` (19 cases), the preview lines of the vendor case in `RateLimitTests`. Architecture: `VendorPublicationPreviewResponse` in the `Answers` of `DirectoryReadContractTests`.

**Documents:** TESTING v153 (v151 deleted), ARCHITECTURE v142 with C230 (v140 deleted), SPEC v2.95 with §8.27, `docs/codebase/` (directory-domain §2.163, README, layout), the Handoff's source lines, SPRINT_08 and TASK_PROMPTS. TECHNICAL and CLAUDE.md: nothing — no setting, no new rule.

## 3. Self-review (CLAUDE §6.7, §6.8)

Checklist on the whole diff (`/engineering:code-review` ran on part a; this part adds one read path to the same files).

| # | Finding | Sorting |
|---|---|---|
| R1 | The preview has no rate limit; each call asks the catalog (1 + n use cases) and, in the update mode, reads the entry, the product and the highest version number | **Won't fix:** owner decision 6 (a); signed in with a confirmed address, no write, the cost of `GET /catalog/criteria`. If it is ever abused, a policy is one line |
| R2 | The placeholder consent (`"preview"`) travels through the request into the built version's consent object | **Won't fix:** the object is never added to a context and `ToEntry` cannot read it — the product page never loads a consent (PRV-08); a test checks that the answer holds neither the word nor the placeholder |
| R3 | The preview of an update and the publication that follows are two requests: the entry can be withdrawn or republished in between, and the version number shown can be taken | **Won't fix:** the publication answers 409 then; the preview is a picture of now, like every read |
| R4 | `publishedAt`, `ageInMonths` and `isStale` of the preview are those of the moment of the preview, not of the later publication | **Won't fix:** the card shows a date; it differs only when a day ends between the preview and the submit |
| R5 | For a chosen product `ResolveAsync` returns a tracked entity, and `Build` reads it | **No change needed:** nothing changes it and nothing saves in the request; the entry built from it is not attached |

Security: antiforgery by the middleware, the confirmed-address policy, the profile checks of the publication, no organisation read, no consent in the body or the answer, nothing logged by the new code, the answer `no-store`. In the update mode another profile's entry is refused as by the publication, so the preview shows nothing that the entry's own page does not. Queries: the catalog as in part a, one product read, in the update mode the entry and one aggregate — no loop over rows. Accessibility: no screen.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | no changes |
| Unit | 1 322 passed |
| Architecture | 84 passed |
| Integration (whole suite, Testcontainers) | 1 828 passed |
| `node scripts/check-invariants.mjs` (TESTING v153) | passed |
| `node scripts/check-figma-links.mjs`, `check-i18n.mjs`, `check-base-images.mjs`, `check-api-notices.mjs` | passed |
| `reuse lint` (Docker image) | compliant |
| Client tests, client lint | not run: no client file changed |
| E2E | left to CI: no screen and no E2E test in this part |

## 5. Open points

| # | Point | For |
|---|---|---|
| P1 | For the client: when step 5 opens, send steps 1 – 3 with the chosen profile to the preview (update mode: `…/{entryId}/preview`), render `entry` with `pa-entry-card` as S41 does, name the product from `product`, link no id of zeros; a refusal names the field of the step to go back to; the submit then sends the same statement with `consent` and a `clientRequestId` to the publication | S8-20 |
| P2 | The open points of part a stay as they are: the product parts of the update mode (P2 there), the state of step 1 for a chosen product (P4), the U+0000 gap of Flow D (P5), a restricted entry (P6), inactive use cases (P7), the side-by-side test of Flows B and E (P8) | as named there |
| P3 | S8-26 („a test per path that its scope comes from the catalog“): the preview and the publication share `AskCatalogAsync` and `RequestOf`, so one contract covers both | S8-26 |
