// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { DirectoryComparison, DirectoryEntry } from '../../models/product-page';
import { COMPARISON, independentEntry, vendorEntry } from '../../testing/product-page-fixtures';
import { EntryCard } from './entry-card';

async function renderCard(entry: DirectoryEntry, comparison: DirectoryComparison | null = null) {
  const rendered = await render(EntryCard, { inputs: { entry, comparison, cardId: 'card-1' }, providers: [provideTestTranslations()] });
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
    expect(screen.queryByRole('link')).toBeNull(); // „Eintrag ansehen“ comes with S42 (owner decision S7-28 6 (a))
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

  it('notes the age of a stale entry above the signals (R-ENT-07)', async () => {
    await renderCard(vendorEntry({ isStale: true, ageInMonths: 20 }));
    expect(screen.getByRole('note').textContent).toContain('Dieser Eintrag ist 20 Monate alt. Die Software kann sich seitdem verändert haben.');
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
});
