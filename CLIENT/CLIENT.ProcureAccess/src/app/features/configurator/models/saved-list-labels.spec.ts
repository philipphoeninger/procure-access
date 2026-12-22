// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { serverDayFormat, serverTimeFormat } from '@app/shared/date/server-day';

import { LabelledList, PROJECT_COPY_KEYS, SavedListLabelFormat, savedListLabels } from './saved-list-labels';

const TEXTS: Record<string, string> = {
  'criteria.saved.option': '{{name}} (geändert am {{date}})',
  'criteria.saved.option.time': '{{name}} (geändert am {{date}}, {{time}} Uhr)',
  'directory.product.compare.projectCopy': 'Kriterienliste des Projekts „{{project}}“',
  'directory.product.compare.projectCopy.changed': 'Kriterienliste des Projekts „{{project}}“ (geändert am {{date}})',
  'directory.product.compare.projectCopy.changed.time': 'Kriterienliste des Projekts „{{project}}“ (geändert am {{date}}, {{time}} Uhr)',
};

const FORMAT: SavedListLabelFormat = {
  day: serverDayFormat('de', 'Europe/Berlin'),
  time: serverTimeFormat('de', 'Europe/Berlin'),
  translate: (key, params) => TEXTS[key].replace(/\{\{(\w+)\}\}/g, (_, name: string) => params[name]),
};

const list = (id: string, name: string, modifiedAt: string): LabelledList => ({ id, name, modifiedAt });

describe('savedListLabels (owner decision O-S8-6, #482, UX copy U255)', () => {
  it('shows a name no other list carries alone', () => {
    const labels = savedListLabels([list('a', 'Alpha', '2026-11-12T08:00:00Z'), list('b', 'Beta', '2026-11-12T08:00:00Z')], FORMAT);

    expect([...labels]).toEqual([
      ['a', 'Alpha'],
      ['b', 'Beta'],
    ]);
  });

  it('adds the day of the last change to lists that share a name, case aside, in the server’s zone', () => {
    const labels = savedListLabels(
      [list('a', 'Bürosoftware', '2026-11-12T08:00:00Z'), list('b', 'BÜROSOFTWARE', '2026-11-13T23:30:00Z'), list('c', 'Alpha', '2026-11-12T08:00:00Z')],
      FORMAT,
    );

    expect(labels.get('a')).toBe('Bürosoftware (geändert am 12.11.2026)');
    // 23:30 UTC is the 14th in Berlin (CET)
    expect(labels.get('b')).toBe('BÜROSOFTWARE (geändert am 14.11.2026)');
    expect(labels.get('c')).toBe('Alpha');
  });

  it('adds the time too where two lists of one name were changed on the same day, and only there', () => {
    const labels = savedListLabels(
      [
        list('a', 'Bürosoftware', '2026-06-12T06:05:00Z'),
        list('b', 'Bürosoftware', '2026-06-12T15:40:00Z'),
        list('c', 'Bürosoftware', '2026-06-01T10:00:00Z'),
      ],
      FORMAT,
    );

    // Summer time (CEST, UTC+2)
    expect(labels.get('a')).toBe('Bürosoftware (geändert am 12.06.2026, 08:05 Uhr)');
    expect(labels.get('b')).toBe('Bürosoftware (geändert am 12.06.2026, 17:40 Uhr)');
    expect(labels.get('c')).toBe('Bürosoftware (geändert am 01.06.2026)');
    expect(new Set(labels.values()).size).toBe(3);
  });

  it('tells the copies of same-named projects apart by the same rule, with the project texts (#579, U270)', () => {
    const labels = savedListLabels(
      [
        list('a', 'Intranet', '2026-11-12T08:00:00Z'),
        list('b', 'INTRANET', '2026-11-20T08:00:00Z'),
        list('c', 'Intranet', '2026-11-20T13:05:00Z'),
        list('d', 'Portal', '2026-11-20T13:05:00Z'),
      ],
      FORMAT,
      PROJECT_COPY_KEYS,
    );

    expect([...labels]).toEqual([
      ['a', 'Kriterienliste des Projekts „Intranet“ (geändert am 12.11.2026)'],
      ['b', 'Kriterienliste des Projekts „INTRANET“ (geändert am 20.11.2026, 09:00 Uhr)'],
      ['c', 'Kriterienliste des Projekts „Intranet“ (geändert am 20.11.2026, 14:05 Uhr)'],
      ['d', 'Kriterienliste des Projekts „Portal“'],
    ]);
  });
});
