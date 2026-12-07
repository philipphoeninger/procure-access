# S8-12 — Contributor profiles: server and S50

> **Sprint:** 08 · **Task:** S8-12 (3 points) · **Issues:** none
> **Requirements / invariants:** R-CTR-01 (with the profile choice of R-PUB-05, R-CTR-02, R-VEN-01); **PUB-04** `active` for what exists, **PRV-04** identity part; SEC-10 (profile creation), A11Y-01, A11Y-08, A11Y-09 (S50)
> **Status:** done — pull request #525 open (2026-12-07)
> **Scope:** exactly the row of S8-12: the endpoints of the signed-in user's contributor profiles in IdentityAccess, the normal form of the display name, S50 as a page and as a dialog, the shared profile chooser, S50 in `reflow.spec.ts`. **No EF migration**, no new package, project or project reference.
> **Owner decisions (2026-12-07, on the plan):** 1 — start although S8-01 was open (it was merged before the work began) · **2 (a)** a taken display name answers 409 with the new problem type `display-name-taken` and the new text `contribute.profile.name.taken` · **3** new page title `pageTitle.contribute.profile` · **4 (a)** after S50 the page the caller named, else S40, with the new announcement `contribute.profile.created` · **5 (a)** runs of white space inside a name count as one space · **6 (a)** no character counter (no text exists) · **7 (a)** the profile chooser is a radio group

## 0. Plan (written before the code)

- **Starting point:** `main` at 4cd3e62 (S8-01 merged). Tables, unique index and seeder of S4-25 and S7-24 exist; no endpoint, no client code.
- **Server:** `GET` and `POST /api/v1/contributor-profiles` in IdentityAccess; normal form (trim, NFC) in one place; a taken name by lookup and by the unique index.
- **Client:** S50 after the pattern of S20, its form shared by a page and a dialog; one profile chooser for S35, S51 and S55.
- **Invariants:** PUB-04 `active` for the profile endpoints (Flow D and E parts deferred), PRV-04 identity part with a new endpoint scan, SEC-10 for profile creation, A11Y-01/-08/-09 for S50.
- **Migration:** none expected — the collation already compares composition; to be proven by a test.
- **E2E:** written, first run in CI (another session holds the local stack).
- **One session:** yes.

**Deviation from the plan:** while this task ran, S8-02 and S8-07 were merged and took TESTING v137, ARCHITECTURE v130, SPEC v2.83 and the sections 2.145 and 2.146. `main` was merged into the branch and this task's documents were renumbered: TESTING v138 (V508 – V513), ARCHITECTURE v131 (C219), SPEC v2.84 (§8.18), §2.147. The first commit of the branch still names the old numbers.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | `ContributorProfile`, `UserContributorLink` and the unique index on the display name with the non-deterministic ICU collation `identity_case_insensitive` exist since S4-25; four profiles without a user are seeded in development and E2E (S7-24) | Only endpoints, the normal form and the client were missing |
| F2 | ARCHITECTURE §7.2 and SPEC §8 named no profile endpoint | The contract is this task's: SPEC §8.18, ARCHITECTURE C219 |
| F3 | No PRV-04 endpoint scan existed (the prompt says „extend“): PRV-04 was a type and source scan of the directory answers | The scan is new, in the pattern of `CacheHeaderTests` |
| F4 | UX copy: no text for a taken name, no page title of S50, no text after creation, no counter text; the texts of the profile choice differ per screen (`legend` in S35, „Label“ in S51 and S55) | Stopped with proposals; decisions 2 – 7 |
| F5 | The row says „after trim“, its done criterion „differing only in … spaces“ | Decision 5 (a): runs of white space count as one |
| F6 | SPEC §7.3 names no rate limit for profile creation | None built; P1 |
| F7 | PUB-04 speaks of Flow D, Flow E, `CanContribute` and `CanPublishAsVendor`, none of which exist | `active` for the profile endpoints; the flows add their own tagged tests (S8-13, S8-17) |

## 2. Changes

