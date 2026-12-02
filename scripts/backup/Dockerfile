# SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
#
# SPDX-License-Identifier: MIT

# Image of the `backup` and `watch` services (docker-compose.yml; S6-29, S7-11): the database image,
# so pg_dump matches the server's major version, plus curl for the off-host copy (S3 over https) and
# the alert e-mail (SMTP with STARTTLS). The scripts are mounted from ./scripts/backup, not copied.
# Licences of the added Alpine packages: docs/BASE_IMAGES.md.
FROM postgres:17-alpine
RUN apk add --no-cache curl
