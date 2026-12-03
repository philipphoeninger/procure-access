// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { SourceChannel } from '../signals';
import { SourceLabel } from './source-label';

async function renderLabel(channel: SourceChannel, headingLevel: 3 | 4 | null = null) {
  const rendered = await render(SourceLabel, {
    inputs: { channel, displayName: 'Prüfhaus Nord', kind: 'auditor', headingLevel },
    providers: [provideTestTranslations()],
  });
  await rendered.fixture.whenStable();
  return rendered;
}

describe('SourceLabel (K3 pa-source-label, Handoff §4.3)', () => {
  it('names the channel and who published, as plain text by default', async () => {
    const { container } = await renderLabel('vendorOrAuditor');

    expect(screen.getByText('Angaben der Anbieterseite').tagName).toBe('P');
    expect(screen.queryByRole('heading')).toBeNull();
    expect(container.querySelector('.pa-source-label__by')?.textContent?.trim()).toBe('veröffentlicht von Prüfhaus Nord · Prüfstelle im Auftrag');
    await expectNoAxeViolations();
  });

  it('explains the channel in a disclosure described by the publisher line (7f V5)', async () => {
    const { fixture } = await renderLabel('independent');
    const button = screen.getByRole('button', { name: 'Was bedeutet das?' });
    const panel = document.getElementById(button.getAttribute('aria-controls') ?? '');

    expect(button.getAttribute('aria-expanded')).toBe('false');
    expect(document.getElementById(button.getAttribute('aria-describedby') ?? '')?.textContent).toContain('Prüfhaus Nord');
    expect(panel?.hidden).toBe(true);

    button.click();
    await fixture.whenStable();

    expect(button.getAttribute('aria-expanded')).toBe('true');
    expect(panel?.hidden).toBe(false);
    expect(panel?.textContent).toContain('Der Anbieter hat sie nicht freigegeben.');
    await expectNoAxeViolations();
  });

  // Both channels render the same elements with the same classes; only the text differs (PRD §7)
  const SAME_MARKUP = ['pa-source-label__line', 'pa-source-label__label', 'pa-source-label__by', 'pa-source-label__toggle', 'pa-source-label__explain'];
  const markup = (container: Element) =>
    [...container.querySelectorAll('[class*="pa-source-label__"]')].map((element) =>
      [...element.classList].find((name) => name.startsWith('pa-source-label__')),
    );

  it('heads a card when asked (Kanal 1)', async () => {
    const { container } = await renderLabel('vendorOrAuditor', 4);

    expect(screen.getByRole('heading', { level: 4, name: 'Angaben der Anbieterseite' })).toBeTruthy();
    expect(markup(container)).toEqual(SAME_MARKUP);
  });

  it('heads a card when asked (Kanal 2) with the same markup as Kanal 1 (PRD §7)', async () => {
    const { container } = await renderLabel('independent', 4);

    expect(screen.getByRole('heading', { level: 4, name: 'Unabhängige Angaben' })).toBeTruthy();
    expect(markup(container)).toEqual(SAME_MARKUP);
  });
});
