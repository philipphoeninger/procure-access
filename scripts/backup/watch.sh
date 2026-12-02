#!/bin/sh
# SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
#
# SPDX-License-Identifier: MIT

# The main process of the `watch` compose service (R-ADM-04; S7-11, owner decision O-S7-7): every
# WATCH_INTERVAL_SECONDS it asks the API whether it is ready and looks at the nightly backup, and it
# sends an e-mail (alert.sh) when one of them breaks and when it is well again — once per change,
# not every round. It runs on the same host as the API: when the whole host is down, nothing alerts.
#
#   watch.sh          runs the watch
#   watch.sh once     one round, then stops (self-test, or a check by hand)
#
#   WATCH_API_URL           the readiness endpoint (default http://api:8080/health/ready)
#   WATCH_INTERVAL_SECONDS  seconds between two rounds (default 300)
#   WATCH_STATE_DIR         what the last round saw (default /tmp/procureaccess-watch)
#   BACKUP_PATH             folder of the dumps (default /backups), read only
#
# The API counts as not ready after three answers in a row that are neither 200 nor 429 (429: the
# ready checks of all callers are at their limit, docs/TECHNICAL.md §6.1; ask again). The backup
# counts as broken when its last run failed (.procureaccess-status, written by backup.sh) or when no
# dump is younger than 25 hours; in the first hour after the start, a missing dump or a database not
# migrated yet are not reported, because the backup service is still catching up.
set -eu

script_dir=$(dirname -- "$0")
backup_path=${BACKUP_PATH:-/backups}
api_url=${WATCH_API_URL:-http://api:8080/health/ready}
interval=${WATCH_INTERVAL_SECONDS:-300}
state_dir=${WATCH_STATE_DIR:-/tmp/procureaccess-watch}
failures_before_alert=3
start_grace_seconds=3600

case $interval in
  '' | 0* | *[!0-9]*)
    echo "WATCH_INTERVAL_SECONDS must be a whole number of seconds, at least 1." >&2
    exit 2
    ;;
esac

mkdir -p -- "$state_dir"
if [ ! -f "$state_dir/started" ]; then
  date -u +%s > "$state_dir/started"
fi

read_state() {
  if [ -f "$state_dir/$1" ]; then cat -- "$state_dir/$1"; else printf '%s\n' "$2"; fi
}
write_state() {
  printf '%s\n' "$2" > "$state_dir/$1"
}

# Sends the e-mail (body from standard input) and only then records the new state, so a mail that
# could not be sent is tried again in the next round.
report() {
  key=$1
  new=$2
  subject=$3
  if sh "$script_dir/alert.sh" "$subject"; then
    write_state "$key" "$new"
  fi
}

check_api() {
  # 000 when nothing answered within the time.
  code=$(curl --silent --output /dev/null --write-out '%{http_code}' --max-time 10 "$api_url") || true
  old=$(read_state api ok)
  case $code in
    200)
      write_state api-failures 0
      new=ok
      ;;
    429)
      return 0
      ;;
    *)
      failures=$(($(read_state api-failures 0) + 1))
      write_state api-failures "$failures"
      if [ "$failures" -lt "$failures_before_alert" ]; then
        return 0
      fi
      new=down
      ;;
  esac
  if [ "$new" = "$old" ]; then
    return 0
  fi
  if [ "$new" = down ]; then
    report api down "API not ready" <<EOF
The API's readiness check $api_url did not answer 200 in $failures checks in a row, $interval seconds apart; the last answer was $code (000: no answer).

On the host: docker compose ps; docker compose logs --tail 100 api. The API's log names the cause (docs/TECHNICAL.md §6).
EOF
  else
    report api ok "API ready again" <<EOF
The API's readiness check $api_url answers 200 again.
EOF
  fi
}

# One word for the state of the backup: ok, or what is wrong.
backup_state() {
  if [ -f "$backup_path/.procureaccess-status" ]; then
    code=$(cut -d ' ' -f 1 < "$backup_path/.procureaccess-status")
    case $code in
      0) ;;
      3) echo copy-failed; return ;;
      4) echo refused; return ;;
      5) echo not-migrated; return ;;
      *) echo "failed-$code"; return ;;
    esac
  fi
  if find "$backup_path" -maxdepth 1 -type f -name 'procureaccess-*.dump' -mmin -1500 | grep -q .; then
    echo ok
  else
    echo missing
  fi
}

describe_backup() {
  case $1 in
    copy-failed) echo "The newest dump is on the host only: its off-host copy failed. The backup's log names the cause; copy it again with offsite.sh (docs/TECHNICAL.md §7.3)." ;;
    refused) echo "The newest dump was refused: the database holds far fewer rows than at the previous accepted dump. Nothing was removed. If the database was emptied on purpose, run one backup with BACKUP_ACCEPT_SMALLER=yes (docs/TECHNICAL.md §7.3); otherwise find out what emptied it before anything else." ;;
    not-migrated) echo "The last backup found no tables of the application in the database, and wrote nothing (docs/TECHNICAL.md §7.3)." ;;
    missing) echo "No dump is younger than 25 hours: the nightly backup did not run. Is the backup service running (docker compose ps backup)?" ;;
    *) echo "The last backup failed with exit status ${1#failed-}. The backup's log names the cause: docker compose logs --tail 50 backup (docs/TECHNICAL.md §7.3)." ;;
  esac
}

check_backup() {
  new=$(backup_state)
  old=$(read_state backup ok)
  if [ "$new" = "$old" ]; then
    return 0
  fi
  case $new in
    missing | not-migrated)
      if [ "$(($(date -u +%s) - $(read_state started 0)))" -lt "$start_grace_seconds" ]; then
        return 0
      fi
      ;;
  esac
  if [ "$new" = ok ]; then
    report backup ok "Backup OK again" <<EOF
The last backup succeeded, and a dump younger than 25 hours exists.
EOF
  else
    describe_backup "$new" | report backup "$new" "Backup problem: $new"
  fi
}

round() {
  check_api
  check_backup
}

if [ "${1:-}" = once ]; then
  round
  exit 0
fi

# Refuses to start without a complete mail setting, so a missing variable shows at the deployment.
sh "$script_dir/alert.sh" --check

# PID 1 of the container: without these traps `docker stop` waits for its timeout.
sleeper=
stop() {
  if [ -n "$sleeper" ]; then
    kill "$sleeper" 2>/dev/null || true
  fi
  exit "$1"
}
trap 'stop 143' TERM
trap 'stop 130' INT

echo "Watching $api_url and $backup_path every $interval seconds."
while :; do
  round || echo "A round of the watch failed at $(date -u +%Y-%m-%dT%H:%M:%SZ)." >&2
  sleep "$interval" &
  sleeper=$!
  wait "$sleeper"
  sleeper=
done
