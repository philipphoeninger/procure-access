// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

// Import-free on purpose: `app.routes.ts` and the main navigation read the path from here
// (CLAUDE §3, client routing).

/** S40 „Produktverzeichnis“ (R-DIR-01); „Produkte“ in the header and the start page lead here. */
export const DIRECTORY_PATH = 'produkte';

/** S41 „Produktseite“ (R-ENT-01): the public address of a product, also what „Teilen“ copies (R-ENT-10). */
export function productPath(productId: string): string {
  return `/${DIRECTORY_PATH}/${productId}`;
}

/** S42 „Eintrag – Detail“ (R-ENT-09): the public address of a test-result entry. */
export const ENTRY_PATH = 'eintraege';

/** The query parameter of an earlier version of an entry, `/eintraege/:id?fassung=<n>` (R-ENT-09). */
export const ENTRY_VERSION_PARAM = 'fassung';

/** The fragment of the section „Einschätzung je Kriterium“ on S42, the target of `signals.fulfillment.details`. */
export const ENTRY_ASSESSMENTS_FRAGMENT = 'einschaetzung-je-kriterium';

/** The address of S42 for an entry, without a version: the current one. */
export function entryPath(entryId: string): string {
  return `/${ENTRY_PATH}/${entryId}`;
}

/** The three orders of R-DIR-04, nothing else (D3, DIR-02); `name` is the default. */
export type DirectorySort = 'name' | 'recent' | 'entries';
export const DIRECTORY_SORTS: readonly DirectorySort[] = ['name', 'recent', 'entries'];
export const DEFAULT_DIRECTORY_SORT: DirectorySort = 'name';

/** „Herkunft der Angaben“ restricted to one channel; both or none checked send nothing (SPEC §8.14). */
export type DirectoryChannel = 'vendorOrAuditor' | 'independent';

/** „Andere Prüfung“ and „Eigene Prüfung ohne festes Verfahren“ in the filter „Prüfverfahren“ (`testKinds[]`). */
export type DirectoryTestKind = 'other' | 'own';
export const DIRECTORY_TEST_KINDS: readonly DirectoryTestKind[] = ['other', 'own'];

/** Results per page (R-DIR-06); the paginator shows only above it. */
export const DIRECTORY_PAGE_SIZE = 20;

/** The pause in typing after which the search text is sent (R-DIR-01). */
export const SEARCH_DEBOUNCE_MS = 300;

/** At most one announcement of the result count per second (Handoff §3.4, counters). */
export const RESULTS_ANNOUNCEMENT_THROTTLE_MS = 1000;

/** The longest search text the server takes (SPEC §8.14, §7.2). */
export const SEARCH_MAX_LENGTH = 200;

/**
 * What S40 searches for: the search text, the filters in layer order, the sort and the page —
 * exactly what the URL query carries (R-DIR-03), so a reload or the back button shows the same.
 * Empty lists and `undefined` mean „not set“.
 */
export interface DirectoryQuery {
  q: string;
  useCase?: string;
  appTypeIds: string[];
  testTypeIds: string[];
  testKinds: DirectoryTestKind[];
  channel?: DirectoryChannel;
  sort: DirectorySort;
  /** From 1. */
  page: number;
}

export const EMPTY_DIRECTORY_QUERY: DirectoryQuery = {
  q: '',
  appTypeIds: [],
  testTypeIds: [],
  testKinds: [],
  sort: DEFAULT_DIRECTORY_SORT,
  page: 1,
};

/** A catalog value as the search names it (an app type of a product's entries). */
export interface DirectoryValueName {
  id: string;
  name: string;
}

/**
 * One product of the search (SPEC §8.14): facts only (R-DIR-05). The counts cover every visible
 * entry of the product; `useCaseEntryCount` only with a use-case filter, else null.
 */
export interface DirectoryProductSummary {
  id: string;
  name: string;
  vendor: string | null;
  appTypes: DirectoryValueName[];
  vendorEntryCount: number;
  independentEntryCount: number;
  reportCount: number;
  lastPublishedAt: string;
  useCaseEntryCount: number | null;
}

/** Answer of `GET /api/v1/directory/products` (SPEC §8.14). */
export interface DirectorySearchResponse {
  total: number;
  page: number;
  pageSize: number;
  items: DirectoryProductSummary[];
}

/**
 * The shortest name the identity matches are asked for (SPEC §8.22): 3 characters after trimming;
 * a shorter name is refused with 400, so the caller asks nothing and offers only „new product“.
 */
export const IDENTITY_MATCH_NAME_MIN_LENGTH = 3;

/**
 * A product of the directory with a name similar to the one asked for (SPEC §8.22, R-PUB-03,
 * PUB-07): the facts of its identity only — nothing about its accessibility (SIG-01).
 */
export interface ProductIdentityMatch {
  id: string;
  name: string;
  vendor: string | null;
  websiteUrl: string | null;
}

/** The segment of S51 „Erfahrungsbericht“ below a product's page (R-CTR-02, UX copy §4). */
export const REPORT_SEGMENT = 'erfahrungsbericht';

/** S51 for a product: `/produkte/:id/erfahrungsbericht`, signed in only (owner decision S8-16 1 (a)). */
export function reportPath(productId: string): string {
  return `${productPath(productId)}/${REPORT_SEGMENT}`;
}
