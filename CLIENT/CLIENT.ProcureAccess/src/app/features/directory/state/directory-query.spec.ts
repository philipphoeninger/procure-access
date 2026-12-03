// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DirectoryQuery, EMPTY_DIRECTORY_QUERY } from '../models/directory';
import { activeFilterCount, channelOf, paramsFromQuery, queryFromParams, sameQuery } from './directory-query';

const FULL: DirectoryQuery = {
  q: 'office',
  useCase: 'hr',
  appTypeIds: ['web', 'mobile'],
  testTypeIds: ['softwareTest'],
  testKinds: ['other'],
  channel: 'independent',
  sort: 'recent',
  page: 2,
};

describe('directory query in the URL (R-DIR-03)', () => {
  it('writes only what differs from the default, so the plain directory is /produkte', () => {
    expect(paramsFromQuery(EMPTY_DIRECTORY_QUERY)).toEqual({
      q: null,
      useCase: null,
      appTypeIds: null,
      testTypeIds: null,
      testKinds: null,
      channel: null,
      sort: null,
      page: null,
    });
  });

  it('reads back every part it wrote, so a reload searches the same', () => {
    const params = Object.fromEntries(Object.entries(paramsFromQuery(FULL)).filter(([, value]) => value !== null));
    expect(params).toEqual({
      q: 'office',
      useCase: 'hr',
      appTypeIds: ['web', 'mobile'],
      testTypeIds: ['softwareTest'],
      testKinds: ['other'],
      channel: 'independent',
      sort: 'recent',
      page: '2',
    });
    expect(queryFromParams(params)).toEqual(FULL);
  });

  it('reads a single value of a list parameter as a list', () => {
    expect(queryFromParams({ appTypeIds: 'web' }).appTypeIds).toEqual(['web']);
  });

  it('leaves out what it cannot use instead of breaking the page: unknown sort, kind, channel, page, empty values, repeats', () => {
    expect(
      queryFromParams({
        q: '   ',
        useCase: '',
        appTypeIds: ['web', 'web', ''],
        testKinds: ['other', 'score'],
        channel: 'both',
        sort: 'fulfilment',
        page: '0',
      }),
    ).toEqual({ ...EMPTY_DIRECTORY_QUERY, appTypeIds: ['web'], testKinds: ['other'] });
    expect(queryFromParams({ page: '1.5' }).page).toBe(1);
    expect(queryFromParams({ page: 'zwei' }).page).toBe(1);
  });

  it('cuts a search text longer than the server takes (SPEC §8.14: 200 characters)', () => {
    expect(queryFromParams({ q: 'a'.repeat(250) }).q).toHaveLength(200);
  });

  it('compares two queries by what they search for', () => {
    expect(sameQuery(FULL, { ...FULL })).toBe(true);
    expect(sameQuery(FULL, { ...FULL, page: 3 })).toBe(false);
    expect(sameQuery({ ...EMPTY_DIRECTORY_QUERY, q: 'office ' }, { ...EMPTY_DIRECTORY_QUERY, q: 'office' })).toBe(true);
  });
});

describe('activeFilterCount (owner decision S7-26 4 (a))', () => {
  it('counts the use case, the app types, the procedures and one channel, never the sort or the text', () => {
    expect(activeFilterCount(EMPTY_DIRECTORY_QUERY)).toBe(0);
    expect(activeFilterCount({ ...EMPTY_DIRECTORY_QUERY, q: 'office', sort: 'entries', page: 2 })).toBe(0);
    expect(activeFilterCount(FULL)).toBe(4);
    expect(activeFilterCount({ ...EMPTY_DIRECTORY_QUERY, testKinds: ['own'] })).toBe(1);
  });
});

describe('channelOf („Herkunft der Angaben“)', () => {
  it('restricts to the one checked channel; both or none checked mean both', () => {
    expect(channelOf(true, false)).toBe('vendorOrAuditor');
    expect(channelOf(false, true)).toBe('independent');
    expect(channelOf(true, true)).toBeUndefined();
    expect(channelOf(false, false)).toBeUndefined();
  });
});
