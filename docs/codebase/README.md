# ProcureAccess — Codebase state (index)

> **Status:** split on 2026-12-04 from `docs/CODEBASE_v1.md` (485 176 characters; task S7-04, owner decision O-S7-12, `TECH_DEBT` TD-101). Its sections were moved verbatim into one file per area; two changes only: the number 2.120, which two tasks had used, is now **2.120a** (S7-01) and **2.120b** (S7-05), and §2.81 no longer says the session warning can be checked only on the E2E stack (S6-02 fixed that, TD-100). `CODEBASE_v1.md` (2026-11-16) had taken the state of the code verbatim out of `CLAUDE.md` v3 (206 000 characters); it is in the git history (`git log --oneline -- docs/CODEBASE_v1.md`). The files here carry no version number, like `TECHNICAL.md`: a task changes the file of its area in place, and git keeps the history. **2026-12-16 (S8-09):** the summary §2 moved to `summary.md`, and the four files above 40 000 characters were split, sections moved verbatim with their numbers — `directory-domain.md` into it, `directory-publication.md`, `directory-contributions.md` and `directory-administration.md`; `directory-client.md` into it and `contribute-client.md` (S81's client section to `directory-administration.md`); `workspace-candidates.md` into it and `workspace-directory.md`; `layout.md` into it and `layout-client.md`.
> **How to use it:** read the file of an area before working on it (§1); find a task ID, a file or a type with `grep -rn "S6-20a" docs/codebase/`, a section number in §3. A task that builds something adds its section at the end of the file of its area with the next free number (after the highest number in §3), its row to §3 and its short entry to `summary.md` (§2); its folders and files go into `layout.md` (the client's into `layout-client.md`), a new manual check or operations command into `commands.md`. It changes `CLAUDE.md` only when a rule, command or convention that applies across the codebase changes, and records that in `claude-md-history.md`. A new area gets its own file and its row in §1. No file here may reach 40 000 characters (the size at which Claude Code warns for `CLAUDE.md`): split an area before it does. These files describe what is built; on a conflict SPEC, ARCHITECTURE and TESTING win.

## 1. Files by area

| File | What it describes | Sections |
|---|---|---|
| [`foundation.md`](foundation.md) | The module projects and their rules, the Platform module, Problem Details, e-mail, rate limiting and the licence notices of the API image. | 2.1, 2.2, 2.3, 2.43, 2.49, 2.53 |
| [`client-shell.md`](client-shell.md) | The Angular foundation every screen uses: plural forms, the client mapping of Problem Details, lint rules, the app shell, route change and page titles, error pages, reflow, theme and dark appearance, lazy routes, the root store, reload flows, the legal pages, the pre-pilot polish, the server's days on the client, the accessibility defects of S8-03 and S9-03 (German server field errors, labels above the field). | 2.4, 2.5, 2.6, 2.7, 2.8, 2.9, 2.10, 2.11, 2.12, 2.13, 2.45, 2.86, 2.88, 2.89, 2.132, 2.135, 2.146, 2.152, 2.184 |
| [`catalog.md`](catalog.md) | The Catalog module: releases and their folder format, validation, import and activation, filter dimensions, priority resolution, the criteria endpoint, the test release, criterion splits. | 2.14, 2.15, 2.16, 2.17, 2.18, 2.19, 2.20, 2.21, 2.22, 2.23, 2.24, 2.25, 2.28, 2.46, 2.47, 2.129 |
| [`configurator.md`](configurator.md) | The configurator state on the client, S10 (steps 1 – 4) and S11 (cards, K5, decisions, search, summary, action bar), the rating legend and the design fidelity of S10 and S11. | 2.29, 2.30, 2.31, 2.32, 2.33, 2.34, 2.35, 2.36, 2.37, 2.38, 2.39, 2.82, 2.83 |
| [`export.md`](export.md) | The anonymous export pipeline, its texts, CSV and XLSX, and the export dialog S13. | 2.40, 2.41, 2.42, 2.44 |
| [`session.md`](session.md) | The cookie session and antiforgery, the Data Protection key store, sign-in S01 with the overlay, the legacy auth cleanup, the session hardening and warning, the return after the sign-in, role changes in a running session, the session marker by which a tab in use notices another user. | 2.26, 2.50, 2.51, 2.52, 2.65, 2.80, 2.81, 2.92, 2.125, 2.154 |
| [`accounts.md`](accounts.md) | Account actions, registration and confirmation, password reset and lockout, the E2E users, contributor profiles and roles (M3.4 groundwork), the users in IdentityAccess and their foreign keys, mail and token hygiene, the rate limits of sign-in and organisation creation, the contributor-profile endpoints with S50 and the shared profile chooser. | 2.27, 2.48, 2.54, 2.55, 2.56, 2.57, 2.58, 2.87, 2.90, 2.95, 2.96, 2.147 |
| [`organisations.md`](organisations.md) | The organisation domain and tenancy, the organisation endpoints and screens, invitations, the signed-in header states and the organisation switch. | 2.59, 2.60, 2.61, 2.62, 2.63, 2.64 |
| [`saved-lists.md`](saved-lists.md) | Configurator persistence, saving, changing, copying, exporting and deleting a saved list (server and client), share links with S15 and S16, the reload of S12. Optimistic locking of the saved lists: `concurrency.md`; same-named lists in the selects of S31, S32 and S41: `directory-client.md` §2.177. | 2.67, 2.68, 2.69, 2.70, 2.71, 2.72, 2.73, 2.74, 2.130 |
| [`account-settings.md`](account-settings.md) | The personal data export, the user preferences, the settings page S60, the account deletion and the account page S61, with the parts of the workspace and of the directory they cover. | 2.66, 2.75, 2.76, 2.77, 2.78, 2.79, 2.102, 2.120b, 2.173 |
| [`workspace-projects.md`](workspace-projects.md) | Procurement projects on the server and the client (S30, S31, S32), the project copy of a criteria list, the retired legacy proposals, the workspace correctness of S7-08 and the assignment of a project's list; S32's dialog „Produkt aus dem Verzeichnis übernehmen“: `workspace-directory.md` §2.172. | 2.93, 2.94, 2.97, 2.99, 2.100, 2.105, 2.121, 2.123 |
| [`workspace-candidates.md`](workspace-candidates.md) | Candidate products, evidences and assessments on the server and the client (S33, S34, S34a, S34b), removing a candidate and the Reader view, journey J2 up to the assessment. Optimistic locking and S37: `concurrency.md`; the way into the directory (S35, S36, „Merken“): `workspace-directory.md`. | 2.98, 2.101, 2.103, 2.107, 2.108, 2.109, 2.112, 2.113 |
| [`workspace-directory.md`](workspace-directory.md) | Publishing from S34 — S35 „Eintrag veröffentlichen“, the published state on S34, S35 updating, the withdrawal dialog S36, journey J2 complete — and „Merken“ on the server and the client (S32's dialog, S41's chooser, the name hint on S33). Flow B on the server: `directory-publication.md`. | 2.156, 2.160, 2.161, 2.171, 2.172 |
| [`concurrency.md`](concurrency.md) | ETag and If-Match for the workspace resources, the saved lists and the project's copy (server), and the conflict dialog S37 for the workspace forms and the saved lists (client). | 2.104, 2.106, 2.110, 2.111 |
| [`directory-domain.md`](directory-domain.md) | The Directory module's core: products and published entries with immutable versions, `PublishedEntryFactory` and its input contract, the product-identity resolver with cross-release matching, the test directory of the seeder, the endpoint of the identity matches, the contracts across the three write paths. Flow B and the withdrawal: `directory-publication.md`; Flows D and E: `directory-contributions.md`; S81: `directory-administration.md`. | 2.126, 2.127, 2.134, 2.137, 2.155, 2.174 |
| [`directory-publication.md`](directory-publication.md) | Flow B on the server (both halves: the Workspace's publication endpoint and the Directory's gateway), the published state of a candidate with its changed-since stamp, the withdrawal of an entry of every kind with the content purge of a report and the cache age of the entry reads, the list of an account's contributions. | 2.149, 2.151, 2.153, 2.164 |
| [`directory-contributions.md`](directory-contributions.md) | Flow D on the server — the experience report, the product request and the criteria a report may assess — and Flow E — a vendor or auditor publishes and republishes, and the preview of the entry card. | 2.158, 2.159, 2.162, 2.163 |
| [`directory-read.md`](directory-read.md) | The Directory module's read side: the public search, the read projections of the product page, the entry detail and the comparison with a criteria list. | 2.136, 2.138, 2.140 |
| [`directory-client.md`](directory-client.md) | The directory search S40, the domain components K1 – K4 with the entry row, entry card and report card, the product page S41 and the entry detail S42; the retired legacy directory; the M6 follow-ups with journey J4. Contributing (S51, S52, S53, S55): `contribute-client.md`; S81: `directory-administration.md`. | 2.139, 2.141, 2.142, 2.143, 2.148, 2.177 |
| [`contribute-client.md`](contribute-client.md) | The experience report S51 with its criteria list and the entry point on S41, the product request S52 and journey J3, „Meine Beiträge“ S53, S55 „Prüfergebnis veröffentlichen“ with its five steps, the success and the update mode, and journey J7. The profile chooser and S50: `accounts.md`; the withdrawal dialog S36: `workspace-directory.md`. | 2.165, 2.166, 2.167, 2.168, 2.175 |
| [`directory-administration.md`](directory-administration.md) | The PlatformAdmin's administration S81: the product requests with accept, reject and the e-mail to the requester, the administration log, merging a duplicate and folding every directory read (server), and the screen S81 with its guard and menu entry (client). | 2.169, 2.170, 2.176 |
| [`moderation.md`](moderation.md) | The Moderation module — content reports, the e-mail for a new case, the moderator's queue, the case of an entry, the moderator's actions with the append-only log and the e-mails of a decision —, the dialog „Eintrag melden“ S90 (client), and the Directory's side of it: the states of a published entry and the one interface through which Moderation reaches an entry (`IEntryModeration`), with the transaction that spans both contexts. | 2.188, 2.190, 2.191 |
| [`operations.md`](operations.md) | The nightly backup and its completion, `TECHNICAL.md` and the README, deployment hardening, staging from CI, the release check, the indicator queries of step 6 with the documentation session of sprint 08. | 2.115, 2.117, 2.119, 2.122, 2.124, 2.131, 2.178 |
| [`quality.md`](quality.md) | The quick-win batches, the CI smokes, the Dependabot batches, the causes of E2E failures and of the flaky usage-event unit test, the Firefox workarounds, the guide for the manual accessibility pass, the E2E stack's own environment, the reflow specs split by area, the E2E helpers that fail fast with the cause of the hung runs, the scope validation of the API's services, the seeded users of the platform roles with the administrator journey of S81. | 2.84, 2.85, 2.91, 2.114, 2.116, 2.118, 2.120a, 2.128, 2.133, 2.144, 2.145, 2.150, 2.157, 2.179, 2.180, 2.181, 2.182, 2.183, 2.185, 2.187 |
| [`summary.md`](summary.md) | What is built — the summary of every built area and task (former §2 of this file, S8-09) | – |
| [`layout.md`](layout.md) | The repository layout in detail: every folder with its files and the task that built it (former §3) | – |
| [`layout-client.md`](layout-client.md) | The repository layout of the Angular client `CLIENT/CLIENT.ProcureAccess/` (split from `layout.md`, S8-09). | – |
| [`commands.md`](commands.md) | The commands in full: manual API checks, migrations of every module context, key ring, `catalog import`/`activate`, `roles`, tests and checks (former §4) | – |
| [`claude-md-history.md`](claude-md-history.md) | The change history of `CLAUDE.md` (former §1) | – |

## 2. What is built — summary

In [`summary.md`](summary.md) since 2026-12-16 (S8-09; this file had reached 49 702 characters). A task adds its short entry there.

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
| 2.149 | S8-10a | Flow B on the server: publishing a candidate | [`directory-publication.md`](directory-publication.md) |
| 2.150 | S8-04 | The E2E stack in its own environment `E2E` | [`quality.md`](quality.md) |
| 2.151 | S8-10b | The published state of a candidate, the changed-since stamp, the entry of a removed candidate | [`directory-publication.md`](directory-publication.md) |
| 2.152 | S8-03 | Accessibility defects without the tester: S80 again, the session warning at 400 %, the appearance switch | [`client-shell.md`](client-shell.md) |
| 2.153 | S8-11 | Withdrawal of an entry of every kind, the content purge of a report, the cache age of the entry reads | [`directory-publication.md`](directory-publication.md) |
| 2.154 | S8-05 | A tab in use notices another user (session marker), the notice why the page changed, the organisation switch announced | [`session.md`](session.md) |
| 2.155 | S8-14a | The identity matches | [`directory-domain.md`](directory-domain.md) |
| 2.156 | S8-14b | S35 „Eintrag veröffentlichen“ on the client | [`workspace-directory.md`](workspace-directory.md) |
| 2.157 | S8-08 | Dependabot weekly batch, the ignores of S7-03 held | [`quality.md`](quality.md) |
| 2.158 | S8-13a | Flow D on the server: the experience report | [`directory-contributions.md`](directory-contributions.md) |
| 2.159 | S8-13b | Flow D on the server: the product request and the criteria a report may assess | [`directory-contributions.md`](directory-contributions.md) |
| 2.160 | S8-15a | The published state on S34, S35 updating, the withdrawal S36 | [`workspace-directory.md`](workspace-directory.md) |
| 2.161 | S8-15b | Journey J2 complete; the focus of „Zum Prüfnachweis“ | [`workspace-directory.md`](workspace-directory.md) |
| 2.162 | S8-17a | Flow E on the server: a vendor or auditor publishes and republishes | [`directory-contributions.md`](directory-contributions.md) |
| 2.163 | S8-17b | Flow E on the server: the preview of the entry card | [`directory-contributions.md`](directory-contributions.md) |
| 2.164 | S8-18a | „Meine Beiträge“ on the server: the list of an account's contributions | [`directory-publication.md`](directory-publication.md) |
| 2.165 | S8-16a | S51 „Erfahrungsbericht“ and the entry point on S41 | [`contribute-client.md`](contribute-client.md) |
| 2.166 | S8-18b | „Meine Beiträge“ S53 in the client | [`contribute-client.md`](contribute-client.md) |
| 2.167 | S8-16b | S52, S40's link to it and journey J3 | [`contribute-client.md`](contribute-client.md) |
| 2.168 | S8-19 | S55 „Prüfergebnis veröffentlichen“, steps 1 – 3 | [`contribute-client.md`](contribute-client.md) |
| 2.169 | S8-22a | S81 on the server: the product requests, the administration log, the identity read | [`directory-administration.md`](directory-administration.md) |
| 2.170 | S8-22b | S81 on the server: merging a duplicate, folding every read, the redirect of a duplicate's address | [`directory-administration.md`](directory-administration.md) |
| 2.171 | S8-21a | „Merken“ on the server: a directory product becomes a candidate | [`workspace-directory.md`](workspace-directory.md) |
| 2.172 | S8-21b | „Merken“ on the client: S32's dialog, S41's chooser, the name hint on S33, S35 without step 1 for a linked candidate | [`workspace-directory.md`](workspace-directory.md) |
| 2.173 | S8-24 | Contributor profiles, entries and reports in the account deletion and the export | [`account-settings.md`](account-settings.md) |
| 2.174 | S8-26 | Contracts across the three write paths: scope from the catalog, the same identity matches, the two-signal contracts over real entries; the list of role-guarded routes | [`directory-domain.md`](directory-domain.md) |
| 2.175 | S8-20 | S55 steps 4 – 5, the success, the update mode from S53 and journey J7 | [`contribute-client.md`](contribute-client.md) |
| 2.176 | S8-23 | S81 „Produktvorschläge“ in the client: the requests with accept and reject, the merge with its searches and confirmation, the PlatformAdmin guard and menu entry | [`directory-administration.md`](directory-administration.md) |
| 2.177 | S8-27 | M6 follow-ups: journey J4, the signed-in product page, WSP-05, same-named saved lists told apart | [`directory-client.md`](directory-client.md) |
| 2.178 | S8-09 | The indicator queries of step 6 and the documentation session of sprint 08 | [`operations.md`](operations.md) |
| 2.179 | S9-07 | The reflow specs split by area: `e2e/reflow/<area>.spec.ts` and `e2e/support/reflow.ts` | [`quality.md`](quality.md) |
| 2.180 | S9-09 | The guide for the manual accessibility pass extended to M6 | [`quality.md`](quality.md) |
| 2.181 | S9-01 | The vulnerability pull requests and the Dependabot batch of sprint 09: alerts 20 and 22, SDK 10.0.405, Playwright 1.66.0 | [`quality.md`](quality.md) |
| 2.182 | S9-11 | The documents of migration step 7: `SPEC_v3.md`, UX copy v66, Handoff 1.70, Figma mapping 1.50; the generated texts | [`quality.md`](quality.md) |
| 2.183 | S9-02 | E2E reliability: `tabTo` fails fast with the control's name, the cause of the three hung runs, `isShownInsteadOf`; the API's services built with scope validation | [`quality.md`](quality.md) |
| 2.184 | S9-03 | Accessibility defects, second batch: S80 after a lost chunk, German texts for the server's field errors (`serverFieldMessage`), lost announcements and `openingNavigationState`, long labels above the field below 600 px (`pa-labelled-field`, `expectNoCutLabels`) | [`client-shell.md`](client-shell.md) |
| 2.185 | S9-08 | The E2E users of the platform roles (`PlatformAdmin`, `Moderator`, `E2E` only) and the administrator journey of S81: accept, reject, merge, the duplicate's redirect | [`quality.md`](quality.md) |
| 2.186 | S9-04 | Merged products on the write side: a candidate link stored before a merge is resolved where it is used (`IDirectoryProducts.TargetsOfAsync`), a republication of a duplicate's entry and S55's preview name the target | [`workspace-directory.md`](workspace-directory.md) |
| 2.187 | S9-05 | Small fixes and the close of M6: U+0000 in a request refused by Platform, S40 and S42 read past the browser cache while signed in, S34's and S32's directory rows, the `LiveAnnouncer` lint rule, the server's today on S34a and S55, same-named project copies on S41 | [`quality.md`](quality.md) |
| 2.188 | S9-12 | Moderation server 1: `ModerationDbContext` and `ContentReport`, the report of an entry, the entry's state machine behind `IEntryModeration` with one transaction across two contexts (ADR-014 rule 7), the e-mail for a new case, the policy `ModerationReview` and the queue | [`moderation.md`](moderation.md) |
| 2.189 | S9-06 | The public write paths protected: a write naming another session than its cookie's is refused with 409 `session-changed` (`SessionMarkerMiddleware`, the client sends `X-Session-Marker`), the rate limit on creating contributor profiles, the limits on assessments and test evidences of one body in Flows D and E | [`session.md`](session.md) |
| 2.190 | S9-14 | „Eintrag melden“: the dialog S90 and `pa-report-action` on S42 and on the report cards of S41, the sign-in and the check of the address before it, the shared counter text, the report half of journey J6 | [`moderation.md`](moderation.md) |
| 2.191 | S9-13a | Moderation server 2a: the append-only log `ModerationAction` (type, context, trigger), the five actions of a moderator on an entry in one transaction with the closing of the open reports, the case read with the Directory's opaque card, the restricted list of the queue, the e-mails of a decision and 🔧 `Moderation:ContactAddress` | [`moderation.md`](moderation.md) |
