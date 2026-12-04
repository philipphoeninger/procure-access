// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { provideRouter } from '@angular/router';
import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';
import {
  DirectoryFulfillmentCounts,
  FulfillmentBreakdown,
  FulfillmentDetailsLink,
  FulfillmentScope,
  WorkspaceFulfillmentCounts,
} from './fulfillment-breakdown';

const COUNTS: WorkspaceFulfillmentCounts = {
  fulfilled: 22,
  slightRestriction: 3,
  restriction: 6,
  barrier: 2,
  blockade: 1,
  notApplicable: 0,
  unknown: 10,
};

const DIRECTORY_COUNTS: DirectoryFulfillmentCounts = { ...COUNTS, notCovered: 0 };

const SEVEN_TERMS = ['Erfüllt', 'Leichte Einschränkung', 'Einschränkung', 'Barriere', 'Blockade', 'Nicht anwendbar', 'Nicht eingeschätzt'];

interface Inputs {
  counts: WorkspaceFulfillmentCounts | DirectoryFulfillmentCounts | null;
  scope?: FulfillmentScope;
  listName?: string;
  entryRelease?: string | null;
  configurationRelease?: string | null;
  headingLevel?: 3 | 4;
  details?: FulfillmentDetailsLink | null;
}

async function setUp(inputs: Inputs) {
  const rendered = await render(FulfillmentBreakdown, {
    inputs: { listName: 'HR-Software 2027', ...inputs },
    providers: [provideTestTranslations(), provideRouter([])],
  });
  await rendered.fixture.whenStable();
  return rendered;
}

const rows = (container: Element) =>
  [...container.querySelectorAll('dl > div')].map((row) => [
    row.querySelector('dt')?.textContent?.trim(),
    row.querySelector('dd')?.textContent?.trim(),
  ]);

const noVerdict = (container: Element) => {
  expect(container.textContent).not.toMatch(/%|gesamt|Summe|konform/i);
  expect(container.querySelector('progress, meter, [role="progressbar"], [role="meter"], svg, canvas, img')).toBeNull();
};

