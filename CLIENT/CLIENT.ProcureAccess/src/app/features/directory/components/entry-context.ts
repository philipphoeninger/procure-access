// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { TranslateService } from '@ngx-translate/core';

import { filledOnly, omitMissing } from '@app/shared/components/signals/omit-missing';

import { EntryContext, EntryContextSource } from '../models/product-page';

/** The suffix that says where the context comes from (UX copy U36, U69). */
const SUFFIX_KEYS: Record<EntryContextSource, string> = {
  projectSelection: 'directory.entry.context.project',
  vendorDeclared: 'directory.entry.context.vendorDeclared',
  contributorDeclared: 'directory.entry.context.contributorDeclared',
};

/**
 * The context line of an entry or report card (Handoff §4.8, ARCHITECTURE C32):
 * `directory.entry.context` („Anwendungstyp: … · Verwendungszweck: …“) with the suffix of its
 * source; a part without values is left out, and without any value the line is (null).
 */
export function contextLine(translate: TranslateService, context: EntryContext | null): string | null {
  if (context === null || (context.appTypes.length === 0 && context.useCases.length === 0)) return null;
  const names = (values: { name: string }[]) => values.map((value) => value.name).join(', ');
  const line = omitMissing(
    translate.instant('directory.entry.context', filledOnly({ appTypes: names(context.appTypes), useCases: names(context.useCases) })) as string,
  );
  return `${line} ${translate.instant(SUFFIX_KEYS[context.source]) as string}`;
}
