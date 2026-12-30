// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideAppSettings } from '@app/testing/provide-app-settings';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { AdviceNote, AdviceNoteKey } from './advice-note';

describe('pa-advice-note (R-ADV-01, S9-20)', () => {
  function show(adviceUrl: string | null, textKey: AdviceNoteKey = 'directory.empty.werteit') {
    return render(AdviceNote, { inputs: { textKey }, providers: [provideTestTranslations(), provideAppSettings({ adviceUrl })] });
  }

  it('INV:A11Y-01 links a web address in a new tab, says so and passes no referrer', async () => {
    await show('https://beratung.example/kontakt');

    expect(screen.getByText(/^Sie brauchen Unterstützung bei der Produktauswahl\? Das Projekt WERTE\.IT berät Sie\./)).toBeTruthy();
    const link = screen.getByRole('link', { name: 'Zur Beratung des Projekts WERTE.IT (öffnet in neuem Tab)' });
    expect(link.getAttribute('href')).toBe('https://beratung.example/kontakt');
    expect(link.getAttribute('target')).toBe('_blank');
    expect(link.getAttribute('rel')).toBe('noopener noreferrer');
    await expectNoAxeViolations();
  });

  it('links a mail address without a new tab', async () => {
    await show('mailto:beratung@werte-it.example', 'projects.detail.noResults.werteit');

    expect(screen.getByText(/^Sie finden keine passenden Produkte\? Das Projekt WERTE\.IT berät Sie gern\./)).toBeTruthy();
    const link = screen.getByRole('link', { name: 'Zur Beratung des Projekts WERTE.IT' });
    expect(link.getAttribute('href')).toBe('mailto:beratung@werte-it.example');
    expect(link.hasAttribute('target')).toBe(false);
  });

  it('renders nothing while no address is configured', async () => {
    const { container } = await show(null);

    expect(container.textContent).toBe('');
    expect(screen.queryByRole('link')).toBeNull();
  });
});
