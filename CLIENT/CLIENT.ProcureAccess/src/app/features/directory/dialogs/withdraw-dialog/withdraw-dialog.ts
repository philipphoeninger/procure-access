// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TranslatePipe } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';

import { problemTypeName } from '@app/core/errors/problem-details';
import { Notice } from '@app/shared/components/notice/notice';

import { DirectoryApiService } from '../../services/api/directory-api.service';

/**
 * What the dialog withdraws: the entry's id (SPEC §8.21), and the UX copy key of its text when it
 * is not `publish.withdraw.body` — on S53 `contribute.mine.withdraw.reportNote` for an experience
 * report and `contribute.mine.withdraw.testResultNote` for a test result (UX copy U234).
 */
export interface WithdrawDialogData {
  entryId: string;
  bodyKey?: string;
}

/**
 * S36 „Veröffentlichung zurückziehen?“ (R-PUB-08; Handoff §5.3, S13 dialog rules; no Figma frame,
 * TD-80): the one dialog that withdraws an entry — on S34 for an entry published from a project
 * (S8-15) and on S53 for every contribution (S8-18).
 *
 * Title `publish.withdraw.title` (the first focus, so the question is read first), the text
 * `publish.withdraw.body` or the one its opener names (`bodyKey`), then „Eintrag behalten“ and „Veröffentlichung zurückziehen“. The dialog
 * sends `DELETE /api/v1/directory/entries/{id}` itself and stays open meanwhile (spinner before the
 * label, `aria-disabled`; neither Escape nor „Eintrag behalten“ closes it until the answer is
 * there). It closes with `true` after the withdrawal — the opener announces `publish.withdraw.done`
 * and shows the new state — and with `false` when the entry is kept. A failure shows the error
 * notice `publish.withdraw.error.title` above the actions, announced: `publish.error.busy` while
 * another request publishes or withdraws the entry (409 `conflict`), `errors.antiforgery`, and
 * `errors.server.body` for anything else; the next try can succeed. MatDialog returns the focus to
 * the opener.
 *
 * @spec docs/SPEC_v2.md R-PUB-08, §8.21; docs/design_handoff_procureaccess_v1.md §5.3
 * @invariants TEN-10, MOD-04
 */
@Component({
  selector: 'pa-withdraw-dialog',
  imports: [MatButtonModule, MatDialogModule, MatProgressSpinnerModule, Notice, TranslatePipe],
  templateUrl: './withdraw-dialog.html',
  styleUrl: './withdraw-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WithdrawDialog {
  private readonly data = inject<WithdrawDialogData>(MAT_DIALOG_DATA);
  /** The dialog's text: the opener's, or the one of an entry published from a project. */
  protected readonly bodyKey = this.data.bodyKey ?? 'publish.withdraw.body';
  private readonly ref = inject<MatDialogRef<WithdrawDialog, boolean>>(MatDialogRef);
  private readonly api = inject(DirectoryApiService);
  private destroyed = false;

  protected readonly busy = signal(false);
  /** The UX copy key of the error notice's text, or null. */
  protected readonly error = signal<string | null>(null);

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
  }

  /** Opens S36 with the focus on its title; resolves to true when the entry was withdrawn. */
  static async withdraw(dialog: MatDialog, data: WithdrawDialogData): Promise<boolean> {
    const ref = dialog.open<WithdrawDialog, WithdrawDialogData, boolean>(WithdrawDialog, {
      data,
      autoFocus: 'first-heading',
      panelClass: 'pa-dialog',
      maxWidth: '100vw',
    });
    return (await firstValueFrom(ref.afterClosed(), { defaultValue: undefined })) === true;
  }

  /** „Eintrag behalten“: closes unless the withdrawal is on its way. */
  protected keep(): void {
    if (!this.busy()) this.ref.close(false);
  }

  /** „Veröffentlichung zurückziehen“. */
  protected async confirm(): Promise<void> {
    if (this.busy()) return;
    this.busy.set(true);
    this.error.set(null);
    this.ref.disableClose = true;
    try {
      await this.api.withdraw(this.data.entryId);
    } catch (error: unknown) {
      if (!this.destroyed) this.error.set(errorKey(error));
      return;
    } finally {
      this.busy.set(false);
      this.ref.disableClose = false;
    }
    this.ref.close(true);
  }
}

/** The text of the error notice for a refused withdrawal (SPEC §8.21, UX copy §6.3). */
function errorKey(error: unknown): string {
  switch (problemTypeName(error)) {
    case 'conflict':
      return 'publish.error.busy';
    case 'antiforgery':
      return 'errors.antiforgery';
    default:
      return 'errors.server.body';
  }
}
