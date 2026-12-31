# S9-13a — Moderation server 2a: decisions and the append-only log

> **Sprint:** 09 · **Task:** S9-13a (M7.1) · **Issues:** none (TECH_DEBT_v8 §5 step-7 row; #621 is touched, not closed)
> **Requirements / invariants:** R-MOD-08, R-MOD-09, R-MOD-13 – R-MOD-15 (R-P1-01); **MOD-02**, **MOD-03** and the new **MOD-09** flip to `active`; MOD-04 and MOD-06 (the parts of the moderation endpoints and the log), PUB-13, TEN-06 (the Moderator's routes), ARC-04 (a tenth member), SEC-02; TESTING v176 (V709 – V717), ARCHITECTURE v154 (C242), SPEC v3.6
> **Status:** done by Claude Code (2026-12-30), plan approved by the owner with the decisions below. Pull request #632; not merged by Claude Code.
> **Scope:** exactly the row of S9-13a: the five actions of a moderator on an **entry** with the append-only log and the closing of the open reports, the case read S83 needs, the e-mails of a decision, the restricted list of the queue. **One EF migration (Moderation: `AddModerationActions`; none in Directory or IdentityAccess).** No new package or project, no client change, no UI string outside the e-mail texts, which were in the UX copy.
> **Owner decisions (2026-12-30, on the plan — „the recommended option for D1 to D4“):** **D1 (a)** — the case gets the entry's card through one new read of `IEntryModeration` that returns it as an opaque object; Moderation never learns what a card holds. **D2 (a)** — the author's address is asked of IdentityAccess by contributor profile (`IAccountContact.FindEmailAddressOfProfileAsync`), which answers only the address. **D3 (a)** — 🔧 `Moderation:ContactAddress`, empty by default and validated as one address; whether the release check requires it stays with S9-22. **D4 (a)** — the author's withdrawal that closes reports as `withdrawnByAuthor`, and its e-mail to the reporters, are built with S9-13b; this task builds only the message type and reads its text. **After the first report (2026-12-30):** `versionPublishedAt` is added to the case (§5 P1 (a)), and the product page as the link of the „reinstated“ e-mail is confirmed (§5 P2). Written from S9-11, accepted on 2026-12-21: §10 T2, T3, the due parts of T4, and MOD-09 of T13; §11 A6 and the due part of A8.

## 1. Starting point

`main` at 76a14480 (S9-06 and its follow-up #625 merged). Another session (S9-14, containers `s914-*`) worked on the same machine; **no local E2E run** — the task changes no screen and adds no E2E test, the suite runs in CI.

| # | Finding | Consequence |
|---|---|---|
| F1 | S9-12 had built and tested the four further transitions of `IEntryModeration` (`BeginReviewAsync`, `RestoreAsync`, `RestrictAsync`, `WithdrawAsync`) with the waiting row lock and the caller's transaction | The actions call them; no change to the state machine or the interceptor |
| F2 | **`RestoreAsync` is one transition for two actions**: the Directory allows `Published` from `UnderReview` (keep) and from `Restricted` (reinstate), so „keep“ on a restricted entry would have reinstated it | `EntryTransition` gains `From`, the state under the lock; `ModerationDecisions` checks the state its action starts from and rolls back otherwise (409). Tested for both crossings |
| F3 | SPEC §8.34 wants `entry` „as §8.15 answers it“; the card types and their projections are internal to the Directory, and ARC-04 pinned „no member takes or returns content“ | Stop condition of the plan; decided D1 (a): `ReadCaseAsync` returns the card as `object`, built by the product page's own projections. The architecture test names it as the one member that returns content |
| F4 | An author e-mail needs an address for a contributor profile; `IAccountContact` answered only by account, and `UserContributorLink` must not leave IdentityAccess (PRV-04) | Decided D2 (a) |
| F5 | The ⚖️ marker texts of the author's e-mails have `{{contact}}`; no setting held a contact address (SPEC O-45 names `Moderation:ContactAddress`) | Decided D3 (a) |
| F6 | All ten e-mail keys were in the UX copy (v66) and in `Texts/de.json`; the marker texts carry the link inside their one sentence | No key added, no wording touched. The HTML part of these e-mails has no `<a>` (the composer links only a line of its own) — the legal review's texts will decide the final shape |
| F7 | The queue's order „a new version of a restricted entry by its day“ (§8.34) needs the moment of the current version, which `ModeratedEntry` did not carry | `ModeratedEntry.CurrentVersionPublishedAt` — a **deviation from the plan**, which said the queue needs no new member of the Directory (§5 P2) |
| F8 | Nothing lets a restricted entry get a new version yet: a republication of a restricted entry and its kept state are S9-13b | `restrictedNewVersion`, `hasNewVersion` and `versionSinceRestriction` are built and tested on rows a test stores; they show for real from S9-13b on |
| F9 | The integration host's captured e-mails are shared by all tests of a class and were never cleared; the fake clock gives every row of a test the same instant | `ModerationTest` clears the capture before each test, and `WalkAsync` moves the clock a second before each action |

**Merge of `main` (2026-12-30, after S9-14 / #631 was merged first).** S9-14 had taken `TESTING_v175.md` (V705 – V708), SPEC v3.5 and codebase §2.190 (§2.189 was S9-06's). This task's test changes are therefore **`TESTING_v176.md`, V709 – V717** (v175 is main's, v174 deleted as third-newest), its SPEC notes are **v3.6** and its codebase section is **§2.191**; `ARCHITECTURE_v154.md` (C242) stands — S9-14 wrote no ARCHITECTURE version. No code conflict: S9-14 changed the client, E2E and documents only. The earlier commits and the pull request's first description still name the old numbers.

## 2. Changes

### 2.1 Moderation

- **`Domain/ModerationAction`** with `ModerationActionKind` (`BeginReview`, `Keep`, `Restrict`, `Withdraw`, `Reinstate`; `KeepStatement`, `RemoveStatement` reserved for S9-16 — S9-11 §11 A6) and `CounterStatementId?`. Private init-only properties, one factory `OfEntry`. `ModerationActionConfiguration`: table `ModerationActions`, the reason check, the index, the declared trigger. Migration **`AddModerationActions`** (`internal`): the table, the function `moderation.refuse_moderation_action_change()` and the row trigger `TR_ModerationActions_AppendOnly` (`BEFORE UPDATE OR DELETE`, SQLSTATE 23001).
- **`ModerationDbContext`**: `ModerationActions`; `SaveChanges`/`SaveChangesAsync` refuse a changed or removed log row.
- **`Decisions/ModerationDecisions`**: one transaction — transition through `IEntryModeration`, the check of the starting state, one log row with the current version, the open reports closed (`ContentReport.Close`), commit; then the notifier. **`Decisions/DecisionEndpoint`**: `POST /api/v1/moderation/entries/{id}/actions`. **`Decisions/DecisionNotifier`**: the author's three e-mails and the reporters'.
- **`Cases/ModerationCase`, `Cases/CaseEndpoint`**: `GET /api/v1/moderation/entries/{id}`. **`Cases/ModerationCases`**: the restricted list, `restrictedNewVersion`.
- **`ModerationSettings`**: `ContactAddress`.

### 2.2 Directory, IdentityAccess, Platform, host

- `IEntryModeration`: `ReadCaseAsync` → `ModeratedEntryCase { Entry, Card, Versions }`; `ModeratedEntry.CurrentVersionPublishedAt`; `EntryTransition.From`. `EntryModeration` implements them; `ProductPage.ModerationCardAsync` builds the card of an entry in any state with the projections the product page uses.
- `IAccountContact.FindEmailAddressOfProfileAsync` (`AccountContact`).
- `Platform.Contracts/Email`: `ModerationEntryRestrictedEmail`, `ModerationEntryWithdrawnEmail`, `ModerationEntryReinstatedEmail`, `ModerationReportClosedEmail` with `ReportClosedOutcome`; `EmailComposer` and `EmailTexts.Required` (ten keys).
- `appsettings.json`, `docker-compose.yml`, `.env.example`: `Moderation:ContactAddress` / `MODERATION_CONTACT_ADDRESS`.

### 2.3 Tests

Unit `Moderation/ModerationActionTests`, `ModerationSettingsTests`, `Email/EmailComposerTests`; architecture `Moderation/ModerationLogTests` (new), `EntryModerationApiTests`; integration `ContentModeration/ModerationDecisionEndpointTests` and `ModerationCaseEndpointTests` (new), `ModerationTest` (helpers), `Persistence/ModerationMigrationTests`, `Tenancy/PlatformRoleEndpointsTests`. What each proves: TESTING V709 – V717.

### 2.4 Documents

`TESTING_v176.md` (v174 deleted), `ARCHITECTURE_v154.md` (v152 deleted), `SPEC_v3.md` v3.6 (as-built notes in §7.6, §8.34, §14.3), `TECHNICAL.md` (the setting; what a moderator does, the e-mails, the log), `docs/codebase/moderation.md` §2.191 with its rows in `README.md`, `summary.md`, `layout.md`, `SPRINT_09.md` (the row). `CLAUDE.md` unchanged (only S9-23 changes it in this sprint). No UX copy, Handoff or Figma mapping change.

## 3. Self-review

Checklist of CLAUDE §6.7 and the skill `engineering:code-review`; sorted per CLAUDE §6.8.

| # | Finding | Sorting |
|---|---|---|
| R1 | **Security — who may act.** Both routes are in the group `/moderation` (role `Moderator`; `PlatformAdmin` alone and the entry's author get 403, anonymous 401 — tested per role); antiforgery by the middleware (tested; not on the exemption list); the body refuses unknown members and the statement actions | no finding |
| R2 | **Privacy (PRV-04, MOD-09).** The case names no reporter, moderator, account or profile id; the description is in the case alone; the reason reaches the author and never a reporter; the log line of a decision names action and entry only; a failed send is logged without the recipient. The author's address never passes through a type that holds a profile and an account together. Sentinel test with a captured log at `Trace` | no finding |
| R3 | **Correctness — the transaction.** Transition, log row and closed reports commit together; a refused log row takes the state back (tested with a row the database refuses). The entry's current version is read after the transition, while the row lock keeps every publication out | no finding |
| R4 | **Correctness — one transition, two actions** (F2): fixed in this task before any test ran green; `StartsFrom` is the table of the SPEC and also derives the `actions` of the case, so the two cannot drift | fixed |
| R5 | **Append-only on every path.** The context guard covers the change tracker, the trigger everything else — also a successor's SQL console. `TRUNCATE` is not covered by a row trigger (Respawn needs it); a statement trigger for it would break the test reset | **won't fix** — recorded in the codebase section and `TECHNICAL.md` |
| R6 | **N+1.** An action: the transition, one read of the entry, one of the open reports, one save; then one address lookup per reporter (bounded by the reports of one entry). The case: one read of the Directory with the card, two queries. The queue: one grouped query on the log and one `GetAsync` for all restricted entries | no finding |
| R7 | **Edge — the restricted entries are read unbounded** from the log and cut to 50 in memory, as the open cases are (S9-12 R7) | **won't fix** now: few by nature |
| R8 | **Edge — two log rows of the same instant** have no defined order (`CreatedAt`, then the random id). A real clock does not repeat within one entry's actions, which the row lock makes sequential | **won't fix** |
| R9 | **Edge — an exception other than a failed delivery after the commit** (a product name the composer refuses) answers 500 although the decision is stored | **follow-up**: #621, as S9-12 P4 said |
| R10 | **A11y, UI strings.** No client file changed; the only texts are the e-mails', by key, ⚖️ markers untouched | no finding |
| R11 | **Architecture.** ARC-01 – ARC-04 green; `Directory.Contracts` references no project; `IdentityAccess.Contracts` gained one method and no type; no foreign key to or from the log | no finding |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| Unit (`ProcureAccess.Tests.Unit`) | 1437 passed, 0 failed |
| Architecture (`ProcureAccess.Tests.Architecture`) | 94 passed, 0 failed |
| Integration (`ProcureAccess.Tests.Integration`, PostgreSQL 17) | the whole suite: 2056 passed, 0 failed (10 min 35 s). The schema test of the log in `ModerationMigrationTests` was added afterwards; its class (5) and `ModerationDecisionEndpointTests` (29) were run again and passed |
| OPS-03 (no pending model changes, migrations apply to an empty database) | through the tests, green for `ModerationDbContext` with the declared trigger |
| `node scripts/check-invariants.mjs` (reads `TESTING_v176.md`), `check-figma-links.mjs`, `check-i18n.mjs`, `check-icons.mjs`, `check-base-images.mjs`; `node --test scripts/*.test.mjs` | passed (220 self-tests). `check-api-notices.mjs` **not run** locally (it publishes the API; the shipped packages are unchanged) — CI stage 2 |
| `reuse lint` | `reuse lint-file` (Docker) on the new files: compliant; the full `reuse lint` runs in CI |
| Client (`ng test`, lint) | not run: no client file changed |
| E2E (Playwright, axe) | **not run locally** — no screen changed, another session on the machine; left to CI |
| CI on the pull request | #632, run on **ea0430ef** (all code, tests and documents): stages 1 – 8 and CodeQL green — lint and licences (the full `reuse lint`), build with `check-api-notices`, unit (.NET and Angular), architecture, the whole integration suite, E2E + a11y on all five browser projects, the invariant gate. The commit that records this row changes documents only |
| After the owner's decision on P1 (`versionPublishedAt`) | build 0 warnings, 0 errors; format clean; unit 1437, architecture 94, the moderation integration tests (73) passed; invariant gate passed. The CI run on that commit is the pull request's last one |

## 5. Open points

| # | Point | Where it goes |
|---|---|---|
| P1 | **Decided by the owner on 2026-12-30, after the first report: (a) `versionPublishedAt`.** A report's version had a number but no day, while `moderation.case.reports.version` shows the day and a hidden entry's versions are readable nowhere else. Built in this pull request: `versionPublishedAt` beside `version` in `reports[]` and `log[]` (`ModeratedEntryCase.Versions` with `ModeratedVersion { Number, PublishedAt }`; SPEC v3.6-4). Still open: `moderation.case.reports.version.link` leads to S42 with `?fassung=`, which answers 404 for a hidden entry | S9-15a says what the link does for a restricted case |
| P2 | **Confirmed by the owner on 2026-12-30:** the link of the „reinstated“ e-mail leads to the product page (`/produkte/{id}`); the UX copy names a target only for „restricted“ (S54). SPEC v3.6-5 | – |
| P3 | **`authorNotified` is `true` when no e-mail is due** (`beginReview`, `keep`), and a reporter whose account is gone is skipped without making `reportersNotified` `false` — SPEC says `false` only for „could not be sent“ and „no author“. Recorded in SPEC v3.6-1 | S9-15b reads the two flags for its notice |
| P4 | **Deviation from the plan:** `ModeratedEntry.CurrentVersionPublishedAt` and `EntryTransition.From` are additions to the contract the plan did not list (F2, F7). Both are covered by the architecture test's member list | – |
| P5 | **S9-13b:** the author's withdrawal and the account deletion close open reports as `WithdrawnByAuthor` and send `ModerationReportClosedEmail` (built and unit-tested here, sent by nobody yet); `ReporterUserId` and `ModeratorUserId` in the account deletion and the data export; the kept `Restricted` state of a republication, which makes `restrictedNewVersion` real (F8); the visibility duties; MOD-08 | S9-13b (its row names them) |
| P6 | **S9-16:** `KeepStatement`, `RemoveStatement`, a log row that names a statement, the statement routes of §8.34, `statements` and `statement` in the case | S9-16 |
| P7 | **#621** now also covers `DecisionNotifier` (R9) | #621 |
| P8 | **`CLAUDE.md`**: nothing new beyond S9-12 P1 (rule 7, the Moderation context). One candidate for S9-23: „the moderation log is append-only — never `Update`/`Remove`/`ExecuteUpdate` on `ModerationAction`; a row only through `ModerationDecisions`“ | S9-23 |
| P9 | **`TECH_DEBT`**: the step-7 row loses the decisions and the log; TD-103 gains nothing (the decision has no crash gap between the two contexts; the e-mails after the commit are best effort by specification) | The next TECH_DEBT version (S9-23) |
| P10 | **O-45**: `Moderation:ContactAddress` is empty until the owner and WERTE.IT name the mailbox; an author's e-mail then has an empty place where the marker text says `{{contact}}`. Whether `check-release-config.mjs` requires both addresses is a decision for S9-22 | Owner, before the production release with step 7; S9-22 |
