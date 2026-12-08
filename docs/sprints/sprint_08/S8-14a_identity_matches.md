# S8-14a — The identity matches for S35 step 1

> **Sprint:** 08 · **Task:** S8-14, part a (of 4 points) · **Issues:** none
> **Requirements / invariants:** R-PUB-03 and the hint of R-CAN-02 get their server source; no invariant changes status — **PUB-07** gains the endpoint of the matches, **API-05** the identity matches per signed-in user
> **Status:** done — pull request open (2026-12-08)
> **Scope:** `GET /api/v1/directory/products/identity-matches` with its rate limit and length check — the one address at which S35 step 1 (S8-14b), S55 (S8-19) and the name hint of S33 (S8-21) ask the shared resolver. **Not in part a:** S35 itself, the entry point on S34, the return from S34b, the UX copy keys of the screen — S8-14b. **No EF migration**, no new package, project or project reference, no UI string, no client change.
> **Owner decisions (2026-12-08, on the plan):** **1** split S8-14 into S8-14a (this endpoint, moved from S8-21) and S8-14b (the screen) · **2** signed in; 🔧 30 per minute per user; the name 3 – 200 characters after trimming · for S8-14b: **3** the seven UX copy keys accepted as proposed (`publish.breadcrumb`, `publish.backToCandidate`, `publish.blocked.noCriteria.title`, `publish.step4.confirm.error`, `publish.error.title`, `publish.error.busy`, `pageTitle.publish.success`) · **4** both blocked notices one under the other when the status is „Nicht bekannt“ and the list is missing

## 0. Plan (written before the code)

