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
>
> **Worked through on 2026-12-02** (owner at the server, Claude from outside): a ticked box holds; *Result* lines say what was seen and what differed. Two steps stayed open: the first full dump (C6, closed on 2026-12-04, see C6) and the platform role (G6, not needed yet). The protocol's §6 has the summary.
>
> **„On the server“ means a shell on the host (SSH)**, not Dokploy's terminal of a container: a container has neither `docker` nor `/etc/dokploy/` (the first attempt at D3 and D4 failed there with „No such file or directory“).

The number in brackets is the point of TD-28 / #236 a step settles.

## A. GitHub (once)

- [x] **A1 — Environment `staging`, restricted to `main`.** Settings → Environments → New environment `staging` → Deployment branches and tags: *Selected branches and tags* → add `main`. Or:
  ```bash
  gh api -X PUT repos/philipphoeninger/procure-access/environments/staging \
    -F 'deployment_branch_policy[protected_branches]=false' -F 'deployment_branch_policy[custom_branch_policies]=true'
  gh api -X POST repos/philipphoeninger/procure-access/environments/staging/deployment-branch-policies -f name=main
  ```
  *Verify:* `gh api repos/philipphoeninger/procure-access/environments/staging/deployment-branch-policies --jq '.branch_policies[].name'` prints `main`.
  *Result:* created by Claude with these commands on 2026-11-30; prints `main`.
- [x] **A2 — Variable `STAGING_URL`** (not a secret): `gh variable set STAGING_URL --env staging --body https://procureaccess.tech` (no slash at the end).
- [x] **A3 — Secret `STAGING_DEPLOY_HOOK_URL`** after step B3: `gh secret set STAGING_DEPLOY_HOOK_URL --env staging` and paste the address at the prompt (so it is not in the shell history).
  *Verify:* `gh secret list --env staging` names it; the value is never shown again.
  *Result:* set; set a second time after the first run got no answer from the hook (F3). The command fails while the environment of A1 does not exist.

## B. Dokploy: the service

- [x] **B0 — One service only.** The compose file fixes the database container's name, the host ports and the domain: a second Dokploy service of this repository cannot run beside the first. Dokploy's „environment“ that holds the service is only a label; it kept its name *production* (a copy in a new environment *staging* was made and deleted again).
- [x] **B1 — Source.** Provider **Git** with `https://github.com/philipphoeninger/procure-access.git`, branch `main`, compose path `./docker-compose.yml`. With the provider **GitHub** (Dokploy's GitHub app) and *Auto Deploy* on, every push to `main` would deploy by itself, which O-S7-6 does not want yet. No *watch paths* (the hook's request names no changed files).
- [x] **B2 — Auto Deploy on.** The hook answers „Automatic deployments are disabled“ without it. With the provider Git, the hook is the only trigger. Do **not** switch on *Isolated Deployment*: the stack must stay on `dokploy-network`.
- [x] **B3 — The hook's address:** shown on the service's *Deployments* tab (Webhook URL; found there), `https://<Dokploy's address>/api/deploy/compose/<token>`. A copied service has its own. It goes only into step A3. Do **not** add it as a webhook in the GitHub repository settings.
- [x] **B4 — (1), (4), (8) Never `Development`.** In the service's *Environment*: `ASPNETCORE_ENVIRONMENT=Staging`. `Development` would rebuild the sample data, open Swagger, relax `Secure` on the cookies and, with `TestClock__Enabled`, let a cookie move the server's clock. No variable that starts with `TestClock` or `SampleData`; remove `SAMPLE_USER_PASSWORD` if it is there.
  *Verify after the deployment:* `docker exec <api container> printenv ASPNETCORE_ENVIRONMENT` prints `Staging` (`docker ps --format '{{.Names}}'` names the container).
  *Result:* prints `Staging`. From outside: `/swagger` serves the client's page, not Swagger; the cookies of the session probe carry `Secure`.

## C. Dokploy: the environment variables