describe('FulfillmentBreakdown (K1 pa-fulfillment-breakdown, Handoff §4.1)', () => {
  describe('scope workspace (S34)', () => {
    it('INV:SIG-13 shows exactly seven rows in the fixed order of the scale, zero and singular included (SIG-08, tagged with step 6)', async () => {
      const { container } = await setUp({ counts: COUNTS });

      expect(rows(container)).toEqual([
        ['Erfüllt', '22 Kriterien'],
        ['Leichte Einschränkung', '3 Kriterien'],
        ['Einschränkung', '6 Kriterien'],
        ['Barriere', '2 Kriterien'],
        ['Blockade', '1 Kriterium'],
        ['Nicht anwendbar', '0 Kriterien'],
        ['Nicht eingeschätzt', '10 Kriterien'],
      ]);
      // No eighth row in the workspace: the assessment is pinned to the list's release (SIG-13)
      expect(container.textContent).not.toContain('Damals nicht im Katalog');
      await expectNoAxeViolations();
    });

    it('keeps the order when the values would sort differently, and shows no total or share (SIG-08)', async () => {
      const { container } = await setUp({ counts: { ...COUNTS, fulfilled: 0, unknown: 46 } });

      expect(rows(container).map(([term]) => term)).toEqual(SEVEN_TERMS);
      noVerdict(container);
    });

    it('is a region named by its title, the list, introduced as the organisation’s own assessment; the title fits under an H3', async () => {
      await setUp({ counts: COUNTS, headingLevel: 4 });

      expect(screen.getByRole('region', { name: 'Ihre Einschätzung nach „HR-Software 2027“' })).toBeTruthy();
      expect(screen.getByRole('heading', { level: 4, name: 'Ihre Einschätzung nach „HR-Software 2027“' })).toBeTruthy();
      expect(screen.getByText('So haben Sie die Kriterien Ihrer Liste bisher eingeschätzt:').tagName).toBe('P');
    });
  });

  describe('scopes public and configuration (directory)', () => {
    it('INV:SIG-08 shows all eight rows in fixed order, „Damals nicht im Katalog“ last and also at 0, with no total, share or grouping', async () => {
      const { container } = await setUp({ counts: DIRECTORY_COUNTS, scope: 'public' });

      expect(rows(container)).toEqual([
        ['Erfüllt', '22 Kriterien'],
        ['Leichte Einschränkung', '3 Kriterien'],
        ['Einschränkung', '6 Kriterien'],
        ['Barriere', '2 Kriterien'],
        ['Blockade', '1 Kriterium'],
        ['Nicht anwendbar', '0 Kriterien'],
        ['Nicht eingeschätzt', '10 Kriterien'],
        ['Damals nicht im Katalog', '0 Kriterien'],
      ]);
      // The explanation only when the value is above 0 (Handoff §4.1)
      expect(container.textContent).not.toContain('Das ist kein Mangel des Produkts.');
      noVerdict(container);
      await expectNoAxeViolations();
    });

    it('INV:SIG-08 keeps the order whatever the values, and explains „Damals nicht im Katalog“ in its own block when above 0 (CAT-04)', async () => {
      const { container } = await setUp({
        counts: { ...DIRECTORY_COUNTS, fulfilled: 0, unknown: 0, notCovered: 40 },
        scope: 'configuration',
        entryRelease: '2026.1',
        configurationRelease: '2026.2',
      });

      expect(rows(container).map(([term]) => term)).toEqual([...SEVEN_TERMS, 'Damals nicht im Katalog']);
      const notCovered = container.querySelector('.pa-fulfillment__row--not-covered');
      expect(notCovered?.querySelector('dt')?.textContent?.trim()).toBe('Damals nicht im Katalog');
      expect(notCovered?.textContent).toContain('Diese Kriterien gab es noch nicht, als der Eintrag veröffentlicht wurde.');
      noVerdict(container);
    });

    it('INV:SIG-09 is a region named by its title „Eingeschätzte Kriterien“ in the public scope', async () => {
      await setUp({ counts: DIRECTORY_COUNTS, scope: 'public', headingLevel: 4 });
      expect(screen.getByRole('region', { name: 'Eingeschätzte Kriterien' })).toBeTruthy();
      expect(screen.getByText('So wurden die Kriterien in diesem Eintrag eingeschätzt:')).toBeTruthy();
    });

    it('INV:SIG-09 is a region named after the compared list in the configuration scope', async () => {
      await setUp({ counts: DIRECTORY_COUNTS, scope: 'configuration', headingLevel: 4 });
      expect(screen.getByRole('region', { name: 'Abgleich mit Ihrer Kriterienliste „HR-Software 2027“' })).toBeTruthy();
      expect(screen.getByRole('heading', { level: 4 })).toBeTruthy();
      expect(screen.getByText('So wurden die Kriterien Ihrer Liste in diesem Eintrag eingeschätzt:')).toBeTruthy();
    });

    it('names both releases when the entry’s and the list’s differ', async () => {
      await setUp({ counts: DIRECTORY_COUNTS, scope: 'configuration', entryRelease: '2026.1', configurationRelease: '2026.2' });
      expect(screen.getByText('Eingeschätzt nach Katalogversion 2026.1. Ihre Liste nutzt Version 2026.2.')).toBeTruthy();
    });

    it('names no release when both are the same', async () => {
      const { container } = await setUp({ counts: DIRECTORY_COUNTS, scope: 'configuration', entryRelease: '2026.2', configurationRelease: '2026.2' });
      expect(container.textContent).not.toContain('Eingeschätzt nach Katalogversion');
    });

    it('names no release without a list', async () => {
      const { container } = await setUp({ counts: DIRECTORY_COUNTS, scope: 'public', entryRelease: '2026.1', configurationRelease: '2026.2' });
      expect(container.textContent).not.toContain('Eingeschätzt nach Katalogversion');
    });

    it('INV:PUB-14 keeps region and heading and says „Keine Einschätzungen …“ instead of the counts for an entry without assessments (D2)', async () => {
      const { container } = await setUp({ counts: null, scope: 'public' });

      expect(screen.getByRole('region', { name: 'Eingeschätzte Kriterien' })).toBeTruthy();
      expect(screen.getByText('Keine Einschätzungen einzelner Kriterien veröffentlicht.')).toBeTruthy();
      expect(container.querySelector('dl')).toBeNull();
      await expectNoAxeViolations();
    });

    const DETAILS: FulfillmentDetailsLink = { path: '/eintraege/e-1', fragment: 'einschaetzung-je-kriterium', describedBy: 'card-by' };

    it('links „Einschätzung je Kriterium anzeigen“ to the table on S42 when the card asks for it (R-ENT-09, U200)', async () => {
      await setUp({ counts: DIRECTORY_COUNTS, scope: 'public', details: DETAILS });

      const link = screen.getByRole('link', { name: 'Einschätzung je Kriterium anzeigen' });
      expect(link.getAttribute('href')).toBe('/eintraege/e-1#einschaetzung-je-kriterium');
      expect(link.getAttribute('aria-describedby')).toBe('card-by');
    });

    it('links to the table in the configuration scope too', async () => {
      await setUp({ counts: DIRECTORY_COUNTS, scope: 'configuration', details: DETAILS });
      expect(screen.getByRole('link', { name: 'Einschätzung je Kriterium anzeigen' })).toBeTruthy();
    });

    it('offers no link to the table without counts (D2)', async () => {
      await setUp({ counts: null, scope: 'public', details: DETAILS });
      expect(screen.queryByRole('link')).toBeNull();
    });

    it('offers no link without the card asking for one', async () => {
      await setUp({ counts: DIRECTORY_COUNTS, scope: 'public' });
      expect(screen.queryByRole('link')).toBeNull();
    });

    it('offers no link in the workspace', async () => {
      await setUp({ counts: COUNTS, scope: 'workspace', details: DETAILS });
      expect(screen.queryByRole('link')).toBeNull();
    });
  });
});
