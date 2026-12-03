// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { filledOnly, omitMissing } from './omit-missing';

describe('omitMissing (UX copy: missing parts left out with their separator)', () => {
  const evidence = '{{testType}} – {{testedBy}}, {{date}}';
  const context = 'Anwendungstyp: {{appTypes}} · Verwendungszweck: {{useCases}}';

  it('keeps a text without placeholders', () => {
    expect(omitMissing('BIT inklusiv Software-Test – Prüfstelle Beispiel, 14.03.2026')).toBe(
      'BIT inklusiv Software-Test – Prüfstelle Beispiel, 14.03.2026',
    );
  });

  it('drops a missing tester or date with the separator before it', () => {
    expect(omitMissing(evidence.replace('{{testType}}', 'T').replace('{{date}}', '14.03.2026'))).toBe('T, 14.03.2026');
    expect(omitMissing(evidence.replace('{{testType}}', 'T').replace('{{testedBy}}', 'P'))).toBe('T – P');
    expect(omitMissing(evidence.replace('{{testType}}', 'T'))).toBe('T');
  });

  it('drops a missing part with its label, also the first one', () => {
    expect(omitMissing(context.replace('{{appTypes}}', 'Website'))).toBe('Anwendungstyp: Website');
    expect(omitMissing(context.replace('{{useCases}}', 'Personal'))).toBe('Verwendungszweck: Personal');
  });

  it('keeps commas inside a value', () => {
    expect(omitMissing(context.replace('{{appTypes}}', 'Website, App'))).toBe('Anwendungstyp: Website, App');
  });
});

describe('filledOnly', () => {
  it('leaves out null, undefined and empty values', () => {
    expect(filledOnly({ a: 'x', b: null, c: undefined, d: '' })).toEqual({ a: 'x' });
  });
});
