# ProcureAccess — Codebase state (index)

> **Status:** split on 2026-12-04 from `docs/CODEBASE_v1.md` (485 176 characters; task S7-04, owner decision O-S7-12, `TECH_DEBT` TD-101). Its sections were moved verbatim into one file per area; two changes only: the number 2.120, which two tasks had used, is now **2.120a** (S7-01) and **2.120b** (S7-05), and §2.81 no longer says the session warning can be checked only on the E2E stack (S6-02 fixed that, TD-100). `CODEBASE_v1.md` (2026-11-16) had taken the state of the code verbatim out of `CLAUDE.md` v3 (206 000 characters); it is in the git history (`git log --oneline -- docs/CODEBASE_v1.md`). The files here carry no version number, like `TECHNICAL.md`: a task changes the file of its area in place, and git keeps the history.
> **How to use it:** read the file of an area before working on it (§1); find a task ID, a file or a type with `grep -rn "S6-20a" docs/codebase/`, a section number in §3. A task that builds something adds its section at the end of the file of its area with the next free number (after the highest number in §3), its row to §3 and its short entry to §2; its folders and files go into `layout.md`, a new manual check or operations command into `commands.md`. It changes `CLAUDE.md` only when a rule, command or convention that applies across the codebase changes, and records that in `claude-md-history.md`. A new area gets its own file and its row in §1. No file here may reach 40 000 characters (the size at which Claude Code warns for `CLAUDE.md`): split an area before it does. These files describe what is built; on a conflict SPEC, ARCHITECTURE and TESTING win.

## 1. Files by area

| File | What it describes | Sections |
|---|---|---|
| [`foundation.md`](foundation.md) | The module projects and their rules, the Platform module, Problem Details, e-mail, rate limiting and the licence notices of the API image. | 2.1, 2.2, 2.3, 2.43, 2.49, 2.53 |
| [`client-shell.md`](client-shell.md) | The Angular foundation every screen uses: plural forms, the client mapping of Problem Details, lint rules, the app shell, route change and page titles, error pages, reflow, theme and dark appearance, lazy routes, the root store, reload flows, the legal pages, the pre-pilot polish, the server's days on the client, the accessibility defects of S8-03. | 2.4, 2.5, 2.6, 2.7, 2.8, 2.9, 2.10, 2.11, 2.12, 2.13, 2.45, 2.86, 2.88, 2.89, 2.132, 2.135, 2.146, 2.152 |
| [`catalog.md`](catalog.md) | The Catalog module: releases and their folder format, validation, import and activation, filter dimensions, priority resolution, the criteria endpoint, the test release, criterion splits. | 2.14, 2.15, 2.16, 2.17, 2.18, 2.19, 2.20, 2.21, 2.22, 2.23, 2.24, 2.25, 2.28, 2.46, 2.47, 2.129 |
| [`configurator.md`](configurator.md) | The configurator state on the client, S10 (steps 1 – 4) and S11 (cards, K5, decisions, search, summary, action bar), the rating legend and the design fidelity of S10 and S11. | 2.29, 2.30, 2.31, 2.32, 2.33, 2.34, 2.35, 2.36, 2.37, 2.38, 2.39, 2.82, 2.83 |
| [`export.md`](export.md) | The anonymous export pipeline, its texts, CSV and XLSX, and the export dialog S13. | 2.40, 2.41, 2.42, 2.44 |
| [`session.md`](session.md) | The cookie session and antiforgery, the Data Protection key store, sign-in S01 with the overlay, the legacy auth cleanup, the session hardening and warning, the return after the sign-in, role changes in a running session, the session marker by which a tab in use notices another user. | 2.26, 2.50, 2.51, 2.52, 2.65, 2.80, 2.81, 2.92, 2.125, 2.154 |
| [`accounts.md`](accounts.md) | Account actions, registration and confirmation, password reset and lockout, the E2E users, contributor profiles and roles (M3.4 groundwork), the users in IdentityAccess and their foreign keys, mail and token hygiene, the rate limits of sign-in and organisation creation, the contributor-profile endpoints with S50 and the shared profile chooser. | 2.27, 2.48, 2.54, 2.55, 2.56, 2.57, 2.58, 2.87, 2.90, 2.95, 2.96, 2.147 |
| [`organisations.md`](organisations.md) | The organisation domain and tenancy, the organisation endpoints and screens, invitations, the signed-in header states and the organisation switch. | 2.59, 2.60, 2.61, 2.62, 2.63, 2.64 |
| [`saved-lists.md`](saved-lists.md) | Configurator persistence, saving, changing, copying, exporting and deleting a saved list (server and client), share links with S15 and S16, the reload of S12. Optimistic locking of the saved lists: `concurrency.md`. | 2.67, 2.68, 2.69, 2.70, 2.71, 2.72, 2.73, 2.74, 2.130 |
| [`account-settings.md`](account-settings.md) | The personal data export, the user preferences, the settings page S60, the account deletion and the account page S61, with the parts of the workspace they cover. | 2.66, 2.75, 2.76, 2.77, 2.78, 2.79, 2.102, 2.120b |
| [`workspace-projects.md`](workspace-projects.md) | Procurement projects on the server and the client (S30, S31, S32), the project copy of a criteria list, the retired legacy proposals, the workspace correctness of S7-08 and the assignment of a project's list. | 2.93, 2.94, 2.97, 2.99, 2.100, 2.105, 2.121, 2.123 |
| [`workspace-candidates.md`](workspace-candidates.md) | Candidate products, evidences and assessments on the server and the client (S33, S34, S34a, S34b), removing a candidate and the Reader view, journey J2. Optimistic locking and S37: `concurrency.md`; publishing a candidate: `directory-domain.md` §2.149, its screen S35 §2.156, the published state on S34, S35 updating and the withdrawal S36 §2.160. | 2.98, 2.101, 2.103, 2.107, 2.108, 2.109, 2.112, 2.113, 2.156, 2.160, 2.161 |
| [`concurrency.md`](concurrency.md) | ETag and If-Match for the workspace resources, the saved lists and the project's copy (server), and the conflict dialog S37 for the workspace forms and the saved lists (client). | 2.104, 2.106, 2.110, 2.111 |
| [`directory-domain.md`](directory-domain.md) | The Directory module's write side: products and published entries with immutable versions, `PublishedEntryFactory` and its input contract, the product-identity resolver with cross-release matching, the test directory of the seeder, Flow B on the server (the publication endpoint of the Workspace and the gateway of the Directory), the published state on the candidate views, the withdrawal of an entry with the content purge of a report, the endpoint of the identity matches, Flow D on the server (the experience report, the product request, the criteria a report may assess), Flow E on the server (publication and republication of a vendor or auditor, the preview of the entry card), the list „Meine Beiträge“ on the server. | 2.126, 2.127, 2.134, 2.137, 2.149, 2.151, 2.153, 2.155, 2.158, 2.159, 2.162, 2.163, 2.164 |
| [`directory-read.md`](directory-read.md) | The Directory module's read side: the public search, the read projections of the product page, the entry detail and the comparison with a criteria list. | 2.136, 2.138, 2.140 |
| [`directory-client.md`](directory-client.md) | The directory search S40, the domain components K1 – K4 with the entry row, entry card and report card, the product page S41 and the entry detail S42; the retired legacy directory; the experience report S51 with its criteria list; „Meine Beiträge“ S53. | 2.139, 2.141, 2.142, 2.143, 2.148, 2.165, 2.166 |
| [`operations.md`](operations.md) | The nightly backup and its completion, `TECHNICAL.md` and the README, deployment hardening, staging from CI, the release check. | 2.115, 2.117, 2.119, 2.122, 2.124, 2.131 |
| [`quality.md`](quality.md) | The quick-win batches, the CI smokes, the Dependabot batches, the causes of E2E failures and of the flaky usage-event unit test, the Firefox workarounds, the guide for the manual accessibility pass, the E2E stack's own environment. | 2.84, 2.85, 2.91, 2.114, 2.116, 2.118, 2.120a, 2.128, 2.133, 2.144, 2.145, 2.150, 2.157 |
| [`layout.md`](layout.md) | The repository layout in detail: every folder with its files and the task that built it (former §3) | – |
| [`commands.md`](commands.md) | The commands in full: manual API checks, migrations of every module context, key ring, `catalog import`/`activate`, `roles`, tests and checks (former §4) | – |
| [`claude-md-history.md`](claude-md-history.md) | The change history of `CLAUDE.md` (former §1) | – |

