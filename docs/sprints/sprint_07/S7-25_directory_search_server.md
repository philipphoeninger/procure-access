# S7-25 — Directory search, server

> **Sprint:** 07 · **Task:** S7-25 (4 points; ROADMAP M6.5) · **Issues:** none
> **Requirements / invariants:** SPEC R-DIR-01 – R-DIR-06 (server part), §8.14 (new); ARCHITECTURE §5.5, §7.1, §7.2, §9.6, D3, C32; **DIR-01** (without `hasReport`) and **DIR-02** flipped to `active`; **TEN-04** and **API-06** gain the directory search; **OPS-03** gains a case; **DIR-03** stays `planned` and moves to the entry screens. New versions `TESTING_v128.md` (V462 – V467; v126 deleted), `ARCHITECTURE_v122.md` (C210, O-33; v120 deleted), SPEC v2.76
> **Status:** done — pull request open (2026-12-03)
> **Scope:** exactly the row of S7-25: `GET /api/v1/directory/products` with search, filters in layer order, the three sorts, offset paging 20, a facts-only answer, public caching and `Accept-Language`, and the index the search uses. No screen (S7-26), no product page or entries (S7-27), no seeded entries (S7-24), no write path, no UX key, no new package or project.
> **Owner decisions (2026-12-03, on the plan: „1a 2a 3a 4b 5a 6a“):** **1 (a)** DIR-03 (the staleness note, level FE) stays `planned` and goes with the entry screens — the sprint row named it for this task, the TESTING plan with the write paths · **2 (a)** no `hasReport` parameter until `ConformanceReport` exists (P1, step 7); SPEC §13 / ARCHITECTURE §16.5 O-33 · **3 (a)** a visible entry is `Published`, `Flagged` or `UnderReview`; `Restricted` and `Withdrawn` are hidden · **4 (b)** a merged product is never listed; folding its entries into the target is the merge action's (R-ADM-02) · **5 (a)** the search text is matched as a substring of `NormalizedKey`, with a GIN trigram index of its own (one Directory migration) · **6 (a)** one visible entry meets every filter that is set; the counts cover every visible entry; `sort=entries` counts experience reports; `channel` is one value, absent for both.

## 0. Plan (written before the code)

