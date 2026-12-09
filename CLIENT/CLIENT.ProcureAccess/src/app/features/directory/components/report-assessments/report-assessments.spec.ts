// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { fireEvent } from '@testing-library/dom';
import { render, screen, within } from '@testing-library/angular';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ContributionCriterion } from '../../models/experience-report';
import { ReportAssessments } from './report-assessment-rules';
import { ReportAssessmentList } from './report-assessments';

const CRITERIA: ContributionCriterion[] = [
  {
    criterionRevisionId: 11,
    number: '9.1.4.3',
    title: 'Kontrast (Minimum)',
    plainLanguageTitle: 'Text hebt sich gut vom Hintergrund ab',
    productPart: null,
    allowedValues: ['fulfilled', 'barrier'],
  },
  {
    criterionRevisionId: 12,
    number: '9.1.2.2',
    title: 'Untertitel (aufgezeichnet)',
    plainLanguageTitle: null,
    productPart: { id: 'video', name: 'Video' },
    allowedValues: ['fulfilled', 'slightRestriction', 'restriction', 'barrier', 'blockade', 'notApplicable'],
  },
];

describe('ReportAssessmentList (S51, R-CTR-03)', () => {
  let announce: ReturnType<typeof vi.fn>;

  async function renderList(assessments: ReportAssessments = new Map()) {
    announce = vi.fn().mockResolvedValue(undefined);
    const changed = vi.fn<(value: ReportAssessments) => void>();
    const rendered = await render(ReportAssessmentList, {
      inputs: { criteria: CRITERIA, layout: 'radios', assessments },
      providers: [
        provideTestTranslations(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
        { provide: A11yAnnouncerService, useValue: { announce } },
      ],
    });
    rendered.fixture.componentInstance.assessments.subscribe(changed);
    return { ...rendered, changed };
  }

  it('INV:SIG-12 shows the note, the search and the groups — „Allgemeine Kriterien“ first — each criterion with its allowed levels only', async () => {
    await renderList();

    expect(screen.getByText(/^Ihre Einschätzungen erscheinen als Liste bei Ihrem Bericht\./)).toBeTruthy();
    expect(screen.getByRole('searchbox', { name: 'In Kriterien suchen' })).toBeTruthy();
    expect(screen.getAllByRole('heading', { level: 2 }).map((heading) => heading.textContent?.trim())).toEqual(['Allgemeine Kriterien', 'Video']);
    const contrast = screen.getByRole('group', { name: 'Text hebt sich gut vom Hintergrund ab' });
    expect(within(contrast).getAllByRole('radio').map((radio) => radio.closest('mat-radio-button')?.textContent?.trim())).toEqual([
      'Erfüllt',
      'Barriere',
      'Nicht eingeschätzt',
    ]);
    expect(within(contrast).getByRole<HTMLInputElement>('radio', { name: 'Nicht eingeschätzt' }).checked).toBe(true);
    await expectNoAxeViolations();
  });

  it('emits a chosen level and a note; „Nicht eingeschätzt“ without a note removes the criterion', async () => {
    const { fixture, changed } = await renderList();

    within(screen.getByRole('group', { name: 'Untertitel (aufgezeichnet)' })).getByRole('radio', { name: 'Blockade' }).click();
    await fixture.whenStable();
    expect([...(changed.mock.lastCall![0])]).toEqual([[12, { value: 'blockade', note: '' }]]);

    within(screen.getByRole('group', { name: 'Untertitel (aufgezeichnet)' })).getByRole('radio', { name: 'Nicht eingeschätzt' }).click();
    await fixture.whenStable();
    expect([...(changed.mock.lastCall![0])]).toEqual([]);
  });

  it('filters by the search text, keeps the hidden choices and announces the count; without a match the empty text', async () => {
    const { fixture } = await renderList(new Map([[12, { value: 'barrier', note: '' }]]));
    const search = screen.getByRole('searchbox', { name: 'In Kriterien suchen' });

    fireEvent.input(search, { target: { value: 'kontrast' } });
    await fixture.whenStable();
    expect(screen.getAllByRole('heading', { level: 2 }).map((heading) => heading.textContent?.trim())).toEqual(['Allgemeine Kriterien']);
    expect(announce).toHaveBeenLastCalledWith('common.results.shown.one', { count: 1 }, { throttleMs: 1000, throttleKey: 'common.results.shown' });

    fireEvent.input(search, { target: { value: 'Tastatur' } });
    await fixture.whenStable();
    expect(screen.getByText('Keine Kriterien passen zu Ihrem Filter.')).toBeTruthy();
    expect(announce).toHaveBeenLastCalledWith('common.results.shown.zero', { count: 0 }, { throttleMs: 1000, throttleKey: 'common.results.shown' });

    fireEvent.input(search, { target: { value: '' } });
    await fixture.whenStable();
    const subtitles = screen.getByRole('group', { name: 'Untertitel (aufgezeichnet)' });
    expect(within(subtitles).getByRole<HTMLInputElement>('radio', { name: 'Barriere' }).checked).toBe(true);
  });
});
