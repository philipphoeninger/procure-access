# ProcureAccess — Tech-debt register

> **Status:** v8 (2026-12-16) — output of Phase 4, step 14 ("Manage tech debt continuously") of `ai_development_process.md`, at the end of sprint 08, made with the skill `Engineering/tech-debt` (inventory → categorise → score → plan). Follows `TECH_DEBT_v7.md`; replaces `TECH_DEBT_v6.md`, which this version deletes (CLAUDE §2: two newest versions).
> **Sources:**
> - open and closed GitHub issues, pull requests and milestones (2026-12-16; 52 pull requests merged since 2026-12-04);
> - the open points and won't-fix findings of the 34 protocols `docs/sprints/sprint_08/S8-*.md` (S8-01 – S8-27 with their a/b parts; **S8-06 is not done** — it waits for the owner's bucket — and **S8-28 – S8-31 were skipped by the owner**), `SPRINT_08.md`, the TECH_DEBT input list of S8-09 P2, SPEC §13 and ARCHITECTURE §16.5 (O-34 – O-39);
> - a scan of the code on `main` at 1eb8c571: TODOs, `DateTime.Now`/`UtcNow`, suppressed warnings, `eslint-disable`, `LEGACY_EXCEPTIONS`, `LiveAnnouncer`, browser storage, `@spec` document versions, the axe suppression list, file sizes, the size of `CLAUDE.md` and `docs/codebase/`;
> - `dotnet list package --vulnerable --include-transitive` and `--outdated` on SDK 10.0.404;
> - `npm audit` on both lock files;
> - Dependabot and CodeQL alerts, the CI, CodeQL, deploy and release-check runs since 2026-12-04, the open pull requests and the ruleset of `main`;
> - free disk space of the development machine.
>
> **Next review:** end of sprint 09 → `TECH_DEBT_v9.md` (which deletes `TECH_DEBT_v7.md`).

---

## 1. Summary

- **Sprint 08 finished its committed work except one gated task.** 65 of the 66 committed points are done. S8-06 (1 point, backup part b) still waits for the owner's bucket, data processing agreement and alert address. No stretch task ran. S8-28 – S8-31 were skipped (owner, 2026-12-16) and carry to sprint 09.
  - **All three write paths go through `PublishedEntryFactory`** (Flows B, D, E), with withdrawal and content purge, profiles, „Merken“, S81 and the legacy directory removed. J2, J3, J4 and J7 are green, and every step-6 invariant is `active` or its deferred part is named with its step (S8-26).
  - **Milestone M6 is not closed yet.** One issue is still open: #579, which S8-27 opened and which needs the owner's UX keys.
  - **Rows closed against v7: 18 of 50** (§4), plus five of the eight §5 rows. Partly done: #479/#480 (#479 is done) and TD-43 (S81's actions are stored).
  - **14 issues were closed in the sprint**, including #580, which was opened and fixed in the sprint. **9 were opened**: #526, #527, #528, #543, #544, #562, #577, #579, #580.
- **The top three risks are new, and all three are in the process, not the code:**
  - **TD-118 — the ruleset of `main` requires no status check.** Its only rules are deletion, non-fast-forward and CodeQL. TECH_DEBT_v7 §7 recorded "up-to-date branches required" (TD-51), but no `required_status_checks` rule exists. PRs #564 (S8-21b) and #567 (S8-20) were merged with stage 6 red. `main` was red from 2026-12-14 to 2026-12-16, and an axe `critical` finding reached `main` (#580).
  - **TD-119 — staging has not been deployed since 2026-12-02.** None of sprint 08's migrations ran there, including the drop of the legacy product tables (`RetireLegacyProducts`). The D8 sprint review "on staging" could not have run as planned.
  - **TD-120 — two known vulnerabilities are open.** Both are moderate:
    - Dependabot alert 20: ASP.NET Core Identity DoS (GHSA-47j5-f64q-w7xc), open since 2026-12-12;
    - alert 22: `css-what`, since 2026-12-15.

    Their fixes wait in #563/#573 and #574. Eight Dependabot PRs are open.
- **`main` failed in 7 of 42 CI runs since 2026-12-04, and every failure is in stage 6 (E2E). 4 have a named and fixed cause:**
  - J3 strict mode (77cc6694);
  - the reflow spec's mocked candidate (#575);
  - J7's chip grid (#580/#581).

  **3 have no named cause** (TD-131). In each, a long journey on a mobile or WebKit project ran into the 5-minute test timeout inside `tabTo` (`e2e/support/keyboard.ts:29`): J2 on mobile-chrome, J2 on mobile-safari and J7 on mobile-safari.
