<!--
SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.

SPDX-License-Identifier: MIT
-->

# S7-11 — Backup completion: empty-dump check, alert, off-host copy, staging rehearsal

> **Sprint:** 07, task S7-11 (ROADMAP GP.2d). **Issues:** #455 (`TECH_DEBT_v7.md` §3.2, TD-92; S6-29 open points 1 – 3, R2; S7-10 open point 8). **Requirements / invariants:** R-ADM-04; API-04 stays green; OPS-01 – OPS-04 unchanged; no invariant activated, no new TESTING version (operations scripts with their own self-test in CI stage 1, as S6-29).
> **Status:** **part a (repository) done** by Claude Code on 2026-12-02, in this pull request. **Part b (S7-11b), still to do:** the restore rehearsal on staging with the owner after the merge and a deployment (§5, open point 1), recorded in this file. **E2E left to CI:** another session used the local E2E stack, so it was not started; this change touches no client or API code. No EF migration, no UI string.
> **Scope:** the sprint row: a dump of an emptied database fails the run; an alert when the backup or the API is unhealthy; the off-host copy; the restore rehearsed on staging and recorded. Split proposed at the plan (as S7-10a/b), because staging runs only `main`: the repository part here, the rehearsal after the merge.
> **Owner decisions (O-S7-7, 2026-12-02):**
> - **Off-host target:** an S3-compatible bucket in the EU (e.g. Hetzner Object Storage) with its own key pair; retention by the bucket's lifecycle rule. The provider is chosen and set up by the owner in part b.
> - **Alert:** e-mail from the host through the existing relay (Lettermint) to an address the owner sets (`ALERT_EMAIL_TO`), when something breaks and when it is well again. No outside monitor: a host that is down alerts nobody (accepted).
> - **Plausibility rule:** a run fails when the database is not migrated, or when its rows outside the log fall below 50 % of the previous accepted dump; one run may pass on purpose with `BACKUP_ACCEPT_SMALLER=yes`.
> - **Tooling:** the Alpine package `curl` in an image `FROM postgres:17-alpine` (owner's OK for the new shipped package); the copy encrypted in transit only, at rest by the provider, no client-side encryption.

## 1. Starting point

- `scripts/backup/backup.sh` counted any dump `pg_restore --list` could read as a success, and its retention then removed dumps older than 14 days. A dump of an emptied database would have pushed out every good one after two weeks (S6-29 R2).
- On a new database the catch-up at the container's start runs before the API has migrated: staging's first dump (S7-10b, 2026-12-02) was the empty database, 873 bytes, and the health check counted it (S7-10 §6.3, open point 8).
- The dumps stayed in `BACKUP_DIR` on the host (S6-29 D3 (a)); nothing alerted anybody (`TECHNICAL.md` §6.3).
- The backup image (`postgres:17-alpine`) has no curl and no openssl: BusyBox `sendmail` cannot do STARTTLS without openssl, and nothing can sign an S3 request.
- Since S7-09 `/health/ready` is reachable at the public address, at most 🔧 2 ready checks at a time for all callers (#469 open).

## 2. Changes

| File | Change |
|---|---|
| `scripts/backup/backup.sh` | **Plausibility check** before the rename: one `psql` query counts the tables `__EFMigrationsHistory` and the rows of every other table outside the schema `logging`. None of the history tables → exit 5, nothing written. No row, or fewer than `BACKUP_MIN_ROW_PERCENT` (50) of the newest `….dump.rows` → the dump is kept as `….dump.rejected`, exit 4, no copy, no retention. `BACKUP_ACCEPT_SMALLER=yes` passes one run. An accepted dump gets `….dump.rows`, then the off-host copy (`BACKUP_OFFSITE=s3`, default; `off` for the rehearsal), then the retention, which also removes `.rows` and `.rejected`; a failed copy ends with exit 3 after the retention. Every exit status goes to `.procureaccess-status` (an `EXIT` trap, also for a wrong setting) |
| `scripts/backup/schedule.sh` | The catch-up at the start repeats a run that ended with 5 every `BACKUP_CATCH_UP_RETRY_SECONDS` (600), six times at most; the logged failure names the exit status |
| `scripts/backup/offsite.sh` (new) | PUT of one dump to `OFFSITE_S3_URL/<name>` with `curl --proto =https --aws-sigv4`, the key pair in a private config file, never listing or deleting |
| `scripts/backup/alert.sh` (new) | One plain-text mail through `SMTP_HOST:SMTP_PORT` with STARTTLS required, sign-in and recipients in a private config file, addresses checked (no header injection), subject `[APP_BASE_URL] …`; `--check` validates only |
| `scripts/backup/watch.sh` (new) | Main process of the new service `watch`: every five minutes `/health/ready` on the compose network (429 ignored, three other answers in a row = down) and the backup state (status file, age of the newest dump; `missing` and `not-migrated` not in the first hour); a mail per change of state, retried when it could not be sent; refuses to start without a complete mail setting |
| `scripts/backup/Dockerfile` (new) | `FROM postgres:17-alpine` + `apk add --no-cache curl`; the scripts stay mounted |
| `docker-compose.yml` | `backup` built from that image, with `BACKUP_MIN_ROW_PERCENT`, `BACKUP_OFFSITE`, `OFFSITE_S3_*`; new service `watch` (profile `backup`) with `ALERT_EMAIL_TO`, the relay settings, `APP_BASE_URL`, `BACKUP_DIR` read-only |
| `docker-compose.rehearsal.yml`, `scripts/rehearse-restore.mjs` | `BACKUP_OFFSITE=off`; two new steps: a backup before the migrations is refused (5), one of the source database with every application table emptied is refused (4) and leaves the good dump |
| `scripts/backup-restore.test.mjs` | 32 → 71 cases: fake `psql` answers the row query, fake `curl` records its config file and mails and answers the health check; the check, the copy, the alert, the watch and the catch-up retry |
| `.env.example` | The new variables |
| `docs/TECHNICAL.md` | §3.1 the variables; §6.1 the watch; §6.3 „Alerts and known gaps“ (subjects, relay, test mail); §7.1 – §7.5 the off-host copy and the bucket's setup (EU, lifecycle 14 days, write-only key, data processing agreement), the exit statuses and what to do, the restore from the bucket, `watch` stopped during a restore, the new rehearsal steps and the rows of this task |
| `docs/BASE_IMAGES.md` | The packages `apk add curl` adds and their licences |
| `docs/ARCHITECTURE_v112.md` | C200; §9.5 and §10.4 amended; v110 deleted (two newest kept) |
| `docs/CODEBASE_v1.md` | §2.0, §2.124, §3 layout, §4 commands |

**Why rows, not the file size:** the log table (`logging."SeriLogs"`) can make up most of a dump, so an emptied application beside a full log would still give a dump of almost the old size. The rows of the application, counted per table, fall to almost nothing.

**Deviation from the plan:** none in the shape. The full local rehearsal could not run (§4): the disk of the development machine had about 400 MB free, not enough for the API image.

## 3. Self-review (CLAUDE §6.7, §6.8; `/engineering:code-review`)

| # | Finding | Sorting |
|---|---|---|
| R1 | curl greeted the relay (`EHLO`) with the name of the temporary message file; a strict relay may refuse that (found with a real mail server, §4) | **Fixed:** the address carries the sender's domain as its path, which curl uses for `EHLO`; test adjusted |
| R2 | **Deployment order:** once this is deployed, `watch` does not start without `ALERT_EMAIL_TO` (Docker restarts it with growing pauses), and every nightly run ends with 3 (`copy-failed`) until `OFFSITE_S3_*` are set. Loud on purpose — a forgotten bucket must not pass silently — but it belongs to part b | **Owner, part b:** set the variables before or with the deployment (§5, open point 1) |
| R3 | A database that loses just under half of its rows every night passes every run: the comparison is with the newest accepted dump | **Won't fix:** the rule decided (O-S7-7). The row counts beside the dumps show such a trend (`TECHNICAL.md` §7.4 step 3) |
| R4 | The rows are counted a moment before `pg_dump`, in another session; a database emptied in those seconds would pass | **Won't fix:** a window of seconds for a plausibility check; counting inside the dump's snapshot needs `pg_export_snapshot` and a held session |
| R5 | A rejected dump is kept (personal data) until the retention | **As designed:** it might be a good dump the rule misjudged; it goes with the retention like any other and is mode 600 |
| R6 | The watch keeps its state in the container: after a deployment it reports a problem that still exists once more | **Won't fix:** one repeated mail per deployment; documented in `TECHNICAL.md` §6.3 |
| R7 | `SMTP_HOST`/`SMTP_PORT` of the watch copy `Email:Smtp:Host`/`:Port` of `appsettings.json` | **Won't fix now:** the API does not read these variables; the compose comment and §6.3 say to keep them in step. If the relay changes, both change (open point 4) |
| R8 | Security: no secret on a command line or in a log (config files with umask 077, `--proto` pinned to https/smtp, `--ssl-reqd`); recipient addresses are not logged; the watch reads `BACKUP_DIR` read-only | No finding |

The review found no correctness or security bug in the remaining code; recommendation: merge after CI.

## 4. Checks

| Check | Result |
|---|---|
| `node --test scripts/backup-restore.test.mjs` | 71 of 71 passed under bash (the machine's `sh`) and under BusyBox `ash` (`node:24.22.1-alpine`, no network), the shell of the image |
| **Real tools, throwaway** (own network `s711-check`, removed afterwards; nothing of the dev or E2E stack touched) | The built backup image against a PostgreSQL 17 in memory: not migrated → exit 5, nothing written; 40 users + 60 projects + 5 000 log rows → accepted, row count 100 (the log left out); both tables truncated → exit 4, `….dump.rejected`, the good dump kept; one row with `BACKUP_ACCEPT_SMALLER=yes` → accepted. `alert.sh` to a throwaway Mailpit with `--smtp-require-starttls` and sign-in: delivered, headers as intended, `EHLO` the sender's domain after R1. Four rounds of `watch.sh once` against an address answering 404: exactly one „API not ready“ mail, no backup mail in the first hour |
| S3 copy against a real provider | **Not run:** there is no bucket yet. The request shape is checked by the fake; the first real copy is part b |
| `node scripts/rehearse-restore.mjs` | **Not run:** about 400 MB free on the machine's disk, the API image does not fit. An accidental start early in the session (a mistyped command) was stopped and its throwaway project `procureaccess-rehearsal` removed (containers, network, image); it touched nothing else. The two new steps run at the next rehearsal; CI does not run it |
| `node scripts/check-base-images.mjs` (+ self-test) | passed: 7 images |
| `node scripts/check-invariants.mjs`, `check-figma-links.mjs`, `check-i18n.mjs` | passed |
| ESLint of `scripts/backup-restore.test.mjs`, `scripts/rehearse-restore.mjs` (`e2e/eslint.config.mjs`) | passed (with the main checkout's `e2e/node_modules`, linked for the run and removed) |
| `reuse lint-file` on every new and changed file | passed (in a worktree the full `reuse lint` cannot read `.gitignore`; CI runs it) |
| `docker compose --profile backup config` | valid |
| Build, .NET and client tests, **E2E** | not run: no .NET or client code changed. E2E left to CI (another session uses the local stack) |

## 5. Open points

1. **Part b (S7-11b), with the owner, after the merge:**
   1. Create the bucket (EU, private, lifecycle rule 14 days, a key pair for this bucket — write-only if the provider allows it), sign the provider's data processing agreement, set `OFFSITE_S3_URL`, `OFFSITE_S3_REGION`, `OFFSITE_S3_ACCESS_KEY`, `OFFSITE_S3_SECRET_KEY` and `ALERT_EMAIL_TO` in Dokploy **before** the deployment (R2).
   2. Deploy (`deploy-staging.yml`), then: `docker compose ps backup watch`; the test mail of `TECHNICAL.md` §6.3; one `offsite.sh` by hand and the object in the provider's console.
   3. That a dump in `BACKUP_DIR` is still there after this deployment.
   4. The restore of `TECHNICAL.md` §7.4 on staging into a new database with `CONCURRENCY_ETAG_EPOCH` raised to 2; a tag from before the restore answers 409 (API-04); `watch` mails during it only if it was not stopped.
   5. Record it in this file and in the table of `TECHNICAL.md` §7.5, then close #455 and tick GP.2d.
2. **The local rehearsal with the two new steps** when the machine has disk space (about 2 GB for the API image), or in a session on another machine.
3. **A host that is down alerts nobody** (O-S7-7: e-mail from the host only). A free monitor outside the host on `/health/live` would close it; it sends the public address to a third party. Not proposed as an issue unless the owner wants it.
4. **The relay's host and port are written twice** (R7): `appsettings.json` for the API, `SMTP_HOST`/`SMTP_PORT` for the watch. Optional follow-up: let compose pass `Email__Smtp__Host`/`__Port` to the API from the same variables (a change of the API's configuration surface, its own small task).
5. **#469** (limit per caller on the public `/health/ready`) stays open: the watch asks on the host and ignores 429, so the alert is not affected, but an outside monitor would be.
6. **Documents for the sprint close-out:** TECH_DEBT v8 can mark the repository part of TD-92 done (the rehearsal after part b); ROADMAP GP.2d after part b; the headers of SPEC and TESTING still name an older ARCHITECTURE (as noted in S7-10 open point 7).
