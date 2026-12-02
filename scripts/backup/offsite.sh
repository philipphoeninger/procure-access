#!/bin/sh
# SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
#
# SPDX-License-Identifier: MIT

# Copies one dump to the off-host bucket (R-ADM-04; S7-11, owner decision O-S7-7: an S3-compatible
# bucket in the EU). backup.sh calls it after every accepted dump; an operator can call it again for a
# dump whose copy failed. It only writes: it never lists or deletes, so the key may be one that can
# do nothing else, and the bucket's own lifecycle rule is the retention on that side.
#
#   offsite.sh <dump file>
#
#   OFFSITE_S3_URL         https://<endpoint>/<bucket>[/<folder>], path style; only https is accepted
#   OFFSITE_S3_REGION      the region the endpoint signs for (e.g. fsn1, eu-central-1)
#   OFFSITE_S3_ACCESS_KEY  the access key of the bucket's key pair
#   OFFSITE_S3_SECRET_KEY  its secret; handed to curl in a file readable by this process only
set -eu

if [ "$#" -ne 1 ] || [ ! -f "$1" ]; then
  echo "Usage: offsite.sh <dump file>" >&2
  exit 2
fi
dump=$1

for name in OFFSITE_S3_URL OFFSITE_S3_REGION OFFSITE_S3_ACCESS_KEY OFFSITE_S3_SECRET_KEY; do
  eval "value=\${$name:-}"
  if [ -z "$value" ]; then
    echo "$name is not set: the off-host copy needs it (docs/TECHNICAL.md §7.2)." >&2
    exit 2
  fi
done

url=${OFFSITE_S3_URL%/}
case $url in
  https://?*/?*) ;;
  *)
    echo "OFFSITE_S3_URL must start with https:// and name the bucket: https://<endpoint>/<bucket>." >&2
    exit 2
    ;;
esac
case $OFFSITE_S3_REGION in
  *[!a-z0-9-]*)
    echo "OFFSITE_S3_REGION may hold lower-case letters, digits and hyphens only." >&2
    exit 2
    ;;
esac

umask 077
config=$(mktemp)
trap 'rm -f -- "$config"' EXIT
trap 'exit 143' TERM
trap 'exit 130' INT

# curl reads the key pair from this file, not from its command line, which other processes can read.
# A value in double quotes: a backslash and a double quote are escaped.
escape() {
  printf '%s' "$1" | sed 's/[\\"]/\\&/g'
}
printf 'user = "%s:%s"\n' "$(escape "$OFFSITE_S3_ACCESS_KEY")" "$(escape "$OFFSITE_S3_SECRET_KEY")" > "$config"

name=${dump##*/}
# --proto =https: no other protocol, also not after a redirect. UNSIGNED-PAYLOAD: S3 does not need the
# file's hash in the signature; TLS protects the content on the way.
if curl --silent --show-error --fail --proto =https --tlsv1.2 \
  --connect-timeout 30 --max-time 3600 --retry 3 --retry-delay 30 \
  --config "$config" --aws-sigv4 "aws:amz:$OFFSITE_S3_REGION:s3" \
  --header 'x-amz-content-sha256: UNSIGNED-PAYLOAD' \
  --upload-file "$dump" --output /dev/null "$url/$name"; then
  echo "Copied off the host: $name"
else
  echo "The off-host copy of $name failed (curl exit status $?). The dump stays on this host." >&2
  exit 1
fi
