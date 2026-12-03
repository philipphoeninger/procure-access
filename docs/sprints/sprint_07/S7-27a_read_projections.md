# S7-27a — Read projections: the product page (public variant)

> **Sprint:** 07 · **Task:** S7-27, part a (the row has 5 points; ROADMAP M6.6 server, M6.9) · **Issues:** none
> **Requirements / invariants:** SPEC R-ENT-01 – R-ENT-03, R-ENT-06 – R-ENT-08 (server part, public variant), §8.15 (new); ARCHITECTURE §4.4 Flow C, §5.5, §7.2, §7.3, ADR-003; **SIG-01, SIG-02, SIG-04 – SIG-07, SIG-14, PRV-04, PUB-11, PUB-14** flipped to `active`, each with the part the product page proves; **SIG-03, SIG-12, CAT-04, PRV-01, PRV-03, PRV-08, TEN-04, API-06** gain their directory-response part. New versions `TESTING_v130.md` (V471 – V478; v128 deleted), `ARCHITECTURE_v124.md` (C212; v122 deleted), SPEC v2.77, CODEBASE §2.138.
> **Status:** done — pull request #509 open (2026-12-03)
> **Scope:** the product page of the directory in the public variant: `GET /api/v1/directory/products/{id}` and `…/{id}/entries`, with the contracts another module has to offer for it and the contract tests of the two signals. No entry detail, no comparison with a criteria list (S7-27b), no screen (S7-28, S7-29), no write path, no UX key, no EF migration, no new package or project.
> **Owner decisions (2026-12-03, on the plan: „1a 2a 3a 4a 5a 6a, split ok“):** **1 (a)** the frontend invariants SIG-08, SIG-09, SIG-11 go with the screens, SIG-10 stays with Flow B, TEN-03 and CAT-17 (directory) come with S7-27b · **2 (a)** `documentation` holds the test evidences only until `ConformanceReport` exists (O-33) · **3 (a)** one `entries[]` with `channel`, as ARCHITECTURE §7.3 · **4 (a)** the server sends `ageInMonths` and `isStale` · **5 (a)** a merged product and one without a visible entry answer 404 · **6 (a)** the comparison is the same path with `configurationId`; a request with it is never the public answer · **split:** a = product page, public; b = entry detail and comparison.

## 0. Plan (written before the code)

