# S8-14b — S35 „Eintrag veröffentlichen“

> **Sprint:** 08 · **Task:** S8-14, part b (of 4 points) · **Issues:** none
> **Requirements / invariants:** R-PUB-01 – R-PUB-06 (UI); A11Y-01, A11Y-09 — no invariant changes status; A11Y-01, A11Y-09, PUB-06, PUB-07, PUB-09, PUB-15, PRV-02, SIG-10, SEC-10 and API-02 gain client cases
> **Status:** done — pull request #545 open (2026-12-08)
> **Scope:** the screen S35 at `/projekte/:id/produkte/:pid/veroeffentlichen` with its blocked states, the four steps and the success page; the entry point on S34; the focus on the test status of S34a; `publish.backToPublish` on S34b; S35 in `reflow.spec.ts`. **Client only:** no server change, no EF migration, no new package. **Not in part b:** the publication card of S34, the update mode with the fixed profile, S36 and J2 complete — S8-15.
> **Owner decisions (2026-12-08, on the plan of S8-14, protocol S8-14a):** **3** the seven UX copy keys as proposed (UX copy v57 U215 – U220) · **4** both blocked notices one under the other, the test status first. No new decision in part b.

## 0. Plan (agreed with S8-14a)

- **Starting point:** `main` at aea8fcba (S8-14a, S8-11, S8-05 merged). The publication endpoint (S8-10a), the published state on the candidate (S8-10b), the profile chooser (S8-12) and the identity matches (S8-14a) exist; the client's candidate had no `publication`, S34 no publish button.
- **Build:** as planned in S8-14a (protocol S8-14a §0, P1): the button on S34, the route in `features/workspace/pages/publish/`, the blocked states, the four steps in the card pattern of step 2, the form in memory for the way to S34b and back, one `clientRequestId` per form, the error mapping per problem type, the success page in place; Vitest, `reflow.spec.ts`, the documents.
- **Invariants:** none flips; the screen joins A11Y-01 and A11Y-09.
- **Migration:** none. **Sessions:** one.

**Deviations from the plan.** (1) The focus on S34a after „Zum Prüfnachweis“ needed a small addition to `PageTitleStrategy` (`focusOnOpen`): the route change focuses the H1 after the page is created, so the page cannot move the focus itself. (2) The S34 button is a link (`<a matButton>`), as every navigation of these screens; the frame draws a button. (3) The line of the error summary in step 4 is labelled with the step name („Bestätigen: Bitte bestätigen Sie …“), because the checkbox label is a whole sentence („…zutreffen.: Bitte …“). (4) The plan's „UX copy v56“ is v57: S8-05 took v56 first. (5) `PROBLEM_TYPE_KEYS` gains the three publication types (CLAUDE §3 „Errors“), which S8-10a left out.

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | `Candidate` of the client had no `publication`, though the server sends it since S8-10b (SPEC §8.20) | Model added; S35 skips step 1 for a candidate with an entry |
| F2 | The candidate answer names no linked product apart from `publication`. After a withdrawal the candidate stays linked (`CandidateProduct.SoftwareProductId`), but the client cannot see it; the server then ignores `productIdentity` (SPEC §8.19) | Step 1 shows again after a withdrawal; harmless, the choice is ignored. P2 |
| F3 | `pageTitle.publish.step` names „von 4“ | Step 1 is never removed: when skipped it shows as done and the stepper opens at step 2, so the numbers stay true |
| F4 | `pa-stepper` focuses the first H2/H3 of a step and announces `stepLabelKey` | Each step card starts with the step name as H2; `criteria.select.stepLabel` for the narrow line (S8-14a default) |
| F5 | S32 opens the list dialog after reading the organisation's lists | S35 does the same for „Kriterienliste zuordnen“ (about 15 lines alike; P4) |
| F6 | The texts of `publish.step2.shownList` / `.hiddenList` are one line with „ · “ („als echte Liste“) | Split into list items in the template |
| F7 | `check-i18n.mjs` carried only `publish.step3` | The area is now `publish` (its texts of S36 come along, unused until S8-15) |
| F8 | CLAUDE.md is at 39 938 of its 40 000 characters | `focusOnOpen` is described in `docs/codebase/` §2.156, not in CLAUDE §3 (P5) |

