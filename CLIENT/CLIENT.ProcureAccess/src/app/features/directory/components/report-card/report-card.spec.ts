// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ExperienceReport } from '../../models/product-page';
import { experienceReport } from '../../testing/product-page-fixtures';
import { ReportCard } from './report-card';

async function renderCard(report: ExperienceReport) {
  const rendered = await render(ReportCard, { inputs: { report }, providers: [provideTestTranslations(), provideServerTimeZone()] });
  await rendered.fixture.whenStable();
  return rendered;
}

const lines = (container: Element) =>
  [...container.querySelectorAll('article > p')].map((element) => element.textContent?.replace(/\s+/g, ' ').trim());

describe('ReportCard (pa-report-card, S41 „Erfahrungsberichte“)', () => {
  it('INV:SIG-12 shows the type note instead of „Auf Barrierefreiheit geprüft“ (E13)', async () => {
    const { container } = await renderCard(experienceReport());

    expect(screen.getByText('Erfahrungsbericht – beschreibt die eigene Nutzung, keine Prüfung auf Barrierefreiheit.')).toBeTruthy();
    expect(container.textContent).not.toContain('Auf Barrierefreiheit geprüft');
    expect(container.querySelector('pa-tested-status')).toBeNull();
    await expectNoAxeViolations();
  });

  it('INV:SIG-14 has no K1, no counts and no documentation signal; the assessed criteria are a plain list', async () => {
    const { container, fixture } = await renderCard(experienceReport());

    expect(container.querySelector('pa-fulfillment-breakdown, pa-documentation-signal')).toBeNull();
    expect(screen.queryByRole('region')).toBeNull();
    expect(container.textContent).not.toMatch(/Kriterien:|Erfüllt:|\d+ Kriterien|Damals nicht im Katalog/);

    const toggle = screen.getByRole('button', { name: 'Eingeschätzte Kriterien anzeigen (1)' });
    const list = document.getElementById(toggle.getAttribute('aria-controls') ?? '');
    expect(toggle.getAttribute('aria-expanded')).toBe('false');
    expect(list?.hidden).toBe(true);

    toggle.click();
    await fixture.whenStable();

    expect(toggle.getAttribute('aria-expanded')).toBe('true');
    expect(list?.tagName).toBe('DL');
    expect(texts(list!)).toEqual(['Alles mit der Tastatur bedienbar', 'Barriere', 'Der Terminplaner geht nur mit der Maus.']);
    await expectNoAxeViolations();
  });

  it('is an article headed by its source (H4) with publication, version, context, assistive technology and the narrative', async () => {
    const { container } = await renderCard(experienceReport());

    expect(screen.getByRole('article', { name: 'Unabhängige Angaben' })).toBeTruthy();
    expect(screen.getByRole('heading', { level: 4, name: 'Unabhängige Angaben' })).toBeTruthy();
    expect(lines(container)).toEqual([
      'Erfahrungsbericht – beschreibt die eigene Nutzung, keine Prüfung auf Barrierefreiheit.',
      'Veröffentlicht am 21.08.2026 · genutzte Version 4.2',
      'Anwendungstyp: Website oder Webanwendung (von der beitragenden Person angegeben)',
      'Genutzte Hilfsmittel: Screenreader (NVDA), nur Tastatur',
      'Die Stellenausschreibung kann ich gut anlegen.',
    ]);
  });

  it('leaves out what the report does not state, and the narrative once the consent was withdrawn', async () => {
    const { container } = await renderCard(
      experienceReport({ productVersionUsed: null, assistiveTechnologyContext: null, narrative: null, context: null, assessments: [] }),
    );

    expect(lines(container)).toEqual([
      'Erfahrungsbericht – beschreibt die eigene Nutzung, keine Prüfung auf Barrierefreiheit.',
      'Veröffentlicht am 21.08.2026',
    ]);
    expect(screen.queryByRole('button', { name: /Eingeschätzte Kriterien/ })).toBeNull();
  });

  it('INV:DIR-03 notes the age of a stale report (R-ENT-07)', async () => {
    await renderCard(experienceReport({ isStale: true, ageInMonths: 19 }));

    expect(screen.getByRole('note').textContent).toContain('Dieser Eintrag ist 19 Monate alt.');
  });

  it('INV:DIR-03 shows no staleness note for a report the server does not call stale', async () => {
    await renderCard(experienceReport({ isStale: false, ageInMonths: 40 }));

    expect(screen.queryByText(/Monate alt/)).toBeNull();
  });
});

function texts(list: Element): (string | undefined)[] {
  return [...list.querySelectorAll('dt, dd')].map((element) => element.textContent?.trim());
}
