// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { render, screen } from '@testing-library/angular';

import { expectNoAxeViolations } from '@app/testing/axe';
import { provideServerTimeZone } from '@app/testing/provide-server-time-zone';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { MyContribution } from '../../models/my-contributions';
import { ContributionItem } from './contribution-item';

const REPORT: MyContribution = {
  entryId: 'e-1',
  softwareProductId: 'p-1',
  productName: 'BewerberPro',
  kind: 'experienceReport',
  profile: { displayName: 'Lesewelt', kind: 'individual' },
  publishedAt: '2026-08-21T09:00:00+00:00',
  versionNumber: 1,
  state: 'published',
  withdrawnAt: null,
};

const TEST_RESULT: MyContribution = {
  ...REPORT,
  entryId: 'e-2',
  softwareProductId: 'p-2',
  productName: 'PersonalPlus Recruiting',
  kind: 'testResult',
  profile: { displayName: 'Beispiel IT eG', kind: 'vendor' },
  publishedAt: '2026-06-11T09:00:00+00:00',
  versionNumber: 2,
};

async function renderItem(contribution: MyContribution, showRepublish = false) {
  const withdraw = vi.fn();
  const republish = vi.fn();
  const rendered = await render(ContributionItem, {
    inputs: { contribution, showRepublish },
    on: { withdraw, republish },
    routes: [],
    providers: [provideTestTranslations(), provideServerTimeZone()],
  });
  return { ...rendered, withdraw, republish };
}

/** The title, the status and the meta line, each as a screen reader reads it, in order. */
const text = (container: Element) =>
  Array.from(container.querySelectorAll('h3, p'), (element) => element.textContent.replace(/\s+/g, ' ').trim());

describe('ContributionItem (pa-contribution-item, R-CTR-05)', () => {
  it('shows a visible report as Figma 2056:593: title, status as text, meta line, view and withdraw', async () => {
    const { container } = await renderItem(REPORT);

    expect(screen.getByRole('heading', { level: 3, name: 'BewerberPro – Erfahrungsbericht' })).toBeTruthy();
    expect(text(container)).toEqual([
      'BewerberPro – Erfahrungsbericht',
      'Status: Sichtbar',
      'Veröffentlicht am 21.08.2026 unter „Lesewelt“',
    ]);
    // „Eintrag ansehen“ names its item (visually hidden): a report has no S42, so it opens S41
    const view = screen.getByRole('link', { name: 'Eintrag ansehen BewerberPro – Erfahrungsbericht' });
    expect(view.getAttribute('href')).toBe('/produkte/p-1');
    const withdraw = screen.getByRole('button', { name: 'Veröffentlichung zurückziehen' });
    expect(withdraw.getAttribute('aria-describedby')).toBe(screen.getByRole('heading', { level: 3 }).id);
    expect(screen.queryByRole('button', { name: 'Neues Prüfergebnis veröffentlichen' })).toBeNull();
    await expectNoAxeViolations(container);
  });

  it('names a vendor profile with its kind and a test result with more than one version; view opens S42', async () => {
    const { container } = await renderItem(TEST_RESULT);

    expect(text(container)).toEqual([
      'PersonalPlus Recruiting – Prüfergebnis',
      'Status: Sichtbar',
      'Veröffentlicht am 11.06.2026 unter „Beispiel IT eG“ (Anbieter) · Version 2',
    ]);
    expect(screen.getByRole('link', { name: /^Eintrag ansehen/ }).getAttribute('href')).toBe('/eintraege/e-2');
  });

  it('shows no version for the first one, for an entry from a project or for a report; „Prüfstelle im Auftrag“ for an auditor', async () => {
    const { container, rerender } = await renderItem({ ...TEST_RESULT, versionNumber: 1, profile: { displayName: 'Prüfbüro', kind: 'auditor' } });
    expect(text(container)[2]).toBe('Veröffentlicht am 11.06.2026 unter „Prüfbüro“ (Prüfstelle im Auftrag)');

    await rerender({
      inputs: { contribution: { ...TEST_RESULT, kind: 'projectEntry', versionNumber: 3, profile: { displayName: 'Stadtwerke', kind: 'institution' } } },
      partialUpdate: true,
    });
    expect(text(container)).toEqual([
      'PersonalPlus Recruiting – Eintrag aus einem Beschaffungsprojekt',
      'Status: Sichtbar',
      'Veröffentlicht am 11.06.2026 unter „Stadtwerke“',
    ]);
    expect(screen.getByRole('link', { name: /^Eintrag ansehen/ }).getAttribute('href')).toBe('/eintraege/e-2');
  });

  it('keeps a withdrawn contribution with its status and day, without view or withdraw (R-CTR-05)', async () => {
    const { container } = await renderItem({ ...REPORT, state: 'withdrawn', withdrawnAt: '2026-03-20T10:00:00+00:00', publishedAt: '2026-02-03T09:00:00+00:00' });

    expect(text(container)).toEqual([
      'BewerberPro – Erfahrungsbericht',
      'Status: Zurückgezogen',
      'Veröffentlicht am 03.02.2026 unter „Lesewelt“ · zurückgezogen am 20.03.2026',
    ]);
    expect(screen.queryByRole('link')).toBeNull();
    expect(screen.queryByRole('button')).toBeNull();
    await expectNoAxeViolations(container);
  });

  it('offers neither view nor withdraw while the entry is restricted (Handoff §4.10; owner decision S8-18b 3 (a))', async () => {
    await renderItem({ ...TEST_RESULT, state: 'restricted' });

    expect(screen.getByText('Status: Eingeschränkt')).toBeTruthy();
    expect(screen.queryByRole('link')).toBeNull();
    expect(screen.queryByRole('button')).toBeNull();
  });

  it('asks the page to withdraw', async () => {
    const { fixture, withdraw } = await renderItem(REPORT);

    screen.getByRole('button', { name: 'Veröffentlichung zurückziehen' }).click();
    await fixture.whenStable();

    expect(withdraw).toHaveBeenCalledOnce();
  });

  it('offers „Neues Prüfergebnis veröffentlichen“ only for a visible test result and only when turned on (S8-20)', async () => {
    const { fixture, republish, rerender } = await renderItem(TEST_RESULT, true);

    const button = screen.getByRole('button', { name: 'Neues Prüfergebnis veröffentlichen' });
    button.click();
    await fixture.whenStable();
    expect(republish).toHaveBeenCalledOnce();

    await rerender({ inputs: { contribution: REPORT }, partialUpdate: true });
    expect(screen.queryByRole('button', { name: 'Neues Prüfergebnis veröffentlichen' })).toBeNull();
  });

  it('moves the focus to the status line when asked to (after a withdrawal)', async () => {
    const { fixture } = await renderItem(REPORT);

    fixture.componentInstance.focusStatus();

    expect(document.activeElement).toBe(screen.getByText('Status: Sichtbar'));
  });
});