## 2. What is built — summary

Moved verbatim from the paragraph „State of the code“ of `CLAUDE.md` §3 on 2026-11-24 (S6-09, `TECH_DEBT_v5.md` TD-78: `CLAUDE.md` was at its limit of 40 000 characters); its last sentence „Next: migration step 1 …“ was dropped, because the sprint plan and the roadmap say what comes next. A task that builds something adds its short entry here and its section to the file of its area (§1; „below“ until the split of S7-04).

migration step 0 is done (sprint 01), parts of steps 1–3 are built: the module projects under `src/` (Platform, Catalog, IdentityAccess and Configurator with their own contexts; the Configurator and Export endpoints), the catalog with releases, the configurator S10/S11 and the anonymous export, the cookie session with registration, password reset and lockout, organisations with members and invitations (S20, S21, the invitation page), the signed-in header states with the organisation switch; the legacy account screens are gone (S5-10; the settings page in S5-25b, replaced by S60 in S5-26; the profile in S5-28b, replaced by S61); the personal data export (S5-27); the persistence of saved lists with `IConfigurationReader` and the export source of saved lists (S5-19); saving, reading and listing them, with the draft check the anonymous export shares (S5-20a); on the client „Liste speichern“ with the draft kept across the sign-in, S12, S14 and a saved list read only (S5-20b); changing a decision or the selection, deleting a list, its copy to the active release and its export, on the server (S5-21a) and on the client with J1 complete (S5-21b); the weight range served by the API, the `no-store` default, S13 leading to a too-long note and „Noch nicht gespeichert“ (S5-22); share links of saved lists on the server: Platform's `ShareLink`, the management endpoints and the anonymous read `GET /api/v1/shared/{token}` (S5-23); the share dialog S15 with the expiry dates the server serves and the shared list S16 at `/geteilt/:token` without an account (S5-24); the user preferences with `GET`/`PUT /api/v1/account/preferences` (S5-25a), applied on the client by `withSettings` (S5-25b), and the settings page S60 at `/einstellungen` (S5-26); the account deletion on the server, `DELETE /api/v1/account` with the organisation rules (S5-28a); the account page S61 at `/konto` with the export download and the deletion dialog (S5-28b); the session hardening of step 4 (S5-29, rules below); the session warning and the completed login overlay, step 4 done (S5-30); the rating legend `pa-rating-legend` once above the list on S11, a saved list and S16 (S5-31); S10 and S11 matched to their Figma frames (S5-32); the users in the IdentityAccess module: the Identity tables in its context with their rows, the account, sign-in and organisation endpoints, `GET /api/me`, the `roles` command and the seeded users (S6-10a), and the foreign keys of the module's tables onto the users (S6-10b); of step 5, the Workspace module with its own context: projects (S6-11; `withWorkspace()`, S30, S31: S6-13; S32: S6-14), candidates with test status and evidences (S6-15; S33, S34 with K1: S6-16), a project's own copy of a list (S6-12a; S11 of the copy: S6-12b), assessments (S6-18), projects in account deletion and data export (S6-25), ETag and `If-Match` on projects, candidates, evidences and lists (S6-20a/b). The legacy projects `API`, `DAL`, `MODELS`, `SERVICES` and their screens remain until their step replaces them.

