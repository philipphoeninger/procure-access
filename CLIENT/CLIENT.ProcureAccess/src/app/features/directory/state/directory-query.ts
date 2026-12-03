// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { Params } from '@angular/router';

import {
  DEFAULT_DIRECTORY_SORT,
  DIRECTORY_SORTS,
  DIRECTORY_TEST_KINDS,
  DirectoryChannel,
  DirectoryQuery,
  DirectorySort,
  DirectoryTestKind,
  SEARCH_MAX_LENGTH,
} from '../models/directory';

/**
 * The URL query of S40 (R-DIR-03), named as the search parameters of SPEC §8.14 without the `[]`
 * (`appTypeIds=web&appTypeIds=mobile`). A value the page cannot use is left out — a shared link
 * from an older release or a typed address never breaks the page; values the catalog does not
 * know are dropped by the page against the filter options.
 */
export function queryFromParams(params: Params): DirectoryQuery {
  const one = (name: string): string | undefined => {
    const value: unknown = params[name];
    const first: unknown = Array.isArray(value) ? value[0] : value;
    return typeof first === 'string' && first.trim() !== '' ? first.trim() : undefined;
  };
  const many = (name: string): string[] => {
    const value: unknown = params[name];
    const values: unknown[] = Array.isArray(value) ? value : value === undefined ? [] : [value];
    return unique(values.filter((v): v is string => typeof v === 'string' && v.trim() !== '').map((v) => v.trim()));
  };
  const sort = one('sort');
  const channel = one('channel');
  const page = Number(one('page') ?? '1');
  return {
    q: (one('q') ?? '').slice(0, SEARCH_MAX_LENGTH),
    ...(one('useCase') === undefined ? {} : { useCase: one('useCase') }),
    appTypeIds: many('appTypeIds'),
    testTypeIds: many('testTypeIds'),
    testKinds: many('testKinds').filter((kind): kind is DirectoryTestKind => DIRECTORY_TEST_KINDS.includes(kind as DirectoryTestKind)),
    ...(channel === 'vendorOrAuditor' || channel === 'independent' ? { channel } : {}),
    sort: DIRECTORY_SORTS.includes(sort as DirectorySort) ? (sort as DirectorySort) : DEFAULT_DIRECTORY_SORT,
    page: Number.isInteger(page) && page >= 1 ? page : 1,
  };
}

/**
 * The URL query of a search: only what differs from the default, so the address of the plain
 * directory stays `/produkte`. `null` removes a parameter when the router merges.
 */
export function paramsFromQuery(query: DirectoryQuery): Params {
  const list = (values: readonly string[]) => (values.length > 0 ? [...values] : null);
  return {
    q: query.q.trim() === '' ? null : query.q.trim(),
    useCase: query.useCase ?? null,
    appTypeIds: list(query.appTypeIds),
    testTypeIds: list(query.testTypeIds),
    testKinds: list(query.testKinds),
    channel: query.channel ?? null,
    sort: query.sort === DEFAULT_DIRECTORY_SORT ? null : query.sort,
    page: query.page > 1 ? String(query.page) : null,
  };
}

/** True when both describe the same search. */
export function sameQuery(a: DirectoryQuery, b: DirectoryQuery): boolean {
  return JSON.stringify(paramsFromQuery(a)) === JSON.stringify(paramsFromQuery(b));
}

/**
 * How many filters are set, for „Filter und Sortierung ({{count}} aktiv)“ (owner decision S7-26
 * 4 (a)): one each for the use case, the app types, the test procedures (catalog procedures and
 * the two kinds count as one filter) and an origin restricted to one channel; the sort never counts.
 */
export function activeFilterCount(query: DirectoryQuery): number {
  return [
    query.useCase !== undefined,
    query.appTypeIds.length > 0,
    query.testTypeIds.length > 0 || query.testKinds.length > 0,
    query.channel !== undefined,
  ].filter(Boolean).length;
}

/**
 * The channel of „Herkunft der Angaben“: one checked box restricts to its channel; both or none
 * checked mean every channel (S7-25 decision 6 (a)).
 */
export function channelOf(vendor: boolean, independent: boolean): DirectoryChannel | undefined {
  if (vendor === independent) return undefined;
  return vendor ? 'vendorOrAuditor' : 'independent';
}

function unique(values: string[]): string[] {
  return [...new Set(values)];
}
