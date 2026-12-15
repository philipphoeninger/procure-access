// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TranslatePipe } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';

import { TextKey } from '@app/core/errors/error-summary-item';
import { problemFieldErrors, problemTypeName } from '@app/core/errors/problem-details';
import { ProductIdentityMatch } from '@app/features/directory/models/directory';
import { Notice } from '@app/shared/components/notice/notice';

import { MergeResult } from '../../models/admin';
import { AdminApiService } from '../../services/api/admin-api.service';

/** The two products of a merge: the duplicate goes into the target. */
export interface MergeConfirmData {
  duplicate: ProductIdentityMatch;
  target: ProductIdentityMatch;
}

/**
 * The confirmation of a merge on S81 (R-ADM-02, UX copy U249; Handoff §5.3, S13 dialog rules; no
 * Figma frame; S8-23). Title `admin.merge.title` (the first focus, so the question is read first),
 * `admin.merge.confirm` naming both products, then `admin.merge.note` — the merge cannot be undone
 * here (SPEC §8.31) — and „Abbrechen“ and „Zusammenführen“.
 *
 * The dialog sends `POST /api/v1/admin/products/{id}/merge` itself and stays open meanwhile (spinner
 * before the label, `aria-disabled`; neither Escape nor „Abbrechen“ closes it until the answer is
 * there). It closes with the server's answer after the merge, and with nothing when cancelled. A
 * failure shows the error notice `admin.merge.error.title` above the actions, announced:
 * `admin.merge.conflict` (409: one of the products was merged meanwhile, or another merge ran at
 * the same moment), `admin.merge.invalidTarget` (400 at `targetProductId`: the target is one of the
 * duplicate's own duplicates), `errors.antiforgery`, else `common.error.retry`.
 *
 * @spec docs/SPEC_v2.md R-ADM-02, §8.31; docs/design_handoff_procureaccess_v1.md §5.3
 * @invariants A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-merge-confirm-dialog',
  imports: [MatButtonModule, MatDialogModule, MatProgressSpinnerModule, Notice, TranslatePipe],
  templateUrl: './merge-confirm-dialog.html',
  styleUrl: './merge-confirm-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MergeConfirmDialog {
  protected readonly data = inject<MergeConfirmData>(MAT_DIALOG_DATA);
  private readonly ref = inject<MatDialogRef<MergeConfirmDialog, MergeResult>>(MatDialogRef);
  private readonly api = inject(AdminApiService);
  private destroyed = false;

  protected readonly busy = signal(false);
  /** The text of the error notice, or null. */
  protected readonly error = signal<TextKey | null>(null);

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
  }

  /** Opens the confirmation with the focus on its title; resolves to the server's answer after the merge. */
  static async confirm(dialog: MatDialog, data: MergeConfirmData): Promise<MergeResult | undefined> {
    const ref = dialog.open<MergeConfirmDialog, MergeConfirmData, MergeResult>(MergeConfirmDialog, {
      data,
      autoFocus: 'first-heading',
      panelClass: 'pa-dialog',
      maxWidth: '100vw',
    });
    return firstValueFrom(ref.afterClosed(), { defaultValue: undefined });
  }

  /** „Abbrechen“: closes unless the merge is on its way. */
  protected cancel(): void {
    if (!this.busy()) this.ref.close();
  }

  /** „Zusammenführen“. */
  protected async merge(): Promise<void> {
    if (this.busy()) return;
    this.busy.set(true);
    this.error.set(null);
    this.ref.disableClose = true;
    let result: MergeResult;
    try {
      result = await this.api.merge(this.data.duplicate.id, this.data.target.id);
    } catch (error: unknown) {
      if (!this.destroyed) this.error.set(this.errorText(error));
      return;
    } finally {
      this.busy.set(false);
      this.ref.disableClose = false;
    }
    this.ref.close(result);
  }

  /** The text of the error notice for a refused merge (SPEC §8.31, UX copy U249). */
  private errorText(error: unknown): TextKey {
    switch (problemTypeName(error)) {
      case 'conflict':
        return { key: 'admin.merge.conflict' };
      case 'antiforgery':
        return { key: 'errors.antiforgery' };
      case 'validation':
        if ('targetProductId' in problemFieldErrors(error)) {
          return { key: 'admin.merge.invalidTarget', params: { product: this.data.duplicate.name } };
        }
        return { key: 'common.error.retry' };
      default:
        return { key: 'common.error.retry' };
    }
  }
}
