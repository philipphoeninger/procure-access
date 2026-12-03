// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { TestEvidenceSummary } from '../signals';
import { TestedStatus } from './tested-status';

const EVIDENCE: TestEvidenceSummary = {
  kind: 'procedure',
  testType: 'BIT inklusiv Software-Test',
  testedBy: 'Prüfstelle Beispiel',
  testDate: '2026-03-14',
  testedVersion: null,
  evidenceUrl: null,
};

async function renderStatus(tested: boolean, testEvidences: TestEvidenceSummary[] = []) {
  const rendered = await render(TestedStatus, { inputs: { tested, testEvidences }, providers: [provideTestTranslations()] });
  await rendered.fixture.whenStable();
  return rendered;
}

const value = (container: Element) => container.querySelector('.pa-tested-status__value')?.textContent?.replace(/\s+/g, ' ').trim();

describe('TestedStatus (K4 pa-tested-status, Handoff §4.4)', () => {
  it('INV:SIG-11 always shows „Auf Barrierefreiheit geprüft: Ja“ for a tested entry, never hidden', async () => {
    const yes = await renderStatus(true, [EVIDENCE]);
    expect(value(yes.container)).toBe('Auf Barrierefreiheit geprüft: Ja');
    expect(yes.container.querySelector('[hidden], details, [aria-expanded]')).toBeNull();
    await expectNoAxeViolations();
  });

  it('INV:SIG-11 always shows „Auf Barrierefreiheit geprüft: Nein“ for an untested entry, never hidden and never „Nicht bekannt“', async () => {
    const no = await renderStatus(false);
    expect(value(no.container)).toBe('Auf Barrierefreiheit geprüft: Nein');
    expect(screen.getByText('Zu diesem Eintrag wurde keine Prüfung angegeben.')).toBeTruthy();
    expect(no.container.textContent).not.toContain('Nicht bekannt');
    expect(no.container.querySelector('[hidden], details, [aria-expanded]')).toBeNull();
    await expectNoAxeViolations();
  });

  it('lists one line per evidence with procedure, tester and German date (UX copy U61)', async () => {
    await renderStatus(true, [EVIDENCE, { ...EVIDENCE, testType: 'BIK BITV-Test (Web)', testedBy: 'BIK', testDate: '2026-01-05' }]);

    expect(screen.getAllByRole('listitem').map((item) => item.textContent?.trim())).toEqual([
      'BIT inklusiv Software-Test – Prüfstelle Beispiel, 14.03.2026',
      'BIK BITV-Test (Web) – BIK, 05.01.2026',
    ]);
  });

  it('leaves out a missing tester or date with its separator and names an own test', async () => {
    await renderStatus(true, [
      { ...EVIDENCE, testedBy: null },
      { ...EVIDENCE, testDate: null },
      { ...EVIDENCE, kind: 'own', testType: null, testedBy: null, testDate: null },
    ]);

    expect(screen.getAllByRole('listitem').map((item) => item.textContent?.trim())).toEqual([
      'BIT inklusiv Software-Test, 14.03.2026',
      'BIT inklusiv Software-Test – Prüfstelle Beispiel',
      'Eigene Prüfung ohne festes Verfahren',
    ]);
  });

  it('shows only „Ja“ when a tested entry names no evidence', async () => {
    await renderStatus(true);
    expect(screen.queryByRole('list')).toBeNull();
  });

  it('shows no evidence with „Nein“', async () => {
    await renderStatus(false, [EVIDENCE]);
    expect(screen.queryByRole('list')).toBeNull();
  });
});
