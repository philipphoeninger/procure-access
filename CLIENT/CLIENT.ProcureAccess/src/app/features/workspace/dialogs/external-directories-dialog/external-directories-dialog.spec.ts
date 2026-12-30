// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { MatDialog } from '@angular/material/dialog';
import { render, screen, within } from '@testing-library/angular';

import { ExternalDirectory } from '@app/core/settings/app-settings';
import { expectNoAxeViolations } from '@app/testing/axe';
import { provideAppSettings } from '@app/testing/provide-app-settings';
import { provideTestTranslations } from '@app/testing/provide-test-translations';

import { ExternalDirectoriesDialog } from './external-directories-dialog';

const DIRECTORIES: ExternalDirectory[] = [
  { name: 'Verzeichnis B', url: 'https://b.example/suche', description: 'Ein Beispiel für ein Verzeichnis.' },
  { name: 'Verzeichnis A', url: 'https://a.example/', description: null },
];

@Component({
  // The item takes itself away, as a menu does: the focus must return to the menu button
  template: `
    <button type="button" class="menu-button">Menü</button>
    @if (menuOpen()) {
      <button type="button" (click)="open()">open</button>
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
class Host {
  private readonly dialog = inject(MatDialog);
  protected readonly menuOpen = signal(true);

  open(): void {
    ExternalDirectoriesDialog.open(this.dialog, '.menu-button');
    this.menuOpen.set(false);
  }
}

describe('S84 „In anderen Verzeichnissen suchen“ (R-EXT-02, S9-20)', () => {
  async function openDialog() {
    const { fixture } = await render(Host, {
      providers: [
        provideTestTranslations(),
        provideAppSettings({ externalDirectories: DIRECTORIES }),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
      ],
    });
    const menuButton = screen.getByRole('button', { name: 'Menü' });
    const item = screen.getByRole('button', { name: 'open' });
    item.focus();
    item.click();
    const settle = async () => {
      await fixture.whenStable();
      await new Promise((resolve) => setTimeout(resolve));
      await fixture.whenStable();
    };
    await settle();
    return { dialog: screen.getByRole('dialog', { name: 'In anderen Verzeichnissen suchen' }), menuButton, settle };
  }

  it('INV:A11Y-01 focuses its title and says that the directories are not part of ProcureAccess', async () => {
    const { dialog } = await openDialog();

    expect(document.activeElement).toBe(within(dialog).getByRole('heading', { level: 2, name: 'In anderen Verzeichnissen suchen' }));
    expect(within(dialog).getByRole('note').textContent).toContain('Diese Verzeichnisse gehören nicht zu ProcureAccess.');
    await expectNoAxeViolations();
  });

  it('lists the directories in the order of the setting, each a link in a new tab without a referrer', async () => {
    const { dialog } = await openDialog();

    const items = within(within(dialog).getByRole('list')).getAllByRole('listitem');
    expect(items).toHaveLength(2);
    const first = within(items[0]).getByRole('link', { name: 'Verzeichnis B (öffnet in neuem Tab)' });
    expect(first.getAttribute('href')).toBe('https://b.example/suche');
    expect(first.getAttribute('target')).toBe('_blank');
    expect(first.getAttribute('rel')).toBe('noopener noreferrer');
    expect(within(items[0]).getByText('Ein Beispiel für ein Verzeichnis.')).toBeTruthy();
    // Without a description only the link
    expect(items[1].querySelector('p')).toBeNull();
    expect(within(items[1]).getByRole('link', { name: 'Verzeichnis A (öffnet in neuem Tab)' })).toBeTruthy();
  });

  it('has the one button „Schließen“, which returns the focus to the menu button (Handoff §5.3)', async () => {
    const { dialog, menuButton, settle } = await openDialog();

    const buttons = within(dialog).getAllByRole('button');
    expect(buttons.map((button) => button.textContent?.trim())).toEqual(['Schließen']);
    buttons[0].click();
    await settle();

    expect(screen.queryByRole('dialog')).toBeNull();
    expect(document.activeElement).toBe(menuButton);
  });
});
