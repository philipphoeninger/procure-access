// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { provideRouter } from '@angular/router';
import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { restoreBrowserTimeZone, useBrowserTimeZone } from '@app/testing/browser-time-zone';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { DirectoryComparison, DirectoryEntry } from '../../models/product-page';
import { COMPARISON, independentEntry, vendorEntry } from '../../testing/product-page-fixtures';
import { EntryCard } from './entry-card';

async function renderCard(
  entry: DirectoryEntry,
  comparison: DirectoryComparison | null = null,
  more: { placement?: 'row' | 'page'; linked?: boolean } = {},
) {
  const rendered = await render(EntryCard, {
    inputs: { entry, comparison, cardId: 'card-1', ...more },
    providers: [provideTestTranslations(), provideServerTimeZone(), provideRouter([])],
  });
  await rendered.fixture.whenStable();
  return rendered;
}

const texts = (container: Element, selector: string) =>
  [...container.querySelectorAll(selector)].map((element) => element.textContent?.replace(/\s+/g, ' ').trim());

describe('EntryCard (pa-entry-card, Handoff §4.8)', () => {
  it('INV:SIG-09 renders Nachweise (K2) and the matching (K1) as two separate regions with distinct names, neither inside the other', async () => {
    await renderCard(vendorEntry());

    const documentation = screen.getByRole('region', { name: 'Welche Nachweise gibt es?' });
    const fulfillment = screen.getByRole('region', { name: 'Eingeschätzte Kriterien' });
    expect(documentation.contains(fulfillment)).toBe(false);
    expect(fulfillment.contains(documentation)).toBe(false);
    expect(documentation.textContent).not.toMatch(/Erfüllt|Nicht eingeschätzt/);
    expect(fulfillment.textContent).not.toMatch(/Konformitätsbericht|Art der Prüfung/);
    expect(screen.getAllByRole('heading', { level: 4 }).map((heading) => heading.textContent?.trim())).toEqual([
      'Welche Nachweise gibt es?',
      'Eingeschätzte Kriterien',
    ]);
    await expectNoAxeViolations();
  });

  it('INV:SIG-11 always shows „Auf Barrierefreiheit geprüft: Ja“ in the card of a tested entry, with the evidence', async () => {
    const { container } = await renderCard(vendorEntry());
    expect(texts(container, '.pa-tested-status__value')).toEqual(['Auf Barrierefreiheit geprüft: Ja']);
    expect(screen.getByText('BIT inklusiv Software-Test – Prüfstelle Beispiel, 14.03.2026')).toBeTruthy();
  });

  it('INV:SIG-11 always shows „Auf Barrierefreiheit geprüft: Nein“ in the card of an untested Kanal-2 entry', async () => {
    const { container } = await renderCard(independentEntry());
    expect(texts(container, '.pa-tested-status__value')).toEqual(['Auf Barrierefreiheit geprüft: Nein']);
  });

  it('is an article named by its source, in the order K3, publication, context, K4, then the signals (Handoff §4.8)', async () => {
    const { container } = await renderCard(independentEntry());

    const article = screen.getByRole('article', { name: 'Unabhängige Angaben' });
    expect(article.id).toBe('card-1');
    expect(texts(container, '.pa-entry-card__meta')).toEqual([
      'Veröffentlicht am 02.09.2026 · Katalogversion 2026.2',
      'Anwendungstyp: Website oder Webanwendung · Verwendungszweck: Personalverwaltung (aus der Kriterienliste des Beschaffungsprojekts)',
    ]);
    expect(screen.queryByRole('link')).toBeNull(); // the links to S42 only where the page asks for them (S41)
  });

  it('INV:PUB-11 names where the context comes from and leaves out a part without values', async () => {
    const { container } = await renderCard(vendorEntry());
    expect(texts(container, '.pa-entry-card__meta')[1]).toBe('Anwendungstyp: Website oder Webanwendung (vom Anbieter angegeben)');
    expect(container.textContent).not.toContain('Monate alt');
  });

  it('leaves out the context line of an entry without context', async () => {
    const { container } = await renderCard(vendorEntry({ context: null }));
    expect(texts(container, '.pa-entry-card__meta')).toHaveLength(1);
  });

  it('INV:DIR-03 notes the age of a stale entry above the signals (R-ENT-07)', async () => {
    await renderCard(vendorEntry({ isStale: true, ageInMonths: 20 }));
    expect(screen.getByRole('note').textContent).toContain('Dieser Eintrag ist 20 Monate alt. Die Software kann sich seitdem verändert haben.');
  });

  it('INV:DIR-03 shows no staleness note unless the server says the entry is stale, whatever its age', async () => {
    // The threshold is the server's (🔧 Directory:Entries:StaleAfterMonths, tested at the day there): the card reads `isStale` alone
    await renderCard(vendorEntry({ isStale: false, ageInMonths: 40 }));

    expect(screen.queryByRole('note')).toBeNull();
    expect(screen.queryByText(/Monate alt/)).toBeNull();
  });

  it('shows the day the server counted the age from, with its staleness note, also with the browser in Los Angeles (R-ENT-07, S8-07)', async () => {
    useBrowserTimeZone('America/Los_Angeles');
    try {
      // 00:30 on 14.11.2024 in Berlin, where the server counts the months (App:TimeZone); 13.11. in Los Angeles
      const { container } = await renderCard(vendorEntry({ publishedAt: '2024-11-13T23:30:00+00:00', isStale: true, ageInMonths: 24 }));

      expect(texts(container, '.pa-entry-card__meta')[0]).toMatch(/^Veröffentlicht am 14\.11\.2024 · /);
      expect(screen.getByRole('note').textContent).toContain('Dieser Eintrag ist 24 Monate alt.');
    } finally {
      restoreBrowserTimeZone();
    }
  });

  it('compares with the list: K1 named after it, with both releases when they differ', async () => {
    await renderCard(vendorEntry(), COMPARISON);

    expect(screen.getByRole('region', { name: 'Abgleich mit Ihrer Kriterienliste „HR-Software 2027“' })).toBeTruthy();
    expect(screen.getByText('Eingeschätzt nach Katalogversion 2026.1. Ihre Liste nutzt Version 2026.2.')).toBeTruthy();
  });

  it('INV:PUB-14 keeps the K1 region with „Keine Einschätzungen …“ for an entry without assessments', async () => {
    await renderCard(vendorEntry({ fulfillment: null }));

    expect(screen.getByRole('region', { name: 'Eingeschätzte Kriterien' }).textContent).toContain(
      'Keine Einschätzungen einzelner Kriterien veröffentlicht.',
    );
  });

  const describedText = (element: HTMLElement) =>
    (element.getAttribute('aria-describedby') ?? '')
      .split(' ')
      .map((id) => document.getElementById(id)?.textContent?.replace(/\s+/g, ' ').trim())
      .join(' ');

  it('links to S42 when linked (S41): „Eintrag ansehen“ last and K1’s link to the table, both described by publisher and date (R-ENT-09; S7-29 D4 (a))', async () => {
    const { container } = await renderCard(vendorEntry(), null, { linked: true });

    const view = screen.getByRole('link', { name: 'Eintrag ansehen' });
    expect(view.getAttribute('href')).toBe('/eintraege/e-1');
    expect(describedText(view)).toBe('veröffentlicht von Prüfhaus Nord · Prüfstelle im Auftrag Veröffentlicht am 14.05.2026 · Katalogversion 2026.1');
    expect(container.querySelector('article')?.lastElementChild).toBe(view);
    const details = screen.getByRole('link', { name: 'Einschätzung je Kriterium anzeigen' });
    expect(details.getAttribute('href')).toBe('/eintraege/e-1#einschaetzung-je-kriterium');
    expect(describedText(details)).toBe(describedText(view));
    await expectNoAxeViolations();
  });

  it('links an entry without assessments to S42, but not to a table it does not have (D2)', async () => {
    await renderCard(vendorEntry({ fulfillment: null }), null, { linked: true });

    expect(screen.getByRole('link', { name: 'Eintrag ansehen' })).toBeTruthy();
    expect(screen.queryByRole('link', { name: 'Einschätzung je Kriterium anzeigen' })).toBeNull();
  });

  it('on S42 (placement „page“) heads the card with K3 as H2 and the two signals as H3, without links', async () => {
    await renderCard(vendorEntry(), null, { placement: 'page' });

    expect(screen.getByRole('heading', { level: 2, name: 'Angaben der Anbieterseite' })).toBeTruthy();
    expect(screen.getAllByRole('heading', { level: 3 }).map((heading) => heading.textContent?.trim())).toEqual([
      'Welche Nachweise gibt es?',
      'Eingeschätzte Kriterien',
    ]);
    expect(screen.getByRole('article', { name: 'Angaben der Anbieterseite' })).toBeTruthy();
    expect(screen.queryByRole('link')).toBeNull();
    await expectNoAxeViolations();
  });
});
