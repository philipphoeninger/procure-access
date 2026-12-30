// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import type { Page } from '@playwright/test';

/** What `GET /api/v1/settings` adds since S9-20 (SPEC §8.39); the stack itself configures neither. */
export interface ExternalLinks {
  adviceUrl?: string;
  externalDirectories?: { name: string; url: string; description: string | null }[];
}

/**
 * Answers the application's settings with `links` configured, before the page is opened. The E2E
 * stack keeps the shipped default, nothing configured, so every other spec sees the hidden state.
 */
export async function routeExternalLinks(page: Page, links: ExternalLinks): Promise<void> {
  await page.route('**/api/v1/settings', (route) =>
    route.fulfill({ status: 200, json: { timeZone: 'Europe/Berlin', adviceUrl: null, externalDirectories: [], ...links } }),
  );
}
