<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S7-10 — Staging from CI and the first deployment

> **Sprint:** 07, task S7-10 (P0; ROADMAP GP.1). **Issues:** #236 (`TECH_DEBT_v6.md` §3.2, TD-28 points (1) – (15)). **Requirements / invariants:** OPS-01 – OPS-04 and SEC-06 stay green; no invariant activated, no new TESTING version (as S7-09 and S6-07: operations checks without an invariant).
> **Status:** **done.** Part a (repository) by Claude Code on 2026-11-30, merged with #473. **Part b (S7-10b, 2026-12-02):** the owner worked through the checklist at the server, staging runs `main` (`8ac1be22`) on an empty database, deployed by the workflow; the registration mail carries a staging link; the results are on #236 and in §6. Open after it: the points of §5; the first full nightly dump (§6.3) was confirmed by the owner on 2026-12-04. The text of §1 – §4 is part a's and unchanged. **E2E left to CI:** another session used the local E2E stack, so it was not started; this change touches no client or API code. No EF migration, no new dependency, no UI string.
> **Scope:** the sprint row: a workflow that deploys `main` to staging by manual dispatch; a smoke check after the deployment; the checklist of #236 points (1) – (15) for the owner; `TECHNICAL.md` §4. Not in this pull request: the deployment, the pre-pilot reset (owner, checklist E).
> **Owner decisions:**
> - **O-S7-6, trigger (2026-11-26):** the Dokploy deploy hook from a manually dispatched workflow, its address as a secret. The limit named with it: the hook answers when the deployment is queued, so the workflow cannot prove the commit; the owner compares it in Dokploy's deployment log.
> - **Catalog step of the smoke check (2026-11-26):** an input `expected_release`; empty means no release may be active, set means exactly that release.
> - **Sign-in step (2026-11-26):** a headless Chrome.
> - **Staging values (2026-11-30):** public address `https://procureaccess.tech`; sender `staging@procureaccess.tech` (answers open point 2 of S7-09 for staging: the default `noreply@procureaccess.tech` is not staging's sender).
> - **O-S7-6, reset (2026-11-30):** reset staging now, before the first deployment (checklist E-a).
> - **Dokploy's environment label (2026-12-02):** the service stays in Dokploy's environment named *production*; the API's environment is `Staging`.

## 1. Starting point

- No workflow deployed anything: `ci.yml` and `codeql.yml` only. `TECHNICAL.md` §4.2 described a release by hand; `ARCHITECTURE §10.3` named „deploy to staging on `main`“ as the target.
- S7-09 is merged: host ports on the loopback, the five public-address settings with the start-up check, `/health/live` and `/health/ready` through the client's nginx, `scripts/check-client-proxy.mjs`.
- **Staging has no active catalog release and will not have one before O-1:** the test release `T.1` is seeded only in `Development` and `E2E`, and 2026.1 must not be imported into a kept database before its priorities exist. `GET /api/v1/catalog/filter-options` therefore answers the 404 problem `not-found` there (`FilterOptions_UnknownOrNoActiveRelease_Returns404ProblemDetails`). The row's check „active release“ cannot pass as written, and `check-client-proxy.mjs` has no sample to prove the ETags with. → owner decision „catalog step“.
- **A deploy hook cannot report the result.** Dokploy's handler (`pages/api/deploy/compose/[refreshToken].ts`, read on 2026-11-30) checks *Auto Deploy*, the branch and the watch paths, queues the deployment and answers 200; the old containers keep answering until the new ones replace them, and nothing in the images names their commit.
- **What the owner found in Dokploy (2026-11-30):** three domains — `procureaccess.tech` → `client:80`, and two that route to `api:8080` directly (`api.procureaccess.tech`, and the path `/api` on `procureaccess.tech`). The two direct routes bypass the client's nginx (checklist D1).
- **The documents named the wrong SMTP username:** `.env.example` and `TECHNICAL.md` §3.1 said Lettermint takes the API token as username and password. Lettermint's guide names the literal username `lettermint` and the project token as password; the owner's earlier credentials confirm it.

## 2. Changes

| File | Change |
|---|---|
| `.github/workflows/deploy-staging.yml` | New. `workflow_dispatch` only; one job in the GitHub environment `staging`; skipped for a branch other than `main`; refuses a commit whose CI run on `main` is not `success`; checks that the secret `STAGING_DEPLOY_HOOK_URL` and the variable `STAGING_URL` are set; installs `e2e/`'s packages; calls the hook (`X-GitHub-Event: push`, `{"ref":"refs/heads/main"}`) and accepts only HTTP 200; runs the smoke check; with an expected release also `check-client-proxy.mjs`. One run at a time, never cancelled. Actions pinned by commit, as in `ci.yml` |
| `scripts/smoke-deployment.mjs`, `.test.mjs` | New. Restart wait (optional), `/health/ready`, the catalog answer, the sign-in page in a headless Chrome. 12 self-tests of the command line, the restart watch, the catalog answer and the 5xx rule |
| `.github/workflows/ci.yml` | Stage 1 runs the self-test |
| `docs/sprints/sprint_07/S7-10_staging_checklist.md` | New: the owner's list for the first deployment — GitHub environment, Dokploy service, variables, domains and proxy, reset or keep, deploy, verify — each step with the point of TD-28 it settles and how to verify it |
| `docs/TECHNICAL.md` | §4.4 new (the pipeline: how to start it, inputs, the environment's settings, what Dokploy must be set to, what a green run does not prove, failures); §4.2 step 6 (the smoke check); §4.3 (the proxy routes to the client only; no proxy access log with paths); §4.1; §3.1 (Lettermint's username) |
| `.env.example` | Lettermint's SMTP username is the word `lettermint` |
| `docs/ARCHITECTURE_v110.md` (v108 deleted) | C198; §10.3 as built |
| `docs/CODEBASE_v1.md`, `CLAUDE.md` | §2.0, §2.122, §3, §4; `CLAUDE.md` §4 names the workflow |

**How the secret is kept.** The hook's address exists only as a secret of the environment `staging`, which the owner restricts to `main` (checklist A1): a workflow file changed on another branch cannot read it. The job passes it to `curl` through the environment, `curl` runs with `--silent` (its error texts name no address), and only the HTTP status and the first 300 bytes of Dokploy's answer are printed. The job's token reads the repository and the Actions runs, nothing else.

**Why the restart wait.** Without it the smoke check would pass against the old containers seconds after the hook. The check watches `/health/live` every 5 s and is done when it saw an outage and then three healthy answers; without an outage within 25 minutes it fails and says that either the build failed or no image changed. For a deployment that changes no image the input `wait_for_restart` is switched off.

**Deviations from the plan:**
1. The sign-in step is its own short browser step in `smoke-deployment.mjs`, not a call of `smoke-dev-server.mjs`: that script accepts any visible `<h1>` (the start page behind the `login` outlet has one, so a broken sign-in page would pass) and ignores a 5xx from `/api/`, which is right for `ng serve` without an API and wrong for a deployment. It uses the same Playwright and Chrome.
2. `.env.example` and `TECHNICAL.md` §3.1 corrected for the SMTP username (found while answering the owner's question).
3. `TECHNICAL.md` §4.3 gained the two proxy rules that the owner's Dokploy domains showed were missing.
4. Renumbered after `main` moved (S7-05 and S7-08 merged first): `ARCHITECTURE_v110.md` with C198 and `CODEBASE` §2.122, instead of v109, C197 and §2.121.

## 3. Self-review (CLAUDE §6.7, §6.8; `/engineering:code-review`)

| # | Finding | Sorting |
|---|---|---|
| R1 | ESLint `no-useless-assignment` in `waitForReady` | **Fixed** |
| R2 | The workflow comment named 301 for a disabled *Auto Deploy*; Dokploy's handler answers 400 | **Fixed** (comment and `TECHNICAL.md` §4.4 name 301, 400 and 404) |
| R3 | **The smoke check cannot prove the commit.** A green run after a failed build is prevented by the restart wait, but a restart of the same images would pass | **As decided** (O-S7-6); checklist F4, `TECHNICAL.md` §4.4; follow-up: open point 3 |
| R4 | One failed request from the runner (network) counts as the outage; three healthy answers of the old containers would then end the wait early | **Won't fix:** asking for two failures in a row would miss a short restart and turn good deployments red. The later steps still check the system that answers; what is lost is only the proof of R3, which the run does not give anyway |
| R5 | A restart shorter than the 5 s between two requests is not seen; the run fails after 25 minutes although the deployment is fine | **Won't fix now:** a failure in the safe direction with a message that says so; the API's start alone (migrations) takes longer. To watch at the first deployments |
| R6 | CI is checked for the run's commit, but Dokploy pulls the head of `main` when the hook arrives; a merge in between deploys a commit whose CI may still run | **Won't fix:** the hook cannot name a commit. Documented in the workflow and §4.4; one maintainer starts the run |
| R7 | If the environment `staging` does not exist, GitHub creates it at the first run without the branch rule | **Owner:** checklist A1 comes first; without the secret the run stops at „Settings of the environment are present“ |
| R8 | With no active release the run cannot prove that the proxy leaves `/api/` uncompressed (TD-28 point 15) | **As decided;** checklist D4 checks Traefik's configuration by hand, and the workflow runs `check-client-proxy.mjs` from the first run with `expected_release` |
| R9 | The browser step repeats about 15 lines of `smoke-dev-server.mjs` (finding Playwright and Chrome) | **Won't fix:** a shared helper for two callers with different failure rules is more than the repetition |

Checked without a finding: no secret, token or address of a hook in the repository; the public address and the sender are not secrets (the site and its mails show them); no workflow input reaches a `run:` line except through `env`; the job cannot write to the repository; the 404 problem the catalog step expects is the one an integration test pins.

**Not run:** `actionlint` (not installed; pulling its image was refused in this session). The workflow file parses as YAML and uses only constructs `ci.yml` uses; its first real run is the owner's dispatch.

## 4. Checks

| Check | Result |
|---|---|
| `node --test scripts/*.test.mjs` | 172 of 172 passed (12 new) |
| `npm run lint`, `npm run typecheck` in `e2e/` (covers `scripts/*.mjs`) | passed |
| **Smoke check against a stand-in server** (local, Chromium through `CHROME_PATH`): health paths, the 404 problem, a page with the password field, an outage from second 8 to 20 | `--wait-for-restart`: saw the outage, passed. Wrong expected release: failed with the reason. An active release nobody expected: failed and named it. A 502 from `/api/` while the page loads: failed |
| The workflow file | parses as YAML; not run (it needs `main`, the environment and the server) |
| `check-invariants`, `check-figma-links`, `check-i18n`, `check-base-images` | passed |
| Licence headers | `reuse lint-file` on the new files passed; the full `reuse lint` runs in CI (it cannot read `.gitignore` in a worktree) |
| `dotnet build`, .NET tests, Vitest, client lint | not run: no .NET or client source changed |
| **E2E** | **not run locally, left to CI** (another session used the local E2E stack) |
| **The deployment and the registration mail** | **open — part b** |

## 5. Open points

1. ~~Part b~~ — done, §6.
2. ~~Owner decision, second half of O-S7-6~~ — decided on 2026-11-30: reset now (a); done on 2026-12-02.
3. **The images do not name their commit** (R3). Issue #480: a build argument with the commit in both images, served as a file by the client and compared by the smoke check; then the restart wait can go. It needs Dokploy to pass the commit to the build, to be checked first.
4. ~~Not verified from the repository~~ — all four held at the first deployment (§6.1): the hook accepts the request, its address is on the *Deployments* tab, the paths under `/etc/dokploy/` exist, Lettermint sent from `staging@procureaccess.tech`.
5. **Production's sender** (open point 2 of S7-09, the rest): if production is to send from `noreply@procureaccess.tech`, the built-in default must become a placeholder first, or the API refuses to start there. Issue #481, before the first production deployment.
6. **A deployment on every merge and a production workflow** are not built (O-S7-6: manual dispatch first). S7-14 (release pipeline) touches the workflows next.
7. **Documents for the next upkeep:** the headers of SPEC and TESTING name `ARCHITECTURE_v109.md`, those of the Handoff and the Figma mapping an older one; `SPRINT_07.md` has no column for the decision O-S7-6 (recorded here and in C198); TECH_DEBT v7 can close TD-28 after part b.
8. **(part b) The first dump after a reset is empty** (§6.3). For S7-11, which builds the empty-dump check: the catch-up at the backup container's start must not count a database without tables as backed up, or must wait for the API.
9. **(part b) The hook step does not say why it got no answer** (§6.2). Issue #479: print `curl`'s exit code (28 time limit, 6 name not found, 7 refused, 35 TLS) next to „no answer“; the code names no address.
10. **(part b) Not looked at on the server:** Dokploy's *Requests* setting on its own (the `accessLog` check printed nothing), Lettermint's open tracking on its own (the link in the mail is not rewritten), the backup container's `healthy` state, and the platform role (checklist G6; not needed yet).

## 6. Part b: the first deployment (2026-12-02)

Pull request of its own (`sprint07/S7-10b-first-deployment`); documents only, no code. The owner did every step at the server and in Dokploy and reported the results without values; Claude created the GitHub environment and its variable (checklist A1, A2, on the owner's request) and checked the public address from outside.

### 6.1 What holds (TD-28 points)

| Point | Result |
|---|---|
| (1) key-ring certificate | Created on the owner's machine, set as `DATA_PROTECTION_CERTIFICATE`; the API started, no „No XML encryptor configured“. The plain-text keys went with the reset |
| (2) token-less password reset | Nothing to search: the database was reset |
| (3), (12) API port, one route | The two direct domains to `api:8080` are deleted. From outside: `api.procureaccess.tech` answers Traefik's 404; ports 5000, 4200 and 5432 do not answer. On the host only loopback ports |
| (4) images from `main` | Dokploy's log names `8ac1be22`, the head of `main` |
| (5) SMTP | `SMTP_USERNAME=lettermint`, token as password; the mail arrived from `staging@procureaccess.tech` with `spf=pass`, `dkim=pass`, `dmarc=pass` |
| (6), (11) public address | `APP_BASE_URL=https://procureaccess.tech`, `EMAIL_FROM=staging@procureaccess.tech`; **the confirmation link starts with `https://procureaccess.tech/`**, opening it and signing in worked |
| (7) `X-Forwarded-Proto` | The registration (a POST with antiforgery) worked; the cookies of `GET /api/v1/auth/session` carry `secure; samesite=strict` |
| (8) never `Development` | `printenv ASPNETCORE_ENVIRONMENT` in the API container prints `Staging`; `/swagger` serves the client's page; `SAMPLE_USER_PASSWORD` and `TestClock…` are not set |
| (9) share tokens in the proxy log | No `accessLog` in `/etc/dokploy/traefik/traefik.yml` |
| (10) `JWT_KEY` | Removed |
| (13) health route | `https://procureaccess.tech/health/live` and `/health/ready` answer `Healthy` |
| (14) backup | Dokploy honours `COMPOSE_PROFILES=backup`; the container wrote a dump with mode 600 to `BACKUP_DIR`. **Open:** §6.3 |
| (15) no compression on `/api/` | No `compress` under `/etc/dokploy/traefik/dynamic/`. The automatic proof (`check-client-proxy.mjs`) waits for the first active release |

Smoke check: passed by hand against the first deployment and in the workflow's second run (no release active, as expected; the sign-in page renders).

### 6.2 What differed from the plan

1. **The first workflow run failed at the hook: „HTTP no answer“** after exactly 60 s (`curl`'s time limit), and Dokploy started nothing. The hook answers an unknown token with 404 in 0.1 s, and the same request from the owner's machine with the real address answered 200 in 0.1 s and deployed. After `gh secret set` once more the second run was green. **The cause is not known:** a wrong token would have answered 404 at once, so a wrongly pasted value fits only if it named another host. `TECHNICAL.md` §4.4 now names this failure and a test of the hook by hand (open point 9).
2. **The first deployment was therefore started by hand** (the hook from the owner's machine), the second, of the same commit, by the workflow. Both ran on the reset database.
3. **A redeployment of the same commit replaces the containers** (the outage began about ten seconds after the hook, the run took one minute). `TECHNICAL.md` §4.4 said to switch `wait_for_restart` off for that case; corrected.
4. **Two services cannot exist side by side.** The owner copied the service into a new Dokploy environment *staging* and deleted the copy again: the compose file fixes the database container's name, the host ports and the domain. Dokploy's environment name is only a label (checklist B0, `TECHNICAL.md` §4.4).
5. **Commands „on the server“ were first run in a container's terminal** and failed; the checklist and §4.4 now say host.
6. **Checklist E-a lacked `docker rm procureaccess-db`:** the stopped container holds the volume. Added.
7. **#236 was already closed:** GitHub closed it at the merge of #473, whose text contained „tick and close #236“ — the words „close #236“ are a closing keyword also inside a sentence. The results are a comment on the closed issue; this pull request names it without a keyword.

### 6.3 The backup's first dump

The one dump in `BACKUP_DIR` has 873 bytes and no table data (`pg_restore --list … | grep -c "TABLE DATA"` prints 0): the backup service starts when the database is healthy and catches up at once, and on a reset database that is before the API has created its tables. Nothing is lost (the database was empty), but until the next night staging has no usable dump, and the service's health check would count this file as a backup. **Owner, after 2026-12-03 02:00 UTC:** `stat -c '%a  %s bytes  %n' /var/backups/procureaccess/*` shows a second, much larger file. Open point 8 hands the cause to S7-11. **Result (owner, reported on 2026-12-04, recorded in S7-04):** there are more dumps now and they are larger, the newest 188 161 bytes; checklist C6 is ticked.

### 6.4 Checks of part b

| Check | Result |
|---|---|
| Workflow run of 2026-12-02 11:27 UTC on `8ac1be22` | green: hook 200, restart seen, smoke check passed |
| `node scripts/smoke-deployment.mjs https://procureaccess.tech` by hand | passed |
| From outside: health paths, closed ports, `api.procureaccess.tech`, `/swagger`, cookie flags, redirect from `http://` | as in §6.1 |
| `check-invariants`, `check-figma-links`, `check-i18n` | passed |
| Licence headers | no new file, no header changed; `reuse lint` runs in CI (not installed in this session) |
| Self-review (CLAUDE §6.7) of the diff | documents only; no secret, token, hook address or address of the Dokploy panel in it. No finding to sort |
| Build, unit, integration, client tests, **E2E** | not run: documents only. E2E is left to CI (another session uses the local stack) |
