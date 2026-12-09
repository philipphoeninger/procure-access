# S8-18a — „Meine Beiträge“ on the server: the list of an account's contributions

> **Sprint:** 08 · **Task:** S8-18, part a (of 3 points) · **Issues:** none
> **Requirements / invariants:** R-CTR-05 (server); no invariant changes status — **PRV-04** gains the list and the contract that names the caller's own profiles, **TEN-04** its `no-store`, **PRV-10** the withdrawn report in the list, **TEN-10** stays green and gains the rule that the list follows the profile; A11Y-01 and A11Y-09 come with S53 in part b
> **Status:** done — pull request #551 open (2026-12-09)
> **Scope:** `GET /api/v1/directory/my-contributions` and `ICallerContributorProfiles.OfCallerAsync`. **Not in this part (S8-18b):** S53 at `/beitragen`, `pa-contribution-item`, „Beitragen“ in the main navigation, the S36 texts of a report and of a test result, S50's return to S53, S53 in `reflow.spec.ts`. **No EF migration**; no new package, project or project reference; no UI string; no client change.
> **Owner decisions** (on the plan, 2026-12-09): **D1 (a)** „Beitragen“ is in the main navigation in every header state, also anonymous, as Handoff §3.1 and the Figma header show; an anonymous click opens the sign-in through `authGuard` and returns to S53 (the task text said signed-in users only) · **D2 (a)** a new UX key for the S36 text of a test result, proposed `contribute.mine.withdraw.testResultNote` „Der Eintrag ist danach im Produktverzeichnis nicht mehr sichtbar. Ihr Beitragsprofil bleibt bestehen.“ (`publish.withdraw.body` names the project, which a test result does not have) — the owner confirms the wording with UX copy v59 in part b · **D3 (a)** „Neues Prüfergebnis veröffentlichen“ and `contribute.mine.vendorCta` wait for S55: `pa-contribution-item` gets the button and its `(republish)` output behind an input that is off by default, the page shows neither until S8-19 (the link) and S8-20 (the button) · **D4 (a)** the task is split: part a server, part b client. Accepted with the plan without objection: „Eintrag ansehen“ of a report opens S41 (S42 answers 404 for reports, SPEC §8.16), the link to S50 reuses `publish.step3.createProfile`. **O-S8-10** (no report update, no earlier versions shown) holds: the list shows the version the directory shows and nothing of earlier ones.

## 0. Plan (written before the code)

- **Starting point:** `main` at 9b0bf019 (S8-15b merged). The withdrawal (S8-11) stores `WithdrawnAt` and purges a report; S36 exists (S8-15a). The Directory asks IdentityAccess only whether a profile is the caller's (`IsOfCallerAsync`) and what a set of profiles is called (`IContributorProfiles.GetAsync`) — nothing lists the caller's profiles. S51 (S8-16), Flow E (S8-17) and S55 (S8-19, S8-20) are not merged.
- **Server:** a second method of `ICallerContributorProfiles` for the caller's own profiles; a list endpoint in Directory over the entries under them, every kind and state, with the version the directory shows, the status and the withdrawal date; signed in, no confirmed address, no organisation, `no-store`.
- **Client (part b):** the model, the API call, the route, `pa-contribution-item`, the page, the S36 note, the navigation, S50's return, reflow.
- **Invariants:** none flips; cases for PRV-04, TEN-04, PRV-10, TEN-10; A11Y-01 and A11Y-09 in part b.
- **Migration:** none — the index on `ContributorProfileId` exists (S7-21).
- **Sessions:** two (decision D4 (a)).