## 2. Changes

**Client**
- `models/candidates.ts`: `CandidatePublication`, `Candidate.publication`, `PublicationRequest`, `PublicationResult`, `publishPath()`, the navigation states `focusTestStatus` and `resumePublish`. `directory/models/directory.ts`: `ProductIdentityMatch`, `IDENTITY_MATCH_NAME_MIN_LENGTH`.
- `CandidatesApiService.publish()` with `PUBLISH_PROBLEMS`; `DirectoryApiService.identityMatches()`; `PROBLEM_TYPE_KEYS` + `test-status-unknown`, `no-criteria-list`, `profile-mismatch`.
- `services/publish-draft.service.ts`: the form in memory (R-SET-02).
- `pages/publish/` (`PublishPage`, `publish-load.ts`); the route and `publishResolver` in `candidate-detail.routing.ts`.
- S34 (`candidate-detail`): the title row with the publish link and its hint. S34a: `focusOnOpen` with `focusTestStatus`. S34b: `publish.backToPublish`.
- `PageTitleStrategy.focusOnOpen()`.

**Answers of S35 to the server**

| Answer of `POST …/publication` | S35 shows |
|---|---|
| 200 | the success page in place, `pageTitle.publish.success`, focus on the H1 |
| 400 `validation` at `productIdentity` | step 1, the message under the group, focus on the chosen option |
| 400 `validation` at `contributorProfileId` | step 3, the message at the chooser |
| 400 `validation` elsewhere | the error notice of step 4 with the messages |
| 409 `profile-mismatch` | step 3, `publish.error.profileMismatch` focused |
| 422 `test-status-unknown`, `no-criteria-list` | reads project and candidate again: the blocked page, title and focus as a new page |
| 403 `email-unconfirmed` | the notice of S20 in step 4, focused |
| 400 `antiforgery` | `errors.antiforgery` in the error notice |
| 409 `conflict` | `publish.error.busy` in the error notice; the next send keeps the request id |
| 409 `request-conflict` | `errors.server.body` in the error notice; the next send has a new request id |
| 409 `project-archived`, 429, 5xx | the error interceptor's texts |

**Tests:** `publish.spec.ts` (28), `publish-draft.service.spec.ts` (3), cases in `candidate-detail.spec.ts` (5), `candidate-evidence.spec.ts` (2), `candidate-assessment.spec.ts` (1), `page-title.strategy.spec.ts` (2), `directory-api.service.spec.ts` (2); `e2e/shell/reflow.spec.ts` „S35 blocked, and its steps 1, 2 and 4 with the error summary …“.

