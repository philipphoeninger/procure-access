// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { expect, type Page } from '@playwright/test';

/**
 * Facts of the test directory the API seeds at startup on the E2E stack with the test release T.1
 * (S7-24, TESTING §6.3 „Directory“; `src/ProcureAccess.Modules.Directory/Seeding/TestDirectoryData.cs`).
 * Change both together.
 *
 * Two journeys publish: J2 (`journeys/j2-workspace.spec.ts`) puts a product of its own with an
 * entry for „HR-Anwendung“ into the directory and withdraws it at its end (S8-15b); J3
 * (`journeys/j3-contribution.spec.ts`) writes an experience report about {@link URLAUBSPLANER_PRODUCT},
 * which no spec counts, and withdraws it at its end (S8-16b). On a local
 * stack the five browser projects share one directory and run side by side, so while J2 runs the
 * plain search and the use case find more than the seeded products. A spec that shows such a count
 * therefore compares it with the answer its page received ({@link nextSearchTotal}; owner decision
 * S8-15 D6 (a)) and keeps the seeded number as the least it may be. Searches J2's product never
 * matches (its name has neither „Beispiel Office“ nor {@link EMPTY_SEARCH_TERM}) keep exact counts.
 * Every other spec only reads the directory: never publish into it.
 */

/**
 * The seeded products the search lists, 20 per page: every one is visible except {@link MERGED_PRODUCT}'s
 * duplicate, which is merged into it and listed nowhere (S8-22b).
 */
export const SEEDED_PRODUCT_COUNT = 25;

/**
 * The `total` of the next answer of the search (`GET /api/v1/directory/products`) the page receives
 * whose query parameters `matches` accepts (every answer by default). Start it before the step that
 * searches, await it after.
 */
export async function nextSearchTotal(page: Page, matches: (params: URLSearchParams) => boolean = () => true): Promise<number> {
  const response = await page.waitForResponse((answer) => {
    const url = new URL(answer.url());
    return answer.request().method() === 'GET' && url.pathname === '/api/v1/directory/products' && matches(url.searchParams);
  });
  expect(response.ok(), 'the search of S40').toBe(true);
  return ((await response.json()) as { total: number }).total;
}

/** `TestDirectoryData.EmptySearchTerm`: a search text no product or vendor contains. */
export const EMPTY_SEARCH_TERM = 'Quarkwerk';

/** A search text that finds exactly the „Beispiel Office“ cases of the identity fixture: two products of that name and „Beispiel Office Pro“. */
export const OFFICE_SEARCH = { text: 'Beispiel Office', count: 3 } as const;

/** The use case „HR-Anwendung“ of T.1 and the number of seeded products with a visible entry for it (J2 adds one while it runs). */
export const HR_USE_CASE = { name: 'HR-Anwendung', count: 4 } as const;

/**
 * „Beispiel Office“ of „Beispiel GmbH“ (the first of the two products of that name): one Kanal-1
 * entry of the vendor, one entry of an institution (Flow B) and two experience reports.
 */
export const OFFICE_PRODUCT = { name: 'Beispiel Office', vendor: 'Beispiel GmbH', reports: 2 } as const;

/**
 * „Fortbildungskatalog Muster“ with one entry of its own and one of its duplicate „Fortbildungs-Katalog
 * Muster“, which the seeder merges into it (S8-22b): both show as independent entries of the target.
 */
export const MERGED_PRODUCT = { name: 'Fortbildungskatalog Muster', duplicate: 'Fortbildungs-Katalog Muster', entries: 2 } as const;

/**
 * „Urlaubsplaner Beispiel“: the product J3 reports on. No other spec reads its entries or counts, so
 * the reports of the five browser projects that run J3 side by side change nothing they check.
 */
export const URLAUBSPLANER_PRODUCT = { name: 'Urlaubsplaner Beispiel' } as const;

/** „Zeiterfassung Kontor“: one independent entry, no Kanal-1 entry — its vendor section is empty. */
export const KONTOR_PRODUCT = { name: 'Zeiterfassung Kontor' } as const;

/**
 * The Kanal-1 entry of {@link OFFICE_PRODUCT} (`beispiel-office/vendor`): republished, so S42 offers
 * its first version; both days as the seeder publishes them (09:00 UTC).
 */
export const OFFICE_VENDOR_ENTRY = { earlier: '15.06.2026', current: '01.10.2026' } as const;
