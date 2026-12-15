// SPDX-FileCopyrightText: 2026 Blinden- und Sehbehindertenverein Hamburg e.V.
//
// SPDX-License-Identifier: MIT

import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { AbstractControl, FormControl, ReactiveFormsModule, ValidationErrors } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { ErrorStateMatcher } from '@angular/material/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TranslatePipe, TranslateService } from '@ngx-translate/core';
import { firstValueFrom } from 'rxjs';

import { ErrorSummaryItem, TextKey } from '@app/core/errors/error-summary-item';
import { applyServerErrors, problemTypeName } from '@app/core/errors/problem-details';
import { ErrorSummary } from '@app/shared/components/error-summary/error-summary';
import { Notice } from '@app/shared/components/notice/notice';

import { ProductIdentityRequestItem, REJECTION_REASON_MAX_LENGTH, RequestDecision } from '../../models/admin';
import { AdminApiService } from '../../services/api/admin-api.service';

/** The dialog closes with the server's answer, with `decided` when another administrator decided first, or with nothing. */
export type RejectResult = RequestDecision | 'decided';

function requiredReason(control: AbstractControl<string>): ValidationErrors | null {
  return control.value.trim().length === 0 ? { required: true } : null;
}

function reasonLength(control: AbstractControl<string>): ValidationErrors | null {
  return control.value.trim().length > REJECTION_REASON_MAX_LENGTH ? { maxlength: true } : null;
}

/**
 * „Vorschlag „…“ ablehnen“ of S81 (R-ADM-02, R-CTR-04; UX copy U248; Handoff §5.3, S13 dialog
 * rules; no Figma frame; S8-23). Title `admin.requests.reject.title` with the product, the field
 * `admin.requests.reason` (first focus; the reason goes to the requester by e-mail), „Abbrechen“ and
 * „Ablehnen“.
 *
 * - The reason is checked on submit (required, at most 1 000 characters after trimming, SPEC
 *   §8.29) with the error summary, which takes the focus; a field error of the server shows at the
 *   field (API-02).
 * - While sending, „Ablehnen“ shows the spinner and is `aria-disabled`; neither Escape nor
 *   „Abbrechen“ closes the dialog until the answer is there. Success closes with the answer.
 * - 409 or 404 (another administrator decided first, SPEC §8.29) closes with `decided`: S81 shows
 *   `admin.requests.decided` in the card. `antiforgery` and any other failure show the error notice
 *   `admin.requests.error.title` above the actions (`errors.antiforgery`, `common.error.retry`).
 *
 * @spec docs/SPEC_v2.md R-ADM-02, §8.29; docs/design_handoff_procureaccess_v1.md §5.3, §6.4
 * @invariants API-02, A11Y-01, A11Y-09
 */
@Component({
  selector: 'pa-reject-request-dialog',
  imports: [
    ErrorSummary,
    MatButtonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    Notice,
    ReactiveFormsModule,
    TranslatePipe,
  ],
  templateUrl: './reject-request-dialog.html',
  styleUrl: './reject-request-dialog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RejectRequestDialog {
  /** Opens the dialog for `request` with the focus in the reason field. */
  static async reject(dialog: MatDialog, request: ProductIdentityRequestItem): Promise<RejectResult | undefined> {
    const ref = dialog.open<RejectRequestDialog, ProductIdentityRequestItem, RejectResult>(RejectRequestDialog, {
      data: request,
      autoFocus: 'textarea',
      panelClass: 'pa-dialog',
      maxWidth: '100vw',
    });
    return firstValueFrom(ref.afterClosed(), { defaultValue: undefined });
  }

  protected readonly request = inject<ProductIdentityRequestItem>(MAT_DIALOG_DATA);
  private readonly ref = inject<MatDialogRef<RejectRequestDialog, RejectResult>>(MatDialogRef);
  private readonly api = inject(AdminApiService);
  private readonly translate = inject(TranslateService);
  private destroyed = false;

  protected readonly reason = new FormControl('', { nonNullable: true, validators: [requiredReason, reasonLength] });
  protected readonly reasonId = 'pa-reject-request-reason';

  protected readonly busy = signal(false);
  protected readonly summary = signal<ErrorSummaryItem[]>([]);
  /** The text of the error notice, or null. */
  protected readonly error = signal<string | null>(null);
  private readonly submitted = signal(false);

  /** Field errors show after the first submit (Handoff §6.4), server errors at once. */
  protected readonly errorState: ErrorStateMatcher = {
    isErrorState: (control) => !!control?.invalid && (this.submitted() || !!control.hasError('server')),
  };

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.destroyed = true));
  }

  /** The message at the reason field, also the line of the error summary (E12). */
  protected reasonMessage(): TextKey | null {
    if (this.reason.hasError('server')) return { key: 'errors.field.server', params: { message: this.reason.getError('server') } };
    if (this.reason.hasError('required')) {
      return { key: 'errors.field.required', params: { field: this.translate.instant('admin.requests.reason') as string } };
    }
    if (this.reason.hasError('maxlength')) {
      return { key: 'errors.field.maxLength', params: { max: REJECTION_REASON_MAX_LENGTH, current: this.reason.value.trim().length } };
    }
    return null;
  }

  /** „Abbrechen“: closes unless the rejection is on its way. */
  protected cancel(): void {
    if (!this.busy()) this.ref.close();
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (this.busy()) return;
    this.submitted.set(true);
    const message = this.reasonMessage();
    if (message !== null) {
      this.summary.set([{ message, field: { id: this.reasonId, labelKey: 'admin.requests.reason' } }]);
      return;
    }
    this.summary.set([]);
    this.error.set(null);
    this.busy.set(true);
    this.ref.disableClose = true;
    let decision: RequestDecision;
    try {
      decision = await this.api.reject(this.request.id, this.reason.value.trim());
    } catch (error: unknown) {
      if (!this.destroyed) this.refused(error);
      return;
    } finally {
      this.busy.set(false);
      this.ref.disableClose = false;
    }
    this.ref.close(decision);
  }

  private refused(error: unknown): void {
    switch (problemTypeName(error)) {
      case 'conflict':
      case 'not-found':
        this.ref.close('decided');
        return;
      case 'antiforgery':
        this.error.set('errors.antiforgery');
        return;
      case 'validation': {
        const lines = applyServerErrors(error, (path) =>
          path === 'reason' ? { control: this.reason, id: this.reasonId, labelKey: 'admin.requests.reason' } : undefined,
        );
        if (lines.length > 0) {
          this.summary.set(lines);
          return;
        }
        this.error.set('common.error.retry');
        return;
      }
      default:
        this.error.set('common.error.retry');
    }
  }
}
