// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import type { SavedListSummary } from './saved-lists';

/** The fields of a saved list its option text needs. */
export type LabelledList = Pick<SavedListSummary, 'id' | 'name' | 'modifiedAt'>;

/** How {@link savedListLabels} formats and translates: the server's day and time, and the UX copy. */
export interface SavedListLabelFormat {
  /** `injectServerDay()`: „14.05.2026“. */
  day: (isoDateTime: string) => string;
  /** `injectServerTime()`: „14:05“. */
  time: (isoDateTime: string) => string;
  /** `TranslateService.instant`. */
  translate: (key: string, params: Record<string, string>) => string;
}

/**
 * The option text of each saved list in a select (S31, S32's list dialog, S41's compare select;
 * owner decision O-S8-6, #482, UX copy U255), by list id. A list whose name no other list of
 * `lists` carries (case aside; the server trims names) shows its name alone. Lists that share a name show
 * the day of their last change after it (`criteria.saved.option`); two of them changed on the same
 * day show the time too (`criteria.saved.option.time`), so each option has its own accessible name.
 */
export function savedListLabels(lists: readonly LabelledList[], format: SavedListLabelFormat): Map<string, string> {
  const labels = new Map<string, string>();
  for (const sameName of groupBy(lists, (list) => list.name.toLocaleLowerCase('de')).values()) {
    if (sameName.length === 1) {
      labels.set(sameName[0].id, sameName[0].name);
      continue;
    }
    for (const [date, sameDay] of groupBy(sameName, (list) => format.day(list.modifiedAt))) {
      for (const list of sameDay) {
        const text =
          sameDay.length === 1
            ? format.translate('criteria.saved.option', { name: list.name, date })
            : format.translate('criteria.saved.option.time', { name: list.name, date, time: format.time(list.modifiedAt) });
        labels.set(list.id, text);
      }
    }
  }
  return labels;
}

function groupBy<T>(items: readonly T[], keyOf: (item: T) => string): Map<string, T[]> {
  const groups = new Map<string, T[]>();
  for (const item of items) {
    const key = keyOf(item);
    groups.set(key, [...(groups.get(key) ?? []), item]);
  }
  return groups;
}