- **Starting point:** `main` at 24560872 (S8-10a, S8-10b, S8-12, S8-03 merged). S35 step 1 needs the resolver's matches (R-PUB-03); the endpoint did not exist (S8-10a P8) and the sprint plan had it in S8-21, which runs after S8-15. SPEC §7.3 named no limit for it. Stopped with options; decisions 1 and 2.
- **Endpoint:** `GET /directory/products/identity-matches?name=&vendor=`, signed in, `ProductIdentityResolver.FindMatchesAsync` unchanged, the answer `{ matches: [{ id, name, vendor, websiteUrl }] }`.
- **Invariants:** PUB-07 (one address, the resolver's products) and API-05 (one test per policy); none flips.
- **Migration:** none.
- **Sessions:** part a one session; part b (S35) the next.

**Deviations from the plan.** (1) The option of decision 2 said „at most 5 matches“; the resolver already has 🔧 `Directory:Identity:MaxMatches` = 10 (S7-23), and a confirmed 🔧 value is not changed on the way (CLAUDE §6.6): the endpoint answers at most that many. (2) A control character in the name or the vendor is refused too (400), so a U+0000 never reaches PostgreSQL (the case of S8-12 P9, #528).

## 1. Starting point

| # | Finding | Consequence |
|---|---|---|
| F1 | **Contradiction.** SPRINT_08: S8-14 step 1 shows „the matches of the resolver“; the endpoint is in the row of S8-21 („the name-match endpoint `…/identity-matches` with its rate limit and length check“), which depends on S8-15 | Stopped; **decision 1**: split, the endpoint first |
| F2 | ARCHITECTURE §7.2 lists `GET /api/v1/directory/products/identity-matches?name=&vendor=` „authenticated; trigram candidates for Flows B and E“; SPEC §8 had no contract, §7.3 no limit | SPEC §8.21 and the §7.3 row (v2.87), ARCHITECTURE C224; **decision 2** |
| F3 | The resolver has its 🔧 `NameSimilarity` 0.3 and `MaxMatches` 10, and never offers a merged product | Used unchanged |
| F4 | `/products/{id:guid}` is mapped on the same group | The literal segment wins; mapped beside it |
| F5 | `DirectoryReadContractTests` scans the answers of the directory endpoints listed in `Answers` | The new answer type joins it, so SIG-02 and the PRV scans cover it |
| F6 | The PRV-04 endpoint scan of `ContributorProfileEndpointsTests` reads every endpoint's answer types | Passes unchanged: the answer names no user and no profile |

## 2. Changes

**Directory**
- `Identity/IdentityMatchesEndpoint.cs`: the endpoint, `Validate` (name 3 – 200 after trimming, vendor ≤ 200, no control character), `IdentityMatchesResponse`, `IdentityMatchResponse`.
- `DirectoryModule.MapDirectoryEndpoints()` maps it.

**Platform and settings:** `RateLimitPolicies.IdentityMatches` in `UserPolicies`; `RateLimits:IdentityMatches` 30 per `00:01:00` in `appsettings.json`; relaxed in the integration host and `docker-compose.e2e.yml`.

**Answers of the endpoint**

| Case | Answer |
|---|---|
| Signed in (with or without organisation, confirmed or not) | 200 `{ matches: [...] }`, the resolver's products in its order, at most 🔧 10; `no-store` |
| No similar product | 200 `{ matches: [] }` |
| Name missing, < 3 or > 200 characters after trimming, a control character | 400 `validation` at `name` |
| Vendor > 200 characters or a control character | 400 `validation` at `vendor` |
| Anonymous | 401 |
| More than 30 per minute for one user | 429 `rate-limit` |

**Tests:** `Integration/PublishedDirectory/IdentityMatchesEndpointTests` (15 cases), `RateLimitTests` (1 and the defaults), `DirectoryReadContractTests` (`Answers`).

**Documents:** `TESTING_v144.md` (V536 – V539; v142 deleted), `ARCHITECTURE_v136.md` (C224, §7.2; v134 deleted), `SPEC_v2.md` v2.87 (§7.3, §8.21), `SPRINT_08.md` (rows S8-14 and S8-21), `TASK_PROMPTS.md` (S8-21), `docs/codebase/` (§2.153 in `directory-domain.md`, `README.md`, `layout.md`), the Handoff's sources. `CLAUDE.md` unchanged: no rule across the codebase. `TECHNICAL.md` unchanged: it names the rate limits by section, with their values in SPEC §7.3.

## 3. Self-review (CLAUDE §6.7, §6.8)

| Point | Result |
|---|---|
| Security: sign-in, limit, input | `RequireAuthorization()`; authorization runs before the limiter, so an anonymous request never counts. 30 per minute per user (INV:API-05). The name and vendor reach PostgreSQL as parameters of EF's `similarity` and `%` functions, not as a `LIKE` pattern, so `%` and `_` are literal; a control character is refused before the query |
| Tenancy | No organisation is read and no tenant data is answered; no TEN-05 row (V539) |
| Privacy | The answer holds the product identity only — id, name, vendor, website. No user, no profile, no organisation, no entry. No log line |
| No verdict (SIG) | No similarity value, no count, no statement; the answer type is in the SIG-02 scan |
| N+1 queries | One query, through the trigram index on `Name` (S7-23) |
| Edge cases | Missing, empty, short, padded, long and control-character names; long and control-character vendors; the bounds 3 and 200; no match; a merged duplicate |
| Accessibility | No client change |
| `/engineering:code-review` on the diff | No correctness or security bug. Sorting below |

**Sorting of the review findings.**

| # | Finding | Sorting |
|---|---|---|
| R1 | The matches include products whose entries are all withdrawn or hidden by a moderator, which the public search does not list | **Won't fix:** an identity is not a statement. The resolver has to see every stored product, or a republication after a withdrawal would create a duplicate. Name, vendor and website are product facts, not personal data, and only signed-in users see them. P2 for step 7 |
| R2 | No row in `AuthorizationMatrixTests` | **Won't fix:** the matrix covers organisation endpoints; who may call this one is tested in V538 |
| R3 | `MaxMatches` is 10, not the 5 of the option text of decision 2 | **Won't fix:** the existing 🔧 value; deviation (1) |

## 4. Checks

| Check | Result |
|---|---|
| `dotnet format ProcureAccess.sln --verify-no-changes` | clean |
| `dotnet build ProcureAccess.sln -warnaserror …` | 0 warnings, 0 errors |
| Unit tests | 1212 passed, 0 failed |
| Architecture tests | 84 passed |
| Integration tests (Testcontainers) | 1581 passed, 0 failed, 0 skipped |
| Client, `e2e/` | not touched. E2E left to CI: another session uses the local E2E stack (owner's instruction) |
| `node scripts/check-invariants.mjs` | passed |
| `node scripts/check-figma-links.mjs` | 21 checked, 5 not built yet, 0 pending |
| `node scripts/check-i18n.mjs` | 0 errors |
| `reuse lint-file` on the new files (container; full `reuse lint` in CI, the worktree's `.git` is a file) | compliant |
| Figma | no screen in part a; the frames `2023:633` and `2053:2438` were looked at for the plan of S8-14b |
| OPS-03 | no migration |

## 5. Open points

| # | Point | Proposal |
|---|---|---|
| P1 | **S8-14b:** S35 with the blocked states, the four steps, the return from S34b, the success page, the entry point on S34; the seven UX keys of decision 3 in a UX copy v56; both notices when both block (decision 4). Step 1 asks this endpoint only for a candidate name of at least 3 characters after trimming, otherwise it offers only „new product“; a 429 shows `errors.rateLimit` | Next session |
| P2 | A product whose entries are all withdrawn or restricted is still offered (R1) | Decide with the moderation states (step 7, MOD-01) whether a restriction of a whole product hides its identity too |
| P3 | **TECH_DEBT §5 „Step 6 parts of the workspace“** names the endpoint with S8-21 | Correct the row with the next TECH_DEBT version (end of sprint) |
| P4 | S8-21 keeps the hint `candidate.form.name.match` on S33 and „Merken“; it asks this endpoint (the row and its prompt now say so) | S8-21 |
| P5 | The open points of S8-10a (P2 – P7, P9) and S8-10b stand as written there; S8-10a P8 (this endpoint) is closed | — |
