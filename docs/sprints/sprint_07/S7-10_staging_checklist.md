<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S7-10 — Checklist for the first staging deployment from CI

> For the owner at the server (sprint 07, task S7-10; issue #236; `TECH_DEBT_v6.md` §3.2, TD-28 points (1) – (15)). Work through it top to bottom; every step says what to set and how to see that it holds. **Never paste a secret value into an issue, a pull request or this file.** The lasting description of a deployment is `docs/TECHNICAL.md` §3 and §4; this file is the one-off list for the first deployment since M3.
>
> **Staging:** `https://procureaccess.tech` (Dokploy, compose service of this repository). **Sender:** `staging@procureaccess.tech` (owner, 2026-11-30).
>
> Not checked from the repository: everything that names a screen or a path of Dokploy, Traefik or Lettermint. Where a step differs from what you see, stop and say so.

The number in brackets is the point of TD-28 / #236 a step settles.

## A. GitHub (once)

- [ ] **A1 — Environment `staging`, restricted to `main`.** Settings → Environments → New environment `staging` → Deployment branches and tags: *Selected branches and tags* → add `main`. Or:
  ```bash
  gh api -X PUT repos/philipphoeninger/procure-access/environments/staging \
    -F 'deployment_branch_policy[protected_branches]=false' -F 'deployment_branch_policy[custom_branch_policies]=true'
  gh api -X POST repos/philipphoeninger/procure-access/environments/staging/deployment-branch-policies -f name=main
  ```
  *Verify:* `gh api repos/philipphoeninger/procure-access/environments/staging/deployment-branch-policies --jq '.branch_policies[].name'` prints `main`.
- [ ] **A2 — Variable `STAGING_URL`** (not a secret): `gh variable set STAGING_URL --env staging --body https://procureaccess.tech` (no slash at the end).
- [ ] **A3 — Secret `STAGING_DEPLOY_HOOK_URL`** after step B3: `gh secret set STAGING_DEPLOY_HOOK_URL --env staging` and paste the address at the prompt (so it is not in the shell history).
  *Verify:* `gh secret list --env staging` names it; the value is never shown again.

## B. Dokploy: the service

- [ ] **B1 — Source.** Provider **Git** with `https://github.com/philipphoeninger/procure-access.git`, branch `main`, compose path `./docker-compose.yml`. With the provider **GitHub** (Dokploy's GitHub app) and *Auto Deploy* on, every push to `main` would deploy by itself, which O-S7-6 does not want yet. No *watch paths* (the hook's request names no changed files).
- [ ] **B2 — Auto Deploy on.** The hook answers „Automatic deployments are disabled“ without it. With the provider Git, the hook is the only trigger. Do **not** switch on *Isolated Deployment*: the stack must stay on `dokploy-network`.
- [ ] **B3 — The hook's address:** shown on the service's *Deployments* tab (Webhook URL). It goes only into step A3. Do **not** add it as a webhook in the GitHub repository settings.
- [ ] **B4 — (1), (4), (8) Never `Development`.** In the service's *Environment*: `ASPNETCORE_ENVIRONMENT=Staging`. `Development` would rebuild the sample data, open Swagger, relax `Secure` on the cookies and, with `TestClock__Enabled`, let a cookie move the server's clock. No variable that starts with `TestClock` or `SampleData`; remove `SAMPLE_USER_PASSWORD` if it is there.
  *Verify after the deployment:* `docker exec <api container> printenv ASPNETCORE_ENVIRONMENT` prints `Staging` (`docker ps --format '{{.Names}}'` names the container).

## C. Dokploy: the environment variables

All in the service's *Environment* tab. Names exactly as written; compose passes only these to the API (`TECHNICAL.md` §3.1).

- [ ] **C1 — Database:** `DB_HOST=db`, `DB_NAME`, `DB_USER`, `DB_PASSWORD` (letters and digits only), `DB_PORT_INNER=5432`. Unchanged if they are set; a new `DB_PASSWORD` does not change the password of an existing volume (`.env.example`).
- [ ] **C2 — (1) Key-ring certificate.** On your own machine, not on the server (`TECHNICAL.md` §7.6):
  ```bash
  openssl req -x509 -newkey rsa:3072 -sha256 -days 3650 -nodes -subj "/CN=ProcureAccess key ring" \
    -keyout keyring-key.pem -out keyring-cert.pem
  openssl pkcs12 -export -inkey keyring-key.pem -in keyring-cert.pem -passout pass: -out keyring.pfx
  base64 -w0 keyring.pfx        # the value of DATA_PROTECTION_CERTIFICATE, one line
  shred -u keyring-key.pem keyring-cert.pem
  ```
  Set `DATA_PROTECTION_CERTIFICATE` to that one line. Store `keyring.pfx` in the project's password manager, **never** next to the database backups; staging and production never share one.
  *Verify after the deployment:* the API starts (without the certificate it stops at its start), and step E.
- [ ] **C3 — (5) SMTP.** `SMTP_USERNAME=lettermint` (the literal word) and `SMTP_PASSWORD=<project API token>`. In the Lettermint project: SMTP switched on; **open tracking and click tracking off** (SPEC §7.6); the domain `procureaccess.tech` verified (SPF, DKIM). *Done by the owner on 2026-11-30 except where unticked here.*
  *Verify:* step G5.
- [ ] **C4 — (6), (11) Public address.** `APP_BASE_URL=https://procureaccess.tech` (no slash at the end) and `EMAIL_FROM=staging@procureaccess.tech`. The API does not start outside `Development` while either holds its default (`http://procureaccess.tech:4200`, `noreply@procureaccess.tech`). Optional: `EMAIL_DISPLAY_NAME` (default `ProcureAccess`).
- [ ] **C5 — (11) Export link.** `EXPORT_TOOL_URL=https://procureaccess.tech` if exported files of staging should link to staging; unset, they link to `https://procureaccess.de`. Leave `PROBLEM_TYPES_BASE_URI` unset: it is the same in every environment.
- [ ] **C6 — (14) Backup.** `COMPOSE_PROFILES=backup` and `BACKUP_DIR=/var/backups/procureaccess` (any host folder **outside** Dokploy's checkout of the repository, which a deployment replaces). Optional: `BACKUP_RETENTION_DAYS` (14), `BACKUP_TIME_UTC` (`02:00`).
  *Verify after the deployment:* `docker ps --filter name=backup` shows the service; `ls -l /var/backups/procureaccess` shows a `procureaccess-<time>.dump` with mode 600 (the service makes one at its first start); after an hour `docker ps` shows it `healthy`. The off-host copy and the restore rehearsal are S7-11.
- [ ] **C7 — (10) `JWT_KEY` removed.** Delete it, and any other variable no line of `api.environment` in `docker-compose.yml` reads. Nothing reads it since S5-08.
  *Verify:* the *Environment* tab has no `JWT_KEY`.
- [ ] **C8 —** `CONCURRENCY_ETAG_EPOCH` stays unset (1) until the first restore.

## D. Dokploy: domains and proxy

- [ ] **D1 — (3), (12) One domain only.** Keep `procureaccess.tech` → service `client`, port 80, HTTPS with Let's Encrypt. **Delete** `api.procureaccess.tech` → `api:8080` and the path `/api` on `procureaccess.tech` → `api:8080`. The client's nginx forwards `/api/` and the two health paths itself. A route that reaches the API without nginx has one proxy less than the API counts (`ForwardedHeaders:ForwardLimit` 2), so a caller could choose its own rate-limit counter; it also bypasses the masking of share tokens in the nginx log and the rule that keeps `/api/` uncompressed. The DNS record of `api.procureaccess.tech` can go as well.
  *Verify after the deployment, from your own machine:*
  ```bash
  curl -s https://procureaccess.tech/health/live              # Healthy  (through nginx)
  curl -s -m 10 https://api.procureaccess.tech/health/live    # anything but "Healthy"
  curl -s -m 5 http://procureaccess.tech:5000/health/live     # no answer (refused or timeout)
  curl -s -m 5 http://procureaccess.tech:4200/                # no answer
  ```
  and on the server `docker ps --format '{{.Names}}\t{{.Ports}}'` shows `127.0.0.1:5000->8080`, `127.0.0.1:4200->80`, `127.0.0.1:5432->5432`, never `0.0.0.0`.
- [ ] **D2 — (7) `X-Forwarded-Proto`.** Traefik sends it by default and the API trusts it from the Docker network; nothing to set. A custom middleware that removes or rewrites forwarded headers would break it.
  *Verify:* step G5 — a registration is a POST with antiforgery, which answers 500 when the scheme does not arrive. And in the browser's developer tools the cookies of `procureaccess.tech` carry `Secure`.
- [ ] **D3 — (9) No share token in the proxy's log.** Traefik's access log cannot mask a part of a path. Keep it **off**: no `accessLog:` section in `/etc/dokploy/traefik/traefik.yml`, and Dokploy's *Requests* feature (Settings → Requests) not activated.
  *Verify on the server:* `grep -n -i accesslog /etc/dokploy/traefik/traefik.yml` prints nothing. If the access log is needed later, it must drop the request path and the referrer first; that is a new decision.
- [ ] **D4 — (15) No compression on `/api/`.** No `compress` middleware on the route of `procureaccess.tech` (Dokploy adds none by itself).
  *Verify on the server:* `grep -rn -i compress /etc/dokploy/traefik/dynamic/` prints nothing for this service. The automatic proof, `node scripts/check-client-proxy.mjs https://procureaccess.tech`, needs a catalog answer and so runs in the workflow once a release is active (input `expected_release`).

## E. The database: reset or keep (O-S5-4)

Staging holds data from before M3. **Decide before the first deployment** (the protocol's owner decision 4):

- [ ] **E-a — Reset now (recommended).** Nothing on staging is real yet, and an empty database settles the next two steps by itself. In Dokploy stop the service, then on the server:
  ```bash
  docker volume ls --format '{{.Name}}' | grep postgres_data     # the volume of this service, e.g. <app name>_postgres_data
  docker volume rm <that volume>                                  # irreversible: deletes the staging database
  ```
  The deployment creates the volume again and the API migrates the empty database. *Verify:* step G.
- [ ] **E-b — Keep the data.** Then, after the first deployment with the certificate:
  - **(1) Delete the keys stored in plain text** (`TECHNICAL.md` §7.6, O-S4-89) and restart the API:
    ```bash
    docker exec -it procureaccess-db psql -U <DB_USER> -d <DB_NAME>
    ```
    ```sql
    SELECT "Id", "FriendlyName" FROM identity."DataProtectionKeys" WHERE position('<encryptedSecret' IN "Xml") = 0;
    DELETE FROM identity."DataProtectionKeys" WHERE position('<encryptedSecret' IN "Xml") = 0;
    ```
    *Verify after the restart:* the `SELECT` returns no row, and the table has one new row.
  - **(2) Token-less password reset before #249:** look for calls of the old endpoint; if real accounts were hit, make them reset their password.
    ```sql
    SELECT "TimeStamp", "Message" FROM logging."SeriLogs" WHERE "Message" ILIKE '%/api/Users/reset-password%' ORDER BY "TimeStamp" DESC;
    ```
  - The unused `Member` role rows stay until a later reset.

## F. Deploy

- [ ] **F1 —** This pull request is merged and CI on `main` is green (the workflow refuses otherwise).
- [ ] **F2 —** Actions → *Deploy staging* → *Run workflow* on `main`; or `gh workflow run deploy-staging.yml --ref main`. Leave `expected_release` empty (no release is active on staging yet) and `wait_for_restart` on.
- [ ] **F3 —** The run is green: the hook answered 200, the containers were replaced, `/health/ready` answers `Healthy`, the catalog answers „no release active“, the sign-in page renders.
  - Hook *301 Branch Not Match* → B1 (branch `main`). *400 … disabled* → B2. *404* → the address in A3 is not the one of B3.
  - *No restart within 25 minutes* → Dokploy's deployment log: the build failed, or no image changed.
  - *`/health/ready` not healthy* → `docker logs <api container>`: the API names the missing setting (C2, C3, C4) and stops.
- [ ] **F4 — (4) The commit.** Dokploy's deployment log of this run names the commit it built; it is the head of `main` (`git rev-parse origin/main`). The smoke check cannot see this.

## G. After the deployment

- [ ] **G1 — (13)** `curl -s https://procureaccess.tech/health/ready` prints `Healthy`.
- [ ] **G2 —** The verifications of B4, C6, C7, D1, D3, D4.
- [ ] **G3 — Logs.** `docker logs --tail 50 <api container>` shows no error and no „No XML encryptor configured“ (that line would mean the certificate is not used).
- [ ] **G4 — First account.** Register at `https://procureaccess.tech` with an address you read.
- [ ] **G5 — (5), (6), (7) The registration mail.** It arrives; the sender is `staging@procureaccess.tech`; the confirmation link starts with `https://procureaccess.tech/` (not a Lettermint tracking address, not `:4200`); the mail's headers show `spf=pass` and `dkim=pass`. Open the link, sign in.
- [ ] **G6 — Platform role** for that account, if staging needs an administrator (`TECHNICAL.md` §5.2): in Dokploy's checkout of the service (usually `/etc/dokploy/compose/<app name>/code`) `docker compose -p <app name> run --rm api roles grant <email> PlatformAdmin`.
- [ ] **G7 —** Tell Claude the results (no values): which steps hold, what differed. Claude then ticks #236, records the deployment in the protocol and updates `TECHNICAL.md` §4 where the server differed from this list.
