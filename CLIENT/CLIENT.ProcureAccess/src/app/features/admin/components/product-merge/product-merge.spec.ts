// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { MatDialog } from '@angular/material/dialog';
import { fireEvent } from '@testing-library/dom';
import { render, screen, within } from '@testing-library/angular';
import { of } from 'rxjs';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ProductIdentityMatch } from '@app/features/directory/models/directory';
import { DirectoryApiService } from '@app/features/directory/services/api/directory-api.service';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ProductMerge } from './product-merge';

const SUITE: ProductIdentityMatch = { id: 'p-1', name: 'Beispiel Office Suite', vendor: 'Beispiel GmbH', websiteUrl: 'https://suite.example.test' };
const COPY: ProductIdentityMatch = { id: 'p-2', name: 'Office Beispiel', vendor: null, websiteUrl: null };

/** Longer than the pause in typing after which a search asks (400 ms). */
const AFTER_PAUSE_MS = 450;

async function renderMerge(options: { matches?: ProductIdentityMatch[]; merged?: unknown } = {}) {
  const identityMatches = vi.fn().mockResolvedValue(options.matches ?? [SUITE, COPY]);
  const open = vi.fn(() => ({ afterClosed: () => of(options.merged) }));
  const announce = vi.fn().mockResolvedValue(undefined);
  const rendered = await render(ProductMerge, {
    providers: [
      provideTestTranslations(),
      { provide: DirectoryApiService, useValue: { identityMatches } },
      { provide: MatDialog, useValue: { open } },
      { provide: A11yAnnouncerService, useValue: { announce } },
    ],
  });
  return { ...rendered, identityMatches, open, announce };
}

async function settle(fixture: { whenStable(): Promise<unknown> }, ms = 0) {
  await fixture.whenStable();
  await new Promise((resolve) => setTimeout(resolve, ms));
  await fixture.whenStable();
}

async function search(fixture: { whenStable(): Promise<unknown> }, label: string, text: string) {
  fireEvent.input(screen.getByRole('textbox', { name: label }), { target: { value: text } });
  await settle(fixture, AFTER_PAUSE_MS);
}

async function submit(fixture: { whenStable(): Promise<unknown> }) {
  screen.getByRole('button', { name: 'Zusammenführen' }).click();
  await settle(fixture);
}

const groups = () => screen.queryAllByRole('group', { name: 'Gefundene Produkte' });

