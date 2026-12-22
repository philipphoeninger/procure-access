# S9-05 — Small fixes in one pull request; milestone M6 closes

> **Sprint:** 09 · **Task:** S9-05 (2 points: GP.g 1.5, M6.11d 0.5) · **Issues:** #528, #588, #591, #579 (TECH_DEBT_v8 TD-114, TD-116, TD-117, TD-129, §6)
> **Requirements / invariants:** API-01 and EXP-07 stay `active` and gain cases; R-PRJ-*, R-CAN-* and R-ENT-* unchanged besides the rows named below (R-CAN-04, R-PRJ-03, R-ENT-04); no invariant flipped, no new TESTING version
> **Status:** done by Claude Code (2026-12-22), plan approved by the owner with the three decisions below. Pull request open, not merged.
> **Scope:** exactly the row of S9-05: six items, one commit each, plus one commit of documents. No EF migration, no new dependency, no new project. UX copy v68 (three new keys), ARCHITECTURE v151 (C239). E2E left to CI: another session used the local E2E stack at the same time (owner's instruction).
> **Owner decisions:** **O-S9-2** (SPRINT_09): the keys as the task proposes them, for #579 by the rule of #482. **In the plan (2026-12-22):** **1 (a)** — #528 as one string converter on the minimal APIs' JSON options in Platform, which refuses U+0000 in every request body with 400 `validation` at the field; free text of a query string asks the same rule; **2 (a)** — S34 reads the count of the linked product's visible entries from S41's header (`GET /api/v1/directory/products/{id}`), no change of the candidate answer or of SPEC §8.32; **3 (a)** — the keys `projects.detail.row.publication.since` „Im Produktverzeichnis seit {{date}}“, `directory.product.compare.projectCopy.changed` „Kriterienliste des Projekts „{{project}}“ (geändert am {{date}})“ and `.changed.time` „… (geändert am {{date}}, {{time}} Uhr)“ as proposed (UX copy v68, U269, U270).

## 1. Starting point

`main` at e349121e (S9-04 merged).

| # | Finding | Consequence |
|---|---|---|
| F1 | **#528:** only the contributor profile, the identity matches, the product request, the administration's reason, the e-mail composer (each refusing every control character in one line) and the vendor assessment's note (U+0000 only) checked their text. Confirmed by tests with the rule switched off: an organisation name, a project name, a saved list's name and a note of the anonymous export with U+0000 answered **500**, and so did **S40's search `q=…%00…`** — a query string passes no JSON reader | One rule in Platform for every request body; `q` asks it itself |
| F2 | Platform already turned a JSON reader error into 400 `validation` at the field path (`BadRequestExceptionHandler`, `KeyByFieldPath`); a converter that throws a `JsonException` gets the same answer with no new mechanism | Decision 1 (a) |
| F3 | **TD-117:** `DirectoryApiService.product` and `.entries` took `fresh` (S8-16a, C232); `search` and `entry` did not | Same parameter, passed `signedIn()` |
| F4 | **#588 S32:** the project answer has carried `publication { softwareProductId, firstPublishedAt }` per candidate since S8-10b (`CandidatePublicationSummaryResponse`); only the client model lacked it. The Figma frame `2148:3877` shows „Im Produktverzeichnis seit 02.09.2026“ and below it the link „Im Produktverzeichnis ansehen“ | Client only |
| F5 | **#588 S34:** the candidate's `directoryProduct` names id and name; SPEC §8.32 says „facts only, nothing about its entries“. The row was left out for a candidate with a publication (S8-15 D5 (a)) and said „Nicht verknüpft“ for every other one, also a linked one. Figma `2097:2627` shows the row as a link for a published candidate | Decision 2 (a) |
| F6 | **#591:** no `no-restricted-imports` rule in `eslint.config.js`; `LiveAnnouncer` is imported only in `core/a11y/` | One block |
| F7 | **TD-116:** S34a's test date, S55's test date and S55's consent day were checked against `todayIsoDate()` (the browser's day); both routes already wait for `serverTimeZoneGuard`. `common.date.hint` disappeared on S34a's empty new card because S34a showed `message()` — set for the required field from the start — instead of a message only in the error state | `serverToday()`, `shownMessage` |
| F8 | **#579:** `savedListLabels` (#482) is the rule; `ProjectSummary.modifiedAt` is in the project list S41 already reads | The same function with the project keys |
| F9 | The disk had 1.6 GB free and another session ran its .NET suite and the E2E stack (load up to 68): no local E2E, the suites ran one after the other | §4 |

