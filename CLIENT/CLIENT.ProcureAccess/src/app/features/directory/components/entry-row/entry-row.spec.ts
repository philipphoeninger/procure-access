// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { DirectoryEntry } from '../../models/product-page';
import { independentEntry, vendorEntry } from '../../testing/product-page-fixtures';
import { EntryRow } from './entry-row';

async function renderRow(entry: DirectoryEntry, comparisonName: string | null = null) {
  // The page renders the card right after the row; a stand-in here, for `aria-controls`
  const rendered = await render(
    `<ul><li><pa-entry-row [entry]="entry" [comparisonName]="comparisonName" cardId="card-1" [(expanded)]="expanded" />
       <div id="card-1" [hidden]="!expanded">Karte</div></li></ul>`,
    { imports: [EntryRow], componentProperties: { entry, comparisonName, expanded: false }, providers: [provideTestTranslations(), provideServerTimeZone()] },
  );
  await rendered.fixture.whenStable();
  return rendered;
}

const counts = (container: Element) => [...container.querySelectorAll('.pa-entry-row__counts li')].map((item) => item.textContent?.trim());

const facts = (container: Element) =>
  [...container.querySelectorAll('.pa-entry-row__facts > div')].map((fact) => fact.querySelector('dt')?.textContent?.trim());

describe('EntryRow (pa-entry-row, Handoff §4.7)', () => {
  it('INV:SIG-08 lists the seven counts label first in fixed order, then „Damals nicht im Katalog“ — also at 0 (R-ENT-02)', async () => {
    const { container } = await renderRow(vendorEntry());

    expect(counts(container)).toEqual([
      'Erfüllt: 51',
      'Leichte Einschränkung: 3',
      'Einschränkung: 12',
      'Barriere: 5',
      'Blockade: 9',
      'Nicht anwendbar: 4',
      'Nicht eingeschätzt: 6',
      'Damals nicht im Katalog: 0',
    ]);
    expect(container.textContent).not.toMatch(/%|gesamt|Summe/i);
    await expectNoAxeViolations();
  });

  it('heads the row with channel and publisher, then names day and release, and shows the three facts as a list', async () => {
    const { container } = await renderRow(vendorEntry());

    expect(screen.getByRole('heading', { level: 3 }).textContent?.replace(/\s+/g, ' ').trim()).toBe(
      'Angaben der Anbieterseite, Prüfhaus Nord · Prüfstelle im Auftrag',
    );
    expect(container.querySelector('.pa-entry-row__meta')?.textContent?.trim()).toBe('14.05.2026 · Katalogversion 2026.1');
    expect(facts(container)).toEqual(['Geprüft', 'Nachweise', 'Eingeschätzte Kriterien']);
    expect(screen.getByText('Ja')).toBeTruthy();
    expect(screen.getByText('Kein Konformitätsbericht angegeben')).toBeTruthy();
  });

  it('INV:SIG-03 shows „Geprüft: Nein“ for an entry that was not tested, in Kanal 2 too', async () => {
    await renderRow(independentEntry());

    expect(screen.getByText('Nein').closest('div')?.querySelector('dt')?.textContent?.trim()).toBe('Geprüft');
  });

  it('names the compared list in the matching label', async () => {
    const { container } = await renderRow(vendorEntry({ fulfillment: { ...vendorEntry().fulfillment!, notCovered: 2 } }), 'HR-Software 2027');

    expect(facts(container)[2]).toBe('Abgleich mit „HR-Software 2027“');
    expect(counts(container).at(-1)).toBe('Damals nicht im Katalog: 2');
  });

  it('INV:PUB-14 says „Keine Einschätzungen …“ instead of all counts for an entry without assessments (R-ENT-03)', async () => {
    const { container } = await renderRow(vendorEntry({ fulfillment: null }));

    expect(container.querySelector('.pa-entry-row__counts')).toBeNull();
    expect(screen.getByText('Keine Einschätzungen einzelner Kriterien veröffentlicht.')).toBeTruthy();
    expect(container.textContent).not.toContain('Damals nicht im Katalog');
  });

  it('expands the card it controls; the toggle keeps the focus and is described by the source', async () => {
    const { fixture } = await renderRow(vendorEntry());
    const toggle = screen.getByRole('button', { name: 'Details anzeigen' });

    expect(toggle.getAttribute('aria-expanded')).toBe('false');
    expect(toggle.getAttribute('aria-controls')).toBe('card-1');
    expect(document.getElementById(toggle.getAttribute('aria-describedby') ?? '')?.tagName).toBe('H3');

    toggle.focus();
    toggle.click();
    await fixture.whenStable();

    expect(toggle.getAttribute('aria-expanded')).toBe('true');
    expect(toggle.textContent?.trim()).toBe('Details ausblenden');
    expect(document.getElementById('card-1')?.hidden).toBe(false);
    expect(document.activeElement).toBe(toggle);
    await expectNoAxeViolations();
  });
});