- **Starting point:** `main` at 8b21a14d (S7-23 merged, #500). The Directory had entities, factory, resolver and the trigram index on `Name`, but no endpoint; the catalog's caching answer `CatalogJsonAnswer` is internal to Catalog; `Platform.Contracts` has no ASP.NET reference.
- **Build:** the endpoint and its query in `Directory/Search/`; a Catalog contract that checks the filter keys and the exclusions of the active release and names the app types; the Directory's own copy of the caching answer.
- **Invariants:** DIR-01, DIR-02 `active`; TEN-04 and API-06 for the search.
- **Tests:** integration on PostgreSQL (every DIR-01 rule, the sorts and refusals, exclusions, paging, search text, headers, language, the serialised fields), unit (the request), the migration's index.
- **Migration:** one, Directory, with decision 5 (a). **One session:** yes.
- **Index, answered as asked:** not needed for speed at the expected 50 – 2,000 entries (ARCHITECTURE §11.1: a sequential scan over the products is far below a millisecond); needed at the design headroom, and cheap — so built with decision 5 (a).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The sprint row says DIR-01 – DIR-03 `active`; TESTING v126 plans DIR-03 with the write paths, and DIR-03 is a frontend invariant about a note on an entry (S41/S42), which the search does not show | Decision 1 (a): DIR-03 moves to S7-27 (data) / S7-28 (note), V467 |
| F2 | R-DIR-02 (P0) lists „Mit Konformitätsbericht“; `ConformanceReport` is P1 and not built (C202) | Decision 2 (a): no parameter; DIR-01's `hasReport` part deferred; O-33 asks whether the checkbox becomes P1 |
| F3 | No document defines a „visible“ entry; the factory only writes `Published`, and moderation (step 7) has no transitions yet | Decision 3 (a); one expression `EntryVisibility.IsVisible` for every directory read. Tests set a state through the change tracker |
| F4 | `MergedIntoId` can form chains (a target merged later); SQL cannot follow them without a recursive CTE (raw SQL, TEN-02) | Decision 4 (b): merged products are left out; nothing can be merged before R-ADM-02 |
| F5 | `NormalizedKey` was unused (S7-23 open point 4) | Decision 5 (a): the search reads it; the same normalisation for the text |
| F6 | ARCHITECTURE §7.2 lists `channel=` as one value, R-DIR-02 two checkboxes | Both or none checked = no parameter (decision 6 (a)) |
| F7 | DIR-02 refers to CAT-12: the criteria selection requires an app type and the base product part, which the directory does not | New `ICatalogFilterCheck` with the same key and exclusion rules, nothing required; the helpers of `CriteriaSelectionReader` became `internal` instead of being copied |
| F8 | The catalog's `CatalogJsonAnswer` is `internal`; moving it to `Platform.Contracts` would give that dependency-free project an ASP.NET reference | A 30-line copy `DirectoryJsonAnswer`; the language is fixed to German while every catalog text is German (no negotiation to copy) |
| F9 | `CacheHeaderTests` sweeps every GET below `/api/v1` except the catalog for `no-store` | The sweep skips a named list `PublicDirectoryPaths`; the search's own headers are tested in `DirectorySearchTests`, signed in in `CookieSessionTests` |
| F10 | The test sign-in scheme does not renew a cookie, so „signed in → `no-store`“ needs the real cookie | `CookieSessionTests`' catalog case became a theory over the catalog and the search, tagged TEN-04 |

## 2. Changes

| File | Change |
|---|---|
| `src/ProcureAccess.Modules.Directory/Search/DirectorySearchEndpoint.cs` | New. `GET /products` below `/directory`; reads the request, asks the catalog, merges the field errors; 400 `validation` / `selection-excluded`; the answer through `DirectoryJsonAnswer` |
| `src/ProcureAccess.Modules.Directory/Search/DirectorySearchRequest.cs` | New. `Read` (q, testKinds, channel, sort, page, pageSize), `EscapeLike`, `DirectorySort` |
| `src/ProcureAccess.Modules.Directory/Search/DirectorySearch.cs` | New. The query: visible entries with their current version, the filters on one entry, the counts, sort, paging, the app types of the page |
| `src/ProcureAccess.Modules.Directory/Search/EntryVisibility.cs` | New. The visible states and the query expression |
| `src/ProcureAccess.Modules.Directory/Search/DirectorySearchResponse.cs` | New. `DirectorySearchResponse`, `DirectoryProductSummary`, `DirectoryValueName` |
| `src/ProcureAccess.Modules.Directory/Search/DirectoryJsonAnswer.cs` | New. ETag, 304, `public, max-age=3600, must-revalidate`, `Content-Language: de`, `Vary: Accept-Language` |
| `src/ProcureAccess.Modules.Directory/DirectoryModule.cs` | Registers `DirectorySearch`; `MapDirectoryEndpoints()` |
| `API/API.ProcureAccess/Program.cs` | `.MapDirectoryEndpoints()` after Workspace, before the Swagger set-up |
| `src/ProcureAccess.Modules.Directory/Persistence/Configurations/SoftwareProductConfiguration.cs`, `Migrations/20261203173042_AddProductKeyTrigramIndex` (`internal`), snapshot | GIN trigram index `IX_SoftwareProducts_NormalizedKey_Trigram` |
| `src/ProcureAccess.Modules.Catalog.Contracts/ICatalogFilterCheck.cs` | New. `ICatalogFilterCheck`, `CatalogFilterQuery`, `CatalogFilterCheckOutcome`, `CatalogFilterCheckResult` |
| `src/ProcureAccess.Modules.Catalog/Selection/CatalogFilterCheck.cs`, `CatalogModule.cs`, `Criteria/CriteriaSelection.cs` | The check, registered; `ReadUseCase` and `CheckExcluded` `internal` |
| `tests/ProcureAccess.Tests.Integration/PublishedDirectory/DirectorySearchTests.cs` | New (V462 – V466) |
| `tests/ProcureAccess.Tests.Unit/PublishedDirectory/DirectorySearchRequestTests.cs` | New |
| `tests/…/Persistence/DirectoryMigrationTests.cs`, `IdentityAccess/CookieSessionTests.cs`, `Api/CacheHeaderTests.cs` | The index case; the signed-in theory; the sweep's `PublicDirectoryPaths` |
| `tests/ProcureAccess.Tests.Shared/Builders/PublishedDirectory/PublishedEntryBuilder.cs` | `InContext`, `WithProcedureEvidence`, `WithEvidenceOfKind` |
| `docs/ARCHITECTURE_v122.md` | C210; §4.3 Directory row, §5.5 as built, §7.1 language, §7.2 endpoint, §16.5 O-33 |
| `docs/TESTING_v128.md` | V462 – V467; DIR-01, DIR-02 `active`; TEN-04, API-06 rows; the step-6 plan (DIR-03 moved) |
| `docs/SPEC_v2.md` | v2.76: §8.14 (new), R-DIR-02, §13 O-33 |
| `docs/CODEBASE_v1.md` | §2.0, new §2.136, §3 layout |
| `docs/TECHNICAL.md` | §4.3: the second trigram index needs nothing more of the server |
| `CLAUDE.md` | §3 state; §7: a directory read shows entries only through `EntryVisibility`, a public cached directory endpoint joins `PublicDirectoryPaths` (39 852 characters after the merge of `main`) |

**What a result says.** `vendorEntryCount` (Flow E, Kanal 1), `independentEntryCount` (Flow B), `reportCount` (Flow D) and `lastPublishedAt` cover every visible entry of the product; `useCaseEntryCount` the visible entries with the filter's use case, `null` without one; `appTypes` the app types of the current versions in catalog order. Nothing from an assessment, no organisation, no user.

## 3. Self-review (CLAUDE §6.7, §6.8)

`/engineering:code-review` on the diff plus the checklist. Sorting:

| # | Finding | Sorting |
|---|---|---|
| R1 | Security: the search text reaches SQL only as a parameter, its `LIKE` wildcards escaped; the filters are checked against the catalog before the query; directory data is public, the answer names no organisation or user (field test); nothing is logged. Error messages repeat the sent value inside JSON, as the catalog's do | No finding |
| R2 | A repeated single-value parameter (`sort=name&sort=recent`, two `useCase`) is joined by the framework with a comma and must end as a 400 on that field, not as an exception | **Checked** — two cases added to `UnreadableParameter_Returns400WithItsField` |
| R3 | The public search has no rate limit; SPEC §7.3 lists none for it. It runs a count and, for `recent` / `entries`, aggregates over every matching product before paging | **Follow-up** (open point 3): a policy is an owner decision of SPEC §7.3; at < 5 req/s and ≤ 2,000 entries (ARCHITECTURE §11.1) nothing is needed now, and anonymous answers are cached |
| R4 | N+1: none — one count, one page query with correlated subqueries per listed row, one query for the page's app types; the catalog values are cached in memory | No finding |
| R5 | `hasReport=true` is ignored like any unknown parameter, so a caller gets an unfiltered list | **Won't fix** — decision 2 (a); S40 does not send it (S7-26), and the endpoint description and §8.14 list only the built parameters. O-33 decides |
| R6 | `sort=name` follows the database collation (`en_US.utf8` in the `postgres:17-alpine` image: linguistic, case-insensitive order); a server with `C` collation would put lower-case names last | **Won't fix** — the project's image is the one supported (`BASE_IMAGES.md`); recorded here |
| R7 | The search text of one or two characters cannot use the trigram index | **Won't fix** — correct result, a sequential scan at the expected scale |
| R8 | An app-type key the catalog does not know would be shown with its key as name | By design — a publication checks its keys; showing the fact beats dropping it silently |
| R9 | Accessibility: no UI | Not applicable |

No correctness or security finding is open; one review round.

## 4. Checks

| # | Check | Result |
|---|---|---|
| 1 | `dotnet format ProcureAccess.sln --verify-no-changes` | ✅ |
| 2 | `dotnet build ProcureAccess.sln -warnaserror …` | ✅ 0 warnings |
| 3 | Unit, architecture and integration tests (Testcontainers, PostgreSQL 17) | ✅ one run of the solution: 2584 passed, 0 failed (7 min 28 s, with another session's integration run beside it). After that run: the unit test file of the request and two cases of R2 added — unit 1127 passed, `DirectorySearchTests` 49 passed |
| 4 | `node scripts/check-invariants.mjs` (reads `TESTING_v128.md`; DIR-01 11 tests, DIR-02 5 + 2 unit, TEN-04 9, API-06 5), `check-figma-links`, `check-i18n`, `check-icons`, `check-base-images` | ✅ all five |
| 5 | `check-api-notices` | ✅ 38 packages, 0 errors |
| 6 | `reuse lint` (Docker) | ✅ compliant (1897 / 1897 files before the protocol) |
| 6a | Merge of `main` (S7-19, #501), which had taken `ARCHITECTURE_v121.md` / C209, `TESTING_v127.md` / V459 – V461, SPEC v2.75 and CODEBASE §2.135: this task's versions are renumbered to `ARCHITECTURE_v122.md` / C210, `TESTING_v128.md` / V462 – V467, SPEC v2.76 and §2.136; no code conflict (S7-19 changed the client and E2E only) | ✅ build, invariant gate, unit tests and `DirectorySearchTests` run again |
| 7 | Client (lint, Vitest) and E2E | not run: no client or E2E file changes; left to CI |

## 5. Open points

1. **O-33 „Mit Konformitätsbericht“** (SPEC §13, ARCHITECTURE §16.5): R-DIR-02 lists it as P0, `ConformanceReport` is P1. Owner: move the checkbox to P1, or build the report before the release. Until then S7-26 leaves the checkbox out.
2. **Caching delay for anonymous readers.** ARCHITECTURE §9.6 gives the public directory answers `max-age=3600`: a new publication or a withdrawal may reach an anonymous reader (or a shared cache) up to an hour late; signed-in users read uncached. Built as written; worth a look before the moderation of step 7 withdraws content (`must-revalidate` only applies after the hour).
3. **Rate limit of the public search** (R3): none in SPEC §7.3. An owner decision if the pilot shows load.
4. **Merged products** (decision 4 (b)): R-ADM-02 must fold a duplicate's entries into its target for every directory read (search, product page), following chains as the resolver does.
5. **`EntryVisibility`** (decision 3 (a)) is revisited by the moderation of step 7 (MOD-01); S7-27 uses it for the product page and the entries.
6. **TEN-04 and API-06** for the product page and the entries come with S7-27; **DIR-03** with S7-27 (data) and S7-28 (note on S41).
7. **`DirectoryJsonAnswer`** copies 30 lines of the catalog's answer. When a release gains English texts, both need the negotiation; then one shared helper (Platform module) is worth it.
8. **`CLAUDE.md`** is at 39 852 of 40 000 characters; the next task that adds a rule should move text to CODEBASE.
