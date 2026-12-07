# S8-25 — The legacy directory goes (M6.6d)

> **Sprint:** 08 · **Task:** S8-25 (3 points) · **Issues:** #82 (closed by this task: R4 went with the store)
> **Requirements / invariants:** **ARC-05** without exception; A11Y-01 unchanged (no journey visits the legacy screens); every E2E project stays green (first run in CI, §4)
> **Status:** done — pull request open (2026-12-07)
> **Scope:** exactly the row of S8-25 (TECH_DEBT_v7 §5 „Legacy directory, M6.6d“): the legacy product routes, pages, store slices and the product read at app start; `ProductsController`, the commented-out `FavoritesController`, their services, repositories, entities, DTOs and the legacy product tables; the last `LiveAnnouncer` call and the snackbar texts of those screens; the legacy TODOs; `e2e/smoke/stack.spec.ts` on the new directory. **EF migration of the legacy context** (`RetireLegacyProducts`); no module context, no package, no project, no UX copy, no Figma frame.
> **Owner decisions (2026-12-07, on the plan):** **1 (a)** step 2 of the legacy filter `/filters` loses its four product actions („Produkte anzeigen“ and the placeholders link, download, save with `SaveSearchDialog`) and keeps the criteria list with „Zurück“ and „Zurücksetzen“ · **2 (a)** no redirect from `/products`, `/product/:id`, `/favorites`: they show „Seite nicht gefunden“

## 0. Plan (written before the code)

- **Starting point:** `main` at 78af293c (S8-12 merged).
- **Server:** delete the legacy product read and everything only it used; a legacy-context migration drops both product tables; ARC-05 loses `LegacyExceptions`.
- **Client:** delete the three routes with their pages, `features/products/` and `features/favorites/`, the two slices and `loadProducts()`; move what the legacy filter still needs into `features/filters/`.
- **Invariants:** none flips; ARC-05 loses its deferred part (TESTING V514).
- **Tests:** a migration test for `RetireLegacyProducts`; the root-store spec without the product read; the smoke spec on S40.
- **E2E:** left to CI (another session holds the local stack).
- **One session:** yes.

**Deviations from the plan:**
- The first `ls docs/` ran before the branch was cut, so the plan named TESTING v138 and ARCHITECTURE v131. S8-12 had already taken both. This task writes **TESTING v139** (V514 – V516) and **ARCHITECTURE v132** (C220).
- Not in the plan: six icons of the subset (`add`, `add_2`, `arrow_downward`, `link`, `remove`, `visibility`) were used only by the deleted screens. `check-icons.mjs` asked to drop them, so the list shrank to 8 icons and `scripts/subset-material-symbols.sh` ran again.
- The filter page is renamed, not only moved: `ProductsContainer` became `FiltersPage` (`features/filters/pages/filters-page/`), because it no longer shows products.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The legacy filter `/filters` was `features/products/pages/products-container`; its step 2 called `GET /api/Products/byCriteriaFilterIds` and opened `/products`, and offered three placeholder actions (an English snackbar each, a download of `./`) | Decision 1 (a); the page moved to `features/filters/` |
| F2 | The legacy filter reads `GET /api/FilterTypes`, `/api/CriteriaFilters` and `/api/Criteria/byCriteriaFilterIds`: the three catalog-admin controllers stay | `[Produces]` / `[ApiVersion]` and `AssumeDefaultVersionWhenUnspecified` with its `#pragma` stay — the prompt's condition „if no legacy controller is left“ does not hold (the sprint row lists them unconditionally; the prompt decides) |
| F3 | No favourites table exists: `Favorite`, its configuration, repository and controller were commented out or unmapped | Only the code goes |
| F4 | `public."Products"` and `public."ProductCriteriaFilters"` hold only the seed of `AddSeedData` (the generic writes went with S3-07); no other code, script or document query reads them | Dropped by `RetireLegacyProducts` |
| F5 | The snackbar is still the error interceptor's generic channel and is used by the workspace and the conflict dialog | Only the snackbar texts of the legacy screens go; `SnackbarService` stays |
| F6 | 15 of the 16 TODOs were legacy: 9 in the deleted files, 6 empty placeholders in code of the legacy filter (`CriteriaFiltersController`, `FilterTypesController`, `CriteriaFilterRepo`, `FilterTypeRepo`, `ApplicationDBContext`, `EnFilterTypeName` „TODO: i18n“) | All 15 removed; the 16th is the fixture value of `e2e/support/axe-helper.spec.ts` |
| F7 | `ProposalRetirementMigrationTests` migrated the legacy context to the latest migration and then counted `"Products"` | It stops at `RetireProposals` now |

