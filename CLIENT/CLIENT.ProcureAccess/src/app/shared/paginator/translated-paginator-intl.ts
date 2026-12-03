// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { DestroyRef, inject, Injectable } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatPaginatorIntl } from '@angular/material/paginator';
import { TranslateService } from '@ngx-translate/core';

/** The texts of `mat-paginator` (UX copy U195); the page size is fixed, so it has no label. */
const KEYS = {
  first: 'common.paginator.first',
  previous: 'common.paginator.previous',
  next: 'common.paginator.next',
  last: 'common.paginator.last',
  range: 'common.paginator.range',
} as const;

/**
 * German texts for `mat-paginator` from the UX copy (U195), instead of Material's English ones.
 * Provide it where a paginator is used: `{ provide: MatPaginatorIntl, useClass: TranslatedPaginatorIntl }`.
 * The labels follow the loaded texts (`changes` tells the paginator); the range label
 * „21 – 25 von 25“ is read by the paginator's own live region.
 */
@Injectable()
export class TranslatedPaginatorIntl extends MatPaginatorIntl {
  private readonly translate = inject(TranslateService);

  constructor() {
    super();
    this.itemsPerPageLabel = '';
    this.translate
      .stream([KEYS.first, KEYS.previous, KEYS.next, KEYS.last])
      .pipe(takeUntilDestroyed(inject(DestroyRef)))
      .subscribe((texts: Record<string, string>) => {
        this.firstPageLabel = texts[KEYS.first];
        this.previousPageLabel = texts[KEYS.previous];
        this.nextPageLabel = texts[KEYS.next];
        this.lastPageLabel = texts[KEYS.last];
        this.changes.next();
      });
  }

  override getRangeLabel = (page: number, pageSize: number, length: number): string => {
    const start = length === 0 ? 0 : page * pageSize + 1;
    const end = Math.min((page + 1) * pageSize, length);
    return this.translate.instant(KEYS.range, { start, end, total: length }) as string;
  };
}