**Documents:** UX copy v57 (U215 – U221; v55 deleted), `TESTING_v147.md` (V551 – V557; v145 deleted), `SPEC_v2.md` v2.90, Handoff 1.59 (row „S35 as built“; S34 and S34a as built), Figma mapping (S35 built), `docs/codebase/` (§2.156 in `workspace-candidates.md`, `README.md`, `layout.md`), `scripts/check-i18n.mjs` (area `publish`). ARCHITECTURE unchanged (no architectural change; its header still names TESTING v146). `TECHNICAL.md` unchanged: nothing an operator must know.

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security | No credential or token in the client; the request id is a random UUID per form; the server decides who may publish (the page's `forbidden` state only spares a Reader the form) |
| Privacy | The draft lives in memory only (R-SET-02); step 2 says what is published; nothing new is sent beyond SPEC §8.19 |
| No verdict (SIG) | The matches show name, vendor and website only |
| Accessibility | Step headings focused on a step change; errors under the groups with `aria-describedby` and the focus on the first option; the error summary in step 4; notices of a refusal focused; the success page as a new page; the accessible name of a match keeps a space between its lines (`&ngsp;`); axe in every spec state and in both appearances in the reflow test |
| Edge cases | Both blocked; no matches; a name shorter than 3; a candidate with an entry; the way back from S34b and a new visit; a send repeated after each refusal; the page left while a request runs |
| Figma | Compared before and after building: blocked (`2023:633`) and step 2 (`2053:2438`) at 1440 px, step 2 at 360 px, S34 (`2097:2627`); screenshots from `ng serve` with the API routed in the browser. Same order, boxes, notices and actions; the buttons are Material's 40 px height as everywhere in the app |

**Sorting of the review findings** (`/engineering:code-review` and an independent reviewer on the diff):

| # | Finding | Sorting |
|---|---|---|
| R1 | After the page was read again (a blocked answer, then „Kriterienliste zuordnen“) the new stepper opened at the form's step while `currentStep` kept the old one, so title and kept form named another step | **Fixed:** the stepper shown again opens at its first open step (step 2 may show other content now) and `currentStep` follows; spec „a stepper shown again after the blocked page …“ |
| R2 | Ticking the box in step 4 left the error summary and „Fehler:“ in the title until the next send | **Fixed:** ticking clears both; spec „ticking the box clears …“ |
| R3 | A failed read of the matches leaves only „new product“ in step 1, which could create a duplicate product | **Won't fix:** as planned — the error interceptor shows the failure (a 429 `errors.rateLimit`), and a duplicate can be merged in the directory (`MergedIntoId`, PUB-07). P7 |
| R4 | Step 1 shows for a candidate linked by a withdrawn entry | Known: F2, P2 |
| R5 | The step 4 summary line read „…zutreffen.: Bitte …“ (seen on the screenshot) | **Fixed:** labelled with the step name; deviation (3) |

## 4. Checks

| Check | Result |
|---|---|
| `npx ng test` | 1460 passed, 0 failed (136 files) |
| `npm run lint` (client) | clean |
| `npm run build:release` | complete, no warning |
| `e2e`: `npm run typecheck`, `npm run lint` | clean |
| E2E | **left to CI**: another session used the local E2E stack (owner's instruction); the new reflow test runs there first |
| .NET | no change; not run |
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs` | 22 checked, 4 not built yet, 0 pending (S35 now checked) |
| `node scripts/check-i18n.mjs` | 0 errors; self-test 16 passed |
| `node scripts/check-icons.mjs` | 0 errors |
| `reuse lint-file` on the new files (container; full `reuse lint` in CI) | compliant |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | **S8-15:** the publication card of S34 (`candidate.published.*`), the update mode — the profile of the first publication fixed, no chooser (R-PUB-05 „on update the profile is fixed“, PUB-15) —, S36 and J2 complete. Until then S35 for a candidate with an entry offers the chooser, and another profile answers `profile-mismatch` | S8-15 |
| P2 | After a withdrawal the candidate stays linked to its product, which the client cannot see (F2): step 1 shows and its choice is ignored by the server | **Owner decision for S8-15:** (a) the candidate answer gains `linkedProductId` and S35 skips step 1 for it (recommended); (b) leave it |
| P3 | E2E of S35 runs first in CI (reflow test) | Check the CI run of this pull request |
| P4 | „Kriterienliste zuordnen“ repeats S32's reading of the lists before the dialog | A shared helper when a third screen needs it |
| P5 | CLAUDE §3 „Client routing“ does not name `focusOnOpen` (the file is at its size limit) | Next CLAUDE.md revision |
| P6 | ARCHITECTURE v138's header names TESTING v146 | The next ARCHITECTURE version |
| P7 | Step 1 without matches after a failed read (R3) | Follow-up if the owner wants it: a note in step 1 and „Erneut versuchen“ — needs a UX text |
