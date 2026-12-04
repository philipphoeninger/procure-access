// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { restoreBrowserTimeZone, useBrowserTimeZone } from '@app/testing/browser-time-zone';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { DirectoryProductSummary } from '../../models/directory';
import { ProductResult } from './product-result';

const PRODUCT: DirectoryProductSummary = {
  id: 'p-1',
  name: 'BewerberPro',
  vendor: 'Beispiel Software GmbH',
  appTypes: [
    { id: 'web', name: 'Website oder Webanwendung' },
    { id: 'mobile', name: 'Mobile Anwendung' },
  ],
  vendorEntryCount: 1,
  independentEntryCount: 2,
  reportCount: 1,
  lastPublishedAt: '2026-09-02T09:00:00+00:00',
  useCaseEntryCount: null,
};

async function renderResult(product: DirectoryProductSummary, useCase: string | null = null) {
  return render(ProductResult, { inputs: { product, useCase }, routes: [], providers: [provideTestTranslations(), provideServerTimeZone()] });
}

/** The heading and the lines, each as a screen reader reads it, in order. */
const text = (container: Element) =>
  Array.from(container.querySelectorAll('h2, p'), (element) => element.textContent.replace(/\s+/g, ' ').trim()).join(' ');

describe('ProductResult (pa-product-result, R-DIR-05)', () => {
  it('shows the facts of Figma 2053:593: name as H2, vendor with app types, entries per origin, last publication', async () => {
    const { container } = await renderResult(PRODUCT);

    expect(screen.getByRole('heading', { level: 2, name: 'BewerberPro' })).toBeTruthy();
    expect(text(container)).toBe(
      'BewerberPro Anbieter: Beispiel Software GmbH · Website oder Webanwendung, Mobile Anwendung ' +
        '1 Eintrag der Anbieterseite · 2 unabhängige Einträge · 1 Erfahrungsbericht Zuletzt veröffentlicht am 02.09.2026',
    );
    await expectNoAxeViolations();
  });

  it('shows the day of the last publication in the server\'s zone, also with the browser in Los Angeles (S8-07, TD-108)', async () => {
    useBrowserTimeZone('America/Los_Angeles');
    try {
      // 05:00 UTC is the morning of 02.09. in Berlin, still the evening of 01.09. in Los Angeles
      const { container } = await renderResult({ ...PRODUCT, lastPublishedAt: '2026-09-02T05:00:00Z' });

      expect(text(container)).toContain('Zuletzt veröffentlicht am 02.09.2026');
    } finally {
      restoreBrowserTimeZone();
    }
  });

  it('links the name to the product page S41 (S7-28b) and is never a clickable card', async () => {
    await renderResult(PRODUCT);

    const link = screen.getByRole('link', { name: 'BewerberPro' });
    expect(link.getAttribute('href')).toBe('/produkte/p-1');
    expect(link.closest('h2')).not.toBeNull();
    expect(screen.getAllByRole('link')).toHaveLength(1);
    expect(screen.queryByRole('button')).toBeNull();
  });

  it('names zero entries of both channels in words and leaves out reports at 0 (UX copy U88)', async () => {
    const { container } = await renderResult({ ...PRODUCT, vendorEntryCount: 0, independentEntryCount: 0, reportCount: 0 });

    expect(text(container)).toContain('Keine Einträge der Anbieterseite · keine unabhängigen Einträge Zuletzt');
    expect(text(container)).not.toContain('Erfahrungsbericht');
  });

  it('uses the plural forms', async () => {
    const { container } = await renderResult({ ...PRODUCT, vendorEntryCount: 3, independentEntryCount: 1, reportCount: 2 });

    expect(text(container)).toContain('3 Einträge der Anbieterseite · 1 unabhängiger Eintrag · 2 Erfahrungsberichte');
  });

  it('shows only the vendor without app types, only the app types without a vendor, and no line without both', async () => {
    const { container, rerender } = await renderResult({ ...PRODUCT, appTypes: [] });
    expect(text(container)).toContain('BewerberPro Anbieter: Beispiel Software GmbH 1 Eintrag');

    await rerender({ inputs: { product: { ...PRODUCT, vendor: null }, useCase: null } });
    expect(text(container)).toContain('BewerberPro Website oder Webanwendung, Mobile Anwendung 1 Eintrag');

    await rerender({ inputs: { product: { ...PRODUCT, vendor: null, appTypes: [] }, useCase: null } });
    expect(text(container)).toContain('BewerberPro 1 Eintrag');
  });

  it('adds the use-case line only while a use case is filtered and the product has an entry for it (DIR-01, S40-V)', async () => {
    const { container, rerender } = await renderResult({ ...PRODUCT, useCaseEntryCount: 2 }, 'HR-Anwendung');
    expect(text(container)).toContain('2 Einträge für „HR-Anwendung“');

    await rerender({ inputs: { product: { ...PRODUCT, useCaseEntryCount: 1 }, useCase: 'HR-Anwendung' } });
    expect(text(container)).toContain('1 Eintrag für „HR-Anwendung“');

    await rerender({ inputs: { product: { ...PRODUCT, useCaseEntryCount: 2 }, useCase: null } });
    expect(text(container)).not.toContain('für „');
  });

  it('shows no score, percentage, ratio, star or badge (R-DIR-05, D3)', async () => {
    const { container } = await renderResult({ ...PRODUCT, useCaseEntryCount: 1 }, 'HR-Anwendung');

    expect(text(container)).not.toMatch(/%|★|von \d|geprüft|empfohlen|score|bewertung/i);
    expect(container.querySelector('progress, meter, mat-icon, img, [role="img"]')).toBeNull();
  });
});
