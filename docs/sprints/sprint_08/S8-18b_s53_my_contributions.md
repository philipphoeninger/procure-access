# S8-18b — „Meine Beiträge“ S53 in the client

> **Sprint:** 08 · **Task:** S8-18, part b (of 3 points; part a: `S8-18_s53_my_contributions.md`) · **Issues:** none
> **Requirements / invariants:** R-CTR-05, R-CTR-06, R-SHL-02, R-CTR-01 (S50's return); no invariant changes status — **A11Y-01** and **A11Y-09** gain S53 and S36 opened from it (the part V605 deferred); **TEN-10** stays green through its server cases, the client asks nothing of it
> **Status:** done — pull request #555 open (2026-12-09)
> **Scope:** S53 at `/beitragen` with `pa-contribution-item`, the S36 text per kind, „Beitragen“ in the main navigation, S50's return to S53, S53 in `reflow.spec.ts`, UX copy v60. **Not in this part:** „Neues Prüfergebnis veröffentlichen“ (S8-20) and `contribute.mine.vendorCta` (S8-19), owner decision S8-18 D3 (a); the end of journey J3 (P3). No server change, no EF migration, no new package.
> **Owner decisions** (on the plan, 2026-12-09): from part a **D1 (a)** „Beitragen“ in every header state, **D2 (a)** a new S36 text for a test result, **D3 (a)** republish and the vendor link wait for S55. In this part: **1 (a)** the wording of `contribute.mine.withdraw.testResultNote` as proposed — „Der Eintrag ist danach im Produktverzeichnis nicht mehr sichtbar. Ihr Beitragsprofil bleibt bestehen.“ · **2 (a)** three new keys for the kind words of the item title, `contribute.mine.kind.experienceReport` / `.testResult` / `.projectEntry`, with the wording the UX copy already gave in a note · **3 (a)** a restricted item offers neither „Eintrag ansehen“ nor „Veröffentlichung zurückziehen“, as Handoff §4.10 says (nothing sets the state before step 7) · **4 (a)** E2E is left to CI.

## 0. Plan (written before the code)

- **Starting point:** `main` at 799e8d7d with S8-18a (#551): `GET /api/v1/directory/my-contributions` and the shared S36 (S8-15a). The header has no „Beitragen“; S50 returns to S40 without a return address. PR #554 (S8-16a, S51) is open and also writes UX copy v59 (U228 – U233) and touches `de.json`, `app.routes.ts`, `directory-api.service.ts`, `check-i18n.mjs` and `reflow.spec.ts`: whichever merges later renumbers its UX copy version (this part uses U234 – U236 to avoid a clash of the rows).
- **Client:** model and API call; `pa-contribution-item`; page S53 with resolver; S36 with an optional text key; „Beitragen“ after „Produkte“; S50 returns to S53; UX copy v59, `check-i18n` areas, `de.json`.
- **Tests:** Vitest for the item, the page, S36, the navigation, S50, the API call; `reflow.spec.ts` with axe in both appearances; TESTING v155.
- **Migration:** none. **Sessions:** one.

**Deviations from the plan.** (1) The link „Neues Beitragsprofil anlegen“ stands **below** the list, not after the intro: the frame `2056:2334` goes from the intro straight to H2 and the list, and the vendor link takes the place below the list with S8-19. (2) S53 passes no return address to S50: S50's default became S53, which is the same target with less state. (3) The planned `INV:TEN-10` tag on the page's withdrawal test was dropped: TEN-10 is the server's rule of who may withdraw, which a client test does not check. (4) **Merge of `main` after S8-16a (#554)**, which took UX copy v59, TESTING v155 (V606 – V610), SPEC v2.97, Handoff 1.61, Figma mapping 1.43 and `docs/codebase` §2.165: this part now records UX copy v60 (v58 deleted; rows U234 – U236 unchanged), TESTING v156 with V611 – V613 (v154 deleted), SPEC v2.98, Handoff 1.62, Figma mapping 1.44 and §2.166; `directory-api.service.ts` and the AREAS of `check-i18n.mjs` keep both parts. No content changed. (5) **CI's first run** failed in E2E, the same two tests in every browser: the S53 reflow test looked for „Beitragen“ in the navigation at 320 px, where it sits in the closed compact menu (the assertion is dropped; the unit tests cover the item), and `workspace/projects.spec.ts` listed the header's links without „Beitragen“ (added).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | UX copy §5.12 names the kind words of `contribute.mine.item.title` only in a note, without keys | **Decision 2 (a):** three keys in v60 (U235) |
| F2 | `publish.withdraw.body` names „Ihre Angaben im Projekt“, wrong for a test result; a report has `contribute.mine.withdraw.reportNote` | **Decision 1 (a):** `contribute.mine.withdraw.testResultNote` (U234); S36 takes an optional `bodyKey`, S34 keeps its text |
| F3 | Handoff §4.10: view and withdraw „only while visible“; a restricted entry would offer neither | **Decision 3 (a):** as written |
| F4 | `contribute.mine.item.version` „nur Prüfergebnisse mit mehr als einer Fassung“ — answers part a's P5 | „Version n“ only for a test result with `versionNumber > 1` |
| F5 | `contribute.mine.view` wants the product name visually hidden in the link; a product can have several contributions of the account | The hidden text is the whole item title („{{product}} – {{kind}}“), so every link of the list has its own name; the buttons are described by the title |
| F6 | `app.routes.ts` imports only import-free model files | `models/my-contributions.ts` writes the profile-kind union out, as `contributor-profile.ts` does |
| F7 | The frame shows no link to S50 | Below the list (deviation 1) |

## 2. Changes

**Client**
- `features/directory/models/my-contributions.ts` (new): `MY_CONTRIBUTIONS_PATH`, `MyContribution`, `MyContributions`.
- `features/directory/services/api/directory-api.service.ts`: `myContributions()`.
- `features/directory/components/contribution-item/` (new): `pa-contribution-item` — `@figma 2056-593`.
- `features/directory/pages/my-contributions/` (new): `MyContributions` — `@figma 2056-2334` —, `my-contributions.routing.ts` (resolver), `my-contributions-load.ts`.
- `features/directory/dialogs/withdraw-dialog/`: optional `bodyKey`.
- `app.routes.ts`: `/beitragen` with `authGuard` and `serverTimeZoneGuard`, lazy.
- `layout/main-nav/`: „Beitragen“ after „Produkte“ in every state; `testing/shell-test-doubles.ts` knows the two paths.
- `features/identity/pages/contributor-profile/contributor-profile-page.ts`: default return S53.
- `public/i18n/de.json` (via `check-i18n.mjs --write`); `scripts/check-i18n.mjs`: areas `contribute.title`, `contribute.intro`, `contribute.mine`.

**Tests**
- `contribution-item.spec.ts` (8), `my-contributions.spec.ts` (10), cases in `withdraw-dialog.spec.ts`, `main-nav.spec.ts`, `contributor-profile-page.spec.ts`, `directory-api.service.spec.ts`.
- `e2e/shell/reflow.spec.ts`: S53 with three kinds, a withdrawn item and long names, and S36 from S53 with the report note, at 320 px with axe in both appearances (routed list; nothing withdrawn).

**Documents:** UX copy v60 (U234 – U236; v58 deleted); SPEC v2.98 (v2.98-1 – 5, notes on R-CTR-05 and R-SHL-02); TESTING v156 (V611 – V613; v154 deleted); Handoff 1.62 (§4.10 as built, §5.3 row „S53 as built“); Figma mapping 1.44 (`pa-contribution-item` and S53 built); `docs/codebase/directory-client.md` §2.166, `README.md` (row, index, summary), `layout.md`. Not changed: ARCHITECTURE (no module, contract or flow changes; C231 covers the endpoint), TECHNICAL.md (nothing for an operator), CLAUDE.md (no rule across the codebase).

**Figma.** Before building, the frames `2056:2334` (S53) and `2056:593` (item) were seen again through the Figma connection. The result was compared **by structure** — card per item, title and status tag in one row (the tag wraps below the title when narrow; DOM order = visual order), meta line with „(Anbieter)“, „· Version 2“ and „· zurückgezogen am …“, text buttons in the frame's order, withdrawn item without buttons, „Beitragen“ current after „Produkte“ in the state SignedInNoOrg. **No browser screenshot:** a private preview needs the database, API and client, and the local stack was left to another session (decision 4 (a)); CI's reflow run renders the page at 320 px in both appearances.

## 3. Self-review (CLAUDE §6.7, §6.8)

| # | Finding | Sorting |
|---|---|---|
| R1 | The action row had a negative start margin that made the text buttons line up with the title; the frame shows them indented by their padding | **Fixed** before the review |
| R2 | If the second read after a withdrawal fails, the item shows „Zurückgezogen“ without its day | **Won't fix:** the withdrawal succeeded; the day appears when the page is opened again (tested) |
| R3 | A restricted item cannot be withdrawn from S53 | **Won't fix** by decision 3 (a); revisit with moderation in step 7 (P4) |

| R4 | *Independent review:* the prefix route `/beitragen` stood before `/beitragen/profil`, so every visit of S50 loaded the S53 chunk first (and a failed chunk after a deployment would have sent S50 through the reload handler) | **Fixed:** S50's route comes first |
| R5 | *Independent review:* `myContributionsResolver` (loading count, title per view) has no test of its own; `loadMyContributions` is tested | **Won't fix:** the same as the resolvers of S41 and S42; E2E opens the page through it |

The independent review found no correctness, security or accessibility defect and recommended merging.

Security: no new endpoint, no request member names an account or a profile; the page shows only what §8.28 answers (no id of a profile or an account). Accessibility: status as text, every link and button of the list named or described by its item, the focus to the status line and the announcement after a withdrawal, 48 px targets, reflow at 320 px (E2E in CI).

## 4. Checks

| Check | Result |
|---|---|
| `npx ng test` (Vitest, whole client) | 139 files, 1 512 tests passed |
| `npm run lint` (client) | all files pass |
| `npm run build:release` | complete |
| `e2e`: `npm run typecheck`, `npm run lint` | passed |
| `node scripts/check-invariants.mjs` (TESTING v156) | passed |
| `check-figma-links.mjs` | 24 checked, 2 not built yet, 0 pending (S53 and `pa-contribution-item` now checked) |
| `check-i18n.mjs` | passed (UX copy v60) |
| Script self-tests (`check-i18n`, `check-figma-links`, `check-invariants`) | passed |
| `reuse lint-file` on the new files (Docker image; the full `reuse lint` scans build output in a worktree) | compliant |
| Backend build and tests | not run: no server file changed |
| E2E (`reflow.spec.ts`) | **left to CI** (owner decision 4 (a)): the local E2E stack belongs to another session |

## 5. Open points

| # | Point | For |
|---|---|---|
| P1 | „Neues Prüfergebnis veröffentlichen“: turn on `showRepublish` and handle `(republish)` → S55 in republish mode | S8-20 |
| P2 | `contribute.mine.vendorCta` below the list, above or beside the S50 link (S55 link) | S8-19 |
| P3 | J3 ends with the withdrawal under „Meine Beiträge“: it needs S51 (S8-16a, #554) — whichever of S8-16b and this part merges later adds it | S8-16b |
| P4 | A restricted item offers no withdrawal (decision 3 (a)); look at it again when moderation sets the state | step 7 |
| P5 | ~~PR #554 also writes UX copy v59~~ — done: #554 merged first, this part moved to v60 (deviation 4) | — |
| P6 | A merged product (S8-22) is linked by its stored id; S41 should fold it (part a's P2) | S8-22 |