- **What blocks the pilot is still mostly outside the code:** the tester's pass (TD-49), the backup's staging rehearsal (TD-92), the legal texts and the O-6 channel (TD-29), and the BIT inklusiv permission (TD-53). New since v7: the pilot opens public write paths, so profile squatting (#526) and look-alike names (#527) need a decision before Flow D is open to pilot users.
- **The axe suppression list is empty again** (S8-03; TESTING §12.4).
- **The documentation fits its limits again** (S8-09):
  - `CLAUDE.md` is v4 with 37 950 of 38 000 characters. That is full again, so the next rule needs room first (TD-135).
  - The largest `docs/codebase/` file has 37 607 characters.
- **63 rows are open and scored** (§3):
  - 32 carried from v7;
  - 8 for the issues opened in the sprint that are still open;
  - 23 new items from the protocols, CI and the scan (**TD-111 – TD-135**; TD-123 and TD-128 are unused). Many rows bundle several protocol points.
- **Nothing breaks a product rule (CLAUDE §8).** The three paths share the factory, redaction and the two-signal contracts (`WritePathSignalContractTests`, S8-26). Withdrawal purges a report's content in the same transaction (PRV-10).

## 2. Method

The method is unchanged from v1 §2.

**Categories:**
- Code
- Architecture
- Test
- Dependency
- Security/Privacy
- Accessibility
- CI/Ops
- Documentation

**Scores** (1 = low, 5 = high):

| Score | Means |
|---|---|
| *Impact* | How much it hurts users, product rules or development speed today |
| *Risk* | Security, legal, data or handover risk if it stays |
| *Effort* | 1 ≈ under an hour, 3 ≈ one session, 5 ≈ several sessions or a migration step |

**Priority = (Impact + Risk) × (6 − Effort)**, from 2 to 50.

| Priority | Then |
|---|---|
| above 25 | Fix in the next sprint |
| 15–25 | Schedule with the named step |
| below 15 | Fix when the code is touched anyway |

The formula ranks large work low. An item that blocks a gate (G-P, G-R) is marked so in its row, whatever its number.

**When:**
- *now*: sprint 09.
- *a milestone* (`ROADMAP`: G-P pilot, G-R public release, M7) or *a migration step* (`ARCHITECTURE §12`).
- *legacy removal*: when 2026.1 is activated and the legacy filter goes (S8-30/S8-31, needs O-1).
- *touch*: when the code changes anyway.
- *watch*: act only on a trigger (§9.4).

Items re-scored against v7 are marked ↑ or ↓. Rows new in v8 are marked *(new)*.

## 3. Register (open items)

### 3.1 Defects and gaps users can see

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| *(new)* TD-111 (#585) | The chunk-load handler (`core/errors/chunk-reload.ts`, S6-27) also navigates to `/error`. If a chunk fails while S80 already shows, the router drops the navigation to the same address, so there is no title, focus or announcement. This is #467's pattern, which S8-03 fixed for the error interceptor only. Not checked (S8-03 P1). | Accessibility | 2 | 2 | 2 | 16 | now (small); G-P |
| *(new)* TD-112 (#586) | At 320 px the floating labels „Geprüfte Version (optional)“ and „Link zum Prüfbericht (optional)“ are cut off on S55 and S34a. That breaks the no-truncation rule (CLAUDE §9). Proposal: below 600 px the label goes above the field (S8-19 P3). | Accessibility | 2 | 2 | 2 | 16 | owner design; before G-P |
| *(new)* TD-113 (#587) | The server's field messages are English, and the error summaries of S35, S51 and S55 show them as they are (S8-20 P4/R7). Related: legacy endpoints answer English messages (§5). | Accessibility | 2 | 2 | 2 | 16 | before G-P |
| *(new)* TD-114 (#588) | **Workspace rows that say the wrong thing:**<br>- S34's „Im Produktverzeichnis“ shows „Nicht verknüpft“ for a linked candidate. `candidate.overview.directory.linked` needs the count of visible entries (S8-21a P3, S8-15a P2);<br>- S32's „Veröffentlichung“ shows „Nicht veröffentlicht“ for a published candidate. „Im Produktverzeichnis seit {{date}}“ has no key (U178; S8-15a P3, TD-79). | Code | 2 | 1 | 2 | 12 | now; S32 once the key exists |
| *(new)* TD-115 | **Announcements lost or missing:**<br>- S50's `contribute.profile.created` is announced right after navigating, so the next page's title can replace it. It should wait for `afterTitleAnnouncement()` like S52 (S8-16b P3/R4);<br>- an app type unticked by a newly chosen use case on S55 is not announced. Needs the key `vendor.step1.appTypes.reset` (S8-19 P2);<br>- four pages read `currentNavigation()` while they are created and lose their navigation state when a parent renders them late, as S34a did: `criteria-select.ts`, `saved-list-page.ts`, `contributor-profile-page.ts`, `publish.ts` (S8-15b P2). | Accessibility | 2 | 1 | 2 | 12 | S50 now; the rest at touch or with the key |
| *(new)* TD-116 | **Dates checked against the browser's day:** S34a's `todayIsoDate()` and S55 check "not in the future" against the browser's day, while the server uses 🔧 `App:TimeZone`. Near midnight the two disagree; the server's field error is mapped since S8-20 (S8-07 OP1, S8-19 P5). Also, S34a hides `common.date.hint` on an empty new card; S55's `shownMessage` is the fix (S8-19 P4; proposed issue, not created). | Code | 1 | 2 | 2 | 12 | touch S34a (`serverToday()`, `serverTimeZoneGuard`) |
| *(new)* TD-117 | S41 reads with `cache: 'no-cache'` while a user is signed in (C232). S40's search (cached for an hour) and S42 (five minutes) do not, so a reader who read them signed out and then signs in may get the anonymous answer from the browser cache (S8-16a P1/R7). | Code | 1 | 2 | 1 | 15 | now (small) |
| *(new)* #544 | A signed-out tab is not told when another tab signs in. Its header keeps „Anmelden“ while its requests run signed in. No other user's data is shown (S8-05 R6). Proposal: on a first marker, ask the probe. Still to decide: whether the takeover is announced, and what happens to an anonymous draft. | Code | 1 | 1 | 2 | 8 | owner; pilot feedback |
| *(new)* #579 | Two running projects with the same name show two identical options in S41's compare select (S8-27 P1). Proposal: the rule of #482 with the project's last change; needs `directory.product.compare.projectCopy.changed` and `.time`. | Accessibility | 1 | 1 | 2 | 8 | **the last open issue of M6**; owner (UX copy) |
| #52 | The legacy `/filters` stepper has unnamed tabs. | Accessibility | 2 | 2 | 2 | 16 | legacy removal (S8-31) |
| TD-41 | The loading bar announces `common.loading` each time loading starts. Same class: an announcement right after a route change, and the two `alertdialog`s of S6-01 (S6-22a P4, S6-01 P3). | Accessibility | 2 | 1 | 2 | 12 | the tester's pass (TD-49); S7-18 |
| TD-69 | „Hoher Kontrast“ (H2) on S60 waits for the design; the API refuses `contrast: "high"`. | Accessibility | 1 | 1 | 3 | 6 | G-R; design (owner) |
| TD-81 | Leaving or deleting an organisation as its sole member is not possible, and users cannot change their address (O-25, O-26). | Code | 2 | 1 | 3 | 9 | when users need it (owner) |
| TD-90 | Deleting a saved list after someone changed it shows the general error (O-29). | Code | 1 | 1 | 2 | 8 | owner design (O-29) |
| #377 | Should a saved list take S11's title row? (S5-32 P1) | Code | 1 | 1 | 2 | 8 | after the owner decides |

### 3.2 Security, privacy and operations readiness

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| *(new)* **TD-118** | **The ruleset of `main` ("Main protection") requires no status check.** Its rules are `deletion`, `non_fast_forward` and `code_scanning` (CodeQL); there is no `required_status_checks` rule and no branch protection. TECH_DEBT_v7 recorded "strict up-to-date branches" (TD-51, 2026-12-02), and every sprint's Definition of done assumes a required CI.<br>**Effect:**<br>- PR #564 (S8-21b) and PR #567 (S8-20) were merged with stage 6 red;<br>- `main` stayed red for two days;<br>- an axe `critical` violation (#580) reached `main`.<br>**Fix:** add the rule with the stage checks (incl. "6. E2E + a11y: All browser projects passed") and `strict_required_status_checks_policy: true`. Check whether it was removed on purpose. | CI/Ops | 3 | 4 | 1 | **35** | **now, first** (owner: repository settings) |
| *(new)* **TD-119** | **Staging runs `main` of 2026-12-02** (last `deploy-staging.yml` run 8ac1be22).<br>**Never run there:**<br>- the Directory migrations of S8-11, S8-13b and S8-22a;<br>- the Workspace migration `CandidateStatementStamp`;<br>- the drop of the legacy product tables (`RetireLegacyProducts`);<br>- the new settings (`Directory:Entries:CacheAge`, the contribution and request rate limits, `ConsentTextVersion`).<br>**Also open:**<br>- check once that staging's `SMTP_HOST`/`SMTP_PORT`, which the API reads since S8-02, name Lettermint on port 587, or remove them (S8-02 OP1);<br>- the sprint review's walk-through (SPRINT_08 Rhythm D8) is still to be done on staging. | CI/Ops | 2 | 3 | 1 | **25** | now (owner runs the workflow; then the review) |
| TD-92 (#455) | **Backup, part b** (S8-06 not done). With the owner:<br>- create the EU bucket and sign the data processing agreement;<br>- set `OFFSITE_S3_*` and `ALERT_EMAIL_TO` **before** deploying;<br>- deploy, test the mail and `offsite.sh`;<br>- the restore on staging with `CONCURRENCY_ETAG_EPOCH`=2.<br>Accepted gap: a host that is down alerts nobody (O-S7-7). | CI/Ops | 2 | 4 | 2 | 24 | **G-P gate (GP.2d):** S8-06, sprint 09 |
| #481 | The API refuses the built-in sender `noreply@procureaccess.tech` outside Development/E2E. Proposal: a `.invalid` placeholder default and a release-check rule (O-S8-7 not taken; S8-28 skipped). | CI/Ops | 1 | 3 | 1 | 20 | first production deployment (G-R); S8-28 |
| *(new)* TD-121 | **⚖️ Legal review of the step-6 rules** (O-4). The rules are built as written, with placeholders:<br>- may a detached profile keep its display name, which may be a person's name and stays reserved for ever (S8-24 P1a);<br>- is `Withdrawn` enough for a project entry or test result when its author asks for erasure (P1b);<br>- the administrator's account id in `directory."AdministrationLog"` after that account is deleted (P1c, S8-22a P2);<br>- product requests are not in the export (S8-24 P4, D3 (a));<br>- the purge is immediate, with no delay setting (S8-11 P8, decision 3 (a));<br>- a change of the consent wording needs a new `ConsentTextVersion` and the client constant `CONSENT_TEXT_VERSION` together, and the legal review decides about older reports (S8-13a P7);<br>- **O-38:** a „Hersteller“ profile may publish „Unabhängige Angaben“ from a workspace (S8-10a P3), and any profile kind may write a report, also about its own product (S8-13a P4). | Privacy | 2 | 3 | 2 | 20 | **G-R gate** (legal review O-4), with TD-62 and TD-93 |
| *(new)* #526 | One confirmed account can create any number of contributor profiles, and display names are unique and permanent, so names can be squatted (S8-12 P1). Proposal (a): 5 per day 🔧, per-user policy, `INV:API-05` (O-36). | Security | 1 | 3 | 2 | 16 | owner; **before pilot users reach Flow D** (G-P) |
| TD-29 | **Placeholders before a release:**<br>- the legal texts from WERTE.IT;<br>- the O-6 channel;<br>- `PRODUCTION_URL`;<br>- the release check does not require green CI on the commit, and staging's or a loopback address passes as production;<br>- no production deploy workflow (S8-28 skipped). | CI/Ops | 1 | 3 | 2 | 16 | content before G-P; the checks with S8-28 (G-R) |
| TD-62 ↑ | **Personal data the export or deletion does not cover:**<br>- lists of an organisation the user has left;<br>- `ModifiedByUserId` after a deletion (O-27);<br>- assessment notes as free text.<br>The step-6 items are in TD-121. | Privacy | 1 | 3 | 2 | 16 | legal review O-4, before G-R |
| #469 | The public `/health/ready` has no limit per caller. Proposal: the outside monitor asks only `/health/live` (O-S8-3 not taken). | Security | 1 | 2 | 1 | 15 | with S8-06 (G-P) |
| *(new)* #528 | A U+0000 in text input answers 500 outside the contributor-profile endpoint. Probably affected: organisation, project, candidate, evidence, assessment and list fields. **Confirmed for Flow D:** narrative, context texts and notes of a report (S8-17a P5/R2). Proposal: one check in Platform for every JSON request body. | Code | 1 | 2 | 1 | 15 | now (small) |
| TD-110 (#517) | **Staging leftovers of S7-10:**<br>- the second, larger dump;<br>- the automatic proof that no proxy compresses `/api/`;<br>- no active catalog release on staging;<br>- Dokploy's *Requests* setting, Lettermint open tracking, the backup container's `healthy` state;<br>- `pg_trgm`. | CI/Ops | 1 | 2 | 1 | 15 | with S8-06 at the server |
| TD-107 | The public directory search has no rate limit (S7-25 P3). | Security | 1 | 2 | 1 | 15 | owner; if the pilot shows load |
| *(new)* #527 | Look-alike display names (another script, `l`/`I`, `rn`/`m`) can imitate a known Prüfstelle or vendor (S8-12 P3). Options: confusables check, restricted characters, moderation only, nothing (O-37). | Security | 1 | 3 | 3 | 12 | legal review O-4 (vendor authenticity) |
| *(new)* #543 | The request that brings the new session marker has already run as the new user, so one save of the previous user's page can be stored under the new account (S8-05 R2). Proposal (a): the client sends its marker and the server answers a mismatch with 409 `session-changed` (O-34). | Security | 1 | 3 | 3 | 12 | owner / architecture decision; before G-P |
| TD-93 | ⚖️ An account deleted after a dump comes back when that dump is restored (S6-29 P4). | Privacy | 1 | 3 | 3 | 12 | legal review O-4, before G-R |
| TD-98 | Ten requests block an address's sign-in for up to an hour (`SignInAddress`). | Security | 1 | 2 | 2 | 12 | owner; pilot feedback |
| TD-43 ↓ | Platform-role grants and revokes are logged at `Information` only. **Done in S8-22a (O-S8-5):** S81's accept, reject and merge are in a stored, append-only administration log. | Security | 1 | 2 | 2 | 12 | M7 |
| #480 | The images do not name their commit, so the smoke check cannot prove what runs. Dokploy pulls the head of `main` at hook time (S7-10 R6). #479 is done (S8-02). | CI/Ops | 1 | 2 | 2 | 12 | S8-28 (G-R) |
| *(new)* TD-122 | No limit on the number of assessments in one experience report (S8-13a P6/R5) or of evidences and assessments in a Flow E body (S8-17a R7). Proposal: SPEC §7.2 "at most the number of criteria of the release" (O-39). | Security | 1 | 1 | 1 | 10 | owner (O-39); touch |
| #488 | After a role change, an open tab keeps its copy of `permissions`. Same with S81: the menu entry shows until the next page load after the role is revoked; the server refuses (S8-23 P3). | Security | 1 | 1 | 2 | 8 | M7 |

### 3.3 Code, architecture and design

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| *(new)* #562 | A candidate linked before its product is merged keeps the duplicate's id. Adding the target is not refused as `candidate-duplicate`, and linking that candidate to the target answers 400 (S8-21a R1). Proposal (b): resolve the stored ids before comparing; no migration (O-35). | Code | 2 | 2 | 2 | 16 | now, after O-35 |
| *(new)* TD-125 (#590) | A republication of a merged duplicate's entry (Flow B or E) stays with the duplicate, and S55's preview names the duplicate (S8-22b P2). Reads fold it (`MergedProducts`), writes do not. | Code | 2 | 2 | 2 | 16 | now, with #562 |
| *(new)* TD-129 (#591) | No lint rule keeps `LiveAnnouncer` inside `A11yAnnouncerService`; S8-25 removed the last direct use by hand. Proposal: `no-restricted-imports` outside `core/a11y/` (S8-25 P4). | Code | 1 | 2 | 1 | 15 | now (small) |
| TD-83 ↑ | **Large files:**<br>- **`e2e/shell/reflow.spec.ts`, 1 818 lines** (1 225 at v7). Every screen task adds a page, and SPRINT_08 lists it as a shared-file conflict;<br>- `VendorPublicationTests.cs` 1 295;<br>- `criteria-select.spec.ts` 1 085;<br>- `ContributionEndpointTests.cs` 990;<br>- `CandidatePublicationTests.cs` 975;<br>- `ReleaseFolderValidator.cs` 911;<br>- `criteria-select.ts` 671;<br>- `TestDirectoryData.cs` 657;<br>- `CandidateService.cs` 647;<br>- `CandidateEndpoints.cs` 629;<br>- `candidate-evidence.ts` 610;<br>- `publish.ts` 567. | Code | 2 | 1 | 2 | 12 | `reflow.spec.ts` split by area now; the rest at touch |
| TD-70 | Client copies of server values: `passwordMinLength`, `lockout`, `NOTE_MAX_LENGTH`, `LIST_NAME_MAX_LENGTH`, `TEST_PROCEDURES`. *(new)* `CONSENT_TEXT_VERSION` ↔ `Directory:Contribution:ConsentTextVersion` (S8-13a P7). | Architecture | 1 | 2 | 2 | 12 | with the next settings change; the procedures with S8-31 |
| #299 | The short description is not in the criteria answer, the S11 card or the S11 search. | Code | 2 | 1 | 2 | 12 | with S8-30 |
| *(new)* TD-126 | **Flow B content rules to decide:**<br>- a note on a criterion without a value is published as „Nicht eingeschätzt“ with the note (S8-10a P4/R1; S8-14b recorded no decision);<br>- `changedSince` does not see a change of the project's criteria list after publication (S8-10b P2). | Code | 1 | 2 | 2 | 12 | owner; pilot feedback |
| TD-46 | Platform maps 400 to `validation`, but 413 and other bad requests answer with the RFC default `type`. | Code | 1 | 1 | 2 | 8 | touch |
| TD-97 | S32 and S34 need four requests for the facts of a project's copy. | Code | 1 | 1 | 2 | 8 | touch |
| TD-82 | The `initial` bundle budget is still 850 kB / 1 MB. | Code | 1 | 1 | 1 | 10 | owner picks the values |
| *(new)* TD-124 | A repeated request (`clientRequestId`) sent across a `catalog activate` is refused with 400 instead of replaying the first answer, because the factory checks its rules before it looks for the earlier request. Applies to all three paths (S8-13a P5, S8-17a R3; S8-26 did not take it). | Code | 1 | 1 | 2 | 8 | touch the factory; before 2026.1 is activated on a deployment |
| *(new)* TD-127 | **Duplication:**<br>- S33, S34a and S52 repeat the same private text checks (`required`, trimmed length, `httpsAddress`); S55's `pastDay` repeats `EvidenceCard`'s date check (S8-16b P2, S8-20 R9);<br>- S35's „Kriterienliste zuordnen“ repeats S32's list read (S8-14b P4);<br>- `Names`/`AllNames` and the verdict pattern in three test classes (S8-26 OP4);<br>- `DirectoryPublicDataTests.PublicEntities` holds two non-public entities (S8-13b P6). | Code | 1 | 1 | 2 | 8 | touch |
| *(new)* TD-130 | **S81 and S53 at small scale only:**<br>- the request list shows at most the 50 oldest, without paging (S8-22a P4, S8-23 P2);<br>- a failed decision mail is not resent (S8-22a P3);<br>- a request for a listed product can only be rejected (S8-22a P5);<br>- a merge cannot be undone through the API, only by hand with the log (S8-22b P4, `TECHNICAL.md` §5.3);<br>- `GET /my-contributions` has no paging (S8-18a P3). | Code | 1 | 1 | 3 | 6 | pilot feedback |
| TD-103 ↑ | **Crash gaps between two contexts (ADR-014):**<br>- Configurator's commit of the copy and Workspace's (S7-08 OP1);<br>- *(new)* Workspace's removal of a candidate and the Directory's `ForgetAsync`, which leaves a dangling candidate id on an entry (S8-10b P3);<br>- *(new)* a publication from a second session during an account deletion can leave one entry under a detached profile (S8-24 P3/R6). | Architecture | 1 | 2 | 4 | 6 | watch; step 7 for S8-24 P3 |

### 3.4 Tests

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| *(new)* TD-133 (#589) | Neither the integration host nor the E2E stack validates DI scopes on build. A captive dependency would show only at run time (S8-04 R6/OP3). Proposal: a unit test that builds the provider with `ValidateScopes` and `ValidateOnBuild`. | Test | 2 | 2 | 1 | 20 | now (small) |
| TD-49 (#311) | **Manual accessibility checks by the tester** (A11Y-07): M2 – M5, and now **M6**: S35, S36, S50 – S53, S55, S81. The guide (`docs/a11y_pruefanleitung_v1.md`) covers M2 – M5 only. Open: the schedule, the phone checks (LAN or tunnel), the double `alertdialog` check with short limits, #102. | Accessibility | 3 | 3 | 3 | 18 | **G-P gate (GP.5);** extend the guide for M6 first |
| *(new)* TD-131 (#584) | **E2E runs that hang until the test timeout.** Three runs on `main` failed after 300 s inside `tabTo` (`e2e/support/keyboard.ts:29`, `target.evaluate(...)` on a target that never appears), each on a mobile or WebKit project:<br>- J2 on mobile-chrome (48372179005);<br>- J2 on mobile-safari (49571004302);<br>- J7 on mobile-safari (49691542937).<br>The cause is not named. `tabTo` should fail fast (`evaluate` with a short timeout, or `waitFor` first) so the next failure names the missing control. | Test | 2 | 2 | 2 | 16 | now (a red run on `main` is a finding until its cause is named) |
| *(new)* TD-132 | **Unexplained one-off failures:**<br>- `saved-list-page.spec.ts` "shows the list name as H1 …" failed once in a full client run and passed alone (S8-20 P5);<br>- three client tests failed when the run overlapped the backend suite (S8-26 OP5);<br>- why S7-16 saw #498 three times locally and CI never is still unknown (S8-01 OP1). | Test | 1 | 2 | 2 | 12 | name the cause when one repeats; S8-20 P5 now |
| *(new)* TD-134 | **Test gaps of sprint 08:**<br>- the factory's unique-violation handler (savepoint inside the gateway's transaction) is reasoned, not tested (S8-10a P6/R5);<br>- the PRV-04 endpoint scan matches answer types by name and silently skips an endpoint without metadata (S8-12 P5);<br>- WebKit runs J2 and J4 only in CI (S8-15b P5, S8-27 P3). | Test | 1 | 2 | 2 | 12 | touch (next change of the factory or the scan) |
| *(new)* #577 | No E2E decides a product request, sends its mails or merges two products, and the redirect of a merged product's address has unit tests only. No seeded E2E user holds `PlatformAdmin` (S8-23 P1, S8-22b P3). Proposal: a seeded `e2e-platform-admin` in `E2E` only, then a journey. | Test | 1 | 2 | 3 | 9 | owner (seeded administrator); sprint 09 |

### 3.5 CI, tooling and dependencies

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| *(new)* **TD-120** | **Open vulnerabilities and Dependabot backlog:**<br>- alert 20, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` / `Microsoft.Extensions.Identity.Core` 10.0.15: ASP.NET Core DoS, moderate, fixed in 10.0.16 (#563, and #573 with eight more packages); open since 2026-12-12;<br>- alert 22, `css-what` 8.0.0 in the client lock file: moderate, fixed in 8.1.0 (#574); `npm audit` shows the same finding;<br>- also open: #568 (SDK 10.0.405, needs `global.json` on the same PR), #569 (actions), #570 (e2e), #571 (angular), #572 (other).<br>Merge one at a time; the licence check and `check-api-notices.mjs --write` for NuGet (CLAUDE §10). | Dependency | 2 | 3 | 1 | **25** | now (weekly batch, the two alert PRs first) |
| TD-74 ↓ | The development machine has 3.4 GB free on its 30 GB root partition (89 %; 2.5 GB at v7). Local E2E ran in sprint 08, but one stack at a time, and WebKit only in CI. | CI/Ops | 2 | 2 | 1 | 20 | owner (grow the partition or move Docker's data root) |
| TD-77 | Prettier is configured, but CI does not run it (O-S8-8 not taken; S8-29 skipped). | CI/Ops | 1 | 1 | 2 | 8 | S8-29 |
| TD-105 | `aspnet`, `nginx` and `postgres` are pinned by tag, not by digest (O-S8-7 not taken). | Dependency | 1 | 1 | 2 | 8 | S8-28 |

### 3.6 Documentation, design and licences

| ID | Item | Category | I | R | E | Prio | When |
|---|---|---|---:|---:|---:|---:|---|
| TD-53 | The export quotes BIT inklusiv (U109); the permission is not recorded. Its place is the last section of `docs/BASE_IMAGES.md`. | Dependency (licence) | 1 | 3 | 1 | 20 | owner, before G-P |
| TD-79 ↑ (#259) | **Owner documents.**<br>- **UX copy, carried from v7:**<br>  - the „Entwurf“ drafts;<br>  - U24, U130;<br>  - `errors.generic`;<br>  - `criteria.share.expiry.hint`;<br>  - S16's excluded card;<br>  - `criteria.priority.change`;<br>  - §6.3 `test-status-conflict`;<br>  - S32's „1 Mindestanforderungen (A)“;<br>  - `MatDatepickerIntl`;<br>  - a failed autosave;<br>  - `assessment.procedure.derived`;<br>  - U186;<br>  - `errors.rateLimit` in hours;<br>  - O-29;<br>  - S40 „no use case matches“;<br>  - `signals.fulfillment.unknown.explain`;<br>  - a list without requirement criteria;<br>  - the copy notice after a split.<br>- **UX copy, new in sprint 08 (S8-09 P1):**<br>  - the v65 header names SPEC v2.38, ARCHITECTURE v70, TESTING v78;<br>  - U196 „bis S52 nicht gezeigt“ is outdated (S8-16b P5);<br>  - `shell.session.otherAccount` says „Die Seite wurde neu geladen“, but nothing reloads (S8-05 OP3);<br>  - a counter text from 50 / 4 500 characters (`common.counter`; S8-12 P2, S8-16a P3);<br>  - the accusative required text for S20 and S50 (S8-12 P7);<br>  - „Im Produktverzeichnis seit {{date}}“ (TD-114);<br>  - `contribute.productRequest.website.short` (S8-16b P1);<br>  - `vendor.step1.appTypes.reset` (TD-115);<br>  - a page title for S55's profile gate, and the short label of the use-case field (S8-19 P6, P7);<br>  - `contribute.mine.item.version` for project entries (S8-18 P5);<br>  - texts for a profile that is gone and for a colleague's entry withdrawn by an account deletion (S8-10b P5, S8-15a P4, S8-24 P5);<br>  - a retry of S35's step 1 after a failed match read (S8-14b P7);<br>  - accepting a request by linking an existing product (S8-22a P5);<br>  - a group heading for criteria without a product part (S8-13b P3);<br>  - #579's keys;<br>  - the cut-off labels (TD-112).<br>- **PRD and Kriterienkatalog:** headers name old versions; Kriterienkatalog §3.1, §7 and K-3 still name `SampleData.cs`. | Documentation | 2 | 2 | 2 | 16 | owner, next version of each document |
| TD-80 ↑ | **Figma.**<br>- **No frame**, carried: S02, S03, S12, S14 – S16, S20, S21, S60, S61, the session warning, the organisation switch, S30, S31, S33, the remove dialog, S34a/S34b read-only, S11 as a copy, S32's list dialog.<br>- *(new)* **No frame:** S36, S50, S52, S55 step 3, S55 step 5, the success page and the update mode, S32's "from directory" dialog, S41's add-to-project chooser, S33's name hint, S81.<br>- **Compared by structure only**, not in a browser: S33, S34, S34a, S32 with the assign dialog, S40; *(new)* S53 and its item (S8-18b), S34 `2097:2627` (S8-15a).<br>- **Differences kept on purpose**, to draw in Figma:<br>  - S51's profile radios instead of a select;<br>  - S55's `vendor.intro` order;<br>  - the use-case field without its short label;<br>  - the date as a text field;<br>  - S34's publish link drawn as a button;<br>  - the differences listed in v7. | Documentation (design) | 1 | 2 | 3 | 9 | design owner, before G-P |
| *(new)* TD-135 | **Documentation drift** (Claude's part):<br>- `CLAUDE.md` has 37 950 of 38 000 characters again. Before the next rule, move text out: the E2E rule details to `quality.md`, the session details to `session.md`, the E2E command block of §5 (S8-09 P4);<br>- the sprint-09 task-prompt template still says "row and summary entry in `README.md`"; it must name `summary.md` and `layout-client.md` (S8-09 P3);<br>- `docs/` holds three ROADMAP versions (v8, v9, v10), against the "two newest" rule of CLAUDE §2;<br>- `SPRINT_08.md`: O-S8-1, -2, -4, -6, -9 show only the proposal; the close-out table and the success criteria are not filled (S8-09 P2);<br>- the sprint-08 row and prompt of S8-24 still say "project entries stay" (S8-24 P7, history);<br>- **87** client files carry `@spec docs/SPEC_v2.md` (63 at v7), against the pattern rule of CLAUDE §2. | Documentation | 1 | 1 | 1 | 10 | the sprint-09 planning (owner's control chat); `CLAUDE.md` before the next rule |

## 4. Done in sprint 08

| Item (v7 ID) | What was done | Task |
|---|---|---|
| #498 | The cause was the test double `FakeUsageEventStore.WriteAsync`, a race shown with a widened window; fixed without a sleep | S8-01 |
| TD-95, TD-104, TD-96, #479 | The host's Identity usings, the dead Sass, the shared `WaitForLockWaitersAsync`, compose passes `Email__Smtp__*` from one place, an advisory lock in the importer (`PACATIMP`), the hook prints `curl`'s exit code, registration and its token in one transaction. The Npgsql pin went with #539 (S8-08) | S8-02, S8-08 |
| #467, #468, #502 | S80 after a repeated 5xx gets title, focus and announcement; the appearance switch suspends transitions; the session warning scrolls as one panel. **The axe suppression list is empty** (O-S8-1) | S8-03 |
| #506 | The E2E stack runs in its own `E2E` environment; the start-up refusal of default addresses is exercised; a soft-deleted seeded user no longer breaks the start | S8-04 |
| #484, #487, TD-66 | `X-Session-Marker` on signed-in answers; a tab in use ends the previous user's page and says why; the organisation switch is announced (O-S8-2). Follow-ups #543, #544 | S8-05 |
| TD-108 | Dates on S40 – S42 and in the signal components in the server's zone through `injectServerDay` and `GET /api/v1/settings` | S8-07 |
| v7 §7 Dependabot, §9.4 "first weekly run" | #539, #535, #537, #538, #523, #536, #524 merged; alerts 18 and 19 fixed; the Serilog ignores held | S8-08 |
| TD-101, TD-100 | `CLAUDE.md` v4 at 37 950 characters, `docs/codebase/` files above 40 000 split, the drift of sprint 08 in TESTING, SPEC, ARCHITECTURE, the Handoff and the mapping, the metric queries `published-workspace-entries` and `channel-growth` (S6-30 P8), O-33 decided (O-S8-9) | S7-04, S8-09 |
| §5 "Duties of the step-6 write paths" | `IPublicationGateway`; `EntryRowLock` (`FOR UPDATE NOWAIT`) for republication and withdrawal; `PublicationError` and `RequestConflict` mapped; `SourceCandidateProductId` cleared; all three paths call `ResolveAsync` and the factory (ARC-07); a scope contract per path; a withdrawn entry and a merged product in the seeder; reports are never updated (O-S8-10). Flow B's scope comes from the project's copy, not `ScopeCriterionOf` (S8-10a P2, S8-26 OP2: kept) | S8-10a, S8-10b, S8-11, S8-13a, S8-17a, S8-22b, S8-26 |
| TD-106 (#516) | Product page, entries and entry detail `max-age=300` (🔧 `Directory:Entries:CacheAge`, O-S8-4); the search keeps an hour (watch, §9.4) | S8-11 |
| §5 display-name normalisation | Trim, NFC and collation-ignored characters; unique case-insensitively | S8-12 |
| §5 "Step 6 parts of the workspace" | Identity matches endpoint (S8-14a); S35 with the publish button (S8-14b); S34's card, S36, the entry of a removed candidate, WSP-04 complete (S8-15a); J2 complete (S8-15b); „Beitragen“ in the navigation with S53 (S8-18b); „Merken“, „Aus dem Produktverzeichnis übernehmen“, „Zu einem Projekt hinzufügen“ and the name hint (S8-21a/b); the metric queries (S8-09) | S8-14a – S8-21b |
| Flows D and E, S81 | S50 – S53, S55 with J3 and J7; product requests; S81 with accept, reject, merge and the stored administration log (O-S8-5); every directory read folds a merged product | S8-12 – S8-23 |
| §5 "Account deletion and export, later steps" | Profiles detached, the contributor link removed, entries withdrawn, reports purged; `contributions` in the export. **PRV-07 complete.** The ⚖️ part went to TD-121 | S8-24 |
| §5 "Legacy directory, M6.6d", #82 | `/products`, `/product/:id`, `/favorites`, `withProducts()` / `withFavorites()`, `loadProducts()` at start, `ProductsController`, the commented-out `FavoritesController`, the legacy DTOs, the tables `Products` and `ProductCriteriaFilters` (`RetireLegacyProducts`), the last direct `LiveAnnouncer` call, 15 of 16 TODOs, six icons; `stack.spec.ts` runs on S40. **ARC-05 without exception.** `[ApiVersion]` and the `#pragma` stay with the legacy filter (§5) | S8-25 |
| §5 "Deferred invariant parts" | TEN-06 (`PlatformAdmin`; `CatalogEditor` as a guard test), API-05 for publication and contribution, the PRV-04 identity part, the PRV-02 client cases, SIG-10 with Flow B, R-SHL-03, DIR-03; A11Y-02 for J2, J3, J4, J7 | S8-26, S8-27 |
| TD-109 (#515), #482 | J4 on S41/S42 with an organisation and list of its own; the signed-in `no-store` case of the product page; WSP-05 for an archived project; same-named saved lists show their last change (O-S8-6) | S8-27 |
| #580 | J7's chip grid (`aria-required-children`) and the use-case autocomplete | #581 |
| #170 | closed on 2026-12-04 with S7-28b (L2, L3) | S7-28b |
| Invariants made `active` | SIG-10, PUB-03, PUB-04, PUB-05, PUB-08, PUB-09, PUB-15, PUB-16, PRV-06 (rule as built), PRV-09, PRV-10, TEN-10, MOD-04 (withdrawal part), MOD-06 (republication part), DIR-03, WSP-05; PUB-07 and PRV-07 complete | S8-10a – S8-27 |

## 5. Planned debt — retires with a migration step (no extra work)

This code is legacy by design, or waits for a later step. Do not fix it on its own; replace it with the step. Rows new or changed in v8 are marked *(new)* or *(changed)*.

| Debt | Retires with |
|---|---|
| *(changed)* **Legacy filter.** These go with the activation of 2026.1 (S8-30, after O-1):<br>- `/filters` with `configuratorReleaseGuard`'s switch, `LEGACY_FILTER_PATH`, the nav "current" on `/filters`;<br>- `features/filters/`, `features/criteria/`, `withFilters()` / `withCriteria()`;<br>- `CriteriaController`, `CriteriaFiltersController`, `FilterTypesController` with their services, repositories and entities, and the tables `Criteria`, `CriteriaFilters`, `FilterTypes`, `CriteriaFilterExclusions`;<br>- `[Produces]` / `[ApiVersion]`, `AssumeDefaultVersionWhenUnspecified` and `#pragma warning disable AV0016`, the only suppression left (`ApiVersionConfiguration.cs:23`);<br>- CAT-10 with `ExistingCatalogSeed`, `LegacyCatalogReadTests`, `GenericCrudWriteTests`; then decide ARC-05: retire it, or keep it as "no generic CRUD base" (S8-25 P1, S8-09 P5);<br>- `marked` and `ngx-markdown` (decide O-32 first). `typedjson` and `reflect-metadata` stay, because `user.model.ts` uses them;<br>- the **3** entries of `LEGACY_EXCEPTIONS`, then #158 closes;<br>- #52;<br>- *(new)* dead legacy code outside the filter: `Person.cs`, `IRequest`, `TemporalViewModel`, `INonPersisted`, the `Console.WriteLine` handlers of `ApplicationDBContext` (S8-25 P2);<br>- *(new)* unread `de.json` keys: `COMMON.UPDATE|SEARCH|TYPE_IN_YOUR_NEW|LANGUAGE|PLEASE_WAIT`, `MENU.HOME_LABEL`, `FILTERS.LABEL`; `COMMON.NAME|LINK` are read only by a test (S8-25 P3);<br>- the last TODO in code (`filterTypes.enum.ts`, „i18n“);<br>- `/filters` as the default path of `scripts/smoke-dev-server.mjs`;<br>- the 404 of `/api/v1/catalog/*` on staging (TD-110) | legacy removal (S8-30, S8-31) |
| *(changed)* **Step 7 (moderation):**<br>- the file store in the backup and the runbook (ARCHITECTURE §10.4), and the EXP-05 file-store part;<br>- a policy of its own for `moderation:review`;<br>- the role-change audit trail (TD-43) and the stale permissions of an open tab (#488);<br>- `EntryVisibility` revisited with MOD-01;<br>- *(new)* `Restricted` on the workspace views reads as published, and the S32 link leads to a 404 (S8-10b P4); S53 offers no withdrawal for a restricted item (S8-18b P4);<br>- *(new)* the identity matches include products whose entries are all withdrawn or restricted (S8-14a P2);<br>- *(new)* only the entity and the factory keep a withdrawn entry withdrawn; the interceptor does not refuse a state change by a later path ("reinstate"; S8-11 P3);<br>- *(new)* a republication by another profile answers 409 `profile-mismatch`, which reveals a restricted entry (S8-17a P6);<br>- *(new)* withdrawn entries of a detached profile can be handled only by a moderator; the moderation record, reports and counter-statements of a deleted account are step 7's part of R-AUTH-10 (S8-24 P2, P3);<br>- *(new)* O-33 „Mit Konformitätsbericht“ with the report upload (M7.3, O-S8-9) | step 7 (M7) |
| *(changed)* **Deferred invariant parts:**<br>- TEN-06 for `CatalogEditor`: no route uses the role, only a guard test (S8-26 OP3);<br>- EXP-05 file-store part (step 7) | their steps |
| Step-6 leftovers not checked in this review: the unnamed sections of V226, V355 and S6-16 D5 get their names when their screens change | touch |
| Legacy route without a page-title key and without an H1: `/filters` | S8-31 |
| The API sends English validation messages without codes for legacy endpoints; the invitation endpoint answers a member's address with an English 400 that the client prevents (S5-17b). See TD-113 for the module endpoints | each step's module validation |
| Uppercase legacy roots in `de.json`; `ERROR.GENERIC` waits for `errors.generic` (TD-79) | rebuild of each screen |
| No backend test of the legacy seeded exclusions, only J1 | legacy removal |
| The Development rebuild deletes organisations through IdentityAccess only; the Configurator and Platform rows stay (Development only, S6-10b P2) | touch (the rebuild) |
| Unused legacy `Member` role rows in development databases | `down -v` of a development database |
| Legacy projects fail on a warning only in CI, not locally | legacy removal |
| K5 „Warum diese Priorität?“ outside a detail panel: no UX key for the hide state | first screen with K5 outside S11 |

**Not tracked on purpose:**
- CI has no NuGet or Docker cache.
- Serilog stamps with the system clock.
- Files without logic count for coverage.
- Old JWTs stay in the `localStorage` of browsers used before step 3 and are never read.
- The host ships the guarded `TestClock`.
- The 428/409 helpers exist twice.
- The export reads `FindOfProjectAsync` once per project.
- `MetricQueryTests` seeds once per query.
- `DirectoryJsonAnswer` copies `CatalogJsonAnswer` (watch, §9.4).
- The usage events keep the UTC day.
- *(new)* Flows B and D do not call `ScopeRatings.ScopeCriterionOf`; tests hold the conversions equal (S8-26 OP2, kept).
- *(new)* Flow E stores no product parts; the update mode derives them from the stored criteria (S8-17a P2; watch with the first release change).

The won't-fix findings of the sprint-08 reviews that need no follow-up are listed only in their protocols, for example:
- S8-02 (five rows of §3);
- S8-03 F1 – F5;
- S8-04 R3 – R5, R7, R8;
- S8-05 R4, R5, R8, R11;
- S8-07 R3, R5;
- S8-09 R6;
- S8-10a R3, R4;
- S8-10b R3;
- S8-11 R2, R5;
- S8-13a R6 – R8;
- S8-13b R3 – R5;
- S8-14a R2, R3;
- S8-15a R6, R7;
- S8-15b R1 – R7;
- S8-16a R3 – R6;
- S8-16b R6;
- S8-17a R5;
- S8-17b R2 – R5;
- S8-18a R3, R4;
- S8-18b R2, R5;
- S8-19 R5, R6;
- S8-20 R5, R8;
- S8-21a R3, R4;
- S8-21b R3 – R5;
- S8-22a R8;
- S8-22b R7;
- S8-23 R8, R9;
- S8-24 R5, R8;
- S8-25 F-points and P5;
- S8-26 R3 – R5;
- S8-27 R2, R3.

## 6. Decisions waiting for the owner

CLAUDE §6.6: Claude Code must not decide these.

**Decided in sprint 08** (see `SPRINT_08.md` and the protocols):
- O-S8-1, O-S8-2, O-S8-4, O-S8-5, O-S8-6, O-S8-9 (O-33 → P1 with M7.3), O-S8-10;
- the task decisions of S8-08, S8-10a – S8-27.

**Not taken** (their tasks did not run): O-S8-3, O-S8-7, O-S8-8.

| Decision | Source | Needed by | Claude's proposal |
|---|---|---|---|
| *(new)* **TD-118** required status checks on `main`: was the rule removed on purpose? | ruleset 2026-12-16 | now | restore it with every stage check and strict up-to-date branches |
| *(new)* **TD-119** deploy `main` to staging and do the sprint-08 review there; staging's `SMTP_HOST`/`SMTP_PORT` | SPRINT_08 Rhythm, S8-02 OP1 | now | yes; remove the two variables unless they name Lettermint on 587 |
| **O-S8-3** — TD-92 part b: the bucket, the data processing agreement, `ALERT_EMAIL_TO`, a date; #469 | S8-06 | G-P (GP.2d) | #469 (b): the monitor asks only `/health/live` |
| *(new)* **O-36 / #526** profile creation limit | S8-12 P1 | before pilot users reach Flow D | (a) 5 per day 🔧 |
| *(new)* **O-35 / #562** merged product and stored candidate links | S8-21a R1 | sprint 09 | (b) resolve on use |
| *(new)* **O-34 / #543** refuse the request of a changed session | S8-05 R2 | before G-P | (a) marker request header, 409 `session-changed` |
| *(new)* **O-37 / #527** look-alike display names | S8-12 P3 | legal review O-4 | — (with vendor authenticity) |
| *(new)* **O-38** the profile kind in Flows B and D (TD-121) | S8-10a P3, S8-13a P4 | legal review O-4 | — |
| *(new)* **O-39** a limit of assessments per report (TD-122) | S8-13a P6 | any time | at most the number of criteria of the release |
| *(new)* **TD-121** the ⚖️ step-6 rules (detached names, erasure, the administration log, product requests in the export, purge timing, consent versions) | S8-24 P1, P4; S8-11 P8; S8-13a P7 | G-R (O-4) | — |
| *(new)* **#577** a seeded `PlatformAdmin` on the E2E stack | S8-23 P1 | sprint 09 | yes, in `E2E` only |
| *(new)* **#579** keys for same-named project copies | S8-27 P1 | M6 closes | the rule of #482 |
| *(new)* **#544** a signed-out tab takes over another tab's sign-in: silent or announced; the anonymous draft | S8-05 R6 | pilot feedback | silent; keep the draft |
| *(new)* S8-04 decision 1: default public addresses refused also in `E2E` ((a), built) or spared ((b)) | S8-04 OP1 | any time | (a) as built |
| *(new)* withdrawal without the `ConfirmedEmail` gate | S8-11 P9/R3 | any time | leave it |
| *(new)* may a new statement name an inactive use case | S8-17a P7/R6 | before 2026.1 is active | — |
| *(new)* TD-126 a note without a value in Flow B; `changedSince` and list changes | S8-10a P4, S8-10b P2 | pilot feedback | keep the note private |
| *(new)* TD-112 labels above the field below 600 px | S8-19 P3 | before G-P | yes |
| **O-S8-7** #481 the sender default, TD-105 digests, `PRODUCTION_URL` | S8-28 | first production deployment | as in SPRINT_08 |
| **O-S8-8** TD-77 Prettier | S8-29 | any time | enforce |
| **TD-49** the tester; the guide extended to M6 | S7-17 | G-P (GP.5) | extend the guide first |
| **TD-29** legal page content; the O-6 channel | S6-28 P1 | before G-P | — |
| **TD-53** BIT inklusiv permission | S4-20a P2 | before G-P | — |
| **TD-74** disk space | S6-01 | now | — |
| **TD-79, TD-80** the UX copy list and Figma frames (§3.6) | the protocols named there | next UX copy version; before G-P | — |
| **O-27 / TD-62**, **TD-93** | S5-19 P4, S6-29 P4 | legal review O-4 | — |
| **O-29 / TD-90**, **O-32**, **TD-98**, **TD-107**, **TD-82**, **TD-69**, **TD-81**, **#377**, K5 menu on „Geprüft nach …“, **#299** search, `RateLimits:Invitation` / UX-O11 | v7 §6 | as in v7 §6 | as in v7 §6 |
| **O-S6-8** "release 2026.1 active" in the G-P gate | SPRINT_06 | G-P gate | yes |
| Project team: priorities, rationales and titles of 2026.1 (O-1, K-1, K-6), short descriptions, O-6, O-14, O-16 | S3-27 … | S8-30 | — |

## 7. Issue hygiene

- **Closed in the sprint (14):** #82, #170, #467, #468, #479, #482, #484, #487, #498, #502, #506, #515, #516, #580.
- **Opened in the sprint (9):** #526, #527, #528, #543, #544, #562, #577, #579 (and #580, closed). Seven of them had no milestone. **Set on 2026-12-16** (owner's go-ahead), so M6 can close with #579 alone:
  - G-P: #526, #528, #543, #562, #577;
  - G-R (legal review): #527;
  - M7: #544.
  No open issue is left without a milestone.
- **Milestones:**
  - **M6** has one open issue, #579. Close M6 when #579 is done, or move #579 to G-P if the keys wait.
  - **G-P** has 20 open issues: #102, #259, #311, #377, #455, #469, #517; the five above; and the eight of §8 (#584 – #591).
  - **G-R** has #480, #481 and #527. **M7** has #488 and #544. **M2** has #299. **Legacy removal (2026.1)** has #52 and #158.
- **CI on `main`:** 7 of 42 CI runs failed, all in stage 6.
  - **Named and fixed:**
    - 48423148354 (J3 on WebKit, strict mode; 77cc6694);
    - 49314020981 and 49321793378 (the reflow spec's mocked candidate; #575);
    - 49571004302 and 49577876131 (J7's chip grid; #580/#581).
  - **Not named:** the three 300-s hangs in `tabTo` (TD-131).
  - **PRs merged with a red stage 6:** #564 and #567, because no check is required (TD-118). **Lesson:** a red required check is never merged around; if it cannot be fixed at once, revert.
  - CodeQL passed on every push and on both scheduled runs.
- **Deploy staging:** no run since 2026-12-02 (TD-119). **Release check:** no run since 2026-12-03.
- **Alerts:**
  - Dependabot 20 and 22 are open (TD-120);
  - 18 and 19 were fixed in S8-08;
  - no CodeQL alert is open.
- **Open Dependabot PRs (8):** #563, #568 – #574. None pulls .NET 11 (`dotnet list package --outdated` shows the 11.x majors as available; O-S7-11 holds).
- **Proposed issues from the protocols** (S8-09 P2): this register tracks every one as a row; eight got an issue with this review (§8).

## 8. New issues

Created on 2026-12-16 for the **TD-** items that need one (owner's go-ahead). Each holds the problem, the fix and "done when".

| Item | Issue | Labels | Milestone |
|---|---|---|---|
| TD-131 | #584 E2E: `tabTo` hangs until the test timeout — three red runs on `main` with no named cause | tech-debt, bug | G-P |
| TD-111 | #585 S80: a chunk-load failure while S80 shows gives no title, focus or announcement | a11y, bug | G-P |
| TD-112 | #586 S34a, S55: floating labels are cut off at 320 px | a11y, question | G-P |
| TD-113 | #587 Error summaries show the server's English field messages (S35, S51, S55) | a11y | G-P |
| TD-114 | #588 S34 „Nicht verknüpft“ for a linked candidate; S32 „Nicht veröffentlicht“ for a published one | bug | G-P |
| TD-133 | #589 Test: build the API's service provider with `ValidateScopes` and `ValidateOnBuild` | tech-debt | G-P |
| TD-125 | #590 Republication of a merged duplicate's entry stays with the duplicate | tech-debt | G-P |
| TD-129 | #591 Lint rule: `LiveAnnouncer` only inside `core/a11y/` | tech-debt | G-P |
| #526, #528, #543, #562, #577 | milestone set | — | G-P |
| #527 | milestone set | — | G-R |
| #544 | milestone set | — | M7 |

The other new rows need no issue: they are an owner decision (§6), a touch item or a watch item. TD-118 and TD-119 are repository and deployment settings of the owner; TD-120 is the Dependabot batch.

## 9. Fix plan — when to fix what

### 9.1 Sprint 09 — the G-R gate, the carried tasks and the G-P rest

Carried from sprint 08:
- S8-06 (TD-92, #517, #469);
- S8-28 (#480, #481, TD-105, TD-29's checks);
- S8-29 (TD-77, `SECURITY.md`);
- S8-30 and S8-31 on arrival;
- S7-18 when the tester's findings arrive.

New debt budget: **≈ 7 points**.

| # | Work | Items | Pts | Note |
|---|---|---|---:|---|
| 0 | **Owner, before the sprint starts:** restore the required status checks; deploy `main` to staging and do the sprint-08 review there; staging's SMTP variables | TD-118, TD-119 | 0 | **first**: without the rule every later Definition of done is unenforced |
| 1 | The two vulnerability PRs, then the rest of the Dependabot batch one at a time | TD-120 | 0.5 | first, like S8-08 |
| 2 | `tabTo` fails fast; name the cause of the three hangs; the `saved-list-page` flake; a `ValidateScopes` test | TD-131 (#584), TD-132, TD-133 (#589) | 1 | early: a red run on `main` puts every PR in doubt |
| 3 | Accessibility without the tester: S80 after a chunk-load failure; English server messages in summaries; S50's announcement order; the `currentNavigation()` pages; labels at 320 px after the design | TD-111, TD-113, TD-115, TD-112 | 2 | the keys of TD-115 and TD-112 from the owner |
| 4 | Merge follow-ups: stored candidate links and republication of a duplicate | #562, TD-125 | 1 | after O-35 |
| 5 | Small fixes in one PR: one U+0000 check in Platform; the `fresh` read on S40/S42; the S34/S32 rows; the `LiveAnnouncer` lint rule; the S34a date hint | #528, TD-117, TD-114, TD-129, TD-116 | 1.5 | |
| 6 | `reflow.spec.ts` split by area | TD-83 | 0.5 | on a quiet `main`, like S8-29's formatting PR |
| 7 | E2E administrator journey | #577 | 0.5 | after the owner's yes |
| — | Documentation: room in `CLAUDE.md`, the task-prompt template, the third ROADMAP version, the SPRINT_08 close-out | TD-135 | 0 | in the sprint-09 planning and its documentation session |
| — | **Owner:** profile limit (#526) before Flow D opens to pilot users; #543; #579's keys; disk space (TD-74); the tester and the guide for M6 (TD-49); the bucket (TD-92); the legal texts and O-6 (TD-29); BIT inklusiv (TD-53); the UX copy list (TD-79); Figma (TD-80) | | 0 | |

### 9.2 Before the pilot (G-P) and the public release (G-R)

| Fix | Items |
|---|---|
| G-P: the required checks on `main` and a staging that runs the code under review | TD-118, TD-119 |
| G-P: the backup rehearsed on staging with the off-host copy and the alert (GP.2d) | TD-92 (#455), TD-110 (#517), #469 |
| G-P: the tester's pass for M2 – M6 (GP.5) and its fixes (S7-18); no open issue labelled `a11y` + `blocker` | TD-49, #102, TD-41 |
| G-P: the accessibility defects found in sprint 08 | TD-111, TD-112, TD-113, TD-115 |
| G-P: no known vulnerability open | TD-120 |
| G-P: the public write paths protected against squatting and the session switch | #526, #543, #528 |
| G-P: legal texts and the O-6 channel; the BIT inklusiv permission; Figma frames for the M3 – M6 screens | TD-29, TD-53, TD-80 |
| G-P: "release 2026.1 active", if the owner keeps O-S6-8 | S8-30, S8-31 |
| G-R: the production deploy workflow, with green CI required on the commit, the commit in the images, digests, the production sender and its check | S8-28: TD-29, #480, #481, TD-105 |
| G-R: the legal review O-4 of the privacy and step-6 rules | TD-121, TD-62, TD-93, #527 |
| G-R: H2 high contrast | TD-69 |
| G-R: a `SECURITY.md` for private vulnerability reports | S8-29 |

### 9.3 M7 and the legacy removal

| Milestone | Fix | Items |
|---|---|---|
| M6 (close) | #579 | #579 |
| M7 | The step-7 row of §5; the role-change audit trail; stale permissions; the crash gap of an account deletion (TD-103) | §5, TD-43, #488, TD-103 |
| Legacy removal (S8-30, S8-31) | The first row of §5; #52 and #158 close; ARC-05 decided; the procedure keys served by the API (TD-70); the replay across an activation (TD-124); a selection or a stored assessment the new release no longer has (§9.4) | §5, #52, #158, TD-70, TD-124 |

### 9.4 Watch items — act only when the trigger happens

Rows new in v8 are marked *(new)*.

**Removed from v7:**
- "The first weekly Dependabot run after S7-03": done in S8-08; the ignores held.
- "A crash between the copy's and the project's commit": now part of TD-103.
- "Merges or renames of products exist": they exist since S8-22b. A kept development database needs `down -v` once; `e2e/support/directory.ts` follows `TestDirectoryData.cs`. Both are recorded in `docs/codebase/`.

| Trigger | Then | Source |
|---|---|---|
| *(new)* A required check of `main` is red after a merge | Fix it or revert the merge the same day; never merge the next PR around it (TD-118) | #564, #567 |
| *(new)* A test of the usage-event writer fails again | The assertion now tells whether it is a new cause; the old race cannot happen | S8-01 OP1 |
| *(new)* The next real failing "Deploy staging" run | Check that it prints `curl`'s exit code (#479 is proven only locally) | S8-02 OP4 |
| *(new)* A second `catalog import` runs at the same time | It may time out on `PACATIMP` after 60 s (`CommandTimeout`); run it again | S8-02 |
| *(new)* The pilot shows a time-zone need | An E2E with `timezoneId: 'America/Los_Angeles'` on S41; a change of `App:TimeZone` reaches anonymous browsers within an hour | S8-07 OP2, R5 |
| *(new)* Dependabot recreates a PR after a merge into the same lock file | Check the version and the head at merge time (it may pick a newer patch); rebase with `gh pr update-branch <n> --rebase` | S8-08 OP2 |
| `npm ci` fails with `EIDLETIMEOUT` or another registry error in an image build again | Re-run; if it repeats within a month, `fetch-retries` or an npm cache | runs of v7 |
| A .NET 11 package (EF Core, ASP.NET Core, Npgsql 11, `TimeProvider.Testing` 11, Serilog.AspNetCore 11, Sinks.Postgresql.Alternative ≥ 4.4) or TypeScript 7 / `@types/node` 26 | Stay on .NET 10 LTS and TypeScript 6. A package whose new major targets `net10.0` without pulling the next major of Microsoft.\*, System.\* or Npgsql may be taken after its licence check (ADR-013) | O-S7-11 |
| *(new)* The search's hour of cache disturbs in the pilot (a product listed after its last entry was withdrawn leads to S80) | A shorter 🔧 age for the search | S8-11 P2/R4 |
| *(new)* The legal review wants a delayed purge | A job, a setting and a state "withdrawn, not yet purged" | S8-11 P8 |
| *(new)* The ⚖️ consent wording changes | Change `Directory:Contribution:ConsentTextVersion` and the client's `CONSENT_TEXT_VERSION` in the same release | S8-13a P7 |
| *(new)* The first real product requests | Revisit the 🔧 limit of 5 per day and the missing duplicate check | S8-13b P5 |
| *(new)* The preview endpoint of Flow E is abused or shows load | Add a rate-limit policy (one line) | S8-17b R1 |
| *(new)* Pilot accounts hold many contributions, or S81 more than 50 requests | Paging for `GET /my-contributions` and the request list (TD-130) | S8-18a P3, S8-22a P4 |
| *(new)* A second catalog release becomes active (S8-30) | Decide whether S55's update mode says that it dropped an assessment the release no longer has; whether Flow E should store product parts | S8-20 P2, S8-17a P2 |
| *(new)* Pilot users meet duplicate candidates through Flow B | A check or a warning in S35 step 1 | S8-21a P4 |
| *(new)* Step 7 lists entries by their source | A clean-up query that nulls dangling candidate ids (TD-103) | S8-10b P3 |
| *(new)* A host of the profile chooser changes `kinds` at run time | Clear the chosen id | S8-12 P10 |
| *(new)* A `CatalogEditor` endpoint is built | `PlatformRoleEndpointsTests` fails until its routes are listed; then TEN-06 for the role | S8-26 OP3 |
| *(new)* A client test fails in CI without a cause | Check first whether it ran while another suite loaded the machine | S8-26 OP5 |
| *(new)* J2's product disturbs the „Beispiel Office“ or empty-search counts | Move those two counts to `nextSearchTotal` | S8-15b R6 |
| *(new)* A decision e-mail of S81 fails and the requester asks | A resend; only on pilot demand | S8-22a P3 |
| *(new)* The next rule goes into `CLAUDE.md` | Move text out first (37 950 of 38 000 characters) | S8-09 P4 |
| *(new)* S8-31 removes the legacy filter | Decide ARC-05; `typedjson` stays unless `user.model.ts` changes | S8-25 P1 |
| *(new)* A Playwright update | Also check whether `tabTo`'s hang (TD-131) changes; bump the image by digest with `@playwright/test` and change `docs/BASE_IMAGES.md` | S8-08 F6 |
| A Playwright or Firefox update | Check whether Firefox still crashes when `ariaLabelledByElements` is read in two worlds; if not, `keepAxeOffLabelledByElements` can go | TD-48, S6-06 P2 |
| A Dependabot PR updates `material-symbols` | Run `scripts/subset-material-symbols.sh` on its branch | S3-25 P3 |
| A Dependabot docker PR bumps `sdk:10.0.x` (now #568) | Push the matching `global.json` change onto it; run `check-api-notices.mjs --write` if stage 2 fails | S5-03 P1 |
| A Dockerfile or compose file changes an image tag | Change `docs/BASE_IMAGES.md` in the same PR | S7-15 |
| A service gains a build argument taken from `.env` | The images job of `release-check.yml` must stop using `.env.example` | S7-14 R4 |
| An update of `Microsoft.Extensions.Identity.Core` (now #563/#573) | Recheck the two overrides of `ClockedUserManager` | S5-13a |
| More than one API instance | These assume one instance: migrations, log retention, the usage-event queue, the first Data Protection key, the in-memory rate limiters, the `KeyedRateLimiter`, the `PasswordResetMailQueue`, `AccountTokenCleanupService`, `InvitationCleanupService`, `DatabaseLogGate`, *(new)* the importer's advisory lock is fine across instances | S3-23 … S7-02 |
| A new reverse proxy, log sink or log pipeline | `X-Forwarded-Proto` from a trusted address, mask `/geteilt/…` and `/api/v…/shared/…`, no compression of `/api/`, route `/health/` if monitored | S5-07 … S7-09 |
| The first deployments from CI | A restart shorter than 5 s is not seen; one failed runner request counts as the outage | S7-10 R4/R5 |
| A new environment name | Check `SessionCookiePolicy`, `TestClockGuardTests` and the start-up refusals of S7-09 | S5-07, S7-09, S8-04 |
| A restore | Raise `Concurrency:ETagEpoch`, stop the `backup` service first; never start the API as `Development` on a restored database | S6-29 |
| The `.rows` files of the backup shrink night after night | Look at the trend (`TECHNICAL.md` §7.4 step 3) | S7-11 R3 |
| An alert mail repeats after a deployment | Expected: the watch state is lost on deploy | S7-11 R6 |
| Load shows the per-request work | Raise 🔧 `Session:SecurityStampValidationInterval`; skip the membership query by endpoint metadata; revisit `no-store` on signed-in reads; a waiting request holds a connection | S5-29, S6-18, S7-08 R4 |
| The error log shows `40P01` deadlocks or a 409 for a stored assignment | Expected (S7-08 R3/R5) | S7-08 |
| The error log alerts on `DbUpdateException` from a repeated assessment write | Expected race of S6-18 R5; lower its level | S6-18 R5 |
| *(new)* The error log shows a 500 after an S81 decision was saved | An exception other than `EmailDeliveryException` while sending (S8-22a R6) | S8-22a R6 |
| An organisation's lists or projects grow large | Paging for `GET /configurations` and the project list | S5-20a R3, S6-11 P5 |
| A product gets hundreds of entries | Page the entries per channel on the product page | S7-27a P3 |
| Real product names in the pilot | Revisit the order among unrelated vendors and 🔧 `Directory:Identity:NameSimilarity` / `MaxMatches` | S7-23 P6 |
| The database image or server changes | `sort=name` depends on the collation (`en_US.utf8`) | S7-25 R6 |
| A release gains English texts | `DirectoryJsonAnswer` and `CatalogJsonAnswer` need language negotiation: one shared helper in Platform; an ADR for English catalog texts, a second `ExportTexts` resource | S7-25 P7, S4-23 |
| `PublishedEntries` or `CurrentVersionId` is renamed | The hand-written deferred foreign key is not carried; `DirectoryMigrationTests` fails | S7-21 R7 |
| A new caller of `Criterion.MarkSupersededBy` | It must load `Successors` first | S7-20 R2 |
| A write path leaves a version newer than the current one | S42 would label it „Frühere Fassung“ | S7-29 P3 |
| A failed filter-options read plus a crafted link with an excluded combination | S40 shows S80 after the 400; acceptable unless users report it | S7-26 R8 |
| A component uses a colour role that Handoff §1.2 does not list | Add the row in §1.2 and in `$figma-colours` | S7-19 P5 |
| Enter in S12's name field in the outdated state | It sends the save again; change only if users report it | S7-13 P2 |
| 2026.x is activated | A selection the new release excludes ends on S11's failure state with the generic notice; down -v on the dev stack after S7-20-like catalog changes | S6-27 P1/P2, S7-13 P3, S7-20 P6 |
| Users report the session warning at the wrong time | Send the server's time with the expiry headers | S5-30 R6 |
| A stored release is changed in place, or CAT-05 is relaxed | `PersistedConfigurationSource` diverges from the stored `ResolvedLevel` | S5-19 R4/R5 |
| More callers of `ICriteriaListDeletion` or `IShareLinks.DeleteOfOrganizationsAsync` | They need a membership check of their own | S5-28a R4 |
| The server's sole-owner refusal regresses | The read-only E2E tests would delete the shared seeded Owner | S5-28b R7 |
| `ShareLinks:DefaultExpiryDays` or `MaxExpiryMonths` change | Update `criteria.share.expiry.hint` (TD-79) | S5-24 P2 |
| A SPEC §7.2 field limit changes | Change the client constants, or serve them (TD-70) | S5-22 P5 |
| Share links are abused | Add a rate limit | S5-23 |
| Owners complain about onboarding time, or a pilot office behind one NAT address hits the registration limit | Revisit 🔧 `RateLimits:Invitation` and UX-O11 | S5-17a P3, S5-12a R7 |
| A rate-limit window misbehaves | Write a limiter on `TimeProvider` | S6-26 P5 |
| Developers hit 429 on the dev stack | Relax `SignInAddress` in `docker-compose.dev.yml` | S6-26 P4 |
| A browser changes its chunk-load error message | Add it to `CHUNK_LOAD_MESSAGES` | S6-27 P3 |
| An offline regression of the chunk reload | Add an offline E2E | S6-27 P5 |
| Users end on the browser's own error page after a deployment | A `/health` probe before the reload (owner decision) | S6-27 P6 |
| A third background job | A shared base for the timer loop | S6-05 |
| A sixth user setting | `UserPreferencesValues` is positional | S6-19b |
| Material renames `.mat-mdc-radio-checked`, changes when `mat-sidenav` records its restore target, or when it clears the active option | Recheck the edit dialog's focus, `App.menuClosing()`, `chooseFirstOption` | S6-14 R5, S7-01 P3, S4-14b |
| `ubuntu-24.04` drops Google Chrome | Install a browser for the `ng serve` smoke | S6-07 R2 |
| Vitest's 5 s timeout bites in CI | Raise it for the named specs | S6-24 P4 |
| `SPEC_v3.md` is written | **87** client files carry `@spec docs/SPEC_v2.md`; rename them in the same PR, or change the rule to the pattern of CLAUDE §2 (TD-135) | scan 2026-12-16 |
| The legal texts contain `mailto:` links, tables or images | Extend the parser; give a page with real headings its own axe assertion | S6-28 P1/R2 |
| Users report it (pilot) | **Each has a proposal in its protocol:**<br>- an unnoticed failed autosave;<br>- lost input after a conflict;<br>- the clipboard refused;<br>- Readers missing the S34b filter;<br>- a copy confused with its list in the export;<br>- the return target lost through the registration;<br>- the legend state on S60;<br>- swapping two procedures;<br>- no compare select on S42;<br>- repeated region names;<br>- *(new)* S34b's title-row hint updates only when the tab is left (S8-15a P5);<br>- *(new)* S52 does not take S40's search text (S8-16b P4);<br>- *(new)* a colleague's entry gone after an account deletion (S8-24 P5) | the named protocols |
| The E2E stack gets a real secret | Check the `compose.log` artefact again | S5-11 |
| A release has a criterion with three or more procedures, or the font changes | Recheck the tab labels at 320 px | S5-06, S6-16 P4 |
| A release has a requirement without a procedure text for an app type that selects it | Fix the data or the rule | S5-31 R3 |
| A Content-Security-Policy is introduced | The `pixelsAt` E2E helper loads a `data:` URL | S5-32 R3 |
| The Angular/esbuild chunk-hash alphabet or length changes | Recheck the nginx `immutable` pattern | S5-01 |
| A consumer needs OpenAPI 3.1/3.2 | Set `OpenApiVersion` in Swashbuckle 11 | S5-04 P4 |
| A client is served from another origin than the API | Architecture decision first (CORS, `SameSite=Strict`) | S5-08 |
| Two open PRs write the same document version | The second to merge renumbers | S5-05 P5, S8-09 P6 |
| A pull request names an issue it does not close | No closing keyword in front of the number | S7-10 |
| A push gets no CI run | Verify, then push an empty commit | S7-29 |
| MCR is slow or down | Add a retry to the image pull | S4-01b P4 |
| A Dependabot NuGet group opens mid-servicing more than once | Add a `cooldown` of 1–2 days for `nuget` | S4-06 P2 |
| The project moves to Node 26 | `.nvmrc` files and the client Dockerfile together | S4-06 P3 |
| A new version of a package in `EMBEDDED` of `check-api-notices.mjs` | Review what it embeds | S4-27 |
| A ClosedXML release needs SixLabors.Fonts ≥ 2 | Do not take it (D12) | S4-20b F6 |
| Anyone calls `AdjustToContents` or measures text in the export | Refuse: the API image has no fonts | S4-20b F4 |
| A new or renamed fixture quotes BIT inklusiv texts | Add its path to the BIT block of `REUSE.toml` | S4-04 R4 |
| 2026.x texts are exported | Check that the CSV formula guard does not prefix catalog text starting with `-` | S4-20a R2 |
| The project team's first release PR needs the database checks of the import | `catalog validate` or a CI step with a throwaway database | S4-05 P1 |
| 2026.1 gets its priorities | Document starting a kept dev database without `T.1` | S4-08 P2 |
| A later screen gets a sticky bar | Reuse the S11 `focusin` fallback and `pa-criteria-action-bar` | S4-18a P5 |
| Usability tests object to collapsing example groups after a tab switch | Keep the tab content attached | S4-15b P4 |
| A deployment ships a client before its API | Deploy client and API together | S4-15b P6 |
| A test asserts a closed Material overlay | Wait with `vi.waitFor` | S4-20b F7 |
| The next change to `Release2026_1Tests` | Read the folder from the repository, not the build output | S4-05 P2 |
| An unhandled startup exception is hard to see | The API container exits with 139, not 134; open an issue | S4-26 R5 |
| `eslint` / `typescript-eslint` versions drift between `e2e/` and the client | One Dependabot group for both | S3-26 P3 |
| The first real C# CodeQL finding, or a missed one | Revisit `build-mode: none` for C# | S3-03 R2 |
| No push to `main` for 60 days | Re-enable the weekly CodeQL schedule | S3-03 R4 |
| A module needs a map that is tedious by hand | ADR-015 rule 4: revisit Mapperly | S3-07 P4 |
| The API is meant for third parties | Revisit O-S3-2 (Swagger only in `Development`) | S3-06 P3 |
| A hotfix version older than the newest release is imported | Check the successors by hand | S3-16 P2 |
| A size limit on `IMemoryCache` | Give the catalog entries a size | S3-17 P2 |
| A document defines a range for `PriorityRecommendation.Weight` or `Level`/`Source` | Add the CHECK constraints | S3-13 R6 |
| An icon is chosen by `fontIcon`, `svgIcon` or a CSS class | Extend the icon check | S3-25 R4 |
| A future SDK breaks NetArchTest | Fork `NetArchTest.eNhancedEdition`, with an ADR | S2-05 P3 |
| One of the gate's known limits bites | Read the result reports instead (option 1B) | S2-09 P1 |
| First deployment of a new module schema | The database role needs `CREATE` on the database and on `public`; `pg_trgm` needs an administrator where the role may not create extensions | S2-07 P5, S7-23 P7 |
| Dependabot rebases a PR after the CI review | Check the head commit at merge time | S2-04 P5, S8-08 |
| CI run times hurt | NuGet and Docker layer caches | S1-20 P4 |

### 9.5 Recurring

- **End of every sprint:** process step 14 → `TECH_DEBT_v<n+1>.md`, which deletes the third-newest version.
  - Move done items to "Done", add the new findings of the sprint protocols and reviews, and re-score.
  - Check the milestones of new issues and the CI runs on `main`: a failed run is a finding until its cause is named.
  - Check that every issue closed for a CodeQL or Dependabot alert really closed the alert.
  - Check that every protocol finding marked "follow-up issue" or "proposed issue" has an issue or a row (§7, §8).
  - Fill in the sprint's close-out table.
  - *(new)* Check the ruleset of `main`: the `required_status_checks` rule with every stage check and strict up-to-date branches (TD-118).
  - *(new)* Check the date of the last `deploy-staging.yml` run: the sprint review runs on a staging that has the sprint's `main` (TD-119).
  - An interim version made mid-sprint is replaced by the full version of the same number at the close-out.
- **Start of every migration step:** open its GitHub milestone, and plan its debt together with the step's invariants. Delete its `LEGACY_EXCEPTIONS` entries as files are replaced (#158).
- **Every screen task:** new icons go into the icon list. The screen joins `reflow.spec.ts` with one axe run on its richest state. It is compared with its Figma frame in a browser, or the protocol says why not (TD-80).
- **Every task:** check the size of `CLAUDE.md` before adding a rule (38 000 characters) and write the task's state into `docs/codebase/`, not into `CLAUDE.md`. *(new)* Never merge with a red required check (§7).
- **End of every migration step:** review the axe suppression list (TESTING §12.4); it must be empty before G-P. Plan the manual screen-reader pass of the step with the tester (A11Y-07), using the guide and updating it first for changed screens.
- **Weekly:**
  - Dependabot pull requests: check the licence of new versions before merging (CLAUDE §10); regenerate `THIRD-PARTY-NOTICES.txt` for NuGet updates; merge PRs that share a lock file one at a time; bump the Playwright image by digest with `@playwright/test`; run the icon subset for `material-symbols`; change `docs/BASE_IMAGES.md` with an image tag.
  - nginx: merge even minors (stable branch), close odd ones.
  - CodeQL and Dependabot alerts: *(new)* an alert open for more than a week is a finding (alert 20 waited four days).
  - The CI runs on `main`, and the deploy and release-check runs.
