# ProcureAccess — Technical documentation

> **For whom:** the next developer and whoever runs a deployment. It explains how the parts fit together, how to run them, how to configure, deploy, back up and restore them, and how to read the usage indicators. It does not repeat the design: every chapter points to the section of the document that decides it.
> **Status:** chapter 7 (backup and restore) since S6-29 (2026-11-23); chapters 1–6, 8 and 9 since S6-30 (2026-11-24; process step 16, ROADMAP GP.6, issue #4). The protocol of the task is `docs/sprints/sprint_06/S6-30_technical_readme.md`.
> **Kept current by:** the task that changes what a chapter describes, in the same pull request — a new setting, a new compose service, a new command, a renamed table of §8 (its test fails otherwise, §8.1). The file has no version in its name, so cite it by chapter (`TECHNICAL.md §7.4`).

---

## Contents

1. Architecture in short
2. Local setup
3. Configuration and secrets
4. Deployment
5. Catalog releases and platform roles
6. Logs and health
7. Backup and restore
8. Usage indicators (R-MET-02)
9. Where to read more

---

## 1. Architecture in short

ProcureAccess is a **modular monolith**: one ASP.NET Core API, one Angular single-page application, one PostgreSQL database. The decisions behind this shape are in `ARCHITECTURE §1`–`§4` and `§6`; the reasons for keeping it simple are the organisational constraints of `ARCHITECTURE §2.2` (one maintainer, handover after the research project).

| Part | Where | What to read |
|---|---|---|
| API host | `API/API.ProcureAccess/` — `Program.cs`, the command modes (`catalog …`, `roles …`), the seeders of the local stacks, the legacy controllers | `docs/codebase/layout.md` |
| Modules | `src/ProcureAccess.Modules.<Name>/` and `.Contracts/`: Platform, Catalog, IdentityAccess, Configurator, Workspace, Export, Directory (since S7-21), Moderation (since S9-12: reports and the moderator's queue) | `ARCHITECTURE §4.3` (responsibilities and allowed references); `docs/codebase/` (what each task built) |
| Legacy projects | `DAL/`, `SERVICES/`, `API/…/Controllers` | Retired step by step along `ARCHITECTURE §12` |
| Client | `CLIENT/CLIENT.ProcureAccess/` — Angular, zoneless, NgRx Signals, Angular Material | `ARCHITECTURE §8`; `design_handoff_procureaccess_v1.md` |
| Database | PostgreSQL 17; one schema per module (`platform`, `logging`, `analytics`, `catalog`, `identity`, `configurator`, `workspace`, `directory`, `moderation`) plus the legacy tables in `public` | `ARCHITECTURE §5` (domain model), `§10.5` (one context and migration history per module, ADR-014) |
| Tests | `tests/` (.NET: unit, architecture, integration with Testcontainers), the client's Vitest specs, `e2e/` (Playwright with axe) | `TESTING §2`, `§3`; the invariant gate `TESTING §4` |
| CI | `.github/workflows/ci.yml` (stages 1–8), `codeql.yml` | `TESTING §8.2` |

**At runtime** three containers serve the application, as `ARCHITECTURE §10.1` draws it: the client image (nginx with the built SPA, which forwards `/api/` to the API), the API image, and PostgreSQL. On a deployment a reverse proxy (Traefik on the current hosting) terminates TLS in front of the client. The API sends mail through an SMTP relay (Lettermint) and writes its logs to the console and to the database. Nothing in the browser calls a third party (`CLAUDE.md §8`).

**The rules that hold the shape together** — module references only through `Contracts`, one `DbContext` per module, tenant filters, the write paths of the directory — are enforced by tests; they are listed in `CLAUDE.md §7` and explained in `ARCHITECTURE §4.3` and `§9`.

---

## 2. Local setup

### 2.1 Prerequisites

| Tool | Version | Why |
|---|---|---|
| Docker with Compose v2 | current | The local stacks, Testcontainers for the integration tests, the backup scripts |
| .NET SDK | **exactly the feature band of `global.json`** (10.0.405, later patches allowed) | `dotnet` refuses another band. Install beside a system SDK: `curl -sSL https://dot.net/v1/dotnet-install.sh \| bash -s -- --version 10.0.405 --install-dir ~/.dotnet`, then `export PATH=$HOME/.dotnet:$PATH DOTNET_ROOT=$HOME/.dotnet`. After an SDK update, regenerate the API's licence notices (`node scripts/check-api-notices.mjs --write`) |
| Node.js | **the version of `.nvmrc`** in the client and in `e2e/` | The Angular CLI refuses older versions; `nvm use` in either folder |
| Optional | `reuse` (`pipx install reuse`), `openssl` | Licence check (`CLAUDE.md §5`); the key-ring certificate (§7.6) and the restore rehearsal (§7.5) |

**Disk space.** A full stack build leaves about 2 GB of image layers behind each time (`docker image prune -f` removes the dangling ones); the Playwright browsers take about 2.5 GB in `~/.cache/ms-playwright`. Plan for **at least 10 GB free** before running the E2E stack: with less, image builds fail half-way and E2E results stop meaning anything (TECH_DEBT TD-74). WebKit needs system libraries most Linux desktops lack; CI runs it (§2.4).

### 2.2 The development stack

```bash
cp .env.example .env                      # once; fill in DB_PASSWORD and SAMPLE_USER_PASSWORD (§3.1)
docker network create dokploy-network     # once; the compose file expects this external network
docker compose -f docker-compose.yml -f docker-compose.dev.yml up --build
```

| Address | What |
|---|---|
| http://localhost:4200 | The client (the image, served by nginx) |
| http://localhost:5000/swagger | API documentation, only in `Development` |
| http://localhost:5000/health/ready | 200 when the API reaches the database |
| http://localhost:8025 | Mailpit: every e-mail the API sends (registration, reset, invitations) |

`docker-compose.dev.yml` adds Mailpit and activates the **test catalog release `T.1`** (§5.1) from `tests/ProcureAccess.Tests.Shared/Fixtures/Releases`. In `Development` the API **rebuilds the sample data at every start** (`RebuildDatabase` in `appsettings.Development.json`): it deletes the users and seeds `sample.user@example.org` with `SAMPLE_USER_PASSWORD`. That password must have at least 12 characters (`Account:Password:MinLength`), or the rebuild stops the start; leave it empty for no sample user. After a change to the `T.1` folder, `docker compose … down -v` drops the volume so it is seeded again.

With `T.1` the API also seeds the **test directory** (S7-24): 25 invented products („Beispiel …“, „Muster …“, „Fiktiva …“, addresses under `.example`) with entries of both channels and all three origins, published through the factory under four contributor profiles that belong to no user („Fiktive Stadtverwaltung Beispielstadt“, „Fiktive Testperson Muster“, „Fiktive Anbieterseite Beispiel“, „Fiktive Prüfstelle Muster“). The entries carry fixed publication dates between June and November 2026. The rebuild does not touch them, and a second start writes nothing again. The log line `Test directory seeded on release T.1: … published, … stored before, … skipped` says what happened; „skipped“ above 0 means the seeded data changed since this database stored it — `down -v` seeds the current data. A start stops when a user's own contributor profile carries one of the four names: rename that profile or drop the volume. Like the test release, the test directory is seeded only in `Development` and `E2E`, never in Staging or Production (SEC-06).

Without `docker-compose.dev.yml`, no release is active, mail goes to the real relay (and fails without SMTP credentials), and the client falls back to the legacy criteria filter.

### 2.3 Running API and client from the source

For debugging, run the database (and Mailpit) in Docker and the rest from the source: the API from `API/API.ProcureAccess` with `dotnet run`, the client from `CLIENT/CLIENT.ProcureAccess` with `npm install && npm start` (http://localhost:4200, its dev server forwards `/api` to `localhost:5000`). The exact commands, the environment variables `dotnet run` needs (connection string, Mailpit) and the manual API checks with `curl` are in `CLAUDE.md §5` and `docs/codebase/commands.md`.

The session warning (`SessionWarningService`) works under `npm start` too since S6-02 (TD-64); to see it without waiting 25 minutes, shorten `Session:IdleTimeout` for the API you run.

### 2.4 Tests and checks

The commands of every test level and of every CI check are in `CLAUDE.md §5` (everyday) and `docs/codebase/commands.md` (complete); CI runs them on every pull request (`TESTING §8.2`). Three things a newcomer trips over:

- **Integration tests need a running Docker**: Testcontainers starts `postgres:17-alpine`. The EF Core InMemory provider and SQLite are not used, on purpose (`TESTING §3.1`).
- **The E2E stack** (`npm run stack:up` in `e2e/`) uses the same host ports as the development stack: stop one before starting the other. It runs an in-memory database with `T.1`, the test directory (§2.2), the E2E users and organisation, Mailpit and relaxed rate limits (`docker-compose.e2e.yml`). E2E tests only read the seeded entries; a test that publishes builds its own. Its API runs in the environment **`E2E`** (S8-04), whatever `.env` says: no sample-data rebuild, no Swagger, no `appsettings.Development.json`, and the default public addresses are refused as in a deployment, so the override sets its own (§3.1). The database lives as long as the stack; if the API restarts within it, the seeded users and organisation are completed again (an account a test deleted is created anew).
- **Chromium and Firefox run locally; WebKit and mobile Safari in CI** unless the host has WebKit's libraries. CI is the authority for E2E.

---

## 3. Configuration and secrets

The API reads `appsettings.json`, then `appsettings.<Environment>.json`, then environment variables (`Section__Key` for `Section:Key`). The rules — secrets only from the environment, 🔧 values only from configuration, the client without runtime configuration — are `ARCHITECTURE §9.7`; the 🔧 values themselves are confirmed defaults of `SPEC` (SD23 and the rows of the requirements). **The repository is public: no secret is ever committed**; `.env` is git-ignored.

### 3.1 What a deployment sets

`docker-compose.yml` reads `.env` (or the hosting platform's environment) and passes these to the containers:

| Variable (`.env`) | Setting in the API | Required | Meaning |
|---|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | – | – | `Production` when unset. `Development` only on a local machine: it rebuilds the sample data (§2.2) and opens Swagger. `RebuildDatabase` never runs outside `Development` (SEC-06) |
| `DB_HOST`, `DB_NAME`, `DB_USER`, `DB_PASSWORD`, `DB_PORT_INNER` | `ConnectionStrings:ProcureAccess` | yes | `DB_PASSWORD` letters and digits only (it is substituted into the connection string); rotating it: `.env.example`. `DB_NAME` also selects a restored database (§7.4) |
| `DB_PORT_OUTER` | – | – | Host port of the database, bound to `127.0.0.1` only |
| `DATA_PROTECTION_CERTIFICATE`, `DATA_PROTECTION_PREVIOUS_CERTIFICATE` | `DataProtection:Certificate`, `:PreviousCertificate` | yes, outside `Development` and `E2E` | Encrypts the key ring; the API does not start without it. Creating, keeping and rotating it: §7.6 |
| `SMTP_USERNAME`, `SMTP_PASSWORD` | `Email:Smtp:Username`, `:Password` | yes, outside `Development` and `E2E` | The relay's sign-in. Lettermint: the username is the literal word `lettermint`, the password the project's API token, and SMTP must be switched on for the project. The API does not start without them |
| `SMTP_HOST`, `SMTP_PORT` | `Email:Smtp:Host`, `:Port` | – | The relay, for the API and the `watch` service alike (S8-02): `smtp.lettermint.co` and `587` when unset, the defaults of `appsettings.json`. Both connect with STARTTLS (`Email:Smtp:Security`) |
| `SAMPLE_USER_PASSWORD` | `SampleData:UserPassword` | – | `Development` only, at least 12 characters (§2.2) |
| `CONCURRENCY_ETAG_EPOCH` | `Concurrency:ETagEpoch` | – | 🔧 1. Raised by one after every restore, never lowered (§7.4) |
| `COMPOSE_PROFILES`, `BACKUP_DIR`, `BACKUP_RETENTION_DAYS`, `BACKUP_TIME_UTC`, `BACKUP_MIN_ROW_PERCENT`, `BACKUP_OFFSITE` | – (the `backup` service) | on staging and production | §7.2 |
| `OFFSITE_S3_URL`, `OFFSITE_S3_REGION`, `OFFSITE_S3_ACCESS_KEY`, `OFFSITE_S3_SECRET_KEY` | – (the `backup` service) | on staging and production | The off-host bucket (§7.2). The key pair is a secret |
| `ALERT_EMAIL_TO` | – (the `watch` service) | on staging and production | Who gets the alerts (§6.3). The service also reads `SMTP_HOST`, `SMTP_PORT`, `SMTP_USERNAME`, `SMTP_PASSWORD`, `EMAIL_FROM` and `APP_BASE_URL` |
| `APP_BASE_URL` | `App:BaseUrl` | **yes, outside `Development`** | The address users open: the links in every e-mail (confirmation, reset, invitation) start with it. **Must be the deployment's HTTPS origin.** Default `http://procureaccess.tech:4200` |
| `EMAIL_FROM` | `Email:From` | **yes, outside `Development`** | Sender of every e-mail; its domain needs SPF and DKIM at the relay (`SPEC §7.6`). Default `noreply@procureaccess.tech` |
| `EMAIL_DISPLAY_NAME` | `Email:DisplayName` | – | Name shown beside the sender. Default `ProcureAccess` |
| `MODERATION_NOTIFICATION_ADDRESS` | `Moderation:NotificationAddress` | – (recommended once reporting is open) | 🔧 The mailbox that gets one e-mail when an entry of the directory is reported for the first time (`SPEC` R-MOD-05, O-45; §5.4). Empty by default: no e-mail is sent and the moderators have to open „Meldungen“ themselves. A value that is not exactly one e-mail address stops the API at start |
| `MODERATION_CONTACT_ADDRESS` | `Moderation:ContactAddress` | – (recommended before moderators decide) | 🔧 The address the e-mail of a moderator's decision names to the author of an entry as the one to write to (`SPEC` R-MOD-10, R-MOD-13, O-45; §5.4). Empty by default: the e-mail names no address. A value that is not exactly one e-mail address stops the API at start |
| `EXPORT_TOOL_URL` | `Export:ToolUrl` | – | The link to the tool in exported files. Default `https://procureaccess.de` |
| `PROBLEM_TYPES_BASE_URI` | `ProblemTypes:BaseUri` | – | The start of the `type` of every error answer (`ARCHITECTURE §7.1`): an identifier nobody opens. Keep it the same in every environment. Default `https://procureaccess.de` |

**The public address of a deployment (S7-09).** The last five rows name it. Their defaults are those of `appsettings.json` and suit no deployment, so **outside `Development` the API does not start while `App:BaseUrl` or `Email:From` still holds its default** (`E2E` included since S8-04) — the message names the setting and the variable — and `App:BaseUrl` must be an absolute http(s) address in every environment. The other three are not refused: check `EXPORT_TOOL_URL` by hand before the first export of a deployment. The development and E2E overrides set `App__BaseUrl` to `http://localhost:4200` themselves; the E2E override also sets its own sender `e2e-noreply@example.invalid`, because the E2E stack runs in `E2E` (§2.4). The one-off commands of §5 (`docker compose run --rm api roles …`, `… catalog …`) get the same variables from compose; `roles` goes through the check of `App:BaseUrl` as well.

**A new setting a deployment must set** needs its line in `api.environment` of `docker-compose.yml` and in `.env.example`: compose hands the API only the variables listed there, and a variable set on the platform but not listed never reaches the container.

### 3.2 Settings that are not secret

Everything else lives in `API/API.ProcureAccess/appsettings.json`, grouped by section and validated at start (a wrong value stops the API with the key in the message): session limits (`Session`), password, token and lockout rules (`Account`), invitations (`Organizations`), rate limits (`RateLimits`, values in `SPEC §7.3`), share links (`ShareLinks`), the weight range (`Configurator`), the product name search of the directory (`Directory:Identity`: `NameSimilarity` 0.3 – 1, `MaxMatches` 1 – 50; §4.3), from which age a directory entry carries the staleness note (`Directory:Entries:StaleAfterMonths`, 18, whole months 1 – 120; an owner decision, 🔧), how long a browser or a shared cache may show the public product page, its entries and an entry without asking (`Directory:Entries:CacheAge`, `00:05:00`, whole seconds from `00:00:00` to `01:00:00`; owner decision O-S8-4, 🔧 — a withdrawn entry and the deleted content of a withdrawn experience report can stay visible to anonymous readers for that long, and a product can stay in the search for up to an hour; a cache in front of the API must honour `Cache-Control` and must not extend it), the version of the consent text of an experience report (`Directory:Contribution:ConsentTextVersion`, `2026-1`, at most 32 characters; 🔧 — a report is stored only with this version, so whoever changes the wording `contribute.report.consent` changes this value and the client's constant in the same release, and a browser tab that still shows the older text is asked to load the form again), how many test evidences one vendor publication may carry (`Directory:VendorPublication:MaxTestEvidences`, 20, a whole number from 1; 🔧 — more are refused, and S55 offers no further evidence at the limit), the working days within which a product request is usually reviewed, as the confirmation of the request says (`Directory:ProductRequests:ReviewWorkingDays`, 5, whole days 1 – 60; 🔧), log level and retention (`AppLoggingSettings`, §6.2), health (`Health`), the proxy hop count (`ForwardedHeaders:ForwardLimit`, §4.3), the SMTP security and timeout (`Email:Smtp`; host and port come from `SMTP_HOST` and `SMTP_PORT` in a compose deployment, above), and the one time zone of the application (`App:TimeZone`, `Europe/Berlin`). That zone decides every calendar day the API names or checks — the date in the export file names and on the „Info“ sheet, the expiry days of share links, „today“ for the date of a test evidence — while every stored time stays UTC; the server needs tzdata (the API image has it). It replaced `ShareLinks:TimeZone` and `Workspace:TimeZone` in S7-16: the API (and the `catalog` and `roles` commands) does not start while either is still set, also through `ShareLinks__TimeZone` or `Workspace__TimeZone`; remove it. The default needs no variable; a deployment whose zone must differ (an owner decision, 🔧) changes `App:TimeZone` in `appsettings.json` or adds `App__TimeZone` to the API's `environment` in the compose file, which passes only the variables it lists. The browser shows the dates of the server in the same zone: it reads the zone from `GET /api/v1/settings` (public, cached for an hour), so after a change an anonymous visitor may see the old zone's days for up to an hour (S8-07). A duration — a lifetime, timeout, interval, delay or window, also set through an environment variable such as `Email__Smtp__Timeout` — is written `hh:mm:ss` or `d.hh:mm:ss` (`00:00:15`, `1.00:00:00`); any other form stops the start, also a bare number such as `15`, which .NET would otherwise read as 15 days. A value marked 🔧 in SPEC is a confirmed default: change it in configuration, not in code, and only with the owner's decision (`CLAUDE.md §6.6`).

The client has **no runtime configuration**: its few settings are build-time values in `src/environments/environment*.ts`, the same image everywhere. Some copy a server value and must stay in step with it (`passwordMinLength` ↔ `Account:Password:MinLength`, `lockout` ↔ `Account:Lockout:*`; `CLAUDE.md §3`).

### 3.3 Values that are placeholders until a decision

`node scripts/check-release-config.mjs https://<public address>` refuses a production release while a 🔧 placeholder is set: today the channel of „Kriterium vorschlagen“ in `environment.prod.ts` (open decision O-6) and the legal pages under `CLIENT/CLIENT.ProcureAccess/content/legal/` while they carry their placeholder marker. It also refuses the public address of the release — the `APP_BASE_URL` of the production host (§3.1) — when it is missing, is the default `App:BaseUrl` of `appsettings.json`, has a host reserved for examples (`.example`, `.invalid`, `.test`, `localhost`, `example.com` …, as the `https://procureaccess.example` of `.env.example`) or is not an absolute https address. Every reason is one `::error` line; the exit code is 1 while any is left. It is not part of the CI of pull requests (only its self-test is, stage 1): it runs before every production release, through the workflow *Release check* (§4.2) or by hand (`ARCHITECTURE §9.7`). **Until O-6 and the texts of WERTE.IT are in, it fails by design**; the first run of the workflow (2026-12-03, S7-14) named five reasons — the channel, the three legal pages and the missing address.

---

## 4. Deployment

### 4.1 Shape

One host, `docker compose`, the three services of §1 plus the nightly `backup` service (§7.2), a reverse proxy with TLS in front — `ARCHITECTURE §10.1` and `§10.2` (environments). Staging is deployed with Dokploy, which runs `docker-compose.yml` and attaches the services to its network `dokploy-network`; that is why the compose file declares the network as external. Another host with Docker Compose works the same way. Staging is deployed from GitHub by a workflow started by hand (§4.4); it was first deployed this way on 2026-12-02, on an empty database, and the preconditions of TECH_DEBT TD-28 (issue #236) were checked then (`docs/sprints/sprint_07/S7-10_staging_from_ci.md` §6).

### 4.2 A release step by step

1. CI on `main` is green (`TESTING §8.2`), and for production the workflow **Release check** passes on that commit: Actions → *Release check* → *Run workflow* on `main`, or `gh workflow run release-check.yml --ref main`. It deploys nothing. Its job *Release configuration* runs `scripts/check-release-config.mjs` (§3.3) with the repository variable `PRODUCTION_URL` (Settings → Secrets and variables → Actions → *Variables*; set it with `gh variable set PRODUCTION_URL --body https://<public address>`): the public address of production, `https://…`, equal to `APP_BASE_URL` of the production host's `.env` — the workflow cannot read that file, so whoever releases keeps the two equal. It is not a secret. Its job *Production images* builds the four images of the production host from the commit (`docker compose --env-file .env.example --profile backup build`: `api`, `client`, `backup`, `watch`) without starting or pushing them, so a broken Dockerfile shows before the host builds. Each reason of a failure is an annotation of the run. Without the workflow: `node scripts/check-release-config.mjs https://<public address>` on a checkout of the commit.
2. The `.env` of the host (or the platform's environment) has every required value of §3.1, among them `APP_BASE_URL` and `EMAIL_FROM`; without them the API stops at its start.
3. `docker compose up -d --build` builds the API and client images from the checkout and starts them. The API image ships the catalog release folders (`catalog/releases/`) and the licence notices (`/app/THIRD-PARTY-NOTICES.txt`); the client image ships `/3rdpartylicenses.txt`. The licences of the base images' OS packages are stated in `docs/BASE_IMAGES.md`; a changed image tag fails CI stage 1 until that file is updated.
4. **The API applies every pending migration at its start**: first the legacy context, then each module (`ARCHITECTURE §10.5`, ADR-014 rule 3). A failing migration stops the API. Before a release that brings a migration, take a backup (`docker compose run --rm backup sh /opt/backup/backup.sh`, §7.3). Migrating at start is safe **only with a single API instance**; the log-retention job (§6.2) and the backup assume one instance as well.
5. If the release brings a new catalog release: import and activate it (§5.1).
6. Check: `node scripts/smoke-deployment.mjs https://<public address> --expected-release <version>` passes — `/health/ready` answers `200 Healthy` (§6.1), the catalog names the active release, and the sign-in page renders in a headless Chrome (it needs `npm ci` in `e2e/` and a Chrome on the machine). Without `--expected-release` it expects that **no** release is active, as on a deployment before its first catalog release. With an active release also `node scripts/check-client-proxy.mjs https://<public address>` (health route, and no proxy in front weakens the ETags, §4.3; it needs a catalog answer as its sample). Then sign in. The staging workflow runs both checks itself (§4.4).

**Rolling back** a release means starting the previous images. A migration of the new release stays applied: EF migrations are not reverted automatically, and an older API image may not run against a newer schema. When a release with a migration has to be undone, restore the backup taken in step 4 (§7.4).

### 4.3 What the database server and the network must allow

- **The application's database user creates schemas and objects.** The migrations create one schema per module and the ICU collation `public.identity_case_insensitive` (case-insensitive unique contributor names). With the compose stack the user is the server's superuser. On a managed PostgreSQL, the user must own the database or have `CREATE` on it **and** `CREATE` on the schema `public` (`GRANT CREATE ON SCHEMA public TO <user>;` — PostgreSQL 15 and later no longer grant it to everyone). Without it the first migration of IdentityAccess fails.
- **The database has the extension `pg_trgm`** (S7-23): the product directory compares product names with it. A Directory migration runs `CREATE EXTENSION IF NOT EXISTS pg_trgm` and creates a trigram index on `directory."SoftwareProducts"`; a second migration (S7-25) adds one for the directory search, which needs nothing more of the server. `pg_trgm` is a contrib module that ships with PostgreSQL (the `postgres:17-alpine` image has it; on a self-installed server it is the package `postgresql-contrib`) and it is *trusted*: the owner of the database, or a user with `CREATE` on the database, may create it — no superuser needed, and the compose stack needs nothing. On a managed PostgreSQL the extension may have to be allowed first (a provider's allow-list of extensions), or an administrator creates it once in the application's database before the first start (`CREATE EXTENSION pg_trgm;`); the migration then leaves it as it is. Without it the API stops at the start with the failed Directory migration (`extension "pg_trgm" is not available` or `permission denied to create extension`). A dump contains the extension, so the user who restores (§7.4) needs the same right. Leave the server setting `pg_trgm.similarity_threshold` at its default 0.3: the search asks the index with it and then applies `Directory:Identity:NameSimilarity` (§3.2); a server value above that setting hides matches.
- **Only the reverse proxy is public.** The compose file binds the database port (5432), the API (5000) and the client (4200) to `127.0.0.1` (S7-09): they answer on the host itself — for a check with `curl`, or through an SSH tunnel — and nowhere else. A host firewall would not have closed them: Docker's port publishing bypasses tools such as ufw. **The reverse proxy must reach the client over the compose network** (`dokploy-network`, service `client`, port 80), not over the host port; a proxy that runs outside Docker on the same host can use `127.0.0.1:4200`. Never publish the API port wider: the API trusts `X-Forwarded-For` only from private networks and for at most `ForwardedHeaders:ForwardLimit` hops (🔧 2: Traefik → nginx → API), and a caller that reached the API port directly could choose its own rate-limit counter.
- **The proxy routes to the client only** (S7-10): one domain, to the service `client` on port 80. No domain or path of the proxy points at the API (`api:8080`): the client's nginx forwards `/api/` and the two health paths itself. A route past nginx has one proxy less than `ForwardedHeaders:ForwardLimit` counts, so a caller could again choose its rate-limit counter through `X-Forwarded-For`, and it bypasses the masked access log and the uncompressed `/api/` of nginx.
- **The proxy writes no access log**, or one without the request path and the referrer: the token of a share link is part of its path (`/geteilt/<token>`, `/api/v1/shared/<token>`), and Traefik cannot mask a part of a path as the client's nginx does (§6.2). With Dokploy: no `accessLog` section in `/etc/dokploy/traefik/traefik.yml` and the *Requests* feature off.
- **The proxy must not rewrite `/api/` answers** in a way that weakens their ETags: compression turns a strong tag into a weak one, the API accepts only the strong tag in `If-Match`, and every change would answer 409 (`ARCHITECTURE §7.1`). The client image's nginx leaves `/api/` uncompressed; switch compression off for `/api/` in a proxy in front as well (Traefik: no `compress` middleware on the route). `node scripts/check-client-proxy.mjs https://<public address>` tells: it asks for a compressed answer and fails when it gets one or when the ETag is weak.
- **Outbound SMTP** to the relay on port 587 with STARTTLS (`Email:Smtp`).

### 4.4 Staging from GitHub

Staging (`https://procureaccess.tech`) is deployed by the workflow `.github/workflows/deploy-staging.yml` (S7-10; owner decision O-S7-6). It runs **only when somebody starts it**: Actions → *Deploy staging* → *Run workflow* on `main`, or `gh workflow run deploy-staging.yml --ref main`. A merge deploys nothing.

What a run does, in order:

1. It refuses a branch other than `main` and a commit whose CI run on `main` is not green.
2. It calls the **deploy hook** of the staging service in Dokploy. Dokploy pulls `main`, runs `docker compose up -d --build` on the server and replaces the containers; the hook answers as soon as the deployment is queued.
3. It runs `scripts/smoke-deployment.mjs` against the public address: it waits until the old containers stop answering and the new ones answer (at most 25 minutes), then checks `/health/ready`, the catalog and the sign-in page (§4.2 step 6). With an expected release it also runs `scripts/check-client-proxy.mjs`.

| Input | Default | Meaning |
|---|---|---|
| `expected_release` | empty | The catalog release that must be active afterwards (e.g. `2026.1`). Empty: no release may be active — the state of staging until its first release is imported and activated (§5.1) |
| `wait_for_restart` | on | Wait for the containers to be replaced. Switch it off only when a run failed with „no restart within 25 minutes“ although Dokploy's deployment log shows a finished deployment. At the first deployment Dokploy replaced the containers also for the same commit again (the outage began about ten seconds after the hook), so the default fits a repeated run as well |

| Setting of the GitHub environment `staging` | Kind | Meaning |
|---|---|---|
| `STAGING_DEPLOY_HOOK_URL` | secret | The hook's address from Dokploy (the service's *Deployments* tab), `https://<Dokploy's address>/api/deploy/compose/<token>`. Whoever has it can start a deployment, nothing else. The workflow never prints it. Set it with `gh secret set STAGING_DEPLOY_HOOK_URL --env staging` and paste the address at the prompt. A copied or newly created service in Dokploy has its own address. If it leaked: create a new one in Dokploy (refresh the token) and set the secret again |
| `STAGING_URL` | variable | The public address, `https://…` without a slash at the end |

The environment allows only the branch `main`, so a workflow file changed on another branch cannot read the secret.

**What the workflow needs from Dokploy:** exactly one service runs this compose file on the host (it fixes the database container's name, the host ports and the domain, so a second service of the same file cannot start beside it); the name of Dokploy's own „environment“ that holds the service is only a label (on staging it is called *production*) and has nothing to do with `ASPNETCORE_ENVIRONMENT`. The service's provider is *Git* with the branch `main` (with Dokploy's GitHub app every push would deploy by itself), *Auto Deploy* is on (the hook is refused without it), and no watch paths are set. The hook's address is not registered as a webhook in the repository.

**What a green run does not prove:** which commit runs. Dokploy pulls the head of `main` when the hook arrives, and the smoke check sees only that the containers restarted and answer. Dokploy's deployment log names the commit; compare it after a release that matters.

**When a run fails:** the hook answered 301 „Branch Not Match“ (the service's branch is not `main`), 400 (Auto Deploy is off) or 404 (the secret is not the service's hook); „HTTP no answer (curl exit code …)“ — no HTTP answer came back, and `curl`'s exit code says why (#479; the step prints the code, never the address): **6** the host name was not found (a wrongly pasted secret names another host), **7** the connection was refused or the host is unreachable, **28** nothing answered within 60 seconds, although the hook answers within a second, also for an unknown token, **35** the TLS handshake failed, **60** the server's certificate is not trusted; any other code is in curl's list (`https://curl.se/libcurl/c/libcurl-errors.html`). At the first run, before the code was printed, a time limit was seen once; setting the secret again helped (the test below tells whether the hook itself answers); „no restart within 25 minutes“ — the build failed (Dokploy's deployment log) or no image changed; `/health/ready` not healthy — the API's log names the missing or refused setting (§3.1) and the API stopped. A failed run changes nothing by itself: the old containers keep running when the build fails, and a release that started but does not work is rolled back as in §4.2.

**Testing the hook by hand** without showing its address (it starts a real deployment when it works). `read -rs` waits silently for the pasted address:

```bash
read -rs HOOK
curl -sS -o /dev/null -w '%{http_code} after %{time_total} s\n' --max-time 180 -X POST -H 'Content-Type: application/json' -H 'X-GitHub-Event: push' -d '{"ref":"refs/heads/main"}' "$HOOK"; unset HOOK
```

`200` within a second is the hook's normal answer (`{"message":"Compose deployed successfully"}`, sent when the deployment is queued). Then run the smoke check by hand (§4.2 step 6).

**Commands „on the server“** in this document mean a shell on the host itself (SSH), not Dokploy's terminal of a container: a container sees neither `docker` nor `/etc/dokploy/`.

The settings of the server itself (environment variables, domains, the proxy's log) are §3.1 and §4.3; the list worked through at the first deployment is `docs/sprints/sprint_07/S7-10_staging_checklist.md`.

---

## 5. Catalog releases and platform roles

Both are command modes of the API host: the same binary, started with arguments instead of serving requests. In a compose deployment run them in a one-off container of the API image, which has the configuration of the running API: `docker compose run --rm api <command>`. From the source: `dotnet run -- <command>` in `API/API.ProcureAccess`. Exit codes: **0** done (also when nothing had to change), **1** refused (nothing written, every reason printed), **2** wrong usage. They never migrate the database; start the API once first.

### 5.1 Catalog releases

A catalog release is a reviewed folder `catalog/releases/<version>/` (JSON; format in `SPEC` SD20 and `docs/codebase/catalog.md`, S3-15). Stored releases never change; saved lists and workspace data are pinned to the release they were made with (`ARCHITECTURE` ADR-002).

```bash
docker compose run --rm api catalog import <version>     # validates the folder and stores it, inactive
docker compose run --rm api catalog activate <version>   # makes it the active release; the running API serves it from its next request
```

- The folders ship **in the API image**: a new or changed folder needs an image rebuild before `import`. From the source, set `Catalog__ReleasesPath=../../catalog/releases`.
- `import` refuses a folder with errors and lists each with file and JSON path. CI validates every folder on each pull request (stage 3).
- Two imports started at the same moment run one after the other (an advisory lock, S8-02): the second waits until the first has stored its release or failed, then checks its folder against what is stored now.
- `activate` refuses a release with a criterion without a catalog-default priority, or a test type without its procedure criterion.
- A criterion that replaces others names their keys in `supersedes`: one key for a rename, several for a merge; when several criteria of the folder name the same old key, that criterion is **split**. The old keys must be criteria of the release stored last. A criterion gets its successors once, with that import — a later release cannot add or change them. When a list is copied to the active release, a decision on a split criterion goes to every part.
- **`T.1` is a test release**, not a catalog: a handful of made-up criteria for the local stacks, the E2E tests and the integration tests. It lives under `tests/`, is seeded only in `Development` and `E2E` from a folder the development and E2E overrides mount, and never reaches staging or production (`ARCHITECTURE §9.7`).
- **`2026.1`**, the first real release, has its BIT inklusiv texts but not yet the project team's priorities (open decision O-1, `kriterienkatalog_2026_1_luecken_v*.md`). Import it only into a throwaway database until they are in its folder: `activate` would refuse it, and a stored release cannot be changed afterwards. While no release is active, the client uses the legacy criteria filter.

### 5.2 Platform roles

Three platform roles exist: `PlatformAdmin`, `CatalogEditor`, `Moderator` (`ARCHITECTURE §8.1`, `SPEC` R-ADM-03). There is no screen for them; users are named by e-mail address.

```bash
docker compose run --rm api roles list [<email>]
docker compose run --rm api roles grant <email> <role>
docker compose run --rm api roles revoke <email> <role>
```

A change takes effect with the user's **next request**, without a new sign-in: every signed-in request checks the session and reads the user's roles again (🔧 `Session:SecurityStampValidationInterval`, `00:00:00`). A revoked role is gone from a running session at once and the user stays signed in; a granted role is there the same way. If a deployment raises the interval, a change waits at most that long. A browser tab that is already open may show the old state until it is reloaded — the server decides every request by the current roles. Each grant and revoke is logged with the user id and the role, never with the address.

**Seeded role users (E2E stack only, S9-08):** the E2E stack (`docker-compose.e2e.yml`, environment `E2E`) creates `e2e-platform-admin@example.invalid` with `PlatformAdmin` and `e2e-moderator@example.invalid` with `Moderator` at every start, with the known test password of its E2E users, and grants a revoked role again. No other environment seeds them — not `Development` (the dev stack and the restore rehearsal), staging or production, whatever `TestUsers__Password` says; there a role is granted only with the command above. A deployment that lists one of these addresses with `roles list` was not seeded by the application: revoke the role and delete the account.

### 5.3 Product requests and the administration log

A user with the role `PlatformAdmin` (§5.2) decides the product requests users send from „Produkt vorschlagen“ (`SPEC` R-ADM-02, §8.29): accepting one creates the product and e-mails the requester the link to the experience report for it, rejecting one e-mails the reason. Since S8-23 this is the screen S81 „Produktvorschläge“ at `/verwaltung/produktvorschlaege`, reached from „Produktvorschläge“ in the menu „Konto“; the entry and the page show only for an account with the role (grant it with the `roles` command, §5.2; a running session sees it at its next page load, because the client reads the role from the session probe). The endpoints below `/api/v1/admin` stay usable directly with the session of that user and the antiforgery header. When a decision says `requesterNotified: false` (S81 shows „Die E-Mail an die vorschlagende Person konnte nicht gesendet werden.“), the decision stands but the e-mail was not sent (SMTP failure, or the account was deleted) — it is not sent again.

**Merging a duplicate product** (`SPEC` §8.31; on S81 „Produkte zusammenführen“ below the list): `POST /api/v1/admin/products/{id}/merge` with `{ "targetProductId": … }` marks the product `{id}` as a duplicate. Its entries are not changed; the directory shows them under the target, and the duplicate's address leads to the target. A merge cannot be undone — there is no endpoint for it, and setting `MergedIntoId` back by hand also needs the duplicates that followed it (see the log). After a merge a browser or proxy cache may show the old state of the search for up to an hour and of a product page for up to five minutes (🔧 `Directory:Entries:CacheAge`).

Every decision and every merge is stored with user and time in `directory."AdministrationLog"`. Rows are only added, never changed or deleted, and no screen or endpoint shows them. A row keeps the account id of its administrator also after that account was deleted (`SPEC` §8.13; open for the legal review). To read the newest:

```sql
SELECT "PerformedAt", "Action", "PerformedByUserId", "ProductIdentityRequestId", "SoftwareProductId", "TargetSoftwareProductId", "Reason"
FROM directory."AdministrationLog" ORDER BY "PerformedAt" DESC LIMIT 50;
```

`PerformedByUserId` is the account id of the administrator (`identity."Users"."Id"`). The table is part of the nightly dump (§7.1) like every other. Role grants and revokes are not in it: they stay in the application log (§5.2; TECH_DEBT TD-43).

---

### 5.4 Reports and moderation

Since S9-12 a signed-in user with a confirmed address can report an entry of the directory (`POST /api/v1/directory/entries/{id}/reports`, `SPEC` §8.33; the screens follow in sprint 09). A report is stored in `moderation."ContentReports"` and changes nothing anybody sees: the first open report only sets the entry's state to `Flagged`.

- **Who moderates.** Users with the role `Moderator` (§5.2: `roles grant <email> Moderator`). `PlatformAdmin` does not include it — grant both roles to a person who does both. They read the queue with `GET /api/v1/moderation/cases` (the screen „Meldungen“ follows).
- **How they learn of a case.** Set `MODERATION_NOTIFICATION_ADDRESS` (§3) to the mailbox of the moderation: it gets one e-mail when an entry gets its first open report — the kind of entry, the product and the link to the case, never the reason, the text or the reporter. Without the address nobody is told; a send that fails is logged as a warning („new moderation case … could not be sent“) and the report is stored all the same.
- **What a moderator does** (since S9-13a; the screens follow). `GET /api/v1/moderation/entries/{id}` is the case of any entry — its card, its reports, its log, the allowed actions. `POST /api/v1/moderation/entries/{id}/actions` with `{ action, reason }` begins the review (`beginReview`, no reason) or decides: `keep`, `restrict`, `withdraw` from a review, `reinstate` or `withdraw` from a restriction. A decision closes the open reports of the entry. A restricted entry is hidden from the public and stays with its author; a moderator's withdrawal is final and deletes nothing.
- **The e-mails of a decision.** The author gets one for a restriction, a withdrawal and a reinstatement, with the reason; every reporter of a closed report gets one with the outcome, never the reason. The texts are placeholders until the legal review (`SPEC` R-MOD-17). Set `MODERATION_CONTACT_ADDRESS` (§3) so the author's e-mail names whom to write to. An e-mail that cannot be sent is logged as a warning („about the decision on entry … could not be sent“) and never sent again; the decision stands, and the answer says so (`authorNotified`, `reportersNotified`).
- **The log cannot be changed.** Every action is one row of `moderation."ModerationActions"` with the moderator's account, the reason and the time. A trigger refuses every `UPDATE` and `DELETE` of a row, also from `psql`; do not disable it. A restore from a backup (§7) brings the trigger back with the table.
- **What is private.** The text of a report and the account of the reporter are in no public answer, no e-mail and no log line. It is shown only in the case of the entry, to moderators. Do not copy rows of `moderation."ContentReports"` or `moderation."ModerationActions"` into a ticket or a chat.
- **Limits.** 10 reports per day per user (`RateLimits:ContentReport`, 🔧 `SPEC` §7.3).

```sql
-- Open reports per entry, the oldest first (no text, no reporter)
SELECT "PublishedEntryId", count(*) AS open_reports, min("CreatedAt") AS first_report
FROM moderation."ContentReports" WHERE "State" = 'Open' GROUP BY "PublishedEntryId" ORDER BY first_report;
```

## 6. Logs and health

### 6.1 Health

| Endpoint | Answers |
|---|---|
| `/health/live` | 200 while the process serves requests; checks nothing else |
| `/health/ready` | 200 when the API reaches the database, 503 otherwise. At most 🔧 2 checks run at a time (`Health:ReadyConcurrentChecks`; a further call gets 429), each with a 🔧 5 s timeout (`Health:ReadyTimeout`) |

Both are reachable **at the public address** (S7-09): the client's nginx forwards exactly `/health/live` and `/health/ready` to the API and nothing else under `/health/`, so an uptime monitor outside the host can ask `https://<public address>/health/ready`. The body is only the status word (`Healthy`, `Unhealthy`); the cause of an unhealthy answer is in the API's log (§6.2), never in the answer. On the host the API also answers directly (`curl http://127.0.0.1:5000/health/ready`). A monitor should ask seldom (once a minute is enough) and treat 429 as "ask again", not as an outage: the limit of two checks at a time holds for all callers together, so anybody who asks often can make a monitor see 429 (§6.3). The backup service has its own health state (§7.3), and the `watch` service asks `/health/ready` on the host every five minutes and alerts by e-mail (§6.3). Design: `ARCHITECTURE §9.5`.

### 6.2 Logs

The API logs through Serilog to **the console** (`docker compose logs api`) and to **the table `logging."SeriLogs"`**. The minimum level is `AppLoggingSettings:General:RestrictedToMinimumLevel`, `Warning` by default, so information messages do not appear in either sink; lower it only to investigate, and only for a while. `LogRetentionJob` deletes rows older than 🔧 90 days (`AppLoggingSettings:Retention:RetentionDays`, `SPEC` SD24) at start and once a day.

```sql
-- the newest warnings and errors
SELECT "TimeStamp", "Level", "Message" FROM logging."SeriLogs" ORDER BY "TimeStamp" DESC LIMIT 50;
```

What the logs never contain, by design (`ARCHITECTURE §9.3`, §9.5): passwords, link tokens, the bodies of the anonymous export, and a user id together with a contributor-profile or entry id above `Debug`. The token of a share link is masked in every log property and in the client's nginx access log; nginx writes its error log only at `crit`. Keep it so when a log sink or a proxy log is added.

The log table is part of the backup (§7.1); its rows hold user ids and request paths, so a log export is personal data.

### 6.3 Alerts and known gaps

**The `watch` service** (S7-11, owner decision O-S7-7; `scripts/backup/watch.sh`) runs with the profile `backup` (§7.2) and sends an e-mail to `ALERT_EMAIL_TO` when something breaks and once more when it is well again — once per change, not every five minutes:

| Subject | When |
|---|---|
| `API not ready` / `API ready again` | `http://api:8080/health/ready`, asked on the compose network every five minutes, did not answer 200 three times in a row (a 429 counts as „ask again“, §6.1); again when it answers 200 |
| `Backup problem: refused` | The last backup was refused: far fewer rows than the previous dump (§7.3). Find out what emptied the database before anything else |
| `Backup problem: not-migrated` | The last backup found no tables of the application (not reported in the service's first hour, while a new deployment migrates) |
| `Backup problem: copy-failed` | The dump is on the host only: the off-host copy failed (§7.3) |
| `Backup problem: missing` | No dump younger than 25 hours: the backup service did not run (not reported in the service's first hour) |
| `Backup problem: failed-<n>` | The last backup ended with another exit status; its log names the cause |
| `Backup OK again` | The last run succeeded and a dump younger than 25 hours exists |

The mail goes through the relay the API uses (Lettermint): `SMTP_USERNAME`, `SMTP_PASSWORD` and `EMAIL_FROM` as for the API, the host and port from `SMTP_HOST` and `SMTP_PORT` (default `smtp.lettermint.co`, 587, STARTTLS required), the same variables compose passes to the API since S8-02, so the relay is named once. `ALERT_EMAIL_TO` takes one or more addresses separated by commas. Without a complete setting the service does not start, and `docker compose logs watch` names the missing variable. The text is English, like the logs; the subject names the deployment by `APP_BASE_URL`. A mail that could not be sent is tried again five minutes later. The service remembers what it last reported only while its container lives: after a deployment it reports a problem that still exists once more.

Test the way to the recipients after setting it up (it sends one mail):

```bash
echo "Test of the alert e-mail." | docker compose run --rm -T watch sh /opt/backup/alert.sh "Test alert"
```

**Known gaps:**

- **A host that is down alerts nobody:** the watch runs on the same host. Noticing that needs a monitor outside the host on `https://<public address>/health/live` (O-S7-7 chose e-mail from the host only; S7-11 protocol, open points).
- The public `/health/ready` has no limit per caller: the API runs at most 🔧 2 ready checks at a time and answers 429 beyond, whoever asks (S7-09 protocol, open point 1; issue #469). The watch asks on the host and treats 429 as „ask again“, so a caller from outside cannot make it alert.

Until the migrations have run, the PostgreSQL sink holds its events in memory (at most `AppLoggingSettings:PostgreSQL:QueueLimit`) and writes them afterwards, so the first start on an empty database stores every line of the start and leaves no `schema "logging" does not exist` in the database server's log (issue #437, S7-02). The errors `relation "…__EFMigrationsHistory" does not exist` that PostgreSQL logs at that start are EF Core asking whether a schema has migrations yet; they are expected.

---

## 7. Backup and restore

Requirement `R-ADM-04`; design in `ARCHITECTURE §10.4` and `ARCHITECTURE §7.1`; targets: RPO 24 h, RTO best-effort within one working day. The protocols of the tasks are `docs/sprints/sprint_06/S6-29_backup_restore.md` (backup, restore, rehearsal) and `docs/sprints/sprint_07/S7-11_backup_completion.md` (plausibility check, off-host copy, alert).

### 7.1 What is backed up

| What | How | Where it is kept |
|---|---|---|
| The whole database, every schema (with the key ring `identity."DataProtectionKeys"` and the log table) | `pg_dump` in custom format, every night, checked for plausibility (§7.3) | `BACKUP_DIR` on the host, one file `procureaccess-<UTC time>.dump`, mode 600, and its row count `….dump.rows`; **and** a copy of the dump in the off-host bucket (§7.2) |
| Key-ring certificate | once when created, again after each rotation (§7.6) | the project's password manager, **never** next to the dumps |
| File store | **nothing yet:** it is built with migration step 7, and that step must add it here (`ARCHITECTURE §10.4`) | – |

Each dump is kept for 🔧 14 days on both sides: on the host by the backup's retention, in the bucket by its lifecycle rule (SPEC SD26). There is no WAL archiving: a restore goes back to the last night (D1 (a)).

The dumps hold personal data (accounts, password hashes, workspace content, logs). Treat each copy like the production database. The copy travels over https only; in the bucket it is encrypted only by the provider, not before the upload (O-S7-7), so the provider is a processor of personal data.

### 7.2 Switching it on

The `backup` and `watch` services of `docker-compose.yml` are behind the compose profile `backup`, so the dev and E2E stacks never start them. Both use the image `scripts/backup/Dockerfile`: the database image plus curl. On staging and production set, in `.env` or the platform's environment:

| Variable | Default | Meaning |
|---|---|---|
| `COMPOSE_PROFILES` | – | `backup` switches both services on |
| `BACKUP_DIR` | `/var/backups/procureaccess` | Host folder of the dumps. Outside the checkout, because a deployment may replace the checkout |
| `BACKUP_RETENTION_DAYS` | 14 🔧 (SPEC SD26) | A dump older than this is removed after the next successful backup |
| `BACKUP_TIME_UTC` | `02:00` | Time of the nightly run, in UTC |
| `BACKUP_MIN_ROW_PERCENT` | 50 | A dump is refused when the database holds fewer rows (outside the log) than this share of the previous accepted dump (§7.3). An operations setting, not a 🔧 value |
| `BACKUP_OFFSITE` | `s3` | `off` keeps the dumps on the host only (the restore rehearsal); never on staging or production |
| `OFFSITE_S3_URL` | – | `https://<endpoint>/<bucket>`, optionally with a folder: `https://<endpoint>/<bucket>/staging`. Path style; only https is accepted |
| `OFFSITE_S3_REGION` | – | The region the endpoint signs for (e.g. `fsn1`, `eu-central-1`) |
| `OFFSITE_S3_ACCESS_KEY`, `OFFSITE_S3_SECRET_KEY` | – | The bucket's key pair; secrets |
| `ALERT_EMAIL_TO` | – | Recipients of the alerts (§6.3), separated by commas |
| `CONCURRENCY_ETAG_EPOCH` | 1 🔧 | Part of every ETag; raised after every restore (§7.4), never lowered |

At its start the service makes a backup when no dump is younger than a day. On a new database that comes before the API has created its tables: the run writes nothing then and is tried again every ten minutes, six times at most.

**The off-host bucket** (owner decision O-S7-7), set up once per environment by the owner:

1. An S3-compatible bucket at a provider **in the EU**, private, one per environment (or one folder per environment in `OFFSITE_S3_URL`). The dumps hold personal data: the provider needs a data processing agreement.
2. A **lifecycle rule** that deletes objects after 14 days (SD26), the same as on the host. The backup never deletes in the bucket.
3. A **key pair for this bucket only**. If the provider allows it, one that may only write (`PutObject`): a host that is taken over then cannot delete the copies. Keep the secret in the password manager and set it only in the platform's environment.
4. Set the four `OFFSITE_S3_*` variables, redeploy, and copy the newest dump once by hand to see that it works:

   ```bash
   docker compose run --rm backup sh /opt/backup/offsite.sh /backups/procureaccess-<UTC time>.dump
   ```

   „Copied off the host: …“ means the provider accepted it; check the object in the provider's console.

### 7.3 Checking it

```bash
docker compose ps backup watch              # backup „healthy“: a dump younger than 25 hours exists
docker compose logs --tail 20 backup        # „Backup written: …“, „Copied off the host: …“, or „Backup refused/failed …“
docker compose run --rm backup sh /opt/backup/backup.sh   # one backup now (also copied off the host)
```

A failed or refused run keeps every older dump, removes nothing and leaves no partial file under a dump's name; the `watch` service mails about it (§6.3). Every run writes its exit status to `BACKUP_DIR/.procureaccess-status`:

| Exit status | Meaning | What to do |
|---|---|---|
| 0 | Dump written and copied off the host | – |
| 2 | A setting is wrong; the log names it | Correct the variable, redeploy |
| 3 | Dump written, but the off-host copy failed (the log has curl's reason) | Fix the bucket setting or wait for the provider; then copy that dump again with `offsite.sh` (§7.2 step 4) |
| 4 | **Refused:** the database holds no rows, or fewer than `BACKUP_MIN_ROW_PERCENT` of the previous accepted dump (rows outside the log table, counted before the dump). The dump is kept as `….dump.rejected` and does not count as a backup | **Find out first what emptied the database**; the good dumps are untouched, and the retention removes nothing while runs are refused. Only if it was emptied on purpose (a reset): `docker compose run --rm -e BACKUP_ACCEPT_SMALLER=yes backup sh /opt/backup/backup.sh` once |
| 5 | The database has no tables of the application (not migrated); nothing written | Normal for a few minutes on a new deployment. Otherwise check `DB_NAME` and the API's log |
| other | `pg_dump`, `pg_restore` or `psql` failed | The log names the cause |

A refused dump goes with the retention like any other.

### 7.4 Restoring

A restore never writes into an existing database. It creates a new one, and the application moves to it by `DB_NAME`, so the old database stays available until the result has been checked.

> **Never start the API in `Development` on a restored database.** `appsettings.Development.json` sets `RebuildDatabase`, which deletes every user at the start (only `docker-compose.rehearsal.yml` switches it off). Staging and production are protected by SEC-06.

You need the dump **and** the key-ring certificate that belonged to the database at that time.

1. Stop the application, the nightly backup and the alerts: `docker compose stop api backup watch`. The application must not write to the old database, and the backup must not run against an empty new server (it would refuse it, and the watch would mail during the restore). Step 6 starts all three again.
2. If the database server itself was lost, start an empty one: `docker compose up -d db`. If the host was lost, `BACKUP_DIR` went with it: download the dump from the off-host bucket (the provider's console or any S3 client with the key pair) into the new host's `BACKUP_DIR`, mode 600.
3. Pick the dump: `ls -l "$BACKUP_DIR"`. Take the newest one **from before the damage**. A `….dump.rejected` was refused by the plausibility check (§7.3); each `….dump.rows` holds the row count of its dump, and a count much smaller than its neighbours' points to a database that was already damaged.
4. Restore it into a **new** name (lower-case letters, digits, underscores):

   ```bash
   docker compose run --rm backup sh /opt/backup/restore.sh \
     /backups/procureaccess-<UTC time>.dump procureaccess_restored_<yyyymmdd>
   ```

   The script stops without changing anything when the database exists. If the restore fails, it removes the incomplete new database.
5. In `.env` or the platform's environment:
   - `DB_NAME=procureaccess_restored_<yyyymmdd>`;
   - **`CONCURRENCY_ETAG_EPOCH` raised by one**, and kept there. A restore brings back older versions, so an ETag issued before it could match a restored version and overwrite a change without a conflict. The higher epoch makes every earlier tag stale (`ARCHITECTURE §7.1`, API-04);
   - `DATA_PROTECTION_CERTIFICATE` (and, if one was set at the time, `DATA_PROTECTION_PREVIOUS_CERTIFICATE`) with the values of that database (§7.6).
6. Start with an API image at least as new as the dump: `docker compose up -d`. The API applies any newer migrations at its start.
7. Check: `/health/ready` answers 200; sign in; open a project; the catalog shows the active release.
8. Tell the users what was lost: everything since the time of the dump.
9. Only when the result is confirmed, remove the old database, because it still holds personal data: `docker compose exec db dropdb -U "$DB_USER" <old name>`.

> **Deleted accounts come back (⚖️ open, for the legal review).** A dump holds the accounts as they were that night. An account deleted **after** the dump is in the restored database again, and nothing records the deletion so that it could be repeated. Until the legal review has decided how to handle this, note every restore and check with the person responsible for data protection before the application goes back online.

### 7.5 Rehearsing

```bash
node scripts/rehearse-restore.mjs
```

It needs Docker and openssl, takes a few minutes and is not part of CI. It runs on a throwaway stack (`docker-compose.rehearsal.yml`): own project name and network, no fixed host port, the database in memory, every secret generated for the run; the real `.env` is not read. So it can run beside the dev or E2E stack.

| # | The rehearsal checks |
|---|---|
| 1 | A source stack with an encrypted key ring, a user, an organisation and a project |
| 2 | A backup before the API has migrated the database is refused and writes nothing (S7-11) |
| 3 | A backup while the API runs; the retention removes the 15-day dump and keeps the 13-day one |
| 4 | A change after the backup, which must be lost |
| 5 | A backup of the source database with every table of the application emptied is refused, kept as `….dump.rejected`, the good dump untouched (S7-11) |
| 6 | The database server replaced by an empty one, the dump restored into a new database, every table present with the same row count (the log table is listed, not counted) |
| 7 | A second restore into that database is refused |
| 8 | The API on the restored database, ETag epoch 2, **seeders off**, so what it serves can only come from the dump |
| 9 | The session from before the backup still valid (restored key ring), sign-in with the password from the dump, the project in its state at the backup, the catalog release |
| 10 | ETags from before the restore answer 409; the new tag works |

| Date | Where | Result |
|---|---|---|
| 2026-11-23 | Local, throwaway stack (S6-29) | Passed, 14 of 14 steps |
| 2026-12-02 | Staging, first deployment (S7-10) | **Not a rehearsal, only the service:** Dokploy honours `COMPOSE_PROFILES=backup`, the `backup` container runs and wrote one dump with mode 600 to `BACKUP_DIR`. That dump is of the **empty** database (873 bytes, no table data): on a new database the catch-up at the container's start runs before the API has migrated. The first full dump is the one of the next night |
| – | Local (S7-11) | Not run: the disk of the development machine had no room for the API image. The plausibility check, the alert mail (STARTTLS) and the watch ran with the real tools on a throwaway database and mail server instead (S7-11 protocol §4); the two new steps run at the next rehearsal |
| – | Staging | **Still to do (S7-11b):** the steps of §7.4 on the real deployment with `CONCURRENCY_ETAG_EPOCH` raised, that a dump in `BACKUP_DIR` is still there after a later deployment, the first copy in the bucket and a test alert |

### 7.6 Key ring and certificate

*Taken over from S4-26 §6.*

ASP.NET Core Data Protection protects the session cookie, the antiforgery tokens and the e-mail links. Its key ring is the table `identity."DataProtectionKeys"` in the application database (IdentityAccess module, application name `ProcureAccess`). A new key is created every 90 days; old keys stay in the table, because payloads made with them must stay readable. Each key is stored as XML, encrypted with the key-ring certificate (`<encryptedSecret>`); the table alone is useless without it.

| Setting | Compose / `.env` | Meaning |
|---|---|---|
| `DataProtection:Certificate` | `DATA_PROTECTION_CERTIFICATE` | PFX with RSA private key, no password, base64 on one line. Encrypts new keys and reads them. Required outside `Development` and `E2E`: the API does not start without it |
| `DataProtection:PreviousCertificate` | `DATA_PROTECTION_PREVIOUS_CERTIFICATE` | Optional, only after a rotation: reads keys encrypted with the old certificate |

Local stacks and CI (`Development`) run without a certificate; their keys are stored in plain text and ASP.NET logs „No XML encryptor configured“.

**Create the certificate** on a trusted machine, not on the server:

```bash
openssl req -x509 -newkey rsa:3072 -sha256 -days 3650 -nodes -subj "/CN=ProcureAccess key ring" \
  -keyout keyring-key.pem -out keyring-cert.pem
openssl pkcs12 -export -inkey keyring-key.pem -in keyring-cert.pem -passout pass: -out keyring.pfx
base64 -w0 keyring.pfx        # the value of DATA_PROTECTION_CERTIFICATE
shred -u keyring-key.pem keyring-cert.pem
```

One certificate per environment (staging and production never share one). It is self-signed; its validity dates are not checked, so it keeps working after `-days`: rotate for other reasons, not because of the date. Store `keyring.pfx` (or the base64 value) in the password manager of the project, **not** next to the database backups, then set the value in the platform and redeploy.

**Backup.** The table is part of the nightly dump. The certificate is backed up once, when it is created, and again after each rotation, apart from the dumps: whoever holds both can read the keys; whoever holds only one cannot. After a rotation, keep the previous certificate as long as it is set in `DATA_PROTECTION_PREVIOUS_CERTIFICATE`.

**Restore without the right certificate.** The API still starts, but cannot read the old keys: it creates a new key, so outstanding e-mail links and all sessions end, and users request a new link or sign in again. No other data is lost. The same happens when the table is missing from the restore.

**Rotation**, when the certificate may have leaked or someone who had it leaves:

1. Create a new certificate.
2. Move the current value to `DATA_PROTECTION_PREVIOUS_CERTIFICATE`, set the new one as `DATA_PROTECTION_CERTIFICATE`, redeploy. New keys are encrypted with the new certificate; the keys of before stay readable through the previous one.
3. Keep the previous certificate for at least 100 days (the 90-day key lifetime plus the lifetime of the payloads made with the last old key), then remove the variable and redeploy.

Removing it earlier only makes data protected before the rotation unreadable (links, sessions); new data keeps working. After a leak, the faster and stricter way is to skip step 3: set only the new certificate, so every old key is unusable at once and everybody signs in again.

**One-off: delete the keys stored in plain text (O-S4-89).** A database that ran before S4-26 holds keys in plain text, and Data Protection keeps reading and using them: its current plain key stays the default key until it expires (up to 90 days), so setting the certificate alone encrypts nothing yet. Once the API runs with the certificate (staging; any kept database that should be protected), delete the plain keys and restart:

```sql
-- the plain keys (no <encryptedSecret>)
SELECT "Id", "FriendlyName" FROM identity."DataProtectionKeys" WHERE position('<encryptedSecret' IN "Xml") = 0;
DELETE FROM identity."DataProtectionKeys" WHERE position('<encryptedSecret' IN "Xml") = 0;
```

Restart the API right after the delete: it caches the key ring, and on the restart it finds no key and creates a new, encrypted one (check with the query above: no row left, one new row with `<encryptedSecret`). E-mail links sent before the deletion stop working once. Backups made before the deletion still hold the plain keys; they go with the backup retention.

---

## 8. Usage indicators (R-MET-02)

`SPEC §9.2` names the indicators of the PRD and their source; `SPEC §9.1` the only two usage events the application records, with a date and no personal reference (`ARCHITECTURE §5.7`, PRV-05). The queries below reproduce the indicators. **They return aggregates only** — counts per month, per dimension value or per criterion — and nothing that names a user, an organisation, a list or a product. They read every organisation's data, so run them as the operator, not through the application, and pass on only their result. No target values exist yet; the project team sets them after the first pilot.

Run them on the host, in a session that cannot write (the single quotes matter: the variables are the database container's own):

```bash
docker compose exec -T db sh -c 'PGOPTIONS="-c default_transaction_read_only=on" psql -U "$POSTGRES_USER" -d "$POSTGRES_DB"' < query.sql
```

Without `-T` and `< query.sql` the same command opens an interactive `psql`.

| Indicator (`SPEC §9.2`) | Query |
|---|---|
| Completed criteria configurations | §8.2 `completed-configurations` |
| Exports with and without account | §8.2 `exports` |
| Saved lists | §8.2 `saved-lists` |
| Workspace entries | §8.2 `workspace-entries` |
| Expert and pilot feedback on prioritisation (supporting data) | §8.2 `priority-overrides` |
| Published vs. private workspace entries | §8.2 `published-workspace-entries` |
| Growth of Kanal-1 and Kanal-2 entries | §8.2 `channel-growth` |
| Pilot procurements | recorded by hand by the project team; no query |

### 8.1 How the queries stay correct

Each query below is a `sql` block whose first line is `-- metric: <name>`. The integration test `MetricQueryTests` (`tests/ProcureAccess.Tests.Integration/Operations/`) reads exactly these blocks from this file, runs each in a read-only transaction against a database with known rows and compares the result. A renamed table or column therefore fails CI, not the next report. Whoever changes a query, adds one or renames a `-- metric:` line changes the test in the same pull request.

### 8.2 The queries

**Completed criteria configurations** — S11 shown for a complete selection, per month, anonymous and signed in (`CriteriaListShown`):

```sql
-- metric: completed-configurations
SELECT date_trunc('month', "OccurredOn")::date AS month,
       "Dimension1"                            AS audience,
       count(*)                                AS configurations
FROM analytics."UsageEvents"
WHERE "EventType" = 'CriteriaListShown'
GROUP BY 1, 2
ORDER BY 1, 2;
```

**Exports with and without account** — per month, by file format and by anonymous or signed in (`ExportCreated`):

```sql
-- metric: exports
SELECT date_trunc('month', "OccurredOn")::date AS month,
       "Dimension1"                            AS format,
       "Dimension2"                            AS audience,
       count(*)                                AS exports
FROM analytics."UsageEvents"
WHERE "EventType" = 'ExportCreated'
GROUP BY 1, 2, 3
ORDER BY 1, 2, 3;
```

The dates of both events are UTC days (`OccurredOn`), so a month is a UTC month.

**Saved lists** — the organisations' saved lists today; a project's own copy of a list is not a saved list and is not counted:

```sql
-- metric: saved-lists
SELECT count(*) AS saved_lists
FROM configurator."CriteriaConfigurations"
WHERE "ProcurementProjectId" IS NULL;
```

**Workspace entries** — candidate products in procurement projects today:

```sql
-- metric: workspace-entries
SELECT count(*) AS candidates
FROM workspace."CandidateProducts";
```

Both are counts at the time of the query: a deleted list or a removed candidate is gone. Run them on the same day each month to follow the trend.

**Published vs. private workspace entries** — candidate products in procurement projects today, and how many of them have an entry in the directory that is not withdrawn (Flow B, `ARCHITECTURE §4.4`); the others are private:

```sql
-- metric: published-workspace-entries
SELECT count(*)                              AS candidates,
       count(*) FILTER (WHERE published)     AS published,
       count(*) FILTER (WHERE NOT published) AS private
FROM (SELECT EXISTS (SELECT 1
                     FROM directory."PublishedEntries" e
                     WHERE e."SourceCandidateProductId" = c."Id"
                       AND e."State" <> 'Withdrawn') AS published
      FROM workspace."CandidateProducts" c) AS candidate;
```

A count at the time of the query, like the workspace entries above. An entry whose candidate was removed stays in the directory but no longer names the candidate (`SourceCandidateProductId` is cleared, S8-10b), so it is counted by `channel-growth` below and not here. A flagged, restricted or under-review entry (moderation, step 7) still counts as published.

**Growth of Kanal-1 and Kanal-2 entries** — entries by the UTC month of their first publication, by channel (`VendorOrAuditor` = Kanal 1 „Angaben der Anbieterseite“, `Independent` = Kanal 2 „Unabhängige Angaben“) and by origin (`VendorPublication` = Flow E, `WorkspacePublication` = Flow B, `DirectContribution` = experience reports, Flow D), with how many of them were withdrawn since:

```sql
-- metric: channel-growth
SELECT date_trunc('month', "FirstPublishedAt" AT TIME ZONE 'UTC')::date AS month,
       "Channel"                                                       AS channel,
       "OriginKind"                                                    AS origin,
       count(*)                                                        AS first_published,
       count(*) FILTER (WHERE "State" = 'Withdrawn')                   AS withdrawn_since
FROM directory."PublishedEntries"
GROUP BY 1, 2, 3
ORDER BY 1, 2, 3;
```

An update is a new version of the same entry (`ARCHITECTURE §5.5`) and does not count again; a publication after a withdrawal is a new entry and does. Entries of the test directory (§2.2) exist only in `Development` and `E2E`, never on staging or production.

**Prioritisation in saved lists** — per criterion: in how many saved lists it appears, how often the priority level was changed from the recommended one, how often a weight was set, how often it was excluded. It supports the experts' and pilots' feedback on the recommended priorities; it is not a verdict on a criterion or a product:

```sql
-- metric: priority-overrides
SELECT c."Key"                                                    AS criterion,
       count(*)                                                   AS in_saved_lists,
       count(*) FILTER (WHERE cc."OverrideLevel" IS NOT NULL)     AS level_changed,
       count(*) FILTER (WHERE cc."OverrideWeight" IS NOT NULL)    AS weight_set,
       count(*) FILTER (WHERE NOT cc."IsIncluded")                AS excluded
FROM configurator."ConfigurationCriteria" cc
JOIN configurator."CriteriaConfigurations" l ON l."Id" = cc."ConfigurationId"
JOIN catalog."CriterionRevisions" r ON r."Id" = cc."CriterionRevisionId"
JOIN catalog."Criteria" c ON c."Id" = r."CriterionId"
WHERE l."ProcurementProjectId" IS NULL
GROUP BY c."Key"
ORDER BY c."Key";
```

A criterion is counted by its stable key (`Criterion.Key`), so lists of different catalog releases add up (`ARCHITECTURE` ADR-002). `ResolvedLevel` is the level the catalog recommended when the list was saved; `OverrideLevel` is set only when the user chose another one (a choice equal to the recommendation is stored as none). This query joins two module schemas; that is fine for an operator's read, while application code never does it (`CLAUDE.md §7`).

---

## 9. Where to read more

| Question | Document |
|---|---|
| What the product is and why | `docs/prd_procureaccess_werteit_v*.md` (German) |
| What exactly it must do | `docs/SPEC_v*.md` — requirements `R-<AREA>-nn`, limits, rate limits, open questions §13 |
| How it is built, and why | `docs/ARCHITECTURE_v*.md` — modules §4, domain §5, API §7, client §8, cross-cutting §9, operations §10, migration steps §12, ADRs |
| What the tests guarantee | `docs/TESTING_v*.md` — invariant catalogue §4, levels and tooling §2, §3, CI stages §8.2 |
| What each task built, and every command | `docs/codebase/` — `README.md` (index), `summary.md`, one file per area, `layout.md` and `layout-client.md` (repository layout), `commands.md` |
| The rules for changing code (also for AI assistants) | `CLAUDE.md` |
| Known debt and when it is paid | `docs/TECH_DEBT_v*.md` |
| What was decided in a task | `docs/sprints/sprint_NN/` — the sprint plan and one protocol per task |
| UI texts and behaviour | `docs/ux_copy_procureaccess_v*.md` (German), `docs/design_handoff_procureaccess_v1.md` |
| How the project works with AI assistance | `docs/ai_development_process.md` |

Documents carry their version in the file name; always read the highest one.
