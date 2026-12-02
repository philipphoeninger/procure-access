#!/bin/sh
# SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
#
# SPDX-License-Identifier: MIT

# One dump of the whole database, every schema (ARCHITECTURE §10.4, R-ADM-04; S6-29), checked for
# plausibility, copied off the host, then the retention (S7-11). Runs in the `backup` compose
# service; the connection comes from the libpq variables PGHOST, PGPORT, PGDATABASE, PGUSER and
# PGPASSWORD, never from an argument.
#
#   BACKUP_RETENTION_DAYS   🔧 days a dump is kept (default in docker-compose.yml)
#   BACKUP_PATH             folder of the dumps (default /backups)
#   BACKUP_MIN_ROW_PERCENT  a dump is refused when the database holds fewer application rows than
#                           this share of the previous accepted dump (default 50)
#   BACKUP_ACCEPT_SMALLER   `yes` skips that comparison for one run, after an intended reset
#   BACKUP_OFFSITE          `s3` copies the dump with offsite.sh (default), `off` keeps it local only
#
# A dump is written under a temporary name and gets its final name only after pg_dump succeeded,
# pg_restore can read it and the database it came from is plausible. Old dumps are removed only after
# that, so a failed or refused run never costs one.
#
# Exit status, also written to .procureaccess-status for the watch service (watch.sh):
#   0 written and copied   2 wrong setting   3 written, but the off-host copy failed
#   4 refused: far fewer rows than the previous dump (kept as .dump.rejected)
#   5 refused: the database has no tables of the application yet (nothing written)
#   other: pg_dump, pg_restore or psql failed
set -eu

script_dir=$(dirname -- "$0")
backup_path=${BACKUP_PATH:-/backups}
retention_days=${BACKUP_RETENTION_DAYS:-}
min_row_percent=${BACKUP_MIN_ROW_PERCENT:-50}
offsite=${BACKUP_OFFSITE:-s3}

: "${PGDATABASE:?PGDATABASE is required}"

# The dumps hold personal data: readable by their owner only.
umask 077

now=$(date -u +%s)
stamp=$(date -u -d "@$now" +%Y%m%dT%H%M%SZ)
final="$backup_path/procureaccess-$stamp.dump"
partial="$backup_path/.procureaccess-$stamp.dump.partial"
status_file="$backup_path/.procureaccess-status"

# The status line is „<exit status> <Unix time>“; watch.sh reads it. Written last, under a temporary
# name first, so a reader never sees half a line.
on_exit() {
  code=$?
  rm -f -- "$partial"
  printf '%s %s\n' "$code" "$now" > "$status_file.tmp" && mv -f -- "$status_file.tmp" "$status_file" ||
    echo "Could not write $status_file." >&2
  exit "$code"
}
trap on_exit EXIT
trap 'exit 143' TERM
trap 'exit 130' INT

# At most four digits and no leading zero: the shell would read 014 as an octal number.
case $retention_days in
  '' | 0* | *[!0-9]* | ?????*)
    echo "BACKUP_RETENTION_DAYS must be a whole number from 1 to 9999." >&2
    exit 2
    ;;
esac

case $min_row_percent in
  '' | 0* | *[!0-9]* | ????*)
    echo "BACKUP_MIN_ROW_PERCENT must be a whole number from 1 to 100." >&2
    exit 2
    ;;
esac
if [ "$min_row_percent" -gt 100 ]; then
  echo "BACKUP_MIN_ROW_PERCENT must be a whole number from 1 to 100." >&2
  exit 2
fi

case $offsite in
  s3 | off) ;;
  *)
    echo "BACKUP_OFFSITE must be s3 or off." >&2
    exit 2
    ;;
esac

if [ ! -d "$backup_path" ] || [ ! -w "$backup_path" ]; then
  echo "The backup folder $backup_path does not exist or is not writable." >&2
  exit 2
fi

if [ -e "$final" ]; then
  echo "$final already exists." >&2
  exit 1
fi

# What a killed run left behind; a day old, so a run that is still writing keeps its file.
find "$backup_path" -maxdepth 1 -type f -name '.procureaccess-*.dump.partial' -mmin +1440 -delete

