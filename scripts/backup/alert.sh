#!/bin/sh
# SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
#
# SPDX-License-Identifier: MIT

# Sends one operations alert by e-mail through the SMTP relay the API uses (R-ADM-04; S7-11, owner
# decision O-S7-7). watch.sh calls it; an operator can call it to test the way to the recipients.
# The text is English, like the logs: it is meant for whoever operates the deployment, not for users.
#
#   alert.sh <subject>      the body comes from standard input
#   alert.sh --check        checks the settings below and sends nothing (watch.sh at its start)
#
#   ALERT_EMAIL_TO              recipients, separated by commas
#   EMAIL_FROM                  sender; the relay must be allowed to send for its domain (SPF, DKIM)
#   SMTP_HOST, SMTP_PORT        the relay; STARTTLS is required, as for the API (Email:Smtp)
#   SMTP_USERNAME, SMTP_PASSWORD  its sign-in; handed to curl in a file readable by this process only
#   APP_BASE_URL                names the deployment in the subject
# -f: the addresses are split into words below and must never be read as file patterns.
set -euf

if [ "$#" -ne 1 ] || [ -z "$1" ]; then
  echo "Usage: alert.sh <subject>   (the body comes from standard input)" >&2
  exit 2
fi

for name in ALERT_EMAIL_TO EMAIL_FROM SMTP_HOST SMTP_PORT SMTP_USERNAME SMTP_PASSWORD; do
  eval "value=\${$name:-}"
  if [ -z "$value" ]; then
    echo "$name is not set: the alert e-mail needs it (docs/TECHNICAL.md §6.3)." >&2
    exit 2
  fi
done

# A header value must not hold a line break: it would start a header of its own.
one_line() {
  printf '%s' "$1" | tr -d '\r\n'
}

address_pattern='^[^@[:space:],<>"]+@[^@[:space:],<>"]+$'
from=$(one_line "$EMAIL_FROM")
if ! printf '%s' "$from" | grep -Eq "$address_pattern"; then
  echo "EMAIL_FROM is not one e-mail address." >&2
  exit 2
fi
case $SMTP_PORT in
  '' | 0* | *[!0-9]*)
    echo "SMTP_PORT must be a port number." >&2
    exit 2
    ;;
esac
case $SMTP_HOST in
  *[!A-Za-z0-9.-]*)
    echo "SMTP_HOST must be a host name." >&2
    exit 2
    ;;
esac

recipients=
for address in $(printf '%s' "$ALERT_EMAIL_TO" | tr ',' ' '); do
  if ! printf '%s' "$address" | grep -Eq "$address_pattern"; then
    echo "ALERT_EMAIL_TO holds something that is not an e-mail address." >&2
    exit 2
  fi
  recipients="$recipients${recipients:+, }$address"
done
if [ -z "$recipients" ]; then
  echo "ALERT_EMAIL_TO names no address." >&2
  exit 2
fi

if [ "$1" = --check ]; then
  exit 0
fi
set -- "$(one_line "$1")"

umask 077
config=$(mktemp)
message=$(mktemp)
trap 'rm -f -- "$config" "$message"' EXIT
trap 'exit 143' TERM
trap 'exit 130' INT

escape() {
  printf '%s' "$1" | sed 's/[\\"]/\\&/g'
}
{
  printf 'user = "%s:%s"\n' "$(escape "$SMTP_USERNAME")" "$(escape "$SMTP_PASSWORD")"
  for address in $(printf '%s' "$recipients" | tr ',' ' '); do
    printf 'mail-rcpt = "%s"\n' "$address"
  done
} > "$config"

deployment=$(one_line "${APP_BASE_URL:-ProcureAccess}")
{
  printf 'From: ProcureAccess operations <%s>\n' "$from"
  printf 'To: %s\n' "$recipients"
  printf 'Subject: [%s] %s\n' "$deployment" "$1"
  printf 'Date: %s\n' "$(date -R)"
  printf 'MIME-Version: 1.0\n'
  printf 'Content-Type: text/plain; charset=UTF-8\n'
  printf 'Content-Transfer-Encoding: 8bit\n'
  printf '\n'
  cat
  printf '\n-- \nSent by the watch service of %s (scripts/backup/watch.sh, docs/TECHNICAL.md §6.3).\n' "$deployment"
} > "$message"

# --ssl-reqd: STARTTLS or nothing; --proto =smtp: no other protocol. --crlf: SMTP lines end in CRLF.
# The path of the address is the name curl greets the relay with (EHLO): the sender's domain, not
# the name of the temporary file, which curl would use otherwise.
if curl --silent --show-error --ssl-reqd --proto =smtp --tlsv1.2 --crlf \
  --connect-timeout 30 --max-time 60 \
  --config "$config" --mail-from "$from" \
  --upload-file "$message" "smtp://$SMTP_HOST:$SMTP_PORT/${from#*@}"; then
  echo "Alert sent: $1"
else
  echo "The alert e-mail could not be sent (curl exit status $?): $1" >&2
  exit 1
fi
