// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { SavedListSummary } from '@app/features/configurator/models/saved-lists';
import { ProjectSummary } from '@app/features/workspace/models/projects';

import { compareOptions, sortStatements } from './product-page-rules';

const collator = new Intl.Collator('de');

const statement = (id: string, displayName: string, publishedAt: string) => ({
  id,
  publishedAt,
  contributor: { displayName, kind: 'institution' as const },
});

describe('sortStatements (R-ENT-05; owner decision S7-28 3 (a))', () => {
  const items = [
    statement('a', 'Zentrale Vergabe', '2026-05-01T09:00:00Z'),
    statement('b', 'Ämterverbund', '2026-09-01T09:00:00Z'),
    statement('c', 'Ämterverbund', '2026-10-01T09:00:00Z'),
    statement('d', 'Beispielstadt', '2026-10-01T09:00:00Z'),
  ];

  it('orders by the newest publication first, equal days by id', () => {
    expect(sortStatements(items, 'recent', collator).map((item) => item.id)).toEqual(['c', 'd', 'b', 'a']);
  });

  it('orders by the publisher’s name in German collation, the newest first among equal names', () => {
    expect(sortStatements(items, 'name', collator).map((item) => item.id)).toEqual(['c', 'b', 'd', 'a']);
  });

  it('returns a new array and leaves the input as it was', () => {
    const sorted = sortStatements(items, 'name', collator);
    expect(sorted).not.toBe(items);
    expect(items.map((item) => item.id)).toEqual(['a', 'b', 'c', 'd']);
  });
});

describe('compareOptions (R-ENT-04; owner decision S7-28 2 (a)(i))', () => {
  const list = (id: string, name: string): SavedListSummary => ({
    id,
    name,
    releaseVersion: 'T.1',
    createdAt: '2026-11-01T09:00:00Z',
    modifiedAt: '2026-11-01T09:00:00Z',
    etag: '"1"',
  });
  const project = (id: string, name: string, status: ProjectSummary['status'], criteriaListId: string | null): ProjectSummary => ({
    id,
    name,
    status,
    productCount: 0,
    modifiedAt: '2026-11-01T09:00:00Z',
    criteriaListId,
  });

  it('offers the saved lists by name, then the copies of the running projects by project name', () => {
    const options = compareOptions(
      [list('l-2', 'Zeiterfassung'), list('l-1', 'HR-Software 2027')],
      [
        project('p-1', 'Neues Bewerbungsportal', 'open', 'copy-1'),
        project('p-2', 'Ausschreibung Intranet', 'open', 'copy-2'),
      ],
      collator,
    );

    expect(options).toEqual([
      { configurationId: 'l-1', kind: 'list', name: 'HR-Software 2027' },
      { configurationId: 'l-2', kind: 'list', name: 'Zeiterfassung' },
      { configurationId: 'copy-2', kind: 'projectCopy', name: 'Ausschreibung Intranet' },
      { configurationId: 'copy-1', kind: 'projectCopy', name: 'Neues Bewerbungsportal' },
    ]);
  });

  it('leaves out projects without a list and those that are done or archived', () => {
    const options = compareOptions(
      [],
      [
        project('p-1', 'Ohne Liste', 'open', null),
        project('p-2', 'Abgeschlossen', 'done', 'copy-2'),
        project('p-3', 'Archiviert', 'archived', 'copy-3'),
      ],
      collator,
    );

    expect(options).toEqual([]);
  });
});