describe('ProductMerge (S81, R-ADM-02, U249)', () => {
  it('INV:A11Y-01 asks for the duplicate first; the target search waits for it', async () => {
    const { container } = await renderMerge();

    expect(screen.getByRole('heading', { level: 2, name: 'Produkte zusammenführen' })).toBeTruthy();
    expect(screen.getByRole('textbox', { name: 'Welches Produkt ist doppelt?' })).toBeTruthy();
    expect(screen.queryByRole('textbox', { name: /^In welches Produkt/ })).toBeNull();
    await expectNoAxeViolations(container);
  });

  it('offers the stored products for three characters as options with vendor and website, and announces their number', async () => {
    const { fixture, identityMatches, announce } = await renderMerge();

    await search(fixture, 'Welches Produkt ist doppelt?', 'Of');
    expect(identityMatches).not.toHaveBeenCalled();
    await search(fixture, 'Welches Produkt ist doppelt?', ' Office ');

    expect(identityMatches).toHaveBeenCalledWith('Office', null);
    const options = within(groups()[0]).getAllByRole('radio');
    expect(options.map((option) => option.closest('mat-radio-button')?.textContent?.replace(/\s+/g, ' ').trim())).toEqual([
      'Beispiel Office Suite Anbieter: Beispiel GmbH https://suite.example.test',
      'Office Beispiel',
    ]);
    expect(announce).toHaveBeenCalledWith('directory.results', { count: 2 }, expect.objectContaining({ throttleMs: 1000 }));
  });

  it('says „Kein Produkt gefunden.“ without a match', async () => {
    const { fixture } = await renderMerge({ matches: [] });

    await search(fixture, 'Welches Produkt ist doppelt?', 'Nichts');

    expect(screen.getByText('Kein Produkt gefunden.')).toBeTruthy();
    expect(groups()).toHaveLength(0);
  });

  it('shows no result, not „Kein Produkt gefunden.“, when the search fails (the interceptor shows why)', async () => {
    const { fixture, identityMatches } = await renderMerge();
    identityMatches.mockRejectedValue(new Error('429'));

    await search(fixture, 'Welches Produkt ist doppelt?', 'Office');

    expect(screen.queryByText('Kein Produkt gefunden.')).toBeNull();
    expect(groups()).toHaveLength(0);
  });

  it('INV:API-02 names a missing choice in the error summary and at the search', async () => {
    const { fixture, container, open } = await renderMerge();

    await submit(fixture);

    expect(open).not.toHaveBeenCalled();
    expect(screen.getByRole('link', { name: 'Welches Produkt ist doppelt?: Bitte wählen Sie eine Option.' }).getAttribute('href')).toBe(
      '#pa-merge-duplicate-query',
    );
    expect(screen.getByRole('textbox', { name: 'Welches Produkt ist doppelt?' }).getAttribute('aria-describedby')).toContain('pa-merge-duplicate-error');
    await expectNoAxeViolations(container);
  });

  it('offers every product but the duplicate as the target, and names the missing target', async () => {
    const { fixture, open } = await renderMerge();

    await search(fixture, 'Welches Produkt ist doppelt?', 'Office');
    within(groups()[0]).getByRole('radio', { name: /^Office Beispiel/ }).click();
    await settle(fixture);
    await search(fixture, 'In welches Produkt soll „Office Beispiel“ aufgehen?', 'Office');

    expect(within(groups()[1]).getAllByRole('radio')).toHaveLength(1);
    expect(within(groups()[1]).getByRole('radio', { name: /^Beispiel Office Suite/ })).toBeTruthy();

    await submit(fixture);

    expect(open).not.toHaveBeenCalled();
    expect(
      screen.getByRole('link', { name: 'In welches Produkt soll „Office Beispiel“ aufgehen?: Bitte wählen Sie eine Option.' }).getAttribute('href'),
    ).toBe('#pa-merge-target-option-p-1');
  });

  it('opens the confirmation with both products; after the merge „Erledigt.“ is announced and the form is empty again', async () => {
    const { fixture, open, announce } = await renderMerge({ merged: { softwareProductId: 'p-2', targetProductId: 'p-1' } });

    await search(fixture, 'Welches Produkt ist doppelt?', 'Office');
    within(groups()[0]).getByRole('radio', { name: /^Office Beispiel/ }).click();
    await settle(fixture);
    await search(fixture, 'In welches Produkt soll „Office Beispiel“ aufgehen?', 'Office');
    within(groups()[1]).getByRole('radio', { name: /^Beispiel Office Suite/ }).click();
    await settle(fixture);
    await submit(fixture);

    expect(open).toHaveBeenCalledTimes(1);
    expect((open.mock.calls[0] as unknown[])[1]).toMatchObject({ data: { duplicate: COPY, target: SUITE } });
    expect(announce).toHaveBeenCalledWith('admin.done');
    expect(screen.getByRole<HTMLInputElement>('textbox', { name: 'Welches Produkt ist doppelt?' }).value).toBe('');
    expect(groups()).toHaveLength(0);
    expect(screen.queryByRole('textbox', { name: /^In welches Produkt/ })).toBeNull();
  });

  it('keeps both choices when the confirmation is cancelled', async () => {
    const { fixture, announce } = await renderMerge({ merged: undefined });

    await search(fixture, 'Welches Produkt ist doppelt?', 'Office');
    within(groups()[0]).getByRole('radio', { name: /^Office Beispiel/ }).click();
    await settle(fixture);
    await search(fixture, 'In welches Produkt soll „Office Beispiel“ aufgehen?', 'Office');
    within(groups()[1]).getByRole('radio', { name: /^Beispiel Office Suite/ }).click();
    await settle(fixture);
    await submit(fixture);

    expect(announce).not.toHaveBeenCalledWith('admin.done');
    expect(within(groups()[1]).getByRole<HTMLInputElement>('radio', { name: /^Beispiel Office Suite/ }).checked).toBe(true);
  });
});