# Two numbers: the tables named __EFMigrationsHistory (0 before the API has migrated a new database),
# and the rows of every other table outside the log schema. The log table is left out because it can
# outweigh the application data: an emptied application next to a full log would still look large.
# Counted just before the dump, in its own session; for a plausibility check that is close enough.
row_query="
SELECT
  (SELECT count(*) FROM pg_catalog.pg_class c
     JOIN pg_catalog.pg_namespace n ON n.oid = c.relnamespace
    WHERE c.relkind = 'r' AND c.relname = '__EFMigrationsHistory'),
  coalesce(sum((xpath('/row/c/text()', query_to_xml(
     format('SELECT count(*) AS c FROM %I.%I', n.nspname, c.relname), false, true, '')))[1]::text::bigint), 0)
FROM pg_catalog.pg_class c
JOIN pg_catalog.pg_namespace n ON n.oid = c.relnamespace
WHERE c.relkind = 'r'
  AND n.nspname NOT IN ('pg_catalog', 'information_schema', 'logging')
  AND n.nspname NOT LIKE 'pg\\_%'
  AND c.relname <> '__EFMigrationsHistory'"
counts=$(psql --no-psqlrc --tuples-only --no-align --field-separator=' ' --set=ON_ERROR_STOP=1 --command="$row_query")
histories=${counts%% *}
rows=${counts##* }
case "$histories$rows" in
  '' | *[!0-9]*)
    echo "Could not count the rows of $PGDATABASE (psql printed: $counts)." >&2
    exit 1
    ;;
esac

if [ "$histories" -eq 0 ]; then
  echo "The database $PGDATABASE has no tables of the application yet (not migrated): no dump written." >&2
  exit 5
fi

# The row count of the newest accepted dump that has one (dumps from before S7-11 have none).
previous_rows=
for file in "$backup_path"/procureaccess-*.dump.rows; do
  [ -f "$file" ] || continue
  value=$(cat -- "$file")
  case $value in
    '' | *[!0-9]*) continue ;;
  esac
  previous_rows=$value
done

# --no-owner, --no-privileges: the dump restores under whichever role runs the restore.
pg_dump --format=custom --no-owner --no-privileges --file="$partial"
pg_restore --list "$partial" >/dev/null

refusal=
if [ "$rows" -eq 0 ]; then
  refusal="the database holds no rows outside the log"
elif [ -n "$previous_rows" ] && [ "$((rows * 100))" -lt "$((previous_rows * min_row_percent))" ]; then
  if [ "${BACKUP_ACCEPT_SMALLER:-}" = yes ]; then
    echo "Accepted with BACKUP_ACCEPT_SMALLER=yes: row count $rows, the previous dump had $previous_rows."
  else
    refusal="row count $rows, less than $min_row_percent % of the $previous_rows rows of the previous dump"
  fi
fi

if [ -n "$refusal" ]; then
  mv -- "$partial" "$final.rejected"
  echo "Backup refused: $refusal. Kept as $final.rejected; no dump was removed." >&2
  echo "If the database was emptied on purpose, run once with BACKUP_ACCEPT_SMALLER=yes (docs/TECHNICAL.md §7.3)." >&2
  exit 4
fi

mv -- "$partial" "$final"
printf '%s\n' "$rows" > "$final.rows"
echo "Backup written: $final (row count outside the log: $rows)"

copy_failed=false
if [ "$offsite" = off ]; then
  echo "No off-host copy: BACKUP_OFFSITE=off."
elif ! sh "$script_dir/offsite.sh" "$final"; then
  copy_failed=true
fi

# By the time in the file name: copying or moving a dump changes its modification time. Removes the
# dump with its row count and a refused dump of the same night.
cutoff=$(date -u -d "@$((now - retention_days * 86400))" +%Y%m%d%H%M%S)
for file in "$backup_path"/procureaccess-*; do
  name=${file##*/}
  file_stamp=${name#procureaccess-}
  suffix=${file_stamp#*.}
  file_stamp=${file_stamp%%.*}
  case $file_stamp in
    [0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]T[0-9][0-9][0-9][0-9][0-9][0-9]Z) ;;
    *) continue ;;
  esac
  case $suffix in
    dump | dump.rows | dump.rejected) ;;
    *) continue ;;
  esac
  digits=$(printf '%s' "$file_stamp" | tr -d 'TZ')
  if [ "$digits" -lt "$cutoff" ]; then
    rm -f -- "$file"
    echo "Removed after $retention_days days: $file"
  fi
done

if [ "$copy_failed" = true ]; then
  echo "The dump is on this host only: the off-host copy failed (see above)." >&2
  exit 3
fi
