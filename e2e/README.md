# ProcureAccess — E2E and accessibility tests

Playwright tests with axe-core against the docker-compose E2E stack (`TESTING_v*.md` §3.3, §5.4, §7.1).

## Run

```bash
nvm use                                   # Node from .nvmrc
npm install
npx playwright install chromium firefox webkit   # once per Playwright version
npm run stack:up                          # needs ../.env like the dev stack; stop the dev stack first (same ports 4200/5000)
npx playwright test                       # all browser projects; e.g. --project=chromium
npm run report                            # HTML report of the last run (traces of failed tests)
npm run typecheck && npm run lint         # TypeScript check and ESLint (e2e/ and ../scripts/*.mjs), as in CI stage 1
npm run stack:down
```

`npm run stack:up` starts `docker-compose.yml` plus `docker-compose.e2e.yml`: a fresh in-memory database on every start, a stack-local network, SMTP credentials cleared, and `--wait` until the client answers and the API's `/health/ready` is 200 (the API reaches its database). If the stack is not reachable, the run stops at once (`support/global-setup.ts`: client URL and `E2E_API_URL` + `/health/ready`; `E2E_API_URL` is the API origin, default `http://localhost:5000`).

Browser projects: `chromium`, `firefox`, `webkit`, `mobile-chrome` (Pixel 7), `mobile-safari` (iPhone 15). WebKit needs the Ubuntu/Debian libraries Playwright lists (`npx playwright install-deps`); on other Linux distributions run the Chromium and Firefox projects locally and leave WebKit to CI.

## Layout

| Path | Content |
|---|---|
| `support/axe.ts` | `expectNoAxeViolations(page, testInfo, state)`: call it after every significant state change. WCAG 2.0/2.1 A/AA blocks; WCAG 2.2 AA is only reported. Results are attached as `axe-<state>.json` |
| `support/axe-suppressions.ts` | The **only** place to suppress an axe violation: one rule on one selector, with an issue link and a reason. Reviewed at the end of every migration step; must be empty before the pilot |
| `support/axe-helper.spec.ts` | Self-test of the helper and the suppression rules |
| `support/keyboard.ts` | `tabTo`, `arrowTo`, `arrowToOption`, `settled`: the keyboard and waiting helpers of every spec. `tabTo` and `arrowTo` wait 5 s for their target and fail with its name (#584). A spec that must choose between the controls of two layouts (the menu „Konto“ or the compact „Menü“, a select or a radio group) asks `isShownInsteadOf(control, alternative)` — or `hasAccountMenu` of `support/session.ts` — and never `isVisible()` or `count()`, which answer "not there" before the page has rendered. Self-test: `support/keyboard-helper.spec.ts` |
| `reflow/` | The reflow specs (A11Y-09 with axe in both appearances): every rebuilt page at 320 × 256 CSS px, one spec per area; a new page joins the spec of its area. Shared helpers in `support/reflow.ts` (S9-07) |
| `smoke/` | Smoke test of the stack |
| `journeys/` | Journeys J1–J7 (TESTING §5.4). Today: `j1-configurator.spec.ts`, J1 in its current form (characterisation of the criteria filter on `/filters`; the expected criteria come from the CAT-10 fixture in `tests/ProcureAccess.Tests.Integration/Catalog/Fixtures/`) |

`eslint.config.mjs` (#161, S3-26) lints this folder with `typescript-eslint` `recommendedTypeChecked` — so an `expect(...)` without `await` fails — and `../scripts/*.mjs` with `@eslint/js` recommended plus the type-aware promise rules. `npm run lint` starts ESLint in the repository root, because ESLint lints no file outside the folder it starts from.

Tests that cover an invariant carry `INV:<ID>` in the `describe` or `test` title (TESTING §8.1).
