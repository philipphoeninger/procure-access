// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

/**
 * Facts of the test directory the API seeds at startup on the E2E stack with the test release T.1
 * (S7-24, TESTING §6.3 „Directory“; `src/ProcureAccess.Modules.Directory/Seeding/TestDirectoryData.cs`).
 * Change both together. Specs only read the directory: never publish into it, so these stay true.
 */

/** Every seeded product is visible and none is merged: the plain search lists them all, 20 per page. */
export const SEEDED_PRODUCT_COUNT = 25;

/** `TestDirectoryData.EmptySearchTerm`: a search text no product or vendor contains. */
export const EMPTY_SEARCH_TERM = 'Quarkwerk';

/** A search text that finds exactly the „Beispiel Office“ cases of the identity fixture: two products of that name and „Beispiel Office Pro“. */
export const OFFICE_SEARCH = { text: 'Beispiel Office', count: 3 } as const;

/** The use case „HR-Anwendung“ of T.1 and the number of products with a visible entry for it. */
export const HR_USE_CASE = { name: 'HR-Anwendung', count: 4 } as const;

/**
 * „Beispiel Office“ of „Beispiel GmbH“ (the first of the two products of that name): one Kanal-1
 * entry of the vendor, one entry of an institution (Flow B) and two experience reports.
 */
export const OFFICE_PRODUCT = { name: 'Beispiel Office', vendor: 'Beispiel GmbH', reports: 2 } as const;

/** „Zeiterfassung Kontor“: one independent entry, no Kanal-1 entry — its vendor section is empty. */
export const KONTOR_PRODUCT = { name: 'Zeiterfassung Kontor' } as const;

/**
 * The Kanal-1 entry of {@link OFFICE_PRODUCT} (`beispiel-office/vendor`): republished, so S42 offers
 * its first version; both days as the seeder publishes them (09:00 UTC).
 */
export const OFFICE_VENDOR_ENTRY = { earlier: '15.06.2026', current: '01.10.2026' } as const;