**Server (IdentityAccess).**
- `Contributors/ContributorProfileEndpoints.cs`: `GET /api/v1/contributor-profiles` (the user's own profiles, oldest first: `id`, `displayName`, `kind`, `createdAt`) and `POST` (`ConfirmedEmail`, antiforgery; 400 `validation`, 409 `display-name-taken`). No update, no delete: name and kind are fixed.
- `Contributors/ContributorProfileService.cs`: list and create; reads no membership, writes no log line. A taken name is found by a lookup through the column's collation and, for two requests at once, by the unique index.
- `Domain/ContributorProfile.cs`: `NormalizeDisplayName` (trim, runs of white space as one space, NFC); `Create` stores the normal form, counts the 60 characters on it and refuses control characters.
- `Accounts/TestContributorProfileSeeder.cs`: looks its profiles up by the normal form through the collation (was `ToLower()`).
- `Platform.Contracts/Errors/ProblemTypes.cs`: `DisplayNameTaken`.
- **No migration:** the index, the collation and the stored names stay. `Create_StoredNameInAnotherComposition_StillCollides` inserts a decomposed, not normalised row by SQL and shows that the composed name in another case is refused.

**Client (`features/identity`).**
- `models/contributor-profile.ts`, `services/api/contributor-profile-api.service.ts`.
- `components/profile-form/` — the form of S50; `pages/contributor-profile/` — S50 at `/beitragen/profil` (lazy, `authGuard`); `dialogs/create-profile-dialog/` — S50 as a dialog.
- `components/profile-chooser/` — `pa-profile-chooser`, the profile choice S35, S51 and S55 will use: radio group „name · kind“ under the host's legend, optional kind filter, the host's error, „Neues Beitragsprofil anlegen“ opens the dialog and chooses the new profile.
- `app.routes.ts` (the route), `core/errors/problem-details.ts` (`PROBLEM_TYPE_KEYS`), `public/i18n/de.json` (through `check-i18n.mjs --write`), `scripts/check-i18n.mjs` (areas `contribute.profile`, `publish.step3`).

**Tests.** `ContributorProfileEndpointsTests` (32 cases; INV:PUB-04, INV:PRV-04 ×2, INV:SEC-10), `ContributorProfileTests` (normal form, length, control characters), `profile-form.spec.ts`, `contributor-profile-page.spec.ts`, `profile-chooser.spec.ts`, `contributor-profile.spec.ts`; `e2e/shell/reflow.spec.ts` gains S50.

**Documents.** `TESTING_v138` (V508 – V513; v136 deleted), `ARCHITECTURE_v131` (C219; v129 deleted), `SPEC_v2` v2.84 (§8.18 new, §8.6, §7.2, R-CTR-01), `ux_copy_procureaccess_v55` (U208 – U212, three new keys; v53 deleted), Handoff 1.56 (§5.3 „S50 and the profile choice as built“), `docs/codebase/accounts.md` §2.147 with `README.md`, `layout.md` and `commands.md`. `CLAUDE.md`, `TECHNICAL.md` and the Figma mapping are unchanged: no rule that applies across the codebase, nothing for an operator, no frame. The register item „Display names are not normalised“ (TECH_DEBT_v7 §5) is closed by this pull request; the register records it at the end of the sprint.

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security: sign-in, gate, antiforgery | Group `RequireAuthorization`; POST with `ConfirmedEmail` (INV:SEC-10 test); the antiforgery scan of `AntiforgeryValidationTests` covers the new POST; `no-store` on the GET by `CacheHeaderTests` |
| Privacy (PRV-04) | The answers hold `id`, `displayName`, `kind`, `createdAt` only; the 409 is the same for the user's own name and anyone else's; no log line. The profile id leaves the module for the first time, to its own user only (C219) |
| Correctness: uniqueness | Lookup plus unique index; the race test answers 201 and 409 and stores one profile |
| Correctness: found in review, **fixed** | (a) A display name with U+0000 reached the insert, which PostgreSQL refuses: a 500. Control characters now answer 400 at `displayName` (tests in both levels). (b) After a successful creation the button became available again while the page navigated; a second click asked for the name that now existed and showed „gibt es schon“. The form stays busy after success (test) |
| N+1 queries | One query for the list, one lookup and one insert for a creation |
| Edge cases | Empty and white-space-only names, 60 and 61 characters on the normal form, no-break and em spaces, composed and decomposed letters, a zero-width space („Anna“ and „Anna“ + U+200B collide through the collation), the unconfirmed and the anonymous user, several profiles |
| Accessibility | Error summary with the focus and links to the name field and the first radio button; the kind group and the chooser described by their error (`aria-describedby`); the hint linked by Material; no preselection; `aria-disabled` while busy; axe in every component test; S50 seen in a browser at 320 px, 360 px dark and 1280 px (private preview on separate ports) without horizontal scrolling |
| Independent review (subagent, on the diff) and `/engineering:code-review` | **No correctness or security bug.** Sorting below |

**Sorting of the review findings.**

| Finding | Sorting |
|---|---|
| A second click after success shows a wrong error | **Fix** (done, see above) |
| U+0000 in a name answers 500 | **Fix** (done) |
| The PRV-04 scan sees only declared answer types, matches by name (`…UserId`, `…UserName`, `…Email`; `Contributor`) and looks at one endpoint at a time | **Won't fix here:** it is a net below the reviews, and TESTING V509 and §2.147 name its limits and the rule that follows (declare the answer type). A stricter scan (fail for an endpoint without type metadata) needs an allow-list of the existing endpoints — **follow-up**, P5 |
| The client's white-space rule (`\s`) and the server's (`char.IsWhiteSpace`) differ for a few rare characters | **Won't fix:** the server is authoritative; the worst case is its 400 at the field |
| Look-alike names (Cyrillic „а“, format characters the collation does not ignore) stay different names | **Follow-up**, P3: an owner decision, SPEC asks for case, spaces and composition |
| A confirmed user can probe whether a display name exists | **Won't fix:** it follows from the uniqueness the requirement asks for; display names are public once used |

No further round is needed: what is left is opinion or „what if later“.

## 4. Checks

| Check | Result |
|---|---|
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| `dotnet test --solution ProcureAccess.sln` (unit, architecture, integration with Testcontainers) | 2794 passed, 0 failed, 0 skipped (after the review fixes and the merge of `main`) |
| Client: `npm run lint`, `npx ng test`, `npm run build:release` | lint clean; 134 files, 1401 tests passed; build complete (after the merge of `main`) |
| `e2e/`: `npm run typecheck`, `npm run lint` | clean |
| **E2E (Playwright, axe)** | **Not run locally:** another session held the local E2E stack (owner instruction). The new test of `reflow.spec.ts` runs first in CI. In its place S50 was opened on a private preview (database 5434, API 5010, client 4310; stopped afterwards): no horizontal scrolling at 320 px in the initial, error, taken-name and unconfirmed states; title „Fehler: Beitragsprofil anlegen – ProcureAccess“ with errors; creation stores „Zoé Lupe“ from „  Zoe + U+0301   Lupe “, opens S40 with the focus on its H1 and announces the creation |
| `node scripts/check-invariants.mjs` | passed (PUB-04 has its tagged test) |
| `node scripts/check-figma-links.mjs` | 21 checked, 5 not built yet, 0 pending (S50 has no frame) |
| `node scripts/check-i18n.mjs` | 0 errors |
| `node scripts/check-icons.mjs`, `check-base-images.mjs`, `check-api-notices.mjs` | green |
| `node --test scripts/*.test.mjs` | 220 passed |
| `reuse lint-file` on the 22 new files (container; a worktree cannot run the full `reuse lint`, CI does) | compliant |
| OPS-03 | no migration; the model is unchanged |
| Figma | no frame for S50 (Handoff §5.3); the S51 frame was not opened — the chooser has no screen yet (P4) |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | **No limit on profile creation.** SPEC §7.3 names no rate limit and R-CTR-01 no maximum per user, so one confirmed account can reserve any number of display names | Owner decision before the pilot opens Flow D: a per-user rate limit like organisation creation (5 per day 🔧) or a maximum number of profiles per user. Proposed issue |
| P2 | **Counter hint „from 50“** (SPEC §7.2) is not built: no text exists | A key when the first counter is wanted (TD-79); the field already says the count when the name is too long |
| P3 | **Look-alike names.** Case, spaces, composition and ignorable characters collide; homoglyphs of other scripts and visible look-alikes („l“ / „I“) do not. A profile could imitate a known Prüfstelle | Owner decision with the legal review of vendor authenticity (ARCHITECTURE §16.2.7): a confusables check on creation, or moderation only. Proposed issue |
| P4 | **The chooser and the dialog have no screen yet.** They are covered by component tests with axe, not by E2E, and were not seen in a browser | S8-14 (S35) adds the reflow and axe run and compares with Figma; S8-16 looks at the S51 frame — if it shows a select, decision 7 (a) deviates from it |
| P5 | **The PRV-04 scan** reads declared answer types and matches by name | With S8-26 (contracts): fail for a `/api/v1` endpoint without answer metadata, behind an allow-list |
| P6 | **After S50 the page opens S40** unless its caller named a page; the announcement „… wurde angelegt.“ is followed at once by S40's own announcements | S8-18 makes S53 the target (one line in `ContributorProfilePage`) and should check the order of the announcements there |
| P7 | **„Bitte geben Sie Anzeigename an.“** — `errors.field.required` with the label, as on S20; the UX copy asks for the accusative („einen Anzeigenamen“) | A field-specific key in one of the next UX copy rounds, for S20 and S50 together |
| P8 | **Ownership of a profile id** (`CanContribute`, `CanPublishAsVendor`) is not in `IdentityAccess.Contracts` yet | S8-10, S8-13 and S8-17 add it in a form that returns no user; each adds its PUB-04 test |
| P9 | **A NUL character in other text fields** (organisation name, project name …) probably answers 500 as it did here before the fix; not checked | Proposed issue: one check in Platform for every text input |
| P10 | The chooser keeps a chosen id when its `kinds` input changes to exclude that profile | No host changes `kinds` at run time; the server checks the kind in Flow E |
