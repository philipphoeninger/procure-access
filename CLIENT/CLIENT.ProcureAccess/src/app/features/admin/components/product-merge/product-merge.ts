// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, inject, signal, viewChild } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { TranslatePipe } from '@ngx-translate/core';

import { A11yAnnouncerService } from '@app/core/a11y/a11y-announcer.service';
import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { ProductIdentityMatch } from '@app/features/directory/models/directory';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';

import { MergeConfirmDialog } from '../../dialogs/merge-confirm-dialog/merge-confirm-dialog';
import { ProductChoice } from '../product-choice/product-choice';

const REQUIRED_CHOICE: TextKey = { key: 'errors.field.requiredChoice' };

/**
 * „Produkte zusammenführen“ on S81 (R-ADM-02, UX copy U249; Handoff §5.3; owner decision S8-23 2 (a);
 * S8-23): an H2 and a form below the list of requests. First the search for the duplicate
 * (`admin.merge.duplicate`); once a product is chosen, the search for the target
 * (`admin.merge.target`), which never offers the duplicate. „Zusammenführen“ checks that both are
 * chosen (`errors.field.requiredChoice`, error summary) and opens the confirmation, which names both
 * and says the merge cannot be undone (`admin.merge.note`). After the merge `admin.done` is
 * announced and the form is empty again; MatDialog returns the focus to „Zusammenführen“.
 *
 * @spec docs/SPEC_v2.md R-ADM-02, §8.31; docs/design_handoff_procureaccess_v1.md §5.3, §6.4
 * @invariants A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-product-merge',
  imports: [ErrorSummary, MatButtonModule, ProductChoice, TranslatePipe],
  templateUrl: './product-merge.html',
  styleUrl: './product-merge.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductMerge {
  private readonly dialog = inject(MatDialog);
  private readonly announcer = inject(A11yAnnouncerService);
  private readonly duplicateChoice = viewChild.required<ProductChoice>('duplicateChoice');
  private readonly targetChoice = viewChild<ProductChoice>('targetChoice');

  protected readonly duplicate = signal<ProductIdentityMatch | null>(null);
  protected readonly target = signal<ProductIdentityMatch | null>(null);
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  private readonly submitted = signal(false);
  private confirming = false;

  /** The field errors after a submit; they go when the choice is made. */
  protected duplicateError(): TextKey | null {
    return this.submitted() && this.duplicate() === null ? REQUIRED_CHOICE : null;
  }

  protected targetError(): TextKey | null {
    return this.submitted() && this.duplicate() !== null && this.target() === null ? REQUIRED_CHOICE : null;
  }

  /** A new duplicate starts the target search again. */
  protected chooseDuplicate(product: ProductIdentityMatch | null): void {
    if (product?.id !== this.duplicate()?.id) this.target.set(null);
    this.duplicate.set(product);
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (this.confirming) return;
    this.submitted.set(true);
    const duplicate = this.duplicate();
    const target = this.target();
    if (duplicate === null) {
      this.summary.set([
        { message: REQUIRED_CHOICE, field: { id: this.duplicateChoice().focusId(), labelKey: 'admin.merge.duplicate' } },
      ]);
      return;
    }
    if (target === null) {
      const focusId = this.targetChoice()?.focusId() ?? this.duplicateChoice().focusId();
      this.summary.set([
        {
          message: REQUIRED_CHOICE,
          field: { id: focusId, labelKey: 'admin.merge.target', labelParams: { product: duplicate.name } },
        },
      ]);
      return;
    }
    this.summary.set([]);
    this.confirming = true;
    try {
      const merged = await MergeConfirmDialog.confirm(this.dialog, { duplicate, target });
      if (merged === undefined) return;
    } finally {
      this.confirming = false;
    }
    this.duplicateChoice().reset();
    this.duplicate.set(null);
    this.target.set(null);
    this.submitted.set(false);
    void this.announcer.announce('admin.done');
  }
}