**Deviations from the plan.** (1) The item names its profile through the product page's `ContributorResponse` (display name, kind) instead of a type of its own: one type for „who published this“, already pinned by the PRV-04 reflection test. (2) The kind is named `projectEntry` / `testResult` / `experienceReport` — the words of `contribute.mine.item.title` — not by the origin wire names of the product page (`workspacePublication` …), so the client maps one name to one UX text. (3) **Merge of `main` after S8-17a and S8-17b (#552, #553):** both took the numbers this part had used first (SPEC v2.94 and §8.26, ARCHITECTURE v141 and C229, TESTING v152 and V586 – V589, `docs/codebase` §2.162). This part now records SPEC v2.96 with §8.28, ARCHITECTURE v143 with C231 (v141 deleted), TESTING v154 with V602 – V605 (v152 deleted) and §2.164; `MyContributionsResponse` joins the read-contract list after the two vendor-publication answers. No content changed.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | The Directory knows profiles by id only and must never learn an account (PRV-04); the list needs the caller's profiles | `ICallerContributorProfiles.OfCallerAsync(caller)`: the caller's own profiles with name and kind, nothing of anyone else |
| F2 | SPEC R-CTR-05 lists „entries published from projects under the user's profiles“; §8.21 lets an Editor withdraw a project's entry also without its profile | The list follows the profile, not the right to withdraw (SPEC v2.96-2); an Editor's withdrawal of another profile's entry stays on S34 |
| F3 | `EntryState` has five values; UX copy has three statuses (`contribute.mine.state.*`); `EntryVisibility` shows Published, Flagged and UnderReview | Flagged and UnderReview read `published` („Sichtbar“): the author sees what readers see |
| F4 | A purged report has no text (S8-11 P5) | The item holds no content of a version at all, so a purged report needs no special case |
| F5 | „Eintrag ansehen“ → S42 (task), but S42 answers 404 for a report (SPEC §8.16) | The item carries the product id too; part b opens S41 for a report |
| F6 | Handoff §3.1 and the Figma header show „Beitragen“ for anonymous visitors; the task said signed-in users | **Decision D1 (a)** |
| F7 | `publish.withdraw.body` ends „Ihre Angaben im Projekt bleiben erhalten.“ — wrong for a test result | **Decision D2 (a)** |
| F8 | S55 does not exist (S8-19, S8-20); no test result can exist before S8-17 | **Decision D3 (a)** |
| F9 | `DirectoryReadContractTests` scans the directory answers it lists | `MyContributionsResponse` joins `Answers` |

## 2. Changes

**IdentityAccess**
- `Contracts/Contributors/ICallerContributorProfiles.cs`: `OfCallerAsync(ClaimsPrincipal, CancellationToken)` → `IReadOnlyDictionary<Guid, PublicContributor>`; the summary names both questions.
- `Contributors/ContributorProfiles.cs`: the implementation — the caller's `UserContributorLinks` joined with `ContributorProfiles`, empty without a `NameIdentifier`.

**Directory**
- `MyContributions/MyContributionsEndpoint.cs`: `GET /my-contributions` below `/api/v1/directory`, `RequireAuthorization()`, answer `MyContributionsResponse { items }`.
- `MyContributions/MyContributionList.cs`: the read (one query over entry, shown version and product, newest `publishedAt` first, then the id), `KindOf`, `StateOf`, `MyContributionResponse`.
- `DirectoryModule.cs`: registration and mapping.

**Tests**
- `Integration/PublishedDirectory/MyContributionsEndpointTests.cs` (5 cases, V602 – V604).
- `Unit/PublishedDirectory/MyContributionListTests.cs` (9 cases).
- `Architecture/PublishedDirectory/DirectoryReadContractTests.cs`: `MyContributionsResponse` in `Answers`.

**Documents:** SPEC v2.96 (§8.28 new, R-CTR-05, §8.21); ARCHITECTURE v143 (C231, §7.2; v141 deleted); TESTING v154 (V602 – V605, notes on PRV-04, PRV-10, TEN-10; v152 deleted); `docs/codebase/directory-domain.md` §2.164, `README.md` (row, index, summary), `layout.md`. Not changed: `TECHNICAL.md` (nothing for an operator), `CLAUDE.md` (no rule across the codebase), the UX copy, the Handoff and the Figma mapping (part b).

