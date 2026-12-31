// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { TranslatePipe } from '@ngx-translate/core';

import { AppSettings } from '@app/core/settings/app-settings';
import { Notice } from '@app/shared/components/notice/notice';

/**
 * S84 „In anderen Verzeichnissen suchen“ (R-EXT-02; Handoff §5.3 „Step 7: S84“, no frame; S13 dialog
 * rules): opened from the third item of S32's menu „Produkt hinzufügen“, which exists only with at
 * least one configured directory (R-EXT-03).
 *
 * - The title has the first focus; the info notice `projects.detail.external.note` says that these
 *   directories are not part of ProcureAccess and that their statements are not checked.
 * - A `<ul>` in the order of 🔧 `ExternalDirectories`: each name a link on its own 48 px line, in a
 *   new tab (`common.newTab`), its description — if it has one — below it.
 * - Only links: neither the client nor the API requests an address, and nothing of the project is
 *   passed on (`noopener noreferrer`).
 * - „Schließen“ or Escape closes it; the focus returns to the menu button.
 *
 * @spec docs/SPEC_v*.md R-EXT-01 – R-EXT-03, §8.39; docs/design_handoff_procureaccess_v1.md §5.3
 * @invariants A11Y-09
 */
@Component({
  selector: 'pa-external-directories-dialog',
  imports: [MatButtonModule, MatDialogModule, Notice, TranslatePipe],
  templateUrl: './external-directories-dialog.html',
  styleUrl: './external-directories-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ExternalDirectoriesDialog {
  /**
   * `opener`: the selector of the element that gets the focus back — the menu button. The menu item
   * itself, focused while the dialog opens, is gone with the menu by the time the dialog closes.
   */
  static open(dialog: MatDialog, opener: string): MatDialogRef<ExternalDirectoriesDialog, void> {
    return dialog.open(ExternalDirectoriesDialog, {
      autoFocus: 'first-heading',
      restoreFocus: opener,
      panelClass: 'pa-dialog',
      maxWidth: '100vw',
    });
  }

  protected readonly directories = inject(AppSettings).externalDirectories;
}