All in the service's *Environment* tab. Names exactly as written; compose passes only these to the API (`TECHNICAL.md` §3.1).

- [x] **C1 — Database:** `DB_HOST=db`, `DB_NAME`, `DB_USER`, `DB_PASSWORD` (letters and digits only), `DB_PORT_INNER=5432`; `DB_PORT_OUTER` (the port on the host's `127.0.0.1`) stays as it is. Unchanged if they are set; a new `DB_PASSWORD` does not change the password of an existing volume (`.env.example`).
- [x] **C2 — (1) Key-ring certificate.** On your own machine, not on the server (`TECHNICAL.md` §7.6):
  ```bash
  openssl req -x509 -newkey rsa:3072 -sha256 -days 3650 -nodes -subj "/CN=ProcureAccess key ring" \
    -keyout keyring-key.pem -out keyring-cert.pem
  openssl pkcs12 -export -inkey keyring-key.pem -in keyring-cert.pem -passout pass: -out keyring.pfx
  base64 -w0 keyring.pfx        # the value of DATA_PROTECTION_CERTIFICATE, one line
  shred -u keyring-key.pem keyring-cert.pem
  ```
  Run them in a new folder outside the repository (`mkdir -m 700 ~/keyring-staging`), never in the checkout of this public repository, and delete the folder afterwards. Set `DATA_PROTECTION_CERTIFICATE` to that one line (`NAME=value`, no quotes). Store `keyring.pfx` in the project's password manager, **never** next to the database backups; staging and production never share one.
  *Verify after the deployment:* the API starts (without the certificate it stops at its start), and step E.
  *Result:* the API started; its log has no „No XML encryptor configured“.
- [x] **C3 — (5) SMTP.** `SMTP_USERNAME=lettermint` (the literal word) and `SMTP_PASSWORD=<project API token>`. In the Lettermint project: SMTP switched on; **open tracking and click tracking off** (SPEC §7.6); the domain `procureaccess.tech` verified (SPF, DKIM). *Done by the owner on 2026-11-30.*
  *Verify:* step G5.
  *Result:* G5. Open tracking was not checked on its own; the link in the mail is not a tracking address.
- [x] **C4 — (6), (11) Public address.** `APP_BASE_URL=https://procureaccess.tech` (no slash at the end) and `EMAIL_FROM=staging@procureaccess.tech`. The API does not start outside `Development` while either holds its default (`http://procureaccess.tech:4200`, `noreply@procureaccess.tech`). Optional: `EMAIL_DISPLAY_NAME` (default `ProcureAccess`).
- [x] **C5 — (11) Export link.** `EXPORT_TOOL_URL=https://procureaccess.tech` if exported files of staging should link to staging; unset, they link to `https://procureaccess.de`. Leave `PROBLEM_TYPES_BASE_URI` unset: it is the same in every environment.
- [x] **C6 — (14) Backup.** `COMPOSE_PROFILES=backup` and `BACKUP_DIR=/var/backups/procureaccess` (any host folder **outside** Dokploy's checkout of the repository, which a deployment replaces). Optional: `BACKUP_RETENTION_DAYS` (14), `BACKUP_TIME_UTC` (`02:00`).
  *Verify after the deployment:* `docker ps --filter name=backup` shows the service; `stat -c '%a  %s bytes  %n' /var/backups/procureaccess/*` shows a `procureaccess-<time>.dump` with mode 600 (the service makes one at its first start); after an hour `docker ps` shows it `healthy`. The off-host copy and the restore rehearsal are S7-11.
  *Result:* Dokploy honours the profile: the container runs and wrote one dump, mode 600. **That dump is of the empty database** (873 bytes; `docker exec <backup container> sh -c 'pg_restore --list /backups/*.dump | grep -c "TABLE DATA"'` prints 0): after a reset the service's catch-up runs before the API has migrated. ~~**Open:** after the next night (02:00 UTC) a second, much larger dump must be there; `healthy` was not looked at.~~ **Closed (owner, reported on 2026-12-04, recorded in S7-04):** the same `stat` command shows more dumps, written by the nightly runs, and they are larger; the newest has 188 161 bytes (the first one 873). The modes and the container's health state were not reported.
- [x] **C7 — (10) `JWT_KEY` removed.** Delete it, and any other variable no line of `api.environment` in `docker-compose.yml` reads. Nothing reads it since S5-08.
  *Verify:* the *Environment* tab has no `JWT_KEY`.
  *Result:* removed.
- [x] **C8 —** `CONCURRENCY_ETAG_EPOCH` stays unset (1) until the first restore.

## D. Dokploy: domains and proxy

- [x] **D1 — (3), (12) One domain only.** Keep `procureaccess.tech` → service `client`, port 80, HTTPS with Let's Encrypt. **Delete** `api.procureaccess.tech` → `api:8080` and the path `/api` on `procureaccess.tech` → `api:8080`. The client's nginx forwards `/api/` and the two health paths itself. A route that reaches the API without nginx has one proxy less than the API counts (`ForwardedHeaders:ForwardLimit` 2), so a caller could choose its own rate-limit counter; it also bypasses the masking of share tokens in the nginx log and the rule that keeps `/api/` uncompressed. The DNS record of `api.procureaccess.tech` can go as well.
  *Verify after the deployment, from your own machine:*
  ```bash
  curl -s https://procureaccess.tech/health/live              # Healthy  (through nginx)
  curl -s -m 10 https://api.procureaccess.tech/health/live    # anything but "Healthy"
  curl -s -m 5 http://procureaccess.tech:5000/health/live     # no answer (refused or timeout)
  curl -s -m 5 http://procureaccess.tech:4200/                # no answer
  ```
  and on the server `docker ps --format '{{.Names}}\t{{.Ports}}'` shows `127.0.0.1:5000->8080`, `127.0.0.1:4200->80`, `127.0.0.1:5432->5432`, never `0.0.0.0`.
  *Result:* both direct domains deleted. From outside (2026-12-02): `/health/live` `Healthy`; `api.procureaccess.tech` answers Traefik's 404; ports 5000, 4200 and 5432 do not answer. On the server only loopback ports (owner).
- [x] **D2 — (7) `X-Forwarded-Proto`.** Traefik sends it by default and the API trusts it from the Docker network; nothing to set. A custom middleware that removes or rewrites forwarded headers would break it.
  *Verify:* step G5 — a registration is a POST with antiforgery, which answers 500 when the scheme does not arrive. And in the browser's developer tools the cookies of `procureaccess.tech` carry `Secure`.
  *Result:* the registration and the sign-in worked; `curl -s -D - -o /dev/null https://procureaccess.tech/api/v1/auth/session` shows both antiforgery cookies with `secure; samesite=strict`.
- [x] **D3 — (9) No share token in the proxy's log.** Traefik's access log cannot mask a part of a path. Keep it **off**: no `accessLog:` section in `/etc/dokploy/traefik/traefik.yml`, and Dokploy's *Requests* feature (Settings → Requests) not activated.
  *Verify on the server:* `grep -n -i accesslog /etc/dokploy/traefik/traefik.yml` prints nothing. If the access log is needed later, it must drop the request path and the referrer first; that is a new decision.
  *Result:* prints nothing (on the host). Dokploy's *Requests* setting was not looked at on its own.
- [x] **D4 — (15) No compression on `/api/`.** No `compress` middleware on the route of `procureaccess.tech` (Dokploy adds none by itself).
  *Verify on the server:* `grep -rn -i compress /etc/dokploy/traefik/dynamic/` prints nothing for this service. The automatic proof, `node scripts/check-client-proxy.mjs https://procureaccess.tech`, needs a catalog answer and so runs in the workflow once a release is active (input `expected_release`).
  *Result:* prints nothing (on the host). The automatic proof is still to come with the first release.

## E. The database: reset or keep (O-S5-4)

Staging holds data from before M3. **Decide before the first deployment** (the protocol's owner decision 4):

- [x] **E-a — Reset now (recommended).** Nothing on staging is real yet, and an empty database settles the next two steps by itself. In Dokploy stop the service (*General* tab, *Stop*), then on the server:
  ```bash
  docker rm procureaccess-db                                      # the stopped container still holds the volume
  docker volume ls --format '{{.Name}}' | grep postgres_data     # the volume of this service, e.g. <app name>_postgres_data
  docker volume rm <that volume>                                  # irreversible: deletes the staging database
  ```
  The deployment creates the volume again and the API migrates the empty database. *Verify:* step G.
  *Result:* done on 2026-12-02 before the first deployment; points (1) and (2) need nothing more.
- [ ] **E-b — Keep the data** (not chosen). Then, after the first deployment with the certificate:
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

- [x] **F1 —** This pull request is merged and CI on `main` is green (the workflow refuses otherwise).
- [x] **F2 —** Actions → *Deploy staging* → *Run workflow* on `main`; or `gh workflow run deploy-staging.yml --ref main`. Leave `expected_release` empty (no release is active on staging yet) and `wait_for_restart` on.
- [x] **F3 —** The run is green: the hook answered 200, the containers were replaced, `/health/ready` answers `Healthy`, the catalog answers „no release active“, the sign-in page renders.
  - Hook *301 Branch Not Match* → B1 (branch `main`). *400 … disabled* → B2. *404* → the address in A3 is not the one of B3.
  - *No restart within 25 minutes* → Dokploy's deployment log: the build failed, or no image changed.
  - *`/health/ready` not healthy* → `docker logs <api container>`: the API names the missing setting (C2, C3, C4) and stops.
  - *HTTP no answer* → `TECHNICAL.md` §4.4, „Testing the hook by hand“.

  *Result:* the first run (11:09 UTC) got no answer from the hook within 60 s and Dokploy started nothing. The hook called by hand from the owner's machine answered 200 in 0.1 s and deployed; staging was healthy and passed the smoke check run by hand. After setting the secret again, the second run (11:27 UTC) was green: hook 200, outage seen after about ten seconds, all checks passed within a minute.
- [x] **F4 — (4) The commit.** Dokploy's deployment log of this run names the commit it built; it is the head of `main` (`git rev-parse origin/main`). The smoke check cannot see this.
  *Result:* Dokploy's log names `8ac1be22`, the head of `main`.

## G. After the deployment

- [x] **G1 — (13)** `curl -s https://procureaccess.tech/health/ready` prints `Healthy`.
- [x] **G2 —** The verifications of B4, C6, C7, D1, D3, D4.
- [x] **G3 — Logs.** `docker logs --tail 50 <api container>` shows no error and no „No XML encryptor configured“ (that line would mean the certificate is not used). The line `Cannot load library libgssapi_krb5.so.2` is expected: the image has no Kerberos library and the database driver goes on without it (S1-06 K3).
- [x] **G4 — First account.** Register at `https://procureaccess.tech` with an address you read.
- [x] **G5 — (5), (6), (7) The registration mail.** It arrives; the sender is `staging@procureaccess.tech`; the confirmation link starts with `https://procureaccess.tech/` (not a Lettermint tracking address, not `:4200`); the mail's headers show `spf=pass` and `dkim=pass`. Open the link, sign in.
  *Result:* all as written; the headers show `spf=pass`, `dkim=pass` and `dmarc=pass`. The headers are behind the mail program's „show original“ / „view headers“, in the line `Authentication-Results`.
- [ ] **G6 — Platform role** for that account, if staging needs an administrator (`TECHNICAL.md` §5.2): in Dokploy's checkout of the service (usually `/etc/dokploy/compose/<app name>/code`) `docker compose -p <app name> run --rm api roles grant <email> PlatformAdmin`.
- [x] **G7 —** Tell Claude the results (no values): which steps hold, what differed. Claude then ticks #236, records the deployment in the protocol and updates `TECHNICAL.md` §4 where the server differed from this list.
