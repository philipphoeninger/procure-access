// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { TestEvidenceSummary } from '../signals';
import { DocumentationSignal } from './documentation-signal';

const EVIDENCE: TestEvidenceSummary = {
  kind: 'procedure',
  testType: 'BIT inklusiv Software-Test',
  testedBy: null,
  testDate: null,
  testedVersion: null,
  evidenceUrl: null,
};

async function renderSignal(testEvidences: TestEvidenceSummary[], headingLevel: 3 | 4 = 3) {
  const rendered = await render(DocumentationSignal, { inputs: { testEvidences, headingLevel }, providers: [provideTestTranslations()] });
  await rendered.fixture.whenStable();
  return rendered;
}

describe('DocumentationSignal (K2 pa-documentation-signal, Handoff §4.2)', () => {
  it('INV:SIG-09 is a region of its own, named „Welche Nachweise gibt es?“', async () => {
    await renderSignal([EVIDENCE]);

    const region = screen.getByRole('region', { name: 'Welche Nachweise gibt es?' });
    expect(region.querySelector('h3')?.textContent?.trim()).toBe('Welche Nachweise gibt es?');
    expect(region.textContent).not.toMatch(/Erfüllt|Kriterien/);
    await expectNoAxeViolations();
  });

  it('says no report was stated until conformance reports exist (O-33; owner decision S7-28 5 (a))', async () => {
    await renderSignal([]);

    expect(screen.getByText('Kein Konformitätsbericht angegeben')).toBeTruthy();
    expect(screen.queryByText(/Art der Prüfung/)).toBeNull();
    expect(screen.queryByRole('link')).toBeNull();
  });

  it('names the procedures of all evidences in the delivered order, an own test included', async () => {
    await renderSignal([EVIDENCE, { ...EVIDENCE, kind: 'other', testType: 'Hausinterner Test' }, { ...EVIDENCE, kind: 'own', testType: null }], 4);

    expect(screen.getByRole('heading', { level: 4 })).toBeTruthy();
    expect(screen.getByText('Art der Prüfung: BIT inklusiv Software-Test, Hausinterner Test, Eigene Prüfung ohne festes Verfahren')).toBeTruthy();
  });

  it('explains a conformance report in a disclosure, not a tooltip', async () => {
    const { fixture } = await renderSignal([]);
    const toggle = screen.getByRole('button', { name: 'Was sagt ein Konformitätsbericht aus?' });
    const panel = document.getElementById(toggle.getAttribute('aria-controls') ?? '');

    expect(toggle.getAttribute('aria-expanded')).toBe('false');
    expect(panel?.hidden).toBe(true);

    toggle.click();
    await fixture.whenStable();

    expect(toggle.getAttribute('aria-expanded')).toBe('true');
    expect(panel?.hidden).toBe(false);
    expect(panel?.textContent).toContain('nicht darüber, wie gut es Ihre Anforderungen erfüllt');
    expect(document.querySelector('[title], [matTooltip]')).toBeNull();
  });
});
