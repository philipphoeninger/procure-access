// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { normalizeDisplayName, profileKindKey, profileKindLabelKey } from './contributor-profile';

describe('normalizeDisplayName (R-CTR-01, S8-12)', () => {
  it.each([
    ['  Leselupe  ', 'Leselupe'],
    ['Lese \t  Lupe', 'Lese Lupe'],
    ['\u00a0Lese\u00a0\u2003Lupe\n', 'Lese Lupe'],
    ['Zoe\u0301', 'Zo\u00e9'],
    ['Zo\u00e9', 'Zo\u00e9'],
    ['LeseLupe', 'LeseLupe'],
    ['', ''],
    ['   ', ''],
  ])('gives %j the normal form %j, as the server does', (value, expected) => {
    expect(normalizeDisplayName(value)).toBe(expected);
  });
});

describe('profile kind keys', () => {
  it('names the option of S50 and the short label of the directory', () => {
    expect(profileKindKey('auditor')).toBe('contribute.profile.kind.auditor');
    expect(profileKindLabelKey('auditor')).toBe('signals.source.kind.auditor');
  });
});