Not named in that paragraph, added with the move (S6-09): the CI smokes of the dev server and of the chunk cache header (S6-07, §2.85), the root store (S6-24, §2.86), the reload flows (S6-27, §2.88), the legal pages S71 (S6-28, §2.89), the return to the guarded page after the sign-in (S6-03, §2.92), the legacy proposals retired (S6-23, §2.94), the mail and token hygiene (S6-05, §2.95), the rate limits of sign-in and organisation creation (S6-26, §2.96), the evidence tab S34a (S6-17, §2.107), the assessment tab S34b (S6-19a/b, §2.108, §2.109), the conflict dialog S37 (S6-21a/b, §2.110, §2.111), removing a candidate and the Reader view (S6-22a, §2.112), J2 up to the assessment (S6-22b, §2.113), the nightly backup and the rehearsed restore (S6-29, §2.115).

Added after the move: `docs/TECHNICAL.md` as the operations and onboarding document with the tested metric queries of R-MET-02, and the README (S6-30, §2.117). The quick wins of S7-02 (§2.118): a raced duplicate evidence answers 400, one reader for the duration settings, the Identity remnants out of SERVICES and MODELS, the log sink after the migrations, the page title of a second confirmation link. Also the deployment hardening — host ports on the loopback, the public-address settings with their start-up check, the health route through the client's nginx and the proxy check (S7-09, §2.119). The causes of the E2E failures on `main` named and fixed, the shared keyboard helpers of the specs and the focus return of the compact menu (S7-01, §2.120). The workspace's two correctness gaps closed: the copy of an archived project refused on the server, and the project's row lock in the assignment of a list and the save of an assessment (S7-08, §2.121). Staging is deployed from GitHub by a workflow started by hand, with a smoke check of the public address afterwards (S7-10, §2.122). Assigning or replacing a project's list from S32 through a dialog, and the assignment moves the project's last change (S7-07, §2.123). The backup completed: a plausibility check refuses the dump of an emptied or not migrated database, an off-host copy to an S3 bucket, and the `watch` service that alerts by e-mail (S7-11, §2.124). The `roles` command's texts say what the session does since S5-29 — a role change reaches a running session with its next request —, and a tab whose probe shows another user than it held ends the previous user's page (S7-12, §2.125). Migration step 6 has started: the Directory module owns its tables — product identities, published entries and their immutable versions —, with the immutability interceptor and the content purge scope; no factory and no endpoint yet (S7-21, §2.126). `PublishedEntryFactory` is the one way to create an entry or a version, with `PublicationRequest` in `Directory.Contracts` as the one input of the three write paths; no write path and no endpoint yet (S7-22, §2.127). `ProductIdentityResolver` offers stored products by the trigram similarity of their names (`pg_trgm`) for every path and never links or merges by itself; `ICatalogReleaseMatching` and the Directory's `CrossReleaseProjection` show a statement against a list of another catalog release, with `NotCoveredByThisRelease` as its own value (S7-23, §2.134). A criterion can name several successors, so a release can split one: the table `catalog."CriterionSuccessors"` replaces the column `SupersededByKey`, the import stores a split, and the copy of a saved list gives a split criterion's decision to every part (S7-20, §2.129). S12 offers „Kriterien neu laden“ after a release change, like S13 (S7-13, §2.130). The release check runs in a workflow started by hand that also builds the production images, and it refuses a missing or default public address (S7-14, §2.131). The pre-pilot polish of S7-16 (§2.132): one 🔧 time zone `App:TimeZone` for every calendar day the API names, `.contrast-more` without colours of its own until H2, one content-link style. The German guide for the tester's manual accessibility pass of M2 – M5, `docs/a11y_pruefanleitung_v1.md` (S7-17, §2.133). The dark theme released with the Figma dark values pinned, the contrast pairs checked in both appearances and axe on every reflow page (S7-19, §2.135). The public directory search `GET /api/v1/directory/products`: a product with one visible entry that meets every filter, searched in name and vendor, sorted only by name, latest publication or number of entries, 20 per page, facts only, cached as a public answer; „Mit Konformitätsbericht“ waits for the conformance report (S7-25, §2.136). The development and E2E stacks show a filled directory: 25 invented products with entries of both channels and all three origins, published at startup with the test release through the identity resolver and the factory only, under four seeded contributor profiles without a user (S7-24, §2.137). The read projections of the product page in the public variant: `GET /api/v1/directory/products/{id}` and `…/{id}/entries` with the test-result entries of both channels (`wasTested`, the stored `documentation`, the eight counts against the entry's own scope), the experience reports apart, the context with its source and the staleness data; the two-signal contract tests; the entry detail and the comparison with a criteria list follow with S7-27b (S7-27a, §2.138). The directory search S40 at `/produkte`: search text, filters in layer order with the exclusions of S10, sort and page in the URL query, the count announced, `pa-product-result` with facts only, `mat-paginator` with German labels above 20 results; „Produkte“ in the header and on the start page lead there, the legacy list is no longer linked (S7-26, §2.139). The entry detail `GET /api/v1/directory/entries/{id}` with the assessment per criterion and earlier versions, and the comparison of entries with a criteria list of the caller's organisation (`configurationId`): authenticated, never cached, 404 for another organisation's list, `notCovered` across catalog releases, derived procedure answers (S7-27b, §2.140). The domain components of the product page S41 on the client: K1 in the directory scopes with its eighth row, K2, K3, K4, `pa-entry-row`, `pa-entry-card` and the report card, each with component tests (S7-28a, §2.141). The product page S41 at `/produkte/:id`: header facts, the notice without verdict, the two channel sections with rows, cards and the experience reports, sort, the compare select with the organisation's lists and the copies of its running projects, copy link; the results of S40 link to it, and the project list names each project's list copy (S7-28b, §2.142). The entry detail S42 at `/eintraege/:id` (`?fassung=<n>` an earlier version): the full card, the table „Einschätzung je Kriterium“ with its filter and the legend, the version links; it compares with the list chosen on S41, remembered in memory; the cards of S41 link to it (S7-29, §2.143). The flaky usage-event unit test explained and fixed: its fake store announced a call before it had stored the batch (S8-01, §2.144). The quick wins of S8-02 (§2.145): the host without the Identity package, dead Sass removed, one lock-waiter helper for the integration tests, the SMTP relay named once in compose, an advisory lock in `catalog import`, the deploy hook's `curl` exit code, the registration and its token in one transaction. The client shows every date of the server on the server's day: `GET /api/v1/settings` serves the 🔧 `App:TimeZone`, a guard waits for it on the pages that show such a date, and one formatter uses it (S8-07, §2.146). Contributor profiles: `GET` and `POST /api/v1/contributor-profiles` for the signed-in user's own profiles (confirmed address, no organisation; the display name in normal form, 409 `display-name-taken`; name and kind fixed), S50 at `/beitragen/profil` and as a dialog, and `pa-profile-chooser`, the one profile choice S35, S51 and S55 will use (S8-12, §2.147). Flow B on the server: `POST /api/v1/candidates/{id}/publication` publishes a candidate as „Unabhängige Angaben“ — blocked without a definite test status or a list (422), the scope of the project's list, the product through the shared resolver, idempotent per `clientRequestId`, again only under the first profile (409 `profile-mismatch`), one request per entry at a time (`EntryRowLock`, 409) — through `IPublicationGateway` into `PublishedEntryFactory`; (S8-10a, §2.149). The candidate and project answers say whether a candidate is published — since when, under which profile name, whether the profile is the caller's and whether something changed since (`StatementChangedAt`) —, read from the directory through `ICandidateEntries` and stored nowhere in the workspace; a removed candidate's entry stays and forgets the candidate (S8-10b, §2.151). An entry of every kind is withdrawn through `DELETE /api/v1/directory/entries/{id}` — by the user of its contributor profile, a project's entry also by an Editor or Owner of the organisation (`IEntrySourceAuthorizer`) —, under the row lock of the republication, without deleting a row; an experience report loses its personal content on every version in the same save; the product page, its entries and the entry detail are cached for 🔧 five minutes (S8-11, §2.153). The legacy directory is gone: `/products`, `/product/:id`, `/favorites`, `withProducts()` / `withFavorites()` with the product read at app start, `ProductsController` (ARC-05 without exception) and the legacy product tables (migration `RetireLegacyProducts`); the legacy filter `/filters` keeps only its criteria steps until S8-31 (S8-25, §2.148). The E2E stack runs in its own environment `E2E`: no rebuild, no Swagger, the default public addresses refused as in a deployment, and a seeded account deleted within one stack created again with its organisation membership (S8-04, §2.150). Three accessibility defects fixed without the tester: S80 shown again in place gives title, focus and announcement again; the session warning scrolls as one panel at 400 % zoom, so the axe suppression list is empty again; an appearance or contrast switch suspends CSS transitions, so no colour ripples down the DOM under reduced motion (S8-03, §2.152). A tab in use notices another user: every signed-in answer carries the opaque session marker `X-Session-Marker`, a changed marker makes the tab ask the probe, and another user ends the previous user's page with a visible, announced notice; a switch of the organisation outside S21 is announced (S8-05, §2.154). The identity matches `GET /api/v1/directory/products/identity-matches`: the resolver's products for a name, to every signed-in user, the name 3 – 200 characters, 30 per minute per user — the one source of S35 step 1, S55 and the hint of S33 (S8-14a, §2.155). S35 „Eintrag veröffentlichen“ with its blocked states, four steps, the way back from S34b and the success page, the publish button on S34 and the focus on S34a's test status (S8-14b, §2.156). Every project on Npgsql EF 10.0.4, Angular 22.3.2 and Playwright 1.65.2 through the weekly Dependabot batch (S8-08, §2.157). Flow D on the server: `POST /api/v1/directory/products/{id}/contributions` publishes an experience report about an existing product under a profile of the caller — always a new entry, only with consent to the current consent text, without an organisation, with assessments only of the criteria and levels the catalog offers for the stated app types (new `ICatalogReportCriteria`), 5 per hour and 20 per day per user (S8-13a, §2.158). The product request `POST /api/v1/directory/product-identity-requests` (name, vendor, optional website; stored with the account that asked, never public, 5 per day per user) and `GET /api/v1/directory/contribution-criteria`, the criteria and levels a report may assess — the same resolution the report endpoint checks against (S8-13b, §2.159). S34 shows a candidate's entry — the day, the profile, „Eintrag aktualisieren“ in the title row for the profile's user with the changed-since hint, the hint about another user's profile —, S35 updates with the profile fixed, the withdrawal dialog S36 shared with S53 withdraws the entry, and removing a published candidate says that its entry stays (S8-15a, §2.160). Journey J2 runs complete by keyboard, from the publication blocked by „Nicht bekannt“ through S42 and S41 to the update and the withdrawal; the directory counts of the E2E specs follow the answer their page received, and „Zum Prüfnachweis“ of S35 puts the focus on S34a's test status in the app too (S8-15b, §2.161). Flow E on the server: `POST /api/v1/directory/vendor-publications` and `PUT …/{entryId}` publish and republish a test result of the vendor side under a vendor or auditor profile, without an organisation — a product of the directory or a new one, the context with the exclusions of the active release, „geprüft“ with its evidences, no assessments or the whole scope of the catalog, and a consent record with every version that no answer shows; republication only under the same profile, with the entry's row lock, never after a withdrawal (S8-17a, §2.162). `POST …/vendor-publications/preview` and `…/{entryId}/preview` answer the entry card the product page would show for a statement — built by the factory, projected by the product page's reader, nothing stored (S8-17b, §2.163). `GET /api/v1/directory/my-contributions` lists everything an account published under its own profiles — every kind and state, withdrawn entries with their date, no id of a profile or the account (S8-18a, §2.164). S51 „Erfahrungsbericht“ at `/produkte/:id/erfahrungsbericht`, signed in only: profile choice, narrative, assistive technology, version, app types, the criteria list grouped by product part and searchable, the consent with its text version, validation on submit; S41 links to it, shows the thanks afterwards and reads past the browser cache while signed in (S8-16a, §2.165). S53 at `/beitragen` shows the list of S8-18a with `pa-contribution-item`, withdraws through the shared S36 with the text of each kind, and „Beitragen“ is in the header in every state (S8-18b, §2.166).

## 3. Sections by number

Every section of the former `CODEBASE_v1.md` §2 with its task and its file. Protocols and older document versions cite these numbers as „CODEBASE §2.n“.

| § | Task | Title | File |
|---|---|---|---|
| 2.1 | S1-04 – S2-06 | Step 0, sprint 01 and the module skeleton | [`foundation.md`](foundation.md) |
| 2.2 | S2-07 | Platform module filled | [`foundation.md`](foundation.md) |
| 2.3 | S2-10 | Problem Details | [`foundation.md`](foundation.md) |
| 2.4 | S2-12 | Plural forms | [`client-shell.md`](client-shell.md) |
| 2.5 | S2-11 | Client mapping of Problem Details | [`client-shell.md`](client-shell.md) |
| 2.6 | S2-14 | TypeScript lint rules | [`client-shell.md`](client-shell.md) |
| 2.7 | S3-26 | ESLint for `e2e/` and `scripts/` | [`client-shell.md`](client-shell.md) |
| 2.8 | S2-15 | App shell | [`client-shell.md`](client-shell.md) |
| 2.9 | S2-16 | Route change | [`client-shell.md`](client-shell.md) |
| 2.10 | S2-17 | Start page, error pages and system states | [`client-shell.md`](client-shell.md) |
| 2.11 | S2-18 | Reflow | [`client-shell.md`](client-shell.md) |
| 2.12 | S3-09 | Theme foundation | [`client-shell.md`](client-shell.md) |
| 2.13 | S3-10 | Dark appearance in axe | [`client-shell.md`](client-shell.md) |
| 2.14 | S3-12 | Catalog core | [`catalog.md`](catalog.md) |
| 2.15 | S3-13 | Filter dimensions and rules | [`catalog.md`](catalog.md) |
| 2.16 | S3-14 | MiniCatalog and catalog builders | [`catalog.md`](catalog.md) |
| 2.17 | S3-15 | Release folder format and validation | [`catalog.md`](catalog.md) |
| 2.18 | S3-16 | Catalog import | [`catalog.md`](catalog.md) |
| 2.19 | S3-17 | Catalog activation and cache | [`catalog.md`](catalog.md) |
| 2.20 | S3-18 | Legacy seed | [`catalog.md`](catalog.md) |
| 2.21 | S3-19 | Catalog filter options | [`catalog.md`](catalog.md) |
| 2.22 | S3-20a | Priority resolution and selection check | [`catalog.md`](catalog.md) |
| 2.23 | S3-20b | Criteria endpoint | [`catalog.md`](catalog.md) |
| 2.24 | S3-21 | Criteria-suggestion link | [`catalog.md`](catalog.md) |
| 2.25 | S4-05 | Every release folder is validated in CI | [`catalog.md`](catalog.md) |
| 2.26 | S3-24 | Data Protection key store | [`session.md`](session.md) |
| 2.27 | S4-03 | Account actions | [`accounts.md`](accounts.md) |
| 2.28 | S4-08 | Test catalog release | [`catalog.md`](catalog.md) |
| 2.29 | S4-09 | Configurator state | [`configurator.md`](configurator.md) |
| 2.30 | S4-10 | S10 frame and step 1 | [`configurator.md`](configurator.md) |
| 2.31 | S4-11 | S10 steps 2–4 | [`configurator.md`](configurator.md) |
| 2.32 | S4-12 | S10 reset, summary, hand-over and legacy switch | [`configurator.md`](configurator.md) |
| 2.33 | S4-14 | S11 list state | [`configurator.md`](configurator.md) |
| 2.34 | S4-15a | S11 cards and K5 | [`configurator.md`](configurator.md) |
| 2.35 | S4-15b | Catalog sections of the panel | [`configurator.md`](configurator.md) |
| 2.36 | S4-16 | Override, include/exclude and notes | [`configurator.md`](configurator.md) |
| 2.37 | S4-17 | Search, filter and empty states of S11 | [`configurator.md`](configurator.md) |
| 2.38 | S4-18a | S11 summary, notices, suggestion link and action bar | [`configurator.md`](configurator.md) |
| 2.39 | S4-18b | The first `CriteriaListShown` caller | [`configurator.md`](configurator.md) |
| 2.40 | S4-19 | Export pipeline | [`export.md`](export.md) |
| 2.41 | S4-20a | Export texts and CSV | [`export.md`](export.md) |
| 2.42 | S4-20b | XLSX | [`export.md`](export.md) |
| 2.43 | S4-21a | Rate limiting and client IP | [`foundation.md`](foundation.md) |
| 2.44 | S4-21b | Export dialog S13 | [`export.md`](export.md) |
| 2.45 | S4-22 | Lazy routes and bundle budget | [`client-shell.md`](client-shell.md) |
| 2.46 | S4-23 | Language of the catalog answers | [`catalog.md`](catalog.md) |
| 2.47 | S4-24 | Short description | [`catalog.md`](catalog.md) |
| 2.48 | S4-25 | M3.4 groundwork | [`accounts.md`](accounts.md) |
| 2.49 | S4-27 | Licence notices of the API image | [`foundation.md`](foundation.md) |
| 2.50 | S5-07 | Cookie session and antiforgery, server part | [`session.md`](session.md) |
| 2.51 | S5-08 | Client on the cookie session, JWT removed | [`session.md`](session.md) |
| 2.52 | S5-09 | Sign-in S01, overlay and sign-out | [`session.md`](session.md) |
| 2.53 | S5-11 | E-mail | [`foundation.md`](foundation.md) |
| 2.54 | S5-12a | Registration and address confirmation, server part | [`accounts.md`](accounts.md) |
| 2.55 | S5-12b | Registration and address confirmation, client part | [`accounts.md`](accounts.md) |
| 2.56 | S5-13a | Password reset and lockout, server part | [`accounts.md`](accounts.md) |
| 2.57 | S5-13b | Password reset S03 and the lockout note, client part | [`accounts.md`](accounts.md) |
| 2.58 | S5-14 | E2E users and journey J8 | [`accounts.md`](accounts.md) |
| 2.59 | S5-15 | Organisation domain and tenancy | [`organisations.md`](organisations.md) |
| 2.60 | S5-16a | Organisation endpoints, server part | [`organisations.md`](organisations.md) |
| 2.61 | S5-16b | Organisation screens, client part | [`organisations.md`](organisations.md) |
| 2.62 | S5-17a | Invitations by e-mail, server part | [`organisations.md`](organisations.md) |
| 2.63 | S5-17b | Invitation screens, client part | [`organisations.md`](organisations.md) |
| 2.64 | S5-18 | Signed-in header states and organisation switch | [`organisations.md`](organisations.md) |
| 2.65 | S5-10 | Legacy auth cleanup | [`session.md`](session.md) |
| 2.66 | S5-27 | Personal data export | [`account-settings.md`](account-settings.md) |
| 2.67 | S5-19 | Configurator persistence | [`saved-lists.md`](saved-lists.md) |
| 2.68 | S5-20a | Saved-list endpoints and the shared draft check | [`saved-lists.md`](saved-lists.md) |
| 2.69 | S5-20b | Saved lists on the client: S12, S14, a saved list | [`saved-lists.md`](saved-lists.md) |
| 2.70 | S5-21a | Changing, deleting, copying and exporting a saved list, server part | [`saved-lists.md`](saved-lists.md) |
| 2.71 | S5-21b | Saved lists on the client: edit, „Auswahl ändern“, copy, export, delete | [`saved-lists.md`](saved-lists.md) |
| 2.72 | S5-22 | Saved-list debt: weight range, too-long note, unsaved state, no-store | [`saved-lists.md`](saved-lists.md) |
| 2.73 | S5-23 | Share links: model, management API, anonymous read | [`saved-lists.md`](saved-lists.md) |
| 2.74 | S5-24 | Share dialog S15 and shared list S16 | [`saved-lists.md`](saved-lists.md) |
| 2.75 | S5-25a | User preferences, server part | [`account-settings.md`](account-settings.md) |
| 2.76 | S5-25b | User preferences, client part | [`account-settings.md`](account-settings.md) |
| 2.77 | S5-26 | Settings page S60 | [`account-settings.md`](account-settings.md) |
| 2.78 | S5-28a | Account deletion, server part | [`account-settings.md`](account-settings.md) |
| 2.79 | S5-28b | Account page S61 and the legacy profile removed | [`account-settings.md`](account-settings.md) |
| 2.80 | S5-29 | Session hardening | [`session.md`](session.md) |
| 2.81 | S5-30 | Session warning and the completed login overlay | [`session.md`](session.md) |
| 2.82 | S5-31 | Rating legend above the criteria lists | [`configurator.md`](configurator.md) |
| 2.83 | S5-32 | Design fidelity of S10 and S11 | [`configurator.md`](configurator.md) |
| 2.84 | S6-02 | Quick wins of sprint 06 | [`quality.md`](quality.md) |
| 2.85 | S6-07 | CI smoke: dev server and cache header of lazy chunks | [`quality.md`](quality.md) |
| 2.86 | S6-24 | Root store and the M5 entries of `LEGACY_EXCEPTIONS` | [`client-shell.md`](client-shell.md) |
| 2.87 | S6-10a | Users in the IdentityAccess module, part a | [`accounts.md`](accounts.md) |
| 2.88 | S6-27 | Reload flows: lost lazy chunk and release change in S13 | [`client-shell.md`](client-shell.md) |
| 2.89 | S6-28 | Legal pages from Markdown with the placeholder check | [`client-shell.md`](client-shell.md) |
| 2.90 | S6-10b | Foreign keys onto the users and the clean-up, part b | [`accounts.md`](accounts.md) |
| 2.91 | S6-08 | Dependabot batch and `npm audit fix` | [`quality.md`](quality.md) |
| 2.92 | S6-03 | Return to the guarded page after the sign-in | [`session.md`](session.md) |
| 2.93 | S6-11 | Procurement projects on the server | [`workspace-projects.md`](workspace-projects.md) |
| 2.94 | S6-23 | Legacy proposals retired | [`workspace-projects.md`](workspace-projects.md) |
| 2.95 | S6-05 | Mail and token hygiene: SMTP timeout, token clean-up, nginx error log | [`accounts.md`](accounts.md) |
| 2.96 | S6-26 | Rate limits of sign-in and organisation creation | [`accounts.md`](accounts.md) |
| 2.97 | S6-13 | Procurement projects on the client: S30, S31, the S32 placeholder | [`workspace-projects.md`](workspace-projects.md) |
| 2.98 | S6-15 | Candidate products on the server | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.99 | S6-12a | Project copy of a criteria list on the server | [`workspace-projects.md`](workspace-projects.md) |
| 2.100 | S6-12b | Project copy of a criteria list on the client | [`workspace-projects.md`](workspace-projects.md) |
| 2.101 | S6-18 | Assessments of candidate products on the server | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.102 | S6-25 | Projects in the account deletion and the personal data export | [`account-settings.md`](account-settings.md) |
| 2.103 | S6-16 | Candidate products on the client: S33, S34 with its tabs and the overview, K1 | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.104 | S6-20a | Optimistic locking of the workspace resources: ETag and If-Match | [`concurrency.md`](concurrency.md) |
| 2.105 | S6-14 | Project overview S32, the dialog „Projekt bearbeiten“ and `pa-breadcrumb` | [`workspace-projects.md`](workspace-projects.md) |
| 2.106 | S6-20b | Optimistic locking of the saved lists and the project's copy | [`concurrency.md`](concurrency.md) |
| 2.107 | S6-17 | The evidence tab S34a on the client | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.108 | S6-19a | The assessment tab S34b, part a: K6 and autosave | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.109 | S6-19b | The assessment tab S34b, part b: progress, filter, legend | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.110 | S6-21a | The conflict dialog S37 for the workspace forms | [`concurrency.md`](concurrency.md) |
| 2.111 | S6-21b | The conflict dialog S37 for the saved lists | [`concurrency.md`](concurrency.md) |
| 2.112 | S6-22a | Removing a candidate and the Reader view of S34 | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.113 | S6-22b | Journey J2 up to the assessment | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.114 | S6-06 | The Firefox crash in axe runs and the S10 fade-in | [`quality.md`](quality.md) |
| 2.115 | S6-29 | Nightly backup and rehearsed restore | [`operations.md`](operations.md) |
| 2.116 | #434 | The Firefox workarounds of the E2E specs retired | [`quality.md`](quality.md) |
| 2.117 | S6-30 | `TECHNICAL.md` and the README | [`operations.md`](operations.md) |
| 2.118 | S7-02 | Quick wins: evidence race, duration reader, legacy remnants, log sink, page title | [`quality.md`](quality.md) |
| 2.119 | S7-09 | Deployment hardening: ports, public-address settings, health route | [`operations.md`](operations.md) |
| 2.120a | S7-01 | The causes of the E2E failures on `main` | [`quality.md`](quality.md) |
| 2.120b | S7-05 | Assessments in the personal data export | [`account-settings.md`](account-settings.md) |
| 2.121 | S7-08 | Workspace correctness: the archived copy on the server, lock and copy as one step | [`workspace-projects.md`](workspace-projects.md) |
| 2.122 | S7-10 | Staging from CI: deploy workflow and smoke check | [`operations.md`](operations.md) |
| 2.123 | S7-07 | Assigning or replacing a project's list on S32 | [`workspace-projects.md`](workspace-projects.md) |
| 2.124 | S7-11 | Backup completion: plausibility check, off-host copy, alert | [`operations.md`](operations.md) |
| 2.125 | S7-12 | Role changes in a running session, another user in another tab | [`session.md`](session.md) |
| 2.126 | S7-21 | Directory domain: products, published entries, immutable versions | [`directory-domain.md`](directory-domain.md) |
| 2.127 | S7-22 | `PublishedEntryFactory` and its input contract | [`directory-domain.md`](directory-domain.md) |
| 2.128 | S7-03 | Dependabot batch, transitive majors ignored | [`quality.md`](quality.md) |
| 2.129 | S7-20 | Criterion splits: several successors | [`catalog.md`](catalog.md) |
| 2.130 | S7-13 | S12 reloads the criteria after a release change | [`saved-lists.md`](saved-lists.md) |
| 2.131 | S7-14 | Release check workflow and the public address | [`operations.md`](operations.md) |
| 2.132 | S7-16 | Pre-pilot polish: one time zone, `.contrast-more`, content links | [`client-shell.md`](client-shell.md) |
| 2.133 | S7-17 | Guide for the manual accessibility pass | [`quality.md`](quality.md) |
| 2.134 | S7-23 | Product-identity resolver and cross-release matching | [`directory-domain.md`](directory-domain.md) |
| 2.135 | S7-19 | Dark theme released | [`client-shell.md`](client-shell.md) |
| 2.136 | S7-25 | Directory search on the server | [`directory-read.md`](directory-read.md) |
| 2.137 | S7-24 | Test directory in the development and E2E seeder | [`directory-domain.md`](directory-domain.md) |
| 2.138 | S7-27a | Read projections of the product page | [`directory-read.md`](directory-read.md) |
| 2.139 | S7-26 | Directory search S40 | [`directory-client.md`](directory-client.md) |
| 2.140 | S7-27b | Entry detail and comparison with a criteria list | [`directory-read.md`](directory-read.md) |
| 2.141 | S7-28a | Domain components K1 – K4, entry row, entry card and report card | [`directory-client.md`](directory-client.md) |
| 2.142 | S7-28b | Product page S41 | [`directory-client.md`](directory-client.md) |
| 2.143 | S7-29 | Entry detail S42 | [`directory-client.md`](directory-client.md) |
| 2.144 | S8-01 | The cause of the flaky usage-event unit test | [`quality.md`](quality.md) |
| 2.145 | S8-02 | Quick wins: host package, dead Sass, lock-waiter helper, SMTP variables, importer lock, hook exit code, registration transaction | [`quality.md`](quality.md) |
| 2.146 | S8-07 | The server's days on the client | [`client-shell.md`](client-shell.md) |
| 2.147 | S8-12 | Contributor profiles: endpoints, S50 and the profile chooser | [`accounts.md`](accounts.md) |
| 2.148 | S8-25 | The legacy directory retired | [`directory-client.md`](directory-client.md) |
| 2.149 | S8-10a | Flow B on the server: publishing a candidate | [`directory-domain.md`](directory-domain.md) |
| 2.150 | S8-04 | The E2E stack in its own environment `E2E` | [`quality.md`](quality.md) |
| 2.151 | S8-10b | The published state of a candidate, the changed-since stamp, the entry of a removed candidate | [`directory-domain.md`](directory-domain.md) |
| 2.152 | S8-03 | Accessibility defects without the tester: S80 again, the session warning at 400 %, the appearance switch | [`client-shell.md`](client-shell.md) |
| 2.153 | S8-11 | Withdrawal of an entry of every kind, the content purge of a report, the cache age of the entry reads | [`directory-domain.md`](directory-domain.md) |
| 2.154 | S8-05 | A tab in use notices another user (session marker), the notice why the page changed, the organisation switch announced | [`session.md`](session.md) |
| 2.155 | S8-14a | The identity matches | [`directory-domain.md`](directory-domain.md) |
| 2.156 | S8-14b | S35 „Eintrag veröffentlichen“ on the client | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.157 | S8-08 | Dependabot weekly batch, the ignores of S7-03 held | [`quality.md`](quality.md) |
| 2.158 | S8-13a | Flow D on the server: the experience report | [`directory-domain.md`](directory-domain.md) |
| 2.159 | S8-13b | Flow D on the server: the product request and the criteria a report may assess | [`directory-domain.md`](directory-domain.md) |
| 2.160 | S8-15a | The published state on S34, S35 updating, the withdrawal S36 | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.161 | S8-15b | Journey J2 complete; the focus of „Zum Prüfnachweis“ | [`workspace-candidates.md`](workspace-candidates.md) |
| 2.162 | S8-17a | Flow E on the server: a vendor or auditor publishes and republishes | [`directory-domain.md`](directory-domain.md) |
| 2.163 | S8-17b | Flow E on the server: the preview of the entry card | [`directory-domain.md`](directory-domain.md) |
| 2.164 | S8-18a | „Meine Beiträge“ on the server: the list of an account's contributions | [`directory-domain.md`](directory-domain.md) |
| 2.165 | S8-16a | S51 „Erfahrungsbericht“ and the entry point on S41 | [`directory-client.md`](directory-client.md) |
| 2.166 | S8-18b | „Meine Beiträge“ S53 in the client | [`directory-client.md`](directory-client.md) |
