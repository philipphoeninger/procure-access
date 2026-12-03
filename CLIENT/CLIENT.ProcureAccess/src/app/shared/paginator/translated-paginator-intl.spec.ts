// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { TestBed } from '@angular/core/testing';
import { TranslateService } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';

import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { TranslatedPaginatorIntl } from './translated-paginator-intl';

describe('TranslatedPaginatorIntl (UX copy U195)', () => {
  let intl: TranslatedPaginatorIntl;

  beforeEach(async () => {
    TestBed.configureTestingModule({ providers: [provideTestTranslations(), TranslatedPaginatorIntl] });
    await firstValueFrom(TestBed.inject(TranslateService).use('de'));
    intl = TestBed.inject(TranslatedPaginatorIntl);
  });

  it('names the four buttons in German and has no page-size label', () => {
    expect(intl.firstPageLabel).toBe('Erste Seite');
    expect(intl.previousPageLabel).toBe('Vorherige Seite');
    expect(intl.nextPageLabel).toBe('Nächste Seite');
    expect(intl.lastPageLabel).toBe('Letzte Seite');
    expect(intl.itemsPerPageLabel).toBe('');
  });

  it('names the range of a page, also the last, shorter one', () => {
    expect(intl.getRangeLabel(0, 20, 25)).toBe('1 – 20 von 25');
    expect(intl.getRangeLabel(1, 20, 25)).toBe('21 – 25 von 25');
    expect(intl.getRangeLabel(0, 20, 0)).toBe('0 – 0 von 0');
  });
});