- **Starting point:** `main` at b32502c8 (S7-22, S7-23, S7-24, S7-25 merged). The Directory had the domain, the factory, the resolver, `CrossReleaseProjection`, the search with `EntryVisibility` and `DirectoryJsonAnswer`, and seeded entries; no product or entry endpoint and no read type.
- **Build:** the two endpoints and their projection in `Directory/Entries/`; a contributor read in `IdentityAccess.Contracts`; catalog names in `Catalog.Contracts`; the 🔧 staleness threshold.
- **Invariants:** as in the header. **Tests:** integration (contracts through HTTP), architecture (reflection over the read types), unit (counts, age, setting).
- **Migration:** none. **One session:** no — split, part b is its own session.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The sprint row says SIG-01 – SIG-11 `active`; SIG-08, SIG-09, SIG-11 are frontend invariants of K1, K2, K4 (only K1's workspace scope exists) and SIG-10 is Flow B | Decision 1 (a): they stay `planned`, each row of TESTING says with which task they come |
| F2 | TESTING's task table put TEN-03 and CAT-17 (directory) with the write paths, although their endpoint is this task's | Decision 1 (a): moved to S7-27b |
| F3 | ARCHITECTURE §7.3 has report fields in `documentation`; `ConformanceReport` is not built (P1, O-33) | Decision 2 (a): no report field. „No report“ for entries that could never attach one would be a false statement |
| F4 | A contributor's name and kind live in IdentityAccess (`ContributorProfile`, internal); no contract offered them | `IContributorProfiles`: by profile id, display name and kind — no user in, no id out (PRV-04) |
| F5 | Only app types had names through a contract; use cases, test procedures and criteria by revision had none | `ICatalogValueNames`, `ICatalogCriterionTitles` (the second is also what S7-27b needs for the table per criterion) |
| F6 | The builder's default evidence names the procedure `bitv-software`, which the catalog does not have, and its default assessments use revisions 1 and 2 | The page names an unknown key by the key; tests take keys and revision ids from the imported release |
| F7 | Open point 3 of S7-23: how a report shows a matched criterion without a row | Reports are never projected against a list: they list what they assessed, in both variants (C33) |

## 2. Changes

**Endpoints** (`src/ProcureAccess.Modules.Directory/Entries/`)

- `ProductPageEndpoints`: `GET /products/{id:guid}` and `GET /products/{id:guid}/entries` on the group `/directory`; anonymous; answered through `DirectoryJsonAnswer` (`ETag`, `public, max-age=3600, must-revalidate`, German). 404 `not-found` when the product is unknown, merged or has no visible entry.
- The comparison parameter: the entries handler first checks whether the request carries `configurationId`. If so it never reaches the public answer — anonymous 401, signed in 400 `validation` until S7-27b builds the variant in that place.
- `ProductPage`: the product, its visible entries, their current versions in one split query (context, assessments, evidences, report — never the consent record), then one call to `ICatalogValueNames` and `IContributorProfiles`, and `ICatalogCriterionTitles` once per release of a report with assessed criteria. Order: Kanal 1 first, then newest first, then id.
- `ProductPageResponses`: the answer types; `FulfillmentCounts` (the eight counts, `Of(IEnumerable<ProjectedFulfillment>)`); `EntryWireNames` (enum values written out); `EntryAge` and `DirectoryEntrySettings` (🔧 `Directory:Entries:StaleAfterMonths`, 18, in `appsettings.json`).

**Contracts**

- `IdentityAccess.Contracts/Contributors/IContributorProfiles` with `PublicContributor` and `PublicContributorKind`; implemented by `IdentityAccess/Contributors/ContributorProfiles` on the profile table alone.
- `Catalog.Contracts/ICatalogValueNames` (`Catalog/Reading/CatalogValueNamesReader`) and `ICatalogCriterionTitles` (`Catalog/Reading/CatalogCriterionTitles`), both from the catalog's cache. `FilterOptionsResolver.GermanNameOrder` is now `internal` (the use cases keep the order of the filter options).

**Tests**

- `Integration/PublishedDirectory/ProductPageTests` (26 cases): SIG-02, SIG-03, SIG-04, SIG-06, SIG-07, SIG-12, SIG-14, CAT-04, PUB-11, PUB-14, PRV-03, PRV-08, TEN-04, API-06 through HTTP; the order of channels, the evidences, a republished entry, the staleness boundary, the header, the 404 cases, hidden entries, the comparison parameter.
- `Integration/PublishedDirectory/NoStoredScoreTests`: SIG-01 on the schemas `directory`, `workspace`, `configurator`; the two new contracts.
- `Architecture/PublishedDirectory/DirectoryReadContractTests`: SIG-02, SIG-04, SIG-05, SIG-07, PUB-11, PRV-01, PRV-03, PRV-04, PRV-08 by reflection over every type reachable from the three directory answers, and the source scan for `UserContributorLink`.
- `Unit/PublishedDirectory/EntryAgeTests`, `FulfillmentCountsTests`, `DirectoryEntrySettingsTests`; the context and scope tests of `PublishedEntryFactoryTests` now carry PUB-11 and PUB-14.
- `Operations/TestDirectorySeedTests`: every seeded product has its page with all its statements.
- Builder: `PublishedEntryBuilder.WithoutContext()`, `WithEvidence(facts)` public.

**Documents:** TESTING v130, ARCHITECTURE v124 (C212; §4.3, §5.5, §7.2, §7.3), SPEC v2.77 (§8.15, R-ENT-01, R-ENT-02, R-ENT-07, O-33), CODEBASE §2.0, §2.138, §3, TECHNICAL §3 (the setting), CLAUDE.md (§3 state, §7: a new field of a directory answer is a decision).

## 3. Self-review (CLAUDE §6.7, §6.8)

Own pass over the diff plus one independent review of the server code (a second reader without my plan). It found no correctness, security or privacy bug.

| # | Finding | Sorting |
|---|---|---|
| R1 | **Swagger:** my `TestEvidenceResponse` had the name of a Workspace type; the Swagger document failed (three `SwaggerDocumentTests`, found by the full run) | **Fixed:** renamed to `PublishedEvidenceResponse`; noted in CODEBASE |
| R2 | **Age and staleness disagreed at month ends** (reviewer): published on 31 August, stale from 1 March 18 months later, but „17 Monate“ in the note's data | **Fixed:** `EntryAge.Months` counts a month as full on the day `AddMonths` names, the rule `IsStale` uses; unit cases added |
| R3 | Security: can a request with `configurationId` get the public, cached answer? | No: the check is the first statement of the handler, query keys are case-insensitive, both refusals leave with `no-store` and without `ETag` (tested). The header endpoint ignores the parameter; its answer does not depend on a list |
| R4 | Privacy: what is loaded and serialised | The consent record is never included; the answer types have no id of a profile, candidate, organisation or user; reflection and a response test with real values check it |
| R5 | N+1: fixed number of queries per request (product, entries, one split query for the versions, one for the profiles); catalog reads come from its cache | No finding |
| R6 | No cap on the entries of one product (reviewer) | **Won't fix now:** ARCHITECTURE §11.1 expects 50 – 2,000 entries in the whole directory, and the answer is cached for an hour; open point 3 |
| R7 | A report with an `Unknown` assessment would be listed as assessed (reviewer) | **No change needed:** the factory refuses it (`AssessmentWithoutValue`, tested in S7-22) |
| R8 | Broken rows answer 500 (a profile that is not stored, a report whose release is missing) | Deliberate: hiding such an entry would show a product without one of its statements, and naming it „unknown“ a statement without origin. No write path can produce one |
| R9 | A11y, UI texts | Not touched: no screen, no key. „Eigene Prüfung“ is left to the client (`testType: null`, `kind: own`) so the server writes no UI text |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | green |
| `dotnet format ProcureAccess.sln --verify-no-changes` | green |
| `dotnet test --solution ProcureAccess.sln` | green: 2,688 tests, 0 failed (before R2; afterwards the unit project again, 1,174 green) |
| `node scripts/check-invariants.mjs` | passed with TESTING v130 |
| `check-figma-links`, `check-i18n`, `check-icons`, `check-api-notices`, `check-base-images` | green (none touched) |
| `reuse lint` | compliant (1,927 files) |
| Client tests, E2E | not run: no client or E2E file changed; CI runs them |

## 5. Open points

1. **S7-27b** (next session): `GET /api/v1/directory/entries/{id}` with the table per criterion and previous versions; the comparison on both reads (`IConfigurationReader`, 401 / 404 / `no-store`, the IDOR test), `procedureAnswers`, `notCovered` above 0; TEN-03 and CAT-17 (directory) `active`. To decide there: where the name and release of the compared list go — not into `fulfillment`, which SIG-07 keeps to the eight counts.
2. **O-33** now also covers K2: the report part of „Nachweise“ on S41 and S42 waits for `ConformanceReport`.
3. **No limit on the statements of one product.** Fine at the expected size; if a product ever has hundreds, the entries need paging per channel.
4. **A cached answer can be an hour old** (as the search): a new publication, a withdrawal or the day an entry turns stale reach an anonymous reader up to an hour late.
5. **Entry order (R-ENT-05).** The server delivers „Zuletzt veröffentlicht“; the other two orders of S41 (name, number) are the client's over the delivered list (S7-28), never by a count.
6. **The signed-in `no-store`** of a public read is tested for the search and the catalog (`CookieSessionTests`); the product page relies on the same cookie handler and has no case of its own.
7. **`CLAUDE.md` is at 39,999 of 40,000 characters.** The next task that adds a rule has to move something to CODEBASE first (S7-04 splits CODEBASE; a proposal for trimming CLAUDE §3 could go with it).
8. **Sprint row and prompts** still name S7-27 as one task; `SPRINT_07.md` and `TASK_PROMPTS.md` are not changed here (scope: this row's work only). Proposal: the close-out records the split a / b.
