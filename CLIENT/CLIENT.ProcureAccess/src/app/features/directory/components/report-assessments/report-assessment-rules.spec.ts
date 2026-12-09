// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ContributionCriterion } from '../../models/experience-report';
import {
  assessmentsToSend,
  criterionTitle,
  groupCriteria,
  hasTooLongNote,
  keptAssessments,
  matchesSearch,
  optionalText,
  ReportAssessmentDraft,
} from './report-assessment-rules';

const ALL = ['fulfilled', 'slightRestriction', 'restriction', 'barrier', 'blockade', 'notApplicable'] as const;

function criterion(id: number, part: string | null, changes: Partial<ContributionCriterion> = {}): ContributionCriterion {
  return {
    criterionRevisionId: id,
    number: `9.${id}`,
    title: `Kriterium ${id}`,
    plainLanguageTitle: null,
    productPart: part === null ? null : { id: part, name: part === 'base' ? 'Basisfunktionalität' : 'Audio' },
    allowedValues: [...ALL],
    ...changes,
  };
}

describe('report assessment rules (S51, R-CTR-03)', () => {
  it('groups by product part: the criteria of no part first, then each part in catalog order', () => {
    const groups = groupCriteria([criterion(1, 'base'), criterion(2, null), criterion(3, 'audio'), criterion(4, 'base'), criterion(5, null)]);

    expect(groups.map((group) => [group.id, group.name, group.criteria.map((c) => c.criterionRevisionId)])).toEqual([
      ['', null, [2, 5]],
      ['base', 'Basisfunktionalität', [1, 4]],
      ['audio', 'Audio', [3]],
    ]);
  });

  it('leaves out the general group when every criterion has a part, and every group without criteria', () => {
    expect(groupCriteria([criterion(1, 'base')]).map((group) => group.id)).toEqual(['base']);
    expect(groupCriteria([])).toEqual([]);
  });

  it('searches number, title and plain-language title without regard to case; an empty text matches all', () => {
    const plain = criterion(7, null, { title: 'Kontrast von Text', plainLanguageTitle: 'Gut lesbare Schrift' });

    expect(matchesSearch(plain, 'KONTRAST')).toBe(true);
    expect(matchesSearch(plain, 'lesbare')).toBe(true);
    expect(matchesSearch(plain, '9.7')).toBe(true);
    expect(matchesSearch(plain, '  ')).toBe(true);
    expect(matchesSearch(plain, 'Audio')).toBe(false);
    expect(criterionTitle(plain)).toBe('Gut lesbare Schrift');
    expect(criterionTitle(criterion(8, null))).toBe('Kriterium 8');
  });

  it('INV:CAT-15 keeps what other app types still offer: the note always, the level while allowed; drops the rest', () => {
    const drafts = new Map<number, ReportAssessmentDraft>([
      [1, { value: 'barrier', note: 'Formular' }],
      [2, { value: 'notApplicable', note: '' }],
      [3, { value: 'fulfilled', note: 'weg' }],
    ]);
    const offered = [criterion(1, null), criterion(2, null, { allowedValues: ['fulfilled', 'barrier'] })];

    expect([...keptAssessments(drafts, offered)]).toEqual([
      [1, { value: 'barrier', note: 'Formular' }],
      [2, { value: 'unknown', note: '' }],
    ]);
  });

  it('INV:CAT-15 sends only assessed criteria in the offered order, the note trimmed and only when there is one', () => {
    const drafts = new Map<number, ReportAssessmentDraft>([
      [2, { value: 'barrier', note: '  nur mit Maus  ' }],
      [1, { value: 'fulfilled', note: '   ' }],
      [3, { value: 'unknown', note: 'nicht eingeschätzt' }],
    ]);

    expect(assessmentsToSend(drafts, [criterion(1, null), criterion(2, null), criterion(3, null)])).toEqual([
      { criterionRevisionId: 1, value: 'fulfilled' },
      { criterionRevisionId: 2, value: 'barrier', note: 'nur mit Maus' },
    ]);
  });

  it('finds a too long note only at an assessed criterion, counted after trimming', () => {
    const long = 'x'.repeat(1001);

    expect(hasTooLongNote(new Map([[1, { value: 'barrier', note: long }]]), 1000)).toBe(true);
    expect(hasTooLongNote(new Map([[1, { value: 'barrier', note: ` ${'x'.repeat(1000)} ` }]]), 1000)).toBe(false);
    expect(hasTooLongNote(new Map([[1, { value: 'unknown', note: long }]]), 1000)).toBe(false);
  });

  it('sends an optional text trimmed, an empty one not at all', () => {
    expect(optionalText('  NVDA ')).toBe('NVDA');
    expect(optionalText('   ')).toBeUndefined();
  });
});
