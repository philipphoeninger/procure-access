// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { BreakpointObserver } from '@angular/cdk/layout';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { render, screen, within } from '@testing-library/angular';
import { of } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { DirectoryComparison, EntryAssessment } from '../../models/product-page';
import { ASSESSMENTS, COMPARISON } from '../../testing/product-page-fixtures';
import { assessmentFilters, EntryAssessments, filterAssessments } from './entry-assessments';

const FRAME_TITLES = [
  'Formulare lassen sich vollständig mit der Tastatur bedienen',
  'Inhalte bleiben bei 200 % Vergrößerung vollständig nutzbar',
  'Fehlermeldungen werden dem betroffenen Eingabefeld zugeordnet und vorgelesen',
  'Videos haben Untertitel',
  'Dokumente zum Herunterladen sind barrierefreie PDF-Dateien',
];

/** A compared list in another release: the last criterion of the list was not in the entry's release. */
const COMPARED_ROWS: EntryAssessment[] = [
  ...ASSESSMENTS.slice(0, 2),
  { criterionRevisionId: 31, number: '9.4.1.3', title: 'Statusmeldungen werden angesagt', plainLanguageTitle: null, value: 'notCovered', note: null },
];

describe('EntryAssessments (S42 „Einschätzung je Kriterium“)', () => {
  let announce: ReturnType<typeof vi.fn>;

  async function renderTable(wide: boolean, assessments: EntryAssessment[] = ASSESSMENTS, comparison: DirectoryComparison | null = null) {
    announce = vi.fn().mockResolvedValue(undefined);
    const rendered = await render(EntryAssessments, {
      inputs: { assessments, release: '2026.1', comparison },
      providers: [
        provideTestTranslations(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: BreakpointObserver, useValue: { observe: () => of({ matches: wide }), isMatched: () => wide } },
        { provide: A11yAnnouncerService, useValue: { announce } },
      ],
    });
    await rendered.fixture.whenStable();
    return rendered;
  }

  async function chooseFilter(fixture: { whenStable(): Promise<unknown> }, option: string) {
    screen.getByRole('combobox', { name: 'Anzeigen' }).click();
    await fixture.whenStable();
    screen.getByRole('option', { name: option }).click();
    await fixture.whenStable();
  }

  const tableRows = () =>
    within(screen.getByRole('table'))
      .getAllByRole('row')
      .slice(1)
      .map((row) => within(row).getAllByRole('cell').map((cell) => cell.textContent?.trim()));

  it('INV:A11Y-01 is a region with the H2, the intro, the legend and the select „Anzeigen“, then from 600 px a table in catalog order (Handoff §5.2 S42)', async () => {
    await renderTable(true);

    const section = screen.getByRole('region', { name: 'Einschätzung je Kriterium' });
    expect(within(section).getByRole('heading', { level: 2, name: 'Einschätzung je Kriterium' }).id).toBe('einschaetzung-je-kriterium');
    expect(within(section).getByText('Eingeschätzt nach Katalogversion 2026.1. Die Begründungen stammen von der veröffentlichenden Stelle.')).toBeTruthy();
    expect(within(section).getByRole('button', { name: 'Was bedeuten die Bewertungsstufen?' }).getAttribute('aria-expanded')).toBe('false');
    expect(screen.getByRole('combobox', { name: 'Anzeigen' }).textContent).toContain('Alle Einschätzungen');

    const table = screen.getByRole('table', { name: 'Einschätzung je Kriterium' });
    expect(table.getAttribute('aria-describedby')).toBe('einschaetzung-je-kriterium-intro');
    expect(within(table).getAllByRole('columnheader').map((header) => header.textContent?.trim())).toEqual(['Kriterium', 'Einschätzung', 'Begründung']);
    expect(within(table).getAllByRole('columnheader').every((header) => header.getAttribute('scope') === 'col')).toBe(true);
    expect(tableRows().map((row) => row[0])).toEqual(FRAME_TITLES);
    expect(tableRows()[0]).toEqual([FRAME_TITLES[0], 'Erfüllt', ASSESSMENTS[0].note]);
    // An empty rationale is an empty cell
    expect(tableRows()[4]).toEqual([FRAME_TITLES[4], 'Nicht eingeschätzt', '']);
    await expectNoAxeViolations();
  });

  it('INV:A11Y-09 is a list below 600 px: per criterion an H3 and Einschätzung / Begründung, an empty rationale left out (Handoff §2.6)', async () => {
    await renderTable(false);

    expect(screen.queryByRole('table')).toBeNull();
    const list = screen.getByRole('list', { name: 'Einschätzung je Kriterium' });
    const items = within(list).getAllByRole('listitem');
    expect(items.map((item) => within(item).getByRole('heading', { level: 3 }).textContent?.trim())).toEqual(FRAME_TITLES);
    expect([...items[1].querySelectorAll('dt, dd')].map((element) => element.textContent?.trim())).toEqual([
      'Einschätzung',
      'Einschränkung',
      'Begründung',
      'Der Terminkalender erfordert bei 200 % waagerechtes Scrollen.',
    ]);
    expect([...items[4].querySelectorAll('dt, dd')].map((element) => element.textContent?.trim())).toEqual(['Einschätzung', 'Nicht eingeschätzt']);
    await expectNoAxeViolations();
  });

  it('INV:SIG-02 offers every level in scale order and filters the rows without reordering them, never sorting by assessment (S7-29 D3 (a))', async () => {
    const { fixture } = await renderTable(true);

    screen.getByRole('combobox', { name: 'Anzeigen' }).click();
    await fixture.whenStable();
    expect(screen.getAllByRole('option').map((option) => option.textContent?.trim())).toEqual([
      'Alle Einschätzungen',
      'Erfüllt',
      'Leichte Einschränkung',
      'Einschränkung',
      'Barriere',
      'Blockade',
      'Nicht anwendbar',
      'Nicht eingeschätzt',
    ]);
    screen.getByRole('option', { name: 'Blockade' }).click();
    await fixture.whenStable();

    expect(tableRows().map((row) => row[0])).toEqual([FRAME_TITLES[2]]);
    expect(announce).toHaveBeenLastCalledWith('common.results.shown.one', { count: 1 }, { throttleMs: 1000, throttleKey: 'common.results.shown' });
    expect(screen.queryByRole('columnheader', { name: /sortier/i })).toBeNull();
    expect(screen.getAllByRole('columnheader').every((header) => header.getAttribute('aria-sort') === null)).toBe(true);
  });

  it('shows „Keine Kriterien passen zu Ihrem Filter.“ and announces none when no row has the level (U187)', async () => {
    const { fixture } = await renderTable(false);

    await chooseFilter(fixture, 'Barriere');

    expect(screen.getByText('Keine Kriterien passen zu Ihrem Filter.')).toBeTruthy();
    expect(screen.queryByRole('list', { name: 'Einschätzung je Kriterium' })).toBeNull();
    expect(announce).toHaveBeenLastCalledWith('common.results.shown.zero', { count: 0 }, expect.anything());

    await chooseFilter(fixture, 'Alle Einschätzungen');
    expect(within(screen.getByRole('list', { name: 'Einschätzung je Kriterium' })).getAllByRole('listitem')).toHaveLength(5);
    expect(announce).toHaveBeenLastCalledWith('common.results.shown', { count: 5 }, expect.anything());
  });

  it('INV:CAT-04 with a compared list names it, offers „Damals nicht im Katalog“ and explains such a row — never as „Nicht eingeschätzt“ (S7-29 D2 (a))', async () => {
    const { fixture } = await renderTable(true, COMPARED_ROWS, COMPARISON);

    expect(screen.getByText('Abgleich mit Ihrer Kriterienliste „HR-Software 2027“')).toBeTruthy();
    expect(screen.getByRole('table').getAttribute('aria-describedby')).toBe('einschaetzung-je-kriterium-intro einschaetzung-je-kriterium-compared');
    expect(tableRows()[2]).toEqual([
      'Statusmeldungen werden angesagt',
      'Damals nicht im Katalog',
      'Das Kriterium kam nach der Veröffentlichung in den Katalog. Das ist kein Mangel des Produkts.',
    ]);

    await chooseFilter(fixture, 'Damals nicht im Katalog');
    expect(tableRows().map((row) => row[0])).toEqual(['Statusmeldungen werden angesagt']);
    await chooseFilter(fixture, 'Nicht eingeschätzt');
    expect(screen.getByText('Keine Kriterien passen zu Ihrem Filter.')).toBeTruthy();
    await expectNoAxeViolations();
  });

  it('INV:CAT-04 offers „Damals nicht im Katalog“ only with a compared list', () => {
    expect(assessmentFilters(false)).not.toContain('notCovered');
    expect(assessmentFilters(true).at(-1)).toBe('notCovered');
  });

  it('filters in the order the rows were sent', () => {
    const rows = [ASSESSMENTS[2], ASSESSMENTS[0], { ...ASSESSMENTS[1], value: 'blockade' as const }];
    expect(filterAssessments(rows, 'blockade').map((row) => row.criterionRevisionId)).toEqual([13, 12]);
    expect(filterAssessments(rows, 'all')).toBe(rows);
  });

  it('goes back to „Alle Einschätzungen“ when other rows arrive (another version)', async () => {
    const { fixture } = await renderTable(true);
    await chooseFilter(fixture, 'Blockade');

    fixture.componentRef.setInput('assessments', ASSESSMENTS.slice(0, 2));
    await fixture.whenStable();

    expect(screen.getByRole('combobox', { name: 'Anzeigen' }).textContent).toContain('Alle Einschätzungen');
    expect(tableRows()).toHaveLength(2);
  });
});