## 2. Changes

**Server.**
- Deleted: `ProductsController`, `FavoritesController` (commented out), `ProductService`, `IProductService`, `ProductRepo`, `IProductRepo`, `FavoriteRepo`, `IFavoriteRepo` (commented out), `Product`, `ProductCriteriaFilter`, `Favorite`, `ProductConfiguration`, `ProductCriteriaFilterConfiguration`, `FavoriteConfiguration`, `ProductSeed`, `ProductCriteriaFilterSeed`, `ProductDto`, `UpdateProductDto`, `UpdateCriterionDto`.
- `CatalogMappings`: `ProductProjection` and `Product.ToDto()` gone. `CriteriaFilter.Products` gone. `ApplicationDBContext`: the two DbSets, the two configurations and the empty `mappedDbFunctions` region gone. `DataServiceConfiguration`: the two registrations gone.
- Comments: `BaseCrudController`, `ApplicationDBContext`, `WorkspaceModule`.
- **Migration** `DAL/…/Migrations/20261207142754_RetireLegacyProducts`: drops both tables; `Down` creates them with the seed rows.

**Client.**
- Routes `/products`, `/product/:id`, `/favorites` gone (decision 2 (a)); `/filters` loads `FiltersPage`.
- Deleted: `features/products/` (list with the last `LiveAnnouncer` call, detail, `SaveSearchDialog`, models with `update-product.dto.ts`, `ProductsApiService`, `withProducts()` and its spec with #82 R4) and `features/favorites/` (`withFavorites()`, the page, the models).
- Moved: `features/filters/pages/filters-page/` (`FiltersPage`, step 2 without the product actions, decision 1 (a)), `features/filters/models/productType.model.ts`.
- Root store: `withProducts()`, `withFavorites()`, `loadProducts()` in `init()` and the reset of `productSaves` / `filterSets` in `clearUserData()` gone; the app start sends only the session probe.
- `de.json`: `PRODUCTS.*`, `FAVORITES.*` and the legacy keys only these screens read (`COMMON.SAVE|CANCEL|REMOVE|DOWNLOAD|ID|DETAILS|SHOW_LIST|NUMBER|ACTIONS|TYPE|WEBSITE|FUNCTIONALITY`, `CRITERIA.CRITERIA_LABEL|SEARCHES`).
- Icons: the six only these screens used left the list; the subset was regenerated (8 icons, 5 828 bytes).

**Tests.**
- ARC-05 (`GenericCrudControllerTests`): `LegacyExceptions` gone; the allow-list is the three catalog-admin controllers.
- New `Persistence/LegacyProductRetirementMigrationTests`; `ProposalRetirementMigrationTests` stops at `RetireProposals`.
- Gone with the code: `Catalog/ProductsByCriteriaFilterTests` (#37), the product case of `LegacyCatalogReadTests`, `Products` in `GenericCrudWriteTests`, two cases of `MapCases`.
- `app.store.spec.ts`: no product read at app start; a failing probe without an unhandled rejection (S3-02 R1, moved from the product read).
- `app.routes.spec.ts`: the three retired addresses show „Seite nicht gefunden“ and keep the address (decision 2 (a); added after the review).
- `e2e/smoke/stack.spec.ts`: S40 lists the seeded directory (the search for „Beispiel Office“ links it; the plain list counts `SEEDED_PRODUCT_COUNT`).

**Documents.** TESTING v139 (V514 – V516; ARC-05 row), ARCHITECTURE v132 (C220; D11, §8.1, §12 step 6); `CLAUDE.md` §4 names `withFilters()` / `withCriteria()` as the legacy slices (line in `docs/codebase/claude-md-history.md`); `docs/codebase/directory-client.md` §2.148, README (§1 row, §2 summary, §3 row), `layout.md`. TECH_DEBT gets its next version at the sprint's end (process step 14): its §5 row „Legacy directory, M6.6d“ and #82 in §3.4 are done. No SPEC, UX copy, Handoff or Figma mapping change: the legacy screens had no requirement, key area or frame. `TECHNICAL.md` unchanged: the migration applies on start-up like every other and drops only seed rows.

**What the legacy filter still holds, for S8-31.**

| Layer | Still there |
|---|---|
| Routes and guard | `/filters` (`FiltersPage`); `configuratorReleaseGuard` opens it while no release is active (`LEGACY_FILTER_PATH`) |
| Client features | `features/filters/` (`FiltersSelection`, `FiltersPage`, `withFilters()`, `FiltersApiService`, models incl. `productType.model.ts`, `data/dummy-data.ts`, `util/`), `features/criteria/` (`CriteriaList` with `ngx-markdown`, `withCriteria()`, `CriteriaApiService`, models, `data/dummy-data.ts`); `withFilters()` / `withCriteria()` in the root store |
| Client shared | `core/models/lookup.model.ts`, `core/models/result.model.ts` (only the legacy filter); `typedjson` / `reflect-metadata` (also `features/identity/models/user.model.ts`, so the package stays after S8-31 unless that model changes) |
| Lint and texts | `LEGACY_EXCEPTIONS`: the three M2 files (`criteria-list.ts`, `criteria-api.service.ts`, `filters-api.service.ts`, #158); legacy uppercase keys the filter reads: `COMMON.RESET|BACK|PREVIOUS|NEXT|EXPAND_ALL|COLLAPSE_ALL|SELECTED`, `CRITERIA.EMPTY_LIST|PRIORITY`, `FILTERS.ENTER_FILTERS_INFO`; read only by `core/errors/problem-details.spec.ts`: `COMMON.NAME|LINK`; `ERROR.GENERIC` is the error interceptor's and stays; unread already before this task: `COMMON.UPDATE|SEARCH|TYPE_IN_YOUR_NEW|LANGUAGE|PLEASE_WAIT`, `MENU.HOME_LABEL`, `FILTERS.LABEL` |
| Server endpoints | `CriteriaController` (incl. `byCriteriaFilterIds`), `CriteriaFiltersController`, `FilterTypesController` on `BaseCrudController`; `[Produces]` / `[ApiVersion]` on them and `AssumeDefaultVersionWhenUnspecified` with `#pragma warning disable AV0016` (`ApiVersionConfiguration.cs`) |
| Server code | `CriterionService`, `CriteriaFilterService`, `FilterTypeService`, `BaseService`, `IBaseService`; `CriterionRepo`, `CriteriaFilterRepo`, `FilterTypeRepo`, `BaseRepo`, `BaseViewRepo`, `TemporalTableBaseRepo` with their interfaces; `Criterion`, `CriteriaFilter`, `CriteriaFilterExclusion`, `FilterType`, `BaseEntity` with configurations and seeds (`CriteronSeed`, `CriteriaFilterSeed`, `FilterTypeSeed`, `CriteriaFilterExclusionSeed`); `CriterionDto`, `CriteriaFilterDto`, `FilterTypeDto`, `LookupDto`, `BaseDto`, `Result`, `CatalogMappings` |
| Tables | `public."Criteria"`, `"CriteriaFilters"`, `"FilterTypes"`, `"CriteriaFilterExclusions"` in `ApplicationDBContext` |
| Tests | CAT-10 with its fixture, `LegacyCatalogReadTests`, `GenericCrudWriteTests`, ARC-05 (its allow-list becomes empty: S8-31 decides whether ARC-05 retires or checks that no class derives from a generic base), the catalog cases of `MapCases`, `ExistingCatalogSeed` |
| Dead legacy code not tied to the filter | `MODELS/Entities/Owned/Person.cs`, `Entities/Interfaces/IRequest.cs`, `ViewModels/TemporalViewModel.cs`, `INonPersisted`; the `Console.WriteLine` event handlers of `ApplicationDBContext` |

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security | Only removals: one anonymous read endpoint (`/api/Products`, `/api/Products/{id}`, `/api/Products/byCriteriaFilterIds`) is gone; no endpoint, rule or policy added. Antiforgery and the generic-write scan (`GenericCrudWriteTests`) still cover the three remaining legacy controllers |
| Data | The dropped tables held only seed rows (F4); `Down` restores them. No other table, foreign key or query references them (the full integration suite and OPS-03 are green) |
| Correctness | The legacy filter still works without the product step: step 1 sets the filters, step 2 reads `GET /api/Criteria/byCriteriaFilterIds`; `clearUserData()` and `endSession()` keep clearing draft, list, projects and comparison. The app start sends one request less |
| N+1 queries | None added; one start-up request removed |
| Edge cases | The old addresses (decision 2 (a)) now have a route test; old numeric product ids cannot be mapped, so there is no redirect |
| Accessibility | No screen added. The legacy filter loses three icon buttons whose only name was an English `aria-label` and whose information was in tooltips; the last direct `LiveAnnouncer` call is gone (announcements only through `A11yAnnouncerService`) |
| `/engineering:code-review` on the diff | **No correctness or security bug.** Sorting below |

**Sorting of the review findings.**

| Finding | Sorting |
|---|---|
| Decision 2 (a) (no redirect) was not pinned by a test | **Fix** (done): `app.routes.spec.ts`, three cases |
| `FiltersPage` has no component test (`products-container` had none either) | **Won't fix:** the page goes with S8-31; its two stores have their specs (`with-filters.spec.ts`, `with-criteria.spec.ts`) and `criteria-list.spec.ts` stays |
| Nothing stops a new direct `LiveAnnouncer` call | **Follow-up** (P4) |
| The step-2 buttons of `/filters` sit at both ends of the row | **Won't fix:** opinion, the page goes with S8-31 (P5) |

No further round is needed: what is left is opinion or „what if later“.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet test --solution ProcureAccess.sln` (unit, architecture, integration with Testcontainers) | 2788 passed, 0 failed, 0 skipped |
| OPS-03: `dotnet ef migrations has-pending-model-changes` (legacy context) | no changes since the last migration |
| Client: `npm run lint`, `npx ng test`, `npm run build:release` | lint clean; 132 files, 1396 tests passed, then `app.routes.spec.ts` with the three new cases (9 passed); build complete, initial total 751.86 kB |
| `e2e/`: `npm run typecheck`, `npm run lint` | clean |
| **E2E (Playwright, axe)** | **Not run locally:** another session holds the local E2E stack (owner instruction). The rewritten `e2e/smoke/stack.spec.ts` and every other project run first in CI |
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs` | 21 checked, 5 not built yet, 0 pending (the legacy screens had no frame) |
| `node scripts/check-i18n.mjs` | 0 errors |
| `node scripts/check-icons.mjs` | 0 errors after the subset was regenerated (8 icons) |
| `node scripts/check-base-images.mjs` | green |
| `node --test scripts/*.test.mjs` | 220 passed |
| `reuse lint-file` on the new files (container; a worktree cannot run the full `reuse lint`, CI does) | compliant |
| Figma | no frame for the legacy screens or `/filters` (nothing to compare) |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | **S8-31 inventory:** the table „What the legacy filter still holds“ in §2 | S8-31 removes it as a whole; ARC-05 then has no subject — retire it or keep it as „no generic CRUD base“ (TESTING decision with S8-31) |
| P2 | **Dead legacy code outside the filter** (`Person`, `IRequest`, `TemporalViewModel`, `INonPersisted`, the `Console.WriteLine` handlers of `ApplicationDBContext`) | With S8-31, together with the legacy context |
| P3 | **Legacy keys that were unread already before this task** (`COMMON.UPDATE|SEARCH|TYPE_IN_YOUR_NEW|LANGUAGE|PLEASE_WAIT`, `MENU.HOME_LABEL`, `FILTERS.LABEL`) | With S8-31; out of this task's scope |
| P4 | **No lint rule keeps `LiveAnnouncer` inside `A11yAnnouncerService`.** The last direct call is gone, but nothing stops a new one | A `no-restricted-imports` rule for `@angular/cdk/a11y` `LiveAnnouncer` outside `core/a11y/` — one-line follow-up, proposed for S8-29 or the next debt batch |
| P5 | **The step-2 buttons of `/filters`** sit at both ends of the action row (`justify-content: space-between`), as the buttons of step 1 do | Not changed: the page goes with S8-31 |