## 3. Self-review (CLAUDE §6.7, §6.8)

| # | Finding | Sorting |
|---|---|---|
| R1 | The list has no paging and no upper bound | **Won't fix:** an account holds few contributions (SPEC §8.28 says so); two queries, the entry query on an index. Follow-up P3 if the pilot shows otherwise |
| R2 | A product merged into another (S8-22) is named with its stored name and id; S41 of that id must fold it | **Follow-up** (P2): S8-22 folds merged products in the directory reads |
| R3 | An entry whose profile was detached by an account deletion leaves the list of that account | **Won't fix:** that is the rule of S8-24 (the account no longer holds the profile) |
| R4 | `restricted` cannot be reached through the endpoint in a test | **Won't fix:** no path sets it before step 7; the unit test covers the status (V605) |

Security: signed in only; the profiles come from the session's user id and no request member names an account or a profile, so another account's item cannot be asked for; the answer holds no id of a profile, no account id and no address (test); no log line added; a read, so no antiforgery. Queries: one for the profiles, one for the entries — no N+1. Accessibility: no screen in this part.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet format ProcureAccess.sln --verify-no-changes` | no changes |
| `dotnet test --solution ProcureAccess.sln` — unit, architecture, integration (whole suite, Testcontainers) | 3 120 passed, 0 failed; after the merge of `main` (S8-17a, S8-17b) 3 248 passed, 0 failed |
| `node scripts/check-invariants.mjs` (TESTING v154) | passed |
| `check-figma-links.mjs`, `check-i18n.mjs`, `check-base-images.mjs` | passed |
| `reuse lint-file` on the new files (Docker image; the full `reuse lint` scans build output in a worktree, CI runs it on a clean checkout) | compliant |
| Client tests, client lint | not run: no client file changed |
| E2E | **left to CI:** another session uses the local E2E stack (owner's instruction); this part adds no E2E test and no screen |

## 5. Open points

| # | Point | For |
|---|---|---|
| P1 | **Part b:** S53 at `/beitragen` (`authGuard`, `pageTitle.contribute`) with `pa-contribution-item` per Handoff §4.10 and the frame `2056:2334` (compared with it before part a: card per item, the status tag top right, text buttons, the withdrawn item with „· zurückgezogen am …“ in its meta line); „Eintrag ansehen“ to S42 for project entries and test results, to S41 for a report; S36 with `contribute.mine.withdraw.reportNote` for a report and the new key of D2 (a) for a test result, focus to the item's status line and `publish.withdraw.done` after a withdrawal; „Beitragen“ after „Produkte“ in every header state (D1 (a)); S50 returns to S53 (S8-12 P6, check the order of the announcements); the link „Neues Beitragsprofil anlegen“ (`publish.step3.createProfile`) to S50; UX copy v59 with the new key; S53 in `reflow.spec.ts` with axe in both appearances; Handoff §5.3 row and Figma mapping | S8-18b |
| P2 | A merged product (S8-22) is named by its stored id and name; S41 and the list should show the target | S8-22 |
| P3 | No paging (R1); look at it with the first real accounts | pilot |
| P4 | „Neues Prüfergebnis veröffentlichen“ (S8-20) and `contribute.mine.vendorCta` (S8-19) are turned on when S55 exists (D3 (a)); the republication needs the entry's profile, which the list does not give — S55 reads it from the entry | S8-19, S8-20 |
| P5 | `contribute.mine.item.version` is shown for test results only (UX copy); an entry of a project can have versions too. A UX question, not decided here | owner, when S53 is seen |
| P6 | J3 ends with the withdrawal under „Meine Beiträge“; it needs S51 (S8-16) and S53 (S8-18b) — whichever merges later adds that part | S8-16 / S8-18b |