## 2. Changes

### 2.1 #528 — one U+0000 check in Platform (commit 1)

- `Platform.Contracts/Errors/RequestText.cs` (new): `HasNul(string?)`, `NulMessage` — the one rule.
- `Platform/Errors/NulFreeStringConverter.cs` (new): `JsonConverter<string>`; `Read` and `ReadAsPropertyName` throw a `JsonException` with `NulMessage` for U+0000, `Write` is the default. Registered in `AddPlatformProblemDetails` with `ConfigureHttpJsonOptions`. The serializer adds the path; `BadRequestExceptionHandler` answers 400 `validation` keyed by the field path (`name`, `criteria[0].note`). An unknown property is skipped unread, `null` never reaches the converter, a number for a string stays the reader's error at its path.
- `Directory/Search/DirectorySearchRequest.cs`: `q` with U+0000 → 400 at `q`.
- `Directory/VendorPublications/VendorPublicationInput.cs`: the note's NUL check (the only module check for U+0000 alone) asks `RequestText.HasNul`. The checks that refuse every control character in a single-line field stay the field's own rule (#528 point 3, open point P2).
- Tests: unit `Errors/NulFreeStringConverterTests` (7 cases: the path in a property, a list, a dictionary value; a dictionary key; other text, `null` and an unknown property unchanged; a number for a string; writing unchanged); integration — a U+0000 case each in `OrganizationEndpointsTests` (IdentityAccess), `ProjectEndpointsTests` (Workspace, `INV:API-01`), `ConfigurationEndpointsTests` (Configurator), `DirectorySearchTests` (Directory, the query), `ExportEndpointTests.Export_NulCharacterInANote_Returns400AtTheNote` (Export, `INV:EXP-07`). With the converter switched off the four body cases failed (500); with the `q` check switched off the search case failed (500).

### 2.2 TD-117 — S40 and S42 read past the browser cache while signed in (commit 2)

`DirectoryApiService.search(query, fresh)` and `entry(…, fresh)` send `cache: 'no-cache'` with `fresh` (the browser asks again, 304 when nothing changed); `withDirectory.searchDirectory(query, fresh)`; S40 passes `store.signedIn()`; S42's resolver passes it to `loadEntryDetail(…, fresh)`, which uses it for the public read (also after a failed comparison — the comparison is never stored anyway); S42's public view after a comparison passes it too. Anonymous reads keep the cache. Tests: `directory-api.service.spec` (both requests with and without), `with-directory.spec`, `entry-detail-load.spec` (the arguments of each read), `product-search.spec` (a signed-in tab), `entry-detail.spec` (the arguments of the page's reads).

### 2.3 #588 — S34's „Im Produktverzeichnis“ and S32's „Veröffentlichung“ (commit 3)

- **S32** (`project-detail.*`, `models/projects.ts`): `ProjectCandidate.publication`; for a published product `projects.detail.row.publication.since` with the server's day of `firstPublishedAt`, below it `projects.detail.lookup` → S41, `aria-describedby` the product's H3 (UX copy U60); otherwise `.none`. `.pa-project__line` puts the two one below the other as in the frame.
- **S34** (`candidate-overview.*`): the row is shown for every candidate, also with a publication. A linked candidate (`directoryProduct`) reads `DirectoryApiService.product(id, fresh = true)` with the loading bar and shows the link to S41 with `candidate.overview.directory.linked` / `.one` / `.zero` and the sum of `vendorEntryCount`, `independentEntryCount` and `reportCount` — everything S41 lists. A product without a visible entry (404) or a failed read shows `.zero` „Verknüpft: … – im Produktverzeichnis ansehen“ (U87). The row appears once the read has settled, so its text never changes under a screen reader. Not linked: „Nicht verknüpft“, nothing is read.
- **UX copy v68** (v66 deleted): U269 `projects.detail.row.publication.since`; U270 the two keys of #579 (§2.6); `de.json` by `check-i18n.mjs --write`.
- Tests: `candidate-overview.spec` — the link with three entries (href, `fresh`, axe), the singular, 404 and a network failure without a count, „Nicht verknüpft“ without a read; the published-candidate test now expects the row. `project-detail.spec` — the day in Berlin of 22:30 UTC (02.09.2026), the link with its description, „Nicht veröffentlicht“ beside it, axe.

### 2.4 #591 — `LiveAnnouncer` only inside `core/a11y/` (commit 4)

`eslint.config.js`: one block for `**/*.ts` with `ignores: ['src/app/core/a11y/**']` and `no-restricted-imports` for `LiveAnnouncer` from `@angular/cdk/a11y`, whose message names `A11yAnnouncerService`. In flat config a second `no-restricted-imports` block for the same files would replace this one — the comment says to add paths to it. No `eslint-disable`, no `LEGACY_EXCEPTIONS` entry. Checked with a probe file (removed): `src/app/shared/lint-probe.ts` failed with the message, the same file under `src/app/core/a11y/` passed.

### 2.5 TD-116 — dates against the server's day on S34a and S55 (commit 5)

- `shared/date/server-day.ts`: `serverToday(timeZone, now)` → `yyyy-MM-dd` in the zone (`formatToParts`), `injectServerToday()` → a function asked anew at each call (a page may stay open past midnight).
- `evidence-card.ts`: `pastDay(today)` (exported; „TT.MM.JJJJ“, a day that exists, not after `today`) replaces the two private copies; `EvidenceCard(key, today, saved?)`. `vendor-draft.ts`: `VendorDraft(today)` for the test dates and the consent day. `candidate-evidence.ts` and `vendor-publication.ts` pass `injectServerToday()`; the example of `common.date.hint` is that day (S34a, S55 steps 2 and 4).
- S34a: `shownMessage(card, field)` — the message only in the field's error state, as S55 — for the two fields with a hint (test date, qualification note); the error summary still lists `message()`.
- Tests: `server-day.spec` (the Berlin day differs from UTC near midnight), `candidate-evidence.spec` (the hint on an empty new card; a date after the server's today is refused), the vendor specs with a fixed today.

### 2.6 #579 — same-named project copies on S41 (commit 6)

`saved-list-labels.ts`: `savedListLabels(items, format, keys = SAVED_LIST_KEYS)` with `SameNameKeys` (the name's parameter, the text without a collision, with the day, with day and time) and `PROJECT_COPY_KEYS`; the saved lists are unchanged. `product-page-rules.ts`: `offeredProjectCopies(projects)` — running projects with a list, by list id, with the project's `modifiedAt` — feeds `compareOptions` and the labels, so only copies the select offers can collide (an archived project of the same name does not). S41's `optionLabel` reads one map. Tests: `saved-list-labels.spec` (the project keys, case aside, day and time in Berlin), `product-detail.spec` (three running projects „Intranet“ — one alone on its day, two on the same day with the time — and an archived „Portal“ beside a running one; every option has its own accessible name; choosing one compares with its copy).

**Milestone M6:** #579 was its last open issue (TECH_DEBT_v8 §6). With this pull request merged, M6 can be closed on GitHub (§5, P1).

### 2.7 Documents (commit 7)

ARCHITECTURE v151 (v149 deleted): C239, §7.1 and §9.6 as built. `docs/codebase/`: §2.187 in `quality.md`, its row in `README.md` §3 and §1, `summary.md`, `layout.md` (Platform, Platform.Contracts, the unit test), `layout-client.md` (`server-day.ts`). `S9-03_a11y_defects_2.md` §5: P1 names #609, P3 #610 (owner's choice of 2026-12-21: written in the next task on S34a/S55). No change of SPEC (§8.32 stays „facts only“, decision 2 (a)), TESTING (no invariant flipped; the new cases belong to active invariants), TECHNICAL (nothing an operator does differently), the Figma mapping (no new component or frame) or `CLAUDE.md` (S9-23 alone changes it this sprint; the `no-restricted-imports` rule is in the config's comment and in §2.187).

## 3. Self-review

Checklist of CLAUDE §6.7 with `/engineering:code-review` over `git diff origin/main` (security, correctness, N+1, edge cases, a11y). Sorted per CLAUDE §6.8:

| # | Finding | Sorting |
|---|---|---|
| R1 | Could a request body still reach PostgreSQL with U+0000 past the converter? Only a body bound as `JsonElement`/`JsonNode`/form would; the search found none in `src` (the two `JsonDocument` reads are the text files of e-mails and exports). Legacy controllers take no body any more (`ProblemDetailsTests`) | No change |
| R2 | The converter also writes every answer of the minimal APIs; the bytes are those of the default writer (unit test), so ETags computed from the serialised answer (catalog, directory) are unchanged | No change |
| R3 | S34 asks S41's header once per visit of a linked candidate: one indexed read, no loop; the read is marked `CALLER_SHOWS_FAILURES` (by `product()`), the overview swallows a failure and shows the row without a count — never S80 over a page that loaded | No change |
| R4 | S34's row appears after that read, without a placeholder (Handoff §6: no skeleton); its text never changes once shown | Won't fix (by design) |
| R5 | S34a's qualification note: before, a note over its limit hid the hint while typing without showing the error (the error shows only in the error state); now the hint stays until the error state — no message is lost, the summary lists it after „Speichern“ as before | No change (improvement) |
| R6 | The dialog „Aus dem Produktverzeichnis übernehmen“ reads the search without `fresh` | Follow-up (P3); not in the row |
| R7 | `pastDay` asks `today()` at each validation, so a page left open past midnight accepts the new day without a reload (`serverToday` unit test) | No change |

No finding affects correctness or security today; nothing was fixed after the review.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | ✅ 0 warnings |
| `dotnet format ProcureAccess.sln --verify-no-changes` | ✅ |
| `dotnet test --solution ProcureAccess.sln` (unit, architecture, integration on Testcontainers) | ✅ 3 411 passed, 0 failed |
| The five U+0000 cases with the rule switched off (§2.1) | ❌ as expected: four bodies and `q` answered 500; ✅ with the rule |
| `npx ng test` (Vitest, the full client suite, run after the .NET suite had finished) | ✅ 158 files, 1 735 tests passed. The first runs of the changed specs beside another session's .NET suite (load 40 – 68) timed out at Vitest's 5 s in unrelated tests — TD-132, quality §2.183 — and passed alone |
| `npm run lint` | ✅ all files pass (one `no-unsafe-return` in a spec of this task fixed before) |
| `npm run build:release` | ✅ |
| `#591` probe (§2.4) | ✅ fails outside `core/a11y/`, passes inside |
| `node scripts/check-invariants.mjs` | ✅ invariant gate passed |
| `node scripts/check-figma-links.mjs` | ✅ 26 checked, 0 pending |
| `node scripts/check-i18n.mjs` | ✅ 0 errors (client, export, e-mail) after `--write` from UX copy v68 |
| `node scripts/check-icons.mjs` | ✅ 0 errors (no new icon) |
| `reuse lint-file` (fsfe/reuse container) on the six new files | ✅ — the full `reuse lint` cannot read `.gitignore` in a worktree; CI runs it |
| Figma | S34 `2097:2627` and S32 `2148:3877` compared before building: the row as a link, also for a published candidate; the day, then the link on its own line. S41's compare select has no frame state for colliding names (Handoff §5.3) |
| E2E (Playwright + axe) | **Not run locally:** another session used the local E2E stack at the same time (owner's instruction). Left to CI — J2 (S32, S34), J4 (S40 – S42 signed in), J7 (S55 dates) and the reflow specs cover the changed screens |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | **Milestone M6** is complete with #579 | Close the GitHub milestone M6 after the merge (owner) |
| P2 | #528 point 3: whether every single-line field refuses the other control characters too (tab, line break), as the display name does, is not decided; today only five fields do | A follow-up issue for the owner (SPEC §7.2) |
| P3 | S32's dialog „Aus dem Produktverzeichnis übernehmen“ (`from-directory-dialog`) reads the search always signed in, but without `fresh`: a search read anonymously in the same tab may answer it from the browser cache for up to an hour. Not in the row (TD-117 names S40 and S42) | One argument (`search(…, true)`) in a later small batch |
| P4 | S34's overview asks S41's header once per visit of a linked candidate; the row appears after that read. If the count should be in the candidate answer instead, SPEC §8.32 and the Workspace–Directory contract change (decision 2 (b), not taken) | None now |
